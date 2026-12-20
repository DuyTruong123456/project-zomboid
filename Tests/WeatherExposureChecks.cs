using System;
using Greywood;
public static class WeatherExposureChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Weather travel: "+msg);}
    static Expedition At(float x,float z,int day=1,float minutes=450)
    {
        var g=new Expedition{X=x,Z=z,day=day,minutes=minutes,scares=false};
        for(int i=0;i<9;i++)g.explored.Add(i);
        g.enemies.Clear();g.Refresh(true);g.Travel(0);return g;
    }
    public static void Run()
    {
        var bare=At(-90,49);
        var coated=At(-90,49);coated.gear[1]=(int)Item.Coat+1;
        Need(bare.Raining && !bare.RainCover,"outdoors in morning rain");
        bare.Advance(108);coated.Advance(108);
        Need(bare.wetness>65 && bare.chill>34 && bare.WeatherRecovery<.93f && bare.health==100,
            "cold rain soaks and affects stamina without direct damage "+bare.wetness+" "+bare.chill+" "+bare.WeatherRecovery+" "+bare.health);
        Need(coated.wetness<bare.wetness*.5f && coated.chill<bare.chill*.6f,"coat changes the exposure");
        var lodge=coated.ByKey(Rainbreak.Lodge);
        var under=At(lodge.x,lodge.z-lodge.d-1);
        under.wetness=65;under.chill=65;
        under.Advance(30);
        Need(under.RainCover && under.wetness<55 && under.chill<58,"real tarp dries and protects in rain");
        var bridge=At(Reedwater.PierStart+.55f,Reedwater.Z,2,760);
        var water=At(Reedwater.X+8.7f,Reedwater.Z+1.64f,2,760);
        Need(!bridge.Raining && !bridge.ShoreWading && water.ShoreWading,"boardwalk and water terrain differ");
        bridge.Advance(20);water.Advance(20);
        Need(bridge.wetness==0 && water.wetness>20,"water can soak without rain, boardwalk doesn't");
        var g=At(0,0);
        var stove=new Installation{bay=1,kind=Facility.Hearth};g.camp.sites.Add(stove);
        g.camp.claimed=true;g.wetness=87;g.chill=74;
        Need(g.DryAtHearth(stove).StartsWith("Need") && g.wetness==87,"no plank means no paid drying");
        g.locker.Add(Item.Wood,1);
        Need(g.DryAtHearth(stove)=="Dried and warmed up" && g.wetness<31 && g.chill<21 &&
            g.locker.Count(Item.Wood)==0 && Math.Abs(g.minutes-465)<.03f,"drying consumes one plank and time");
        g.wetness=67;g.chill=63;stove.processing=28;
        Need(g.DryAtHearth(stove)=="Dried and warmed up" && g.wetness<18,"already processing allows using existing heat");
        Console.WriteLine("Weather travel: coat, tarp, boardwalk, wet feet and stove tradeoffs passed");
    }
}
