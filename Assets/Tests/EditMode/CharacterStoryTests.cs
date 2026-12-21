using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CharacterStoryTests
{
    [Serializable] sealed class Envelope { public int version; public string data; public bool ended; }
    [Test] public void SixStartsAndSixActualMissionChains()=>CharacterStoryChecks.Run();
    [Test] public void SelectedOriginAndProgressRoundTripWithoutRegrant()
    {
        var g=new Expedition{callsign="Mara Bell",scares=false};Assert.True(g.ChooseOrigin(SurvivorOrigin.ClinicAide));
        var note=g.ByKey(Parcel.Mercy).Find(Fixture.Note);
        g.X=note.X;g.Z=note.Z-.7f;g.Refresh(true);g.enemies.Clear();g.Act(note,"Inspect");g.Progress();
        Assert.True(g.TrackPersonalStory());Assert.AreEqual(1,g.PersonalStoryStage);
        var file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);Assert.NotNull(copy);
            Assert.AreEqual(SurvivorOrigin.ClinicAide,copy.Origin);Assert.AreEqual("Mara Bell",copy.callsign);
            Assert.AreEqual(1,copy.PersonalStoryStage);Assert.AreEqual(Expedition.PersonalStoryTracking,copy.tracking);
            Assert.AreEqual(3,copy.bag.Count(Item.Bandage));Assert.False(copy.ChooseOrigin(SurvivorOrigin.ClinicAide));
            Assert.True(copy.Destination(out _,out _));
            // Load a save whose schema predates all character fields.
            var legacy=new Expedition();Assert.True(SaveSlots.Write(file,legacy));
            var env=JsonUtility.FromJson<Envelope>(File.ReadAllText(file));
            env.data=Regex.Replace(env.data,",?\"(origin|originChosen|personalStoryStage|personalSiteLootRecovered)\":(?:true|false|[0-9]+)(?=,|})","").Replace("{,","{");
            File.WriteAllText(file,JsonUtility.ToJson(env));
            copy=SaveSlots.Read(file);Assert.NotNull(copy);Assert.AreEqual(SurvivorOrigin.Morgan,copy.Origin);
            Assert.False(copy.HasPersonalStory);Assert.AreEqual(6,copy.rounds);
            g.personalStoryStage=99;Assert.True(SaveSlots.Write(file,g));Assert.IsNull(SaveSlots.Read(file));
        }
        finally{File.Delete(file);}
    }
    [Test] public void NewOriginIdsAndCustomNameRoundTripWithoutRegainingSupplies()
    {
        Assert.AreEqual(0,(int)SurvivorOrigin.Morgan);
        Assert.AreEqual(3,(int)SurvivorOrigin.ForestSurveyor);
        Assert.AreEqual(4,(int)SurvivorOrigin.Projectionist);
        Assert.AreEqual(5,(int)SurvivorOrigin.FireResponder);
        foreach(var id in new[]{SurvivorOrigin.Projectionist,SurvivorOrigin.FireResponder})
        {
            var g=new Expedition{callsign="My custom name",scares=false};
            Assert.True(g.ChooseOrigin(id));g.TrackPersonalStory();
            var site=g.ByKey(id==SurvivorOrigin.Projectionist?Parcel.Cinema:Parcel.FireStation);
            var note=site.Find(Fixture.Note);g.X=note.X;g.Z=note.Z-.7f;g.Refresh(true);g.enemies.Clear();
            g.Act(note,"Inspect");g.Progress();Assert.AreEqual(1,g.PersonalStoryStage);
            int load=g.bag.Load;
            var file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
            try
            {
                Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);Assert.NotNull(copy);
                Assert.AreEqual(id,copy.Origin);Assert.AreEqual("My custom name",copy.callsign);
                Assert.AreEqual(1,copy.PersonalStoryStage);Assert.AreEqual(load,copy.bag.Load);
                Assert.True(copy.Destination(out _,out _));Assert.False(copy.ChooseOrigin(id));
            }
            finally{File.Delete(file);}
        }
    }
    [Test] public void NewCharacterStoryVietnameseStringsAreTranslated()
    {
        foreach(var id in ((SurvivorOrigin[])Enum.GetValues(typeof(SurvivorOrigin))))
        {
            var g=new Expedition();g.ChooseOrigin(id);
            Assert.AreEqual(SurvivorBackground.Name(id),FieldLocalization.Translate(SurvivorBackground.Name(id),true));
            Assert.AreNotEqual(g.PersonalStoryTitle,FieldLocalization.Translate(g.PersonalStoryTitle,true));
            Assert.AreNotEqual(SurvivorBackground.StartKit(id),FieldLocalization.Translate(SurvivorBackground.StartKit(id),true));
            for(int i=0;i<Expedition.PersonalStoryEnd;i++)Assert.AreNotEqual(g.PersonalStepLabel(i),FieldLocalization.Translate(g.PersonalStepLabel(i),true));
        }
    }
}
