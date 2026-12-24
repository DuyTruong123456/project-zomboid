using System;
namespace Greywood
{
    public sealed partial class Parcel
    {
        public const int Mercy=49,WardFloor=449,Market=31,MercyTriageDoor=Mercy*100+96;
        Fitting Install(Fixture kind,float a,float b,int yaw=0,Item loot=Item.Food,int count=0,float height=0)
        {
            int key=id*100+items.Count+1;
            var f=new Fitting{id=key,x=x+a,z=z+b,height=height,yaw=yaw,kind=kind,house=this,loot=loot,
                state=new Change{id=key,stock=count,on=kind==Fixture.Panel}};
            items.Add(f);return f;
        }
        public void FitLandmark()
        {
            if(PoliceStation){FitPolice();return;}
            if(id==FireStation || id==FireTower){FitFireStation();return;}
            if(id==Mercy)
            {
                clue="Admission desk • Staff pass recovered. Take the east stairs and restore power upstairs.";
                // The generic cupboard was directly across the only west
                // admissions reading approach. Put the same fixed, stocked
                // cabinet alongside the west staff wall, past the writing desk.
                // Keep its stable ID, inventory, and all interactions.
                var cabinet=Find(Fixture.Cupboard);
                cabinet.x=x-w+.64f;cabinet.z=z-1.33f;cabinet.yaw=90;
                Find(Fixture.Box).x=x+1.54f;
                Find(Fixture.Bin).x=x+1.49f;Find(Fixture.Bin).z=z-2.32f;
                Install(Fixture.Stairs,3.5f,1.06f-d);
                Install(Fixture.Lamp,-2.6f,-.83f);
                Install(Fixture.Chair,-1.64f,-1.21f,180);
                // Fit an actual closable clinical door into the existing
                // ground divider opening. Open initially, including old
                // saves with no change for this new stable ID.
                items.Add(new Fitting{id=MercyTriageDoor,kind=Fixture.InnerDoor,house=this,x=x,z=Divider,
                    label="Triage divider door",state=new Change{id=MercyTriageDoor,open=true}});
                above=new Parcel{id=WardFloor,name="Mercy • ICU and pharmacy",zone=zone,x=x,z=z,w=w,d=d,plan=Plan.Ward,below=this,
                    clue="The cold room tripped. Reconnect the breaker on the west wall. Staff passes are at reception."};
                above.FitLandmark();
            }
            if(id==WardFloor)
            {
                foreach(int side in new[]{-1,1})
                {
                    walls.Add(new Block(x+side*w,z,.2f,2*d));
                    walls.Add(new Block(x,z+side*d,2*w,.2f));
                    walls.Add(new Block(x+side*(w*.5f+.5f),Divider,w-1,.2f));
                }
                Install(Fixture.InnerDoor,0,Divider-z);
                Install(Fixture.Stairs,3.5f,Divider-z-1.13f);
                Install(Fixture.Panel,.21f-w,-2.16f,90,Item.Parts,0,1.15f).state.on=false;
                Install(Fixture.Note,.19f-w,-3.4f,90,Item.Journal,0,1.21f);
                Install(Fixture.Desk,-2.31f,-4.38f,0,Item.Journal,1);
                Install(Fixture.Radio,-2.31f,-4.38f,0,Item.Radio,0,.86f);
                Install(Fixture.Table,-2.53f,-1.67f);
                Install(Fixture.Case,-2.53f,-1.67f,0,Item.Bandage,2,.81f);
                Install(Fixture.Sink,1,-4.61f,0,Item.Water,3);
                Install(Fixture.Bed,-3.24f,1.52f);
                Install(Fixture.Bed,-3.24f,3.68f);
                Install(Fixture.Lamp,-4.39f,2.58f);
                Install(Fixture.Medicine,4.29f,2.18f,-90,Item.Kit,3).state.locked=true;
                Install(Fixture.Fridge,4.29f,4,-90,Item.Antiseptic,4);
                Install(Fixture.Drawer,1.8f,4.58f,180,Item.Bandage,4);
                SecurityAlarms.Install(this);
            }
            if(id==Market)
            {
                clue="Manager's log • The loading crew shut off the cold store. Restore power and pull the stockroom release.";
                Find(Fixture.Note).label=Expedition.ColdStoreTrainingNote;
                Find(Fixture.Panel).state.on=false;
                foreach(int side in new[]{-1,1})
                    walls.Add(new Block(x+side*(w*.5f+.5f),z+2.71f,w-1,.18f));
                Install(Fixture.InnerDoor,0,2.71f).state.locked=true;
                Install(Fixture.Box,1.67f,4.44f,180,Item.Food,4);
                Install(Fixture.Box,-1.68f,4.44f,180,Item.Water,4);
                Install(Fixture.Desk,2.35f,-1.85f,0,Item.Cell,2);
                Install(Fixture.Lamp,3.91f,-1.66f);
            }
        }
    }
    public sealed partial class Expedition
    {
        public bool staffPass,pharmacyOpened,coldOpened;
        // One-time, narrowly scoped old-save correction only for a real
        // overlap with the relocated fixed admissions cabinet. No time,
        // inventory, quest, health, actor count, or floor changes.
        internal bool RecoverMercyAdmissionsClearance()
        {
            var h=ByKey(Parcel.Mercy);var cabinet=h?.Find(Fixture.Cupboard);
            if(cabinet==null||!cabinet.Solid)return true;
            bool ClearLocal(float a,float b,int floor)
            {
                if(floor!=0||!h.Contains(a,b)||h.Room(a,b)!=0)return false;
                foreach(var wall in h.walls)if(wall.Overlaps(a,b))return false;
                foreach(var floorBlock in h.grounds)if(floorBlock.Overlaps(a,b))return false;
                foreach(var item in h.items)if(item.Solid&&item.Bounds.Overlaps(a,b))return false;
                return true;
            }
            bool Recover(ref float a,ref float b,int floor,Infected self=null,Resident resident=null,bool player=false)
            {
                if(floor!=0||!cabinet.Bounds.Overlaps(a,b))return true;
                float x=a,z=b;
                for(int r=1;r<=20;r++)
                    for(int i=0;i<32;i++)
                    {
                        double angle=i*Math.PI/16;
                        float u=x+(float)Math.Cos(angle)*r*.1f,v=z+(float)Math.Sin(angle)*r*.1f;
                        if(!ClearLocal(u,v,floor))continue;
                        if(!player&&level==0&&driver==0&&Distance(u,v,X,Z)<.75f)continue;
                        if(enemies.Exists(e=>e!=self&&e.hp>0&&e.level==0&&Distance(e.x,e.z,u,v)<.79f))continue;
                        if(camp.people.Exists(p=>p!=resident&&p.hp>0&&p.level==0&&!p.ride.Active&&p.Gap(u,v)<.75f))continue;
                        a=u;b=v;return true;
                    }
                return false;
            }
            if(driver==0&&!WalkingStairs&&!Recover(ref X,ref Z,level,player:true))return false;
            foreach(var e in enemies)if(e!=null&&e.hp>0&&!e.stair.Active&&!Recover(ref e.x,ref e.z,e.level,e))return false;
            foreach(var p in camp.people)if(p!=null&&p.hp>0&&!p.stair.Active&&!p.ride.Active&&!Recover(ref p.x,ref p.z,p.level,resident:p))return false;
            Refresh(true);return true;
        }
        public bool Secured(Fitting o)=>o.state.locked && ((o.house?.Institution==true || o.house?.id==Parcel.PoliceFloor || o.house?.id==Parcel.FireTower || o.label is Parcel.ScreenGate or Parcel.CryptGate or Parcel.TestGate or Parcel.ZooWolfGate or Parcel.ZooPoolGate or Parcel.AnnexPredators or Parcel.AnnexWoodland or Parcel.BunkerSeal) && o.kind==Fixture.InnerDoor || o.house?.id==Parcel.WardFloor && o.kind==Fixture.Medicine || o.house?.id==Parcel.Market && o.kind==Fixture.InnerDoor || o.house?.id==Parcel.AirportCabin && (o.label is Parcel.CockpitDoor or Parcel.CabinExit) || o.id==Foxglove.Cache || o.id==RailYard.Cache);
        void ReleaseLock(Fitting o)
        {
            if(o.id==Foxglove.Cache){ReleaseFoxglove(o);return;}
            if(o.id==RailYard.Cache){ReleaseRailCache(o);return;}
            if(o.house.Institution){CampusGate(o);return;}
            if(o.house.id==Parcel.PoliceFloor){PoliceGate(o);return;}
            if(o.house.id==Parcel.FireTower){FireTowerGate(o);return;}
            bool medical=o.house.id==Parcel.WardFloor;
            if(medical && !staffPass){Tell("Read the admissions note by the hospital entrance");return;}
            if(!o.house.Power){Tell("Restore power at the west breaker");return;}
            o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
            if(medical){pharmacyOpened=true;ObserveLastShiftPoweredRelease();ArmAlarm(Parcel.WardFloor);LogEntry("Mercy recovery • isolate the ward alarm, secure both floors, and claim the hospital. Build an aid station and generator to restore medical supply production.");}else coldOpened=true;
            string text=medical?"Pharmacy unlocked • security alarm":"Cold store open • reserve supplies inside";
            Noise(o.X,o.Z,medical?28:12,medical?"alarm":"interference");Tell(text);LogEntry(text);
        }
    }
}
