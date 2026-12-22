using System;
namespace Greywood
{
    public static class BathWater
    {
        // Only existing ordinary ground-floor residential baths, not
        // toilets, authored quest fixtures, institutional or research sites.
        public static bool Eligible(Fitting o)=>o?.house!=null&&o.kind==Fixture.Bath&&o.label==null&&o.house.below==null&&
            (o.house.plan<=Plan.Flat||o.house.plan==Plan.Cabin)&&o.house.id>0&&
            (o.house.id<75||o.house.id>=150&&o.house.id<400);
        public static int Capacity(Fitting o)
        {
            if(!Eligible(o))return 0;
            unchecked
            {
                uint x=(uint)o.id^0x8f3ac257u;x=(x^(x>>16))*0x7feb352du;
                x=(x^(x>>15))*0x846ca68bu;x^=x>>16;
                return (int)(x%4); // dry, or one to three finite raw litres
            }
        }
        public static int Remaining(Fitting o)=>o==null||o.state.removed?0:
            Math.Max(0,Capacity(o)-Math.Max(0,o.state.rawWaterRecovered));
        // The new hollow bowl's visual floor is .14m; a shallow finite
        // residue shrinks and lowers within it as actual litres are drawn.
        // Old protected tubs retain their original surface and scale.
        public static float ResidueHeight(int remaining,bool recessed)=>recessed?.143f+.006f*Math.Clamp(remaining,0,3):.528f;
        public static float ResidueWidth(int remaining,int capacity,bool recessed)
            =>recessed?.54f+.63f*remaining/Math.Max(1,capacity):.64f+.78f*remaining/Math.Max(1,capacity);

    }
    public sealed partial class Expedition
    {
        // Opt-in per-world utility hardship, absent from legacy saves means
        // original behavior. Only confirmed ordinary residences lose their
        // post-pump unlimited taps; starter, named stories and institutions
        // retain their existing supplies and utility logic.
        public bool finiteResidentialTaps;
        public const string TapsNormal="Home taps: normal",TapsFinite="Home taps: finite";
        public bool RestrictedResidentialTap(Fitting o)=>finiteResidentialTaps&&o?.house!=null&&o.label==null&&
            o.kind is Fixture.Sink or Fixture.Shower&&ResidentialIdentity.LayoutEligible(o.house);
        public bool WaterTapCanFill(Fitting o)=>o!=null&&(o.state.stock>0||pump&&!RestrictedResidentialTap(o));
        public bool WaterTapCanWash(Fitting o)=>pump&&!RestrictedResidentialTap(o);
        public bool BathWaterAvailable(Fitting o)=>BathWater.Remaining(o)>0&&!o.state.broken;
        public string BathWaterInspect(Fitting o)
        {
            if(!BathWater.Eligible(o))return "A ring of mud. Someone washed boots here.";
            int n=BathWater.Remaining(o);
            return n>0?"Raw bathwater left • "+n+" L":"Bath is dry";
        }
        public string RecoverBathWater(Fitting o)
        {
            if(health<=0||driver!=0||boarding!=0||WalkingStairs||HandsBusy||Combat||LocalCampDanger(4))
                return "Return to a safe bath";
            if(o?.house==null||ByKey(o.house.id)!=o.house||!o.house.items.Contains(o)||o.house.Level!=level||!o.house.Contains(X,Z)||
                Range(o.X,o.Z)>1.95f||!o.house.Sight(X,Z,o.X,o.Z))return "Approach the bath in its room";
            if(!BathWaterAvailable(o))return "Bath is dry";
            if(camp.jug>=4)return "Jug full";
            int n=Math.Min(BathWater.Remaining(o),Math.Min(2,4-camp.jug));
            // Exactly the actual existing untreated-jug system. Never
            // produce a drinkable inventory bottle directly or replenish
            // the same abandoned fixture on reload, weather or power.
            o.state.rawWaterRecovered+=n;camp.jug+=n;Changed(o);
            Advance(4);Noise(o.X,o.Z,4,"splash");
            return "Recovered raw bathwater • "+n+" L • untreated";
        }
    }
}
