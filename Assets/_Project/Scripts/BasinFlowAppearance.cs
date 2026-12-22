using System;
namespace Greywood
{
    public static class BasinFlowAppearance
    {
        // Geometry follows the authored Basin spout (Tools/Art/fixtures.py):
        // tap bottom 1.215, drain surface .982, centered x/z at outlet.
        public const float OutletY=1.214f,DrainY=.987f,DropHeight=.038f,OutletZ=.008f;
        // Original clinical bowl is a real recessed shell. The revised
        // source outlet terminates directly over the drain (Blender depth
        // -0.018 m, plus assembly recentering), mapped to Unity +Z.
        public const float ClinicalOutletY=1.057f,ClinicalDrainY=.830f,ClinicalZ=.019f;
        // New original residential bowl's explicit modeled recessed drain
        // and spout after its source assembly's depth recentering.
        public const float ResidenceOutletY=1.214f,ResidenceDrainY=.916f,ResidenceZ=-.016f;
        public static float Spout(bool clinical,bool residence=false)=>residence?ResidenceOutletY:clinical?ClinicalOutletY:OutletY;
        public static float Drain(bool clinical,bool residence=false)=>residence?ResidenceDrainY:clinical?ClinicalDrainY:DrainY;
        public static float SpoutZ(bool clinical,bool residence=false)=>residence?ResidenceZ:clinical?ClinicalZ:OutletZ;
        public static bool Flowing(Fitting f,bool pumpRestored)
        {
            return f!=null&&f.kind==Fixture.Sink&&f.label!=Parcel.WaterManifold&&!f.state.removed&&!f.state.broken&&f.state.on&&(f.state.stock>0||pumpRestored);
        }
        public static bool Flowing(Fitting f,Expedition game)=>game!=null&&Flowing(f,game.pump&&!game.RestrictedResidentialTap(f));
        public static int DropCount(bool economy)=>economy?2:3;
        public static float DropY(float seconds,int index,int count,bool still,bool clinical=false,bool residence=false)
        {
            float phase=index/(float)Math.Max(1,count)+(still?.12f:seconds*2.4f);
            phase-=(float)Math.Floor(phase);
            float outlet=Spout(clinical,residence),drain=Drain(clinical,residence);
            return outlet-DropHeight*.5f-(outlet-drain-DropHeight)*phase*phase;
        }
        public static float Ripple(float seconds,bool still)
        {
            float s=still?.35f:seconds*1.8f;s-=(float)Math.Floor(s);
            return .035f+.065f*s;
        }
    }
}
