using System;
using System.Linq;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using Greywood;
public sealed class AlderPaperMapTests
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Alder paper map: "+why);}
    static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static Fitting Paper(Expedition g)=>g.ByKey(Reedwater.Cabin).items.Find(o=>o.id==AlderbreakPaperMap.Paper);
    static void Use(Expedition g,Fitting o)
    {
        for(int n=0;n<16;n++)
        {
            float a=n*(float)Math.PI/8;At(g,o.X+1.05f*(float)Math.Cos(a),o.Z+1.05f*(float)Math.Sin(a));
            if(!o.house.Contains(g.X,g.Z)||g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))||!o.house.Sight(g.X,g.Z,o.X,o.Z))continue;
            g.Act(o,"Inspect");return;
        }
        throw new Exception("No reachable paper interaction");
    }
    static void Cache(Expedition g)=>At(g,AlderbreakPaperMap.CacheX+.67f,AlderbreakPaperMap.CacheZ+.05f);
    static void ToFork(Expedition g)
    {
        At(g,AlderbreakPaperMap.ForkX+2.5f,AlderbreakPaperMap.ForkZ+.6f);
        float x=AlderbreakPaperMap.ForkX,z=AlderbreakPaperMap.ForkZ;
        for(int i=0;i<100&&g.alderMapStatus==Expedition.AlderMapRead;i++)
        {
            float dx=x-g.X,dz=z-g.Z,len=(float)Math.Sqrt(dx*dx+dz*dz);
            if(len<.05f)break;dx/=len;dz/=len;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
        }
        Need(g.alderMapStatus==Expedition.AlderMapFork,"physical foot travel reached real fork at "+g.X+","+g.Z);
    }
    static void DryDay(Expedition g)
    {
        for(int day=g.day+1,last=g.day+15;day<last;day++){g.day=day;for(int i=420;i<1020;i+=30){g.minutes=i;if(!g.Raining&&!g.Dusk&&!g.Night)return;}}throw new Exception("No dry day block");
    }
    static void RainDay(Expedition g)
    {
        for(int day=g.day+1,last=g.day+15;day<last;day++)for(int i=420;i<1020;i+=30){g.day=day;g.minutes=i;if(g.Raining&&!g.Dusk&&!g.Night)return;}throw new Exception("No rainy block");
    }
    public static Expedition Prepare()
    {
        var g=new Expedition{scares=false,silence=999,minutes=700};g.enemies.Clear();
        var cabin=g.ByKey(Reedwater.Cabin);var original=cabin.Find(Fixture.Note);Need(original.id!=AlderbreakPaperMap.Paper&&Paper(g)!=null,"separate physical map and original handy note");
        Cache(g);Need(g.ForestPrompt!="E   Recover the trail medicine tin","preclue cannot recover tin");int count=g.bag.Count(Item.Bandage);
        Use(g,original);Need(!g.AlderMapDiscovered,"original ranger note is independent");
        g.fieldLead=Expedition.RangerLead;g.fieldLeadStep=1;
        Use(g,Paper(g));Need(g.fieldLeadStep==1,"separate paper cannot cross-credit old ranger note");g.fieldLead=g.fieldLeadStep=0;
        Use(g,Paper(g));Need(g.alderMapStatus==Expedition.AlderMapRead&&g.bag.Count(Item.Bandage)==count,"actual local paper discovery no free items");
        Use(g,Paper(g));Need(g.alderMapStatus==Expedition.AlderMapRead&&g.bag.Count(Item.Bandage)==count,"repeat read no stock creation");
        Need(g.TrackAlderMap()&&g.Destination(out float x,out float z)&&x==AlderbreakPaperMap.ForkX&&z==AlderbreakPaperMap.ForkZ,"rough trail fork not exact cache");
        Need(ObjectiveInbox.Build(g).Any(row=>row.Kind==ObjectiveInboxKind.AlderMap&&row.Tracked&&row.Selection==g.AlderMapChronicleIndex&&ObjectiveInbox.IsChronicle(row,g.CampaignChapter)),"tracked world inbox");
        Cache(g);Need(g.ForestPrompt!="E   Recover the trail medicine tin","cache requires physical fork");At(g,AlderbreakPaperMap.ForkX,AlderbreakPaperMap.ForkZ);Need(g.alderMapStatus==Expedition.AlderMapRead,"standing/refresh alone no travel credit");
        ToFork(g);Cache(g);Need(!g.ShoreWading&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,AlderbreakPaperMap.CacheX,AlderbreakPaperMap.CacheZ),"actual dry reachable off-trail cache");
        return g;
    }
    public static int Recover(Expedition g)
    {
        g.Step(0,0,false,false,true,.05f);Need(g.AlderCacheWorking,"actual timed cache search");
        int frames=0;while(g.ForestBusy&&frames<200){g.Step(0,0,false,false,false,.05f);frames++;}
        Need(!g.ForestBusy,"timed completed");return frames;
    }
    [Test] public void ActualSeparatePaperForkAndFiniteContentsPersist()
    {
        var g=Prepare();DryDay(g);int count=g.bag.Count(Item.Bandage);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");try
        {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.AreEqual(Expedition.AlderMapFork,g.alderMapStatus);
            Assert.AreEqual(Expedition.AlderMapTracking,g.tracking);Cache(g);Assert.Greater(Recover(g),0);
            Assert.True(g.AlderMapCollected);Assert.AreEqual(count+2,g.bag.Count(Item.Bandage));Assert.True(SaveSlots.Write(path,g));
            g=SaveSlots.Read(path);Assert.NotNull(g);Assert.True(g.AlderMapCollected);Assert.AreEqual(count+2,g.bag.Count(Item.Bandage));Cache(g);Assert.False(g.ForestPrompt.Contains("medicine tin"));
        }finally{File.Delete(path);}
    }
    [Test] public void DarknessThreatsAndFullPackLeaveContentsIntact()
    {
        var g=Prepare();DryDay(g);g.minutes=1200;g.flashlight=false;g.Step(0,0,false,false,true,.05f);Assert.False(g.ForestBusy);
        g.flashlight=true;g.Step(0,0,false,false,true,.05f);Assert.True(g.AlderCacheWorking);g.Step(1,0,false,false,false,.05f);Assert.False(g.AlderMapCollected);
        Cache(g);DryDay(g);int count=g.bag.Count(Item.Bandage),limit=g.bag.limit;g.bag.limit=g.bag.Load;
        Recover(g);Assert.False(g.AlderMapCollected);Assert.AreEqual(count,g.bag.Count(Item.Bandage));g.bag.limit=limit;
        Recover(g);Assert.True(g.AlderMapCollected);Assert.AreEqual(count+2,g.bag.Count(Item.Bandage));
    }
    [Test] public void BilingualLabelsLegacyAndCorruptDateCannotRestock()
    {
        var g=new Expedition();g.RestoreAlderMap();Assert.False(g.AlderMapDiscovered);
        g.alderMapStatus=Expedition.AlderMapRecovered;g.RestoreAlderMap();Assert.True(g.AlderMapCollected);
        foreach(string key in new[]{"Annotated trail map","Alderbreak pencil map","Follow the north trail to the west fork","Look for the tin beneath the trail marker","Wait for daylight or use a charged flashlight","E   Recover the trail medicine tin","Trail medicine tin recovered • 2 bandages","Tin recovered"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
