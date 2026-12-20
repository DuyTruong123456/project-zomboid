using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class ExpansionTests
{
    [Test] public void LandmarkProgressAndAnimalsSurviveReload()
    {
        var g=new Expedition{scares=false,silence=999,minutes=731};
        g.enemies.Clear();
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        Fitting Find(Parcel h,string name)=>h.items.Find(o=>o.label==name);
        void Use(Fitting o,string action)
        {
            g.level=o.house.Level;g.X=o.X;g.Z=o.Z-.68f;g.Refresh(true);g.Travel(0);g.Act(o,action);
        }
        var cinema=g.ByKey(Parcel.Cinema);
        Use(Find(cinema,Parcel.CinemaLedger),"Inspect");Use(cinema.above.Find(Fixture.Panel),"Switch on");
        Use(Find(cinema.above,Parcel.CinemaControl),"Inspect");Use(Find(cinema,Parcel.ScreenGate),"Release");
        var grave=g.ByKey(Parcel.Graveyard);
        Use(Find(grave,Parcel.GraveLedger),"Inspect");Use(Find(grave.above,Parcel.CryptGate),"Release");
        Use(Find(grave.above,Parcel.CryptRecord),"Inspect");
        var terminal=g.ByKey(Parcel.AirportTerminal);
        Use(terminal.Find(Fixture.Panel),"Switch on");Use(Find(terminal,Parcel.AirportDispatch),Parcel.AirportBroadcast);
        var cabin=g.ByKey(Parcel.AirportCabin);
        Use(Find(cabin,Parcel.CockpitDoor),"Release");Use(Find(cabin,Parcel.PilotLog),"Inspect");
        var zoo=g.ByKey(Parcel.Zoo);
        g.scares=true;g.level=0;g.X=zoo.x;g.Z=zoo.z-4.7f;g.Refresh(true);g.Travel(0);g.scares=false;
        Use(Find(zoo,Parcel.ZooLog),"Inspect");Use(zoo.Find(Fixture.Panel),"Switch on");
        Use(Find(zoo,Parcel.ZooControl),"Inspect");Use(Find(zoo,Parcel.ZooWolfGate),"Release");
        var post=g.ByKey(Parcel.TestZone);
        Use(Find(post,Parcel.TestLog),"Inspect");Use(post.above.Find(Fixture.Panel),"Switch on");
        Use(Find(post.above,Parcel.TestControl),"Inspect");Use(Find(post.above,Parcel.TestGate),"Release");
        Use(Find(post.above,Parcel.TestRecord),"Inspect");
        // Leave the save below ground; restore must retain valid elevation and state.
        g.level=Parcel.Crypt;g.X=grave.x;g.Z=grave.z-2;g.cordonDose=24;g.Refresh(true);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));
            var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(Parcel.Crypt,loaded.level);
            Assert.Less(loaded.ByKey(loaded.level).Elevation,0);
            Assert.True(loaded.cinemaProjection && loaded.cryptDocument && loaded.airportRecorderRead &&
                loaded.zooReleaseOnline && loaded.cordonVent && loaded.cordonArchive);
            Assert.False(Find(loaded.ByKey(Parcel.Cinema),Parcel.ScreenGate).Solid);
            Assert.False(Find(loaded.ByKey(Parcel.AirportCabin),Parcel.CockpitDoor).Solid);
            Assert.False(Find(loaded.ByKey(Parcel.Zoo),Parcel.ZooWolfGate).Solid);
            Assert.True(Find(loaded.ByKey(Parcel.Zoo),Parcel.ZooPoolGate).Solid);
            Assert.AreEqual(2,loaded.enemies.FindAll(x=>x.zooAnimal==1).Count);
            Assert.AreEqual(24,loaded.cordonDose);
        }
        finally{File.Delete(file);}
    }
}
