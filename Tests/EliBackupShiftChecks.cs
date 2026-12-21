using System;
using System.Linq;
using Greywood;
public static class EliBackupShiftChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Eli shift: "+why);}
    static void At(Expedition g,float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,act);g.Progress();}
    public static Expedition FinishOriginal()
    {
        var g=new Expedition{scares=false,silence=999};Need(g.ChooseOrigin(SurvivorOrigin.RailTechnician),"choose Eli");g.enemies.Clear();
        var yard=g.ByKey(RailYard.Id);var note=yard.Find(Fixture.Note);var cache=yard.items.Find(o=>o.id==RailYard.Cache);
        Use(g,note,"Inspect");Need(g.PersonalStoryStage==1&&!g.EliShiftDiscovered,"first manifest only");
        Use(g,yard.Find(Fixture.Panel),"Switch on");Use(g,g.RailSignal,"Test freight signal");
        Need(g.PersonalStoryStage==2&&g.SignalReady&&g.bag.Count(Item.Parts)==1,"real first repair");
        Use(g,cache,"Release");Use(g,cache,"Search");
        for(int i=0;i<80;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
        Need(cache.state.searched,"real timed reserve search");
        Use(g,cache,"Take");Need(cache.state.stock==1&&g.PersonalStoryStage==3&&g.bag.Count(Item.Fuel)==1,"actual finite first reserve");
        At(g,0,0);Need(g.FilePersonalStory()&&g.PersonalStoryCompleted&&!g.EliShiftDiscovered,"actual original report");
        return g;
    }
    public static Expedition Trial(bool oldFuel=false)
    {
        var g=FinishOriginal();var yard=g.ByKey(RailYard.Id);var note=yard.Find(Fixture.Note);var gen=yard.Find(Fixture.Generator);var panel=yard.Find(Fixture.Panel);var cache=yard.items.Find(o=>o.id==RailYard.Cache);
        int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);
        if(oldFuel)
        {
            Use(g,gen,"Repair");Use(g,gen,"Refuel");
            Need(g.bag.Count(Item.Fuel)==0&&g.eliShiftFuelAt==0,"before chapter payment not counted");
        }
        Use(g,note,"Inspect");Need(g.EliShiftActive&&g.EliShiftObjective==(gen.state.broken?"Repair the rail workshop generator":"Refuel the rail workshop generator"),"genuine physical second inspection");
        Need(g.TrackEliShift()&&g.Destination(out float x,out float z)&&x==gen.X&&z==gen.Z&&
            ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.EliShift&&r.Tracked&&!ObjectiveInbox.IsChronicle(r,g.CampaignChapter)),"actual tracked journal location/inbox");
        Use(g,note,"Inspect");Need(g.entries.Count(e=>e.EndsWith("Eli reopened the freight manifest for a backup shift"))==1,"no duplicate chapter");
        At(g,0,0);Need(g.RunEliBackupTrial(g.RailSignal)=="Return to the freight signal controller safely","remote test blocked");
        if(gen.state.broken)Use(g,gen,"Repair");
        if(oldFuel)
        {
            Use(g,gen,"Refuel");Need(g.eliShiftFuelAt==0,"no fuel no chapter");
            Use(g,cache,"Take");Need(g.bag.Count(Item.Fuel)==1&&cache.state.stock==0,"actual remaining original fuel");
        }
        int cycles=gen.state.fuel;Use(g,gen,"Refuel");
        Need(g.eliShiftFuelAt>=g.eliShiftStartedAt&&g.bag.Count(Item.Fuel)==0&&gen.state.fuel==cycles+3,"exact real payment");
        Use(g,g.RailSignal,Expedition.EliTrialAction);Need(g.notice=="Turn off the rail workshop breaker"&&g.eliShiftStatus==Expedition.EliShiftOpen,"mains cannot qualify");
        Use(g,panel,"Switch off");Use(g,g.RailSignal,Expedition.EliTrialAction);
        Need(g.notice=="Start the fueled backup generator"&&!g.SignalLive,"off grid and no generator fails");
        Use(g,gen,"Switch on");Need(g.SignalLive&&gen.state.on&&gen.state.expires>g.MealNow,"actual backup live");
        At(g,g.RailSignal.X,g.RailSignal.Z-.65f);g.enemies.Add(new Infected(1888,g.X+.5f,g.Z));
        Need(g.EliTrialReason()=="Return to the freight signal controller safely","danger blocks genuine trial");g.enemies.Clear();
        // Genuine generator expiration state has a limited finite timer.
        int paidCycles=gen.state.fuel;float expiry=gen.state.expires;gen.state.fuel=1;gen.state.expires=g.MealNow+10;
        Need(g.EliTrialReason()=="Need fuel for the entire backup trial","known power expiry blocks trial");gen.state.fuel=paidCycles;gen.state.expires=expiry;
        float time=g.MealNow;
        Use(g,g.RailSignal,Expedition.EliTrialAction);
        Need(g.notice=="Backup signal trial completed"&&g.MealNow==time+15&&g.eliShiftStatus==Expedition.EliShiftTested&&g.eliShiftTrialAt==g.MealNow&&g.SignalLive,"real 15-minute test");
        Need(g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.EliCanFileBackup&&!g.EliCanFileMains,"no new skill award");
        Need(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.EliShift&&r.Status=="RETURN"),"ready inbox");
        return g;
    }
    public static void Run()
    {
        var wrong=new Expedition{scares=false};wrong.ChooseOrigin(SurvivorOrigin.Morgan);wrong.personalStoryStage=Expedition.PersonalStoryEnd;
        Use(wrong,wrong.ByKey(RailYard.Id).Find(Fixture.Note),"Inspect");Need(!wrong.EliShiftDiscovered,"different origin never opens");
        var g=Trial();Need(g.FileEliShift(false)=="Return to the controller with the chosen actual power state","no fake grid report");
        Need(g.FileEliShift(true)=="Backup shift recorded"&&g.eliShiftStatus==Expedition.EliShiftBackup&&g.tracking==0&&!g.EliShiftActive&&g.SignalLive,"actual backup report");
        Need(g.FileEliShift(true)=="Backup shift report already filed","one report");
        g.RestoreEliShift();Need(g.eliShiftStatus==Expedition.EliShiftBackup,"historical persisted state");
        g=Trial(true);var yard=g.ByKey(RailYard.Id);Use(g,yard.Find(Fixture.Panel),"Switch on");Use(g,yard.Find(Fixture.Generator),"Switch off");At(g,g.RailSignal.X,g.RailSignal.Z-.65f);
        Need(g.EliCanFileMains&&!g.EliCanFileBackup&&g.FileEliShift(false)=="Grid shift recorded"&&!yard.Find(Fixture.Generator).state.on&&g.SignalLive,"actual conservation report");
        g.RestoreEliShift();Need(g.eliShiftStatus==Expedition.EliShiftMains,"historical choice remains");
        Console.WriteLine("Eli backup shift: full original first report, genuine second inspection, actual finite fuel, real exclusive backup 15-minute trial, unsafe/remote/expiry guards, two physical filed choices and no new rewards passed");
    }
}
