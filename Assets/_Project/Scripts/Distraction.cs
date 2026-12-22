using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public const float ScrapFlight=.48f;
        public float scrapFlight,scrapFromX,scrapFromZ,scrapToX,scrapToZ;
        public int scrapFloor;
        [NonSerialized] public float chargeFlash,chargeX,chargeZ;
        [NonSerialized] public int chargeFloor;
        public const float ChargePulseRadius=2.7f;

        // Fictional consumable: abstract game-only pulse, never a crafting recipe.
        public bool TossSignalCharge(float x,float z)
        {
            if(health<=0 || driver!=0 || boarding!=0 || HandsBusy || switching>0 || reloading>0 || weaponDelay>0 || scrapFlight>0)return false;
            if(bag.Count(Item.SignalCharge)==0){Tell("No signal charge");return false;}
            if(float.IsNaN(x)||float.IsNaN(z)||float.IsInfinity(x)||float.IsInfinity(z))return false;
            float distance=Range(x,z);if(distance<2f){Tell("No clear place to throw");return false;}
            float reach=Math.Min(distance,7.5f),scale=reach/distance;
            float tx=X+(x-X)*scale,tz=Z+(z-Z)*scale;
            if(Math.Abs(tx)>County.Edge-.15f || Math.Abs(tz)>County.Edge-.15f || !Clear(X,Z,tx,tz)){Tell("No clear place to throw");return false;}
            if(!bag.Take(Item.SignalCharge))return false;
            chargeX=tx;chargeZ=tz;chargeFloor=level;chargeFlash=.85f;weaponDelay=1.1f;
            Noise(tx,tz,26,"pulse");
            foreach(var e in enemies)
            {
                if(e.hp<=0 || e.level!=level || e.wildDeer || e.zooAnimal!=0 || e.stair.InFlight || Distance(tx,tz,e.x,e.z)>ChargePulseRadius || !Clear(tx,tz,e.x,e.z))continue;
                e.stagger=2.1f;e.wind=0;e.hp-=e.armored?24:42;
                if(e.hp<=0){e.intent=Intent.Dead;kills++;RecordAmbientDeath(e);}
                else Sound?.Invoke("hit",e.x,e.z);
            }
            Tell("Signal charge discharged");return true;
        }

        public bool TossScrap(float x,float z)
        {
            if(health<=0 || driver!=0 || boarding!=0 || HandsBusy || switching>0 ||
               reloading>0 || weaponDelay>0 || scrapFlight>0)return false;
            if(float.IsNaN(x) || float.IsNaN(z) || float.IsInfinity(x) || float.IsInfinity(z))return false;
            if(bag.Count(Item.Parts)==0){Tell("No scrap to toss");return false;}
            float distance=Range(x,z);
            if(distance<1.4f){Tell("Aim a little farther away");return false;}
            float dx=(x-X)/distance,dz=(z-Z)/distance;
            float chosen=0;
            distance=Math.Min(distance,8.8f);
            for(float reach=.25f;reach<=distance+.005f;reach+=.25f)
            {
                float px=X+dx*reach,pz=Z+dz*reach;
                if(Math.Abs(px)>County.Edge-.15f || Math.Abs(pz)>County.Edge-.15f ||
                   !Clear(X,Z,px,pz))break;
                chosen=reach;
            }
            if(chosen<1.4f){Tell("No clear place to land the scrap");return false;}
            if(!bag.Take(Item.Parts))return false;
            scrapFromX=X;scrapFromZ=Z;scrapToX=X+dx*chosen;scrapToZ=Z+dz*chosen;
            scrapFloor=level;scrapFlight=ScrapFlight;
            weaponDelay=.27f;
            Sound?.Invoke("draw",X,Z);
            Tell("Scrap in the air • listen for the landing");
            return true;
        }

        void TickScrap(double seconds)
        {
            chargeFlash=Math.Max(0,chargeFlash-(float)seconds);
            if(scrapFlight<=0)return;
            scrapFlight=Math.Max(0,scrapFlight-(float)seconds);
            if(scrapFlight>0 || scrapFloor!=level)return;
            bool wet=level==0 && PondWet(scrapToX,scrapToZ);
            // A loud metal landing travels farther than a splash; both originate at the landing point.
            Noise(scrapToX,scrapToZ,wet?7.4f:15.6f,wet?"splash":"clatter");
        }

        public void RestoreScrap()
        {
            if(!(scrapFlight>=0 && scrapFlight<=ScrapFlight &&
                Math.Abs(scrapFromX)<=County.Edge && Math.Abs(scrapFromZ)<=County.Edge &&
                Math.Abs(scrapToX)<=County.Edge && Math.Abs(scrapToZ)<=County.Edge &&
                Distance(scrapFromX,scrapFromZ,scrapToX,scrapToZ)<=9 &&
                (scrapFloor==0 || ByKey(scrapFloor)!=null)))scrapFlight=0;
        }
    }
}

