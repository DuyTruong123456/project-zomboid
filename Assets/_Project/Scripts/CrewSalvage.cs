using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        // The encoded cache number is 1..7. Zero keeps old resident saves compatible.
        public bool CacheAvailable(int i)=>i>=0 && i<caches.Length && (camp.salvage&(1<<i))==0;
        public static (int wood,int parts,int seeds) CacheLoot(int i)=>(i is 0 or 2?5:1,i is 1 or 4 or 5?4:1,i==3?12:i==0?5:0);

        static bool CarryCache(Pack pack,int i)
        {
            var loot=CacheLoot(i);
            if(pack.Load+loot.wood*Pack.Weight[(int)Item.Wood]+loot.parts*Pack.Weight[(int)Item.Parts]>pack.limit)return false;
            int free=0,woodRoom=0,partRoom=0;
            for(int k=0;k<pack.counts.Length;k++)
            {
                int n=pack.counts[k];if(n==0){free++;continue;}
                if(pack.ids[k]==(int)Item.Wood)woodRoom+=Pack.Stack(Item.Wood)-n;
                if(pack.ids[k]==(int)Item.Parts)partRoom+=Pack.Stack(Item.Parts)-n;
            }
            int woodSlots=Math.Max(0,loot.wood-woodRoom+Pack.Stack(Item.Wood)-1)/Pack.Stack(Item.Wood);
            int partSlots=Math.Max(0,loot.parts-partRoom+Pack.Stack(Item.Parts)-1)/Pack.Stack(Item.Parts);
            if(free<woodSlots+partSlots)return false;
            // The capacity check reserves all slots before changing the pack.
            pack.Add(Item.Wood,loot.wood);pack.Add(Item.Parts,loot.parts);return true;
        }
        public Resident LostCargoNear(Resident expected=null)
        {
            if(driver!=0)return null;
            return camp.people.Find(p=>(expected==null||p==expected)&&p.hp<=0 && (p.salvageLoad>0||p.courier.HasCargo) && p.level==level && Range(p.x,p.z)<2 && Clear(X,Z,p.x,p.z));
        }
        public string RecoverCrewCargo(Resident expected=null)
        {
            var p=LostCargoNear(expected);if(p==null)return "Walk up to the lost cargo";
            if(Combat)return "Lose pursuers first";
            if(p.courier.HasCargo)
            {
                string cargo=CourierCargo(p);if(!bag.Add((Item)p.courier.item,p.courier.amount))return "Pack full • courier cargo left";
                CourierIncidentCargoRecovered(p);p.courier.Clear();Milestone("Recovered "+p.Name+"’s courier cargo • "+cargo);return "Courier cargo recovered";
            }
            int i=p.salvageLoad-1;
            if(!CarryCache(bag,i))return "Make room for the whole load";
            camp.seeds+=CacheLoot(i).seeds;p.salvageLoad=0;
            Milestone("Recovered "+p.Name+"'s cargo");return "Salvage recovered";
        }
        public string CrewCargo(Resident p)
        {
            if(p.courier.HasCargo)return CourierCargo(p);
            if(p.salvageLoad<=0 || p.salvageLoad>caches.Length)return "";
            var loot=CacheLoot(p.salvageLoad-1);
            return $"{loot.wood} wood • {loot.parts} scrap • {loot.seeds} seeds";
        }
        int ChooseCache(Resident p)
        {
            int best=-1;float distance=100;
            for(int i=0;i<caches.Length;i++)
            {
                if(!CacheAvailable(i) || (p.salvageSkip&(1<<i))!=0 ||
                    camp.people.Exists(v=>v!=p && v.Active && v.joined && !v.team && v.job==Duty.Scavenger && v.salvageRun==i+1))continue;
                var a=caches[i];float d=p.Gap(a.x,a.z);
                if(d>=distance)continue;distance=d;best=i;
            }
            return best;
        }
        void CrewScavenge(Resident p,float dt,bool remote)
        {
            if(remote){p.activity=p.salvageLoad>0?"Holding cargo • return nearby":"Waiting for you nearby";return;}
            p.wait=Math.Max(0,p.wait-dt);
            if(p.wait>0)return;
            bool unsafeArea=enemies.Exists(e=>e.hp>0 && !e.zooHealthy && e.level==p.level && p.Gap(e.x,e.z)<5.5f);
            bool unwell=p.hp<40 || p.fatigue>=85 || p.resting || p.hunger>=85 || p.thirst>=85 || p.morale<15;
            var home=Current;
            if(p.salvageLoad>0 || unsafeArea || unwell)
            {
                p.task=0;
                if(unsafeArea || unwell)p.salvageRun=0;
                if(p.Gap(home.GateX,home.GateZ)>1.3f)
                {
                    p.activity=unsafeArea?"Unsafe • returning to camp":p.salvageLoad>0?"Returning with supplies":"Heading home to rest";
                    Walk(p,home.GateX,home.GateZ,dt,1.04f);return;
                }
                if(unsafeArea){p.activity="Waiting for a clear route";p.wait=2;return;}
                if(p.salvageLoad>0)
                {
                    int i=p.salvageLoad-1;
                    if(!CarryCache(Stores,i)){p.activity="Locker full • holding cargo";p.wait=2;return;}
                    camp.seeds+=CacheLoot(i).seeds;
                    p.salvageLoad=0;p.loads=Math.Min(99,p.loads+1);p.wait=2;PracticeDuty(p,Duty.Scavenger);
                    Milestone(p.Name+" delivered "+caches[i].label);p.activity="Supplies delivered";return;
                }
                p.activity="Needs care • salvage paused";p.wait=2;return;
            }
            if(home!=camp){p.salvageRun=0;p.task=0;p.activity="No nearby marked supply jobs";return;}
            if(!CacheAvailable(p.salvageRun-1))
            {
                p.salvageRun=ChooseCache(p)+1;p.task=0;
            }
            if(p.salvageRun==0)
            {
                p.task=0;
                if(p.Gap(home.GateX,home.GateZ)>1.4f){p.activity="Returning • salvage exhausted";Walk(p,home.GateX,home.GateZ,dt,1.04f);}
                else p.activity=(camp.salvage&127)==127?"All marked supplies recovered":p.salvageSkip!=0?"Routes blocked • clear and reassign":"Waiting for free supply job";
                return;
            }
            int target=p.salvageRun-1;var cache=caches[target];
            if(p.Gap(cache.x,cache.z)>1.68f)
            {
                p.task=0;p.activity="Going to "+cache.label;Walk(p,cache.x,cache.z,dt,1.4f);
                if(p.activity=="Route blocked"){p.salvageSkip|=1<<target;p.salvageRun=0;}return;
            }
            if(!Clear(p.x,p.z,cache.x,cache.z,movement:true))
            {
                p.task=0;p.activity="Cache route obstructed";Walk(p,cache.x,cache.z,dt,.68f);
                if(p.activity=="Route blocked"){p.salvageSkip|=1<<target;p.salvageRun=0;}return;
            }
            p.activity="Gathering "+cache.label;p.faceX=cache.x-p.x;p.faceZ=cache.z-p.z;
            p.task+=dt*(.70f+.21f*p.Skill(Duty.Scavenger));
            if(p.task<2.5f)return;
            // Only take the cache after physical arrival and examination. A player can
            // collect it first; the shared flag always wins.
            if(CacheAvailable(target))
            {
                camp.salvage|=1<<target;p.salvageLoad=target+1;
                Noise(p.x,p.z,6,"rustle");
                p.activity="Carrying "+cache.label;
            }
            p.salvageRun=0;p.task=0;
        }
        internal bool ValidCrewCargo()
        {
            int taken=0;
            foreach(var p in camp.people)
            {
                if(p.salvageRun<0 || p.salvageRun>caches.Length ||
                    p.salvageLoad<0 || p.salvageLoad>caches.Length)return false;
                if(p.salvageLoad>0)
                {
                    int mask=1<<(p.salvageLoad-1);
                    if(CacheAvailable(p.salvageLoad-1) || (taken&mask)!=0)return false;
                    taken|=mask;
                }
            }
            return true;
        }
    }
}
