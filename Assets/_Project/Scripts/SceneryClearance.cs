using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class GasStopAppearance
    {
        public const int ParcelId=32,MaxFasciaVertices=720,MaxApronVertices=32;
        public const float CaseDepth=.30f,TopClearance=2.31f;
        public static bool TryFront(Parcel lot,out Fitting door,out Block left,out Block right)
        {
            door=null;left=right=default;
            if(lot==null||lot.id!=ParcelId||lot.plan!=Plan.Garage||lot.below!=null||lot.Elevation!=0)return false;
            door=lot.Find(Fixture.Door);
            if(door==null||Math.Abs(door.Z-(lot.z-lot.d))>.03f)return false;
            foreach(var wall in lot.walls)
            {
                if(Math.Abs(wall.z-door.Z)>.025f||wall.w<2||wall.d<.18f||wall.d>.25f)continue;
                if(wall.x<door.X-1.6f)left=wall;
                else if(wall.x>door.X+1.6f)right=wall;
            }
            return left.w>0&&right.w>0;
        }
    }
    public static class SceneryClearance
    {
        // Decorative-only placement cannot intersect actual building footprints.
        // Check the canopy/paper/grass radius as well as its world anchor.
        public static bool BuildingFree(List<Parcel> parcels,float x,float z,float radius)
        {
            if(float.IsNaN(x)||float.IsNaN(z)||float.IsNaN(radius)||float.IsInfinity(x)||float.IsInfinity(z)||float.IsInfinity(radius)||radius<0)return false;
            bool Box(float a,float b,float w,float d)=>Math.Abs(x-a)<w+radius&&Math.Abs(z-b)<d+radius;
            if(Box(0,0,4,4)||Box(16,0,4,4)||Box(184,71,8.5f,20)||Box(171,55,10,3))return false;
            if(parcels!=null)foreach(var h in parcels)
                if(h!=null&&Box(h.x,h.z,h.w,h.d))return false;
            return true;
        }
    }
}
