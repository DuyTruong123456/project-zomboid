using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        public float clothingGrime;
        [NonSerialized] public int washState,washHome,washFixture;
        [NonSerialized] public float washX,washZ,washUntil,washRetry;
    }
    public sealed partial class Expedition
    {
        // Soil follows accepted physical displacement, not time or intended
        // movement. Remote simulation never creates fictitious muddy clothing.
        void ResidentClothesContact(Resident p,float oldX,float oldZ)
        {
            if(p.level!=0||p.stair.InFlight||p.ride.Seated||shelter.Contains(p.x,p.z))return;
            foreach(var h in nearby)if(h.Contains(p.x,p.z))return;
            if(Reedwater.Pier(p.x,p.z))return;
            float travelled=p.Gap(oldX,oldZ);
            if(travelled<.001f)return;
            float factor=PondWet(p.x,p.z)?.32f:PondMud(p.x,p.z)?1.15f:
                Raining&&County.StreetDistance(p.x,p.z)>=3.91f?.68f:0;
            p.clothingGrime=ValidPercent(p.clothingGrime+factor*travelled);
        }
        internal void RestoreResidentHygiene()
        {
            foreach(var p in camp.people)
            {
                p.clothingGrime=ValidPercent(p.clothingGrime);p.washState=p.washHome=p.washFixture=0;
                p.washUntil=p.washRetry=0;
            }
        }
        int ClothesWaterReserve()
        {
            int people=0;
            foreach(var p in camp.people)if(p.joined&&p.hp>0&&p.homeId==Current.id)people++;
            return Math.Max(2,people*2);
        }
        bool ClothesWaterSurplus=>Current.water+Stores.Count(Item.Water)>ClothesWaterReserve();
        bool ClothesWashEligible(Resident p,bool remote)
        {
            return !remote&&!Night&&level==0&&p.level==0&&p.joined&&p.job==Duty.Rest&&!p.team&&!p.escort&&
                !p.courier.Active&&!p.courier.HasCargo&&p.salvageLoad==0&&!p.stair.Active&&!p.ride.Active&&
                p.homeId==Current.id&&Current.claimed&&Current.warning<=0&&!Current.physicalRaid&&
                p.Gap(Current.X,Current.Z)<17&&Range(p.x,p.z)<33&&p.hp>=85&&p.bleedRate<=0&&p.woundSeverity<15&&
                !p.resting&&p.fatigue<75&&p.morale>=25&&p.thirst<45&&p.hunger<45&&p.task<=0&&p.hurt<=0&&p.swing<=0&&
                !Combat&&!FireNear(p.x,p.z,ResidentHeatRadius)&&!ProvisionThreat(p)&&p.clothingGrime>=40&&ClothesWaterSurplus;
        }
        void CancelResidentWash(Resident p)
        {
            if(p.washState!=0)p.washRetry=MealNow+12;
            p.washState=p.washHome=p.washFixture=0;p.washUntil=0;
        }
        Parcel WashHouse=>Current==camp?shelter:Current.house;
        bool WashSpotValid(Resident p,Parcel house,Fitting f,float x,float z)
        {
            return CleanClothesFixture(f)&&f.house==house&&house.items.Contains(f)&&
                UnderHomeRoof(house,x,z)&&WaterHomeAccess(p,house)&&WaterBreakSpot(p,x,z)&&
                Distance(x,z,f.X,f.Z)<1.65f&&house.Sight(x,z,f.X,f.Z)&&
                !camp.people.Exists(q=>q!=p&&q.washState!=0&&q.washHome==Current.id&&
                    (q.washFixture==f.id||Distance(q.washX,q.washZ,x,z)<.9f));
        }
        bool PlanResidentWash(Resident p)
        {
            var house=WashHouse;if(house==null||!WaterHomeAccess(p,house))return false;
            Fitting selected=null;float sx=0,sz=0,best=float.MaxValue;
            foreach(var f in house.items)
            {
                if(!CleanClothesFixture(f))continue;
                for(int i=0;i<8;i++)
                {
                    float angle=(i+p.id%8)*(float)Math.PI/4;
                    float x=f.X+1.12f*(float)Math.Cos(angle),z=f.Z+1.12f*(float)Math.Sin(angle),score=p.Gap(x,z);
                    if(score>=best||!WashSpotValid(p,house,f,x,z)||!RainRestReachable(p,x,z))continue;
                    selected=f;sx=x;sz=z;best=score;
                }
            }
            if(selected==null)return false;
            p.washState=1;p.washHome=Current.id;p.washFixture=selected.id;p.washX=sx;p.washZ=sz;p.washUntil=MealNow+36;p.waitRoute=0;
            return true;
        }
        bool TryResidentWash(Resident p,float dt,bool remote)
        {
            if(!ClothesWashEligible(p,remote)){CancelResidentWash(p);return false;}
            if(p.washState==0)
            {
                if(p.washRetry>MealNow)return false;
                if(!PlanResidentWash(p)){p.washRetry=MealNow+12;return false;}
            }
            var house=WashHouse;var f=house?.items.Find(o=>o.id==p.washFixture);
            if(p.washHome!=Current.id||!WashSpotValid(p,house,f,p.washX,p.washZ))
            {CancelResidentWash(p);return false;}
            if(p.washState==1)
            {
                if(MealNow>=p.washUntil){CancelResidentWash(p);return false;}
                if(p.Gap(p.washX,p.washZ)>.60f)
                {
                    p.activity="Seeking wash fixture";Walk(p,p.washX,p.washZ,dt,.43f);
                    if(p.activity=="Route blocked")CancelResidentWash(p);
                    return true;
                }
                if(p.Gap(f.X,f.Z)>1.95f||!UnderHomeRoof(house,p.x,p.z)||!house.Sight(p.x,p.z,f.X,f.Z))
                {CancelResidentWash(p);return false;}
                p.washState=2;p.washUntil=MealNow+8;
            }
            if(p.Gap(f.X,f.Z)>1.95f||p.Gap(p.washX,p.washZ)>.72f||!house.Sight(p.x,p.z,f.X,f.Z))
            {CancelResidentWash(p);return false;}
            p.activity="Washing clothes";p.faceX=f.X-p.x;p.faceZ=f.Z-p.z;
            if(MealNow<p.washUntil)return true;
            // Charge once, only after actual uninterrupted local wash, and
            // never touch the protected clean drinking-water reserve.
            if(!ClothesWaterSurplus){CancelResidentWash(p);return false;}
            if(Current.water>0)Current.water--;
            else if(!Stores.Take(Item.Water)){CancelResidentWash(p);return false;}
            p.clothingGrime=ValidPercent(p.clothingGrime-65);
            CancelResidentWash(p);p.activity="Clothes cleaned";return true;
        }
    }
}
