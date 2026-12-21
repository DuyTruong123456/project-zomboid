using System;
using Greywood;

public static class StoryMissionChecks
{
    static void Need(bool ok,string label){if(!ok)throw new Exception("Story missions: "+label);}
    static void At(Expedition g,float x,float z,int level=0)
    {
        g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();
    }
    static void Use(Expedition g,Fitting o,string verb)
    {
        Need(o!=null,"fixture exists");At(g,o.X,o.Z-.62f,o.house.Level);g.Act(o,verb);g.Progress();
    }
    static Expedition Rain()
    {
        var g=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=true};g.enemies.Clear();g.explored.Add(6);g.Refresh(true);g.Travel(0);
        Need(g.rainMission==1&&g.RainMissionHours==8&&g.RainbreakSupplies,"real rain encounter triggers timed mission");
        return g;
    }
    static void Medicine(Expedition g)
    {
        var cache=g.RainbreakCache;g.enemies.Clear();At(g,cache.X-1.15f,cache.Z);
        g.Act(cache,"Open");g.Act(cache,"Search");g.Travel(4);
        Need(cache.state.searched,"actual crate search");g.Act(cache,"Take");
    }
    public static void Run()
    {
        var g=new Expedition{Kit=true,Done=true,rested=true,transmitted=true,pump=true,scares=false};
        g.enemies.Clear();g.Progress();Need(g.Stage==5&&g.CampaignChapter==5&&!g.FileNetworkReport(),"original tutorial intact, sequel opens");
        var stairs=g.ByKey(Parcel.Police).Find(Fixture.Stairs);
        Need(g.Destination(out float sx,out float sz)&&Math.Abs(sx-stairs.X)<.001f&&Math.Abs(sz-stairs.Z)<.001f,"tracked upstairs goal points to real stair access");
        var police=g.ByKey(Parcel.PoliceFloor);
        Use(g,police.Find(Fixture.Radio),"Broadcast");Need(g.CampaignChapter==5,"unpowered broadcast blocked");
        Use(g,police.Find(Fixture.Panel),"Switch on");Use(g,police.Find(Fixture.Radio),"Broadcast");
        Need(g.CampaignChapter==6,"real powered dispatch advances");
        Use(g,g.ByKey(Parcel.FireStation).Find(Fixture.Note),"Inspect");Need(g.CampaignChapter==7,"incident log advances");
        var rail=g.ByKey(RailYard.Id);
        Use(g,g.RailSignal,"Test freight signal");Need(g.CampaignChapter==7,"manifest required");
        Use(g,rail.Find(Fixture.Note),"Inspect");Use(g,rail.Find(Fixture.Panel),"Switch on");
        Use(g,g.RailSignal,"Test freight signal");Need(g.CampaignChapter==7,"scrap required");
        Need(g.bag.Add(Item.Parts),"scrap fixture");Use(g,g.RailSignal,"Test freight signal");
        Need(g.CampaignChapter==8&&g.SignalLive&&!g.FileNetworkReport(),"powered repaired signal opens safe return");
        At(g,0,0);g.locker.limit=0;Need(!g.FileNetworkReport()&&g.CampaignChapter==8,"no reward space keeps chapter pending");
        g.locker.limit=90;Need(g.FileNetworkReport()&&g.CampaignChapter==9&&!g.FileNetworkReport()&&g.locker.Count(Item.Fuel)==2,"story report one-time reward");
        var rain=Rain();rain.tracking=Expedition.RainMissionTracking;
        Need(rain.Destination(out var x,out var z)&&Math.Abs(x-rain.RainbreakCache.X)<.001f&&Math.Abs(z-rain.RainbreakCache.Z)<.001f,"world event bearing");
        var premature=rain.RainbreakCache;rain.Act(premature,"Take");Need(rain.rainMission==1,"remote loot cannot advance");
        Medicine(rain);Need(rain.rainMission==2&&rain.bag.Count(Item.Antiseptic)==1&&!rain.FileRainReport(),"actual take advances, not remote filing");
        Need(rain.Destination(out x,out z)&&x==0&&z==0,"return bearing");
        At(rain,0,0);rain.locker.limit=0;Need(!rain.FileRainReport()&&rain.rainMission==2,"no room keeps report pending");
        rain.locker.limit=90;Need(rain.FileRainReport()&&rain.rainMission==3&&rain.tracking==0&&rain.locker.Count(Item.Kit)==1&&!rain.FileRainReport(),"one-time storm reward");
        var late=Rain();late.tracking=Expedition.RainMissionTracking;late.Advance(Expedition.RainMissionWindow);
        Need(late.rainMission==4&&late.tracking==0,"deadline precisely expires and resets tracking");
        Medicine(late);Need(late.rainMission==4&&!late.FileRainReport()&&late.bag.Count(Item.Antiseptic)==1,"late medicine still physically recoverable; no event payout");
        Console.WriteLine("Campaign sequel and reactive rain mission passed: real interactions, deadlines, map bearings, full locker/duplicate guards.");
    }
}
