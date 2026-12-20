using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Parcel
    {
        public const int ZooAnnex=71, ZooLion=15483, ZooChimp=15484, ZooBear=15485, ZooDeer=15486, ZooSnake=15487, ZooHealthyDeer=15488;
        public const string AnnexLog="Predator incident ledger", AnnexControl="Habitat release console", AnnexPredators="Predator house gate", AnnexWoodland="Woodland gate";
        internal static void AddZooAnnex(List<Parcel> all)
        {
            var h=new Parcel{id=ZooAnnex,name="Greywood Wildlife Park • Predator and woodland habitats",x=-95,z=127,w=7.8f,d=7.1f,zone=County.Zone(-95,127),plan=Plan.Office,
                clue="Read the habitat ledger and restore the annex breaker. The east woodland gate is independent of the predator house."};
            float split=h.Divider-h.z;
            void W(float a,float b,float width,float depth)=>h.walls.Add(new Block(h.x+a,h.z+b,width,depth));
            Fitting Put(Fixture k,float a,float b,string label=null,Item loot=Item.Food,int count=0,float high=0,int yaw=0)
            {var f=h.Install(k,a,b,yaw,loot,count,high);f.label=label;return f;}
            foreach(int side in new[]{-1,1})
            {
                W(side*h.w,0,.19f,h.d*2); W(side*(h.w+1)*.5f,-h.d,h.w-1,.2f);
                W(side*(h.w+1)*.5f,h.d,h.w-1,.2f);
                float half=h.w*.5f-1;
                W(side*half*.5f,split,half,.2f);
                W(side*(h.w-half*.5f),split,half,.2f);
                Put(Fixture.InnerDoor,side*h.w*.5f,split,side<0?AnnexPredators:AnnexWoodland).state.locked=true;
            }
            W(0,(split+h.d-1.35f)*.5f,.19f,h.d-1.35f-split);
            Put(Fixture.Door,0,-h.d,"Annex visitor entrance");
            Put(Fixture.Door,0,h.d,"Keeper back exit");
            Put(Fixture.Note,-1.53f,-h.d+2.1f,AnnexLog,high:1.13f);
            Put(Fixture.Panel,h.w-.22f,-h.d+1.75f,"Annex breaker",high:1.12f,yaw:-90).state.on=false;
            Put(Fixture.Desk,-h.w+1.22f,-h.d+1.51f,"Keeper desk",Item.Journal,1,yaw:90);
            Put(Fixture.Computer,-h.w+1.22f,-h.d+1.51f,AnnexControl,high:.86f,yaw:90);
            Put(Fixture.Case,-h.w+.76f,h.d-1.06f,"Primate rescue first aid",Item.Kit,2,yaw:90);
            Put(Fixture.Box,h.w-.72f,h.d-1.16f,"Woodland feed store",Item.Food,5,yaw:-90);
            Put(Fixture.Tools,1.52f,h.d-.91f,"Maintenance supplies",Item.Parts,3);
            Put(Fixture.Wardrobe,-h.w+.62f,split+2.26f,"Predator keeper locker",Item.Coat,1,yaw:90);
            h.grounds.Add(new Block(h.x-5,h.z+4.48f,.94f,.94f));
            h.grounds.Add(new Block(h.x+4.9f,h.z+4.6f,1.13f,.74f));
            all.Add(h);
        }
    }

    public sealed partial class Expedition
    {
        public bool zooAnnexLog,zooAnnexRelease;
        internal bool ZooAnnexAction(Fitting o,string action)
        {
            var h=o.house;
            if(h?.id!=Parcel.ZooAnnex)return false;
            string line;
            if(action=="Inspect" && o.label==Parcel.AnnexLog)
            {
                zooAnnexLog=true;
                line="Keeper notes • Infected cats and primates occupy the west house. Not every deer in the woodland is infected.";
            }
            else if(action=="Inspect" && o.label==Parcel.AnnexControl)
            {
                if(!h.Power)line="The annex breaker is off.";
                else if(!zooAnnexLog)line="Read the predator incident ledger first.";
                else{zooAnnexRelease=true;line="Independent enclosure releases enabled • The service exit is beyond the pens.";}
            }
            else if(action=="Release" && o.label is Parcel.AnnexPredators or Parcel.AnnexWoodland)
            {
                if(!h.Power || !zooAnnexRelease)line="Restore power and authorize this gate first.";
                else
                {
                    o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
                    Noise(o.X,o.Z,12,"door");line=o.label+" open";
                }
            }
            else return false;
            Tell(line);LogEntry(line);return true;
        }
        internal void ZooAnnexOccupants(Parcel h)
        {
            if(h.id!=Parcel.ZooAnnex || surveyed.Contains(h.id))return;
            surveyed.Add(h.id);
            void Put(int key,int species,int group,float x0,float z0,int hp,bool healthy=false)
            {
                for(int i=0;i<25;i++)
                {
                    float x=h.x+x0+((i+12)%5-2)*.37f,z=h.z+z0+((i+12)/5%5-2)*.37f;
                    if(!h.Contains(x,z) || h.Room(x,z)!=group || !Free(x,z) || Revealed(h,x,z) || Range(x,z)<2.9f ||
                       enemies.Exists(e=>e.hp>0 && e.level==level && Distance(e.x,e.z,x,z)<1.12f))continue;
                    enemies.Add(new Infected(key,x,z,species is 3 or 5){zooAnimal=species,zooHealthy=healthy,level=level,
                        hp=hp,brute=species==6,crawler=species==7,cooldown=1.13f,
                        injury=healthy || species==3?Affliction.Normal:Affliction.Ambush});
                    break;
                }
            }
            Put(Parcel.ZooLion,4,1,-3.16f,2.65f,112);
            Put(Parcel.ZooChimp,5,1,-5.7f,4.7f,56);
            Put(Parcel.ZooSnake,7,1,-1.54f,5.13f,37);
            Put(Parcel.ZooBear,6,2,4.56f,4.05f,153);
            Put(Parcel.ZooDeer,3,2,3.2f,2.46f,63);
            Put(Parcel.ZooHealthyDeer,3,2,6.2f,5.5f,61,true);
        }
        bool AnimalBehavior(Infected e,float dt,float range)
        {
            if(WildAnimalBehavior(e,dt,range))return true;
            if(e.zooHealthy)
            {
                if(range<5.8f && range>.001f)
                {
                    float speed=3.1f*dt/range;
                    float a=(e.x-X)*speed,b=(e.z-Z)*speed;
                    if(Free(e.x+a,e.z))e.x+=a;
                    if(Free(e.x,e.z+b))e.z+=b;
                }
                e.intent=Intent.Idle;e.wind=0;
                return true;
            }
            if(e.zooAnimal==6 && e.intent==Intent.Hunt && e.cooldown<=0)
            {
                foreach(var o in local)
                {
                    if(!o.Passage || !o.Solid || o.state.locked || Distance(e.x,e.z,o.X,o.Z)>1.24f)continue;
                    if(o.state.boarded)o.state.boarded=false;
                    else{o.state.broken=true;o.state.open=true;}
                    Changed(o);
                    // Defer the full geometry refresh until Think has finished iterating enemies.
                    lastX=lastZ=999;e.cooldown=1.7f;
                    Sound?.Invoke("crash",o.X,o.Z);break;
                }
            }
            return false;
        }
    }
}
