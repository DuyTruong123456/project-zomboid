using System;
using System.Collections.Generic;

namespace Greywood
{
    // The turnout is part of the existing Bramble lodge lot; it doesn't add a door,
    // change a fixture ID, or add a navigational dependency to the main story.
    public static class Rainbreak
    {
        public const int Lodge=197, Cache=Lodge*100+95, First=16240, Count=3, EventKey=16249;
        public const float X=-108,Z=52.5f;
        public const string CacheLabel="Trail crew first aid";
        public static void Install(List<Parcel> parcels)
        {
            var h=parcels.Find(p=>p.id==Lodge);
            if(h==null)return;
            h.items.Add(new Fitting{id=Cache,house=h,kind=Fixture.Box,label=CacheLabel,
                x=h.x+h.w-.95f,z=h.z-h.d+1.12f,yaw=90,loot=Item.Antiseptic,
                state=new Change{id=Cache,stock=0}});
        }
        public static bool IsWalker(int id)=>id>=First && id<First+Count;
        public static (float x,float z) Post(int id,bool raining)
        {
            int slot=id-First;
            return raining?(X+(slot-1)*1.32f,Z-.16f*(slot%2)):(X+(slot-1)*2.5f,Z-8.7f+slot*.81f);
        }
    }

    public sealed partial class Expedition
    {
        public bool RainbreakSeen=>surveyed.Contains(Rainbreak.EventKey);
        public Fitting RainbreakCache=>ByKey(Rainbreak.Lodge)?.items.Find(f=>f.id==Rainbreak.Cache);
        public bool RainbreakSupplies=>RainbreakSeen && RainbreakCache is Fitting cache &&
            cache.state.stock>0 && !cache.state.removed;

        void RainbreakTravel()
        {
            if(level!=0 || inside!=null || !scares || !Raining || RainbreakSeen ||
               Combat || Range(Rainbreak.X,Rainbreak.Z)>26 || Range(Rainbreak.X,Rainbreak.Z)<15 ||
               enemies.Count>506 || RainbreakCache is not Fitting cache || cache.state.removed)return;
            var start=new (float x,float z)[Rainbreak.Count];
            // Pick every position before committing; don't add a partial group or spawn next to someone.
            for(int i=0;i<Rainbreak.Count;i++)
            {
                var p=Rainbreak.Post(Rainbreak.First+i,false);
                bool found=false;
                for(int n=0;n<39;n++)
                {
                    float radius=n==0?0:.35f+n*.145f;float x=p.x+radius*(float)Math.Cos(n*2.4f),
                        z=p.z+radius*(float)Math.Sin(n*2.4f);
                    if(Range(x,z)<13.8f || !Free(x,z) || County.StreetDistance(x,z)<2.7f ||
                       enemies.Exists(e=>e.level==0 && e.hp>0 && Distance(x,z,e.x,e.z)<1.1f))continue;
                    bool shared=false;
                    for(int k=0;k<i;k++)if(Distance(x,z,start[k].x,start[k].z)<1.1f){shared=true;break;}
                    if(shared)continue;
                    start[i]=(x,z);found=true;break;
                }
                if(!found)return;
            }
            surveyed.Add(Rainbreak.EventKey);
            cache.state.stock=2;cache.state.searched=false;Changed(cache);
            for(int i=0;i<Rainbreak.Count;i++)
            {
                int id=Rainbreak.First+i;
                var e=i==1?Infected.Wild(id,start[i].x,start[i].z,InfectedVariant.Wader):
                    new Infected(id,start[i].x,start[i].z);
                RainbreakShelter(e);
                enemies.Add(e);
            }
            Milestone("Rainbreak turnout • Walkers heading for cover");
            LogEntry("A trail-crew lamp is on at Bramble lodge. There is first aid inside. The shelter's open sides make a noisy distraction possible.");
            StartRainMission();
        }

        bool RainbreakClue(Fitting o)
        {
            if(o.id!=Rainbreak.Cache)return false;
            Tell(o.state.stock>0?"The trail crew left antiseptic inside.":"The trail-crew crate is empty.");
            return true;
        }

        void RainbreakShelter(Infected e)
        {
            if(!Rainbreak.IsWalker(e.id) || e.intent!=Intent.Idle || e.heardWeight>.4f ||
                Distance(e.x,e.z,Rainbreak.X,Rainbreak.Z)>17)return;
            var target=Rainbreak.Post(e.id,Raining);
            if(!Free(target.x,target.z) || Distance(e.x,e.z,target.x,target.z)<.7f)return;
            e.tx=target.x;e.tz=target.z;e.memory=12;e.intent=Intent.Investigate;e.pathDelay=0;
            e.ResetSweep();
        }
    }
}

