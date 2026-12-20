using System.Collections.Generic;
namespace Greywood
{
    // Planar movement and visibility footprints only. Model pivots live in DistrictView.
    public static class Neighborhood
    {
        public static void Build(List<Block> obstacles)
        {
            void Footprint(float x,float z,float w,float d)=>obstacles.Add(new Block(x,z,w,d));
            Footprint(-4,0,.22f,8);
            Footprint(0,4,8,.22f);
            Footprint(0,-4,8,.22f);
            foreach(int s in new[]{-1,1})
            {
                Footprint(4,2.45f*s,.22f,3.1f);
                Footprint(4,.98f*s,.24f,.18f);
            }
            Footprint(-2.9f,1.8f,1.5f,3);
            Footprint(-3,-2.45f,1.1f,2.2f);
            Footprint(16,4,8,.25f);
            Footprint(20,0,.25f,8);
            Footprint(14,0,1.1f,2.4f);
        }
    }
}
