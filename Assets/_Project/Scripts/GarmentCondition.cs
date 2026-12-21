using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Existing integer damage and pack wear remain the actual garment
        // condition. Fractional exposure is bounded per worn slot only.
        public float coatExposureCarry,bootExposureCarry;
        public static bool FabricGearSlot(int slot)=>slot is 1 or 2 or 3;
        public float GarmentProtection(int slot)=>FabricGearSlot(slot)&&gear[slot]>0?Math.Max(0,Math.Min(100,100-damage[slot]))*.01f:0;
        int GarmentArmor(int slot,int intact)=>gear[slot]>0?(intact*(100-damage[slot])+50)/100:0;
        void WearGarment(int slot,int amount)
        {
            if(FabricGearSlot(slot)&&gear[slot]>0&&amount>0)damage[slot]=Math.Min(100,damage[slot]+amount);
        }
        void GarmentBiteWear(Infected e)
        {
            // Only an accepted actual contact reaches this hook, using pre-hit
            // armor protection. No garment is destroyed or removed.
            if(e.crawler)
            {
                WearGarment(3,e.brute?10:7);WearGarment(2,4);
            }
            else
            {
                WearGarment(1,e.brute?10:6);WearGarment(2,e.brute?4:2);
            }
        }
        void GarmentExposure(int slot,float amount,ref float carry)
        {
            if(gear[slot]==0||damage[slot]>=100){carry=0;return;}
            if(amount<=0)return;
            carry+=amount;
            int whole=(int)carry;
            if(whole<=0)return;
            carry-=whole;WearGarment(slot,whole);
            if(damage[slot]>=100)carry=0;
        }
        void GarmentWeatherWear(float elapsed,bool exposedRain,bool wading)
        {
            GarmentExposure(1,exposedRain?elapsed/45f:0,ref coatExposureCarry);
            GarmentExposure(3,wading?elapsed/18f:0,ref bootExposureCarry);
        }
        void ResetGarmentCarry(int slot)
        {
            if(slot==1)coatExposureCarry=0;
            if(slot==3)bootExposureCarry=0;
        }
        void RestoreGarmentWear()
        {
            if(!(coatExposureCarry>=0&&coatExposureCarry<1)||gear[1]==0||damage[1]>=100)coatExposureCarry=0;
            if(!(bootExposureCarry>=0&&bootExposureCarry<1)||gear[3]==0||damage[3]>=100)bootExposureCarry=0;
        }
        Settlement GarmentRepairStation()
        {
            if(health<=0||level!=0||driver!=0||boarding!=0||WalkingStairs||climb>0||Combat||CourierThreat(X,Z,3))return null;
            // The existing shelter workbench uses the shelter's actual table
            // as the physical sewing surface. A built workshop also qualifies.
            var table=shelter.Find(Fixture.Table);
            if(Home&&!camp.physicalRaid&&camp.warning<=0&&table!=null&&!table.state.removed&&Range(table.X,table.Z)<=2.8f)return camp;
            var b=Current;
            if(!AtCamp||!b.claimed||b.physicalRaid||b.warning>0)return null;
            foreach(var s in b.sites)if(s.kind==Facility.Workshop&&s.Ready&&Range(s.X,s.Z)<=2.5f)return b;
            return null;
        }
        bool PayGarmentCloth(Settlement b)=>CourierStore(b).Take(Item.Cloth)||bag.Take(Item.Cloth);
        public const int ExpertMendCondition=50,ExpertMendMinutes=8;
        public bool ExpertMendingUnlocked=>SkillRank(PlayerSkill.Workshop)==3;
        public string MendWornGarment(int slot)=>MendWornGarment(slot,false);
        public string ExpertMendWornGarment(int slot)=>MendWornGarment(slot,true);
        string MendWornGarment(int slot,bool expert)
        {
            if(expert&&!ExpertMendingUnlocked)return "Expert mending requires Workshop mastery";
            if(!FabricGearSlot(slot)||gear[slot]<=0)return "Select a real worn garment";
            if(damage[slot]<=0)return "Clothing already in good condition";
            var b=GarmentRepairStation();if(b==null)return "Return to a safe shelter table or camp workshop";
            if(!PayGarmentCloth(b))return "Need one cloth to mend clothing";
            damage[slot]=Math.Max(0,damage[slot]-(expert?ExpertMendCondition:35));ResetGarmentCarry(slot);Advance(expert?ExpertMendMinutes:12);
            return expert?"Expert mending complete":"Clothing mended";
        }
        public string MendPackedGarment(int slot)=>MendPackedGarment(slot,false);
        public string ExpertMendPackedGarment(int slot)=>MendPackedGarment(slot,true);
        string MendPackedGarment(int slot,bool expert)
        {
            if(expert&&!ExpertMendingUnlocked)return "Expert mending requires Workshop mastery";
            if((uint)slot>=12||bag.counts[slot]<=0||!FabricGearSlot(Pack.Gear((Item)bag.ids[slot])))return "Select a real packed garment";
            if(bag.wear[slot]<=0)return "Clothing already in good condition";
            var b=GarmentRepairStation();if(b==null)return "Return to a safe shelter table or camp workshop";
            if(!PayGarmentCloth(b))return "Need one cloth to mend clothing";
            bag.wear[slot]=Math.Max(0,bag.wear[slot]-(expert?ExpertMendCondition:35));Advance(expert?ExpertMendMinutes:12);
            return expert?"Expert mending complete":"Clothing mended";
        }
    }
}
