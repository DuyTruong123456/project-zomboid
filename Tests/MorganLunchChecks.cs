using System;
using System.Linq;
using Greywood;
public static class MorganLunchChecks
{
    static void Need(bool b,string why){if(!b)throw new Exception("Morgan lunch: "+why);}
    static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static void AdvanceToDry(Expedition g)
    {
        for(int i=0;i<120&&(g.Night||g.Dusk||g.Raining);i++)g.Advance(30);
        Need(!g.Night&&!g.Dusk&&!g.Raining,"actual dry daytime");
    }
    public static Installation Build(Expedition g,Facility kind,int bay)
    {
        var h=g.ByKey(Parcel.School);At(g,h.x,h.z);g.selectedCamp=h.id;
        var blockers=new System.Collections.Generic.HashSet<string>();
        for(float dx=-11.5f;dx<=11.5f;dx+=.5f)for(float dz=-11;dz<=11;dz+=1)
        {
            var s=new Installation{kind=kind,bay=bay,placed=true,worldX=h.x+dx,worldZ=h.z+dz};
            string blocker=g.CheckSite(s);if(blocker!=""){blockers.Add(blocker);continue;}
            Need(g.PlaceSite(s).StartsWith("Materials committed"),"ordinary paid construction "+kind);
            for(int i=0;i<14&&!s.Ready;i++)g.Construct(s,"Work");Need(s.Ready,"complete physical "+kind);
            return s;
        }
        throw new Exception("No actual Willow site "+kind+" "+string.Join(",",blockers));
    }
    static void Near(Expedition g,Installation s)
    {
        for(int n=0;n<12;n++)
        {
            float a=n*(float)Math.PI/6;
            At(g,s.X+2f*(float)Math.Cos(a),s.Z+2f*(float)Math.Sin(a));
            if(g.AtCamp&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)))return;
        }
        throw new Exception("No actual Hearth approach");
    }
    public static Expedition Prepare(out Installation hearth,out Installation store)
    {
        var g=MorganRefugeChecks.Ready();MorganRefugeChecks.Occupy(g);
        Need(g.FileMorganRefuge(true)=="Refuge occupied report filed"&&!g.MorganLunchDiscovered,"genuine second report");
        var note=g.ByKey(Parcel.School).items.Find(o=>o.label=="Principal's key file");At(g,note.X,note.Z-.65f);g.Act(note,"Inspect");
        Need(g.MorganLunchActive&&g.TrackMorganLunch()&&ObjectiveInbox.Build(g).Any(o=>o.Kind==ObjectiveInboxKind.MorganLunch&&o.Tracked),"genuine principal revisit and tracked inbox "+g.morganLunchStatus+" "+g.morganRefugeStatus+" "+g.notice+" "+g.tracking+" "+g.HandsBusy+" "+g.level+" "+g.Origin+" "+g.PersonalStoryCompleted+" "+note.Title+" "+g.Range(note.X,note.Z)+" "+string.Join(",",note.Actions(g))+" "+note.house.Sight(g.X,g.Z,note.X,note.Z)+" "+note.house.Contains(g.X,g.Z)+" "+g.Combat);
        g.MorganRefugeBase.stores.Add(Item.Wood,5);g.MorganRefugeBase.stores.Add(Item.Parts,4);
        hearth=Build(g,Facility.Hearth,1);store=Build(g,Facility.Store,2);
        return g;
    }
    static void Pay(Expedition g,Installation hearth)
    {
        var b=g.MorganRefugeBase;Need(b.stores.Add(Item.Food),"finite pantry test beans");Need(g.bag.Add(Item.Water),"finite carried water");
        Near(g,hearth);Need(g.WaterAction("Deposit")=="Stored 1 L","actual paid clean water");int wood=g.Stock(Item.Wood),food=b.stores.Count(Item.Food),water=b.water;
        Need(g.Process(hearth,true)=="Batch started"&&g.morganLunchQueuedAt>0&&g.Stock(Item.Wood)==wood-1&&b.stores.Count(Item.Food)==food-1&&b.water==water-1,"actual paid school cooking receipt");
        g.Advance(16);
        Need(g.morganLunchCookedAt>0&&b.stores.Count(Item.Ration)==2&&b.stores.HasMealDeadline(g.morganLunchExpiry),"real fresh servings in school locker");
    }
    public static void Run()
    {
        var g=Prepare(out var hearth,out var store);var maya=g.ReadingMaya;
        maya.hunger=10;maya.thirst=5;AdvanceToDry(g);Pay(g,hearth);
        Need(g.morganLunchDinedAt==0,"cooking alone does not qualify");
        // The produced batch may be consumed or removed while the player is
        // away. A new real batch is required without replacing removed meals.
        for(int n=0;n<2;n++)Need(g.MorganRefugeBase.stores.Take(Item.Ration),"finite original serving removed");
        g.Progress();Need(g.morganLunchQueuedAt==0,"original lost batch may retry");
        Pay(g,hearth);AdvanceToDry(g);
        var h=g.ByKey(Parcel.School);At(g,h.x,h.z);Need(g.Assign(maya,Duty.Builder)=="Maya • Builder","actual settled worker");
        maya.hunger=60;maya.thirst=5;maya.hp=100;
        maya.x=store.X;maya.z=store.Z+3.25f;
        At(g,store.X+2.4f,store.Z+.8f);float oldX=maya.x,oldZ=maya.z;
        for(int i=0;i<400&&g.morganLunchDinedAt<=0;i++)g.Step(0,0,false,false,false,.05f);
        Need(g.morganLunchDiner==maya.id&&g.morganLunchDinedAt>0&&g.MorganRefugeBase.stores.Count(Item.Ration)==1&&
            maya.hunger<30&&maya.Gap(oldX,oldZ)>1,"actual local resident walks and eats exact meal: "+maya.activity+" "+maya.Gap(oldX,oldZ));
        Need(!g.MorganLunchCanFile,"safe real principal filing needed");
        var note=h.items.Find(o=>o.label=="Principal's key file");At(g,note.X,note.Z-.65f);int points=g.MissionSkillPoints;
        Need(g.FileMorganLunch()=="Willow lunch recorded"&&g.MissionSkillPoints==points&&g.tracking==0,"historical report no new reward");
        g.RestoreMorganLunch();Need(g.morganLunchStatus==Expedition.MorganLunchFiled&&g.FileMorganLunch()=="Willow lunch already recorded","durable no repeat");
        MorganReadingChecks.Observe(g);At(g,note.X,note.Z-.65f);points=g.MissionSkillPoints;
        Need(g.MorganReadingCanFile&&g.FileMorganReading()=="Library memory filed"&&g.MissionSkillPoints==points&&g.tracking==0,"actual local fourth memory and no further payout");
        g.RestoreMorganReading();Need(g.MorganReadingDiscovered&&!g.MorganReadingActive&&g.FileMorganReading()=="Library memory already filed","durable historical fourth");
        MorganReadingChecks.ObserveGarden(g);At(g,note.X,note.Z-.65f);points=g.MissionSkillPoints;
        Need(g.MorganGardenCanFile&&g.FileMorganGarden()=="School garden filed"&&g.MissionSkillPoints==points&&g.tracking==0,"actual fifth shared school harvest recorded without reward");
        g.RestoreMorganGarden();Need(g.MorganGardenDiscovered&&!g.MorganGardenActive&&g.FileMorganGarden()=="School garden already filed","durable fifth report");
        Console.WriteLine("Morgan school garden: real paid construction, seed, water, timely ripe harvest, ordinary school stores and safe fifth historical report passed");
        Console.WriteLine("Morgan the school lives on: actual finite Willow library book, local gift to real Maya and 15-minute shared reading, safe historical report passed");

        Console.WriteLine("Morgan Willow lunch: actual first+second refuge and Maya arrival, paid school batch, finite lost-batch retry, local physical food break with exact fresh serving and no historical payout passed");
    }
}
