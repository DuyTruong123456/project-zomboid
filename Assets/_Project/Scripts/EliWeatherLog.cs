using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int EliWeatherTracking=31,EliWeatherOpen=1,EliWeatherFiled=2;
        public const string EliWeatherListen="Record the weather change";
        public int eliWeatherStatus;
        public bool eliWeatherRainAfter;
        public float eliWeatherStartAt,eliWeatherLogAt,eliWeatherPaidAt,eliWeatherTunedAt,eliWeatherBoundary,eliWeatherBeforeAt,eliWeatherAfterAt,eliWeatherFiledAt;
        bool EliWeatherEligible=>Origin==SurvivorOrigin.RailTechnician&&PersonalStoryCompleted&&eliShiftStatus is EliShiftBackup or EliShiftMains;
        public bool EliWeatherDiscovered=>EliWeatherEligible&&eliWeatherStatus>0;
        public bool EliWeatherActive=>EliWeatherDiscovered&&eliWeatherStatus==EliWeatherOpen;
        public int EliWeatherRow=>NoaWinterRow+(NoaWinterDiscovered?1:0);
        Parcel EliPost=>ByKey(Parcel.ObservationPost);
        Fitting EliObservationLog=>EliPost?.Find(Fixture.Note);
        Fitting EliReceiver=>EliPost?.items.Find(o=>o.kind==Fixture.Radio&&o.label=="Weather receiver");
        public float EliWeatherSampleX=>EliPost.x;
        public float EliWeatherSampleZ=>EliPost.z-EliPost.d-1.65f;
        bool EliWeatherNear(Fitting o)=>o!=null&&EliOnFoot&&level==o.house.Level&&o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&
            o.house.Sight(X,Z,o.X,o.Z);
        bool EliWeatherReceiverLive=>EliReceiver!=null&&EliPost.Power&&EliReceiver.state.on&&!EliReceiver.state.broken;
        public bool EliWeatherVerified=>eliWeatherAfterAt>0;
        public bool EliWeatherExpired=>eliWeatherBoundary>0&&!EliWeatherVerified&&
            (eliWeatherBeforeAt<=0?MealNow>=eliWeatherBoundary:MealNow>eliWeatherBoundary+30);
        bool EliAtSample=>EliOnFoot&&inside==null&&!RainCover&&Range(EliWeatherSampleX,EliWeatherSampleZ)<=1.8f&&
            Clear(X,Z,EliWeatherSampleX,EliWeatherSampleZ);
        public bool EliWeatherCanSample=>EliWeatherActive&&EliAtSample&&eliWeatherBoundary>0&&!EliWeatherVerified&&!EliWeatherExpired&&
            (eliWeatherBeforeAt<=0?MealNow<eliWeatherBoundary&&Raining!=eliWeatherRainAfter:MealNow>=eliWeatherBoundary&&Raining==eliWeatherRainAfter);
        public bool EliWeatherCanFile=>EliWeatherActive&&EliWeatherVerified&&EliWeatherNear(EliObservationLog);
        public bool EliWeatherCanListen(Fitting o)=>EliWeatherActive&&eliWeatherLogAt>0&&!EliWeatherVerified&&o==EliReceiver&&
            EliWeatherNear(o)&&(eliWeatherBoundary<=0||EliWeatherExpired);
        public string EliWeatherLabel=>eliWeatherStatus==EliWeatherFiled?"Weather handover filed":EliWeatherVerified?"RETURN":"Active";
        public string EliWeatherObjective=>!EliWeatherActive?EliWeatherLabel:
            eliWeatherLogAt<=0?"Inspect the observation log":
            EliWeatherVerified?"File the weather handover at the observation log":
            !EliWeatherReceiverLive&&(eliWeatherBoundary<=0||EliWeatherExpired)?"Power the observation weather receiver":
            eliWeatherBoundary<=0||EliWeatherExpired?"Record the next change at the weather receiver":
            eliWeatherBeforeAt<=0?"Take the before reading outside":
            "Verify the weather change outside";
        public string EliWeatherInstruction=>eliWeatherStatus switch{
            EliWeatherFiled=>"Eli matched a working receiver's forecast to two exposed observations at the post. This is a historical handover, not a permanent weather forecast.",
            EliWeatherOpen when eliWeatherLogAt<=0=>"The freight manifest referred to the listening crew at the Red Cordon Observation Post. Inspect their original log to continue the handover.",
            EliWeatherOpen when EliWeatherVerified=>"Both exposed readings match the original recorded forecast. File safely at the observation log.",
            EliWeatherOpen when eliWeatherBoundary<=0||EliWeatherExpired=>"Restore and switch on the post's weather receiver. Record the next real rain or dry boundary. The field logger costs one battery only; a missed window can be re-recorded without another.",
            EliWeatherOpen=>"Take the first reading just outside the post before the displayed time. Return to the same exposed marker during the first 30 minutes after the change and take the second reading.",
            _=>"After Eli's backup shift report, reread the Sawtooth freight manifest."};
        void ObserveEliWeatherNote(Fitting o)
        {
            if(EliWeatherEligible&&eliWeatherStatus==0&&o?.label==RailYard.Manifest&&EliNear(o))
            {eliWeatherStatus=EliWeatherOpen;eliWeatherStartAt=MealNow;LogEntry("Eli reopened the manifest for a weather handover");}
            if(EliWeatherActive&&eliWeatherLogAt<=0&&o==EliObservationLog&&EliWeatherNear(o))
            {eliWeatherLogAt=MealNow;LogEntry("Eli read the original observation log");}
        }
        string TuneEliWeather(Fitting o)
        {
            if(!EliWeatherCanListen(o)||!EliWeatherReceiverLive||!TryWeatherOutlook(out var outlook))return "Use the powered observation receiver safely";
            if(outlook.Count<2)return "No change in this outlook • listen later";
            if(eliWeatherPaidAt<=0)
            {
                if(!bag.Take(Item.Cell))return "Bring a battery for the weather logger";
                eliWeatherPaidAt=MealNow;
            }
            eliWeatherTunedAt=MealNow;eliWeatherBoundary=outlook[0].End+1440;eliWeatherRainAfter=outlook[1].Rain;
            eliWeatherBeforeAt=eliWeatherAfterAt=0;
            LogEntry("Eli recorded a real weather change from the receiver");return "Weather change recorded";
        }
        public string SampleEliWeather()
        {
            if(!EliWeatherCanSample)return "Return outside the post within the recorded window";
            if(eliWeatherBeforeAt<=0){eliWeatherBeforeAt=MealNow;LogEntry("Eli took the first exposed weather reading");return "First weather reading recorded";}
            eliWeatherAfterAt=MealNow;LogEntry("Eli verified the actual change outside");return "Weather change verified";
        }
        public string FileEliWeather()
        {
            if(eliWeatherStatus==EliWeatherFiled)return "Weather handover already filed";
            if(!EliWeatherCanFile)return "Return safely to the observation log";
            eliWeatherStatus=EliWeatherFiled;eliWeatherFiledAt=MealNow;if(tracking==EliWeatherTracking)tracking=0;
            LogEntry(EliWeatherLabel);return EliWeatherLabel;
        }
        public bool TrackEliWeather()
        {
            if(!EliWeatherActive)return false;tracking=EliWeatherTracking;pin=-1;ClearGuide();return true;
        }
        public bool EliWeatherDestination(out float x,out float z)
        {
            x=z=0;if(!EliWeatherActive)return false;
            if(level==0&&eliWeatherBoundary>0&&!EliWeatherExpired&&!EliWeatherVerified){x=EliWeatherSampleX;z=EliWeatherSampleZ;return true;}
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                eliWeatherLogAt<=0||EliWeatherVerified?EliObservationLog:!EliPost.Power?EliPost.Find(Fixture.Panel):EliReceiver;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public void RestoreEliWeather()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!EliWeatherEligible||eliWeatherStatus<0||eliWeatherStatus>EliWeatherFiled||eliWeatherStatus>0&&!At(eliWeatherStartAt))eliWeatherStatus=0;
            if(eliWeatherStatus==0)eliWeatherStartAt=0;
            if(eliWeatherStatus==0||!At(eliWeatherLogAt)||eliWeatherLogAt<eliWeatherStartAt)eliWeatherLogAt=0;
            if(eliWeatherLogAt<=0||!At(eliWeatherPaidAt)||eliWeatherPaidAt<eliWeatherLogAt)eliWeatherPaidAt=0;
            if(eliWeatherPaidAt<=0||!At(eliWeatherTunedAt)||eliWeatherTunedAt<eliWeatherPaidAt||
                !(eliWeatherBoundary>eliWeatherTunedAt&&eliWeatherBoundary<=eliWeatherTunedAt+361))
            {eliWeatherTunedAt=eliWeatherBoundary=0;eliWeatherRainAfter=false;}
            if(eliWeatherBoundary<=0||!At(eliWeatherBeforeAt)||eliWeatherBeforeAt<eliWeatherTunedAt||eliWeatherBeforeAt>=eliWeatherBoundary)eliWeatherBeforeAt=0;
            if(eliWeatherBeforeAt<=0||!At(eliWeatherAfterAt)||eliWeatherAfterAt<eliWeatherBoundary||eliWeatherAfterAt>eliWeatherBoundary+30)eliWeatherAfterAt=0;
            if(eliWeatherStatus==EliWeatherFiled&&(eliWeatherAfterAt<=0||!At(eliWeatherFiledAt)||eliWeatherFiledAt<eliWeatherAfterAt))eliWeatherStatus=EliWeatherOpen;
            if(eliWeatherStatus!=EliWeatherFiled)eliWeatherFiledAt=0;
            if(!EliWeatherActive&&tracking==EliWeatherTracking)tracking=0;
        }

        // Fourth original chapter opens only on a locally verified real
        // regional mains outage, after Eli's earlier completed handover.
        public const int EliGridTracking=39;
        public int eliGridOutagePanel,eliGridLivePanel;
        public float eliGridOutageAt,eliGridLiveAt,eliGridFiledAt;
        bool EliGridEligible=>EliWeatherEligible&&eliWeatherStatus==EliWeatherFiled;
        public bool EliGridDiscovered=>EliGridEligible&&eliGridOutageAt>0;
        public bool EliGridActive=>EliGridDiscovered&&eliGridFiledAt<=0;
        public bool EliGridReady=>eliGridLiveAt>0;
        public bool EliGridCanFile=>EliGridActive&&EliGridReady&&EliWeatherNear(EliObservationLog);
        public int EliGridRow=>NoaWildRow+(NoaWildDiscovered?1:0);
        Fitting EliGridPanel(int id)=>id>0?ByKey(id/100)?.items.Find(o=>o.id==id&&o.kind==Fixture.Panel):null;
        int EliGridFeeder(Fitting o)=>o?.house!=null?ResidentialMains.Feeder(o.house.id):ResidentialMains.Unrestricted;
        bool EliGridRegional(Fitting o)=>EliGridFeeder(o) is ResidentialMains.AshTerracesFeeder or ResidentialMains.WillowFeeder;
        public string EliGridLabel=>eliGridFiledAt>0?"Feeder comparison filed":EliGridReady?"RETURN":"Active";
        public string EliGridObjective=>!EliGridActive?EliGridLabel:EliGridReady?"File both feeder readings at the observation log":"Inspect a live panel on the other residential feeder";
        public string EliGridInstruction=>eliGridFiledAt>0?
            "Eli recorded an outage and a live reading on different residential feeders. Both are dated observations; the rolling schedule continues independently.":
            EliGridReady?"Both readings are genuine and dated. Return to the Red Cordon observation post to file the comparison.":
            "A switched-on panel has lost mains supply. Eli recognized the staggered failures from the old freight network. Inspect a switched-on, powered panel in the other neighborhood. Turning off a switch is not evidence of a grid outage.";
        public string EliGridNeighborhood(int panel)=>EliGridFeeder(EliGridPanel(panel))==ResidentialMains.AshTerracesFeeder?"Ash terraces":"Willow park";
        void ObserveEliGridPanel(Fitting o)
        {
            if(!EliGridEligible||eliGridFiledAt>0||o?.kind!=Fixture.Panel||!EliGridRegional(o)||!EliWeatherNear(o)||
                o.state.broken||o.state.removed||!o.state.on||ByKey(o.house.id)?.items.Contains(o)!=true)return;
            if(eliGridOutageAt<=0&&!o.house.MainsAvailable)
            {
                eliGridOutagePanel=o.id;eliGridOutageAt=MealNow;
                LogEntry("Eli recorded an actual residential feeder outage");
            }
            else if(eliGridOutageAt>0&&eliGridLiveAt<=0&&EliGridFeeder(o)!=EliGridFeeder(EliGridPanel(eliGridOutagePanel))&&o.house.MainsAvailable&&o.house.Power)
            {
                eliGridLivePanel=o.id;eliGridLiveAt=MealNow;
                LogEntry("Eli recorded a live reading on the other feeder");
            }
        }
        public bool TrackEliGrid()
        {
            if(!EliGridActive)return false;tracking=EliGridTracking;pin=-1;ClearGuide();return true;
        }
        public bool EliGridDestination(out float x,out float z)
        {
            x=z=0;if(!EliGridActive)return false;
            Fitting o=level!=0?ByKey(level)?.Find(Fixture.Stairs):EliGridReady?EliObservationLog:
                ByKey(EliGridFeeder(EliGridPanel(eliGridOutagePanel))==ResidentialMains.AshTerracesFeeder?43:19)?.Find(Fixture.Panel);
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileEliGrid()
        {
            if(eliGridFiledAt>0)return "Feeder comparison already filed";
            if(!EliGridCanFile)return "Return safely to the observation log";
            eliGridFiledAt=MealNow;if(tracking==EliGridTracking)tracking=0;LogEntry(EliGridLabel);return EliGridLabel;
        }
        public void RestoreEliGrid()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            var first=EliGridPanel(eliGridOutagePanel);var second=EliGridPanel(eliGridLivePanel);
            if(!EliGridEligible||!Stamp(eliGridOutageAt)||eliGridOutageAt<eliWeatherFiledAt||!EliGridRegional(first)||
                ResidentialMains.Available(EliGridFeeder(first),eliGridOutageAt))
            {eliGridOutagePanel=0;eliGridOutageAt=0;}
            if(eliGridOutageAt<=0||!Stamp(eliGridLiveAt)||eliGridLiveAt<eliGridOutageAt||!EliGridRegional(second)||
                EliGridFeeder(first)==EliGridFeeder(second)||!ResidentialMains.Available(EliGridFeeder(second),eliGridLiveAt))
            {eliGridLivePanel=0;eliGridLiveAt=0;}
            if(eliGridLiveAt<=0||!Stamp(eliGridFiledAt)||eliGridFiledAt<eliGridLiveAt)eliGridFiledAt=0;
            if(!EliGridActive&&tracking==EliGridTracking)tracking=0;
        }

        // Fifth original local chapter: independently test a real backup
        // supply at another authored property, not repair a county feeder.
        public const int EliBackupTracking=47;
        public int eliBackupGenerator;
        public float eliBackupPaidAt,eliBackupVerifiedAt,eliBackupFiledAt;
        bool EliBackupEligible=>EliGridEligible&&eliGridFiledAt>0;
        Fitting EliBackupFitting=>eliBackupGenerator>0?ByKey(eliBackupGenerator/100)?.items.Find(o=>o.id==eliBackupGenerator&&o.kind==Fixture.Generator):null;
        public bool EliBackupDiscovered=>EliBackupEligible&&eliBackupPaidAt>0;
        public bool EliBackupActive=>EliBackupDiscovered&&eliBackupFiledAt<=0;
        public bool EliBackupVerified=>eliBackupVerifiedAt>0;
        public bool EliBackupCanFile=>EliBackupActive&&EliBackupVerified&&EliWeatherNear(EliObservationLog);
        public int EliBackupRow=>MorganGardenRow+(MorganGardenDiscovered?1:0);
        public string EliBackupPlace=>EliBackupFitting?.house.name??"Greywood";
        public string EliBackupLabel=>eliBackupFiledAt>0?"Backup test filed":EliBackupVerified?"RETURN":"Active";
        public string EliBackupObjective=>!EliBackupActive?EliBackupLabel:EliBackupVerified?"File the independent backup test at the observation log":"Switch on the paid local generator with mains unavailable or isolated";
        public string EliBackupInstruction=>eliBackupFiledAt>0?
            "Eli recorded local backup power supplied by a real fueled generator. The test did not restore the regional mains, and its limited fuel continues to run down.":
            EliBackupVerified?"The paid generator supplied the property without mains power. Return to the Red Cordon observation log to record the test.":
            "Eli paid one real fuel can into a different property's generator while its mains supply was absent or switched off. Switch on that same generator to verify local backup power. This is a test, not a claim that a feeder is repaired.";
        bool EliBackupLocal(Fitting o)=>o!=null&&o.kind==Fixture.Generator&&o.house.id!=Parcel.ObservationPost&&!o.state.removed&&!o.state.broken&&EliWeatherNear(o);
        bool EliBackupMainsIsolated(Parcel h)=>!h.MainsAvailable||h.Find(Fixture.Panel)?.state.on!=true;
        void ObserveEliBackupFuel(Fitting o,int previous)
        {
            if(!EliBackupEligible||EliBackupVerified||!EliBackupLocal(o)||previous<0||o.state.fuel!=previous+3||o.state.on||!EliBackupMainsIsolated(o.house)||o.house.Power)return;
            eliBackupGenerator=o.id;eliBackupPaidAt=MealNow;LogEntry("Eli paid fuel for a local independent backup test");
        }
        void ObserveEliBackupStart(Fitting o)
        {
            if(!EliBackupActive||EliBackupVerified||o!=EliBackupFitting||!EliBackupLocal(o)||!EliBackupMainsIsolated(o.house)||!o.state.on||o.state.fuel<=0||!o.house.Power)return;
            eliBackupVerifiedAt=MealNow;LogEntry("Eli verified actual local power from the paid generator");
        }
        public bool TrackEliBackup()
        {
            if(!EliBackupActive)return false;tracking=EliBackupTracking;pin=-1;ClearGuide();return true;
        }
        public bool EliBackupDestination(out float x,out float z)
        {
            x=z=0;if(!EliBackupActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):EliBackupVerified?EliObservationLog:EliBackupFitting;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileEliBackup()
        {
            if(eliBackupFiledAt>0)return "Backup test already filed";
            if(!EliBackupCanFile)return "Return safely to the observation log";
            eliBackupFiledAt=MealNow;if(tracking==EliBackupTracking)tracking=0;LogEntry(EliBackupLabel);return EliBackupLabel;
        }
        public void RestoreEliBackup()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            var o=EliBackupFitting;
            if(!EliBackupEligible||!Stamp(eliBackupPaidAt)||eliBackupPaidAt<eliGridFiledAt||o==null||o.house.id==Parcel.ObservationPost)
            {eliBackupPaidAt=0;eliBackupGenerator=0;}
            if(eliBackupPaidAt<=0||!Stamp(eliBackupVerifiedAt)||eliBackupVerifiedAt<eliBackupPaidAt)eliBackupVerifiedAt=0;
            if(eliBackupVerifiedAt<=0||!Stamp(eliBackupFiledAt)||eliBackupFiledAt<eliBackupVerifiedAt)eliBackupFiledAt=0;
            if(!EliBackupActive&&tracking==EliBackupTracking)tracking=0;
        }
    }
    public static class EliGridChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Eli grid: "+why);}
        static void At(Expedition g,Fitting o)
        {
            g.level=o.house.Level;g.climb=0;
            for(int i=0;i<16;i++)
            {
                double a=i*Math.PI/8;g.X=g.CameraX=o.X+.85f*(float)Math.Cos(a);g.Z=g.CameraZ=o.Z+.85f*(float)Math.Sin(a);
                g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                if(o.house.Contains(g.X,g.Z)&&o.house.Sight(g.X,g.Z,o.X,o.Z)&&g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.22f))return;
            }
            throw new Exception("Eli grid: actual fitting approach unavailable");
        }
        public static void ObserveBackup(Expedition g)
        {
            Need(g.eliGridFiledAt>0&&!g.EliBackupDiscovered,"actual fifth hidden until local paid backup");
            Fitting gen=null;
            foreach(var h in g.parcels)
            {
                if(h.id==Parcel.ObservationPost)continue;var candidate=h.Find(Fixture.Generator);
                if(candidate==null||candidate.state.removed||candidate.state.on)continue;
                gen=candidate;break;
            }
            Need(gen!=null,"actual original unused generator");
            var panel=gen.house.Find(Fixture.Panel);
            if(panel!=null&&panel.state.on){At(g,panel);g.Act(panel,"Switch off");}
            At(g,gen);Need(!gen.house.Power&&!g.EliBackupDiscovered,"real isolated local supply");
            if(gen.state.broken)
            {
                Need(g.bag.Add(Item.Parts),"fixture repair scrap");int scraps=g.bag.Count(Item.Parts);g.Act(gen,"Repair");
                Need(!gen.state.broken&&g.bag.Count(Item.Parts)==scraps-1&&!g.EliBackupDiscovered,"actual paid generator restoration, no fuel receipt yet");
            }
            g.Act(gen,"Inspect");Need(!g.EliBackupDiscovered,"inspection alone no credit");
            Need(g.bag.Add(Item.Fuel),"fixture one finite fuel can");int fuel=g.bag.Count(Item.Fuel),prior=gen.state.fuel;
            g.Act(gen,"Refuel");Need(gen.state.fuel==prior+3&&g.bag.Count(Item.Fuel)==fuel-1&&g.EliBackupActive&&!g.EliBackupVerified&&g.TrackEliBackup(),"actual fuel paid once, not yet powered");
            Need(g.Destination(out float x,out float z)&&Expedition.Distance(x,z,gen.X,gen.Z)<.01f,"real same generator local target");
            g.Act(gen,"Switch on");
            Need(gen.state.on&&gen.house.Power&&g.EliBackupVerified&&g.eliBackupVerifiedAt>=g.eliBackupPaidAt,"actual independent live supply");
            Need(ObjectiveInbox.Build(g).Exists(r=>r.Kind==ObjectiveInboxKind.EliBackup&&r.Tracked&&r.Selection==g.EliBackupRow)&&g.FileEliBackup()=="Return safely to the observation log","tracked return, no remote report");
        }
        public static void Observe(Expedition g)
        {
            Need(g.eliWeatherStatus==Expedition.EliWeatherFiled&&!g.EliGridDiscovered,"fourth chapter hidden until actual outage");
            g.scares=false;g.health=100;g.hunger=g.thirst=g.fatigue=0;g.Energy=1;
            g.day=Math.Max(31,g.day+1);g.minutes=450;g.clockResidual=0;
            var a=g.ByKey(19).Find(Fixture.Panel);var other=g.ByKey(21).Find(Fixture.Panel);var w=g.ByKey(43).Find(Fixture.Panel);
            Need(!a.house.MainsAvailable&&w.house.MainsAvailable&&a.state.on&&w.state.on,"real staggered neighborhood supplies");
            At(g,w);g.Act(w,"Inspect");Need(!g.EliGridDiscovered,"working panel alone does not trigger outage record");
            At(g,a);g.Act(a,"Switch off");g.Act(a,"Inspect");Need(!g.EliGridDiscovered,"manually switched-off panel no evidence");
            g.Act(a,"Switch on");g.Act(a,"Inspect");
            Need(g.EliGridActive&&g.eliGridOutagePanel==a.id&&!g.EliGridReady&&g.TrackEliGrid(),"actual local outage first reading");
            Need(g.Destination(out float x,out float z)&&Expedition.Distance(x,z,w.X,w.Z)<.01f,"known other residential feeder destination");
            At(g,other);g.Act(other,"Inspect");Need(!g.EliGridReady,"same feeder another house not a distinct reading");
            At(g,w);g.Act(w,"Switch off");g.Act(w,"Inspect");Need(!g.EliGridReady,"live feeder with panel switched off cannot be certified");
            g.Act(w,"Switch on");g.Act(w,"Inspect");
            Need(g.EliGridReady&&g.eliGridLivePanel==w.id&&g.eliGridLiveAt>=g.eliGridOutageAt,"actual other live feeder reading");
            Need(ObjectiveInbox.Build(g).Exists(r=>r.Kind==ObjectiveInboxKind.EliGrid&&r.Tracked&&r.Selection==g.EliGridRow),"real tracked fourth story");
            Need(g.FileEliGrid()=="Return safely to the observation log","no remote record");
        }
    }
}
