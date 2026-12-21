using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class IrisDeliveryLedgerTests
{
    static void At(Expedition g,int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Progress();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.house.Level,o.X,o.Z-.7f);g.Act(o,act);g.Progress();}
    static Expedition First()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();At(g,0,0,0);g.Claim();g.Claim();g.camp.nextRaid=99;
        var mall=g.ByKey(Parcel.Mall);var upper=mall.above;var console=upper.items.Find(o=>o.label=="Shutter controls");
        Use(g,upper.Find(Fixture.Panel),"Switch on");Use(g,upper.Find(Fixture.InnerDoor),"Open");Use(g,console,"Inspect");
        var gate=mall.items.Find(o=>o.label=="Outfitters shutter");Use(g,gate,"Release");Assert.False(gate.state.locked);
        At(g,0,mall.x,mall.z);Assert.True(g.Establish().Contains("claimed"));var source=g.Current;source.nextRaid=99;
        var p=g.AuditIris;At(g,p.level,p.x,p.z-.8f);g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));g.Recruit(p,"Follow");
        p.level=0;p.x=source.GateX;p.z=source.GateZ;At(g,0,source.GateX,source.GateZ);for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        At(g,0,p.x+.7f,p.z);Assert.True(p.joined);Assert.True(g.IrisAuditActive);
        var cache=g.IrisAuditCache;Use(g,cache,"Open");Use(g,cache,"Search");g.Travel(4);Use(g,cache,"Inspect");Use(g,cache,"Take");
        Assert.AreEqual(3,cache.state.stock);Use(g,cache,"Close");Use(g,console,"Inspect");Assert.AreEqual("Mall audit filed",g.FileIrisAudit(true));
        Assert.False(g.IrisDispatchDiscovered);At(g,0,p.x+.7f,p.z);Assert.True(g.IrisDispatchActive);Assert.True(g.TrackIrisDispatch());return g;
    }
    [Test] public void ActualCourierDeliveryAndPhysicalReportSurviveSaveWithExactReceipt()
    {
        var g=First();var p=g.AuditIris;var source=g.Current;At(g,0,source.X,source.Z);
        Assert.True(g.Depot);int slot=Array.FindIndex(g.bag.ids,i=>i==(int)Item.Parts);Assert.True(g.bag.TransferOne(source.stores,slot));
        At(g,0,source.GateX+.65f,source.GateZ);
        Assert.AreEqual("Courier dispatched",g.DispatchCourier(p,0,Item.Parts,1));Assert.Zero(source.stores.Count(Item.Parts));
        At(g,0,100,100);for(int i=0;i<50&&g.irisDispatchStatus==Expedition.IrisDispatchOpen;i++)g.Advance(5);
        Assert.AreEqual(Expedition.IrisDispatchDelivered,g.irisDispatchStatus);Assert.AreEqual(1,g.locker.Count(Item.Parts));Assert.AreEqual(1,g.irisDeliveryAmount);
        Assert.AreEqual(Parcel.Mall,g.irisDeliveryOrigin);Assert.AreEqual(0,g.irisDeliveryDestination);Assert.AreEqual((int)Item.Parts,g.irisDeliveryItem);
        Assert.False(g.IrisDispatchReady);
        for(int i=0;i<60&&p.courier.Active;i++)g.Advance(5);
        Assert.False(p.courier.Active);At(g,0,p.x+.7f,p.z);Assert.True(g.IrisDispatchCanFile(false));Assert.False(g.IrisDispatchCanFile(true));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try{
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.True(g.IrisDispatchCanFile(false));Assert.AreEqual(Expedition.IrisDispatchTracking,g.tracking);
            Assert.True(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.IrisDispatch&&r.Selection==18&&r.Tracked));
            int points=g.MissionSkillPoints;Assert.AreEqual("Rebuilding delivery filed",g.FileIrisDispatch(false));Assert.AreEqual(points,g.MissionSkillPoints);Assert.Zero(g.tracking);
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.AreEqual(Expedition.IrisDispatchMaterials,g.irisDispatchStatus);Assert.AreEqual(Expedition.IrisAuditReserved,g.irisAuditStatus);
            Assert.AreEqual("Iris delivery report already filed",g.FileIrisDispatch(false));
        }finally{File.Delete(path);}
    }
    [Test] public void InvalidReceiptAndActualResidentLossCannotCreateReport()
    {
        var g=First();g.irisDispatchStatus=Expedition.IrisDispatchMaterials;g.RestoreIrisDispatch();
        Assert.Zero(g.irisDispatchStatus);Assert.Zero(g.tracking);
        At(g,0,g.AuditIris.x+.7f,g.AuditIris.z);Assert.True(g.IrisDispatchActive);
        g.AuditIris.hp=0;g.Progress();Assert.AreEqual(Expedition.IrisDispatchLost,g.irisDispatchStatus);
        Assert.False(g.IrisDispatchReady);Assert.False(g.IrisDispatchActive);
    }
    [Test] public void IrisDeliveryLedgerLabelsAreBilingual()
    {
        foreach(string key in new[]{"Iris's delivery ledger","IRIS'S DELIVERY LEDGER","Dispatch Iris with relief or rebuilding supplies","Meet Iris safely to file her delivery ledger","File relief delivery","File rebuilding delivery","Relief delivery filed","Rebuilding delivery filed","Delivery ledger lost"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
