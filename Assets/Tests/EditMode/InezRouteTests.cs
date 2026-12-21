using System;
using System.Linq;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using Greywood;
public sealed class InezRouteTests
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Inez route: "+why);}
    static void At(Expedition g,float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,act);g.Progress();}
    static void Take(Expedition g,Fitting o)
    {
        if(!o.state.open)Use(g,o,"Open");Use(g,o,"Search");
        for(int n=0;n<200&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
        Need(o.state.searched,"actual finite search");int stock=o.state.stock;Use(g,o,"Take");Need(o.state.stock==stock-1,"actual finite take");
    }
    static Fitting Register(Expedition g)=>g.ByKey(Parcel.Cinema).items.Find(o=>o.label=="Showtime register");
    static Fitting Desk(Expedition g)=>g.ByKey(Parcel.ProjectionBooth).items.Find(o=>o.label=="Projection desk");
    static Fitting Stage(Expedition g)=>g.ByKey(Parcel.Cinema).items.Find(o=>o.label=="Stage supplies");
    static Fitting Gate(Expedition g)=>g.ByKey(Parcel.Cinema).items.Find(o=>o.label=="Auditorium shutter");
    public static Expedition Prepare()
    {
        var g=new Expedition{scares=false,silence=999,minutes=700};Need(g.ChooseOrigin(SurvivorOrigin.Projectionist),"choose Inez");g.enemies.Clear();
        var h=g.ByKey(Parcel.Cinema);var booth=h.above;
        Use(g,Register(g),"Inspect");Need(g.cinemaLedger&&g.PersonalStoryStage==1,"actual first register");
        Use(g,booth.Find(Fixture.Panel),"Switch on");Use(g,booth.items.Find(o=>o.label=="Projection control"),"Inspect");
        Need(g.cinemaProjection&&g.PersonalStoryStage==2,"actual projected show");
        Use(g,Gate(g),"Release");Take(g,Stage(g));Need(g.PersonalStoryStage==3&&g.bag.Count(Item.Torch)==1,"actual finite stage torch");
        At(g,0,0);Need(g.FilePersonalStory()&&!g.InezRouteDiscovered,"actual first home report");
        Use(g,Register(g),"Inspect");Need(g.InezRouteActive&&g.TrackInezRoute(),"real second register");
        Need(g.Destination(out float x,out float z)&&x==h.Find(Fixture.Stairs).X&&z==h.Find(Fixture.Stairs).Z,"upper floor via real stair map");
        Need(ObjectiveInbox.Build(g).Any(row=>row.Kind==ObjectiveInboxKind.InezRoute&&row.Tracked&&!ObjectiveInbox.IsChronicle(row,g.CampaignChapter)),"actual personal inbox");
        Use(g,Desk(g),"Inspect");Need(g.inezRouteDeskAt>0,"actual projection desk");
        int cells=g.bag.Count(Item.Cell);Need(g.RechargeFlashlight()&&g.bag.Count(Item.Cell)==cells-1&&g.inezRouteBatteryAt>0,"actual battery consumption");
        int slot=Array.FindIndex(g.bag.ids,i=>i==(int)Item.Torch);Need(slot>=0,"real stage torch in pack");g.Equip(slot);Need(g.gear[8]==(int)Item.Torch+1,"actual equipped stage torch");
        Use(g,h.Find(Fixture.Panel),"Switch off");Need(!h.Power&&booth.Power,"ground off, upper independent");
        if(!Gate(g).state.open)Use(g,Gate(g),"Open");g.flashlight=true;
        return g;
    }
    static void BeginWalk(Expedition g)
    {
        var stage=Stage(g);At(g,stage.X+1.0f,stage.Z-.1f);g.Act(stage,"Inspect");Need(g.InezRouteWalking,"actual stage case begins route at "+g.X+","+g.Z);
    }
    static void WalkTo(Expedition g,float x,float z)
    {
        for(int n=0;n<280&&Expedition.Distance(g.X,g.Z,x,z)>.13f;n++)
        {
            float dx=x-g.X,dz=z-g.Z,length=(float)Math.Sqrt(dx*dx+dz*dz);
            float speed=Math.Min(1,length*4);dx=dx/length*speed;dz=dz/length*speed;
            g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
        }
        Need(Expedition.Distance(g.X,g.Z,x,z)<=.22f,"actual traversable waypoint "+x+","+z+" from "+g.X+","+g.Z);
    }
    public static void CompleteWalk(Expedition g)
    {
        BeginWalk(g);
        var h=g.ByKey(Parcel.Cinema);var reg=Register(g);
        WalkTo(g,h.x,h.z+h.d-1.08f);WalkTo(g,h.x,h.Divider-1.25f);
        WalkTo(g,reg.X,reg.Z+.9f);
        Need(g.InezRouteEvidence&&!g.InezRouteWalking&&g.inezRouteMeters>=8&&g.InezCanFile,"actual continuous dark stage to register via shutter: "+g.inezRouteMeters);
    }
    [Test] public void PhysicalRouteUsesActualLightBatteryAndShutterAndPersists()
    {
        var g=Prepare();int cells=g.bag.Count(Item.Cell);float battery=g.battery;CompleteWalk(g);
        Assert.AreEqual(cells,g.bag.Count(Item.Cell));Assert.Less(g.battery,battery);Assert.True(g.InezCanFile);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");try
        {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.True(g.InezCanFile);
            int pts=g.MissionSkillPoints;Assert.AreEqual("Dark route report filed",g.FileInezRoute());Assert.AreEqual(pts,g.MissionSkillPoints);
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.AreEqual("Dark route report already filed",g.FileInezRoute());
        }finally{File.Delete(path);}
    }
    [Test] public void InterruptedOrReloadedWalkCannotInventEvidence()
    {
        var g=Prepare();BeginWalk(g);g.flashlight=false;g.Step(0,0,false,false,false,.05f);Assert.False(g.InezRouteWalking);
        g.flashlight=true;BeginWalk(g);At(g,Register(g).X,Register(g).Z+.9f);g.Step(0,0,false,false,false,.05f);Assert.False(g.InezRouteEvidence);Assert.False(g.InezRouteWalking);
        BeginWalk(g);string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");try
        {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.False(g.InezRouteWalking);Assert.False(g.InezRouteEvidence);Assert.Greater(g.inezRouteBatteryAt,0);
            g.flashlight=true;CompleteWalk(g);Assert.True(g.InezCanFile);
        }finally{File.Delete(path);}
    }
    [Test] public void InezLabelsLocalizeAndLegacyDefaults()
    {
        var legacy=new Expedition();legacy.RestoreInezRoute();Assert.False(legacy.InezRouteDiscovered);
        foreach(string key in new[]{"The way out in darkness","Inspect the projection desk upstairs","Use one real battery inside Regent","Switch off the ground-floor breaker","Inspect the stage supplies to begin the walk","Walk the lit route to the showtime register","File dark route report","Dark route report filed"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
