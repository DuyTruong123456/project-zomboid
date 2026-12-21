using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int CalderMillTracking=32,CalderMillOpen=1,CalderMillFiled=2;
        const int CalderYard=81;
        public int calderMillStatus,calderMillEvidence;
        public float calderMillOpenedAt,calderMillNoteAt,calderMillBayAt,calderMillDressingAt,calderMillFiledAt;
        bool CalderMillEligible=>Origin==SurvivorOrigin.FireResponder&&PersonalStoryCompleted&&calderStationStatus is CalderStationShelter or CalderStationAccess;
        public bool CalderMillDiscovered=>CalderMillEligible&&calderMillStatus>0;
        public bool CalderMillActive=>CalderMillDiscovered&&calderMillStatus==CalderMillOpen;
        public int CalderMillRow=>EliWeatherRow+(EliWeatherDiscovered?1:0);
        Parcel CalderMillSite=>ByKey(CalderYard);
        Fitting CalderMillNote=>CalderMillSite?.Find(Fixture.Note);
        Fitting CalderMillCrate=>CalderMillSite?.items.Find(o=>o.kind==Fixture.Box);
        Fitting CalderMillBench=>CalderMillSite?.Find(Fixture.Workbench);
        // Heat already tracks the original fire and burn into the first crate.
        // Neither this mission nor its restore code can create a new fire.
        public bool CalderMillCold=>fires.Exists(b=>b.building==CalderYard&&b.charred)&&!fires.Exists(b=>b.building==CalderYard&&b.Active);
        bool CalderMillSafe=>CalderMillCold&&!LocalCampDanger(4)&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&CalderMillSite.Contains(e.x,e.z));
        bool CalderMillSpread=>CalderMillCrate?.state.condition==0||
            fires.Exists(b=>b.building==CalderYard&&Distance(b.x,b.z,-2.89f,12.83f)<.3f&&(b.age>0||b.charred));
        public bool CalderMillCanSurvey=>CalderMillActive&&calderMillNoteAt>0&&calderMillBayAt<=0&&CalderMillSafe&&CalderNear(CalderMillCrate);
        public bool CalderMillCanFile=>CalderMillActive&&calderMillDressingAt>0&&CalderMillSafe&&CalderNear(CalderMillNote);
        public string CalderMillLabel=>calderMillStatus==CalderMillFiled?
            calderMillEvidence==2?"Spread aftermath filed":"Contained aftermath filed":calderMillDressingAt>0?"RETURN":"Active";
        public string CalderMillObjective=>!CalderMillActive?CalderMillLabel:
            !CalderMillCold?"Wait for the timber yard fire to go out":
            calderMillNoteAt<=0?"Read the timber yard log":
            calderMillBayAt<=0?"Inspect the original storage bay":
            calderMillDressingAt<=0?"Make a field dressing at the mill workbench":"File the cold mill report at the timber yard log";
        public string CalderMillInstruction=>calderMillStatus switch{
            CalderMillFiled when calderMillEvidence==2=>"Calder recorded real evidence of spread into the storage bay, and made a dressing at the surviving mill workbench. Damaged stock was not replaced.",
            CalderMillFiled=>"Calder recorded a cold mill with no evidence of spread into the storage bay, and made a dressing at the surviving workbench. The report describes that visit, not permanent safety.",
            CalderMillOpen when !CalderMillCold=>"The original timber yard fire is still active. Wait outside while it burns down, or use the existing water carried in your jug or pack to douse it safely.",
            CalderMillOpen when calderMillBayAt<=0=>"When the yard is cold and clear, read the original entry note. Inspect the side storage bay by the first crate. An emptied or removed crate does not conceal the original fire evidence.",
            CalderMillOpen when calderMillDressingAt<=0=>"Use the crafting ledger's Field dressing recipe beside this mill's actual workbench. It consumes one cloth and makes an ordinary bandage; a dressing made elsewhere does not count.",
            CalderMillOpen=>"The cold yard, storage bay, and working bench are recorded. Return to the original timber yard note to file this historical report.",
            _=>"After filing the station readiness report, reopen the actual fire station dispatch log."};
        void ObserveCalderMillNote(Fitting o)
        {
            if(CalderMillEligible&&calderMillStatus==0&&o==CalderLog&&CalderNear(o))
            {calderMillStatus=CalderMillOpen;calderMillOpenedAt=MealNow;LogEntry("Calder reopened the dispatch for the cold mill");}
            if(CalderMillActive&&calderMillNoteAt<=0&&o==CalderMillNote&&CalderMillSafe&&CalderNear(o))
            {calderMillNoteAt=MealNow;LogEntry("Calder checked the cold timber yard log");}
        }
        public string InspectCalderMillBay()
        {
            if(!CalderMillCanSurvey)return "Reach the original storage bay safely";
            calderMillEvidence=CalderMillSpread?2:1;calderMillBayAt=MealNow;
            string m=calderMillEvidence==2?"Storage bay shows real fire spread":"Storage bay shows no fire spread";
            LogEntry(m);return m;
        }
        bool CalderMillCraftSite=>CalderMillActive&&calderMillBayAt>0&&calderMillDressingAt<=0&&CalderMillSafe&&
            CalderNear(CalderMillBench)&&CraftFixtureNear(CalderMillBench);
        void ObserveCalderMillDressing()
        {
            if(!CalderMillCraftSite)return;
            calderMillDressingAt=MealNow;LogEntry("Calder made a real dressing at the cold mill");
        }
        public string FileCalderMill()
        {
            if(calderMillStatus==CalderMillFiled)return "Cold mill report already filed";
            if(!CalderMillCanFile)return "Return safely to the cold timber yard log";
            calderMillStatus=CalderMillFiled;calderMillFiledAt=MealNow;if(tracking==CalderMillTracking)tracking=0;
            LogEntry(CalderMillLabel);return CalderMillLabel;
        }
        public bool TrackCalderMill()
        {
            if(!CalderMillActive)return false;tracking=CalderMillTracking;pin=-1;ClearGuide();return true;
        }
        public bool CalderMillDestination(out float x,out float z)
        {
            x=z=0;if(!CalderMillActive)return false;
            if(level==0&&!CalderMillCold){x=CalderMillSite.x;z=CalderMillSite.z-CalderMillSite.d-1.7f;return true;}
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                calderMillNoteAt<=0||calderMillDressingAt>0?CalderMillNote:calderMillBayAt<=0?CalderMillCrate:CalderMillBench;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public void RestoreCalderMill()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!CalderMillEligible||calderMillStatus<0||calderMillStatus>CalderMillFiled||calderMillStatus>0&&!At(calderMillOpenedAt))calderMillStatus=0;
            if(calderMillStatus==0)calderMillOpenedAt=0;
            if(calderMillStatus==0||!At(calderMillNoteAt)||calderMillNoteAt<calderMillOpenedAt)calderMillNoteAt=0;
            if(calderMillNoteAt<=0||!At(calderMillBayAt)||calderMillBayAt<calderMillNoteAt||calderMillEvidence is not (1 or 2))
            {calderMillBayAt=0;calderMillEvidence=0;}
            if(calderMillBayAt<=0||!At(calderMillDressingAt)||calderMillDressingAt<calderMillBayAt+7.99f)calderMillDressingAt=0;
            if(calderMillStatus==CalderMillFiled&&(calderMillDressingAt<=0||!At(calderMillFiledAt)||calderMillFiledAt<calderMillDressingAt))calderMillStatus=CalderMillOpen;
            if(calderMillStatus!=CalderMillFiled)calderMillFiledAt=0;
            if(!CalderMillActive&&tracking==CalderMillTracking)tracking=0;
        }
    }
}
