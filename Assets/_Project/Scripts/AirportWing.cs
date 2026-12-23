using System;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class Parcel
    {
        public const int AirportTerminal=66, AirportCabin=67, TrappedPilot=14786;
        public const string AirportBreaker="Terminal breaker", AirportDispatch="Evacuation radio",
            AirportBroadcast="Transmit evacuation call", AirportRoster="Final boarding roster",
            CockpitDoor="Cockpit bulkhead", CabinExit="Forward emergency exit", CabinManifest="Cabin manifest", PilotLog="Flight recorder notes";

        internal static void AddAirport(List<Parcel> all)
        {
            var terminal=new Parcel{id=AirportTerminal,name="Greywood Airfield • Terminal",
                x=184,z=43,w=9f,d=8f,zone=County.Zone(184,43),plan=Plan.Office,
                clue="The terminal went dark during boarding. Restore power and try the evacuation radio in dispatch."};
            var cabin=new Parcel{id=AirportCabin,name="Greywood Airfield • Grounded evacuation flight",
                x=184,z=68,w=2.05f,d=8.25f,zone=County.Zone(184,68),plan=Plan.Office,
                clue="The aircraft never left. The only open aisle is down the middle; the cockpit still has emergency supplies."};
            terminal.FitTerminal();
            cabin.FitCabin();
            all.Add(terminal);
            all.Add(cabin);
            var cargo=new Parcel{id=AirportCargo,name="Greywood Airport • Air cargo",
                x=165,z=64,w=6.5f,d=6,zone=County.Zone(165,64),plan=Plan.Office,
                clue="Freight manifests point east to the grounded plane. Check the cold store and the repair bay."};
            cargo.FitCargo();
            all.Add(cargo);
        }

        public const int AirportCargo=78;
        void FitCargo()
        {
            float m=Divider-z;
            void Wall(float a,float b,float width,float depth)=>walls.Add(new Block(x+a,z+b,width,depth));
            Fitting Put(Fixture k,float a,float b,string label,Item loot=Item.Food,int n=0,int yaw=0)
            {
                var f=Install(k,a,b,yaw,loot,n,0);f.label=label;return f;
            }
            foreach(int s in new[]{-1,1})
            {
                Wall(s*w,0,.2f,2*d);
                Wall(s*(w+1)/2,-d,w-1,.2f);
                float span=w/2-1;
                Wall(s*span/2,m,span,.2f);Wall(s*(w-span/2),m,span,.2f);
                Put(Fixture.InnerDoor,s*w/2,m,s<0?"Cold store":"Repair bay");
                Put(Fixture.Box,s*5.6f,-4.8f,"Freight pallet",s<0?Item.Food:Item.Water,3);
                Put(Fixture.Case,s*4.1f,-4.8f,"Unclaimed baggage",s<0?Item.Bandage:Item.Cell,2);
                Put(Fixture.Box,s*5.6f,-2.8f,"Air freight",s<0?Item.Jeans:Item.Boots,1);
            }
            Wall(0,d,w*2,.2f);Wall(0,(d+m)/2,.2f,d-m);
            Put(Fixture.Door,0,-d,"Cargo entrance");
            Put(Fixture.Panel,w-.22f,-1.6f,"Cargo breaker",yaw:-90).height=1.15f;
            Put(Fixture.Desk,-1.75f,-1.4f,"Freight desk",Item.Journal,1,180);
            Put(Fixture.Freezer,-5.72f,3,"Refrigerated freight",Item.Food,3,90);
            Put(Fixture.Medicine,-2,5.6f,"Air ambulance stock",Item.Antiseptic,2,180).height=1;
            Put(Fixture.Workbench,3.2f,5.38f,"Aircraft workshop",yaw:180);
            Put(Fixture.Tools,5.4f,3.8f,"Mechanic's kit",Item.Torch,1);
            Put(Fixture.Case,1.18f,2.4f,"Crew luggage",Item.Rucksack,1);
        }

        void FitTerminal()
        {
            void Wall(float a,float b,float width,float depth)=>walls.Add(new Block(x+a,z+b,width,depth));
            Fitting Place(Fixture k,float a,float b,int yaw=0,Item loot=Item.Food,int count=0,float height=0,string label=null)
            {var o=Install(k,a,b,yaw,loot,count,height);o.label=label;return o;}
            float split=Divider-z;
            for(int side=-1;side<=1;side+=2)
            {
                Wall(side*w,0,.2f,d*2);
                Wall(side*(w+1)/2,-d,w-1,.2f);
                Wall(side*(w+1)/2,d,w-1,.2f);
                float span=w/2-1;
                Wall(side*span/2,split,span,.2f);
                Wall(side*(w-span/2),split,span,.2f);
                Place(Fixture.InnerDoor,side*w/2,split,label:side<0?"Dispatch office":"Baggage claim");
            }
            // Tie the apron exit to a shared landing accessible from either service room.
            Wall(0,(d-1.65f+split)/2,.2f,d-1.65f-split);
            Place(Fixture.Door,0,-d,label:"Terminal entrance");
            Place(Fixture.Door,0,d,label:"Apron exit");
            Place(Fixture.Panel,w-.21f,-d+1.75f,-90,height:1.15f,label:AirportBreaker).state.on=false;
            Place(Fixture.Desk,-w+2.0f,-d+1.55f,loot:Item.Journal,count:1,label:"Check-in desk");
            Place(Fixture.Note,-1.55f,-d+1.38f,height:1.05f,label:AirportRoster);
            Place(Fixture.Case,w-1.4f,-3.8f,loot:Item.Water,count:2,label:"Abandoned carry-on");
            for(int i=0;i<3;i++)
                Place(Fixture.Chair,-w+.65f,-4.15f+i*1.27f,90,label:"Departure seat");
            Place(Fixture.Desk,-w+1.3f,d-2.45f,loot:Item.Cell,count:2,label:"Dispatch desk");
            Place(Fixture.Radio,-w+1.3f,d-2.45f,height:.87f,label:AirportDispatch);
            Place(Fixture.Lamp,-w+.75f,d-1.15f);
            Place(Fixture.Tools,w-.68f,d-2.25f,-90,Item.Parts,3,label:"Baggage tools");
            Place(Fixture.Case,w-2.25f,split+2.2f,loot:Item.Fuel,count:1,label:"Ground-service supplies");
            Place(Fixture.Box,-2.2f,d-1.35f,loot:Item.Food,count:3,label:"Delayed flight provisions");
        }

        void FitCabin()
        {
            const float bulkhead=4.65f;
            void Wall(float a,float b,float width,float depth)=>walls.Add(new Block(x+a,z+b,width,depth));
            Fitting Place(Fixture k,float a,float b,int yaw=0,Item loot=Item.Food,int count=0,float height=0,string label=null)
            {var o=Install(k,a,b,yaw,loot,count,height);o.label=label;return o;}
            // Both access doors use the fuselage's long axis. The separate apron and
            // cabin parcels keep boarding and retreat on the same supported gameplay level.
            for(int side=-1;side<=1;side+=2)
            {
                Wall(side*w,0,.18f,2*d);
                Wall(side*(w+1)/2,-d,w-1,.2f);
                Wall(side*(w+1)/2,d,w-1,.2f);
                Wall(side*(w+1)/2,bulkhead,w-1,.16f);
                for(int row=0;row<5;row++)
                    Place(Fixture.Chair,side*1.28f,-5.35f+row*1.62f,0,label:"Passenger seat");
            }
            Place(Fixture.Door,0,-d,label:"Airstair boarding door");
            Place(Fixture.Door,0,d,label:CabinExit).state.locked=true;
            Place(Fixture.InnerDoor,0,bulkhead,label:CockpitDoor).state.locked=true;
            Place(Fixture.Note,-1.55f,-6.57f,height:1.05f,label:CabinManifest);
            Place(Fixture.Case,1.36f,-6.63f,loot:Item.Bandage,count:2,label:"Cabin first-aid pouch");
            Place(Fixture.Box,-1.38f,3.1f,loot:Item.Water,count:3,label:"Galley water");
            Place(Fixture.Lamp,-1.6f,2.82f);
            Place(Fixture.Note,-1.55f,7.03f,height:1.14f,label:PilotLog);
            Place(Fixture.Medicine,1.41f,7.16f,loot:Item.Kit,count:2,label:"Cockpit emergency kit");
        }
    }

    public static class AirportAppearance
    {
        public static bool BaggageTransfer(Fitting f)=>f?.house?.id==Parcel.AirportTerminal&&f.kind==Fixture.Case&&f.label=="Ground-service supplies";
        public static bool Checkin(Fitting f)=>f?.house?.id==Parcel.AirportTerminal&&f.kind==Fixture.Desk&&f.label=="Check-in desk";
        public static bool DepartureSeat(Fitting f)=>f?.house?.id==Parcel.AirportTerminal&&f.kind==Fixture.Chair&&f.label=="Departure seat";
        public static bool CabinSeat(Fitting f)=>f?.house?.id==Parcel.AirportCabin&&f.kind==Fixture.Chair&&f.label=="Passenger seat";
    }
    public sealed partial class Expedition
    {
        public bool airportBroadcast, airportManifestRead, airportRecorderRead;

        internal bool AirportAction(Fitting o,string action)
        {
            if(o.house?.id==Parcel.AirportTerminal)
            {
                if(o.label==Parcel.AirportRoster && action=="Inspect")
                {
                    Tell("Final roster • The relief flight never took off. Switch on the terminal breaker and try dispatch.");LogEntry(notice);
                    return true;
                }
                if(o.label==Parcel.AirportDispatch && action==Parcel.AirportBroadcast)
                {
                    if(!o.house.Power){Tell("Restore power at the terminal breaker first.");return true;}
                    if(!airportBroadcast)
                    {
                        airportBroadcast=true;
                        var cabin=ByKey(Parcel.AirportCabin);
                        if(cabin!=null && marks.Count<64)
                            marks.Add(new Mark{labelKind=1,x=cabin.x,z=cabin.z,text="Evacuation flight • Search the grounded cabin"});
                        Noise(o.X,o.Z,24,"interference");
                        LogEntry("Grounded flight relief • Recover the crew records and emergency stock");
                    }
                    Tell("Evacuation call • No aircraft are responding. The grounded relief flight is on the north apron at E 184, N 68.");
                    LogEntry(notice);return true;
                }
            }
            if(o.house?.id!=Parcel.AirportCabin)return false;
            if(o.label==Parcel.CockpitDoor && action=="Release")
            {
                if(!airportBroadcast){Tell("The bulkhead is latched. Query the powered terminal evacuation radio for the release.");return true;}
                o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
                Noise(o.X,o.Z,9,"door");
                Tell("Cockpit bulkhead released • Something shifted beyond the door.");LogEntry(notice);
                return true;
            }
            if(o.label==Parcel.CabinExit && action=="Release")
            {
                if(!o.house.Contains(X,Z)){Tell("The emergency handle is inside the aircraft.");return true;}
                o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
                Noise(o.X,o.Z,11,"door");Tell("Emergency exit open • North apron");return true;
            }
            if(o.label==Parcel.CabinManifest && action=="Inspect")
            {
                airportManifestRead=true;
                Tell("Manifest • Passengers were moved to the runway shelter. The captain stayed behind to answer distress traffic.");
                LogEntry(notice);return true;
            }
            if(o.label==Parcel.PilotLog && action=="Inspect")
            {
                airportRecorderRead=true;
                Tell("Recorder notes recovered • Ground control closed the runway. The north apron never received another departure.");
                LogEntry(notice);return true;
            }
            return false;
        }

        internal void AirportOccupants(Parcel floor)
        {
            if(floor.id!=Parcel.AirportCabin || surveyed.Contains(floor.id))return;
            // Defer commitment until a genuinely hidden, unoccupied berth is found.
            // Entering through an emergency door must not create a pilot in view.
            for(int i=0;i<18;i++)
            {
                float a=floor.x+(i%6-2.5f)*.28f,b=floor.z+5.95f+i/6*.5f;
                if(!Free(a,b) || Revealed(floor,a,b) || Range(a,b)<2.8f ||
                   enemies.Exists(e=>e.hp>0 && e.level==level && Distance(a,b,e.x,e.z)<1.0f))continue;
                surveyed.Add(floor.id);
                enemies.Add(new Infected(Parcel.TrappedPilot,a,b){level=level,hp=82,cooldown=1.55f,injury=Affliction.Ambush});
                break;
            }
        }
    }
}
