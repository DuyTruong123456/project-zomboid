using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int PumpGridSource=87; // Existing pump house, stable parcel key.
        public int WaterGridRate=>2+(GridOperator()?.Skill(Duty.Water)??1);
        public List<int> waterGridLinks=new List<int>();
        public float waterGridWork;
        public int waterGridCursor,waterGridDay,waterGridDelivered;
        public bool waterGridIntroduced;
        public Settlement WaterGridSource=>Base(PumpGridSource);
        Resident GridOperator()
        {
            Resident waiting=null;var source=WaterGridSource;
            foreach(var p in camp.people)
                if(p.hp>=35 && p.joined && !p.team && p.homeId==PumpGridSource && p.level==0 &&
                   p.job==Duty.Water && p.salvageLoad==0 && CareReason(p)==null)
                {
                    if(source?.house?.Contains(p.x,p.z)==true)return p;
                    waiting??=p;
                }
            return waiting;
        }
        public string WaterGridBlocker
        {
            get
            {
                if(!transmitted)return "Repair the shelter radio";
                if(!pump)return "Restore the pump house";
                var source=WaterGridSource;
                if(source==null || !source.claimed)return "Claim the pump house";
                var door=source.house?.Find(Fixture.Door);
                if(door==null || !door.Solid)return "Secure the pump house door";
                if(source.Levels(Facility.Generator)==0)return "Build a working generator at the pump";
                if(source.diesel<=0)return "Fuel the pump generator";
                var worker=GridOperator();
                if(worker==null)return "Assign a healthy water worker at the pump";
                if(!source.house.Contains(worker.x,worker.z))return "Bring the water worker inside";
            var sink=source.house.Find(Fixture.Sink);
            if(sink!=null&&worker.Gap(sink.X,sink.Z)>2.1f)return "Wait for worker to reach pump controls";
                foreach(var e in enemies)
                    if(e.hp>0 && e.level==0 && !e.zooHealthy && Distance(e.x,e.z,source.X,source.Z)<8)return "Clear infected around the pump";
                return "";
            }
        }
        public bool WaterGridReady=>WaterGridBlocker.Length==0;
        public bool WaterGridVisible=>transmitted||pump||WaterGridSource!=null;
        public bool WaterGridConnected(Settlement b)=>b!=null && (b.id==PumpGridSource || waterGridLinks.Contains(b.id));
        bool GridWithinReach(Settlement source,Settlement receiver)
        {
            return source!=null && receiver!=null && receiver.claimed && Distance(source.X,source.Z,receiver.X,receiver.Z)<=34;
        }
        public string WaterGridConnect()
        {
            var receiver=Current;var source=WaterGridSource;
            if(!AtCamp || level!=0 || Combat)return "Connect piping at a safe claimed settlement";
            if(!transmitted || !pump || source==null || !source.claimed)return "Restore the radio and claim the working pump house first";
            if(receiver.id==PumpGridSource)return "The pump house is the source";
            if(waterGridLinks.Contains(receiver.id))return "Already connected";
            if(!GridWithinReach(source,receiver))return "Outside the 34 m municipal service area";
            if(receiver.Levels(Facility.Collector)<=0)return "Build a working rain barrel to receive raw water";
            if(waterGridLinks.Count>=4)return "All four distribution links are installed";
            if(Stock(Item.Parts)<2 || Stock(Item.Wood)<1)return "Need 2 scrap and 1 plank";
            Pay(Item.Parts,2);Pay(Item.Wood,1);
            waterGridLinks.Add(receiver.id);
            Milestone("Municipal water link installed • "+receiver.Name);
            return "Pipe installed • shares the pump’s raw supply";
        }
        bool MaintainGrid(Resident p,float dt,bool remote)
        {
            var source=WaterGridSource;
            if(source==null || Current!=source || p!=GridOperator() || !pump || !transmitted)return false;
            var sink=source.house.Find(Fixture.Sink);
            float x=sink?.X??source.X,z=sink?.Z??source.Z;
            if(!source.house.Contains(p.x,p.z) || p.Gap(x,z)>1.65f)
            {
                p.activity="Walking to municipal pump";
                if(!remote)Walk(p,x,z,dt,1.4f);
            }
            else
            {
                p.activity=WaterGridReady?"Maintaining municipal pump":"Pump waiting for power or safety";
                p.faceX=x-p.x;p.faceZ=z-p.z;
            }
            return true;
        }
        void WaterGridClock(float minutesPassed)
        {
            pumpPoweredBeforeDebits=false;
            if(waterGridDay!=day){waterGridDay=day;waterGridDelivered=0;}
            if(minutesPassed<=0 || !pump || !transmitted || WaterGridSource==null || !WaterGridReady)return;
            var source=WaterGridSource;
            // Existing generator already consumes fuel in the camp clock.
            // Credit only the powered portion BEFORE that clock debits it.
            waterGridWork+=Math.Min(minutesPassed,source.diesel);
            while(waterGridWork>=60)
            {
                waterGridWork-=60;
                var receivers=new List<Settlement>{source};
                foreach(int id in waterGridLinks)
                {
                    var b=Base(id);
                    if(GridWithinReach(source,b)&&b.Levels(Facility.Collector)>0)receivers.Add(b);
                }
                int delivered=0,rate=WaterGridRate;
                for(int i=0;i<rate;i++)
                {
                    bool filled=false;
                    for(int j=0;j<receivers.Count;j++)
                    {
                        int index=(waterGridCursor+j)%receivers.Count;var b=receivers[index];
                        if(b.raw>=b.Tank)continue;
                        b.raw++;delivered++;waterGridCursor=(index+1)%receivers.Count;filled=true;break;
                    }
                    if(!filled)break;
                }
                if(delivered<=0)continue;
                waterGridDelivered+=delivered;PumpBlackoutWaterDelivered(delivered);
                if(GridOperator() is Resident operatorOnDuty)PracticeDuty(operatorOnDuty,Duty.Water);
                // Pump vibration is a real regional-noise tradeoff even when
                // the player is away; no omniscient same-floor hearing shortcut.
                RegionalNoise(source.X,source.Z,18,0);
                if(!waterGridIntroduced)
                {
                    waterGridIntroduced=true;
                    Milestone("Municipal pump flowing • linked tanks receive raw water");
                }
            }
            CapturePumpBeforeDebits();
        }
        void RestoreWaterGrid()
        {
            waterGridLinks??=new List<int>();
            var source=WaterGridSource;var seen=new HashSet<int>();
            waterGridLinks.RemoveAll(id=>id==PumpGridSource || !seen.Add(id) || !GridWithinReach(source,Base(id)));
            if(waterGridLinks.Count>4)waterGridLinks.RemoveRange(4,waterGridLinks.Count-4);
            if(!(waterGridWork>=0&&waterGridWork<60))waterGridWork=0;
            if(waterGridCursor<0 || waterGridCursor>4)waterGridCursor=0;
            if(waterGridDay<0 || waterGridDay>day || waterGridDelivered<0 || waterGridDelivered>100){waterGridDay=day;waterGridDelivered=0;}
        }
    }
}
