namespace Greywood
{
    public enum CampBuildLook { Original, MaterialsSet, Framework, FinalFit, Wreck, Worn, Battered }
    public static class CampConstructionAppearance
    {
        public const int FullCap=7,EconomyCap=4;
        public static bool Supported(Facility kind)=>kind is Facility.Fence or Facility.Workshop or Facility.Infirmary or Facility.Generator or Facility.Collector;
        public static CampBuildLook Look(Installation site)
        {
            if(!Supported(site.kind))return CampBuildLook.Original;
            if(site.work>0)
            {
                float left=site.work/site.Plan.time;
                return left>=.67f?CampBuildLook.MaterialsSet:left>=.34f?CampBuildLook.Framework:CampBuildLook.FinalFit;
            }
            if(site.hp<=0)return CampBuildLook.Wreck;
            if(site.kind is not (Facility.Fence or Facility.Collector))return CampBuildLook.Original;
            float condition=site.hp/site.MaxHealth;
            return condition<.36f?CampBuildLook.Battered:condition<.76f||site.kind==Facility.Fence&&site.weatherDamage>=8?CampBuildLook.Worn:CampBuildLook.Original;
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
    public static class CollectorAppearance
    {
        public const float GaugeBottom=.22f,GaugeHeight=.56f;
        public static float Fill(Settlement owner)=>owner==null?0:System.Math.Max(0,System.Math.Min(1,owner.raw/(float)owner.Tank));
        public static bool Gauge(Installation site)=>site!=null&&site.kind==Facility.Collector&&site.Ready;
    }
}
