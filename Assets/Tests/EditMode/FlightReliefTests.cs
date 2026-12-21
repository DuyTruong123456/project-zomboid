using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class FlightReliefTests
{
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=720};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;g.Refresh(true);return g;
    }
    static Fitting Find(Expedition g,string name)=>g.ByKey(Parcel.AirportCabin).items.Find(o=>o.label==name);
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static void Use(Expedition g,Fitting f,string action)
    {At(g,f.X,f.Z-.65f);g.Act(f,action);}
    static void Take(Expedition g,Fitting f)
    {Use(g,f,"Open");Use(g,f,"Search");g.Travel(4);Use(g,f,"Take");}
    static void FirstEvidence(Expedition g)
    {
        var term=g.ByKey(Parcel.AirportTerminal);
        Use(g,term.Find(Fixture.Panel),"Switch on");Use(g,term.items.Find(o=>o.label==Parcel.AirportDispatch),Parcel.AirportBroadcast);
        Assert.True(g.TrackFlightRelief());Use(g,Find(g,Parcel.CabinManifest),"Inspect");Take(g,Find(g,"Cabin first-aid pouch"));
        Assert.AreEqual(3,g.FlightReliefStep);
    }
    static void FinishEvidence(Expedition g)
    {
        Use(g,Find(g,Parcel.CockpitDoor),"Release");Use(g,Find(g,Parcel.PilotLog),"Inspect");
        Take(g,Find(g,"Cockpit emergency kit"));Assert.True(g.FlightReliefReady);
    }
    static Expedition RoundTrip(string path,Expedition g){Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void RealAirportStockTrackerAndOneTimeDonationSurviveSave()
    {
        var g=Start();FirstEvidence(g);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.True(g.airportBroadcast&&g.airportManifestRead);Assert.AreEqual(1,g.FlightRecoveredBandages);
            Assert.AreEqual(Expedition.FlightReliefTracking,g.tracking);Assert.AreEqual(3,g.FlightReliefStep);
            Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(Find(g,Parcel.CockpitDoor).X,x);Assert.AreEqual(Find(g,Parcel.CockpitDoor).Z,z);
            FinishEvidence(g);At(g,0,0);int n=g.bag.Count(Item.Bandage),stock=g.locker.Count(Item.Bandage);
            Assert.AreEqual("Flight report filed • Bandage donated",g.FileFlightRelief(true));
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.FlightReportDonated,g.flightReliefResolution);Assert.AreEqual(0,g.flightReliefReportBase);
            Assert.AreEqual(n-1,g.bag.Count(Item.Bandage));Assert.AreEqual(stock+1,g.locker.Count(Item.Bandage));
            Assert.AreEqual(1,Find(g,"Cabin first-aid pouch").state.stock);Assert.AreEqual(1,Find(g,"Cockpit emergency kit").state.stock);
            Assert.AreEqual("Flight report already filed",g.FileFlightRelief(true));Assert.AreEqual(stock+1,g.locker.Count(Item.Bandage));
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord {public int version=1;public string data;public bool ended;}
    [Test] public void LegacyAirportEvidenceIsRecognizedWithoutGrantingAnyStock()
    {
        var g=Start();FirstEvidence(g);FinishEvidence(g);
        int bandages=g.bag.Count(Item.Bandage),kits=g.bag.Count(Item.Kit);
        g.tracking=0;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:flightReliefResolution|flightReliefReportBase)\\\":-?[0-9]+","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.True(g.FlightReliefReady);Assert.AreEqual(bandages,g.bag.Count(Item.Bandage));Assert.AreEqual(kits,g.bag.Count(Item.Kit));
            At(g,0,0);Assert.AreEqual("Flight report filed without donation",g.FileFlightRelief(false));
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.FlightReportFiled,g.flightReliefResolution);
            Assert.AreEqual(bandages,g.bag.Count(Item.Bandage));Assert.AreEqual(kits,g.bag.Count(Item.Kit));
        }
        finally{File.Delete(path);}
    }
    [Test] public void BilingualGroundedFlightLabels()
    {
        foreach(string label in new[]{"Grounded flight relief","GROUNDED FLIGHT RELIEF","Read the grounded flight manifest","Donate one bandage","Flight report filed • Bandage donated • Greywood"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
        StringAssert.EndsWith("Greywood",FieldLocalization.Translate("Flight report filed • Bandage donated • Greywood",true));
    }
}
