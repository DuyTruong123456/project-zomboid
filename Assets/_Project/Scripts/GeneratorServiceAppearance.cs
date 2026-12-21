using System;
namespace Greywood
{
    public enum GeneratorServiceLook { Absent, Broken, Off, Running, LowFuel }
    public readonly struct GeneratorExhaustSample
    {
        public readonly float X,Y,Z,Radius,Opacity;
        public GeneratorExhaustSample(float x,float y,float z,float radius,float opacity)
        {X=x;Y=y;Z=z;Radius=radius;Opacity=opacity;}
    }
    public static class GeneratorServiceAppearance
    {
        public const int FullWisps=4,EconomyWisps=2;
        public static int WispCount(bool economy)=>economy?EconomyWisps:FullWisps;
        public static GeneratorServiceLook FixtureLook(Fitting fitting)
        {
            if(fitting==null||fitting.kind!=Fixture.Generator||fitting.state.removed)return GeneratorServiceLook.Absent;
            var s=fitting.state;
            if(s.broken)return GeneratorServiceLook.Broken;
            if(!s.on||s.fuel<=0)return GeneratorServiceLook.Off;
            return s.fuel<=1?GeneratorServiceLook.LowFuel:GeneratorServiceLook.Running;
        }
        public static GeneratorServiceLook CampLook(Installation site,Settlement owner)
        {
            if(site==null||owner==null||!owner.claimed||site.kind!=Facility.Generator||!site.Ready)
                return GeneratorServiceLook.Absent;
            if(owner.diesel<=0)return GeneratorServiceLook.Off;
            return owner.diesel<=60?GeneratorServiceLook.LowFuel:GeneratorServiceLook.Running;
        }
        public static bool Running(GeneratorServiceLook look)=>look is GeneratorServiceLook.Running or GeneratorServiceLook.LowFuel;
        public static GeneratorExhaustSample Wisp(int seed,int index,int count,float seconds,bool still)
        {
            count=Math.Max(1,Math.Min(FullWisps,count));
            float age=index/(float)count+(seed%97)*.0137f+(still?0:seconds*.57f);
            age-=(float)Math.Floor(age);
            float phase=(seed%83)*.13f+index*2.399f+age*2.2f;
            return new GeneratorExhaustSample(
                .16f*age+.035f*(float)Math.Sin(phase),.035f+.58f*age,.045f*(float)Math.Cos(phase),
                .05f+.11f*age,.38f*Math.Min(1,age*5)*(1-age));
        }
    }
}
