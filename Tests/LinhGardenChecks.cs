using System;
using Greywood;
public static class LinhGardenChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Linh harvest: "+why);}
    public static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    public static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999,minutes=700};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,0,0);g.Claim();g.Claim();Need(g.camp.claimed,"actual claim");g.camp.nextRaid=99;
        At(g,-2,-6);g.Salvage();Need(g.camp.seeds==5&&g.bag.Count(Item.Wood)==5,"actual timber and seeds cache");
        var plot=new Installation{kind=Facility.Garden,bay=0};Need(g.PlaceSite(plot).Contains("Materials")&&plot.work>0,"actual paid garden construction");
        while(plot.work>0)g.Construct(plot,"Work");Need(plot.Ready&&!g.LinhGardenActive,"completed garden alone no request");
        var p=g.GardenLinh;At(g,p.x,p.z-.9f);Need(g.TalkNear()==p,"actual original Linh");
        g.Recruit(p,"Talk");int water=g.bag.Count(Item.Water);
        Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Water)==water-1,"actual paid water rescue");
        g.Recruit(p,"Follow");Need(p.escort&&!g.LinhGardenActive,"not yet joined");
        p.level=0;p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g,g.camp.GateX,g.camp.GateZ);
        for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(p.joined,"actual physical home arrival");At(g,p.x+.7f,p.z);Need(g.LinhGardenActive&&g.TrackLinhGarden(),"local request");
        Need(g.Destination(out float x,out float z)&&x==plot.X&&z==plot.Z,"actual garden marker");
        Need(ObjectiveInbox.Build(g).Exists(o=>o.Kind==ObjectiveInboxKind.LinhGarden&&o.Selection==17&&o.Tracked),"actual inbox");
        return g;
    }
    public static Installation Grow(Expedition g)
    {
        var plot=g.camp.At(0);At(g,0,-6);Need(g.DrawWater().Contains("Jug")&&g.WaterAction("Pour")=="Poured 4 L","actual standpipe water");
        At(g,plot.X+1.2f,plot.Z);int seed=g.camp.seeds;
        Need(g.Tend(plot,1,"Plant")=="Planted Carrots"&&g.camp.seeds==seed-1,"real paid seed");
        Need(g.Tend(plot,0,"Water")=="Watered • 1 L"&&g.camp.raw==3,"real paid raw water");
        g.Advance(725);Need(plot.Stage==5&&g.health>0&&g.GardenLinh.hp>0,"actual calendar growth");
        return plot;
    }
    public static void Run()
    {
        var g=Rescue();var plot=Grow(g);At(g,plot.X+1.2f,plot.Z);
        int seeds=g.camp.seeds,food=g.locker.Count(Item.Food);
        g.locker.limit=0;Need(g.Tend(plot,0,"Harvest")=="Free locker space"&&g.linhGardenStatus==Expedition.LinhGardenOpen&&plot.Stage==5&&g.camp.seeds==seeds,"full locker no progress or output");
        g.locker.limit=90;string actual=g.Tend(plot,0,"Harvest");Need(actual.StartsWith("Stored")&&g.linhGardenStatus==Expedition.LinhGardenHarvested&&g.linhGardenCrop==1&&g.linhGardenYield==Seed.All[1].yield&&g.locker.Count(Item.Food)==food+Seed.All[1].yield&&g.camp.seeds==seeds+2,"actual successful finite harvest output");
        Need(!g.LinhGardenReady&&g.FileLinhGarden()!="Harvest report filed","no remote report");
        Need(g.Tend(plot,0,"Plant")=="Planted Potatoes"&&g.camp.seeds==seeds+1&&g.linhGardenNextCrop==0,"actual paid same-plot next sowing");
        var p=g.GardenLinh;At(g,p.x+.7f,p.z);int points=g.MissionSkillPoints,afterFood=g.locker.Count(Item.Food);
        Need(g.LinhGardenReady&&g.FileLinhGarden()=="Harvest and sowing filed"&&g.tracking==0&&g.linhGardenStatus==Expedition.LinhGardenReplanted,"actual local historical report");
        Need(g.FileLinhGarden()=="Harvest report already filed"&&points==g.MissionSkillPoints&&afterFood==g.locker.Count(Item.Food),"no duplicate reward");
        // Another fixture starts a mature crop to focus on actual local NPC task
        // and distinguish it from skipped remote simulation.
        g=Rescue();plot=g.camp.At(0);plot.crop=1;plot.growth=1;
        At(g,g.GardenLinh.x+.7f,g.GardenLinh.z);Need(g.Assign(g.GardenLinh,Duty.Farmer,0,1).Contains("Farmer"),"actual gardener assignment");
        g.Advance(10);Need(g.linhGardenStatus==Expedition.LinhGardenOpen,"remote/skip task does not grant mission");
        plot.crop=1;plot.growth=1;g.GardenLinh.wait=0;g.GardenLinh.task=0;
        At(g,plot.X+1.2f,plot.Z);
        for(int i=0;i<2400&&g.linhGardenStatus==Expedition.LinhGardenOpen;i++)g.Step(0,0,false,false,false,1f/30);
        Need(g.linhGardenStatus==Expedition.LinhGardenHarvested,"actual local Linh harvested after traversing to real plot "+g.GardenLinh.activity);
        p=g.GardenLinh;At(g,p.x+.7f,p.z);Need(g.LinhGardenReady&&g.FileLinhGarden()=="Harvest report filed"&&g.linhGardenStatus==Expedition.LinhGardenFiled,"optional sowing not mandatory");
        Console.WriteLine("Linh first harvest: paid rescue/build/seed/water, actual growth/harvest, full locker, local gardener versus skipped work, actual replant and both historical reports passed");
    }
}
