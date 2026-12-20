using System;
using Greywood;

public static class ReedwaterChecks
{
    static void Need(bool ok,string message){if(!ok)throw new Exception("Reedwater: "+message);}
    static Expedition RunAt(float x,float z)
    {
        var g=new Expedition{scares=false,silence=999,minutes=710};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        Stand(g,x,z);return g;
    }
    static void Stand(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
    static void WalkTo(Expedition g,float x,float z)
    {
        for(int k=0;k<1800;k++)
        {
            float dx=x-g.X,dz=z-g.Z,mag=g.Range(x,z);
            if(mag<.18f){g.Plant();return;}
            g.Step((dx+dz)*.7071f/mag,(dz-dx)*.7071f/mag,false,false,false,1f/60);
        }
        throw new Exception($"Reedwater path stalled at {g.X}, {g.Z} toward {x}, {z}");
    }
    public static void Run() => Verify();
    public static void Verify()
    {
        var g=RunAt(-95.8f,71.6f);
        foreach(var p in Reedwater.Trails[0])WalkTo(g,p.x,p.z);
        Need(g.visited.Contains(Reedwater.ForestVisit)&&g.visited.Contains(Reedwater.PondVisit),"forest/pond discovery");
        WalkTo(g,Reedwater.X+3.45f,Reedwater.Z);
        Need(Reedwater.Pier(g.X,g.Z)&&!g.ShoreWading,"walkable dry boardwalk");
        Need(g.Clear(Reedwater.X-2,Reedwater.Z,Reedwater.X+2,Reedwater.Z),"can see entirely across open water");
        Need(!g.Clear(Reedwater.X-2,Reedwater.Z,Reedwater.X+2,Reedwater.Z,movement:true),"cannot path through the deep pool");
        for(int k=0;k<120;k++)g.Step(-.7071f,.7071f,false,false,false,1f/60);
        Need(g.X>Reedwater.X+2.2f,"deep pool stops movement off the end of the dock");
        Stand(g,Reedwater.X,Reedwater.Z-8.5f);
        int splash=0;g.Sound=(name,x,z)=>{if(name=="splash")splash++;};
        for(int k=0;k<155;k++)g.Step(.7071f,.7071f,false,false,false,1f/60);
        Need(g.ShoreWading&&splash>0&&Reedwater.Shore(g.X,g.Z)>Reedwater.DeepEdge,"wading and splash at the shallow fringe");
        Need(Reedwater.Trees.Length>=65,"consistent woodland density");
        var tree=Reedwater.Trees[0];
        Stand(g,tree.x+1,tree.z);
        Need(g.obstacles.Exists(b=>b.x==tree.x&&b.z==tree.z&&!b.movementOnly),"tree trunk has a collision footprint");
        Stand(g,-120.8f,66f);
        foreach(var p in Reedwater.Trails[1])WalkTo(g,p.x,p.z);
        var cabin=g.ByKey(Reedwater.Cabin);
        var door=cabin.Find(Fixture.Door);g.Act(door,"Open");
        Need(!door.Solid,"cabin threshold reached and opened");
        WalkTo(g,Reedwater.CabinX,Reedwater.CabinZ-4.55f);
        Need(g.inside==cabin&&cabin.items.Exists(o=>o.label=="Ranger emergency cache"&&o.state.stock==4),"ranger cache access");
        g.scares=true;
        Stand(g,Reedwater.PierEnd+.8f,Reedwater.Z);
        var n=g.enemies.FindAll(e=>e.id>=16031&&e.id<=16035);
        Need(n.Count==5&&g.surveyed.Contains(Reedwater.Encounter),"one-time five-infected wilderness encounter");
        g.Travel(0);Need(g.enemies.FindAll(e=>e.id>=16031&&e.id<=16035).Count==5,"no respawn on repeat");
        Console.WriteLine("Reedwater trail, cabin, open sightline, deep collision, shallow splash and authored encounters passed");
    }
}

