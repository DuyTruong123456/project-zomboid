using System;
using Greywood;
public static class RaidRecoveryChecks
{
    static void Need(bool v,string m){if(!v)throw new Exception("Raid recovery: "+m);}
    public static Expedition Setup(bool radio=true)
    {
        var g=new Expedition{scares=true,silence=999,day=2,minutes=750,X=80,Z=80,transmitted=radio};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.heat=35;g.camp.nextRaid=2;
        g.camp.sites.Add(new Installation{kind=Facility.Fence,bay=0});
        g.enemies.Add(new Infected(1001,5,15));g.enemies.Add(new Infected(1002,6,-15));
        g.Refresh(true);return g;
    }
    public static void ActualWave(Expedition g)
    {
        var f=g.camp.At(0);g.Advance(5);Need(g.camp.physicalRaid,"real wave starts");
        for(int i=0;i<45&&!f.raidRecoveryPending;i++)g.Advance(5);
        Need(f.raidRecoveryPending&&f.hp<=60&&g.camp.physicalRaid,"actual raiders damage palisade, not false wear");
        Need(!g.RaidRecoveryActive,"still fighting");
        foreach(var e in g.enemies)e.hp=0;
        g.Advance(5);g.Progress();Need(!g.camp.physicalRaid,"wave cleared");
    }
    public static void Run()
    {
        var g=Setup(false);var fence=g.camp.At(0);
        g.Progress();Need(!g.RaidRecoveryActive,"undamaged scene not a mission");
        ActualWave(g);Need(!g.RaidRecoveryActive,"no remote knowledge without radio");
        g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);g.Progress();
        Need(g.RaidRecoveryActive&&g.RaidRecoveryFence==fence,"local reveal");
        Need(g.TrackRaidRecovery()&&g.Destination(out float x,out float z)&&x==fence.X&&z==fence.Z,"actual map target");
        g.Progress();Need(g.entries.FindAll(e=>e.EndsWith("Raid recovery needed • Greywood")).Count==1,"no duplicate dispatch");
        g.X=g.CameraX=80;g.Z=g.CameraZ=80;g.Refresh(true);
        Need(g.Construct(fence,"Repair")=="Return to a safe camp","no remote player repair");
        g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        while(g.bag.Take(Item.Parts)){} while(g.locker.Take(Item.Parts)){}
        Need(g.Construct(fence,"Repair")=="Need scrap","no free repair");
        g.locker.Add(Item.Parts);int points=g.MissionSkillPoints;
        Need(g.Construct(fence,"Repair")=="Repaired","real finite repair");g.Progress();
        Need(fence.hp==fence.MaxHealth&&g.locker.Count(Item.Parts)==0&&!g.RaidRecoveryActive&&g.raidRecoveryCompleted==1&&g.tracking==0,"completed actual repair with exact scrap");
        g.Progress();Need(g.raidRecoveryCompleted==1&&g.MissionSkillPoints==points,"no duplicate reward or skill farm");
        g=Setup();ActualWave(g);fence=g.camp.At(0);
        Need(g.RaidRecoveryActive,"radio reveal");
        var p=g.camp.people[3];p.joined=p.seen=true;p.homeId=0;p.level=0;p.x=fence.X;p.z=fence.Z;p.hunger=p.thirst=0;p.job=Duty.Builder;
        g.locker.Add(Item.Parts,3);g.Advance(30);g.Progress();
        Need(!g.RaidRecoveryActive&&g.raidRecoveryCompleted==1&&fence.hp==fence.MaxHealth&&g.locker.Count(Item.Parts)<3,"real builder uses finite local scrap");
        g=Setup();g.enemies.Clear();g.camp.At(0).hp=30;g.Advance(120);g.Progress();
        Need(!g.RaidRecoveryActive&&!g.camp.At(0).raidRecoveryPending,"ordinary damage and no actors cannot forge raid event");
        Console.WriteLine("Raid recovery passed real wave, local/radio reveal, physical map, finite player/builder repair, no false wear or duplicate reward");
    }
}
