using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public const float ScrapFlight=.48f;
        public float scrapFlight,scrapFromX,scrapFromZ,scrapToX,scrapToZ;
        public int scrapFloor;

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

