using System;
using System.Collections.Generic;

namespace Greywood
{
    public static class DuskWatch
    {
        public const int Cottage=190, Cache=Cottage*100+95, Chime=Cottage*100+96, EventKey=16259, First=16251;
        public const float X=-108, Z=-86.4f;
        public const string ChimeLabel="Wind chime",CacheLabel="Signal keeper's reserve";
        public static void Install(List<Parcel> parcels)
        {
            var h=parcels.Find(p=>p.id==Cottage);
            if(h==null)return;
            h.items.Add(new Fitting{id=Cache,house=h,kind=Fixture.Box,label=CacheLabel,
                x=h.x+h.w-.95f,z=h.z-h.d+.95f,yaw=90,loot=Item.Cell,state=new Change{id=Cache,stock=0}});
            // Low-range interaction from the entry; chime visibly hangs just outside.
            h.items.Add(new Fitting{id=Chime,house=h,kind=Fixture.Radio,label=ChimeLabel,
                x=h.x+1.28f,z=h.z-h.d+.18f,height=1.23f,state=new Change{id=Chime,stock=0}});
        }
    }

    public sealed partial class Expedition
    {
        public float duskChimeDelay;
        public bool DuskWatchSeen=>surveyed.Contains(DuskWatch.EventKey);
        public Fitting DuskWatchCache=>ByKey(DuskWatch.Cottage)?.items.Find(o=>o.id==DuskWatch.Cache);
        public Fitting DuskWatchChime=>ByKey(DuskWatch.Cottage)?.items.Find(o=>o.id==DuskWatch.Chime);
        public bool DuskWatchClattering=>DuskWatchSeen && DuskWatchChime is Fitting chime && !chime.state.spent;
        public bool DuskWatchSupplies=>DuskWatchSeen && DuskWatchCache is Fitting cache &&
            cache.state.stock>0 && !cache.state.removed;
        void DuskWatchTravel(float dt)
        {
            if(level!=0 || !scares || Range(DuskWatch.X,DuskWatch.Z)>29)return;
            if(DuskWatchClattering)
            {
                duskChimeDelay-=dt;
                if(duskChimeDelay<=0)
                {
                    duskChimeDelay=6.6f;
                    Noise(DuskWatch.X+1.3f,DuskWatch.Z,12.5f,"chime");
                }
                return;
            }
            if(DuskWatchSeen || inside!=null || Combat || Raining || minutes<1080 || minutes>=1260 ||
               Range(DuskWatch.X,DuskWatch.Z)<15 || enemies.Count>508 ||
               DuskWatchCache is not Fitting cache || cache.state.removed ||
               DuskWatchChime is not Fitting chime)return;
            var posts=new (float x,float z)[2];
            for(int i=0;i<posts.Length;i++)
            {
                float ax=DuskWatch.X+(i==0?-7.5f:7.2f),az=DuskWatch.Z-5.2f+i*2.4f;
                bool found=false;
                for(int k=0;k<29;k++)
                {
                    float r=k*.16f,px=ax+r*(float)Math.Cos(k*2.4f),pz=az+r*(float)Math.Sin(k*2.4f);
                    if(Range(px,pz)<13.8f || !Free(px,pz) ||
                        enemies.Exists(e=>e.level==0 && e.hp>0 && Distance(px,pz,e.x,e.z)<1.1f))continue;
                    posts[i]=(px,pz);found=true;break;
                }
                if(!found)return;
            }
            surveyed.Add(DuskWatch.EventKey);
            cache.state.stock=3;cache.state.searched=false;Changed(cache);
            chime.state.spent=false;Changed(chime);
            duskChimeDelay=3.5f;
            for(int i=0;i<posts.Length;i++)
            {
                var e=new Infected(DuskWatch.First+i,posts[i].x,posts[i].z)
                {
                    tx=DuskWatch.X+1.3f,tz=DuskWatch.Z,intent=Intent.Investigate,memory=8
                };
                enemies.Add(e);
            }
            Sound?.Invoke("chime",DuskWatch.X+1.3f,DuskWatch.Z);
            Milestone("Last Light • A chime is drawing infected");
            LogEntry("An amber lamp is on at Fallow cottage. The chime is inside reach of the entry. Quiet it or lure the walkers away before searching for batteries.");
        }

        bool DuskWatchAction(Fitting o,string action)
        {
            if(o.id==DuskWatch.Cache && action=="Inspect")
            {
                Tell(o.state.stock>0?"Three battery cells from the signal keeper.":"The signal keeper's reserve is empty.");
                return true;
            }
            if(o.id!=DuskWatch.Chime)return false;
            if(action=="Muffle chime" && DuskWatchClattering)
            {
                o.state.spent=true;Changed(o);
                LogEntry("Last Light • The chime is muffled");
                Tell("Chime muffled • Nearby infected may still be searching");
            }
            else if(action=="Inspect")
                Tell(o.state.spent?"The metal tubes are tied with a scrap of cloth.":"Wind knocks the metal tubes together.");
            return true;
        }

        public void RestoreDuskWatch()
        {
            if(!(duskChimeDelay>=-2 && duskChimeDelay<=7))duskChimeDelay=0;
        }
    }
}

