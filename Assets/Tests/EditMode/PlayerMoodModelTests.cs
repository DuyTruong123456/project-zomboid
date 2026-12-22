using Greywood;
using NUnit.Framework;
public sealed class PlayerMoodModelTests
{
    [Test] public void FullSleepUsesMeasuredExposureAndOriginalTutorial()
    {
        SleepQualityChecks.Run();var g=SleepQualityChecks.ColdSleep();
        string path=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(g.lastSleepQuality,copy.lastSleepQuality);Assert.AreEqual(g.fatigue,copy.fatigue,.001f);}
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
        foreach(string label in new[]{"Last sleep","Restful sleep","Restless sleep","Uncomfortable sleep","Rested, but sleep was uncomfortable"})Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));
    }

    static Expedition Fresh()
    {var g=new Expedition{scares=false,silence=999,minutes=700};g.enemies.Clear();g.camp.nextRaid=99;At(g,0,0,0);return g;}
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static void Idle(Expedition g,int ticks){for(int i=0;i<ticks;i++)g.Step(0,0,false,false,false,.05f);}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.65f);g.Act(o,action);}
    [Test] public void ActualConversationWithRescuedRestingResident(){MoodChatChecks.Run();}
    [Test] public void ActualSafeFurnitureNapAndMetabolism(){NapChecks.Run();}
    [Test] public void PaidReliefCotPaddingRoundTripsActualSave()
    {
        var g=NapChecks.FortCot(out var cot);g.bag=new Pack();g.bag.Add(Item.Cloth);
        Assert.False(cot.state.padded);Assert.AreEqual(26,Expedition.NapBaseRelief(cot));
        Assert.AreEqual("Relief cot padded",g.PadReliefCot(cot));Assert.AreEqual(0,g.bag.Count(Item.Cloth));
        string path=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var restored=copy.ByKey(Parcel.MilitaryAidStore).Find(Fixture.Bed);
            Assert.True(restored.state.padded);Assert.AreEqual(32,Expedition.NapBaseRelief(restored));Assert.AreEqual(0,copy.bag.Count(Item.Cloth));
            Assert.AreEqual("Cot already padded or unavailable",copy.PadReliefCot(restored));
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
    }

    [Test] public void ActualIdleGraceAndRealWalkingAffectOnlyBoredomAndPassiveRecovery()
    {
        var g=Fresh();Assert.Zero(g.playerBoredom);Idle(g,450);Assert.Zero(g.playerBoredom);
        Idle(g,1050);Assert.Greater(g.playerBoredom,20);Assert.That(g.boredomIdleMinutes,Is.InRange(59.9f,60f));
        float old=g.playerBoredom;g.Advance(90);Assert.AreEqual(old,g.playerBoredom);Assert.AreEqual(100,g.health);
        Assert.Zero(g.playerStress);Assert.AreEqual(1,g.BoredomRecovery);
        At(g,0,0,-20);for(int i=0;i<110;i++)g.Step(1,0,false,false,false,.05f);Assert.Less(g.playerBoredom,old);
        var normal=Fresh();var bored=Fresh();normal.Energy=bored.Energy=.3f;bored.playerBoredom=100;
        normal.Step(0,0,false,false,false,.05f);bored.Step(0,0,false,false,false,.05f);
        Assert.Less(bored.Energy,normal.Energy);Assert.Greater(bored.Energy,.3f);
        Assert.AreEqual(.92f,bored.BoredomRecovery,.001f);Assert.AreEqual(normal.health,bored.health);
    }
    [Test] public void RealLibraryBookAndDailyReadingTimeAreFiniteAndDoNotDuplicateStock()
    {
        var g=Fresh();g.playerBoredom=80;
        Assert.AreEqual("Carry a real book to read",g.ReadForComfort());
        var shelf=g.ByKey(Parcel.School).items.Find(o=>o.label=="Library");
        Use(g,shelf,"Open");Use(g,shelf,"Search");g.Travel(4);Use(g,shelf,"Take");
        Assert.AreEqual(1,shelf.state.stock);Assert.AreEqual(1,g.bag.Count(Item.Journal));
        At(g,0,0,-11);Assert.AreEqual("Read in a closed safe shelter",g.ReadForComfort());
        At(g,0,0,0);var visible=new Infected(9913,1,0);g.enemies.Add(visible);
        Assert.AreEqual("Read in a closed safe shelter",g.ReadForComfort());g.enemies.Remove(visible);
        g.enemies.Add(new Infected(9912,1,-1){level=449}); // unseen other floor
        int points=g.SkillPointsEarned;float time=g.MealNow;
        Assert.AreEqual("Reading eased your boredom",g.ReadForComfort());
        Assert.AreEqual(45,g.playerBoredom,.001f);Assert.AreEqual(15,g.MealNow-time,.01f);
        Assert.AreEqual(points,g.SkillPointsEarned);Assert.AreEqual(1,g.bag.Count(Item.Journal));Assert.AreEqual(1,shelf.state.stock);
        time=g.MealNow;Assert.AreEqual("Already read for comfort today",g.ReadForComfort());Assert.AreEqual(time,g.MealNow);
        g.RestorePlayerMood();Assert.AreEqual(g.day,g.moodReadDay);
    }
    [Test] public void ActualGiftedReadingCornerBookRequiresMayaNearbyAndNothingIsGrantedAgain()
    {
        var g=Fresh();g.transmitted=true;g.camp.claimed=true;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var school=g.ByKey(Parcel.School);
        Use(g,school.items.Find(o=>o.label=="Principal's key file"),"Inspect");
        Use(g,school.above.items.Find(o=>o.label=="Class 2B barricade"),"Release");
        var p=g.ReadingMaya;At(g,p.level,p.x,p.z-.35f);
        g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));g.Recruit(p,"Follow");Assert.True(p.escort);
        var b=g.Base(p.homeId);p.level=0;p.x=b.GateX;p.z=b.GateZ;At(g,0,b.GateX,b.GateZ);
        for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);At(g,0,p.x+.7f,p.z);Assert.True(g.ReadingCornerActive);
        var shelf=school.items.Find(o=>o.label=="Library");Use(g,shelf,"Open");Use(g,shelf,"Search");g.Travel(4);Use(g,shelf,"Take");
        Assert.True(g.ReadingCornerReady);At(g,0,p.x+.7f,p.z);
        Assert.AreEqual("Book shared with Maya",g.GiveReadingCornerBook());Assert.AreEqual(0,g.bag.Count(Item.Journal));
        Assert.AreEqual(Expedition.ReadingGifted,g.readingCornerStatus);
        At(g,0,0,0);p.x=p.z=0.8f;g.playerBoredom=75;
        Assert.True(g.MoodBookInReach);int points=g.SkillPointsEarned,bond=p.RelationshipLevel;
        Assert.AreEqual("Reading eased your boredom",g.ReadForComfort());
        Assert.AreEqual(40,g.playerBoredom,.01f);Assert.AreEqual(0,g.bag.Count(Item.Journal));
        Assert.AreEqual(1,shelf.state.stock);Assert.AreEqual(points,g.SkillPointsEarned);Assert.AreEqual(bond,p.RelationshipLevel);
        g.moodReadDay=0;p.x=12;p.z=12;Assert.False(g.MoodBookInReach);
        Assert.AreEqual("Visit Maya with her shared book or carry a book",g.ReadForComfort());
        p.x=p.z=.8f;p.hp=0;Assert.False(g.MoodBookInReach);
    }
}
