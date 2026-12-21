namespace Greywood
{
    public enum CampBuildLook { Original, MaterialsSet, Framework, FinalFit, Wreck, Worn, Battered }
    public static class CampConstructionAppearance
    {
        public const int FullCap=7,EconomyCap=4;
        public static bool Supported(Facility kind)=>kind is Facility.Fence or Facility.Workshop or Facility.Infirmary or Facility.Generator;
        public static CampBuildLook Look(Installation site)
        {
            if(!Supported(site.kind))return CampBuildLook.Original;
            if(site.work>0)
            {
                float left=site.work/site.Plan.time;
                return left>=.67f?CampBuildLook.MaterialsSet:left>=.34f?CampBuildLook.Framework:CampBuildLook.FinalFit;
            }
            if(site.hp<=0)return CampBuildLook.Wreck;
            if(site.kind!=Facility.Fence)return CampBuildLook.Original;
            float condition=site.hp/site.MaxHealth;
            return condition<.36f?CampBuildLook.Battered:condition<.76f?CampBuildLook.Worn:CampBuildLook.Original;
        }
        public static bool Construction(CampBuildLook look)=>look is CampBuildLook.MaterialsSet or CampBuildLook.Framework or CampBuildLook.FinalFit or CampBuildLook.Wreck;
        public static int Cap(bool economy)=>economy?EconomyCap:FullCap;
        public static int VisualKey(Installation site,bool economy)
        {
            if(!Supported(site.kind))return 0;
            return (int)Look(site)*10000000+(economy?100000000:0)+(site.kind==Facility.Fence&&site.braced?1000000:0);
        }
        public static float FenceShade(CampBuildLook look)=>look==CampBuildLook.Battered?.68f:look==CampBuildLook.Worn?.84f:1;
    }
}
