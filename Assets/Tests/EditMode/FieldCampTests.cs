using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class FieldCampTests
{
    [Test] public void CampfireFuelPersistsAndExpires()
    {
        var g=new Expedition{day=1,minutes=750,fieldFireFuel=80};
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(80,copy.fieldFireFuel);Assert.True(copy.FieldFireLit);
            copy.Advance(100);Assert.False(copy.FieldFireLit);
        } finally{File.Delete(f);}
    }
}
