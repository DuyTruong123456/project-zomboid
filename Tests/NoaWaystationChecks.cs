using System;
using System.Linq;
using Greywood;
public static class NoaWaystationChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Noa waystation: "+why);}
    static void At(Expedition g,float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,act);g.Progress();}
    static Fitting Ranger(Expedition g)=>g.ByKey(Reedwater.Cabin).Find(Fixture.Note);
    static Fitting Crew(Expedition g)=>g.ByKey(Foxglove.Hut).Find(Fixture.Note);
    static void Ring(Expedition g)=>At(g,Foxglove.RingX,Foxglove.RingZ+1.2f);
    static void Gather(Expedition g,int i)
    {
        var node=ForestGoods.All[i];bool reachable=false;
        for(int n=0;n<12&&!reachable;n++)
        {
            float angle=n*.523599f;At(g,node.x+.65f*(float)Math.Cos(angle),node.z+.65f*(float)Math.Sin(angle));
            reachable=!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,node.x,node.z)&&g.inside==null&&!g.ShoreWading&&
                g.ForestPrompt.Contains(node.Herb?"Gather forest herbs":"Recover trail boards");
        }
        Need(reachable,"real reachable forest node "+i);g.Step(0,0,false,false,true,.016f);Need(g.ForestBusy,"actual timed gathering");
        for(int n=0;n<100&&g.ForestBusy;n++){g.Step(0,0,false,false,false,.05f);g.Progress();}
        Need(!g.ForestBusy&&!g.ForestNodeReady(i),"actual finite node depleted");
    }
    public static Expedition First()
    {
        var g=new Expedition{scares=false,silence=999,minutes=700};Need(g.ChooseOrigin(SurvivorOrigin.ForestSurveyor),"choose Noa");g.enemies.Clear();
        Use(g,Ranger(g),"Inspect");Need(g.PersonalStoryStage==1&&!g.NoaWaystationDiscovered,"actual first ranger note");
        At(g,Reedwater.PierStart+.72f,Reedwater.Z);Need(g.PersonalStoryStage==2,"actual first boardwalk on foot");
        Gather(g,0);Need(g.PersonalStoryStage==3&&g.bag.Count(Item.Herbs)==2,"actual first herbs");
        At(g,0,0);Need(g.FilePersonalStory()&&g.PersonalStoryCompleted&&!g.NoaWaystationDiscovered,"actual original home report");
        At(g,0,-6);Need(g.DrawWater().Contains("Jug")&&g.camp.jug==4,"actual source raw jug");
        Use(g,Ranger(g),"Inspect");Need(g.NoaWaystationActive&&g.noaWaystationStatus==Expedition.NoaWaystationOpen,"local second ranger inspection");
        Need(g.TrackNoaWaystation()&&g.Destination(out float x,out float z)&&x==Crew(g).X&&z==Crew(g).Z&&
            ObjectiveInbox.Build(g).Any(row=>row.Kind==ObjectiveInboxKind.NoaWaystation&&row.Tracked&&!ObjectiveInbox.IsChronicle(row,g.CampaignChapter)),"actual Foxglove note marker and personal inbox");
        Gather(g,3);Need(g.bag.Count(Item.Wood)==2,"actual finite trail boards");
        return g;
    }
    public static Expedition Prepared(bool preFuel=false)
    {
        var g=First();
        if(preFuel)
        {
            Ring(g);Need(g.TendFieldFire("Add fuel")=="Campfire lit"&&g.noaWaystationFuelAt==0,"before crew log payment does not qualify");
            Need(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&!g.NoaWaterEvidence&&g.camp.jug==3,"real early water not chapter evidence");
        }
        Use(g,Crew(g),"Inspect");Need(g.foxgloveBriefed&&g.noaWaystationLogAt>0,"actual crew log");
        Need(g.Destination(out float x,out float z)&&x==Foxglove.RingX&&z==Foxglove.RingZ,"actual ring marker");
        Ring(g);int wood=g.bag.Count(Item.Wood);g.enemies.Add(new Infected(1910,g.X+2,g.Z));
        Need(g.TendFieldFire("Add fuel")=="Campfire unsafe • clear infected"&&g.bag.Count(Item.Wood)==wood&&g.noaWaystationFuelAt==0,"unsafe payment blocked");g.enemies.Clear();
        Need(g.TendFieldFire("Add fuel")=="Campfire lit"&&g.bag.Count(Item.Wood)==wood-1&&g.noaWaystationFuelAt>=g.noaWaystationLogAt,"actual finite fire paid");
        return g;
    }
    public static void Boil(Expedition g)
    {
        Ring(g);int jug=g.camp.jug,water=g.bag.Count(Item.Water);float time=g.MealNow,fuel=g.fieldFireFuel;
        Need(g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"real existing recipe ready");
        Need(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.camp.jug==jug-1&&g.bag.Count(Item.Water)==water+1&&g.MealNow==time+10&&g.fieldFireFuel<fuel&&g.NoaWaterEvidence,"actual fire water receipt");
    }
    public static void Rest(Expedition g)
    {
        At(g,Foxglove.TentX,Foxglove.TentZ);Need(g.ForestPrompt.Contains("Rest in tent"),"actual tired safe tent prompt");
        g.Step(0,0,false,false,true,.05f);Need(g.ForestRestWork,"actual timed rest begins");
        g.Step(1,0,false,false,false,.05f);Need(!g.ForestBusy&&!g.NoaRestEvidence,"cancelled rest no evidence");
        At(g,Foxglove.TentX,Foxglove.TentZ);g.Step(0,0,false,false,true,.05f);g.enemies.Add(new Infected(1911,g.X+6,g.Z){stagger=40});
        g.Step(0,0,false,false,false,.05f);Need(!g.ForestBusy&&!g.NoaRestEvidence,"actual threat interrupts rest");g.enemies.Clear();
        At(g,Foxglove.TentX,Foxglove.TentZ);float before=g.fatigue,time=g.MealNow;
        g.Step(0,0,false,false,true,.05f);for(int i=0;i<180&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
        Need(!g.ForestBusy&&g.NoaRestEvidence&&g.noaWaystationRestGain>0&&g.fatigue<before&&g.MealNow>time+55,"actual completed tent rest and positive relief");
    }
    public static void File(Expedition g,bool water)
    {
        if(g.FieldFireLit)
        {
            Use(g,Crew(g),"Inspect");Need(!g.NoaWaystationReady&&!g.NoaCanFileWater&&!g.NoaCanFileRest,"lit fire prevents departure report");
            Ring(g);Need(g.TendFieldFire("Extinguish")=="Campfire out","actual fire extinguished");
        }
        At(g,0,0);Need(!g.NoaCanFileWater&&!g.NoaCanFileRest,"remote report no");
        Use(g,Crew(g),"Inspect");g.enemies.Add(new Infected(1912,Foxglove.X,Foxglove.Z-2.4f));
        Need(!g.NoaCanFileWater&&!g.NoaCanFileRest,"actual campsite hostile blocks report");g.enemies.Clear();
        Need(water?g.NoaCanFileWater&&!g.NoaCanFileRest:g.NoaCanFileRest&&!g.NoaCanFileWater,"matching actual evidence");
        int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Trailcraft);
        Need(g.FileNoaWaystation(water)==(water?"Water waystation report filed":"Rest waystation report filed")&&g.tracking==0&&!g.NoaWaystationActive&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Trailcraft)==xp,"historical report no extra reward");
        g.RestoreNoaWaystation();Need(g.noaWaystationStatus==(water?Expedition.NoaWaystationWater:Expedition.NoaWaystationRest)&&g.FileNoaWaystation(water)=="Trail waystation report already filed","persistent historical no duplicate");
    }
    public static void Run()
    {
        var g=Prepared(true);Boil(g);File(g,true);
        g=Prepared();Rest(g);File(g,false);
        var wrong=new Expedition{scares=false};wrong.ChooseOrigin(SurvivorOrigin.Morgan);wrong.personalStoryStage=Expedition.PersonalStoryEnd;
        Use(wrong,Ranger(wrong),"Inspect");Need(!wrong.NoaWaystationDiscovered,"wrong origin");
        Console.WriteLine("Noa trail waystation: genuine first notebook/boardwalk/herbs, physical second/crew logs, real finite plank, actual campfire raw-water recipe and timed restorative tent rest, safety/extinguish, two historical reports and no extra rewards passed");
    }
}
