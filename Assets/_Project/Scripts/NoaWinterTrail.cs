using System;
using System.Linq;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int NoaWinterTracking=30,NoaWinterOpen=1,NoaWinterFiled=2;
        public const string NoaWinterPrepareAction="Prepare winter trail flags";
        public int noaWinterStatus;
        public float noaWinterStartAt,noaWinterPreparedAt,noaWinterSurveyAt,noaWinterFiledAt;
        [NonSerialized] int noaWinterNext;
        [NonSerialized] float noaWinterX,noaWinterZ;
        // Existing eastern approach and ranger spur; neither the pond crossing
        // nor the west junction of the separate Alderbreak paper map.
        public static readonly (float x,float z)[] NoaWinterPosts={
            Reedwater.Trails[0][1],Reedwater.Trails[0][2],Reedwater.Trails[0][3],
            Reedwater.Trails[1][1],Reedwater.Trails[1][2]};
        bool NoaWinterEligible=>Origin==SurvivorOrigin.ForestSurveyor&&PersonalStoryCompleted&&noaWaystationStatus is NoaWaystationWater or NoaWaystationRest;
        public bool NoaWinterDiscovered=>NoaWinterEligible&&noaWinterStatus>0;
        public bool NoaWinterActive=>NoaWinterDiscovered&&noaWinterStatus==NoaWinterOpen;
        public bool NoaWinterSurveyed=>noaWinterSurveyAt>0;
        public int NoaWinterChecks=>NoaWinterSurveyed?NoaWinterPosts.Length:noaWinterNext;
        public int NoaWinterRow=>AlderMapChronicleIndex+(AlderMapDiscovered?1:0);
        public bool NoaWinterFrost=>CountyFrostAppearance.Condition(this)!=GroundFrost.None;
        public bool NoaWinterCanPrepare(Fitting o)=>NoaWinterActive&&noaWinterPreparedAt<=0&&o==NoaRangerNote&&NoaNearNote(o);
        public bool NoaWinterCanFile=>NoaWinterActive&&NoaWinterSurveyed&&NoaNearNote(NoaRangerNote);
        public string NoaWinterLabel=>noaWinterStatus==NoaWinterFiled?"Winter survey filed":NoaWinterSurveyed?"RETURN":"Active";
        public string NoaWinterObjective=>!NoaWinterActive?NoaWinterLabel:
            noaWinterPreparedAt<=0?"Prepare flags at the ranger notebook":NoaWinterSurveyed?"File the winter survey at the ranger notebook":
            !NoaWinterFrost?"Wait for dry winter ground frost":noaWinterNext<=0?"Walk to the eastern trail start":"Follow the next frosted trail bend";
        public string NoaWinterInstruction=>noaWinterStatus switch{
            NoaWinterFiled=>"Noa walked the real eastern ridge in frost and marked the approach to the ranger cabin. The record is historical; changing weather can hide the trail again.",
            NoaWinterOpen when noaWinterPreparedAt<=0=>"Noa returned to the Foxglove log. At the ranger cabin, use its notebook to cut one cloth into trail flags. No supplies are given by the journal.",
            NoaWinterOpen when NoaWinterSurveyed=>"The eastern approach was surveyed under real frost. File the account safely at the ranger notebook.",
            NoaWinterOpen=>"On a dry frosty winter morning, start at the eastern trail marker. Walk the existing trail through its bends toward the ranger cabin. Leaving the trail, thaw or danger resets the walk, not the cloth payment.",
            _=>"After the Foxglove waystation report, reopen the original crew log to start a winter trail survey."};
        void ObserveNoaWinterNote(Fitting o)
        {
            if(!NoaWinterEligible||noaWinterStatus!=0||o!=NoaCrewLog||!NoaNearNote(o)||!NoaCampSecure)return;
            noaWinterStatus=NoaWinterOpen;noaWinterStartAt=MealNow;
            LogEntry("Noa reopened the crew log for the winter trail");
        }
        string PrepareNoaWinter(Fitting o)
        {
            if(!NoaWinterCanPrepare(o))return "Return safely to the ranger notebook";
            if(!bag.Take(Item.Cloth))return "Bring one cloth for winter trail flags";
            noaWinterPreparedAt=MealNow;LogEntry("Noa cut one cloth into winter trail flags");return "Winter trail flags prepared";
        }
        void ResetNoaWinterWalk()
        {
            if(noaWinterNext==0)return;
            noaWinterNext=0;if(!NoaWinterSurveyed)LogEntry("Winter survey interrupted • restart at the east trail");
        }
        void ObserveNoaWinterWalk(float ox,float oz)
        {
            if(!NoaWinterActive||noaWinterPreparedAt<=0||NoaWinterSurveyed)return;
            if(!NoaWinterFrost||!NoaOnFoot||inside!=null||PondWet(X,Z)||Reedwater.TrailGap(X,Z)>1.28f||
                noaWinterNext>0&&Distance(ox,oz,noaWinterX,noaWinterZ)>.08f)
            {ResetNoaWinterWalk();return;}
            float d=Distance(ox,oz,X,Z);
            if(d>.42f){ResetNoaWinterWalk();return;}
            noaWinterX=X;noaWinterZ=Z;if(d<.013f)return;
            var post=NoaWinterPosts[noaWinterNext];
            if(Range(post.x,post.z)>.75f)return;
            noaWinterNext++;
            if(noaWinterNext==NoaWinterPosts.Length)
            {noaWinterSurveyAt=MealNow;LogEntry("Noa completed the actual frosted trail walk");}
        }
        public string FileNoaWinter()
        {
            if(noaWinterStatus==NoaWinterFiled)return "Winter survey already filed";
            if(!NoaWinterCanFile)return "Return safely to the ranger notebook";
            noaWinterStatus=NoaWinterFiled;noaWinterFiledAt=MealNow;
            if(tracking==NoaWinterTracking)tracking=0;LogEntry(NoaWinterLabel);return NoaWinterLabel;
        }
        public bool TrackNoaWinter()
        {
            if(!NoaWinterActive)return false;tracking=NoaWinterTracking;pin=-1;ClearGuide();return true;
        }
        public bool NoaWinterDestination(out float x,out float z)
        {
            x=z=0;if(!NoaWinterActive)return false;
            if(level!=0||noaWinterPreparedAt<=0||NoaWinterSurveyed)
            {
                var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):NoaRangerNote;
                if(o==null)return false;x=o.X;z=o.Z;return true;
            }
            var p=NoaWinterPosts[noaWinterNext];x=p.x;z=p.z;return true;
        }
        public void RestoreNoaWinter()
        {
            noaWinterNext=0;
            bool Stamp(float n)=>n>0&&n<=MealNow+1;
            if(!NoaWinterEligible||noaWinterStatus<0||noaWinterStatus>NoaWinterFiled||noaWinterStatus>0&&!Stamp(noaWinterStartAt))noaWinterStatus=0;
            if(noaWinterStatus==0)noaWinterStartAt=0;
            if(noaWinterStatus==0||!Stamp(noaWinterPreparedAt)||noaWinterPreparedAt<noaWinterStartAt)noaWinterPreparedAt=0;
            if(noaWinterPreparedAt<=0||!Stamp(noaWinterSurveyAt)||noaWinterSurveyAt<noaWinterPreparedAt)noaWinterSurveyAt=0;
            if(noaWinterStatus==NoaWinterFiled&&(noaWinterSurveyAt<=0||!Stamp(noaWinterFiledAt)||noaWinterFiledAt<noaWinterSurveyAt))noaWinterStatus=NoaWinterOpen;
            if(noaWinterStatus!=NoaWinterFiled)noaWinterFiledAt=0;
            if(!NoaWinterActive&&tracking==NoaWinterTracking)tracking=0;
        }

        // Fourth optional original chapter: discover evidence through real
        // movement after the previous historical report. A finite herd is
        // never re-created just to make this objective available.
        public const int NoaWildTracking=38;
        public float noaWildFirstAt,noaWildFirstX,noaWildFirstZ,noaWildSecondAt,noaWildSecondX,noaWildSecondZ,noaWildFiledAt;
        bool NoaWildEligible=>NoaWinterEligible&&noaWinterStatus==NoaWinterFiled;
        public bool NoaWildDiscovered=>NoaWildEligible&&noaWildFirstAt>0;
        public bool NoaWildActive=>NoaWildDiscovered&&noaWildFiledAt<=0;
        public bool NoaWildCanFile=>NoaWildActive&&NoaNearNote(NoaRangerNote);
        public int NoaWildRow=>ColdChainRow+(ColdChainDiscovered?1:0);
        public int NoaWildObservations=>!NoaWildDiscovered?0:noaWildSecondAt>0?2:1;
        public string NoaWildLabel=>noaWildFiledAt>0?"Wildlife record filed":"RETURN";
        public string NoaWildObjective=>NoaWildActive?(NoaWildObservations==1?"Record another hoof trail or return to the ranger notebook":"File the wildlife record at the ranger notebook"):NoaWildLabel;
        public string NoaWildInstruction=>noaWildFiledAt>0?
            "Noa filed the locations of real hoof impressions. This is a historical observation, not proof that the herd remains there today.":
            "The county is not entirely silent. Noa noticed a real hoof impression on the wet or frosted forest ground. Follow any other distinct visible impressions if you can, or return safely to the ranger notebook with what you observed. There is no need to disturb the herd.";
        void ObserveNoaWildWalk(float ox,float oz)
        {
            if(!NoaWildEligible||noaWildFiledAt>0||noaWildSecondAt>0||!NoaOnFoot||inside!=null||!Reedwater.InForest(X,Z))return;
            float moved=Distance(ox,oz,X,Z);
            if(moved<.013f||moved>.42f)return;
            MudTrack best=null;float nearest=1.3f;
            foreach(var trace in deerTracks)
            {
                if(trace==null||trace.life<=0||trace.floor!=0||noaWildFirstAt>0&&Distance(noaWildFirstX,noaWildFirstZ,trace.x,trace.z)<1.8f)continue;
                float gap=Range(trace.x,trace.z);
                if(gap<nearest&&VisibleAt(trace.x,trace.z)&&Clear(X,Z,trace.x,trace.z)){best=trace;nearest=gap;}
            }
            if(best==null)return;
            if(noaWildFirstAt<=0)
            {
                noaWildFirstAt=MealNow;noaWildFirstX=best.x;noaWildFirstZ=best.z;
                LogEntry("Noa noticed an actual wild hoof trail");
            }
            else
            {
                noaWildSecondAt=MealNow;noaWildSecondX=best.x;noaWildSecondZ=best.z;
                LogEntry("Noa recorded a second distinct hoof trail");
            }
        }
        public string FileNoaWild()
        {
            if(noaWildFiledAt>0)return "Wildlife record already filed";
            if(!NoaWildCanFile)return "Return safely to the ranger notebook";
            noaWildFiledAt=MealNow;if(tracking==NoaWildTracking)tracking=0;LogEntry(NoaWildLabel);return NoaWildLabel;
        }
        public bool TrackNoaWild()
        {
            if(!NoaWildActive)return false;tracking=NoaWildTracking;pin=-1;ClearGuide();return true;
        }
        public bool NoaWildDestination(out float x,out float z)
        {
            x=z=0;if(!NoaWildActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):NoaRangerNote;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public void RestoreNoaWild()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool Site(float x,float z)=>Math.Abs(x)<=County.Edge&&Math.Abs(z)<=County.Edge&&Reedwater.InForest(x,z);
            if(!NoaWildEligible||!Stamp(noaWildFirstAt)||noaWildFirstAt<noaWinterFiledAt||!Site(noaWildFirstX,noaWildFirstZ))
            {noaWildFirstAt=noaWildFirstX=noaWildFirstZ=0;}
            if(noaWildFirstAt<=0||!Stamp(noaWildSecondAt)||noaWildSecondAt<noaWildFirstAt||!Site(noaWildSecondX,noaWildSecondZ)||Distance(noaWildFirstX,noaWildFirstZ,noaWildSecondX,noaWildSecondZ)<1.8f)
            {noaWildSecondAt=noaWildSecondX=noaWildSecondZ=0;}
            if(noaWildFirstAt<=0||!Stamp(noaWildFiledAt)||noaWildFiledAt<Math.Max(noaWildFirstAt,noaWildSecondAt))noaWildFiledAt=0;
            if(!NoaWildActive&&tracking==NoaWildTracking)tracking=0;
        }

        // Optional fifth follows the wildlife record with actual evidence of
        // infected movement, not a new enemy encounter or omniscient tracker.
        public const int NoaTraceTracking=45;
        public float noaTraceAt,noaTraceX,noaTraceZ,noaTraceFiledAt;
        public bool noaTraceFrost;
        bool NoaTraceEligible=>NoaWildEligible&&noaWildFiledAt>0;
        public bool NoaTraceDiscovered=>NoaTraceEligible&&noaTraceAt>0;
        public bool NoaTraceActive=>NoaTraceDiscovered&&noaTraceFiledAt<=0;
        public bool NoaTraceCanFile=>NoaTraceActive&&NoaNearNote(NoaRangerNote);
        public int NoaTraceRow=>CalderRoadRow+(CalderRoadDiscovered?1:0);
        public string NoaTraceLabel=>noaTraceFiledAt>0?"Infected trace filed":"RETURN";
        public string NoaTraceObjective=>NoaTraceActive?"File the infected trace at the ranger notebook":NoaTraceLabel;
        public string NoaTraceInstruction=>noaTraceFiledAt>0?
            "Noa distinguished a real shoe impression from the earlier woodland hoof marks. The historical trace does not reveal an infected actor's current location.":
            "Not every track in Alderbreak comes from wildlife. Noa found a real shoe impression left by a moving infected in soft ground, after the danger had passed. Record it at the ranger notebook; do not follow an active threat.";
        void ObserveNoaTraceWalk(float ox,float oz)
        {
            if(!NoaTraceEligible||NoaTraceDiscovered||!NoaOnFoot||inside!=null||!Reedwater.InForest(X,Z))return;
            float moved=Distance(ox,oz,X,Z);if(moved<.013f||moved>.42f)return;
            MudTrack best=null;float least=1.25f;
            foreach(var mark in infectedTracks)
            {
                if(mark==null||mark.life<=0||mark.floor!=0||!Reedwater.InForest(mark.x,mark.z))continue;
                float gap=Range(mark.x,mark.z);
                if(gap<least&&VisibleAt(mark.x,mark.z)&&VisualClear(X,Z,mark.x,mark.z)){best=mark;least=gap;}
            }
            if(best==null)return;
            noaTraceAt=MealNow;noaTraceX=best.x;noaTraceZ=best.z;noaTraceFrost=best.frost;
            LogEntry("Noa recognized a genuine infected shoe impression");
        }
        public bool TrackNoaTrace()
        {
            if(!NoaTraceActive)return false;tracking=NoaTraceTracking;pin=-1;ClearGuide();return true;
        }
        public bool NoaTraceDestination(out float x,out float z)
        {
            x=z=0;if(!NoaTraceActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):NoaRangerNote;if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileNoaTrace()
        {
            if(noaTraceFiledAt>0)return "Infected trace already filed";
            if(!NoaTraceCanFile)return "Return safely to the ranger notebook";
            noaTraceFiledAt=MealNow;if(tracking==NoaTraceTracking)tracking=0;LogEntry(NoaTraceLabel);return NoaTraceLabel;
        }
        public void RestoreNoaTrace()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            if(!NoaTraceEligible||!Stamp(noaTraceAt)||noaTraceAt<noaWildFiledAt||!Reedwater.InForest(noaTraceX,noaTraceZ))
            {noaTraceAt=noaTraceX=noaTraceZ=0;noaTraceFrost=false;}
            if(noaTraceAt<=0||!Stamp(noaTraceFiledAt)||noaTraceFiledAt<noaTraceAt)noaTraceFiledAt=0;
            if(!NoaTraceActive&&tracking==NoaTraceTracking)tracking=0;
        }
    }
    public static class NoaWildChecks
    {
        static void Need(bool b,string s){if(!b)throw new Exception("Noa wildlife: "+s);}
        static Fitting Ranger(Expedition g)=>g.ByKey(Reedwater.Cabin).Find(Fixture.Note);
        static void Walk(Expedition g,float x,float z)
        {
            for(int n=0;n<300&&Expedition.Distance(g.X,g.Z,x,z)>.12f;n++)
            {
                float dx=x-g.X,dz=z-g.Z,len=(float)Math.Sqrt(dx*dx+dz*dz),speed=Math.Min(1,len*4);
                dx=dx/len*speed;dz=dz/len*speed;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
            }
            Need(Expedition.Distance(g.X,g.Z,x,z)<.18f,"actual traversable trail approach");
        }
        public static void ObserveInfected(Expedition g)
        {
            Need(g.noaWildFiledAt>0&&!g.NoaTraceDiscovered,"fifth remains hidden before real infected impression");
            int startDay=g.day;bool rain=false;
            for(int d=startDay;d<startDay+10&&!rain;d++)
                for(int m=d==startDay?(int)g.minutes+30:150;m<1320;m+=30)
                    if(WeatherCalendar.Raining(d,m,g.CalendarOffset)){g.day=d;g.minutes=m;rain=true;break;}
            Need(rain,"actual later wet weather");
            // Test-only reset of the earlier fixture's encounter: reuse the
            // original authored forest spawner, not fabricated footprints.
            g.enemies.Clear();g.surveyed.Remove(Reedwater.Encounter);g.scares=true;
            g.level=0;g.X=g.CameraX=-124;g.Z=g.CameraZ=73;g.Refresh(true);g.Travel(0);g.Plant();
            g.scares=false;g.enemies.RemoveAll(e=>e.wildDeer||e.zooAnimal!=0);
            Need(g.enemies.Exists(e=>e.id>=16031&&e.id<=16035),"actual authored forest threats");
            var actors=g.enemies.ToArray();bool moved=false;
            foreach(var e in actors)
            {
                if(e.Hidden)e.injury=Affliction.Normal; // deterministic already-awake QA actor
                for(int i=0;i<24&&!moved;i++)
                {
                    double a=i*Math.PI/12;g.X=g.CameraX=e.x+5*(float)Math.Cos(a);g.Z=g.CameraZ=e.z+5*(float)Math.Sin(a);
                    g.Refresh(true);g.Travel(0);g.Plant();
                    if(!Reedwater.InForest(g.X,g.Z)||g.inside!=null||g.PondWet(g.X,g.Z)||!g.Clear(g.X,g.Z,e.x,e.z,movement:true,padding:.25f))continue;
                    g.Noise(g.X,g.Z,27,"rustle");for(int n=0;n<45;n++)g.Think(.05f,false);
                    moved=g.infectedTracks.Exists(mark=>Reedwater.InForest(mark.x,mark.z));
                }
                if(moved)break;
            }
            Need(moved&&!g.NoaTraceDiscovered,"actual accepted infected movement leaves marks but no remote story");
            // Simulate the threats having left the observation site solely in
            // this deterministic QA fixture; the production mission never removes them.
            g.enemies.Clear();g.health=100;g.Energy=1;g.fatigue=g.hunger=g.thirst=0;g.hungerPerHour=g.thirstPerHour=0;
            bool approached=false;
            foreach(var trace in g.infectedTracks.ToArray())
            {
                if(!Reedwater.InForest(trace.x,trace.z))continue;
                for(int i=0;i<24;i++)
                {
                    double a=i*Math.PI/12;g.X=g.CameraX=trace.x+1.5f*(float)Math.Cos(a);g.Z=g.CameraZ=trace.z+1.5f*(float)Math.Sin(a);
                    g.Refresh(true);g.Travel(0);g.Plant();
                    if(!Reedwater.InForest(g.X,g.Z)||g.inside!=null||!g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.3f)||!g.Clear(g.X,g.Z,trace.x,trace.z,movement:true,padding:.25f))continue;
                    g.Step(0,0,false,false,false,.05f);Need(!g.NoaTraceDiscovered,"standing alone has no observation");
                    Walk(g,trace.x,trace.z);if(g.NoaTraceActive){approached=true;break;}
                }
                if(approached)break;
            }
            Need(approached&&g.TrackNoaTrace()&&ObjectiveInbox.Build(g).Any(row=>row.Kind==ObjectiveInboxKind.NoaTrace&&row.Tracked&&row.Selection==g.NoaTraceRow),"actual on-foot local trace and journal tracking");
            Need(g.FileNoaTrace()=="Return safely to the ranger notebook","no remote filing");
        }
        public static void Observe(Expedition g)
        {
            Need(g.noaWinterStatus==Expedition.NoaWinterFiled&&!g.NoaWildDiscovered,"fourth chapter remains hidden after previous report until actual observation");
            g.scares=true;g.health=100;g.fatigue=g.hunger=g.thirst=0;g.Energy=1;g.hungerPerHour=g.thirstPerHour=0;
            bool rain=false;
            for(int d=g.day;d<g.day+10&&!rain;d++)
            {
                for(int m=d==g.day?(int)g.minutes+30:150;m<1320;m+=30)
                    if(WeatherCalendar.Raining(d,m,g.CalendarOffset)){g.day=d;g.minutes=m;rain=true;break;}
            }
            Need(rain,"actual later rain");
            g.level=0;g.X=g.CameraX=-124;g.Z=g.CameraZ=73;g.enemies.Clear();g.Refresh(true);g.Travel(0);g.Plant();
            g.enemies.RemoveAll(e=>!e.wildDeer);
            Need(g.enemies.Count==3&&g.Raining,"existing finite woodland herd materialized through original travel");g.scares=false;
            var deer=g.enemies[0];
            g.X=g.CameraX=deer.x+4;g.Z=g.CameraZ=deer.z;g.Refresh(true);g.Travel(0);
            g.Noise(g.X,g.Z,28,"rustle");for(int n=0;n<35;n++)g.Think(.05f,false);
            Need(g.deerTracks.Count>2&&!g.NoaWildDiscovered,"real deer marks alone do not reveal mission remotely");
            // Keep the actual already-generated evidence from being evicted by
            // continued deer movement during deterministic walking QA.
            foreach(var animal in g.enemies)animal.stagger=99;
            bool approached=false;
            foreach(var trace in g.deerTracks.OrderByDescending(m=>m.life).ToArray())
            {
                for(int i=0;i<24;i++)
                {
                    double a=i*Math.PI/12;g.X=g.CameraX=trace.x+1.55f*(float)Math.Cos(a);g.Z=g.CameraZ=trace.z+1.55f*(float)Math.Sin(a);
                    g.Refresh(true);g.Travel(0);g.Plant();
                    if(g.inside!=null||!g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.3f)||!g.Clear(g.X,g.Z,trace.x,trace.z,movement:true,padding:.25f))continue;
                    g.Step(0,0,false,false,false,.05f);Need(!g.NoaWildDiscovered,"standing near a trace never records an observation");
                    Walk(g,trace.x,trace.z);if(g.NoaWildActive){approached=true;break;}
                }
                if(approached)break;
            }
            Need(approached&&g.NoaWildObservations>=1&&g.TrackNoaWild(),"actual on-foot observation reveals fourth story");
            Need(ObjectiveInbox.Build(g).Any(row=>row.Kind==ObjectiveInboxKind.NoaWild&&row.Tracked&&row.Selection==g.NoaWildRow)&&g.Destination(out float x,out float z)&&Expedition.Distance(x,z,Ranger(g).X,Ranger(g).Z)<.01f,"inbox tracks only known ranger notebook");
            Need(g.FileNoaWild()=="Return safely to the ranger notebook","no remote report");
            for(int round=0;round<2&&g.NoaWildObservations<2;round++)
            {
                foreach(var animal in g.enemies)animal.stagger=0;
                g.Noise(g.X,g.Z,28,"rustle");for(int n=0;n<35;n++)g.Think(.05f,false);
                foreach(var animal in g.enemies)animal.stagger=99;
                foreach(var trace in g.deerTracks.OrderByDescending(m=>m.life).ToArray())
                {
                    if(Expedition.Distance(trace.x,trace.z,g.noaWildFirstX,g.noaWildFirstZ)<1.8f)continue;
                    bool tried=false;
                    for(int i=0;i<24;i++)
                    {
                        double a=i*Math.PI/12;g.X=g.CameraX=trace.x+1.55f*(float)Math.Cos(a);g.Z=g.CameraZ=trace.z+1.55f*(float)Math.Sin(a);
                        g.Refresh(true);g.Travel(0);g.Plant();
                        if(g.inside!=null||!g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.3f)||!g.Clear(g.X,g.Z,trace.x,trace.z,movement:true,padding:.25f))continue;
                        Walk(g,trace.x,trace.z);tried=true;break;
                    }
                    if(g.NoaWildObservations==2||tried)break;
                }
            }
            Need(g.NoaWildObservations==2&&Expedition.Distance(g.noaWildFirstX,g.noaWildFirstZ,g.noaWildSecondX,g.noaWildSecondZ)>=1.8f,"second distinct optional real observation");

        }
    }
}
