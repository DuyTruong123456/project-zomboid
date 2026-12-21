using System;
namespace Greywood
{
    public enum BoardwalkFinish { Dry, Damp, RainSlick }
    public static class WoodlandWeatherAppearance
    {
        public const int CanopyCap=18,RushCap=24;
        public const float MotionRadius=21f;
        public static BoardwalkFinish Boardwalk(bool raining,float pondLevel)
            =>raining?BoardwalkFinish.RainSlick:pondLevel>=75?BoardwalkFinish.Damp:BoardwalkFinish.Dry;
        public static float Shade(BoardwalkFinish finish)=>finish==BoardwalkFinish.RainSlick?.72f:finish==BoardwalkFinish.Damp?.86f:1f;
        public static float Smoothness(BoardwalkFinish finish)=>finish==BoardwalkFinish.RainSlick?.46f:finish==BoardwalkFinish.Damp?.23f:0;
        public static bool SwayEnabled(bool economy,bool quiet)=>!economy&&!quiet;
        // Smooth wind drift, no random state, lightning or rapid motion. Rain
        // changes strength; range and gust ceilings are far below a physical
        // tree fall or anything that could obscure traversability.
        public static float Sway(float elapsed,int seed,bool raining,bool rush,bool quiet)
        {
            if(quiet)return 0;
            float phase=(seed%127)*.223f;
            float strength=rush?(raining?5f:2.4f):(raining?1.65f:.70f);
            return strength*(float)(.65*Math.Sin(elapsed*.71+phase)+.35*Math.Sin(elapsed*.37+phase*.31));
        }
        public static bool Near(float x,float z,float playerX,float playerZ)
        {
            float dx=x-playerX,dz=z-playerZ;return dx*dx+dz*dz<MotionRadius*MotionRadius;
        }
    }
}
