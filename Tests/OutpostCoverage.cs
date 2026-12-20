using Greywood;
using System;

public static class OutpostCoverage
{
    public static void Run()
    {
        var g=new Expedition{scares=false};
        g.fires[1].charred=true;g.enemies.Clear();g.Claim();g.Claim();
        int visited=0,viable=0;
        foreach(var h in g.parcels)
        {
            if(h.id==88 || h.Find(Fixture.Door)==null)continue;
            g.outposts.Clear();g.selectedCamp=0;
            g.X=h.x;g.Z=h.z;g.Refresh(true);
            g.Establish();
            if(g.Current.id!=h.id)throw new Exception("Claim failed at "+h.name);
            visited++;
            g.Stores.Add(Item.Wood,2);
            bool available=false;
            for(int ring=6;ring<=12 && !available;ring+=2)
                for(int i=0;i<16 && !available;i++)
                {
                    float a=(float)(i*Math.PI/8);
                    var s=new Installation{placed=true,worldX=h.x+ring*(float)Math.Cos(a),worldZ=h.z+ring*(float)Math.Sin(a)};
                    available=g.CheckSite(s)=="";
                }
            if(available)viable++;
            else Console.WriteLine("No clear sample at "+h.name);
        }
        Console.WriteLine($"Ground-floor claims with a reachable outdoor build location {viable}/{visited}");
        if(viable!=visited || visited==0)throw new Exception("Outpost access");
        g.outposts.Clear();g.selectedCamp=0;
        for(int id=81;id<=85;id++)
        {
            var h=g.parcels.Find(a=>a.id==id);
            g.X=h.x;g.Z=h.z;g.Refresh(true);
            g.Establish();
        }
        if(g.outposts.Count!=4 || g.Base(85)!=null || !g.RestoreCounty())throw new Exception("Outpost capacity");
        g.outposts[3].id=g.outposts[0].id;
        if(g.RestoreCounty())throw new Exception("Duplicate property accepted");
    }
}
