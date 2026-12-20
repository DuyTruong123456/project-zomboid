using System.IO;
using Greywood;
using NUnit.Framework;
public class ResidentTraumaTests
{
    static Expedition Start()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;return g;
    }
    static Resident At(Expedition g,int i,float x,float z)
    {
        var p=g.camp.people[i];p.joined=p.seen=true;p.x=x;p.z=z;p.level=0;p.hunger=p.thirst=5;return p;
    }
    [Test] public void ActualInfectedInjuryBleedsUntilFiniteBandageAndPersistsInSave()
    {
        var g=Start();g.X=8;g.Z=20;g.Refresh(true);g.obstacles.Clear();
        var p=At(g,0,8,24);p.team=true;p.order=Order.Stay;
        g.enemies.Add(new Infected(999,8,24.6f));g.Think(.05f,false);
        Assert.Less(p.hp,100);Assert.Greater(p.woundSeverity,0);Assert.Greater(p.bleedRate,0);
        Assert.AreEqual("Bleeding • bandage",g.FieldNeedLabel(p));g.enemies.Clear();float hp=p.hp;
        g.Advance(60);Assert.Less(p.hp,hp);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);p=g.camp.people[0];
            Assert.Greater(p.bleedRate,0);Assert.Greater(p.woundSeverity,0);
            g.X=p.x+.8f;g.Z=p.z;int n=g.bag.Count(Item.Bandage);
            Assert.True(g.Supply(p,Item.Bandage).Contains(p.Name));Assert.AreEqual(n-1,g.bag.Count(Item.Bandage));
            Assert.AreEqual(0,p.bleedRate);Assert.Greater(p.woundDressing,0);hp=p.hp;
            g.Advance(20);Assert.AreEqual(hp,p.hp,.02f);
            g.bag.Add(Item.Kit);g.Supply(p,Item.Kit);Assert.AreEqual(0,p.woundSeverity);
        }
        finally{File.Delete(f);}
    }
    static Expedition Clinic(out Resident p,out Resident medic,out Installation site)
    {
        var g=Start();g.X=-6;g.Z=-4;g.Open=true;g.camp.water=1;g.locker=new Pack{limit=90};g.locker.Add(Item.Bandage);
        site=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=-6,worldZ=-7};g.camp.sites.Add(site);
        p=At(g,0,-10,-4);p.hp=55;p.bleedRate=.5f;p.woundSeverity=70;p.job=Duty.Farmer;
        medic=At(g,2,-7.5f,-7);medic.hp=100;medic.job=Duty.Medic;
        g.Refresh(true);return g;
    }
    [Test] public void PatientWalksToStaffedClinicAndTreatmentUsesActualBandageAndCleanWater()
    {
        var g=Clinic(out var p,out var medic,out var site);float before=p.Gap(site.X,site.Z);
        for(int i=0;i<10;i++)g.Step(0,0,false,false,false,.05f);
        Assert.Less(p.Gap(site.X,site.Z),before);Assert.AreEqual(1,g.locker.Count(Item.Bandage));
        for(int i=0;i<300&&g.locker.Count(Item.Bandage)>0;i++)g.Step(0,0,false,false,false,.05f);
        Assert.AreEqual(0,g.locker.Count(Item.Bandage));Assert.AreEqual(0,g.camp.water);
        Assert.Less(p.Gap(site.X,site.Z),2.61f);Assert.Greater(p.hp,90);Assert.AreEqual(0,p.bleedRate);
        Assert.Less(p.woundSeverity,25);Assert.AreEqual(Duty.Farmer,p.job);
    }
    [Test] public void ClinicWithNoSafeWaterCannotSpendBandageOrPretendToHeal()
    {
        var g=Clinic(out var p,out var medic,out var site);g.camp.water=0;
        float hp=p.hp;g.Advance(30);
        Assert.AreEqual(1,g.locker.Count(Item.Bandage));Assert.Greater(p.bleedRate,0);Assert.Less(p.hp,hp);
        g.camp.water=1;g.Advance(10);
        Assert.AreEqual(0,p.bleedRate);Assert.AreEqual(0,g.locker.Count(Item.Bandage));Assert.AreEqual(0,g.camp.water);
    }
    [Test] public void UntreatedBleedingCanKillAndSalveDoesNotStopBleeding()
    {
        var g=Start();var p=At(g,0,8,20);p.team=true;p.order=Order.Stay;g.X=8;g.Z=20.8f;
        p.hp=5;p.bleedRate=3;p.woundSeverity=70;
        g.bag.Add(Item.Antiseptic);g.Supply(p,Item.Antiseptic);
        Assert.Greater(p.bleedRate,0);Assert.AreEqual(0,p.woundDressing);
        g.Advance(120);Assert.AreEqual(0,p.hp);Assert.False(p.team);
    }
}
