using Greywood;
using NUnit.Framework;
public sealed class HealthyBlinkTimingTests
{
    [Test] public void StableIndividualBlinkTimingOpenClosureRecoveryAndIdle()
    {
        int closures=0,open=0,difference=0;float previous=0;
        for(int i=0;i<6000;i++)
        {
            float t=i*.01f,a=HealthyBlinkTiming.Sample(1,t),b=HealthyBlinkTiming.Sample(2,t);
            Assert.That(a,Is.InRange(0,1));Assert.AreEqual(a,HealthyBlinkTiming.Sample(1,t));
            if(a==1&&previous<1)closures++;if(a==0)open++;
            if(a!=b)difference++;
            previous=a;
        }
        Assert.That(closures,Is.InRange(11,17));
        Assert.Greater(open,5500);Assert.Greater(difference,180);
        Assert.AreEqual(0,HealthyBlinkTiming.Sample(0,-1));
        Assert.AreEqual(0,HealthyBlinkTiming.Sample(0,float.NaN));
        Assert.AreEqual(0,HealthyBlinkTiming.Sample(0,float.PositiveInfinity));
    }
}
