using System;
using Greywood;
public static class ResidentRelationshipChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Personal bond: "+why);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.Refresh(true);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static Resident InitialRescue(Expedition g)
    {
        var p=g.camp.people[0];p.x=2;p.z=-8;p.level=0;
        At(g,2,-7);g.Recruit(p,"Talk");while(g.bag.Take(Item.Water)){}
        Need(g.Recruit(p,"Help")=="Need Water in pack"&&!p.relationshipRescuePending&&p.RelationshipLevel==0,"failed initial help no memory");
        g.bag.Add(Item.Water);Need(g.Recruit(p,"Help")=="Ready to travel"&&p.relationshipRescuePending&&p.RelationshipLevel==0&&g.bag.Count(Item.Water)==0,"real paid aid waits for actual rescue arrival");
        g.Recruit(p,"Wait");Need(p.RelationshipLevel==0,"no completed rescue until physical escort");
        g.Recruit(p,"Follow");Need(p.escort,"actual escort accepted");
        At(g,5,0);for(int i=0;i<180&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(p.joined&&!p.escort&&!p.relationshipRescuePending&&p.relationshipEvidence==Resident.BondRescue,"physical arrival grants initial memory once");
        return p;
    }
    static float RestMorale(bool bonded,bool safe)
    {
        var g=Start();At(g,0,0);var p=g.camp.people[0];p.seen=p.joined=p.team=true;p.homeId=0;p.level=0;p.x=1;p.z=0;
        p.order=safe?Order.Stay:Order.Follow;p.morale=50;p.hunger=p.thirst=5;
        p.relationshipEvidence=bonded?Resident.BondFood|Resident.BondWater|Resident.BondCare:0;
        g.Advance(60);Need(p.order==(safe?Order.Stay:Order.Follow),"orders unchanged");
        return p.morale;
    }
    public static void Run()
    {
        var g=Start();var p=InitialRescue(g);int points=g.MissionSkillPoints;
        At(g,p.x+.5f,p.z);p.hunger=20;
        Need(g.Supply(p,Item.Food).Contains(p.Name)&&p.RelationshipLevel==1,"unneeded paid supply no bond");
        p.hunger=80;Need(g.Supply(p,Item.Food)=="Need Beans"&&p.RelationshipLevel==1,"no supplies no evidence");
        g.bag.Add(Item.Food);Need(g.Supply(p,Item.Food).Contains(p.Name)&&g.bag.Count(Item.Food)==0&&p.hunger==30&&p.RelationshipLevel==2,"actual meaningful food relief");
        p.thirst=80;g.bag.Add(Item.Water);g.Supply(p,Item.Water);
        Need(p.thirst==25&&p.RelationshipLevel==2&&p.relationshipAidUntil>0,"shared cooldown prevents rapid stacked evidence");
        g.Advance(720);
        At(g,p.x+.5f,p.z);p.hunger=80;g.bag.Add(Item.Food);int till=p.relationshipAidUntil;g.Supply(p,Item.Food);
        Need(p.RelationshipLevel==2&&p.relationshipAidUntil==till,"same category once even after cooldown");
        p.thirst=80;g.bag.Add(Item.Water);g.Supply(p,Item.Water);
        Need(p.RelationshipLevel==3&&(p.relationshipEvidence&Resident.BondWater)!=0,"actual later water support");
        g.Advance(720);At(g,p.x+.5f,p.z);p.hp=55;p.bleedRate=1;p.woundSeverity=70;
        while(g.bag.Take(Item.Bandage)){}while(g.locker.Take(Item.Bandage)){}
        Need(g.Supply(p,Item.Bandage)=="Need Bandage"&&p.RelationshipLevel==3,"unpaid medical treatment refused");
        g.bag.Add(Item.Bandage);g.Supply(p,Item.Bandage);
        Need(p.bleedRate==0&&p.hp==95&&g.bag.Count(Item.Bandage)==0&&p.RelationshipLevel==4,"actual meaningful first aid credits once");
        Need(g.MissionSkillPoints==points,"no extra mission currency");
        g.RestoreRelationshipRecords();Need(p.RelationshipLevel==4,"valid record survives sanitizer");
        var other=g.camp.people[1];other.joined=other.seen=true;other.homeId=0;other.level=0;other.x=5;other.z=1;other.hunger=other.thirst=75;
        p.hunger=p.thirst=0;g.locker.Add(Item.Food);g.locker.Add(Item.Water);g.Advance(5);
        Need(other.hunger<40&&other.thirst<40&&other.RelationshipLevel==0,"ordinary automatic consumption no personal credit "+other.hunger+" "+other.thirst+" "+other.RelationshipLevel);
        float plain=RestMorale(false,true),bond=RestMorale(true,true);
        Need(bond>plain+.9f&&bond<plain+1.1f,"actual safe resting companion nearby gains modest comfort");
        Need(Math.Abs(RestMorale(false,false)-RestMorale(true,false))<.01f,"no following/combat/order bonus");
        Console.WriteLine("Personal bond: finite real rescue/arrival, meaningful paid categories, shared cooldown, no repeated/passive gains, safe-rest morale passed");
    }
}
