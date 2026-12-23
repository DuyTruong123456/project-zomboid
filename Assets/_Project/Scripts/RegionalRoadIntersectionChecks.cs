using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class RegionalRoadIntersectionChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Regional junction: "+why);}
        public static void Run()
        {
            int modified=0,total=0;var patterns=new HashSet<string>();
            for(int axis=0;axis<2;axis++)
            {
                bool v=axis==0;var own=v?County.RoadsX:County.RoadsZ;var cross=v?County.RoadsZ:County.RoadsX;
                for(int tile=-27;tile<=27;tile++)
                {
                    total+=own.Length;var keep=RegionalRoadIntersection.Keep(v,tile);
                    if(RegionalRoadIntersection.Modified(v,tile))
                    {
                        modified+=own.Length;patterns.Add(string.Join(";",System.Linq.Enumerable.Select(keep,k=>k.min+":"+k.max)));
                    }
                    for(int i=0;i<keep.Length;i++)
                        Need(keep[i].min>=-4.5f&&keep[i].max<=4.5f&&keep[i].min<keep[i].max&&(i==0||keep[i-1].max<keep[i].min),"valid source spans");
                    // Exact interval boundaries: every retained portion is
                    // outside actual 5m cross lanes, removed portion lies only
                    // on crossing carriageways. No invented road corridors.
                    for(int k=0;k<180;k++)
                    {
                        float local=-4.5f+(k+.5f)*.05f,world=tile*9+local;
                        bool cut=Array.Exists(cross,line=>Math.Abs(world-line)<2.5f);
                        bool retained=Array.Exists(keep,span=>local>span.min&&local<span.max);
                        Need(retained!=cut,"gap or overlapping crossing lane "+axis+"/"+tile+"/"+local);
                    }
                }
            }
            Need(total==1045&&RegionalRoadIntersection.JunctionCount==90&&modified>0&&modified<total&&patterns.Count<=20,"bounded original lane network and cached patterns");
            Need(County.StreetDistance(-210,-150)==0&&County.StreetDistance(-210,-153)==0&&County.StreetDistance(-207,-147)==3,
                "original running road and sidewalk semantics unchanged");
            Console.WriteLine($"Regional intersections: {total} original modules, {modified} arms need clipping, {patterns.Count} unique span patterns, 90 actual continuous crossing centers; 19,800 interval samples passed.");
        }
    }
}
