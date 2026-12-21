using System;
using Greywood;
public static class ReadingCornerChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Reading corner: "+why);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};
        g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.Refresh(true);return g;
    }
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.65f);g.Act(o,action);}
    static void SchoolAccess(Expedition g)
    {
        var school=g.ByKey(Parcel.School);var gate=school.above.items.Find(o=>o.label=="Class 2B barricade");
        Use(g,school.items.Find(o=>o.label==Parcel.ClassFile),"Inspect");Need(g.classKey,"actual school key");
        Use(g,gate,"Release");Need(!gate.Solid,"actual classroom lock");
    }
    static Expedition Rescue()
    {
        var g=Start();SchoolAccess(g);var p=g.ReadingMaya;
        At(g,p.level,p.x,p.z-.35f);Need(g.TalkNear()==p,"actual Maya location");
        g.Recruit(p,"Talk");int water=g.bag.Count(Item.Water);
        Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Water)==water-1,"actual initial paid rescue");
        Need(!g.ReadingCornerActive,"not revealed before escort completion");
        g.Recruit(p,"Follow");Need(p.escort,"actual escort accepted");
        var home=g.Base(p.homeId);
        // Final arrival fixture follows the actual campus route test; the
        // physical join state is earned by real Steps, not set directly.
        p.level=0;p.x=home.GateX;p.z=home.GateZ;At(g,0,home.GateX,home.GateZ);
        for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(p.joined&&!p.escort,"actual arrival registered");At(g,0,p.x+.7f,p.z);
        Need(g.ReadingCornerActive&&!g.ReadingCornerReady,"safe local request after real rescue");
        return g;
    }
    static Fitting Shelf(Expedition g)=>g.ByKey(Parcel.School).items.Find(o=>o.label=="Library");
    static void Recover(Expedition g)
    {
        var p=g.ReadingMaya;g.bag.Add(Item.Journal);Need(g.GiveReadingCornerBook()=="Recover a book from the Willow library first","unrelated generic book cannot bypass school evidence");
        g.bag.Take(Item.Journal);
        Need(g.TrackReadingCorner()&&g.Destination(out float x,out float z)&&g.ByKey(Parcel.School).items.Exists(o=>o.label=="Library"&&o.X==x&&o.Z==z),"map points at a real library shelf");
        var shelf=Shelf(g);Use(g,shelf,"Open");Use(g,shelf,"Search");g.Travel(4);
        g.bag.limit=g.bag.Load;Use(g,shelf,"Take");Need(shelf.state.stock==2&&g.ReadingRecoveredBooks==0,"full pack cannot create book evidence");
        g.bag.limit=24;Use(g,shelf,"Take");
        Need(shelf.state.stock==1&&g.ReadingRecoveredBooks==1&&g.bag.Count(Item.Journal)==1&&g.ReadingCornerReady,"actual finite library book");
        Need(g.Destination(out x,out z)&&x==p.x&&z==p.z,"map now follows actual resident");
    }
    public static void Run()
    {
        var g=Rescue();var p=g.ReadingMaya;
        Need(g.entries.FindAll(e=>e.EndsWith("Maya asks for a library book")).Count==1,"one local alert");
        var entry=ObjectiveInbox.Build(g).Find(r=>r.Kind==ObjectiveInboxKind.Reading);Need(entry.Selection==12,"real inbox row");
        Recover(g);Need(g.GiveReadingCornerBook()=="Meet Maya safely at her settlement"&&g.bag.Count(Item.Journal)==1,"remote gifting refused");
        At(g,0,p.x+.7f,p.z);p.team=true;
        Need(g.GiveReadingCornerBook()=="Meet Maya safely at her settlement","expedition member must be settled");
        Need(g.Destination(out float x,out float z)&&x==g.camp.GateX&&z==g.camp.GateZ,"wait map points at actual home gate");
        p.team=false;g.enemies.Add(new Infected(9920,p.x,p.z+.6f));
        Need(g.GiveReadingCornerBook()=="Meet Maya safely at her settlement"&&g.bag.Count(Item.Journal)==1,"danger blocks gift");g.enemies.Clear();
        int slot=Array.IndexOf(g.bag.ids,(int)Item.Journal);g.Drop(slot);
        Need(g.GiveReadingCornerBook()=="Need a book in your pack","no invented delivery");
        var dropped=g.drops.Find(o=>o.state.item==(int)Item.Journal);Need(dropped!=null,"actual dropped book");
        g.Act(dropped,"Pick up");int points=g.MissionSkillPoints,bond=p.RelationshipLevel,entries=g.entries.Count;float morale=p.morale;
        Need(g.GiveReadingCornerBook()=="Book shared with Maya"&&g.readingCornerStatus==Expedition.ReadingGifted&&g.readingCornerBase==0,"actual one-time local gift");
        Need(g.bag.Count(Item.Journal)==0&&Shelf(g).state.stock==1&&p.morale==Math.Min(100,morale+3)&&p.RelationshipLevel==bond&&g.MissionSkillPoints==points,"actual finite gift and modest morale only");
        Need(g.GiveReadingCornerBook()=="Maya already received her book"&&g.entries.Count==entries+2&&!g.ReadingCornerActive&&g.tracking==0,"no duplicate report or reward");
        Need(g.RestoreCounty()&&g.readingCornerStatus==Expedition.ReadingGifted,"restore keeps actual one-time gift");

        g=Rescue();p=g.ReadingMaya;Recover(g);p.hp=5;p.bleedRate=3;p.woundSeverity=90;
        g.Advance(40);Need(p.hp==0&&g.readingCornerStatus==Expedition.ReadingLost&&!g.ReadingCornerActive&&g.bag.Count(Item.Journal)==1,"actual untreated death before gift leaves book untouched, closes report");

        g=Rescue();Recover(g);p=g.ReadingMaya;
        // Simulate an older save with genuine school recovery but no new request data.
        g.readingCornerStatus=0;g.readingCornerBase=-1;g.tracking=0;
        Need(g.RestoreCounty()&&!g.ReadingCornerActive&&g.ReadingRecoveredBooks==1,"actual prior source depletion survives old state");
        g.Progress();Need(!g.ReadingCornerActive,"even radio does not reveal remote narrative request");
        At(g,0,p.x+.7f,p.z);Need(g.ReadingCornerReady,"actual local legacy rescue and prior recovery count");
        Console.WriteLine("Reading corner: genuine school rescue/local request, actual finite library source, exact map, unsafe/remote/no book guards, one gift and real loss passed");
    }
}
