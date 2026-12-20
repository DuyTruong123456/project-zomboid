using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        // Zero is the legacy-save default: no outing selected and no payouts issued.
        public int fieldLead,fieldLeadStep,fieldRangerDay,fieldMercyDay,fieldDispatchDay,fieldFoxgloveDay,fieldRailDay,fieldReconDay;
        public const int RangerLead=1,MercyLead=2,DispatchLead=3,FoxgloveLead=4,RailLead=5,ReconLead=6;
        public int ActiveFieldLead=>fieldLead is >=RangerLead and <=ReconLead?fieldLead:0;
        public bool FieldLeadHome=>level==0 && Home && health>0 && !Combat && climb<=0 && driver==0 && boarding==0;
        public bool FieldLeadReady=>ActiveFieldLead!=0 && fieldLeadStep>=FieldEnd(ActiveFieldLead);
        static int FieldEnd(int lead)=>lead==MercyLead||lead==ReconLead?1:lead==RailLead?3:2;
        public static string FieldLeadName(int id)=>id switch
        {
            RangerLead=>"Reedwater crossing",MercyLead=>"The Mercy ledger",DispatchLead=>"Last crew on duty",FoxgloveLead=>"Foxglove trail party",RailLead=>"Sawtooth lost freight",ReconLead=>"Night watch survey",_=>"Field leads"
        };
        public static string FieldLeadDescription(int id)=>id switch
        {
            RangerLead=>"Check the end of the pond boardwalk and read the ranger's cabin note. Take the marked trail. The bank is slow and noisy.",
            MercyLead=>"Use the admissions pass and upstairs breaker to open Mercy's pharmacy. Then inspect the ward log. The release alarm carries through the building.",
            DispatchLead=>"Broadcast from the powered police dispatch radio. Follow the lead to the fire station and inspect the crew log.",
            FoxgloveLead=>"Follow the northern trail to Foxglove campsite. Read the crew log, then cross-check the ranger cabin note. The tents offer cover but infected may be around.",
            RailLead=>"Head to the outer Rail workshop. Read the manifest, restore electricity, repair the freight signal with scrap, and check the locked fuel reserve.",
            ReconLead=>"Scout either Mercy crossing or the police south road from dusk to dawn. Crouch and watch two infected for three seconds without moving, fighting or using your light.",
            _=>"Optional trips with supplies waiting back at your shelter."
        };
        public static string FieldLeadReward(int id)=>id switch
        {
            RangerLead=>"2 planks",MercyLead=>"2 bandages",DispatchLead=>"2 scrap",FoxgloveLead=>"2 batteries",RailLead=>"2 fuel",ReconLead=>"6 rounds",_=>""
        };
        public int FieldLeadPaidDay(int id)=>id switch
        {
            RangerLead=>fieldRangerDay,MercyLead=>fieldMercyDay,DispatchLead=>fieldDispatchDay,FoxgloveLead=>fieldFoxgloveDay,RailLead=>fieldRailDay,ReconLead=>fieldReconDay,_=>0
        };
        public bool StartFieldLead(int id)
        {
            if(id<RangerLead || id>ReconLead || ActiveFieldLead!=0 || !FieldLeadHome || !Done || FieldLeadPaidDay(id)>=day)return false;
            fieldLead=id;fieldLeadStep=0;ResetWatch();
            Milestone("Field lead accepted: "+FieldLeadName(id));return true;
        }
        public bool LeaveFieldLead()
        {
            if(!FieldLeadHome || ActiveFieldLead==0)return false;
            LogEntry("Field lead set aside: "+FieldLeadName(ActiveFieldLead));fieldLead=fieldLeadStep=0;ResetWatch();return true;
        }
        public bool TurnInFieldLead()
        {
            int id=ActiveFieldLead;
            if(!FieldLeadHome || !FieldLeadReady || FieldLeadPaidDay(id)>=day)return false;
            Item item=id==RangerLead?Item.Wood:id==MercyLead?Item.Bandage:id==FoxgloveLead?Item.Cell:id==RailLead?Item.Fuel:id==ReconLead?Item.Ammo:Item.Parts;
            if(!locker.Add(item,id==ReconLead?6:2)){Tell("Make room in the shelter locker, then file your report");return false;}
            if(id==RangerLead)fieldRangerDay=day;
            else if(id==MercyLead)fieldMercyDay=day;
            else if(id==DispatchLead)fieldDispatchDay=day;
            else if(id==FoxgloveLead)fieldFoxgloveDay=day;
            else if(id==RailLead)fieldRailDay=day;
            else fieldReconDay=day;
            fieldLead=fieldLeadStep=0;ResetWatch();
            GainSkill(PlayerSkill.Trailcraft,2);
            Milestone("Field lead filed: "+FieldLeadName(id)+" • "+FieldLeadReward(id)+" in the shelter locker");return true;
        }
        public string FieldLeadInstruction=>FieldLeadReady?"Return to the shelter and file your report in this journal.":ActiveFieldLead switch
        {
            RangerLead=>fieldLeadStep==0?"Walk to the far end of the Reedwater boardwalk.":"Read the note just inside the ranger cabin.",
            MercyLead=>!staffPass?"Read the admissions note at Mercy Hospital.":!pharmacyOpened?"Restore power upstairs and release the pharmacy lock.":"Inspect the ward log upstairs.",
            DispatchLead=>fieldLeadStep==0?"Restore power and broadcast from the upstairs County dispatch radio.":"Inspect the incident log at the fire station.",
            FoxgloveLead=>fieldLeadStep==0?"Read the crew log in the Foxglove campsite hut.":"Cross-check the note inside the ranger cabin.",
            RailLead=>fieldLeadStep==0?"Read the manifest in the Rail workshop.":fieldLeadStep==1?"Restore power and test the repaired freight signal.":"Open and inspect the sealed freight fuel reserve.",
            ReconLead=>"Watch two living members of either night procession from 5–13 m: crouch, hold still, switch your flashlight off and avoid pursuit.",
            _=>"Choose a lead from the shelter after the clinic supply run."
        };
        public bool FieldLeadDestination(out float x,out float z)
        {
            x=z=0;
            if(FieldLeadReady)return true;
            Fitting target=null;
            switch(ActiveFieldLead)
            {
                case ReconLead:return WatchDestination(out x,out z);
                case RangerLead:
                    if(fieldLeadStep==0){x=Reedwater.PierStart+.46f;z=Reedwater.Z;return true;}
                    target=ByKey(Reedwater.Cabin)?.Find(Fixture.Note);break;
                case MercyLead:
                    if(!staffPass)target=ByKey(Parcel.Mercy)?.Find(Fixture.Note);
                    else
                    {
                        var h=ByKey(Parcel.WardFloor);
                        target=h?.Find(pharmacyOpened?Fixture.Note:h.Power?Fixture.Medicine:Fixture.Panel);
                    }
                    break;
                case RailLead:
                    var yard=ByKey(RailYard.Id);
                    target=fieldLeadStep==0?yard?.Find(Fixture.Note):fieldLeadStep==1?(yard?.Power==true?RailSignal:yard?.Find(Fixture.Panel)):
                        yard?.items.Find(f=>f.id==RailYard.Cache);break;
                case FoxgloveLead:
                    target=ByKey(fieldLeadStep==0?Foxglove.Hut:Reedwater.Cabin)?.Find(Fixture.Note);break;
                case DispatchLead:
                    if(fieldLeadStep==0)
                    {
                        var h=ByKey(Parcel.PoliceFloor);
                        target=h?.Find(h.Power?Fixture.Radio:Fixture.Panel);
                    }
                    else target=ByKey(Parcel.FireStation)?.Find(Fixture.Note);
                    break;
            }
            if(target==null)return false;
            x=target.X;z=target.Z;return true;
        }
        void CheckFieldLeadPosition()
        {
            if(ActiveFieldLead!=RangerLead || fieldLeadStep!=0 || level!=0 || driver!=0 || boarding!=0 || !Reedwater.Pier(X,Z) ||
                X>Reedwater.PierStart+1.15f)return;
            fieldLeadStep=1;Milestone("Boardwalk surveyed • Read the ranger's note next");
        }
        void FieldLeadInspect(Fitting o)
        {
            if(o.house==null || FieldLeadReady)return;
            if(ActiveFieldLead==RailLead && fieldLeadStep==2 && o.id==RailYard.Cache && !o.state.locked)
            {
                fieldLeadStep=3;Milestone("Field report ready • Return to the shelter");return;
            }
            if(o.kind!=Fixture.Note)return;
            if(ActiveFieldLead==RailLead && fieldLeadStep==0 && o.house.id==RailYard.Id)
            {
                fieldLeadStep=1;Milestone("Freight manifest copied • Test the signal next");return;
            }
            if(ActiveFieldLead==FoxgloveLead && fieldLeadStep==0 && o.house.id==Foxglove.Hut)
            {
                fieldLeadStep=1;Milestone("Foxglove log copied • Check the ranger cabin note");return;
            }
            if(ActiveFieldLead==FoxgloveLead && fieldLeadStep==1 && o.house.id==Reedwater.Cabin ||
                ActiveFieldLead==RangerLead && fieldLeadStep==1 && o.house.id==Reedwater.Cabin ||
               ActiveFieldLead==MercyLead && pharmacyOpened && o.house.id==Parcel.WardFloor ||
               ActiveFieldLead==DispatchLead && fieldLeadStep==1 && o.house.id==Parcel.FireStation)
            {
                fieldLeadStep=FieldEnd(ActiveFieldLead);
                Milestone("Field report ready • Return to the shelter");
            }
        }
        void FieldLeadRailSignal()
        {
            if(ActiveFieldLead!=RailLead || fieldLeadStep!=1)return;
            fieldLeadStep=2;Milestone("Rail signal verified • Inspect the freight reserve");
        }
        void FieldLeadBroadcast()
        {
            if(ActiveFieldLead!=DispatchLead || fieldLeadStep!=0)return;
            fieldLeadStep=1;Milestone("Dispatch copied • Check the fire crew's incident log");
        }
    }
}

