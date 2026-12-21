using Greywood;
using NUnit.Framework;
public sealed class SkillNoticePriorityTests
{
    [Test] public void EarnedPointFeedbackCannotSuppressUrgentCompanionNeeds()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.X=8;g.Z=20;g.Refresh(true);g.Travel(0);g.camp.claimed=true;g.camp.nextRaid=99;
        var p=g.camp.people[0];p.seen=p.joined=p.team=p.armed=true;p.homeId=g.camp.id;p.level=0;p.x=8;p.z=22;p.order=Order.Follow;p.thirst=78;
        Assert.Greater(g.skillPointNoticeGain,0);Assert.Greater(g.skillPointNoticeTime,0);Assert.False(g.notice.StartsWith("Skill points earned"));
        g.Step(0,0,false,false,false,.05f);Assert.AreEqual("Needs water",g.FieldNeedLabel(p));StringAssert.Contains("Needs water",g.notice);
        g.TickClock(5);Assert.AreEqual(0,g.skillPointNoticeTime);Assert.AreEqual(0,g.skillPointNoticeGain);
    }
}
