using System;
using System.Linq;
using Greywood;
public static class MaraFollowChecks
{
    static void Need(bool b,string why){if(!b)throw new Exception("Mara follow-up: "+why);}
    static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    public static Expedition Setup(out Resident patient,out Resident medic,out Installation site)
    {
        // Controlled model starting receipt; native scenario plays the actual prior ward.
        var g=new Expedition{scares=false,silence=999,minutes=740};Need(g.ChooseOrigin(SurvivorOrigin.ClinicAide),"actual Mara selection");
        g.personalStoryStage=Expedition.PersonalStoryEnd;g.maraWardStatus=Expedition.MaraWardStocked;
        var note=g.ByKey(Parcel.Mercy).Find(Fixture.Note);At(g,note.X+.65f,note.Z);g.Act(note,"Inspect");
        Need(g.MaraFollowActive&&g.TrackMaraFollow()&&ObjectiveInbox.Build(g).Any(o=>o.Kind==ObjectiveInboxKind.MaraFollow&&o.Tracked),"genuine third local inspection and tracked inbox");
        g.camp.claimed=true;g.camp.nextRaid=99;g.selectedCamp=0;
        patient=g.camp.people[0];medic=g.camp.people[2];
        foreach(var p in new[]{patient,medic}){p.joined=p.seen=true;p.homeId=0;p.level=0;p.hunger=p.thirst=5;p.hp=100;}
        site=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=-6,worldZ=-7};
        At(g,0,0);g.bag.Add(Item.Wood,3);g.bag.Add(Item.Parts,3);Need(g.PlaceSite(site).StartsWith("Materials committed"),"real reachable home infirmary built");while(!site.Ready)g.Construct(site,"Work");patient.x=-4.1f;patient.z=-7;medic.x=-7.4f;medic.z=-7;
        At(g,-6,-9);Need(!g.MaraFollowCanRegister,"unstaffed station rejected");
        Need(g.Assign(medic,Duty.Medic,site.bay)=="Emily • Medic","ordinary actual assignment");
        Need(g.RegisterMaraFollow()=="Local infirmary registered","physical staffed bed registration");
        return g;
    }
    public static void Injure(Expedition g,Resident p)
    {
        At(g,8,20);p.x=8;p.z=24;p.team=true;p.order=Order.Stay;g.obstacles.Clear();
        g.enemies.Add(new Infected(999,8,24.6f){brute=true});g.Think(.05f,false);
        Need(p.hp<100&&p.bleedRate>0,"actual local infected injury");
        g.enemies.Clear();p.team=false;p.x=-3.3f;p.z=-7;At(g,-6,-9);
    }
    public static void Run()
    {
        var g=Setup(out var p,out var m,out var s);
        Injure(g,p);g.locker.Add(Item.Bandage);
        for(int i=0;i<150;i++)g.Step(0,0,false,false,false,.05f);
        Need(g.maraFollowTreatedAt==0&&g.locker.Count(Item.Bandage)==1&&p.bleedRate>0,"no clean water cannot earn treatment");
        g.camp.water=1;float distance=p.Gap(s.X,s.Z);
        for(int i=0;i<400&&g.maraFollowTreatedAt<=0;i++)g.Step(0,0,false,false,false,.05f);
        Need(g.maraFollowTreatedAt>0&&g.maraFollowPatient==p.id&&g.maraFollowMedic==m.id&&p.bleedRate==0&&g.camp.water==0&&g.locker.Count(Item.Bandage)==0&&distance>=p.Gap(s.X,s.Z),"actual patient arrival/medic and real finite supplies");
        At(g,p.x+.7f,p.z);Need(!g.MaraFollowCanCheck,"recovery cannot be immediate");
        At(g,80,80);g.Advance(26);Need(!g.MaraFollowCanCheck,"remote recheck rejected");
        At(g,p.x+.7f,p.z);Need(g.CheckMaraPatient()=="Patient follow-up recorded","safe actual stable follow-up");
        var note=g.ByKey(Parcel.Mercy).Find(Fixture.Note);At(g,note.X+.65f,note.Z);int points=g.MissionSkillPoints;
        Need(g.FileMaraFollow()=="Follow-up round filed"&&g.MissionSkillPoints==points&&g.tracking==0,"historical report no bonus");
        g.RestoreMaraFollow();Need(g.maraFollowStatus==Expedition.MaraFollowFiled&&g.FileMaraFollow()=="Follow-up round already filed","durable completed report");
        MaraFieldChecks.Observe(g);At(g,note.X+.65f,note.Z);points=g.MissionSkillPoints;
        Need(g.MaraFieldCanFile&&g.FileMaraField()=="Field aid report filed"&&g.MissionSkillPoints==points&&g.tracking==0,"actual fourth local record, no bonus");
        g.RestoreMaraField();Need(g.MaraFieldDiscovered&&!g.MaraFieldActive&&g.FileMaraField()=="Field aid report already filed","actual durable fourth");
        MaraFieldChecks.ObserveSupply(g);At(g,note.X+.65f,note.Z);points=g.MissionSkillPoints;
        Need(g.MaraSupplyCanFile&&g.FileMaraSupply()=="Medical delivery filed"&&g.MissionSkillPoints==points&&g.tracking==0,"actual local fifth medical delivery report, no extra reward");
        g.RestoreMaraSupply();Need(g.MaraSupplyDiscovered&&!g.MaraSupplyActive&&g.FileMaraSupply()=="Medical delivery already filed","durable fifth medical receipt");
        Console.WriteLine("Mara medical supply link: actual paid Mercy bandage courier, remote arrival excluded, local destination infirmary receipt and safe fifth report passed");
        Console.WriteLine("Mara away from the ward: actual companion contact injury, paid local bandage and historical Mercy filing passed");

        g=Setup(out p,out m,out s);Injure(g,p);g.locker.Add(Item.Bandage);g.camp.water=1;At(g,100,100);g.Advance(20);
        Need(p.bleedRate==0&&g.maraFollowTreatedAt==0,"normal remote care succeeds but was not witnessed");
        Console.WriteLine("Mara follow-up round: physical staffed registration, actual local finite bandage/clean water and resident injury improvement, normal remote care excluded, elapsed safe reassessment and history passed");
    }
}
