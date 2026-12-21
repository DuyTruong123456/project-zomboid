using System;
using Greywood;
public static class RecoveryEpilogueChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Recovery epilogue: "+why);}
    static void Services(Expedition g,Settlement b,int guardId,int medicId)
    {
        b.nextRaid=99;b.water=2;b.diesel=180;
        var store=b==g.camp?g.locker:b.stores;store.Add(Item.Food,2);store.Add(Item.Bandage,2);
        int bay=0;
        foreach(var kind in new[]{Facility.Hearth,Facility.Garden,Facility.Generator,Facility.Infirmary,Facility.Beacon})
        {
            var s=new Installation{kind=kind,bay=bay,placed=true,worldX=b.X+6+bay%2*2,worldZ=b.Z+6+bay/2*2};
            if(kind==Facility.Garden){s.crop=0;s.wet=60;}
            b.sites.Add(s);bay++;
        }
        var guard=g.camp.people[guardId];guard.joined=guard.seen=true;guard.level=0;guard.hp=100;guard.homeId=b.id;
        guard.job=Duty.Guard;guard.x=b.GateX;guard.z=b.GateZ;guard.hunger=guard.thirst=5;
        var medic=g.camp.people[medicId];medic.joined=medic.seen=true;medic.level=0;medic.hp=100;medic.homeId=b.id;
        medic.job=Duty.Medic;medic.x=b.X;medic.z=b.Z;medic.hunger=medic.thirst=5;
    }
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static Expedition Setup(bool chosen=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        if(chosen)Need(g.ChooseOrigin(SurvivorOrigin.ClinicAide),"actual chosen origin");
        g.camp.claimed=true;g.boards=2;g.Open=false;g.Kit=g.Done=g.rested=g.transmitted=g.pump=true;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        Services(g,g.camp,0,1);
        var hospital=g.ByKey(Parcel.Mercy);At(g,hospital.x,hospital.z);g.Establish();var b=g.Current;
        Need(b.id==Parcel.Mercy,"real hospital settlement");Services(g,b,2,3);
        var police=g.ByKey(Parcel.Police);At(g,police.x,police.z);g.Establish();var c=g.Current;
        Need(c.id==Parcel.Police,"real police settlement");Services(g,c,4,5);
        Need(g.StabilizedDistricts==3&&!g.recoveryGoalAchieved&&!g.RecoveryEpilogueActive,"real service districts not yet earned until clock");
        return g;
    }
    public static void Run()
    {
        var g=Setup();Need(g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter)=="Earn the regional recovery milestone first","locked until actual recovery");
        Need(!ObjectiveInbox.Build(g).Exists(r=>r.Kind==ObjectiveInboxKind.Epilogue),"no objective before actual milestone");
        g.Advance(20);Need(g.recoveryGoalAchieved&&g.RecoveryEpilogueActive,"actual three stable districts and tutorial earn report");
        var row=ObjectiveInbox.Build(g).Find(r=>r.Kind==ObjectiveInboxKind.Epilogue);
        Need(row.Selection==11&&row.Status=="RETURN"&&ObjectiveInbox.IsChronicle(row,g.CampaignChapter),"real read-only inbox entry");
        Need(g.TrackRecoveryEpilogue()&&g.Destination(out float x,out float z)&&x==0&&z==0,"tracked actual home map");
        Need(g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter)=="Return to the safe home radio","remote report refused");
        At(g,0,0);g.selectedCamp=0;g.Open=true;
        Need(g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter)=="Return to the safe home radio","unsafe open shelter refused");g.Open=false;
        var b=g.Base(Parcel.Mercy);b.autoRelief=true;b.communityTrust=2;
        // Actual trust is exposed as a read-only relationship tally; no new trust is granted.
        var live=g.RecoveryEpilogueLive();Need(live.stable==3&&live.claims==3&&live.residents==6&&live.ServiceCount>=4&&live.trusted==1,"actual district overview");
        int food=g.locker.Count(Item.Food),bandages=g.bag.Count(Item.Bandage),points=g.MissionSkillPoints,entries=g.entries.Count;
        Need(g.RecoveryEpilogueReflection.StartsWith("Mara")&&g.RecoveryEpiloguePersonalLabel=="Personal story remains open","chosen origin and real unfinished personal story");
        Need(g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter)=="Recovery charter recorded"&&g.RecoveryEpilogueFiled&&g.recoveryEpilogueChoice==Expedition.RecoveryCountyCharter,"actual safe report and county choice");
        Need(g.RecoveryEpilogueRecorded.stable==live.stable&&g.RecoveryEpilogueRecorded.claims==live.claims&&g.RecoveryEpilogueRecorded.residents==live.residents&&g.RecoveryEpilogueRecorded.services==live.services,"actual current record snapshot");
        Need(g.locker.Count(Item.Food)==food&&g.bag.Count(Item.Bandage)==bandages&&g.MissionSkillPoints==points&&b.autoRelief&&b.communityTrust==2,"no invented reward, policy or trust mutation");
        Need(g.tracking==0&&!g.RecoveryEpilogueActive&&!ObjectiveInbox.Build(g).Exists(r=>r.Kind==ObjectiveInboxKind.Epilogue),"done clears tracking but not old quests");
        Need(g.FileRecoveryEpilogue(Expedition.RecoveryRefugeCharter)=="Recovery charter already recorded"&&g.entries.Count==entries+3,"one durable narrative choice");
        g.Open=true;b.communityTrust=0;Need(g.RecoveryEpilogueLive().stable==2&&g.RecoveryEpilogueRecorded.stable==3&&g.RecoveryEpilogueLive().trusted==0&&g.RecoveryEpilogueRecorded.trusted==1&&g.recoveryGoalAchieved,"current instability does not falsify filed snapshot or erase milestone");
        float clock=g.minutes;g.Advance(10);Need(g.minutes>clock&&g.health>0&&g.RecoveryEpilogueRecorded.stable==3,"free-play time continues");
        Need(g.RestoreCounty()&&g.RecoveryEpilogueFiled&&g.recoveryEpilogueChoice==Expedition.RecoveryCountyCharter,"restore keeps recorded choice");

        g=Setup(false);g.Advance(20);Need(g.RecoveryEpilogueActive&&g.RecoveryEpiloguePersonalLabel=="Personal history unrecorded","legacy identity remains eligible");
        // Physically open a real outpost gate after earning the recovery milestone.
        var remote=g.Base(Parcel.Police);var gate=remote.house.Find(Fixture.Door);
        At(g,gate.X,gate.Z-.8f);if(gate.state.locked)g.Act(gate,"Unlock");g.Act(gate,"Open");
        Need(g.RecoveryEpilogueLive().stable==2&&g.recoveryGoalAchieved,"actual district declined after earned goal");
        At(g,0,0);g.selectedCamp=0;g.Open=false;
        Need(g.FileRecoveryEpilogue(Expedition.RecoveryRefugeCharter)=="Recovery charter recorded"&&g.recoveryEpilogueChoice==Expedition.RecoveryRefugeCharter,"legacy earned milestone can file with truthful reduced stability");
        Need(g.RecoveryEpilogueRecorded.stable==2&&g.RecoveryEpilogueReflection.StartsWith("Morgan")&&g.RecoveryEpilogueInstruction.Contains("Free play continues"),"local refuge epilogue truthful and playable");
        Console.WriteLine("Recovery epilogue: genuine milestone, actual overview, safe home, origin reflection, two durable choices, immutable truth and continued play passed");
    }
}
