using System;
using Greywood;
public static class IrisAuditChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Iris audit: "+why);}
    public static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    public static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.7f);g.Act(o,action);g.Progress();}
    static void Search(Expedition g,Fitting o)
    {
        if(!o.state.open)Use(g,o,"Open");
        if(!o.state.searched){Use(g,o,"Search");g.Travel(4);}
        Need(o.state.searched,"actual completed cache search");
    }
    public static Expedition Rescue(bool previousScrap=false,bool exhausted=false)
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var mall=g.ByKey(Parcel.Mall);var upper=mall.above;var console=upper.items.Find(o=>o.label==Parcel.Shutter);
        Use(g,upper.Find(Fixture.Panel),"Switch on");Use(g,upper.Find(Fixture.InnerDoor),"Open");Use(g,console,"Inspect");
        Need(g.shutterOverride&&!g.IrisAuditActive,"actual powered reset no premature mission");
        var gate=mall.items.Find(o=>o.label=="Outfitters shutter");Use(g,gate,"Release");
        Need(!gate.state.locked&&gate.state.open,"actual original outlet shutter");
        if(previousScrap)
        {
            var old=upper.items.Find(o=>o.label=="Service cage");Search(g,old);
            for(int i=0;i<4;i++)Use(g,old,"Take");
            Need(old.state.stock==0&&g.bag.Count(Item.Parts)==4,"actual prior finite depletion");
            if(exhausted)foreach(var box in upper.items.FindAll(v=>v.label=="Receiving"))
            {
                Search(g,box);while(box.state.stock>0){int before=box.state.stock;Use(g,box,"Take");Need(box.state.stock<before,"actual prior cloth depletion");}
            }

        }
        At(g,0,mall.x,mall.z);g.Establish();var home=g.Current;home.nextRaid=99;Need(home.id==Parcel.Mall&&home.claimed,"actual mall outpost");
        var p=g.AuditIris;At(g,p.level,p.x,p.z-.8f);Need(g.TalkNear()==p,"actual Iris rescue");
        g.Recruit(p,"Talk");int food=g.bag.Count(Item.Food);
        Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Food)==food-1&&!g.IrisAuditActive,"paid food help no mission yet");
        g.Recruit(p,"Follow");Need(p.escort,"actual escort");
        p.level=0;p.x=home.GateX;p.z=home.GateZ;At(g,0,home.GateX,home.GateZ);
        for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(p.joined,"actual arrival");At(g,0,p.x+.7f,p.z);
        if(exhausted){Need(!g.IrisAuditActive&&g.irisAuditStatus==0,"no event from entirely exhausted original stock");return g;}
        Need(g.IrisAuditActive&&g.TrackIrisAudit()&&g.IrisAuditCache.loot==(previousScrap?Item.Cloth:Item.Parts)&&g.irisAuditStartStock==(previousScrap?2:4),"safe local request and actual available source");
        Need(g.Destination(out float x,out float z)&&x==mall.Find(Fixture.Stairs).X&&z==mall.Find(Fixture.Stairs).Z,"actual upstairs stairs marker");
        Need(ObjectiveInbox.Build(g).Exists(o=>o.Kind==ObjectiveInboxKind.IrisAudit&&o.Selection==18&&o.Tracked),"actual inbox");
        return g;
    }
    public static void Observe(Expedition g)
    {
        var o=g.IrisAuditCache;Use(g,o,"Inspect");Need(!g.irisAuditObserved,"no pretend searched stock");
        Search(g,o);Need(g.irisAuditObserved||o.state.searched,"actual search");
        Use(g,o,"Inspect");Need(g.irisAuditObserved,"actual local inventory observation");
    }
    public static void Run()
    {
        var g=Rescue();Observe(g);var cache=g.IrisAuditCache;
        int parts=g.bag.Count(Item.Parts),points=g.MissionSkillPoints,limit=g.bag.limit;g.bag.limit=g.bag.Load;
        Use(g,cache,"Take");Need(g.irisAuditTaken==0&&cache.state.stock==4,"full pack no pickup credit");g.bag.limit=limit;
        Use(g,cache,"Take");Need(g.irisAuditTaken==1&&cache.state.stock==3&&g.bag.Count(Item.Parts)==parts+1,"actual one scrap pickup");
        var upper=g.ByKey(Parcel.Mall).above;var console=upper.items.Find(o=>o.label==Parcel.Shutter);
        Use(g,console,"Inspect");Need(!g.IrisAuditCanFile(true)&&!g.IrisAuditCanFile(false),"open residual stock not filed");
        Use(g,cache,"Close");Use(g,console,"Inspect");Need(g.IrisAuditCanFile(true)&&!g.IrisAuditCanFile(false),"actual closed reserve");
        Need(g.FileIrisAudit(true)=="Mall audit filed"&&g.irisAuditStatus==Expedition.IrisAuditReserved&&g.IrisAuditRemaining==3&&g.tracking==0,"finite reserve filed");
        Need(g.FileIrisAudit(false)=="Mall audit already filed"&&g.MissionSkillPoints==points&&cache.state.stock==3,"no duplicate or stock reward");
        Use(g,cache,"Open");for(int i=0;i<3;i++)Use(g,cache,"Take");
        Need(cache.state.stock==0&&g.IrisAuditRemaining==3&&g.irisAuditTaken==1&&g.bag.Count(Item.Parts)==parts+4,"reserve is historical, ordinary later loot not locked or credited twice");

        g=Rescue(true);Observe(g);cache=g.IrisAuditCache;int cloth=g.bag.Count(Item.Cloth);
        for(int i=0;i<2;i++)Use(g,cache,"Take");
        Need(cache.state.stock==0&&g.irisAuditTaken==2&&g.bag.Count(Item.Cloth)==cloth+2,"two actual finite alternate cloth pickups");
        upper=g.ByKey(Parcel.Mall).above;console=upper.items.Find(o=>o.label==Parcel.Shutter);
        Use(g,upper.Find(Fixture.Panel),"Switch off");Use(g,console,"Inspect");Need(!g.IrisAuditCanFile(false),"unpowered console blocks filing");
        Use(g,upper.Find(Fixture.Panel),"Switch on");Use(g,console,"Inspect");
        Need(g.IrisAuditCanFile(false)&&g.FileIrisAudit(false)=="Mall audit filed"&&g.irisAuditStatus==Expedition.IrisAuditRecovered&&g.IrisAuditRemaining==0,"actual empty cache alternate report");
        Rescue(true,true);
        Console.WriteLine("Iris audit: actual paid mall rescue, local finite selected cache, full pack rejection, partial reserve and alternate recovery, powered console and no duplicate passed");
    }
}
