using System;
using System.Linq;
namespace Greywood
{
    public static class RadioLureChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Radio lure: "+why);}
        static void Approach(Expedition g,Fitting radio)
        {
            g.level=radio.house.Level;g.X=radio.X+1.12f;g.Z=radio.Z;g.CameraX=g.X;g.CameraZ=g.Z;
            g.Refresh(true);g.Travel(0);g.Plant();
            Need(radio.house.Contains(g.X,g.Z)&&radio.house.Sight(g.X,g.Z,radio.X,radio.Z)&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)),"real reachable radio position");
        }
        public static Expedition MercyReceiver(out Fitting radio)
        {
            var g=new Expedition{scares=false,silence=999,minutes=780,Open=true};
            radio=g.ByKey(Parcel.WardFloor).Find(Fixture.Radio);Approach(g,radio);g.enemies.Clear();
            g.bag.Take(Item.Cell,g.bag.Count(Item.Cell));Need(g.bag.Add(Item.Cell,2),"test battery supply");
            return g;
        }
        static void Tick(Expedition g,int frames){for(int i=0;i<frames;i++)g.TickClock(.05);}
        public static void Run()
        {
            var g=MercyReceiver(out var radio);
            Need(!radio.house.Power&&!radio.state.on&&radio.Actions(g).First()=="Switch on"&&radio.Actions(g).Contains("Start battery lure"),"new optional action preserves old default without mains");
            int count=g.bag.Count(Item.Cell);int pulses=0;float px=0,pz=0;
            g.Sound=(name,x,z)=>{if(name=="interference"){pulses++;px=x;pz=z;}};
            var walker=new Infected(9941,radio.X+2.3f,radio.Z+.25f){level=g.level};
            var hunter=new Infected(9942,radio.X+2.2f,radio.Z-.25f){level=g.level,intent=Intent.Hunt,memory=5,tx=g.X,tz=g.Z};g.enemies.AddRange(new[]{walker,hunter});
            Need(!g.obstacles.Exists(b=>b.Overlaps(walker.x,walker.z))&&!g.obstacles.Exists(b=>b.Overlaps(hunter.x,hunter.z)),"listeners stand on actual free ward floor");
            int hp=walker.hp;float health=g.health;int kills=g.kills;
            g.Act(radio,"Start battery lure");Need(g.RadioLureActive(radio)&&g.bag.Count(Item.Cell)==count-1&&pulses==0,"one battery buys delayed lure");
            g.Act(radio,"Start battery lure");Need(g.bag.Count(Item.Cell)==count-1,"duplicate consumes nothing");
            Tick(g,15);
            Need(pulses==1&&px==radio.X&&pz==radio.Z&&walker.intent==Intent.Investigate&&walker.tx==radio.X&&walker.tz==radio.Z,"real receiver is cue, not player");
            Need(hunter.intent==Intent.Hunt&&hunter.tx==g.X&&walker.hp==hp&&g.health==health&&g.kills==kills,"no damage or hunt-priority override");
            Tick(g,280);
            Need(pulses>=4&&pulses<=5&&!g.RadioLureActive(radio)&&g.radioLureId==0&&g.bag.Count(Item.Cell)==count-1,"finite scheduled pulses then automatic expiry without refund");

            g=MercyReceiver(out radio);
            walker=new Infected(9943,radio.X+2.3f,radio.Z+.25f){level=g.level};g.enemies.Add(walker);
            g.Act(radio,"Start battery lure");Tick(g,15);
            // A separate real ward position beyond quiet player sight allows
            // testing the walk to the noisy receiver rather than to the survivor.
            g.X=radio.house.x;g.Z=radio.house.z+2.5f;g.Refresh(true);
            Need(!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)),"quiet player relocation is a real floor point");
            float gap=Expedition.Distance(walker.x,walker.z,radio.X,radio.Z);
            for(int i=0;i<15;i++)g.Think(.05f,true);
            Need(walker.intent==Intent.Investigate&&Expedition.Distance(walker.x,walker.z,radio.X,radio.Z)<gap-.35f,"walker physically follows lure while crouched player is not seen "+walker.intent+" from "+gap+" to "+Expedition.Distance(walker.x,walker.z,radio.X,radio.Z));
            g=MercyReceiver(out radio);g.Act(radio,"Start battery lure");
            var firstId=radio.id;
            var other=g.parcels.Where(h=>h.above!=null&&h.above.id!=Parcel.WardFloor).Select(h=>h.above.Find(Fixture.Radio)).First(o=>g.BatteryRadio(o));
            Approach(g,other);g.Act(other,"Start battery lure");
            Need(g.radioLureId==firstId&&g.bag.Count(Item.Cell)==1&&g.notice=="Another battery lure is active","second physical receiver cannot consume another cell while first is active");
            g=MercyReceiver(out radio);g.bag.Take(Item.Cell,2);g.Act(radio,"Start battery lure");
            Need(g.radioLureId==0&&g.notice=="Need a battery for the lure","no battery, no activation");
            g=MercyReceiver(out radio);g.Act(radio,"Start battery lure");g.Act(radio,"Stop battery lure");pulses=0;g.Sound=(name,x,z)=>{if(name=="interference")pulses++;};Tick(g,100);
            Need(g.radioLureId==0&&g.bag.Count(Item.Cell)==1&&pulses==0,"manual stop is immediate and never refunds battery");
            g=MercyReceiver(out radio);g.Act(radio,"Start battery lure");pulses=0;g.Sound=(name,x,z)=>{if(name=="interference")pulses++;};
            g.level=0;g.X=radio.X;g.Z=radio.Z;g.Refresh(true);Tick(g,100);
            Need(pulses==0,"unloaded source floor never emits from wrong player floor");
            Approach(g,radio);Tick(g,70);Need(pulses==1,"no backlogged cue replay on return");
            g.Advance(60);Need(g.radioLureId==0,"fast-forward expires battery");
            g=MercyReceiver(out radio);g.X=radio.X;g.Z=radio.house.z-radio.house.d-.10f;
            g.Act(radio,"Start battery lure");Need(g.radioLureId==0&&g.bag.Count(Item.Cell)==2,"cannot activate from behind wall or outside parcel");
            g=MercyReceiver(out radio);radio.house.Find(Fixture.Panel).state.on=true;
            g.Act(radio,"Switch on");Need(radio.state.on&&radio.Actions(g).Contains("Tune")&&!radio.Actions(g).Contains("Start battery lure")&&g.bag.Count(Item.Cell)==2,"normal powered receiver switch and tune unchanged");
            g.Act(radio,"Tune");Need(radio.state.item==1&&radio.state.on,"normal broadcast channel unchanged");
            var dispatch=g.ByKey(Parcel.PoliceFloor).Find(Fixture.Radio);
            var airport=g.ByKey(Parcel.AirportCabin).Find(Fixture.Radio);
            Need(!g.BatteryRadio(dispatch)&&!g.BatteryRadio(airport)&&!g.BatteryRadio(g.DuskWatchChime),"special campaign radios and chime not eligible");
            g=MercyReceiver(out radio);g.radioLureId=radio.id;g.radioLureUntil=g.MealNow+9999;g.radioLureNext=g.MealNow;
            Need(g.RestoreCounty()&&g.radioLureId==0,"invalid duration sanitized on restore");
            Console.WriteLine("Radio lure: actual unpowered Mercy receiver, finite battery, delayed physical cues and acoustic priority, stop/expiry/floor, reach and special broadcasts passed");
        }
    }
}
