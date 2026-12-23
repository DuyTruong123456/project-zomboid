using System;
using System.Collections.Generic;
using System.Linq;
namespace Greywood
{
    public static class RegionalRoadAppearanceChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Regional roads: "+why);}
        public static void Run()
        {
            int modules=0,maxDustStep=0,maxIndustryStep=0;
            var uses=new Dictionary<int,int>();float totalDust=0;float totalIndustry=0;
            for(int axis=0;axis<2;axis++)
            {
                bool vertical=axis==0;
                var lanes=vertical?County.RoadsX:County.RoadsZ;
                foreach(int lane in lanes)
                {
                    for(int tile=-27;tile<=27;tile++)
                    {
                        var p=RegionalRoadAppearance.At(vertical,lane,tile);
                        var q=RegionalRoadAppearance.At(vertical,lane,tile);
                        Need(p.Variant==q.Variant&&p.Dust==q.Dust&&p.Industry==q.Industry,"deterministic real tile");
                        Need(p.Variant==0||RegionalRoadAppearance.IsVariant(p.Variant),"bounded shared palette");
                        Need(p.Dust>=0&&p.Dust<=1&&p.Industry>=0&&p.Industry<=1,"continuous - finite palette factors");
                        if(!uses.ContainsKey(p.Variant))uses[p.Variant]=0;uses[p.Variant]++;
                        totalDust+=p.Dust;totalIndustry+=p.Industry;modules++;
                        if(tile<27)
                        {
                            var other=RegionalRoadAppearance.At(vertical,lane,tile+1);
                            maxDustStep=Math.Max(maxDustStep,Math.Abs(p.DustStep-other.DustStep));
                            maxIndustryStep=Math.Max(maxIndustryStep,Math.Abs(p.IndustryStep-other.IndustryStep));
                            Need(Math.Abs(p.Dust-other.Dust)<.42f&&Math.Abs(p.Industry-other.Industry)<.61f,"gradual module-to-module transition");
                        }
                    }
                }
            }
            Need(maxDustStep<=2&&maxIndustryStep<=1,"bounded adjacent shared palette changes");
            Need(modules==1045&&uses.Count<=RegionalRoadAppearance.VariantCount+1&&uses.Count>=7,"all actual 1045 modules within shared palette bound");
            Need(RegionalRoadAppearance.DryTint(0,true)==0x939797&&RegionalRoadAppearance.DryTint(0,false)==0xb9b1a8,"legacy baseline colours unchanged");
            var rural=RegionalRoadAppearance.At(true,-210,-17);var city=RegionalRoadAppearance.At(true,60,0);
            var freight=RegionalRoadAppearance.At(false,150,-19);
            Console.WriteLine($"Rural dust {rural.Dust:F2}; city dust {city.Dust:F2}; freight industrial {freight.Industry:F2}; city industrial {city.Industry:F2}");
            Need(rural.Dust>city.Dust+.38f&&freight.Industry>city.Industry+.30f,"rural versus urban/freight visual identity");
            Need(RegionalRoadAppearance.DryTint(rural.Variant,true)!=RegionalRoadAppearance.DryTint(city.Variant,true)&&
                RegionalRoadAppearance.DryTint(rural.Variant,false)!=RegionalRoadAppearance.DryTint(city.Variant,false),"actual tint variation for both slots");
            Need(RegionalRoadAppearance.RunningHalfWidth==2.5f&&RegionalRoadAppearance.OuterHalfWidth==County.StreetHalfWidth&&
                County.RoadsX.Length==9&&County.RoadsZ.Length==10,"original geometry and topology preserved");
            Console.WriteLine($"Regional road palettes: {modules} actual modules, {uses.Count} shared variants, avg dust {totalDust/modules:F3}, industry {totalIndustry/modules:F3}, maximum adjacent dust/industry steps {maxDustStep}/{maxIndustryStep}; original road axes, materials, weather semantics and widths preserved.");
        }
    }
}
