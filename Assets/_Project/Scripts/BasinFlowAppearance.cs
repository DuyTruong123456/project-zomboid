using System;
namespace Greywood
{
    public static class BasinFlowAppearance
    {
        // Geometry follows the authored Basin spout (Tools/Art/fixtures.py):
        // tap bottom 1.215, drain surface .982, centered x/z at outlet.
        public const float OutletY=1.214f,DrainY=.987f,DropHeight=.038f,OutletZ=.008f;
        public static bool Flowing(Fitting f,bool pumpRestored)
        {
            return f!=null&&f.kind==Fixture.Sink&&f.label!=Parcel.WaterManifold&&!f.state.removed&&!f.state.broken&&f.state.on&&(f.state.stock>0||pumpRestored);
        }
        public static int DropCount(bool economy)=>economy?2:3;
        public static float DropY(float seconds,int index,int count,bool still)
        {
            float phase=index/(float)Math.Max(1,count)+(still?.12f:seconds*2.4f);
            phase-=(float)Math.Floor(phase);
            return OutletY-DropHeight*.5f-(OutletY-DrainY-DropHeight)*phase*phase;
        }
        public static float Ripple(float seconds,bool still)
        {
            float s=still?.35f:seconds*1.8f;s-=(float)Math.Floor(s);
            return .035f+.065f*s;
        }
    }
}
