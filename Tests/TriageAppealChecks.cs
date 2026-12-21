using System;
using Greywood;
public static class TriageAppealChecks
{
    static void Need(bool v,string why){if(!v)throw new Exception("Medical appeal: "+why);}
    static Expedition Setup(out Resident p,bool radio=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=radio,X=8,Z=8};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        p=g.camp.people[0];p.joined=p.seen=true;p.homeId=0;p.level=0;p.x=5.5f;p.z=1;p.hunger=p.thirst=5;
        g.Refresh(true);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();}
    public static void Run()
    {
        var g=Setup(out var p);g.Progress();Need(!g.MedicalAppealActive,"healthy resident no appeal");
        g.X=8;g.Z=20;p.x=8;p.z=24;p.team=true;p.order=Order.Stay;g.Refresh(true);
        g.obstacles.Clear();g.enemies.Add(new Infected(999,8,24.6f){brute=true});g.Think(.05f,false);
        Need(p.hp<100&&p.bleedRate>=.75f,"actual infected injury produces eligible bleeding "+p.hp+" / "+p.bleedRate);
        g.enemies.Clear();p.team=false;p.x=5.5f;p.z=1;At(g,80,80);float hp=p.hp;g.Advance(5);
        Need(!g.MedicalAppealActive&&p.hp<hp,"sustained unresolved injury not yet ten minutes");
        g.Advance(5);Need(g.MedicalAppealActive&&g.MedicalPatient==p,"radio reveals real critically wounded survivor after ten");
        Need(g.TrackMedicalAppeal()&&g.Destination(out float x,out float z)&&x==p.x&&z==p.z,"actual current patient coordinate");
        g.Progress();g.Progress();Need(g.entries.FindAll(e=>e.EndsWith("Medical appeal • "+p.Name)).Count==1,"one appeal");
        int bandages=g.bag.Count(Item.Bandage),skill=g.MissionSkillPoints;
        Need(g.TreatMedicalAppeal(Item.Bandage)=="Approach the injured resident"&&g.bag.Count(Item.Bandage)==bandages,"remote medicine disallowed");
        At(g,p.x+.9f,p.z);g.enemies.Add(new Infected(999,p.x,p.z+.6f));
        Need(g.TreatMedicalAppeal(Item.Bandage)=="Clear threats before treating the resident","unsafe treatment disallowed");g.enemies.Clear();
        while(g.bag.Take(Item.Bandage)){}while(g.locker.Take(Item.Bandage)){}
        Need(g.TreatMedicalAppeal(Item.Bandage)=="Need Bandage"&&p.bleedRate>0,"no phantom treatment");
        Need(g.bag.Add(Item.Bandage),"finite bandage");float morale=p.morale;
        Need(g.TreatMedicalAppeal(Item.Bandage).Contains(p.Name)&&g.bag.Count(Item.Bandage)==0&&p.bleedRate==0,"real bandage stops bleeding");
        Need(g.medicalAppealStatus==Expedition.MedicalStabilized&&g.medicalAppealCompleted==1&&g.tracking==0&&p.morale==Math.Min(100,morale+3),"paid stabilization closes event");
        g.Progress();Need(g.medicalAppealCompleted==1&&g.MissionSkillPoints==skill,"no duplicate or skill payout");

        g=Setup(out p,false);p.hp=50;p.woundSeverity=75;p.bleedRate=1.2f;At(g,80,80);
        g.Advance(10);Need(!g.MedicalAppealActive,"no remote appeal without radio");
        At(g,p.x+.8f,p.z);Need(g.MedicalAppealActive,"local reveal");
        p.team=true;g.Progress();Need(g.medicalAppealStatus==Expedition.MedicalWithdrawn,"companion care not competing with settled appeal");

        g=Setup(out p);p.hp=48;p.woundSeverity=70;p.bleedRate=.7f;
        var medic=g.camp.people[2];medic.joined=medic.seen=true;medic.homeId=0;medic.level=0;medic.hp=100;medic.job=Duty.Medic;medic.x=-7.5f;medic.z=-7;medic.hunger=medic.thirst=5;
        var site=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=-6,worldZ=-7};g.camp.sites.Add(site);
        g.locker.Add(Item.Bandage);g.camp.water=0;g.Advance(10);
        Need(g.MedicalAppealActive&&g.locker.Count(Item.Bandage)==1&&p.bleedRate>0,"medic without clean water cannot pretend to heal");
        g.camp.water=1;g.Advance(10);g.Progress();
        Need(g.medicalAppealStatus==Expedition.MedicalStabilized&&g.medicalAppealCompleted==1&&g.locker.Count(Item.Bandage)==0&&g.camp.water==0&&p.bleedRate==0,"actual existing triage consumes finite bandage and water");

        g=Setup(out p);p.hp=5;p.bleedRate=3;p.woundSeverity=90;g.Advance(10);
        Need(g.MedicalAppealActive&&p.hp>0,"critical resident real survival window");
        g.Advance(40);Need(g.medicalAppealStatus==Expedition.MedicalLost&&p.hp==0&&g.medicalAppealCompleted==0,"untreated real death, no artificial deadline");

        g=Setup(out p);p.hp=65;p.woundSeverity=66;p.bleedRate=0;g.Advance(10);
        Need(g.MedicalAppealActive,"sustained severe wound without bleeding");
        g.Advance(45);Need(g.medicalAppealStatus==Expedition.MedicalIndependent&&g.medicalAppealCompleted==0,"natural healing cannot earn paid stabilization");
        g=Setup(out p);p.hp=25;p.woundSeverity=0;p.bleedRate=0;g.Advance(20);
        Need(!g.MedicalAppealActive,"low health alone is not an injury appeal");
        Console.WriteLine("Medical appeal: actual injury, sustained/local/radio reveal, physical paid and medic treatment, real death/withdrawal/natural healing, no duplicate payout passed");
    }
}
