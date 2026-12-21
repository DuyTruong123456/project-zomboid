using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class CompanionFormationTests
{
    static Expedition Lane()
    {
        var g=new Expedition{X=8,Z=20,CameraX=8,CameraZ=20,FaceX=1,Open=true,scares=false,silence=999,minutes=746};
        g.enemies.Clear();g.Refresh(true);g.obstacles.Clear();g.local.Clear();g.nearby.Clear();return g;
    }
    static Resident Ally(Expedition g,int id,float x,float z,Order order=Order.Follow)
    {
        var p=g.camp.people[id];p.joined=p.seen=p.armed=p.team=true;p.escort=false;p.homeId=0;p.level=0;
        p.x=x;p.z=z;p.order=order;p.hunger=p.thirst=5;return p;
    }
    static void Step(Expedition g,int n,float r=0,float u=0,float dt=.05f)
    {for(int i=0;i<n;i++)g.Step(r,u,false,false,false,dt);}
    static void NoOverlap(Expedition g,Resident p)
    {foreach(var obstacle in g.obstacles)Assert.False(obstacle.Overlaps(p.x,p.z),p.Name+" overlaps geometry");}

    [TestCase(30)]
    [TestCase(60)]
    [TestCase(120)]
    public void SameParityRosterMembersReachDistinctOpenSlotsAtDifferentFrameRates(int rate)
    {
        var g=Lane();var a=Ally(g,0,9.1f,21.8f);var b=Ally(g,2,9.1f,18.2f);
        Step(g,rate*6,dt:1f/rate);
        Assert.False(g.CompanionSingleFile);Assert.AreEqual(0,g.CompanionSlot(a));Assert.AreEqual(1,g.CompanionSlot(b));
        Assert.True(g.CompanionFormationGoal(a,out float ax,out float az));
        Assert.True(g.CompanionFormationGoal(b,out float bx,out float bz));
        Assert.Greater(Expedition.Distance(ax,az,bx,bz),2);Assert.Less(a.Gap(ax,az),.60f);Assert.Less(b.Gap(bx,bz),.60f);
        Assert.Greater(a.Gap(b.x,b.z),1.5f);
        g.FaceX=-1;g.FaceZ=0;Step(g,2,dt:1f/rate);
        Assert.True(g.CompanionFormationGoal(a,out float stillX,out float stillZ));
        Assert.AreEqual(ax,stillX,.02f);Assert.AreEqual(az,stillZ,.02f);
        a.stair.Begin(Parcel.Police,55);Assert.False(g.CompanionFormationGoal(a,out _,out _));a.stair.Clear();
    }
    [Test] public void ActualClosedDoorQueueUsesPhysicalOrderAndWalksThroughWhenOpened()
    {
        var g=new Expedition{X=5.3f,Z=0,CameraX=5.3f,Open=false,FaceX=1,scares=false,silence=999,minutes=746};
        g.enemies.Clear();g.Refresh(true);var a=Ally(g,0,1.25f,0);var b=Ally(g,2,2.5f,0);
        for(int i=0;i<45;i++)
        {
            Step(g,1);NoOverlap(g,a);NoOverlap(g,b);
            Assert.Less(a.x,3.65f);Assert.Less(b.x,3.65f);
        }
        Assert.True(g.CompanionSingleFile);Assert.AreEqual(0,g.CompanionQueueRank(b));Assert.AreEqual(1,g.CompanionQueueRank(a));
        g.Step(0,0,false,false,true,.05f);Assert.True(g.Open);
        for(int i=0;i<25;i++)
        {
            float x=a.x,z=a.z,bx=b.x,bz=b.z;Step(g,1,1,-1);
            Assert.Less(a.Gap(x,z),.36f);Assert.Less(b.Gap(bx,bz),.36f);
            NoOverlap(g,a);NoOverlap(g,b);
        }
        g.Plant();Step(g,30);Assert.Greater(a.x,4.45f);Assert.Greater(b.x,4.45f);
    }
    [Test] public void CriticalFollowersDoNotSpendMedicineOrChaseAndRespectExplicitOrders()
    {
        var g=Lane();var p=Ally(g,0,8,18,Order.Attack);p.hp=30;p.bleedRate=1.35f;p.pistol=true;p.ammo=5;
        g.enemies.Add(new Infected(7991,8,25));int bandages=g.bag.Count(Item.Bandage);
        Step(g,8);Assert.True(g.CriticalFollower(p));Assert.AreEqual(Order.Attack,p.order);
        Assert.AreEqual(5,p.ammo);Assert.AreEqual(bandages,g.bag.Count(Item.Bandage));Assert.Greater(p.bleedRate,0);
        g.enemies.Clear();g.enemies.Add(new Infected(7992,p.x+1.4f,p.z));float before=p.Gap(g.enemies[0].x,g.enemies[0].z);
        Step(g,1);Assert.AreEqual("Retreating to protect wound",p.activity);
        Assert.Greater(p.Gap(g.enemies[0].x,g.enemies[0].z),before);
        g.enemies.Clear();p.order=Order.Stay;float x=p.x,z=p.z;Step(g,10);
        Assert.AreEqual(-1,g.CompanionSlot(p));Assert.AreEqual(Order.Stay,p.order);Assert.AreEqual(0,p.Gap(x,z),.001f);
        p.order=Order.Hold;Step(g,10);Assert.AreEqual(Order.Hold,p.order);Assert.AreEqual(0,p.Gap(x,z),.001f);
        p.order=Order.Return;Step(g,3);Assert.AreEqual(Order.Return,p.order);Assert.Greater(p.Gap(x,z),.02f);
    }
    [Test] public void ReloadRecreatesGoalsWithoutMovingSavedActors()
    {
        var g=new Expedition{X=2.8f,Z=0,CameraX=2.8f,Open=false,FaceX=1,scares=false,silence=999,minutes=746};
        g.camp.claimed=true;g.camp.nextRaid=99;g.enemies.Clear();g.Refresh(true);
        var a=Ally(g,0,1.32f,0);var b=Ally(g,2,.10f,0);Step(g,3);
        Assert.True(g.CompanionSingleFile);float ax=a.x,az=a.z,bx=b.x,bz=b.z;
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            a=g.camp.people[0];b=g.camp.people[2];
            Assert.AreEqual(Order.Follow,a.order);Assert.AreEqual(Order.Follow,b.order);
            Assert.AreEqual(ax,a.x,.001f);Assert.AreEqual(az,a.z,.001f);Assert.AreEqual(bx,b.x,.001f);Assert.AreEqual(bz,b.z,.001f);
            Assert.False(g.CompanionFormationGoal(a,out _,out _));Assert.False(g.CompanionFormationGoal(b,out _,out _));
            Step(g,1);Assert.True(g.CompanionFormationGoal(a,out _,out _));Assert.True(g.CompanionFormationGoal(b,out _,out _));
            Assert.Less(a.Gap(ax,az),.36f);Assert.Less(b.Gap(bx,bz),.36f);
        }
        finally{File.Delete(path);}
    }
    [Test] public void FormationActivityLabelsAreLocalized()
    {
        foreach(string value in new[]{"Waiting for clear formation route","Following single file","Keeping back • needs aid","Keeping formation","Retreating to protect wound"})
        {
            Assert.AreEqual(value,FieldLocalization.Translate(value,false));
            Assert.AreNotEqual(value,FieldLocalization.Translate(value,true));
        }
    }
}
