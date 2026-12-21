using System;
using Greywood;
public static class MarcusWatchChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Marcus watch: "+why);}
    public static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    public static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,0,0);g.Claim();g.Claim();g.camp.nextRaid=99;
        var p=g.WatchMarcus;At(g,p.x,p.z-.9f);Need(g.TalkNear()==p,"actual original Marcus");
        g.Recruit(p,"Talk");int food=g.bag.Count(Item.Food);
        Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Food)==food-1,"actual paid food aid");
        g.Recruit(p,"Follow");Need(p.escort,"actual escort");p.level=0;p.x=g.camp.GateX;p.z=g.camp.GateZ;
        At(g,g.camp.GateX,g.camp.GateZ);for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(p.joined,"actual arrival");At(g,5.2f,-1);p.x=5.5f;p.z=-1;g.Refresh(true);
        Need(g.Assign(p,Duty.Guard).Contains("Guard")&&!g.MarcusWatchActive,"actual guard assignment alone no quest");return g;
    }
    public static void Sight(Expedition g)
    {
        g.enemies.Add(new Infected(9910,11,-1));g.Advance(5);Need(g.camp.watchCount==1&&!g.MarcusWatchActive,"single actual sighting insufficient");
        g.enemies.Add(new Infected(9911,12,1));g.enemies.Add(new Infected(9912,60,60));
        At(g,80,80);g.Advance(5);Need(!g.MarcusWatchActive,"remote scan cannot fabricate local request");
        At(g,5.2f,-1);g.Advance(5);
        Need(g.camp.watchCount==2&&g.MarcusWatchActive&&g.marcusWatchCount==2&&g.enemies.Count==3,"actual Marcus-specific visual watch trigger");
        Need(g.TrackMarcusWatch()&&g.Destination(out float x,out float z)&&x==11&&z==-1,"actual last known coordinate");
        Need(ObjectiveInbox.Build(g).Exists(o=>o.Kind==ObjectiveInboxKind.MarcusWatch&&o.Selection==19&&o.Tracked),"actual inbox");
        Need(!g.MarcusSurveyReady&&g.SurveyMarcusWatch()!="Infected seen in route survey","gate cannot survey without physical approach");
    }
    public static void Run()
    {
        var g=Rescue();Sight(g);At(g,8.2f,-1);
        Need(g.MarcusSurveyReady&&g.SurveyMarcusWatch()=="Infected seen in route survey"&&g.marcusWatchSurveyCount==2,"actual nearby visible infected survey");
        Need(!g.MarcusWatchReady&&g.FileMarcusWatch(true)!="Caution report filed","cannot file away from guard");
        At(g,g.WatchMarcus.x-.4f,g.WatchMarcus.z);int points=g.MissionSkillPoints;
        Need(g.MarcusWatchReady&&g.FileMarcusWatch(false)!="No infected seen report filed","cannot misstate actual observation");
        Need(g.FileMarcusWatch(true)=="Caution report filed"&&g.marcusWatchStatus==Expedition.MarcusWatchCaution&&g.tracking==0,"matching historical cautious report");
        Need(g.FileMarcusWatch(false)=="Watch report already filed"&&g.MissionSkillPoints==points&&g.enemies.Count==3,"one-time no resources or actor changes");
        g=Rescue();Sight(g);At(g,8.2f,-1);Need(g.SurveyMarcusWatch()=="Infected seen in route survey","initial actual local view");
        // Fixture moves the same living infected away; no replacement actors.
        // This checks changed real world state rather than a canned outcome.
        g.enemies[0].x=55;g.enemies[0].z=55;g.enemies[1].x=56;g.enemies[1].z=55;
        At(g,5.2f,-1);Need(g.TrackMarcusSighting()&&g.Destination(out float sx,out float sz)&&sx==11&&sz==-1,"resurvey map returns to historical sighting");
        for(int i=0;i<1800&&g.X<8.15f;i++)g.Step(.7071f,-.7071f,false,false,false,1f/60);
        Need(g.X>=8.15f&&g.MarcusSurveyReady,"actual walking to route vantage after world changed");
        Need(g.SurveyMarcusWatch()=="No infected seen in route survey"&&g.marcusWatchSurveyCount==0&&g.enemies.Count==3,"actual changed sighting resurvey");
        At(g,g.WatchMarcus.x-.4f,g.WatchMarcus.z);
        Need(g.FileMarcusWatch(false)=="No infected seen report filed"&&g.marcusWatchStatus==Expedition.MarcusWatchNoneSeen,"matching no-visible observation, not guaranteed clear");
        Console.WriteLine("Marcus watch: actual paid rescue/guard duty, local independent two-infected scan, physical vantage, caution/no-visible historical branches and no reward passed");
    }
}
