using System;
using Greywood;
public static class TrailGuideChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Trail guide: "+why);}
    public static void Run()
    {
        var g=new Expedition{scares=false};g.enemies.Clear();
        Need(g.Destination(out float storyX,out float storyZ)&&storyX==14,"original story destination");
        for(int i=1;i<=TrailGuide.Count;i++)
        {
            Need(g.TrackGuide(i)&&g.HasGuide,"track every rumor");
            Need(g.Destination(out float x,out float z)&&g.Objective==TrailGuide.Name(i),"guide bearing");
            g.GuideSpot(i,out float sx,out float sz);Need(x==sx&&z==sz,"guide marker matches objective");
            Need(Math.Abs(x)<=County.Edge&&Math.Abs(z)<=County.Edge,"within county");
            g.X=x;g.Z=z;g.Refresh(true);g.Travel(0);
            Need(!g.obstacles.Exists(b=>b.Overlaps(x,z)),"walkable guide approach "+TrailGuide.Name(i));
        }
        g.guideTracking=99;Need(!g.HasGuide,"invalid old guide doesn't override story");
        g.TrackGuide(1);g.marks.Add(new Mark{x=2,z=3,text="Personal note"});g.pin=0;
        Need(g.Destination(out float px,out float pz)&&px==2&&pz==3&&g.Objective=="Personal note","custom pin has priority");
        g.pin=-1;Need(g.HasGuide&&g.Objective==TrailGuide.Name(1),"guide survives pin detour");
        g.ClearGuide();Need(!g.HasGuide&&g.Destination(out float sx2,out float sz2)&&sx2==storyX&&sz2==storyZ,"returns to original story");
        Need(!g.Done&&!g.Kit&&g.ActiveFieldLead==0,"guide never advances story or lead");
        Console.WriteLine("Trail guide: nine reachable rumors, actual bearing, custom pin priority, story restoration and independent progress passed");
    }
}

