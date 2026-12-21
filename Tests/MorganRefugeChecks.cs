using System;
using System.Linq;
using Greywood;
public static class MorganRefugeChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Morgan refuge: "+why);}
    static void At(Expedition g,float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.climb=0;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,act);g.Progress();}
    static Fitting Note(Expedition g)=>g.ByKey(Parcel.School).items.Find(o=>o.label==Parcel.ClassFile);
    public static Expedition First()
    {
        var g=new Expedition{scares=false,silence=999,minutes=450};Need(g.ChooseOrigin(SurvivorOrigin.Morgan),"choose actual Morgan");g.enemies.Clear();
        var school=g.ByKey(Parcel.School);var gate=school.above.items.Find(o=>o.label=="Class 2B barricade");var desk=school.above.items.Find(o=>o.label=="Student desk");
        Use(g,Note(g),"Inspect");Need(g.classKey&&g.PersonalStoryStage==1&&!g.MorganRefugeDiscovered,"only first chapter");
        Use(g,gate,"Release");Need(!gate.state.locked&&g.PersonalStoryStage==2,"physical classroom");
        if(!desk.state.open)Use(g,desk,"Open");Use(g,desk,"Search");
        for(int i=0;i<100&&!desk.state.searched;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
        Need(desk.state.searched&&g.PersonalStoryStage==3,"real timed student desk search");
        At(g,0,0);Need(g.FilePersonalStory()&&g.PersonalStoryCompleted&&!g.MorganRefugeDiscovered,"original home report");
        return g;
    }
    public static void ClaimAndGather(Expedition g)
    {
        At(g,0,0);g.Claim();g.Claim();Need(g.camp.claimed,"actual Greywood claim");g.camp.nextRaid=99;
        At(g,-2,-6);g.Salvage();At(g,5,-4);g.Salvage();Need(g.bag.Count(Item.Wood)==6&&g.bag.Count(Item.Parts)==5,"actual finite timber and road crew caches");
        var school=g.ByKey(Parcel.School);At(g,school.x,school.z);Need(g.Establish().Contains("claimed")&&g.Current.id==Parcel.School,"actual Willow claim");g.Current.nextRaid=99;
    }
    public static Installation Site(Expedition g,int bay=0)
    {
        var school=g.ByKey(Parcel.School);At(g,school.x,school.z);
        foreach(int side in new[]{-1,1})
        for(float dx=9;dx<=11.5f;dx+=.5f)for(float dz=-5;dz<=5;dz+=1)
        {
            var s=new Installation{kind=Facility.Bunk,bay=bay,placed=true,worldX=school.x+side*dx,worldZ=school.z+dz};
            if(g.CheckSite(s)==""){Console.WriteLine("Morgan actual legal bunk: "+s.X+", "+s.Z);return s;}
        }
        throw new Exception("No legal actual Willow bunk placement");
    }
    static void Work(Expedition g,Installation s)
    {for(int i=0;i<8&&s.work>0;i++)g.Construct(s,"Work");Need(s.Ready,"actual completed work");}
    public static Expedition Ready(bool existing=false)
    {
        var g=First();ClaimAndGather(g);var school=g.ByKey(Parcel.School);
        Installation s=null;
        if(existing){s=Site(g);Need(g.PlaceSite(s).StartsWith("Materials committed"),"old paid site");Work(g,s);Need(!g.MorganRefugeDiscovered,"prechapter build no opening");}
        Use(g,Note(g),"Inspect");Need(g.MorganRefugeActive&&g.MorganRefugeBunk==null,"actual second inspection and no prechapter credit");
        Need(g.TrackMorganRefuge()&&g.Destination(out float x,out float z)&&x==school.Find(Fixture.Door).X&&z==school.Find(Fixture.Door).Z&&
            ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.MorganRefuge&&r.Tracked&&!ObjectiveInbox.IsChronicle(r,g.CampaignChapter)),"actual tracked school entrance and personal inbox");
        Use(g,Note(g),"Inspect");Need(g.entries.Count(e=>e.EndsWith("Morgan reopened the Willow roll call for a refuge"))==1,"no duplicate chapter");
        if(existing)
        {
            int wood=g.bag.Count(Item.Wood),parts=g.bag.Count(Item.Parts);Need(g.Construct(s,"Upgrade")=="Upgraded"&&g.bag.Count(Item.Wood)==wood-1&&g.bag.Count(Item.Parts)==parts-1,"real old bunk paid upgrade");
            Need(g.MorganRefugeBunk==s&&g.MorganRefugeReady,"existing save upgrade qualifies");
        }
        else
        {
            s=Site(g);int wood=g.bag.Count(Item.Wood),parts=g.bag.Count(Item.Parts);Need(g.PlaceSite(s).StartsWith("Materials committed"),"actual reachable paid bunk");
            Need(g.bag.Count(Item.Wood)==wood-3&&g.bag.Count(Item.Parts)==parts-1&&g.MorganRefugeBunk==s&&!g.MorganRefugeReady,"exact payment but not yet ready");
            Need(g.Destination(out x,out z)&&x==s.X&&z==s.Z,"actual tracked incomplete physical bunk");
            Need(g.Construct(s,"Cancel").StartsWith("Cancelled")&&g.MorganRefugeBunk==null&&g.morganRefugePaidAt==0,"cancel clears old receipt");
            s=Site(g);Need(g.PlaceSite(s).StartsWith("Materials committed"),"new paid bunk after cancellation");Work(g,s);
            Need(g.MorganRefugeReady&&g.Current.Capacity>=3,"actual new bed capacity");
        }
        Use(g,Note(g),"Inspect");Need(g.MorganCanFilePrepared&&!g.MorganCanFileOccupied,"safe report at actual principal file; no fabricated occupant");
        Need(g.Destination(out x,out z)&&x==Note(g).X&&z==Note(g).Z,"actual principal report destination");
        At(g,0,0);Need(!g.MorganCanFilePrepared&&g.FileMorganRefuge(false)=="Return to the secure principal's file with a completed paid bunk","remote report blocked");
        Use(g,Note(g),"Inspect");var enemy=new Infected(1890,school.x,school.z){level=school.above.Level};g.enemies.Add(enemy);
        Need(!g.MorganCanFilePrepared,"actual upper floor threat blocks refuge report");g.enemies.Clear();
        s.hp=0;Need(!g.MorganRefugeReady&&!g.MorganCanFilePrepared,"actual destroyed bed cannot qualify");Need(g.bag.Count(Item.Parts)>0,"remaining real road crew scrap");
        // A normal paid repair of the already tracked bed restores readiness.
        Need(g.Construct(s,"Repair")=="Repaired"&&g.MorganCanFilePrepared,"actual restored bed");
        return g;
    }
    public static void Occupy(Expedition g)
    {
        var maya=g.ReadingMaya;var site=g.MorganRefugeBase;
        At(g,maya.x,maya.z-.35f,maya.level);g.selectedCamp=site.id;
        g.Recruit(maya,"Talk");int water=g.bag.Count(Item.Water);
        Need(g.Recruit(maya,"Help")=="Ready to travel"&&g.bag.Count(Item.Water)==water-1,"actual paid Maya rescue");
        g.Recruit(maya,"Follow");Need(maya.escort&&maya.homeId==site.id,"real Willow escort");
        // Use the same final arrival fixture as existing school escort tests;
        // real Step earns the actual joined state rather than setting it.
        maya.level=0;maya.x=site.GateX;maya.z=site.GateZ;At(g,site.GateX,site.GateZ);
        for(int i=0;i<90&&!maya.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(maya.joined&&!maya.escort&&maya.homeId==site.id,"actual joined Willow resident");
        Use(g,Note(g),"Inspect");Need(g.MorganCanFileOccupied&&g.MorganRefugeOccupant==maya,"actual local living resident evidence");
    }
    public static void Run()
    {
        var g=Ready();int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);Need(g.FileMorganRefuge(false)=="Refuge prepared report filed"&&g.tracking==0&&!g.MorganRefugeActive,"actual prepared report");
        Need(g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.FileMorganRefuge(false)=="Willow refuge report already filed","no duplicate reward");
        g.RestoreMorganRefuge();Need(g.morganRefugeStatus==Expedition.MorganRefugePrepared,"historical report");
        g=Ready(true);Occupy(g);var resident=g.MorganRefugeOccupant;points=g.MissionSkillPoints;xp=g.SkillXP(PlayerSkill.Workshop);
        Need(g.FileMorganRefuge(true)=="Refuge occupied report filed"&&g.morganRefugeResident==resident.id&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp,"actual occupied historical report no extra reward");
        g.RestoreMorganRefuge();Need(g.morganRefugeStatus==Expedition.MorganRefugeOccupied&&g.morganRefugeResident==resident.id,"historical resident evidence persisted");
        var other=new Expedition{scares=false};other.ChooseOrigin(SurvivorOrigin.ClinicAide);other.personalStoryStage=Expedition.PersonalStoryEnd;
        Use(other,Note(other),"Inspect");Need(!other.MorganRefugeDiscovered,"wrong origin");
        Console.WriteLine("Morgan classroom refuge: original school arc, actual claim/salvage/paid construction and cancel/upgrade/repair, exact tracked site, safety on both floors, real Maya arrival/occupancy and historical choice with no extra reward passed");
    }
}
