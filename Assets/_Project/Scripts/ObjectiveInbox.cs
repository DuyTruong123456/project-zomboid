using System.Collections.Generic;
namespace Greywood
{
    public enum ObjectiveInboxKind { Campaign, Personal, FieldLead, Storm, Courier, Pump, Community, Raid, Medical, Flight, Epilogue, Reading, ResponseEngine, PondSurvey, PrisonReview, RegentVigil, LinhGarden, IrisAudit, MarcusWatch, FortMission, HenReport, MaraWard, EliShift, MorganRefuge, IrisDispatch, NoaWaystation, CalderStation, InezRoute, AlderMap, NoaWinter, EliWeather, CalderMill, IrisExit, MaraFollow, MorganLunch, GardenDrought, ColdChain, NoaWild, EliGrid, CalderWeather, MorganReading, MaraField, IrisHandover, CalderRoad, NoaTrace, MorganGarden, EliBackup, MaraSupply, IrisReturn, LastShift }
    public enum ObjectiveInboxFilter { All, Story, Calls, Reports }
    public readonly struct ObjectiveInboxEntry
    {
        public readonly ObjectiveInboxKind Kind;
        public readonly string Title,Status;
        public readonly bool Tracked,Urgent;
        public readonly int Hours,Count,Selection;
        public ObjectiveInboxEntry(ObjectiveInboxKind kind,string title,string status,bool tracked=false,bool urgent=false,int hours=-1,int count=1,int selection=0)
        {Kind=kind;Title=title;Status=status;Tracked=tracked;Urgent=urgent;Hours=hours;Count=count;Selection=selection;}
    }
    // Read-only summary of real, already-open notebook objectives. The inbox
    // never reveals a hidden incident or pays/advances/tracks anything.
    public static class ObjectiveInbox
    {
        public static string FilterLabel(ObjectiveInboxFilter filter)=>filter switch {ObjectiveInboxFilter.Story=>"Story tasks",ObjectiveInboxFilter.Calls=>"Relief calls",ObjectiveInboxFilter.Reports=>"Field reports",_=>"All objectives"};
        public static ObjectiveInboxFilter Category(ObjectiveInboxKind kind)=>kind switch
        {
            ObjectiveInboxKind.Campaign or ObjectiveInboxKind.Personal or ObjectiveInboxKind.Epilogue or ObjectiveInboxKind.MaraWard or ObjectiveInboxKind.EliShift or ObjectiveInboxKind.MorganRefuge or ObjectiveInboxKind.NoaWaystation or ObjectiveInboxKind.CalderStation or ObjectiveInboxKind.InezRoute or ObjectiveInboxKind.NoaWinter or ObjectiveInboxKind.EliWeather or ObjectiveInboxKind.NoaWild or ObjectiveInboxKind.EliGrid or ObjectiveInboxKind.CalderWeather or ObjectiveInboxKind.MorganReading or ObjectiveInboxKind.MaraField or ObjectiveInboxKind.IrisHandover or ObjectiveInboxKind.CalderRoad or ObjectiveInboxKind.NoaTrace or ObjectiveInboxKind.MorganGarden or ObjectiveInboxKind.EliBackup or ObjectiveInboxKind.MaraSupply or ObjectiveInboxKind.IrisReturn=>ObjectiveInboxFilter.Story,
            ObjectiveInboxKind.Medical or ObjectiveInboxKind.Courier or ObjectiveInboxKind.Storm or ObjectiveInboxKind.Community or ObjectiveInboxKind.Pump or ObjectiveInboxKind.Raid or ObjectiveInboxKind.Flight or ObjectiveInboxKind.GardenDrought or ObjectiveInboxKind.ColdChain or ObjectiveInboxKind.LastShift=>ObjectiveInboxFilter.Calls,
            _=>ObjectiveInboxFilter.Reports
        };
        public static int FilterCount(IReadOnlyList<ObjectiveInboxEntry> rows,ObjectiveInboxFilter filter)
        {
            if(filter==ObjectiveInboxFilter.All)return rows.Count;
            int count=0;foreach(var row in rows)if(Category(row.Kind)==filter)count++;return count;
        }
        public static List<ObjectiveInboxEntry> Filter(List<ObjectiveInboxEntry> rows,ObjectiveInboxFilter filter)=>
            filter==ObjectiveInboxFilter.All?rows:rows.FindAll(row=>Category(row.Kind)==filter);
        public static string InitialChapter(int index)=>index switch
        {0=>"Clinic supplies",1=>"Safe return",2=>"Survive the night",3=>"Signal for help",_=>"Clean water"};
        public static List<ObjectiveInboxEntry> Build(Expedition g)
        {
            var rows=new List<ObjectiveInboxEntry>();
            bool Tracked(int subject)=>!g.HasPin&&!g.HasGuide&&g.tracking==subject;
            if(g.MedicalAppealActive&&g.MedicalPatient!=null)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Medical,"Medical appeal",g.MedicalAppealLabel,Tracked(Expedition.MedicalAppealTracking),true,selection:9));
            var courier=g.CourierIncidentSelected;
            int calls=0;
            foreach(var p in g.camp.people)
                if(g.CourierIncidentOpen(p))calls++;
            if(calls>0)
            {
                var open=g.CourierIncidentOpen(courier)?courier:g.camp.people.Find(g.CourierIncidentOpen);
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Courier,"Roadside distress",g.CourierIncidentLabel(open),
                    Tracked(Expedition.CourierMissionTracking)&&g.CourierIncidentOpen(courier),open.courierIncident==Expedition.CourierNeedsAid,count:calls,selection:5));
            }
            if(g.RainMissionActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Storm,"The storm aid call",g.rainMission==2?"RETURN":"Active",
                    Tracked(Expedition.RainMissionTracking),g.rainMission==1&&g.RainMissionHours<=2,g.rainMission==1?g.RainMissionHours:-1,selection:4));
            if(g.CommunityAidActive&&g.CommunityAidBase!=null)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Community,"Community aid",g.CommunityAidLabel,
                    Tracked(Expedition.CommunityAidTracking),g.CommunityAidHours<=2,g.CommunityAidHours,selection:7));
            if(g.PumpBlackoutActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Pump,"Pump blackout relief",g.PumpBlackoutLabel,
                    Tracked(Expedition.BlackoutMissionTracking),selection:6));
            if(g.RaidRecoveryActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Raid,"Raid recovery","Active",Tracked(Expedition.RaidRecoveryTracking),selection:8));
            if(g.FlightReliefActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Flight,"Grounded flight relief",g.FlightReliefReady?"RETURN":"Active",Tracked(Expedition.FlightReliefTracking),selection:10));
            if(g.RecoveryEpilogueActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Epilogue,"The county survives","RETURN",Tracked(Expedition.RecoveryEpilogueTracking),selection:11));
            if(g.ReadingCornerActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Reading,"Maya's reading corner",g.ReadingCornerReady?"RETURN":"Active",Tracked(Expedition.ReadingCornerTracking),selection:12));
            if(g.ResponseEngineActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.ResponseEngine,"Mateo's response engine",g.ResponseEngineReady?"RETURN":"Active",Tracked(Expedition.ResponseEngineTracking),selection:13));
            if(g.PondSurveyActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.PondSurvey,"Reedwater survey",g.PondSurveyLabel,Tracked(Expedition.PondSurveyTracking),selection:14));
            if(g.PrisonReviewActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.PrisonReview,"Owen's prison review",g.PrisonReviewLabel,Tracked(Expedition.PrisonReviewTracking),selection:15));
            if(g.RegentVigilActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.RegentVigil,"Regent's last audience",g.RegentVigilLabel,Tracked(Expedition.RegentVigilTracking),selection:16));
            if(g.LinhGardenActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.LinhGarden,"Linh's first harvest",g.LinhGardenLabel,Tracked(Expedition.LinhGardenTracking),selection:17));
            if(g.IrisDispatchActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.IrisDispatch,"Iris's delivery ledger",g.IrisDispatchLabel,Tracked(Expedition.IrisDispatchTracking),selection:18));
            if(g.IrisAuditActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.IrisAudit,"Iris's mall audit",g.IrisAuditLabel,Tracked(Expedition.IrisAuditTracking),selection:18));
            if(g.MarcusWatchActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MarcusWatch,"Marcus's watch report",g.MarcusWatchLabel,Tracked(Expedition.MarcusWatchTracking),selection:19));
            if(g.FortMissionActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.FortMission,"Fort Ashfall evacuation records",g.FortMissionLabel,Tracked(Expedition.FortMissionTracking),selection:20));
            if(g.HenReportActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.HenReport,"Rowan's orchard meal",g.HenReportLabel,Tracked(Expedition.HenReportTracking),selection:21));
            if(g.IrisReturnActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.IrisReturn,"Home after the road",g.IrisReturnLabel,Tracked(Expedition.IrisReturnTracking),selection:g.IrisReturnRow));
            if(g.MaraSupplyActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MaraSupply,"Medicine across the county",g.MaraSupplyLabel,Tracked(Expedition.MaraSupplyTracking),selection:g.MaraSupplyRow));
            if(g.EliBackupActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.EliBackup,"Power when the line is quiet",g.EliBackupLabel,Tracked(Expedition.EliBackupTracking),selection:g.EliBackupRow));
            if(g.MorganGardenActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MorganGarden,"A lesson in growing",g.MorganGardenLabel,Tracked(Expedition.MorganGardenTracking),selection:g.MorganGardenRow));
            if(g.NoaTraceActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.NoaTrace,"Not all tracks are wildlife",g.NoaTraceLabel,Tracked(Expedition.NoaTraceTracking),selection:g.NoaTraceRow));
            if(g.CalderRoadActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.CalderRoad,"Keep the roads working",g.CalderRoadLabel,Tracked(Expedition.CalderRoadTracking),selection:g.CalderRoadRow));
            if(g.IrisHandoverActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.IrisHandover,"A road for everyone",g.IrisHandoverLabel,Tracked(Expedition.IrisHandoverTracking),selection:g.IrisHandoverRow));
            if(g.MaraFieldActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MaraField,"Away from the ward",g.MaraFieldLabel,Tracked(Expedition.MaraFieldTracking),selection:g.MaraFieldRow));
            if(g.MorganReadingActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MorganReading,"The school lives on",g.MorganReadingLabel,Tracked(Expedition.MorganReadingTracking),selection:g.MorganReadingRow));
            if(g.CalderWeatherActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.CalderWeather,"Before the next storm",g.CalderWeatherLabel,Tracked(Expedition.CalderWeatherTracking),selection:g.CalderWeatherRow));
            if(g.EliGridActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.EliGrid,"Across the rolling outages",g.EliGridLabel,Tracked(Expedition.EliGridTracking),selection:g.EliGridRow));
            if(g.NoaWildActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.NoaWild,"Tracks in the silence",g.NoaWildLabel,Tracked(Expedition.NoaWildTracking),selection:g.NoaWildRow));
            if(g.ColdChainActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.ColdChain,"Use it before dark",g.ColdChainLabel,Tracked(Expedition.ColdChainTracking),g.ColdChainUrgent,selection:g.ColdChainRow));
            if(g.GardenDroughtActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.GardenDrought,"Before the roots fail",g.GardenDroughtLabel,Tracked(Expedition.GardenDroughtTracking),g.GardenDroughtUrgent,selection:g.GardenDroughtRow));
            if(g.MorganLunchActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MorganLunch,"Lunch at Willow",g.MorganLunchLabel,Tracked(Expedition.MorganLunchTracking),selection:g.MorganLunchRow));
            if(g.MaraFollowActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MaraFollow,"The follow-up round",g.MaraFollowLabel,Tracked(Expedition.MaraFollowTracking),selection:g.MaraFollowRow));
            if(g.IrisExitActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.IrisExit,"Back through the front doors",g.IrisExitLabel,Tracked(Expedition.IrisExitTracking),selection:g.IrisExitRow));
            if(g.CalderMillActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.CalderMill,"The cold mill",g.CalderMillLabel,Tracked(Expedition.CalderMillTracking),selection:g.CalderMillRow));
            if(g.EliWeatherActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.EliWeather,"The weather handover",g.EliWeatherLabel,Tracked(Expedition.EliWeatherTracking),selection:g.EliWeatherRow));
            if(g.NoaWinterActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.NoaWinter,"Before the thaw",g.NoaWinterLabel,Tracked(Expedition.NoaWinterTracking),selection:g.NoaWinterRow));
            if(g.AlderMapActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.AlderMap,"Alderbreak pencil map",g.AlderMapLabel,Tracked(Expedition.AlderMapTracking),selection:g.AlderMapChronicleIndex));
            if(g.ActiveFieldLead!=0)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.FieldLead,Expedition.FieldLeadName(g.ActiveFieldLead),g.FieldLeadReady?"RETURN":"Active"));
            if(g.InezRouteActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.InezRoute,"The way out in darkness",g.InezRouteLabel,Tracked(Expedition.InezRouteTracking)));
            if(g.CalderStationActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.CalderStation,"The station after the fire",g.CalderStationLabel,Tracked(Expedition.CalderStationTracking)));
            if(g.NoaWaystationActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.NoaWaystation,"The trail waystation",g.NoaWaystationLabel,Tracked(Expedition.NoaWaystationTracking)));
            if(g.MorganRefugeActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MorganRefuge,"A classroom refuge",g.MorganRefugeLabel,Tracked(Expedition.MorganRefugeTracking)));
            if(g.EliShiftActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.EliShift,"The backup shift",g.EliShiftLabel,Tracked(Expedition.EliShiftTracking)));
            if(g.MaraWardActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.MaraWard,"The living ward",g.MaraWardLabel,Tracked(Expedition.MaraWardTracking)));
            if(g.PersonalStoryActive)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Personal,g.PersonalStoryTitle,g.PersonalStoryStage==3?"RETURN":"Active",Tracked(Expedition.PersonalStoryTracking)));
            if(g.LastShiftActive)rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.LastShift,"Mercy: Last Shift",g.LastShiftCanFile?"RETURN":g.LastShiftInboxStatus,Tracked(Expedition.LastShiftTracking),selection:g.LastShiftRow));
            int chapter=g.CampaignChapter;
            if(chapter>=0&&chapter<9)
                rows.Add(new ObjectiveInboxEntry(ObjectiveInboxKind.Campaign,chapter<5?InitialChapter(chapter):Expedition.CampaignTitle(chapter),
                    chapter==8?"RETURN":"Active",Tracked(0),selection:chapter<5?chapter:chapter-5));
            // Urgent rows first, then all time-limited calls, then return-ready
            // reports, then the remaining original stable input order.
            var ordered=new List<ObjectiveInboxEntry>(rows.Count);
            foreach(var row in rows)if(row.Urgent)ordered.Add(row);
            foreach(var row in rows)if(!row.Urgent&&row.Hours>=0)ordered.Add(row);
            foreach(var row in rows)if(!row.Urgent&&row.Hours<0&&row.Status=="RETURN")ordered.Add(row);
            foreach(var row in rows)if(!row.Urgent&&row.Hours<0&&row.Status!="RETURN")ordered.Add(row);
            return ordered;
        }
        public static bool IsChronicle(ObjectiveInboxEntry entry,int campaignChapter)=>
            entry.Kind!=ObjectiveInboxKind.Personal&&entry.Kind!=ObjectiveInboxKind.MaraWard&&entry.Kind!=ObjectiveInboxKind.EliShift&&entry.Kind!=ObjectiveInboxKind.MorganRefuge&&entry.Kind!=ObjectiveInboxKind.NoaWaystation&&entry.Kind!=ObjectiveInboxKind.CalderStation&&entry.Kind!=ObjectiveInboxKind.InezRoute&&entry.Kind!=ObjectiveInboxKind.FieldLead&&
            (entry.Kind!=ObjectiveInboxKind.Campaign||campaignChapter>=5);
    }
}
