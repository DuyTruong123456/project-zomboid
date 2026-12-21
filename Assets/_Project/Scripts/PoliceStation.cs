using System;
namespace Greywood
{
    public sealed partial class Parcel
    {
        public const int Police=7,PoliceFloor=407,PoliceOfficer=14770,PolicePrisoner=14771;
        public bool PoliceStation=>id==Police || id==PoliceFloor;
        public const string DispatchLog="Dispatch incident log", PoliceConsole="Detention control", DispatchRadio="County dispatch",
            HoldingGate="Holding cell", EvidenceGate="Evidence cage";
        void FitPolice()
        {
            if(id==Police)
            {
                clue="Lockdown • Read the dispatch log, then take the stairs to detention control.";
                var log=Find(Fixture.Note);
                log.label=DispatchLog;log.x=x-1.62f;log.z=z-d+2.17f;log.yaw=0;
                Find(Fixture.Desk).label="Public reception";
                Find(Fixture.Computer).label="Detective records";
                Install(Fixture.Stairs,1.05f,1.06f-d);
                above=new Parcel{id=PoliceFloor,below=this,x=x,z=z,w=w,d=d,zone=zone,plan=Plan.Office,
                    name="Police station • Detention and evidence",clue="Restore the detention breaker and inspect the control console."};
                above.FitPolice();
                return;
            }
            float split=Divider-z;
            void Wall(float a,float b,float width,float depth)=>walls.Add(new Block(x+a,z+b,width,depth));
            void Door(int side,string label)
            {
                float span=w/2-1;
                Wall(side*span/2,split,span,.18f);Wall(side*(w-span/2),split,span,.18f);
                var door=Install(Fixture.InnerDoor,side*w/2,split);
                door.label=label;door.state.locked=true;
            }
            foreach(int side in new[]{-1,1}){Wall(side*w,0,.2f,2*d);Wall(0,side*d,2*w,.2f);}
            Wall(0,(split+d)/2,.18f,d-split);
            Door(-1,HoldingGate);Door(1,EvidenceGate);
            Install(Fixture.Stairs,1.05f,split-1.13f);
            Install(Fixture.Panel,w-.19f,split-1.8f,-90,Item.Parts,0,1.15f).state.on=false;
            Install(Fixture.Desk,-w+1.08f,-d+1.6f,90,Item.Journal,1);
            Install(Fixture.Computer,-w+1.08f,-d+1.6f,90,Item.Food,0,.86f).label=PoliceConsole;
            Install(Fixture.Desk,w-1.2f,-d+1.28f,0,Item.Cell,2);
            Install(Fixture.Radio,w-1.2f,-d+1.28f,0,Item.Radio,0,.86f).label=DispatchRadio;
            Install(Fixture.Bed,-w+1.05f,d-1.03f,90);
            Install(Fixture.Toilet,-w+.74f,split+1.06f,90);
            Install(Fixture.Case,w-.77f,d-.92f,-90,Item.Helmet,1).label="Protective equipment";
            Install(Fixture.Tools,w-.77f,d-2.05f,-90,Item.Ammo,5).label="Armory reserve";
            Install(Fixture.Box,1.22f,d-.8f,0,Item.Radio,1).label="Evidence • radio";
            Install(Fixture.Medicine,-1.25f,d-.69f,0,Item.Bandage,2);
            SecurityAlarms.Install(this);
            // Append to preserve all established fitting IDs and existing saves.
            Install(Fixture.Case,w*.5f+.8f,d-.85f,0,Item.Rifle,1).label="Recovered field rifle";
            Install(Fixture.Box,w-.70f,split+1.05f,-90,Item.RifleAmmo,6).label="Rifle ammunition";
        }
    }

    public sealed partial class Expedition
    {
        public bool dispatchAccess,detentionOverride,dispatchBroadcast;
        bool ReadPolice(Fitting o)
        {
            if(o.house?.PoliceStation!=true)return false;
            string text;
            if(o.label==Parcel.DispatchLog)
            {
                dispatchAccess=true;
                text="Dispatch credential recovered • Use detention control upstairs. An officer is still alive in holding.";
            }
            else if(o.label==Parcel.PoliceConsole)
            {
                if(!o.house.Power)text="No power • Use the detention breaker on the east wall.";
                else if(!dispatchAccess)text="Access denied • Read the dispatch incident log downstairs.";
                else
                {
                    if(!detentionOverride)Noise(o.X,o.Z,17,"interference");
                    detentionOverride=true;text="Lockdown cleared • Release holding or evidence independently.";
                }
            }
            else return false;
            Tell(text);LogEntry(text);return true;
        }
        void PoliceGate(Fitting o)
        {
            if(!o.house.Power){Tell("Restore power at the detention breaker");return;}
            if(!detentionOverride){Tell("Authorize release at detention control");return;}
            o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
            string text=o.label==Parcel.HoldingGate?"Holding open • Get the injured officer out":"Evidence open • Check the reserve cages";
            ArmAlarm(Parcel.PoliceFloor);bool isolated=AlarmIsolated(Parcel.PoliceFloor);Noise(o.X,o.Z,isolated?7:24,isolated?"door":"alarm");Tell(text);LogEntry(text);
        }
        void PoliceRadio(Fitting o)
        {
            if(!o.house.Power){Tell("Restore power at the detention breaker");return;}
            if(!dispatchBroadcast)
            {
                dispatchBroadcast=true;
                if(marks.Count<64)marks.Add(new Mark{labelKind=1,x=16,z=-14,text="Dispatch • last fire crew call"});
                Noise(o.X,o.Z,21,"interference");
            }
            Tell("Dispatch • Last fire crew call came from E 16, N −14.");
            LogEntry(notice);FieldLeadBroadcast();
        }
        void PoliceOccupants(Parcel h)
        {
            if(h.id!=Parcel.PoliceFloor || surveyed.Contains(h.id))return;
            surveyed.Add(h.id);
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<18;i++)
                {
                    float x=h.x+side*(h.w/2+(i%6-2)*.37f),z=h.Divider+1.55f+i/6*.65f;
                    if(!Free(x,z) || Revealed(h,x,z) || Range(x,z)<3 ||
                        camp.people.Exists(p=>p.level==level && p.hp>0 && p.Gap(x,z)<1.55f))continue;
                    if(side==1)
                        enemies.Add(new Infected(Parcel.PoliceOfficer,x,z){level=level,armored=true,brute=true,hp=132,cooldown=1.4f});
                    else
                    {
                        var listener=Infected.Wild(Parcel.PolicePrisoner,x,z,InfectedVariant.Listener,level);
                        listener.cooldown=1.4f;enemies.Add(listener);
                    }
                    break;
                }
            }
        }
    }
}
