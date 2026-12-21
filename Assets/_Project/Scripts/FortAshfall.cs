using System;
using System.Collections.Generic;
namespace Greywood
{
    // Entirely fictional abandoned evacuation compound; ordinary survival
    // supplies and humanitarian logs, not real-world equipment or procedures.
    public static class FortAshfall
    {
        public const float Left=-202,Right=-158,South=-90,North=-48,CenterX=-180,CenterZ=-69;
        public const int Encounter=16559,FirstInfected=16550,InfectedCount=6;
        public static bool Contains(float x,float z)=>x>Left&&x<Right&&z>South&&z<North;
        public static readonly Block[] Fence={
            new Block(-192,South,20,.22f),new Block(-168,South,20,.22f),
            new Block(-192,North,20,.22f),new Block(-168,North,20,.22f),
            new Block(Left,-81.5f,.22f,17),new Block(Left,-56.5f,.22f,17),
            new Block(Right,-81.5f,.22f,17),new Block(Right,-56.5f,.22f,17)};
        public static readonly (float x,float z,InfectedVariant kind,bool runner)[] Occupants={
            (-184,-76,InfectedVariant.Classic,false),(-176,-72,InfectedVariant.Listener,false),
            (-196,-70.7f,InfectedVariant.Classic,true),(-188,-52.3f,InfectedVariant.Classic,false),
            (-164,-70.7f,InfectedVariant.WardDrifter,false),(-174,-52.3f,InfectedVariant.Classic,false)};
    }
    public sealed partial class Parcel
    {
        public const int MilitaryCheckpoint=75,MilitaryBarracks=76,MilitaryAidStore=77;
        public const string MilitaryLedger="Checkpoint evacuation ledger",MilitaryTerminal="Checkpoint report terminal",
            MilitaryRollCall="Barracks roll call",MilitaryAidLog="Aid inventory log";
        public bool MilitarySite=>id is MilitaryCheckpoint or MilitaryBarracks or MilitaryAidStore;
        public string MilitaryRoomName=>id==MilitaryCheckpoint?"Evacuation checkpoint":id==MilitaryBarracks?"Barracks":"Aid and stores";
        internal static void AddMilitaryZone(List<Parcel> all)
        {
            var gate=MilitaryBuilding(MilitaryCheckpoint,"Fort Ashfall • Evacuation checkpoint",-180,-82,4.6f,3.6f);
            gate.grounds.AddRange(FortAshfall.Fence);all.Add(gate);
            all.Add(MilitaryBuilding(MilitaryBarracks,"Fort Ashfall • Barracks",-191,-62,7,6));
            all.Add(MilitaryBuilding(MilitaryAidStore,"Fort Ashfall • Aid and stores",-169,-62,6.5f,6));
        }
        static Parcel MilitaryBuilding(int id,string name,float x,float z,float w,float d)
        {
            var h=new Parcel{id=id,name=name,x=x,z=z,w=w,d=d,zone=County.Zone(x,z),plan=Plan.Office};
            void Wall(float a,float b,float width,float depth)=>h.walls.Add(new Block(x+a,z+b,width,depth));
            Fitting Put(Fixture k,float a,float b,string label=null,Item loot=Item.Food,int stock=0,float height=0,int yaw=0)
            {var o=h.Install(k,a,b,yaw,loot,stock,height);o.label=label;return o;}
            foreach(int side in new[]{-1,1})
            {
                Wall(side*w,0,.2f,d*2);
                Wall(side*(w+1)*.5f,-d,w-1,.2f);
                Wall(side*(w+.78f)*.5f,d,w-.78f,.2f);
            }
            Put(Fixture.Door,0,-d);Put(Fixture.Window,0,d);
            Put(Fixture.Panel,w-.22f,-d+1.12f,"Fort breaker",height:1.15f,yaw:-90).state.on=false;
            if(id==MilitaryCheckpoint)
            {
                h.clue="A torn evacuation ledger says families waited here. The barracks and aid store hold the last records.";
                Put(Fixture.Note,-w+.22f,-d+1.15f,MilitaryLedger,height:1.14f,yaw:90);
                Put(Fixture.Desk,-w+1.25f,d-1.05f,"Checkpoint desk",Item.Journal,1,yaw:180);
                Put(Fixture.Computer,-w+1.25f,d-1.05f,MilitaryTerminal,height:.86f,yaw:180);
                Put(Fixture.Chair,-w+1.25f,d-2.05f,yaw:180);
                Put(Fixture.Cupboard,w-.65f,d-1.05f,"Evacuation pantry",Item.Food,2,yaw:-90);
                Put(Fixture.Lamp,w-.52f,d-2.2f);
            }
            else if(id==MilitaryBarracks)
            {
                h.clue="Bunks are empty and personal bags were left behind. The roll call ends before the convoy arrived.";
                Put(Fixture.Note,-w+.22f,-d+1.2f,MilitaryRollCall,height:1.14f,yaw:90);
                foreach(int side in new[]{-1,1})for(int i=0;i<3;i++)
                    Put(Fixture.Bed,side*(w-1),-2.6f+i*2.3f,"Barracks bunk",yaw:side==1?-90:90);
                Put(Fixture.Cupboard,-2.4f,d-.75f,"Barracks rations",Item.Food,3,yaw:180);
                Put(Fixture.Box,2.4f,d-.75f,"Barracks water",Item.Water,3,yaw:180);
                Put(Fixture.Wardrobe,w-.65f,-d+1.5f,"Barracks bedding",Item.Cloth,3,yaw:-90);
                Put(Fixture.Desk,-w+2.9f,-d+.65f,"Personal effects",Item.Journal,1);
                Put(Fixture.Lamp,-w+.55f,d-1.2f);
            }
            else
            {
                h.clue="The aid team set aside water and bandages for evacuees. The inventory log is still on the wall.";
                Put(Fixture.Note,-w+.22f,-d+1.3f,MilitaryAidLog,height:1.14f,yaw:90);
                Put(Fixture.Medicine,-w+.7f,-.9f,"Aid reserve",Item.Bandage,4,yaw:90);
                Put(Fixture.Case,-w+.7f,1.05f,"Sealed first-aid case",Item.Kit,1,yaw:90);
                Put(Fixture.Cupboard,-w+.7f,3.15f,"Treatment materials",Item.Cloth,3,yaw:90);
                Put(Fixture.Box,-2.3f,d-.75f,"Emergency water",Item.Water,4,yaw:180);
                Put(Fixture.Tools,2.5f,d-.75f,"Utility scrap",Item.Parts,3,yaw:180);
                Put(Fixture.Bed,w-1.1f,1.4f,"Aid cot",yaw:-90);
                Put(Fixture.Bed,w-1.1f,3.7f,"Aid cot",yaw:-90);
                Put(Fixture.Desk,w-1.45f,-d+1.25f,"Aid desk",Item.Antiseptic,2,yaw:-90);
                Put(Fixture.Lamp,w-.58f,-1.2f);
            }
            return h;
        }
    }
    public sealed partial class Expedition
    {
        public const int FortMissionTracking=20,FortMissionOpen=1,FortMissionCleared=2,FortMissionCaution=3;
        public int fortMissionStatus,fortMissionEvidence,fortMissionThreats=-1;
        Parcel FortCheckpoint=>ByKey(Parcel.MilitaryCheckpoint);
        Parcel FortBarracks=>ByKey(Parcel.MilitaryBarracks);
        Parcel FortAid=>ByKey(Parcel.MilitaryAidStore);
        Fitting FortTerminal=>FortCheckpoint?.items.Find(o=>o.label==Parcel.MilitaryTerminal);
        Fitting FortEvidence(int bit)=>bit==1?FortCheckpoint?.items.Find(o=>o.label==Parcel.MilitaryLedger):
            bit==2?FortBarracks?.items.Find(o=>o.label==Parcel.MilitaryRollCall):FortAid?.items.Find(o=>o.label==Parcel.MilitaryAidLog);
        public bool FortMissionActive=>fortMissionStatus==FortMissionOpen;
        bool FortOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!HandsBusy;
        bool FortNear(Fitting o)=>o!=null&&FortOnFoot&&o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&
            o.house.Sight(X,Z,o.X,o.Z)&&!enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&Range(e.x,e.z)<2.5f);
        public int FortThreatCount
        {
            get
            {
                int count=0;
                foreach(var e in enemies)if(e.hp>0&&!e.zooHealthy&&e.level==0&&FortAshfall.Contains(e.x,e.z))count++;
                return count;
            }
        }
        public bool FortMissionReady=>FortMissionActive&&fortMissionEvidence==7&&FortCheckpoint.Power&&FortNear(FortTerminal)&&!Combat;
        public bool FortCanFile(bool cleared)=>FortMissionReady&&(FortThreatCount==0)==cleared;
        public string FortMissionLabel=>fortMissionStatus switch
        {FortMissionOpen=>fortMissionEvidence==7?"RETURN":"Active",FortMissionCleared=>"Compound clear report filed",FortMissionCaution=>"Compound caution report filed",_=>"Unheard"};
        public string FortMissionObjective=>fortMissionEvidence switch
        {0=>"Read the evacuation checkpoint ledger",1=>"Read the barracks roll call",3=>"Read the aid inventory log",5=>"Read the barracks roll call",_=>"File the evacuation records"};
        public string FortMissionInstruction=>fortMissionStatus switch
        {
            FortMissionOpen when fortMissionEvidence!=7=>"The evacuation never finished. Read the actual barracks roll call and aid inventory log in the two remaining buildings. Move through the compound carefully; ordinary supplies are finite.",
            FortMissionOpen=>"Restore the checkpoint breaker and return to the actual report terminal with all three records. If infected remain within the compound, file a caution report; if no actual infected remain, file a clear-at-the-time report. Neither guarantees future safety.",
            FortMissionCleared=>"The records were recovered and the compound contained no living infected at filing. The buildings and supplies remain part of the world; new danger can return.",
            FortMissionCaution=>"The records were recovered but infected remained inside the compound at filing. The report preserves that warning without claiming the site is safe.",
            _=>"Discover Fort Ashfall and read the original evacuation ledger in its checkpoint to begin this optional local story."
        };
        bool InspectFortMission(Fitting o)
        {
            if(o?.house?.MilitarySite!=true)return false;
            int bit=o==FortEvidence(1)?1:o==FortEvidence(2)?2:o==FortEvidence(4)?4:0;
            if(bit==0)return false;
            if(!FortNear(o)){Tell("Approach the record safely");return true;}
            if(fortMissionStatus==0&&bit!=1){Tell("Read the checkpoint evacuation ledger first");return true;}
            if(fortMissionStatus==0)
            {
                fortMissionStatus=FortMissionOpen;
                LogEntry("Fort Ashfall evacuation records discovered");
            }
            if(FortMissionActive&&(fortMissionEvidence&bit)==0)
            {
                fortMissionEvidence|=bit;
                LogEntry(bit==1?"Evacuation checkpoint ledger recorded":bit==2?"Barracks roll call recorded":"Aid inventory log recorded");
            }
            Tell(bit==1?"Evacuation checkpoint ledger recorded":bit==2?"Barracks roll call recorded":"Aid inventory log recorded");return true;
        }
        public bool TrackFortMission()
        {
            if(!FortMissionActive)return false;tracking=FortMissionTracking;pin=-1;ClearGuide();return true;
        }
        public bool FortMissionDestination(out float x,out float z)
        {
            x=z=0;if(!FortMissionActive)return false;
            Fitting target=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                (fortMissionEvidence&2)==0?FortEvidence(2):(fortMissionEvidence&4)==0?FortEvidence(4):
                !FortCheckpoint.Power?FortCheckpoint.Find(Fixture.Panel):FortTerminal;
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public string FileFortMission(bool cleared)
        {
            if(fortMissionStatus==FortMissionCleared||fortMissionStatus==FortMissionCaution)return "Compound report already filed";
            if(!FortCanFile(cleared))return "Recover all records and return safely to the powered checkpoint terminal";
            fortMissionThreats=FortThreatCount;fortMissionStatus=cleared?FortMissionCleared:FortMissionCaution;
            if(tracking==FortMissionTracking)tracking=0;
            LogEntry(cleared?"Fort Ashfall report filed: clear at the time":"Fort Ashfall report filed: caution");
            return "Compound report filed";
        }
        void RestoreFortMission()
        {
            if(fortMissionStatus<0||fortMissionStatus>FortMissionCaution)fortMissionStatus=0;
            fortMissionEvidence&=7;
            if(fortMissionStatus==FortMissionOpen&&(fortMissionEvidence&1)==0||
                fortMissionStatus>=FortMissionCleared&&fortMissionEvidence!=7||
                fortMissionStatus==FortMissionCleared&&fortMissionThreats!=0||
                fortMissionStatus==FortMissionCaution&&(fortMissionThreats<1||fortMissionThreats>512))fortMissionStatus=0;
            if(fortMissionStatus==0){fortMissionEvidence=0;fortMissionThreats=-1;}
            if(!FortMissionActive&&tracking==FortMissionTracking)tracking=0;
        }
        bool FortObstacle(float x,float z,float margin=0,bool vehicle=false)
        {
            foreach(var h in parcels)
            {
                if(!h.MilitarySite)continue;
                bool Hit(Block b)=>Math.Abs(x-b.x)<b.w*.5f+.29f+margin&&Math.Abs(z-b.z)<b.d*.5f+.29f+margin;
                if(vehicle&&Math.Abs(x-h.x)<h.w+margin&&Math.Abs(z-h.z)<h.d+margin)return true;
                if(h.walls.Exists(Hit)||h.grounds.Exists(Hit)||h.items.Exists(o=>o.Solid&&Hit(o.Bounds)))return true;
            }
            return false;
        }
        void FortTravel()
        {
            if(!scares||level!=0||Range(FortAshfall.CenterX,FortAshfall.CenterZ)>64||surveyed.Contains(FortAshfall.Encounter))return;
            surveyed.Add(FortAshfall.Encounter);
            for(int i=0;i<FortAshfall.InfectedCount;i++)
            {
                int id=FortAshfall.FirstInfected+i;if(enemies.Exists(e=>e.id==id))continue;
                var spot=FortAshfall.Occupants[i];
                for(int j=0;j<12;j++)
                {
                    float a=spot.x+(j==0?0:(float)Math.Cos(j*2.4)*.65f),b=spot.z+(j==0?0:(float)Math.Sin(j*2.4)*.65f);
                    // Do not invent nearby actors around a player loading an old
                    // save inside the newly added site. New arrivals from the
                    // surrounding roads encounter the fixed finite group.
                    if(Range(a,b)<22||!FortAshfall.Contains(a,b)||FortObstacle(a,b)||enemies.Exists(e=>e.hp>0&&e.level==0&&Distance(e.x,e.z,a,b)<1.1f))continue;
                    var e=Infected.Wild(id,a,b,spot.kind);e.runner=spot.runner;
                    enemies.Add(e);break;
                }
            }
        }
        void RestoreFortPosition()
        {
            if(level!=0||Range(FortAshfall.CenterX,FortAshfall.CenterZ)>42)return;
            var car=Car;bool vehicle=car!=null;
            if(!FortObstacle(X,Z,vehicle?1.1f:0,vehicle)&&(!vehicle||!FortObstacle(car.x,car.z,1.1f,true)))return;
            float sx=X,sz=Z;
            for(float r=.55f;r<30;r+=.25f)for(int i=0;i<24;i++)
            {
                double a=i*Math.PI/12;float x=sx+r*(float)Math.Cos(a),z=sz+r*(float)Math.Sin(a);
                if(!Free(x,z)||FortObstacle(x,z,vehicle?1.1f:0,vehicle))continue;
                X=CameraX=x;Z=CameraZ=z;if(car!=null){car.x=x;car.z=z;car.speed=0;}
                Plant();Refresh(true);return;
            }
        }
    }
}
