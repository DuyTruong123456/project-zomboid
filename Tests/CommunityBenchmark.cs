using Greywood;
using System;
using System.Diagnostics;

public static class CommunityBenchmark
{
    public static void Run()
    {
        var game=new Expedition{scares=false};game.enemies.Clear();game.Claim();game.Claim();
        game.Step(0,0,false,false,false,0);
        var camp=game.camp;
        for(int i=0;i<4;i++)
        {
            var v=camp.people[i];v.joined=true;v.x=-5;v.z=i-2;
            v.job=new[]{Duty.Farmer,Duty.Guard,Duty.Mechanic,Duty.Water}[i];
        }
        for(int i=0;i<13;i++)camp.sites.Add(new Installation{kind=(Facility)i,bay=i==9?0:i==0?9:i});
        camp.seeds=4;camp.water=4;game.Refresh(true);
        for(int i=0;i<120;i++)game.Step(0,0,false,false,false,1f/60);
        var clock=Stopwatch.StartNew();
        for(int i=0;i<3600;i++)game.Step(0,0,false,false,false,1f/60);
        clock.Stop();
        Console.WriteLine("Four residents, thirteen facilities, zero infected, 3600 simulation frames: "+clock.Elapsed.TotalMilliseconds.ToString("0.00")+" ms");
        game.X=90;game.Z=90;game.Refresh(true);
        clock.Restart();game.Advance(720);clock.Stop();
        Console.WriteLine("Twelve away hours in "+clock.Elapsed.TotalMilliseconds.ToString("0.00")+" ms");
        if(!camp.Valid() || camp.Population!=4 || camp.At(9).growth<=0)throw new Exception("Background settlement failed");
    }
}
