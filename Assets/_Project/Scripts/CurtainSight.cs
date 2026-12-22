using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Only real adjacent window/curtain pairs on the simulated floor.
        // The fixtures' existing saved open/broken state is the source of truth;
        // no new save field or obstacle is injected into movement/sound geometry.
        [NonSerialized] readonly List<(Fitting window,Fitting curtain)> curtainScreens=new();
        void RefreshCurtainScreens()
        {
            curtainScreens.Clear();
            void Add(Parcel h)
            {
                if(h.Level!=level)return;
                foreach(var c in h.items)if(c.kind==Fixture.Curtain&&!c.state.removed)
                    foreach(var w in h.items)if(w.kind==Fixture.Window&&!w.state.removed&&
                        Distance(c.X,c.Z,w.X,w.Z)<.31f)
                    {curtainScreens.Add((w,c));break;}
            }
            Add(shelter);foreach(var h in nearby)Add(Active(h));
        }
        public bool CurtainScreened(float x,float z,float a,float b)
        {
            foreach(var pair in curtainScreens)
            {
                var w=pair.window;var c=pair.curtain;
                if(w.house.Level!=level||w.state.removed||w.state.boarded||
                   !w.state.open&&!w.state.broken||c.state.open||c.state.broken||c.state.removed)continue;
                // Intersect the actual window plane, not a broad radius around
                // the house or curtain prop. Rays ending on the fixture itself
                // remain valid for interaction, and rays on one side stay clear.
                var bounds=w.Bounds;
                if(bounds.w>bounds.d)
                {
                    float dz=b-z;if(Math.Abs(dz)<.0001f)continue;
                    float t=(bounds.z-z)/dz;
                    if(t>.0001f&&t<.9999f&&Math.Abs(x+(a-x)*t-bounds.x)<bounds.w*.5f)return true;
                }
                else
                {
                    float dx=a-x;if(Math.Abs(dx)<.0001f)continue;
                    float t=(bounds.x-x)/dx;
                    if(t>.0001f&&t<.9999f&&Math.Abs(z+(b-z)*t-bounds.z)<bounds.d*.5f)return true;
                }
            }
            return false;
        }
        public const string SalvageCurtainAction="Salvage curtain • lose cover";
        public static bool SalvageableCurtain(Fitting o)=>o?.house!=null&&o.kind==Fixture.Curtain&&o.label==null&&
            ResidentialIdentity.LayoutEligible(o.house)&&!o.state.removed&&!o.state.broken&&!o.state.spent;
        bool SafeCurtainSalvage(Fitting o)=>SalvageableCurtain(o)&&health>0&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&
            ByKey(o.house.id)==o.house&&o.house.items.Contains(o)&&o.house.Level==level&&o.house.Contains(X,Z)&&
            Range(o.X,o.Z)<=1.9f&&o.house.Sight(X,Z,o.X,o.Z)&&
            !enemies.Exists(e=>e.hp>0&&!BabyPassive(e)&&!e.zooHealthy&&e.level==level&&Range(e.x,e.z)<4);
        public string SalvageCurtain(Fitting o)
        {
            if(!SalvageableCurtain(o))return "No salvageable curtain";
            if(!SafeCurtainSalvage(o))return "Approach the curtain safely";
            if(!bag.Copy().Add(Item.Cloth))return "Pack full";
            // The original curtain actually trades its visual concealment for
            // one finite cloth. No replacement stock is created on revisits.
            Noise(o.X,o.Z,5,"rustle");Advance(4);
            if(!SafeCurtainSalvage(o))return "Curtain salvage interrupted";
            if(!bag.Add(Item.Cloth))return "Pack full";
            o.state.spent=true;o.state.removed=true;Changed(o);Refresh(true);
            return "Recovered cloth • window exposed";
        }
        public bool VisualClear(float x,float z,float a,float b)
            =>Clear(x,z,a,b)&&!CurtainScreened(x,z,a,b);
    }
}
