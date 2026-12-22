using System;
namespace Greywood
{
    public sealed partial class Parcel
    {
        public const int FireStation=83, FireTower=483, BurnedFirefighter=14773;
        public const string FireLog="Fire crew dispatch log", WaterManifold="Station water manifold", BayShutter="Apparatus bay shutter", Dormitory="Tower dormitory";
        void FitFireStation()
        {
            if(id==FireStation)
            {
                var log=Find(Fixture.Note);
                log.label=FireLog;log.x=x-.8f;log.z=z-d+2.35f;log.yaw=0;
                Find(Fixture.Panel).label="Station breaker";
                Find(Fixture.Panel).state.on=false;
                clue="The last crew is trapped in the training tower. Restore the breaker and open the water manifold.";
                Install(Fixture.Panel,-1.49f,-.28f,90,Item.Parts,0,1.2f).label=WaterManifold;
                Install(Fixture.Stairs,1.26f,1.06f-d);
                float lo=.78f,hi=w,mid=(lo+hi)/2, gap=1.96f;
                var back=walls.FindIndex(b=>b.z==z+d && b.x>x);
                if(back>=0)walls.RemoveAt(back);
                float edge=(hi-lo-gap)/2;
                walls.Add(new Block(x+lo+edge/2,z+d,edge,.2f));
                walls.Add(new Block(x+hi-edge/2,z+d,edge,.2f));
                Install(Fixture.InnerDoor,mid,d).label=BayShutter;
                above=new Parcel{id=FireTower,below=this,x=x,z=z,w=w,d=d,zone=zone,plan=Plan.Office,
                    name="Fire station • Training tower",clue="The dormitory release is tied to the water pressure system below."};
                above.FitFireStation();
                return;
            }
            float split=Divider-z;
            foreach(int side in new[]{-1,1})
            {
                walls.Add(new Block(x+side*w,z,.2f,2*d));
                walls.Add(new Block(x,z+side*d,2*w,.2f));
                walls.Add(new Block(x+side*(w*.5f+.5f),Divider,w-1,.18f));
            }
            var gate=Install(Fixture.InnerDoor,0,split);
            gate.label=Dormitory;gate.state.locked=true;
            Install(Fixture.Stairs,1.26f,split-1.13f);
            Install(Fixture.Panel,.18f-w,-d+1.55f,90,Item.Parts,0,1.09f).state.on=false;
            Install(Fixture.Desk,-w+1.05f,-d+.75f,0,Item.Journal,1).label="Training ledger";
            Install(Fixture.Case,w-.61f,-d+.74f,-90,Item.Bandage,2).label="Rescue first aid";
            Install(Fixture.Bed,-w+1.02f,d-.67f,90);
            Install(Fixture.Wardrobe,w-.58f,d-.87f,-90,Item.Coat,1).label="Turnout locker";
            Install(Fixture.Tools,w-.54f,split+1.08f,-90,Item.Hammer,1).label="Rescue tools";
            Install(Fixture.Box,-.72f,d-.61f,0,Item.Parts,2).label="Hose fittings";
        }
    }
    public static class FireStationAppearance
    {
        public static bool Supports(Parcel h)=>h!=null&&h.id is Parcel.FireStation or Parcel.FireTower;
        public static bool ServiceShutter(Fitting f)=>f?.house?.id==Parcel.FireStation&&f.label==Parcel.BayShutter&&f.kind==Fixture.InnerDoor;
        public static bool HoseRack(Fitting f)=>f?.house?.id==Parcel.FireTower&&f.kind==Fixture.Box&&f.label=="Hose fittings";
        public static bool TurnoutLocker(Fitting f)=>f?.house?.id==Parcel.FireTower&&f.kind==Fixture.Wardrobe&&f.label=="Turnout locker";
    }
    public sealed partial class Expedition
    {
        public bool fireCrewCall,fireWaterOnline;
        static Blaze StationBlaze()=>new(){x=16.63f,z=-12.24f,building=Parcel.FireStation};
        bool ReadFireLog(Fitting o)
        {
            if(o.house?.id!=Parcel.FireStation || o.label!=Parcel.FireLog)return false;
            if(!fireCrewCall)
            {
                fireCrewCall=true;
                var fire=fires.Find(b=>b.building==Parcel.FireStation);
                if(!fireWaterOnline && fire!=null && !fire.charred)fire.intensity=.78f;
                Noise(o.X,o.Z,13,"interference");
            }
            Tell("Fire crew log • Restore the breaker and open the water manifold. Mateo is in the training tower.");
            LogEntry(notice);return true;
        }
        void ChargeFireMain(Fitting o)
        {
            if(!o.house.Power){Tell("Restore power at the station breaker");return;}
            if(fireWaterOnline){Tell("Water main charged • Training tower release is ready");return;}
            fireWaterOnline=true;
            var fire=fires.Find(f=>f.building==Parcel.FireStation);
            if(fire!=null){fire.intensity=0;fire.charred=true;}
            Noise(o.X,o.Z,18,"pour");
            Tell("Water main charged • Smoke clearing • Dormitory release is ready");LogEntry(notice);
        }
        void FireTowerGate(Fitting o)
        {
            if(!fireWaterOnline || !o.house.below.Power){Tell("Restore power and charge the water main downstairs");return;}
            o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
            Noise(o.X,o.Z,15,"door");Tell("Dormitory open • Bring Mateo a water bottle");LogEntry(notice);
        }
        void FireOccupants(Parcel h)
        {
            if(h.id!=Parcel.FireTower || surveyed.Contains(h.id))return;
            surveyed.Add(h.id);
            for(int i=0;i<20;i++)
            {
                float x=h.x+.7f+i%5*.44f,z=h.Divider+1.05f+i/5*.37f;
                if(!Free(x,z) || Revealed(h,x,z) || Range(x,z)<2.8f ||
                   camp.people.Exists(p=>p.level==level && p.hp>0 && p.Gap(x,z)<1.35f))continue;
                enemies.Add(new Infected(Parcel.BurnedFirefighter,x,z){level=level,firefighter=true,hp=82,cooldown=1.6f,injury=Affliction.Ambush});
                break;
            }
        }
    }
}
