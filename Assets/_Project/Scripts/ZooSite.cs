using System;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class Parcel
    {
        public const int Zoo=68, ZooWolfOne=15480, ZooWolfTwo=15481, ZooCrocodile=15482;
        public const string ZooLog="Keeper incident log", ZooControl="Habitat gate controls",
            ZooFeeder="Feeding intercom", ZooWolfGate="Wolf quarantine gate",
            ZooPoolGate="Water habitat gate", ZooServiceDoor="Keeper service exit";

        internal static void AddZoo(List<Parcel> all)
        {
            var h=new Parcel{id=Zoo,name="Greywood Wildlife Park",x=-74,z=130,w=8.25f,d=7.2f,
                zone=County.Zone(-74,130),plan=Plan.Office,
                clue="The last keeper split power between quarantine and the pool. Read the office log before opening either habitat."};
            float split=h.Divider-h.z;
            void Wall(float x,float z,float width,float depth)=>h.walls.Add(new Block(h.x+x,h.z+z,width,depth));
            Fitting Put(Fixture kind,float x,float z,string label=null,int yaw=0,Item loot=Item.Food,int stock=0,float height=0)
            {
                var item=h.Install(kind,x,z,yaw,loot,stock,height);
                item.label=label;return item;
            }
            void FenceWing(int side,string title)
            {
                float span=h.w/2-1;
                Wall(side*span/2,split,span,.2f);
                Wall(side*(h.w-span/2),split,span,.2f);
                Put(Fixture.InnerDoor,side*h.w/2,split,title).state.locked=true;
            }

            Wall(-h.w,0,.2f,2*h.d);
            // The service exit is a second way out through the keeper side of the lobby.
            const float sideDoor=-2.48f;
            Wall(h.w,(-h.d+sideDoor-1)/2,.2f,sideDoor-1+h.d);
            Wall(h.w,(sideDoor+1+h.d)/2,.2f,h.d-sideDoor-1);
            Wall(0,h.d,2*h.w,.2f);
            foreach(int side in new[]{-1,1})Wall(side*(h.w+1)/2,-h.d,h.w-1,.2f);
            Wall(0,(split+h.d)/2,.2f,h.d-split);
            FenceWing(-1,ZooWolfGate);FenceWing(1,ZooPoolGate);

            Put(Fixture.Door,0,-h.d,"Visitor entrance");
            Put(Fixture.Door,h.w,sideDoor,ZooServiceDoor,90);
            Put(Fixture.Note,-1.45f,-h.d+1.65f,ZooLog,height:1.05f);
            Put(Fixture.Panel,h.w-.23f,-h.d+1.4f,"Habitat breaker",-90,height:1.17f).state.on=false;
            Put(Fixture.Desk,-h.w+1.37f,-3f,"Keeper reception",90,Item.Journal,1);
            Put(Fixture.Computer,-h.w+1.37f,-3f,ZooControl,90,height:.85f);
            Put(Fixture.Desk,-2.75f,-1.28f,"Feeding station",0,Item.Cell,2);
            Put(Fixture.Computer,-2.75f,-1.28f,ZooFeeder,0,height:.85f);
            Put(Fixture.Medicine,h.w-1.05f,-.84f,"Visitor first aid",-90,Item.Bandage,2);
            Put(Fixture.Lamp,h.w-.48f,-h.d+2.66f,"Ticket office lamp");
            Put(Fixture.Sofa,2.30f,-4.16f,"Broken waiting bench");
            Put(Fixture.Case,-h.w+.89f,h.d-1.10f,"Quarantine vet kit",90,Item.Kit,2);
            Put(Fixture.Tools,-1.10f,h.d-1.26f,"Gate repair kit",180,Item.Hammer,1);
            Put(Fixture.Cupboard,-h.w+.83f,split+2.32f,"Keeper supplies",90,Item.Water,3);
            Put(Fixture.Box,h.w-.83f,h.d-1.12f,"Emergency filtration supplies",-90,Item.Parts,3);
            Put(Fixture.Case,1.55f,h.d-.87f,"Habitat utility torch",180,Item.Torch,1);
            Put(Fixture.Sink,h.w-.85f,split+2.51f,"Service basin",-90,Item.Water,2);
            // Low habitat scenery is real cover, with a route on each side.
            h.grounds.Add(new Block(h.x-5.85f,h.z+4.33f,.93f,1.15f));
            h.grounds.Add(new Block(h.x+5.25f,h.z+4.74f,1.5f,1.28f));
            all.Add(h);
        }
    }

    public sealed partial class Expedition
    {
        public bool zooKeeperRead,zooReleaseOnline;
        public float zooFeedNext;

        internal bool ZooAction(Fitting o,string action)
        {
            var h=o.house;
            if(h?.id!=Parcel.Zoo)return false;
            string message;
            if(action=="Inspect" && o.label==Parcel.ZooLog)
            {
                zooKeeperRead=true;
                message="Keeper log • Wolves shelter in quarantine. Something is still in the water exhibit. The east staff door bypasses both gates.";
            }
            else if(action=="Inspect" && o.label==Parcel.ZooControl)
            {
                if(!h.Power)message="No power • Restore the habitat breaker in the ticket office";
                else if(!zooKeeperRead)message="Operator notes needed • Read the keeper log by the entrance";
                else
                {
                    if(!zooReleaseOnline)Noise(o.X,o.Z,11,"interference");
                    zooReleaseOnline=true;
                    message="Individual gate controls enabled • Open only the habitat you intend to enter";
                }
            }
            else if(action=="Inspect" && o.label==Parcel.ZooFeeder)
            {
                float clock=day*1440+minutes;
                if(!h.Power)message="Feeding intercom is dark • Restore the habitat breaker";
                else if(clock<zooFeedNext)message="The intercom is cooling down";
                else
                {
                    zooFeedNext=clock+25;
                    Sound?.Invoke("interference",h.x-6.4f,h.z+6.15f);
                    foreach(var animal in enemies)
                    {
                        if(animal.hp<=0 || animal.level!=level || animal.zooAnimal!=1 ||
                            !h.Contains(animal.x,animal.z) || animal.intent==Intent.Hunt)continue;
                        if(animal.Hidden){animal.injury=Affliction.Normal;animal.cooldown=Math.Max(animal.cooldown,.9f);}
                        animal.tx=h.x-6.4f;animal.tz=h.z+6.15f;
                        animal.intent=Intent.Investigate;animal.memory=9;animal.pathDelay=0;
                    }
                    message="Feeding call plays at the back of quarantine • It won't distract an animal already on your trail";
                }
            }
            else if(action=="Release" && (o.label==Parcel.ZooWolfGate || o.label==Parcel.ZooPoolGate))
            {
                if(!h.Power || !zooReleaseOnline)message="Gate locked • Restore power and inspect the habitat gate controls";
                else
                {
                    o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
                    Noise(o.X,o.Z,11,"door");
                    message=o.label==Parcel.ZooWolfGate?"Quarantine open • Watch the pack and keep the approach clear":
                        "Water exhibit open • Do not mistake still water for an empty pen";
                }
            }
            else return false;
            Tell(message);LogEntry(message);return true;
        }

        internal void ZooOccupants(Parcel floor)
        {
            if(floor?.id!=Parcel.Zoo || surveyed.Contains(floor.id))return;
            surveyed.Add(floor.id);
            void Place(int id,int animal,float preferredX,float preferredZ,int hp)
            {
                for(int i=0;i<25;i++)
                {
                    int sample=(i+12)%25;
                    float x=floor.x+preferredX+(sample%5-2)*.42f,z=floor.z+preferredZ+(sample/5-2)*.42f;
                    if(!floor.Contains(x,z) || floor.Room(x,z)!=(animal==1?1:2) || !Free(x,z) ||
                        Revealed(floor,x,z) || Range(x,z)<3 ||
                        enemies.Exists(e=>e.level==level && e.hp>0 && Distance(x,z,e.x,e.z)<1.15f))continue;
                    var spawned=new Infected(id,x,z,animal==1){level=level,zooAnimal=animal,hp=hp,cooldown=1.1f,
                        injury=animal==2 || id==Parcel.ZooWolfOne?Affliction.Ambush:Affliction.Normal,
                        crawler=animal==2};
                    enemies.Add(spawned);return;
                }
            }
            Place(Parcel.ZooWolfOne,1,-4.17f,3.38f,58);
            Place(Parcel.ZooWolfTwo,1,-6.18f,5.12f,52);
            Place(Parcel.ZooCrocodile,2,4.15f,3.38f,91);
        }
    }
}
