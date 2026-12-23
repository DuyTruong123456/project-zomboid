using Greywood;
using System;
using System.Collections.Generic;

public static class Runner
{
    public static void Main()
    {
        Checks.Run();WorldGeographyChecks.Run();RegionalRoadAppearanceChecks.Run();RegionalRoadShoulderChecks.Run();RegionalRoadIntersectionChecks.Run();RegionalFacilityArchitectureChecks.Run();RidgeWaterServiceChecks.Run();MercyLastShiftChecks.Run();
        Console.WriteLine("Residential identity: "+ResidentialIdentityChecks.Run());
        var baby=new Expedition{difficulty=Expedition.BabyDifficulty,scares=true,minutes=720,silence=999};
        if(!baby.ChooseOrigin(SurvivorOrigin.RailTechnician)||!baby.ChooseStartChallenge(StartChallenge.ExhaustedArrival)||baby.hunger!=0||baby.thirst!=0)throw new Exception("Baby starting needs");
        baby.X=baby.CameraX=6.2f;baby.Z=baby.CameraZ=8.2f;baby.Refresh(true);baby.Travel(0);baby.Plant();
        var idleBabyEnemy=new Infected(50198,baby.X+.85f,baby.Z){intent=Intent.Hunt,wind=.01f,memory=8};
        var remoteBabyEnemy=new Infected(1000,-57,-60){intent=Intent.Roam};
        baby.enemies.Add(idleBabyEnemy);baby.enemies.Add(remoteBabyEnemy);
        float bx=idleBabyEnemy.x,bz=idleBabyEnemy.z,remoteX=remoteBabyEnemy.x,remoteZ=remoteBabyEnemy.z,bh=baby.health;
        baby.Noise(baby.X,baby.Z,30,"door");
        for(int i=0;i<80;i++)baby.Step(0,0,false,false,false,.05f);
        baby.Advance(360);
        if(idleBabyEnemy.x!=bx||idleBabyEnemy.z!=bz||remoteBabyEnemy.x!=remoteX||remoteBabyEnemy.z!=remoteZ||idleBabyEnemy.intent!=Intent.Idle||baby.health!=bh||baby.hunger!=0||baby.thirst!=0)throw new Exception("Baby stationary threats and unchanged needs");
        for(int d=0;d<4;d++){var normal=new Expedition{difficulty=d,scares=false,minutes=720};float h=normal.hunger,t=normal.thirst;normal.Advance(60);if(normal.BabyMode||normal.hunger<=h||normal.thirst<=t)throw new Exception("Old difficulty behavior changed");}
        Console.WriteLine("Baby difficulty checks passed: stationary real local and offscreen enemies, no hunger/thirst, legacy modes unaffected.");
        AmbientPopulationChecks.ExpandedRenewal();
        Console.WriteLine("Public mounted lights: "+PublicLightingChecks.Run());ColdChainReportChecks.Run();GardenDroughtChecks.Run();MorganLunchChecks.Run();MaraFollowChecks.Run();IrisExitChecks.Run();CalderMillChecks.Run();EliWeatherChecks.Run();NoaWinterChecks.Run();AlderPaperMapChecks.Run();InezRouteChecks.Run();CalderStationChecks.Run();NoaWaystationChecks.Run();IrisDeliveryChecks.Run();MorganRefugeChecks.Run();EliBackupShiftChecks.Run();StoryMissionChecks.Run();StaggeredFeederChecks.Run();ResidentialMainsChecks.Run();PalisadeBracingChecks.Run();CraftingLedgerChecks.Run();PlayerStressChecks.Run();FortAshfallChecks.Run();MarcusWatchChecks.Run();IrisAuditChecks.Run();LinhGardenChecks.Run();RegentVigilChecks.Run();PrisonReviewChecks.Run();PondSurveyChecks.Run();ResponseEngineChecks.Run();ReadingCornerChecks.Run();RecoveryEpilogueChecks.Run();FlightReliefChecks.Run();CommunityAidChecks.Run();TriageAppealChecks.Run();AutoReliefChecks.Run();MealFreshnessChecks.Run();RaidRecoveryChecks.Run();CourierMissionChecks.Run();CharacterStoryChecks.Run();SkillPointChecks.Run();
        MotorChecks.Run();WorldChecks.Run();ReedwaterChecks.Run();FieldBehaviorChecks.Run();FieldLeadChecks.Run();DistractionChecks.Run();RainbreakChecks.Run(); CompanionTacticsChecks.Run();CompanionFormationChecks.Run(); WeatherExposureChecks.Run(); ColdRoomChecks.Run(); ExposureStrainChecks.Run();GarmentConditionChecks.Run(); CrewSalvageChecks.Run(); CrowChecks.Run(); WoundChecks.Run(); WoundRegionChecks.Run(); BloodTraceChecks.CombatImpactEvents();AftermathChecks.Run(); NapChecks.Run();SleepQualityChecks.Run();MoodChatChecks.Run(); ScavengedHomesChecks.Run(); SecurityAlarmChecks.Run(); ForestGoodsChecks.Run(); UrbanInfectedChecks.Run(); FoxgloveChecks.Run(); PlayerSkillsChecks.Run(); ResidentGrowthChecks.Run(); RailYardChecks.Run(); FishingChecks.Run();OrchardTradeChecks.Run();FieldCampChecks.Run();MerchantBehaviorChecks.Run();InfectedGazeChecks.Run();TrailGuideChecks.Run();NightProcessionChecks.Run();NightWatchChecks.Run();OrchardFruitChecks.Run();MorningMistChecks.Run();NightShadeChecks.Run();MireCrawlerChecks.Run();CompanionNeedsChecks.Run();ResidentRelationshipChecks.Run();CampusChecks.Run();
        SettlementChecks.Outposts();SettlementChecks.Workers();SettlementChecks.Run(); Console.WriteLine("Settlement loop passed");
        OutpostCoverage.Run();CommunityBenchmark.Run();
        var kit=new Expedition();
        kit.bag.Add(Item.Ammo,4);kit.rounds=2;
        if(!kit.Draw(-1))throw new Exception("Draw");
        kit.Hands(.16f);if(kit.pistolDrawn)throw new Exception("Early draw");
        kit.Hands(.19f);if(!kit.StartReload())throw new Exception("Reload");
        kit.Hands(.43f);kit.Draw(0);kit.Hands(.35f);
        if(kit.rounds!=2 || kit.Drawn!=0 || kit.QuickWeapon!=-1)throw new Exception("Cancelled reload");
        kit.Draw(kit.QuickWeapon);kit.Hands(.36f);kit.StartReload();kit.Hands(.9f);
        if(kit.rounds!=6)throw new Exception("Reload commit");
        kit.Progress();kit.Kit=true;kit.Progress();
        if(kit.entries.Count!=1 || !kit.Destination(out var door,out _) || door!=4)throw new Exception("Journal");
        Console.WriteLine("Greywood simulation and active first night passed");
        AccessibleSites();
        CountyRoutes.Verify();
        foreach(int rate in new[]{30,60,120}) Traverse(rate);
    }

    // Independent flood fill with the playable collision radius. Visit each counter
    // without crossing a wall or walking through the mesh of a solid prop.
    static void AccessibleSites()
    {
        var game=new Expedition{Open=true};
        var seen=new HashSet<(int,int)>();
        var work=new Queue<(int,int)>();
        var visited=new HashSet<int>();
        work.Enqueue((0,0)); seen.Add((0,0));
        bool kit=false,bed=false;
        while(work.Count!=0)
        {
            var (x,z)=work.Dequeue();
            game.X=x*.5f; game.Z=z*.5f;
            if(game.NearSite>=0) visited.Add(game.NearSite);
            kit|=game.AtKit; bed|=game.AtBed;
            void Try(int i,int j)
            {
                if(Math.Abs(i)>50 || Math.Abs(j)>46 || !seen.Add((i,j))) return;
                foreach(var b in game.obstacles) if(b.Overlaps(i*.5f,j*.5f)) return;
                work.Enqueue((i,j));
            }
            Try(x+1,z); Try(x-1,z); Try(x,z+1); Try(x,z-1);
        }
        if(!kit || !bed || visited.Count!=Site.All.Length) throw new Exception("Unreachable objective");
        Console.WriteLine((visited.Count+2)+" locations reachable");
    }
    static void Traverse(int rate)
    {
        var g=new Expedition{scares=false};
        g.enemies.Clear();
        void Walk(int sign,float seconds)
        {
            for(int i=0;i<rate*seconds;i++) g.Step(sign,-sign,false,false,false,1f/rate);
        }
        void Use()=>g.Step(0,0,false,false,true,1f/rate);
        Walk(1,2);
        if(!g.AtDoor || g.X>=4) throw new Exception("Door collision");
        Use(); Walk(1,4); Use();
        if(!g.Kit) throw new Exception("Kit missing");
        Walk(-1,3.2f); Use();
        if(!g.Done) throw new Exception("Door interaction at "+rate+" fps, X="+g.X);
        Console.WriteLine("Supply run at "+rate+" simulated frames per second passed");
    }
}
