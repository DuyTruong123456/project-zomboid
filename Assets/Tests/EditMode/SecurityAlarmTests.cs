using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class SecurityAlarmTests
{
    static void At(Expedition g,Fitting o)
    {
        g.level=o.house.Level;g.X=o.X;g.Z=o.Z+(SecurityAlarms.Is(o)?.68f:-.65f);
        if(!o.house.Contains(g.X,g.Z)){g.X=o.X+(o.X>o.house.x?-.65f:.65f);g.Z=o.Z;}
        g.Refresh(true);g.Travel(0);
    }
    static void Use(Expedition g,Fitting o,string action){At(g,o);g.Act(o,action);}
    [Test] public void ActiveAndIsolatedAlarmPersistAfterSave()
    {
        var g=new Expedition{scares=false,minutes=740};g.enemies.Clear();
        for(int n=0;n<9;n++)g.explored.Add(n);
        var floor=g.ByKey(Parcel.WardFloor);Use(g,g.ByKey(Parcel.Mercy).Find(Fixture.Note),"Inspect");
        Use(g,floor.Find(Fixture.Panel),"Switch on");Use(g,floor.Find(Fixture.Medicine),"Release");
        var alarm=g.AlarmAt(floor.id);At(g,alarm);Assert.True(g.AlarmLive(alarm));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            alarm=loaded.AlarmAt(floor.id);Assert.True(loaded.AlarmLive(alarm));
            Use(loaded,alarm,"Isolate alarm");
            Assert.True(SaveSlots.Write(file,loaded));loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            alarm=loaded.AlarmAt(floor.id);Assert.True(alarm.state.spent);Assert.False(loaded.AlarmLive(alarm));
        }
        finally{File.Delete(file);}
    }
    [Test] public void EarlierReleasedPharmacyDoesNotRetroactivelyArm()
    {
        var g=new Expedition{scares=false,minutes=740,staffPass=true,pharmacyOpened=true};
        var h=g.ByKey(Parcel.WardFloor);h.Find(Fixture.Medicine).state.locked=false;
        At(g,g.AlarmAt(h.id));Assert.False(g.AlarmLive(g.CurrentAlarm));Assert.IsNull(g.AlarmStatus);
    }
}
