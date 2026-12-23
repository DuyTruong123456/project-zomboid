using System;
namespace Greywood
{
    public readonly struct RegionalRoadPalette
    {
        public readonly float Dust,Industry,ArterialInfluence;
        public int DustStep=>Math.Clamp((int)Math.Floor(Dust*(RegionalRoadAppearance.DustSteps-1)+.5f),0,RegionalRoadAppearance.DustSteps-1);
        public int IndustryStep=>Math.Clamp((int)Math.Floor(Industry*(RegionalRoadAppearance.IndustrySteps-1)+.5f),0,RegionalRoadAppearance.IndustrySteps-1);
        public int Variant=>DustStep==0&&IndustryStep==0?0:RegionalRoadAppearance.FirstVariant+DustStep*RegionalRoadAppearance.IndustrySteps+IndustryStep;
        public RegionalRoadPalette(float dust,float industry,float arterialInfluence)
        {Dust=Math.Clamp(dust,0,1);Industry=Math.Clamp(industry,0,1);ArterialInfluence=Math.Clamp(arterialInfluence,0,1);}
    }

    // Visual wear only, evaluated for the ACTUAL 9m module on the immutable
    // County road axes. Driving/walking surfaces, topology, speed/weather
    // traction, normals, painted lines and all save/gameplay data are unchanged.
    public static class RegionalRoadAppearance
    {
        public const int FirstVariant=200,DustSteps=6,IndustrySteps=3,VariantCount=DustSteps*IndustrySteps;
        public const float RunningHalfWidth=2.5f,OuterHalfWidth=3.9f,ModuleLength=9;
        public static bool IsVariant(int variant)=>variant>=FirstVariant&&variant<FirstVariant+VariantCount;
        public static bool IsArterial(bool vertical,int lane)=>vertical?lane is 8 or 60 or -96 or 150:lane is -95 or -30 or 30 or 95;
        static float Smooth(float a,float b,float t)
        {t=Math.Clamp((t-a)/(b-a),0,1);return t*t*(3-2*t);}
        public static float DustInfluence(GeoSample s)=>Math.Clamp(
            s.Weight(GeoRegion.DeepForest)*.98f+s.Weight(GeoRegion.Farmland)*.88f+
            s.Weight(GeoRegion.Village)*.59f+s.Weight(GeoRegion.Suburban)*.32f+
            s.Weight(GeoRegion.UrbanResidential)*.14f+s.Weight(GeoRegion.CityCentre)*.04f+
            s.Weight(GeoRegion.Industrial)*.22f+s.Weight(GeoRegion.SpecialInfrastructure)*.14f,0,1);
        static RegionalRoadPalette Raw(bool vertical,int lane,float along)
        {
            float x=vertical?lane:along,z=vertical?along:lane;
            var s=WorldGeography.Sample(x,z);
            float crossing=500;
            foreach(int line in vertical?County.RoadsZ:County.RoadsX)crossing=Math.Min(crossing,Math.Abs(line-along));
            float arterial=IsArterial(vertical,lane)?Smooth(0,14,crossing):0;
            return new RegionalRoadPalette(DustInfluence(s)*(1-arterial*.42f),
                s.Weight(GeoRegion.Industrial)*(1-arterial*.28f),arterial);
        }
        static RegionalRoadPalette Compute(bool vertical,int lane,int tile)
        {
            // lane here is the actual coordinate, not a region index. A three
            // module low-pass blend samples the two neighbors so shared hues
            // do not suddenly jump at a road/intersection or land-use edge.
            float along=tile*ModuleLength;
            var a=Raw(vertical,lane,along-ModuleLength);var b=Raw(vertical,lane,along);var c=Raw(vertical,lane,along+ModuleLength);
            return new RegionalRoadPalette((a.Dust+2*b.Dust+c.Dust)*.25f,(a.Industry+2*b.Industry+c.Industry)*.25f,
                (a.ArterialInfluence+2*b.ArterialInfluence+c.ArterialInfluence)*.25f);
        }
        static RegionalRoadPalette[,] Build(bool vertical)
        {
            var lanes=vertical?County.RoadsX:County.RoadsZ;
            var table=new RegionalRoadPalette[lanes.Length,55];
            for(int lane=0;lane<lanes.Length;lane++)for(int tile=-27;tile<=27;tile++)
                table[lane,tile+27]=Compute(vertical,lanes[lane],tile);
            return table;
        }
        // Geography and the original road coordinates are static. Reuse all
        // 1,045 choices across scene construction and shoulder streaming,
        // rather than allocate geographical samples on every movement update.
        static readonly RegionalRoadPalette[,] verticalTable=Build(true),horizontalTable=Build(false);
        public static RegionalRoadPalette At(bool vertical,int lane,int tile)
        {
            int index=Array.IndexOf(vertical?County.RoadsX:County.RoadsZ,lane);
            return index>=0&&tile>=-27&&tile<=27?(vertical?verticalTable:horizontalTable)[index,tile+27]:Compute(vertical,lane,tile);
        }
        static int Blend(int a,int b,float t)
        {
            int C(int shift)=>(int)Math.Round(((a>>shift)&255)*(1-t)+((b>>shift)&255)*t);
            return C(16)<<16|C(8)<<8|C(0);
        }
        public static int DryTint(int variant,bool asphalt)
        {
            int baseline=asphalt?0x939797:0xb9b1a8;
            if(!IsVariant(variant))return baseline;
            int local=variant-FirstVariant;
            float dust=(local/IndustrySteps)/(float)(DustSteps-1),
                industrial=(local%IndustrySteps)/(float)(IndustrySteps-1);
            // Original asphalt/concrete texture and normal map remain in their
            // real material slots. Only a muted aged finish changes; these are
            // not fictitious dirt-driving physics or newly textured road meshes.
            int aged=Blend(baseline,asphalt?0xa69b84:0xa99d83,dust*.86f);
            return Blend(aged,asphalt?0x798489:0x929c9e,industrial*.64f);
        }
    }
}
