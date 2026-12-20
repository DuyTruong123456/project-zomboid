using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CompanionNeedsTests
{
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
