using System;
using Greywood;
public static class ForestGoodsChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Forest resources: "+msg);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Travel(0);g.Plant();}
    static void StandNode(Expedition g,int i)
    {
        var f=ForestGoods.All[i];
        for(int n=0;n<12;n++)
        {
            float t=n*.523599f;At(g,f.x+.65f*(float)Math.Cos(t),f.z+.65f*(float)Math.Sin(t));
            if(!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)) && g.Clear(g.X,g.Z,f.x,f.z) &&
               g.inside==null && !g.ShoreWading && g.ForestPrompt.Length>0)return;
        }
        throw new Exception("No reachable spot for forest node "+i);
    }
    static void Begin(Expedition g)=>g.Step(0,0,false,false,true,.016f);
    static void Wait(Expedition g,int n=70){for(int i=0;i<n;i++)g.Step(0,0,false,false,false,.05f);}
    public static void Seasonal()
    {
        foreach(var season in new[]{CountySeason.Summer,CountySeason.Autumn,CountySeason.Winter,CountySeason.Spring})
        {
            var g=Start();g.day=season switch {CountySeason.Summer=>1,CountySeason.Autumn=>40,CountySeason.Winter=>137,_=>196};
            StandNode(g,0);var n=ForestGoods.All[0];int initial=g.bag.Count(Item.Herbs);
            Need(g.CalendarDate.Season==season&&g.ForestNodeReady(0),"actual seasonal herb availability");
            int expected=ForestGoods.Yield(n,season),days=ForestGoods.Regrowth(n,season);
            Need(expected==(season is CountySeason.Autumn or CountySeason.Winter?1:2)&&days==(season==CountySeason.Winter?3:2),"bounded seasonal yield and recovery");
            Begin(g);Wait(g);Need(g.bag.Count(Item.Herbs)==initial+expected&&!g.ForestNodeReady(0),"actual timed herb gathering quantity");
            g.day+=days-1;Need(!g.ForestNodeReady(0),"no early regrowth");g.day++;Need(g.ForestNodeReady(0),"actual finite recovery");
            var board=ForestGoods.All[3];Need(ForestGoods.Yield(board,season)==2&&ForestGoods.Regrowth(board,season)==0,"unchanged finite trail timber");
        }
        var q=new Expedition{scares=false,silence=999,minutes=750};q.ChooseOrigin(SurvivorOrigin.Morgan);q.ChooseStartChallenge(StartChallenge.WinterArrival);
        q.enemies.Clear();StandNode(q,0);int before=q.bag.Count(Item.Herbs);Begin(q);Wait(q);
        Need(q.day==1&&q.CalendarDate.Season==CountySeason.Winter&&q.bag.Count(Item.Herbs)==before+1&&q.forestReady[0]==4,"actual alternate winter on survival day one");
        Console.WriteLine("Seasonal forage: original plants, finite winter/autumn herb yield, slower winter recovery, actual alternate start and unchanged timber passed");
    }
    public static void Run()
    {
        Seasonal();
        for(int i=0;i<ForestGoods.All.Length;i++)
        {
            var g=Start();var f=ForestGoods.All[i];StandNode(g,i);
            Need(g.ForestNodeReady(i),"initial node ready");
            Begin(g);Need(g.ForestBusy && g.bag.Count(f.item)==0,"gathering takes real local time");
            Wait(g);Need(!g.ForestBusy&&!g.ForestNodeReady(i)&&g.bag.Count(f.item)==f.count,"physical resource "+i);
            Begin(g);Wait(g);Need(g.bag.Count(f.item)==f.count,"no same-day refill "+i);
            g.day+=f.regrowth>0?f.regrowth:90;
            Need(g.ForestNodeReady(i)==(f.regrowth>0),"herbs recover; boards remain finite "+i);
        }
        var q=Start();StandNode(q,0);Begin(q);q.Step(1,0,false,false,false,.05f);
        Need(!q.ForestBusy&&q.ForestNodeReady(0)&&q.bag.Count(Item.Herbs)==0,"movement cancels without loot");
        StandNode(q,0);Begin(q);q.enemies.Add(new Infected(989,q.X+4,q.Z){intent=Intent.Hunt,stagger=40});
        Wait(q,1);Need(!q.ForestBusy&&q.ForestNodeReady(0),"active threat cancels");
        q.enemies.Clear();q.bag.limit=q.bag.Load;StandNode(q,0);Begin(q);Wait(q);
        Need(q.ForestNodeReady(0)&&q.bag.Count(Item.Herbs)==0,"full pack doesn't consume patch");
        q.bag.limit=24;Begin(q);Wait(q);
        Need(!q.ForestNodeReady(0)&&q.bag.Count(Item.Herbs)==2,"space allows retry");
        At(q,0,0);q.bag.Add(Item.Cloth);q.Craft(0);
        Need(q.bag.Count(Item.Antiseptic)==1&&q.bag.Count(Item.Herbs)==1,"forest herbs feed medicine loop");
        q=Start();At(q,ForestGoods.WaterX,ForestGoods.WaterZ);
        Need(Reedwater.Pier(q.X,q.Z)&&!q.ShoreWading&&q.ForestPrompt.Contains("raw water"),"water collection from actual boards");
        Begin(q);Need(q.ForestBusy&&q.camp.jug==0,"dipper requires time");
        Wait(q);Need(q.camp.jug==4&&q.bag.Count(Item.Water)==1,"pond yields raw jug only");
        At(q,0,0);q.camp.claimed=true;q.camp.nextRaid=99;
        Need(q.WaterAction("Pour")=="Poured 4 L"&&q.camp.raw==4&&q.camp.water==0,"existing cistern receives untreated water");
        var stove=new Installation{kind=Facility.Hearth,bay=0};q.camp.sites.Add(stove);q.locker.Add(Item.Wood);
        q.Process(stove);q.Advance(60);Need(q.camp.water==2&&q.camp.raw==2,"boiling finishes the loop");
        Console.WriteLine("Forest resources: all five nodes, regrowth, cancellation, pack capacity, salve and pond-to-camp water passed");
    }
}
