using System;
using Greywood;
public static class PrisonReviewChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Prison review: "+why);}
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    public static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.7f);g.Act(o,action);}
    public static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var prison=g.ByKey(Parcel.Prison);var upper=prison.above;
        var pass=prison.items.Find(o=>o.label==Parcel.GuardCard);
        Use(g,pass,"Inspect");Need(g.guardPass,"actual access card");
        Use(g,prison.Find(Fixture.Panel),"Switch on");
        Use(g,prison.Find(Fixture.Computer),"Inspect");Need(g.lockdownOverride,"actual surveillance console");
        var gate=upper.items.Find(o=>o.kind==Fixture.InnerDoor&&o.X<upper.x);
        Use(g,gate,"Release");Need(!gate.state.locked&&gate.state.open,"actual rescue gate");
        At(g,0,prison.x,prison.z);g.Establish();var home=g.Current;home.nextRaid=99;
        Need(home.id==Parcel.Prison&&home.claimed,"actual prison outpost");
        var p=g.PrisonOwen;At(g,p.level,p.x,p.z-.35f);Need(g.TalkNear()==p,"actual Owen");
        g.Recruit(p,"Talk");int stock=g.bag.Count(Item.Bandage);
        Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Bandage)==stock-1&&!g.PrisonReviewActive,"paid rescue no premature mission");
        g.Recruit(p,"Follow");Need(p.escort&&p.homeId==home.id,"actual escort");
        p.level=0;p.x=home.GateX;p.z=home.GateZ;At(g,0,home.GateX,home.GateZ);
        for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(p.joined,"real settlement arrival");At(g,0,p.x+.7f,p.z);
        Need(g.PrisonReviewActive&&g.TrackPrisonReview()&&g.Destination(out float x,out float z)&&x==prison.Find(Fixture.Stairs).X&&z==prison.Find(Fixture.Stairs).Z,"actual local reveal and map staircase");
        Need(ObjectiveInbox.Build(g).Exists(o=>o.Kind==ObjectiveInboxKind.PrisonReview&&o.Tracked&&o.Selection==15),"actual inbox");
        return g;
    }
    public static void CheckCells(Expedition g)
    {
        var h=g.ByKey(Parcel.Prison).above;
        var a=h.items.Find(o=>o.kind==Fixture.Bed&&o.X<h.x);var b=h.items.Find(o=>o.kind==Fixture.Bed&&o.X>h.x);
        var gate=h.items.Find(o=>o.kind==Fixture.InnerDoor&&o.X>h.x);
        var camera=h.items.Find(o=>o.label=="Camera feed");
        Use(g,camera,"Inspect");Need(g.prisonReviewChecks==0,"no premature camera credit");
        Use(g,b,"Inspect");Need(g.prisonReviewChecks==0,"locked cell not credited");
        var e=new Infected(99991,a.X-.5f,a.Z-.9f){level=h.Level};g.enemies.Add(e);
        Use(g,a,"Inspect");Need(g.prisonReviewChecks==0,"actual live infected blocks inspection");
        e.hp=0;Use(g,a,"Inspect");Need(g.prisonReviewChecks==1,"real first bunk checked");
        Use(g,gate,"Release");Need(!gate.state.locked&&gate.state.open,"real second gate released");
        Use(g,b,"Inspect");Need(g.prisonReviewChecks==3,"real second bunk checked");
        Use(g,camera,"Inspect");Need(g.prisonReviewChecks==3,"unpowered camera rejected");
        Use(g,h.Find(Fixture.Panel),"Switch on");Use(g,camera,"Inspect");
        Need(g.prisonReviewChecks==7&&g.PrisonReviewCanFile(true)&&!g.PrisonReviewCanFile(false),"actual powered camera with open gate choice");
    }
    public static void Run()
    {
        var g=Rescue();CheckCells(g);int points=g.MissionSkillPoints,food=g.bag.Count(Item.Food);
        var cell=g.ByKey(Parcel.Prison).above;var bed=cell.items.Find(o=>o.kind==Fixture.Bed&&o.X<cell.x);
        var visitor=g.camp.people[1];float oldX=visitor.x,oldZ=visitor.z;int oldLevel=visitor.level;
        visitor.x=bed.X;visitor.z=bed.Z;visitor.level=cell.Level;
        Need(!g.PrisonReviewCanFile(true),"actual living resident blocks empty-cell declaration");
        visitor.x=oldX;visitor.z=oldZ;visitor.level=oldLevel;
        Need(g.FilePrisonReview(false)!="Prison review filed","cannot claim closed gates while open");
        Need(g.FilePrisonReview(true)=="Prison review filed"&&g.prisonReviewStatus==Expedition.PrisonReviewExit&&g.tracking==0,"real open escape choice");
        Need(g.FilePrisonReview(false)=="Prison review already filed"&&g.MissionSkillPoints==points&&g.bag.Count(Item.Food)==food,"one-time no rewards");
        g=Rescue();CheckCells(g);var h=g.ByKey(Parcel.Prison).above;
        foreach(var f in h.items.FindAll(o=>o.kind==Fixture.InnerDoor))Use(g,f,"Close");
        Use(g,h.items.Find(o=>o.label=="Camera feed"),"Inspect");Need(g.PrisonReviewCanFile(false),"both actual gates closed");
        Need(g.FilePrisonReview(false)=="Prison review filed"&&g.prisonReviewStatus==Expedition.PrisonReviewClosed&&h.items.FindAll(o=>o.kind==Fixture.InnerDoor).TrueForAll(o=>!o.state.locked&&!o.state.open),"closed but unlocked physical choice");
        Console.WriteLine("Owen prison review: paid physical rescue, two real cleared bunks, powered camera and both actual gate choices passed");
    }
}
