using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class GarmentConditionTests
{
    static Expedition Start()
    {
        var g=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=false,silence=999};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.Refresh(true);g.Travel(0);return g;
    }
    static Expedition RoundTrip(string path,Expedition g){Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void RealGarmentConditionAndFractionalExposurePersistThroughSave()
    {
        var g=Start();g.gear[1]=(int)Item.Coat+1;g.damage[1]=40;g.gear[3]=(int)Item.Boots+1;g.damage[3]=55;
        g.Advance(30);float carry=g.coatExposureCarry;Assert.Greater(carry,.6f);Assert.Less(carry,.7f);Assert.AreEqual(40,g.damage[1]);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.AreEqual(carry,g.coatExposureCarry,.001f);Assert.AreEqual(55,g.damage[3]);
            g.Advance(16);Assert.AreEqual(41,g.damage[1]);Assert.Less(g.coatExposureCarry,.1f);
            var table=g.shelter.Find(Fixture.Table);g.X=table.X;g.Z=table.Z-.8f;g.Refresh(true);g.Travel(0);
            Assert.True(g.locker.Add(Item.Cloth));Assert.AreEqual("Clothing mended",g.MendWornGarment(1));
            Assert.AreEqual(6,g.damage[1]);Assert.AreEqual(0,g.locker.Count(Item.Cloth));Assert.AreEqual(0,g.coatExposureCarry);
            g=RoundTrip(path,g);Assert.AreEqual(6,g.damage[1]);Assert.AreEqual((int)Item.Coat+1,g.gear[1]);
        }
        finally{File.Delete(path);}
    }
    [Test] public void PackedBootsRequireActualClothAndCarryConditionThroughEquip()
    {
        var g=Start();Assert.True(g.bag.Insert(Item.Boots,65));int slot=Array.IndexOf(g.bag.ids,(int)Item.Boots);
        Assert.True(g.bag.Add(Item.Cloth));Assert.AreEqual("Return to a safe shelter table or camp workshop",g.MendPackedGarment(slot));
        Assert.AreEqual(65,g.bag.wear[slot]);Assert.AreEqual(1,g.bag.Count(Item.Cloth));
        var table=g.shelter.Find(Fixture.Table);g.X=table.X;g.Z=table.Z-.8f;g.Refresh(true);g.Travel(0);
        Assert.AreEqual("Clothing mended",g.MendPackedGarment(slot));Assert.AreEqual(30,g.bag.wear[slot]);Assert.AreEqual(0,g.bag.Count(Item.Cloth));
        g.Equip(slot);Assert.AreEqual(30,g.damage[3]);Assert.AreEqual(.7f,g.GarmentProtection(3),.001f);
        g.Unequip(3);slot=Array.IndexOf(g.bag.ids,(int)Item.Boots);Assert.AreEqual(30,g.bag.wear[slot]);
    }
    [Serializable] sealed class LegacyRecord {public int version=1;public string data;public bool ended;}
    [Test] public void LegacySaveRetainsOriginalGarmentWearWithoutNewMetadata()
    {
        var g=Start();g.gear[1]=(int)Item.Coat+1;g.damage[1]=72;g.gear[3]=(int)Item.Boots+1;g.damage[3]=15;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:coatExposureCarry|bootExposureCarry)\\\":[0-9.]+","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.AreEqual(72,g.damage[1]);Assert.AreEqual(15,g.damage[3]);Assert.AreEqual(0,g.coatExposureCarry);Assert.AreEqual(0,g.bootExposureCarry);
            Assert.AreEqual(1,g.Armor);Assert.AreEqual(.85f,g.GarmentProtection(3),.001f);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ClothingMaintenanceLabelsAreBilingual()
    {
        foreach(string label in new[]{"Mend • 1 cloth","Mend","Clothing mended","Need one cloth to mend clothing","Return to a safe shelter table or camp workshop"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
