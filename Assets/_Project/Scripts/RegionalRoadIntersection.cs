using System;
using System.Collections.Generic;
namespace Greywood
{
    // Actual Street source has 5m carriageway and 9m longitudinal module.
    // Clip every source slot (asphalt, sidewalks, markings, grates) only across
    // another carriageway; retain both original corner pavement shoulders.
    public static class RegionalRoadIntersection
    {
        public const float Half=RegionalRoadAppearance.RunningHalfWidth,ModuleHalf=RegionalRoadAppearance.ModuleLength*.5f;
        static readonly (float min,float max)[][] vertical=Build(true),horizontal=Build(false);
        static (float min,float max)[][] Build(bool axis)
        {
            var output=new (float min,float max)[55][];
            for(int tile=-27;tile<=27;tile++)
            {
                var keep=new List<(float min,float max)>();float from=-ModuleHalf;
                foreach(int line in axis?County.RoadsZ:County.RoadsX)
                {
                    float local=line-tile*9,lo=local-Half,hi=local+Half;
                    if(hi<=-ModuleHalf||lo>=ModuleHalf)continue;
                    if(lo>from)keep.Add((from,Math.Min(lo,ModuleHalf)));
                    from=Math.Max(from,Math.Min(hi,ModuleHalf));
                }
                if(from<ModuleHalf)keep.Add((from,ModuleHalf));
                output[tile+27]=keep.ToArray();
            }
            return output;
        }
        public static (float min,float max)[] Keep(bool verticalAxis,int tile)=>
            (verticalAxis?vertical:horizontal)[tile+27];
        public static bool Modified(bool verticalAxis,int tile)
        {
            var k=Keep(verticalAxis,tile);
            return k.Length!=1||k[0].min!=-ModuleHalf||k[0].max!=ModuleHalf;
        }
        public static int JunctionCount=>County.RoadsX.Length*County.RoadsZ.Length;
    }
}
