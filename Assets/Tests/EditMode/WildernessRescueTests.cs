using System;
using System.IO;
using Greywood;
using NUnit.Framework;

public class WildernessRescueTests
{
    static Expedition Setup(bool outpost)
    {
        var g=new Expedition{minutes=740,scares=false,silence=999};
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        g.enemies.Clear();
        if(outpost)
        {
            g.camp.claimed=true;g.X=Reedwater.CabinX;g.Z=Reedwater.CabinZ;
            g.Refresh(true);g.Travel(0);g.Establish();
            Assert.AreEqual(Reedwater.Cabin,g.Current.id);
        }
        var p=g.Hiker;
        g.X=p.x+.76f;g.Z=p.z;g.Refresh(true);g.Travel(0);g.Plant();
        return g;
    }
    [Test] public void AidAndEscortPhysicallyAlongForestTrailToClaimedCabin()
    {
        var g=Setup(true);var p=g.Hiker;
        Assert.True(g.HikerUrgent);Assert.AreEqual("Nora",p.Name);
        Assert.AreEqual(p,g.TalkNear());g.Recruit(p,"Talk");
        int bandages=g.bag.Count(Item.Bandage);g.Recruit(p,"Help");
        Assert.True(p.aided);Assert.False(g.HikerUrgent);Assert.True(p.relationshipRescuePending);Assert.AreEqual(0,p.RelationshipLevel);
        Assert.AreEqual(bandages-1,g.bag.Count(Item.Bandage));
        Assert.AreEqual(90,p.hp,.01f);Assert.False(p.armed);
        g.Recruit(p,"Follow");Assert.True(p.escort);Assert.AreEqual(Reedwater.Cabin,p.homeId);
        float startX=p.x,startZ=p.z;
        void Walk(float x,float z)
        {
            for(int i=0;i<500 && g.Range(x,z)>.24f;i++)
            {
                float dx=x-g.X,dz=z-g.Z,l=(float)Math.Sqrt(dx*dx+dz*dz);
                g.Step((dx+dz)*.707107f/l,(dz-dx)*.707107f/l,false,false,false,1f/30);
            }
            g.Plant();
            for(int i=0;i<180 && p.escort && p.Gap(g.X,g.Z)>3.3f;i++)g.Step(0,0,false,false,false,1f/30);
            Assert.Less(g.Range(x,z),.4f,"player physically reached trail waypoint");
            Assert.Less(p.Gap(g.X,g.Z),3.5f,"escort keeps up");
        }
        var door=g.ByKey(Foxglove.Hut).Find(Fixture.Door);
        Walk(-143,door.Z+.72f);g.Act(door,"Open");Assert.True(door.state.open);
        foreach(var t in new (float x,float z)[]{(-143,81.2f),(-142.2f,77.9f),(-136,74.1f),(-132.6f,71.5f),(-129.2f,72.7f),(-124.8f,72.9f)})
            Walk(t.x,t.z);
        Walk(-124.8f,g.Current.GateZ);
        for(int i=0;i<180 && !p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);Assert.False(p.escort);Assert.AreEqual(Reedwater.Cabin,p.homeId);Assert.AreEqual(Resident.BondRescue,p.relationshipEvidence);Assert.False(p.relationshipRescuePending);
        Assert.Greater(p.Gap(startX,startZ),15);Assert.AreEqual(3,p.Skill(Duty.Scavenger));
    }
    [Test] public void DistressDeadlinePersistsAndUntreatedSurvivorCanBeLost()
    {
        var g=Setup(false);var p=g.Hiker;int due=g.hikerDeadline;
        g.hunger=g.thirst=0;g.pressure=.6f;
        g.Advance(6*60);Assert.Greater(p.hp,0);Assert.Less(p.hp,45);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);
            Assert.NotNull(copy);Assert.AreEqual(due,copy.hikerDeadline);
            Assert.AreEqual(p.hp,copy.Hiker.hp,.001);Assert.True(copy.HikerUrgent);
            copy.Advance(HikerRescue.AidWindow+1);
            Assert.Zero(copy.Hiker.hp);Assert.False(copy.HikerUrgent);
            Assert.AreEqual(10,copy.camp.people.Count);
            Assert.AreEqual("Walk up to this survivor",copy.Recruit(copy.Hiker,"Help"));
            copy.Advance(60);Assert.Zero(copy.Hiker.hp);
        }
        finally{File.Delete(f);}
    }
    [Test] public void ExposedHikerCanBeInjuredByNearbyInfectedBeforeJoining()
    {
        var g=Setup(false);Assert.False(g.camp.claimed);
        var p=g.Hiker;float hp=p.hp;
        var e=new Infected(19871,p.x+.3f,p.z-.5f){level=0};
        g.enemies.Add(e);
        g.Think(.05f,false);
        Assert.Less(p.hp,hp,"a walker threatens the injured civilian even without a claimed camp");
        Assert.True(g.HikerExposed);Assert.False(p.joined);
    }
    [Test] public void ExistingNineResidentsSaveGetsOneNewHikerAndLocalKitWorks()
    {
        var g=new Expedition{scares=false};
        g.camp.people.RemoveAt(9);
        string path=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(path,g));var old=SaveSlots.Read(path);
            Assert.NotNull(old);Assert.AreEqual(10,old.camp.people.Count);
            Assert.AreEqual(9,old.Hiker.id);Assert.False(old.hikerSignal);
        }
        finally{File.Delete(path);}
        var rescue=Setup(false);var p=rescue.Hiker;
        rescue.Recruit(p,"Talk");
        rescue.bag.Take(Item.Bandage,rescue.bag.Count(Item.Bandage));rescue.bag.Add(Item.Kit);
        int count=rescue.bag.Count(Item.Kit);rescue.Recruit(p,"Help");
        Assert.True(p.aided);Assert.AreEqual(100,p.hp);Assert.AreEqual(count-1,rescue.bag.Count(Item.Kit));
        Assert.False(rescue.HikerUrgent);
    }
}
