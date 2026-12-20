using Greywood;
using System;
using System.Collections.Generic;
using System.Linq;
static class CountyRoutes
{
    // Combine local collision snapshots with all parcel doors closed.
    // Check a continuous route from the open shelter to each outside doorstep.
    static void Doorsteps()
    {
        var g=new Expedition{Open=true};
        const int half=County.Edge*4, size=half*2+1;
        var grid=new byte[size,size];
        foreach(var h in g.parcels)
        {
            g.X=h.x;g.Z=h.z;g.Refresh(true);
            foreach(var b in g.obstacles)
            {
                int l=Math.Max(-half,(int)((b.x-b.w*.5f)*4)-2),r=Math.Min(half,(int)((b.x+b.w*.5f)*4)+2);
                int lo=Math.Max(-half,(int)((b.z-b.d*.5f)*4)-2),hi=Math.Min(half,(int)((b.z+b.d*.5f)*4)+2);
                for(int x=l;x<=r;x++)for(int z=lo;z<=hi;z++)
                    if(b.Overlaps(x*.25f,z*.25f))grid[x+half,z+half]=1;
            }
        }
        var queue=new Queue<(int,int)>();
        void Visit(int x,int z)
        {
            if(x<0 || z<0 || x>=size || z>=size || grid[x,z]!=0)return;
            grid[x,z]=2;queue.Enqueue((x,z));
        }
        Visit(half,half);
        while(queue.Count>0)
        {
            var (x,z)=queue.Dequeue();
            Visit(x-1,z);Visit(x+1,z);Visit(x,z-1);Visit(x,z+1);
        }
        int doors=0;
        foreach(var h in g.parcels)
        {
            if(h.Find(Fixture.Door)==null) continue;
            doors++;
            if(grid[(int)Math.Round(h.x*4)+half,(int)Math.Round((h.z-h.d-1)*4)+half]!=2)
                throw new Exception("No route to "+h.name);
        }
        Console.WriteLine("Shelter to outer doorsteps "+doors+"/"+doors);
    }
    static void Revisit()
    {
        var g=new Expedition{scares=false};
        var watch=System.Diagnostics.Stopwatch.StartNew();
        int count=0;
        int houses=0;
        for(int pass=0;pass<20;pass++)
        foreach(var h in g.parcels)
        {
            var d=h.Find(Fixture.Door);
            if(d==null) continue;
            houses++;
            g.X=d.X;g.Z=d.Z-1;g.Travel(.25f);
            if(d.state.open)throw new Exception("Door state lost");
            g.Act(d,"Open");
            if(!d.state.open)throw new Exception("Open failed");
            g.Act(d,"Close");count++;
        }
        watch.Stop();
        if(g.enemies.Count!=56 || g.explored.Count!=9 || g.changes.Count!=houses/20 || !g.RestoreCounty())
            throw new Exception("Repeated visit changed population or duplicated objects");
        Console.WriteLine($"{count} doorstep visits with open/close in {watch.Elapsed.TotalMilliseconds:F2} ms, {g.enemies.Count} infected, {g.changes.Count} deltas");
        var house=g.parcels.First(h=>h.Find(Fixture.FoodTin)!=null);
        var tin=house.Find(Fixture.FoodTin);var table=house.Find(Fixture.Table);
        g.X=tin.X+1;g.Z=tin.Z;g.Travel(.1f);
        g.Act(table,"Dismantle");
        if(table.state.removed)throw new Exception("Removed table under lunch");
        g.Act(tin,"Open");g.Act(tin,"Search");g.Travel(2);g.Act(tin,"Take");g.Act(table,"Dismantle");
        if(!tin.state.removed || !table.state.removed || g.bag.Count(Item.Ration)!=1)throw new Exception("Lunch pickup failed");
    }
    public static void Verify()
    {
        var g=new Expedition();
        Doorsteps();Revisit();
        var pair=new Pack();
        pair.Insert(Item.Hammer,9);pair.Insert(Item.Hammer,81);
        pair.Move(0,1,false);
        if(pair.wear[0]!=81 || pair.wear[1]!=9 || pair.Count(Item.Hammer)!=2)throw new Exception("Tool wear duplicated");
        Console.WriteLine("Two identical tools retained separate wear");
        int total=0,miss=0,upper=0,floors=0;
        foreach(var h in g.parcels.Concat(g.parcels.Where(p=>p.above!=null).Select(p=>p.above)))
        {
            var landing=h.Find(Fixture.Stairs);
            g.level=h.Level;
            g.X=h.below==null?h.x:landing.X;g.Z=h.below==null?h.z-h.d-1:landing.Z;g.Refresh(true);
            if(h.below!=null){upper+=h.items.Count;floors++;}
            var door=h.Find(Fixture.Door);
            if(door!=null) g.Act(door,"Open");
            foreach(var o in h.items)if(o.kind==Fixture.InnerDoor)o.state.open=true;
            g.Refresh(true);
            var possible=new HashSet<int>();
            var seen=new HashSet<(int,int)>();
            var queue=new Queue<(int,int)>();
            queue.Enqueue((0,0));
            while(queue.Count>0)
            {
                var (a,b)=queue.Dequeue();
                if(!seen.Add((a,b)))continue;
                float x=g.X+a*.25f,z=g.Z+b*.25f;
                if(x<h.x-h.w||x>h.x+h.w||z<h.z-h.d-1.01f||z>h.z+h.d||g.obstacles.Any(o=>o.Overlaps(x,z)))continue;
                if(h.Contains(x,z))
                    foreach(var o in h.items)
                        if(Expedition.Distance(x,z,o.X,o.Z)<1.92f && !h.walls.Any(w=>Enumerable.Range(1,8).Any(k=>Math.Abs(x+(o.X-x)*k/10-w.x)<w.w/2 && Math.Abs(z+(o.Z-z)*k/10-w.z)<w.d/2)))
                            possible.Add(o.id);
                queue.Enqueue((a+1,b));queue.Enqueue((a-1,b));queue.Enqueue((a,b+1));queue.Enqueue((a,b-1));
            }
            total+=h.items.Count;
            foreach(var o in h.items) if(!possible.Contains(o.id)){Console.WriteLine(h.name+" unreachable "+o.kind+" "+o.id);miss++;}
        }
        Console.WriteLine("County interior interaction approaches "+(total-miss)+"/"+total);
        Console.WriteLine($"{g.parcels.Count} parcels, {floors} upper floors, {upper} upstairs objects");
        if(miss!=0)throw new Exception("Unreachable objects");
    }
}
