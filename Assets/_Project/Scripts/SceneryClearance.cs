using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class SceneryClearance
    {
        // Decorative-only placement cannot intersect actual building footprints.
        // Check the canopy/paper/grass radius as well as its world anchor.
        public static bool BuildingFree(List<Parcel> parcels,float x,float z,float radius)
        {
            if(float.IsNaN(x)||float.IsNaN(z)||float.IsNaN(radius)||float.IsInfinity(x)||float.IsInfinity(z)||float.IsInfinity(radius)||radius<0)return false;
            bool Box(float a,float b,float w,float d)=>Math.Abs(x-a)<w+radius&&Math.Abs(z-b)<d+radius;
            if(Box(0,0,4,4)||Box(16,0,4,4))return false;
            if(parcels!=null)foreach(var h in parcels)
                if(h!=null&&Box(h.x,h.z,h.w,h.d))return false;
            return true;
        }
    }
}
