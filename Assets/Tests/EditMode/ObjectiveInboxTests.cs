using System.Linq;
using Greywood;
using NUnit.Framework;

public sealed class ObjectiveInboxTests
{
    [Test] public void FreshRunOnlyShowsCurrentUnlockedChapterAndChosenIdentity()
    {
        var g=new Expedition();
        var rows=ObjectiveInbox.Build(g);
        Assert.AreEqual(1,rows.Count);Assert.AreEqual(ObjectiveInboxKind.Campaign,rows[0].Kind);
        Assert.AreEqual("Clinic supplies",rows[0].Title);Assert.True(rows[0].Tracked);
        Assert.False(ObjectiveInbox.IsChronicle(rows[0],g.CampaignChapter));
        Assert.True(g.ChooseOrigin(SurvivorOrigin.Projectionist));
        rows=ObjectiveInbox.Build(g);Assert.AreEqual(2,rows.Count);
        Assert.True(rows.Any(r=>r.Kind==ObjectiveInboxKind.Personal&&r.Title==g.PersonalStoryTitle));
        Assert.False(rows.Any(r=>r.Kind==ObjectiveInboxKind.Medical||r.Kind==ObjectiveInboxKind.Pump||r.Kind==ObjectiveInboxKind.Storm));
        g.Kit=g.Done=g.rested=g.transmitted=g.pump=true;
        var sequel=ObjectiveInbox.Build(g).Single(r=>r.Kind==ObjectiveInboxKind.Campaign);
        Assert.AreEqual(0,sequel.Selection);Assert.True(ObjectiveInbox.IsChronicle(sequel,g.CampaignChapter));
        Assert.AreEqual(Expedition.CampaignTitle(5),sequel.Title);
        g.storyReportFiled=true;
        Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.Campaign));
    }

    [Test] public void RealStormTriggerAppearsThenReturnReadyAndFiledDisappears()
    {
        var g=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=true};g.enemies.Clear();g.explored.Add(6);g.Refresh(true);g.Travel(0);
        Assert.True(g.RainMissionActive);
        var storm=ObjectiveInbox.Build(g).Single(r=>r.Kind==ObjectiveInboxKind.Storm);
        Assert.AreEqual(8,storm.Hours);Assert.AreEqual(4,storm.Selection);Assert.AreEqual("Active",storm.Status);
        var cache=g.RainbreakCache;
        g.X=cache.X-1.15f;g.Z=cache.Z;g.Refresh(true);g.Travel(0);g.enemies.Clear();
        g.Act(cache,"Open");g.Act(cache,"Search");g.Travel(4);g.Act(cache,"Take");
        storm=ObjectiveInbox.Build(g).Single(r=>r.Kind==ObjectiveInboxKind.Storm);
        Assert.AreEqual("RETURN",storm.Status);Assert.AreEqual(-1,storm.Hours);
        g.X=g.Z=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();
        Assert.True(g.FileRainReport());
        Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.Storm));
    }

    [Test] public void NoUnheardCourierOrPumpAndUrgentKnownCallsFirstWithoutTrackingMutation()
    {
        var g=new Expedition();var p=g.camp.people[0];var second=g.camp.people[1];
        p.courierIncident=Expedition.CourierNeedsAid;p.courierIncidentKnown=false;
        g.pumpBlackoutState=Expedition.BlackoutUnheard;
        Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind is ObjectiveInboxKind.Courier or ObjectiveInboxKind.Pump));
        p.courierIncidentKnown=true;
        second.courierIncident=Expedition.CourierStabilized;second.courierIncidentKnown=true;
        g.pumpBlackoutState=Expedition.BlackoutNeedsFuel;
        g.medicalAppealStatus=Expedition.MedicalOpen;g.medicalAppealPatient=2;
        g.marks.Add(new Mark{text="Keep my route",x=12,z=9,labelKind=2});g.pin=0;g.tracking=2;
        int entries=g.entries.Count,points=g.SkillPointsEarned;
        var rows=ObjectiveInbox.Build(g);
        Assert.AreEqual(ObjectiveInboxKind.Medical,rows[0].Kind);Assert.True(rows[0].Urgent);
        Assert.AreEqual(ObjectiveInboxKind.Courier,rows[1].Kind);Assert.True(rows[1].Urgent);
        Assert.AreEqual(2,rows[1].Count);Assert.AreEqual("Needs urgent aid",rows[1].Status);
        Assert.True(rows.Any(r=>r.Kind==ObjectiveInboxKind.Pump&&r.Status=="Fuel depleted"));
        Assert.False(rows.Any(r=>r.Tracked));
        Assert.AreEqual(0,g.pin);Assert.AreEqual(2,g.tracking);Assert.AreEqual(-1,g.courierMissionTarget);
        Assert.AreEqual(entries,g.entries.Count);Assert.AreEqual(points,g.SkillPointsEarned);
        g.medicalAppealStatus=Expedition.MedicalStabilized;p.courierIncident=Expedition.CourierReturned;
        rows=ObjectiveInbox.Build(g);
        Assert.False(rows.Any(r=>r.Kind==ObjectiveInboxKind.Medical));
        Assert.AreEqual(1,rows.Single(r=>r.Kind==ObjectiveInboxKind.Courier).Count);
        second.courierIncident=Expedition.CourierReturned;g.pumpBlackoutState=Expedition.BlackoutRestored;
        Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind is ObjectiveInboxKind.Courier or ObjectiveInboxKind.Pump));
    }

    [Test] public void RealAcceptedLeadAndExplicitTrackingAreIndependentOfIndex()
    {
        var g=new Expedition{Kit=true,Done=true,scares=false,silence=999};
        Assert.True(g.StartFieldLead(Expedition.RangerLead));g.tracking=1;
        var row=ObjectiveInbox.Build(g).Single(r=>r.Kind==ObjectiveInboxKind.FieldLead);
        Assert.AreEqual(Expedition.FieldLeadName(Expedition.RangerLead),row.Title);
        Assert.False(row.Tracked);Assert.False(ObjectiveInbox.IsChronicle(row,g.CampaignChapter));Assert.AreEqual(1,g.tracking);
        g.fieldLeadStep=2;Assert.AreEqual("RETURN",ObjectiveInbox.Build(g).Single(r=>r.Kind==ObjectiveInboxKind.FieldLead).Status);
        Assert.True(g.LeaveFieldLead());
        Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.FieldLead));
        Assert.AreEqual(1,g.tracking);
    }

    [Test] public void CategoriesPartitionOnlyKnownRowsWithoutTrackingChanges()
    {
        var g=new Expedition{scares=true};Assert.True(g.ChooseOrigin(SurvivorOrigin.Projectionist));g.Kit=g.Done=true;
        Assert.True(g.StartFieldLead(Expedition.RangerLead));g.X=g.CameraX=-90;g.Z=g.CameraZ=49;g.minutes=450;g.explored.Add(6);g.Refresh(true);g.Travel(0);
        Assert.True(g.RainMissionActive);int track=g.tracking,pin=g.pin,guide=g.guideTracking,visits=g.visited.Count,entries=g.entries.Count;
        var all=ObjectiveInbox.Build(g);var story=ObjectiveInbox.Filter(all,ObjectiveInboxFilter.Story);var calls=ObjectiveInbox.Filter(all,ObjectiveInboxFilter.Calls);var reports=ObjectiveInbox.Filter(all,ObjectiveInboxFilter.Reports);
        Assert.True(story.Any(r=>r.Kind==ObjectiveInboxKind.Personal));Assert.True(calls.Any(r=>r.Kind==ObjectiveInboxKind.Storm));Assert.True(reports.Any(r=>r.Kind==ObjectiveInboxKind.FieldLead));
        Assert.AreEqual(all.Count,story.Count+calls.Count+reports.Count);Assert.False(all.Any(r=>r.Kind==ObjectiveInboxKind.Medical));
        Assert.AreEqual(track,g.tracking);Assert.AreEqual(pin,g.pin);Assert.AreEqual(guide,g.guideTracking);Assert.AreEqual(visits,g.visited.Count);Assert.AreEqual(entries,g.entries.Count);
        foreach(ObjectiveInboxFilter filter in System.Enum.GetValues(typeof(ObjectiveInboxFilter)))Assert.AreNotEqual(ObjectiveInbox.FilterLabel(filter),FieldLocalization.Translate(ObjectiveInbox.FilterLabel(filter),true));
    }

    [Test] public void OpenIndexLabelsAreVietnameseAndEnglishUntouched()
    {
        foreach(string text in new[]{"Open objectives","Open calls","Choose an objective to read its details. Tracking only changes when you choose Track.","No open objectives right now."})
        {Assert.AreNotEqual(text,FieldLocalization.Translate(text,true));Assert.AreEqual(text,FieldLocalization.Translate(text,false));}
        Assert.AreEqual("Việc đang mở",FieldLocalization.Translate("Open objectives",true));
    }
}
