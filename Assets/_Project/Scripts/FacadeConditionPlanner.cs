using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum FacadeStory { None, EvacuationNotice, ResidenceNotice, Storefront, WorkshopStencil, RuralNotice, WardNotice }
    public readonly struct PassageConditionLook
    {
        public readonly bool visible,broken,boarded;
        public readonly int panelTier,boardTier;
        public PassageConditionLook(bool visible,bool broken,bool boarded,int panelTier,int boardTier)
        {this.visible=visible;this.broken=broken;this.boarded=boarded;this.panelTier=panelTier;this.boardTier=boardTier;}
    }
    // All effects represent existing physical conditions, not separate doors,
    // window blockers, usable resources, mission flags or electrical devices.
    public static class FacadeConditionPlanner
    {
        public const int PassageCap=4;
        public static FacadeStory Story(Parcel h)
        {
            if(h==null || h.below!=null || h.id is 80 or 88 || h.Institution || h.PoliceStation ||
                h.LocalExpansion || h.id is Parcel.FireStation or Parcel.Mercy or Parcel.Market or Parcel.AirportTerminal or Parcel.Zoo ||
                h.id==RailYard.Id || h.id==OrchardTrade.House || h.id==Rainbreak.Lodge || h.id==DuskWatch.Cottage)return FacadeStory.None;
            if(h.plan is Plan.Shop or Plan.Diner)return FacadeStory.Storefront;
            if(h.plan is Plan.Garage or Plan.Depot)return FacadeStory.WorkshopStencil;
            if(h.plan==Plan.Ward)return FacadeStory.WardNotice;
            if(h.zone==3 && h.plan<=Plan.Flat)return FacadeStory.EvacuationNotice;
            if(h.zone is 0 or 7 || h.plan==Plan.Cabin)return FacadeStory.RuralNotice;
            return h.plan<=Plan.Flat?FacadeStory.ResidenceNotice:FacadeStory.None;
        }
        // World-space signs are old painted county signage, not localizable UI or
        // misleading "closed"/directions/quest prompts. Only real former shops
        // can illuminate the decorative old trim when actual power permits.
        public static string SignText(Parcel h)=>Story(h) switch
        {
            FacadeStory.Storefront=>h.plan==Plan.Diner?"CAFE":"STORE",
            FacadeStory.WorkshopStencil=>h.plan==Plan.Depot?"FREIGHT":"WORKS",
            _=>""
        };
        // Stable fictional address; mounted only on an actual front wall beside
        // an existing exterior residential door. No new fixture or collision.
        public static bool TryResidenceHardware(Parcel h,out int wallIndex,out float x,out int address)
        {
            wallIndex=-1;x=0;address=0;
            if(h==null || h.plan>Plan.Flat&&h.plan!=Plan.Cabin ||
                Story(h) is not (FacadeStory.EvacuationNotice or FacadeStory.ResidenceNotice or FacadeStory.RuralNotice))return false;
            var door=h.Find(Fixture.Door);if(door==null || Math.Abs(door.z-(h.z-h.d))>.25f)return false;
            float nearest=float.MaxValue;
            for(int i=0;i<h.walls.Count;i++)
            {
                var b=h.walls[i];if(Math.Abs(b.z-door.z)>.22f || b.w<1.05f || b.w<=b.d)continue;
                float position=b.x+(b.x<door.x?1:-1)*(b.w*.5f-.30f);
                float distance=Math.Abs(position-door.x);
                if(distance<.76f||distance>=nearest)continue;
                nearest=distance;wallIndex=i;x=position;
            }
            if(wallIndex<0)return false;
            address=100+h.id;return true;
        }
        public static bool Lit(Parcel h,bool dark)=>Story(h)==FacadeStory.Storefront && dark && h.Power;
        public static bool Passage(Fitting f)
        {
            if(f==null||f.house==null||f.house.id is 80 or 88 || f.kind is not(Fixture.Door or Fixture.Window))return false;
            var h=f.house;
            // Do not touch institutional interior gates, shelters or set-piece
            // mechanisms. This matches a genuine exterior aperture.
            return Math.Abs(Math.Abs(f.x-h.x)-h.w)<.27f && Math.Abs(f.z-h.z)<=h.d+.15f ||
                   Math.Abs(Math.Abs(f.z-h.z)-h.d)<.27f && Math.Abs(f.x-h.x)<=h.w+.15f;
        }
        public static List<int> Selected(Parcel h)
        {
            var list=new List<int>(PassageCap);
            if(h==null)return list;
            foreach(var f in h.items)
            {
                if(!Passage(f))continue;
                int i=0;while(i<list.Count&&list[i]<f.id)i++;
                if(i>=PassageCap)continue;
                if(list.Count==PassageCap)list.RemoveAt(PassageCap-1);
                list.Insert(i,f.id);
            }
            return list;
        }
        public static int Tier(int value)=>value>=95?0:value>=65?1:value>=30?2:3;
        public static PassageConditionLook Look(Fitting f)
        {
            if(!Passage(f)||f.state.removed)return new PassageConditionLook(false,false,false,0,-1);
            var s=f.state;
            return new PassageConditionLook(true,s.broken,s.boarded,Tier(s.condition),s.boarded?Tier(s.barricadeIntegrity):-1);
        }
        public static GroundFrost WindowFrost(Fitting f,GroundFrost weather)
            =>weather!=GroundFrost.None&&Passage(f)&&f.kind==Fixture.Window&&!f.state.removed&&!f.state.broken&&!f.state.boarded&&!f.state.open&&f.state.condition>0?weather:GroundFrost.None;
        public static float PanelShade(int tier)=>tier switch{1=>.92f,2=>.82f,3=>.72f,_=>1};
        public static float BoardShade(int tier)=>tier switch{1=>.94f,2=>.84f,3=>.70f,_=>1};
        public static bool PanelCracked(PassageConditionLook look)=>look.visible&&!look.broken&&look.panelTier>0;
        public static bool BoardScuffed(PassageConditionLook look)=>look.visible&&look.boarded&&look.boardTier>=2;
    }
}
