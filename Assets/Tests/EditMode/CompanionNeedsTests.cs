using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CompanionNeedsTests
{
    [Test] public void HelpedWoundedEvacueeRequestsCareAndWarnsWhenPhysicallyLeftBehind()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999};
        g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        g.X=g.CameraX=8;g.Z=g.CameraZ=20;g.Refresh(true);g.Travel(0);g.Plant();g.obstacles.Clear();
        var p=g.camp.people[2];p.seen=p.aided=p.escort=true;p.joined=p.team=false;
        p.homeId=g.camp.id;p.level=0;p.x=8;p.z=28;p.hp=32;p.woundSeverity=0;p.bleedRate=0;
        Assert.AreEqual("Needs bandage",g.FieldNeedLabel(p));
        int bandages=g.bag.Count(Item.Bandage);bool warned=false;
        for(int i=0;i<90;i++){g.Step(1,-1,true,false,false,.05f);if(g.notice.Contains("is falling behind")){warned=true;break;}}
        Assert.True(warned);Assert.True(p.escort);Assert.False(p.joined);
        Assert.AreEqual(bandages,g.bag.Count(Item.Bandage));Assert.AreEqual(32,p.hp);
    }
    [Test] public void CompanionNeedsAndOrderPersist()
    {
        var g=new Expedition();g.camp.claimed=true;
        var p=g.camp.people[0];p.seen=p.joined=p.team=true;p.order=Order.Stay;p.thirst=88;p.fatigue=91;
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            var r=copy.camp.people[0];Assert.AreEqual(Order.Stay,r.order);Assert.AreEqual(88,r.thirst);
            Assert.AreEqual(91,r.fatigue);Assert.Less(r.FieldEndurance,.8f);Assert.AreEqual("Needs water",copy.FieldNeedLabel(r));
        } finally{File.Delete(f);}
    }
}
