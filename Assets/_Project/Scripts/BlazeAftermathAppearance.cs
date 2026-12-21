using System;
namespace Greywood
{
    public static class BlazeAftermathAppearance
    {
        public const int MaxPatches=4,FullSides=18,EconomySides=10;
        public static bool Present(Blaze fire)=>fire!=null&&fire.car==0&&(fire.Active||fire.charred);
        public static int Sides(bool economy)=>economy?EconomySides:FullSides;
        // Respect actual room boundaries, real wall solids, and stairwell
        // footprints. No invented burn sites or clues behind an unrevealed wall.
        public static float Radius(Blaze fire,Parcel h)
        {
            if(!Present(fire))return 0;
            if(fire.building==0)return 1.16f;
            if(h==null||h.id!=fire.building||h.Level!=0||!h.Contains(fire.x,fire.z))return 0;
            float radius=Math.Min(1.34f,Math.Min(h.w-Math.Abs(fire.x-h.x),h.d-Math.Abs(fire.z-h.z))-.11f);
            foreach(var wall in h.walls)
            {
                float dx=Math.Max(0,Math.Abs(fire.x-wall.x)-wall.w*.5f);
                float dz=Math.Max(0,Math.Abs(fire.z-wall.z)-wall.d*.5f);
                radius=Math.Min(radius,(float)Math.Sqrt(dx*dx+dz*dz)-.10f);
            }
            if(h.Split)radius=Math.Min(radius,Math.Abs(fire.z-h.Divider)-.09f);
            if(h.Split && h.Room(fire.x,fire.z)!=0&&(h.Suite||h.w>5))
                radius=Math.Min(radius,Math.Abs(fire.x-h.x)-.09f);
            foreach(var o in h.items)if(o.kind==Fixture.Stairs)
            {
                float gap=Expedition.Distance(fire.x,fire.z,o.X,o.Z)-1.25f;
                radius=Math.Min(radius,gap);
            }
            return Math.Max(0,radius);
        }
        public static float Edge(int seed,int vertex)
        {
            unchecked
            {
                uint n=(uint)seed*0x9e3779b9u+(uint)vertex*0x85ebca6bu;
                n^=n>>16;n*=0x7feb352du;n^=n>>15;
                return .80f+.20f*(n&65535u)/65535f;
            }
        }
    }
}
