using System.Collections.Generic;
using Greywood;
using NUnit.Framework;

public sealed class ApocalypseLookTests
{
    [Test] public void DecorationIdentityDependsOnParcelNotLoadingOrder()
    {
        var a=ApocalypseLook.Seed(20,73);
        var graffiti=ApocalypseLook.Graffiti(20);
        var catalog=new HashSet<string>();
        for(int i=1;i<150;i++)
        {
            catalog.Add(ApocalypseLook.Graffiti(i));
            Assert.That(ApocalypseLook.Sample(i,41),Is.InRange(0f,1f));
        }
        Assert.AreEqual(a,ApocalypseLook.Seed(20,73));
        Assert.AreEqual(graffiti,ApocalypseLook.Graffiti(20));
        Assert.GreaterOrEqual(catalog.Count,4);
        var county=County.Generate();
        Assert.True(ApocalypseLook.IsAshTerrace(county.Find(h=>h.id==19)));
        Assert.False(ApocalypseLook.IsAshTerrace(county.Find(h=>h.id==1)));
    }
    [Test] public void WeatheredLightObeysPowerDarknessAndFlashSetting()
    {
        int failed=-1,damaged=-1,working=-1;
        for(int i=1;i<150;i++)
        {
            int condition=ApocalypseLook.LampCondition(i);
            if(condition==0)failed=i;
            if(condition==1)damaged=i;
            if(condition==2)working=i;
            Assert.AreEqual(0f,ApocalypseLook.LampLevel(i,.7f,false,true));
            Assert.AreEqual(0f,ApocalypseLook.LampLevel(i,.7f,true,false));
        }
        Assert.Greater(failed,0);Assert.Greater(damaged,0);Assert.Greater(working,0);
        float lo=1,hi=0;
        for(int i=0;i<240;i++)
        {
            float t=i*.05f,value=ApocalypseLook.LampLevel(damaged,t,true,true);
            lo=System.Math.Min(lo,value);hi=System.Math.Max(hi,value);
            Assert.AreEqual(.58f,ApocalypseLook.LampLevel(damaged,t,true,true,0));
            Assert.AreEqual(0f,ApocalypseLook.LampLevel(failed,t,true,true));
            Assert.AreEqual(1f,ApocalypseLook.LampLevel(working,t,true,true));
        }
        Assert.Less(lo,.15f);
        Assert.Greater(hi,.9f);
    }
}
