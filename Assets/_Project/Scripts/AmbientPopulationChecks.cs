using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class AmbientPopulationChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Ambient population: "+why);}
        public static Expedition Start(AmbientPopulation mode)=>new Expedition{ambientPopulation=mode,scares=false,silence=999};
        public static void Discover(Expedition g,int district)
        {
            g.X=g.CameraX=(district%3-1)*60;g.Z=g.CameraZ=(district/3-1)*60;
            g.Refresh(true);g.Travel(0);g.Plant();
        }
        public static int DistrictCount(Expedition g,int d)=>g.enemies.FindAll(e=>e.id>=1000+d*20&&e.id<1020+d*20).Count;
        public static Expedition Distant(AmbientPopulation population,out int source)
        {
            var g=new Expedition{ambientPopulation=population,scares=true,silence=999,minutes=740};g.enemies.Clear();
            g.Refresh(true);g.Travel(0);
            // Actual existing loud fictional game sound, no new spawner.
            g.Noise(0,0,40,"clatter");g.Noise(0,0,40,"clatter");g.Advance(20);
            source=-1;for(int d=0;d<9;d++)if(d!=4&&g.DistrictMaterialized(d)&&!g.explored.Contains(d)){source=d;break;}
            Need(source>=0,"actual adjacent offscreen reserve mobilized");
            return g;
        }
        public static void Run()
        {
            int[] totals={43,33,57};
            foreach(AmbientPopulation mode in Enum.GetValues(typeof(AmbientPopulation)))
            {
                var g=Start(mode);var original=Start(AmbientPopulation.Standard);
                Need(g.enemies.Count==original.enemies.Count&&g.DistrictMaterialized(4),"all actual starting identities unchanged");
                for(int i=0;i<original.enemies.Count;i++)
                {
                    var a=g.enemies[i];var b=original.enemies[i];
                    Need(a.id==b.id&&a.x==b.x&&a.z==b.z&&a.hp==b.hp&&a.variant==b.variant&&a.runner==b.runner&&a.brute==b.brute&&a.crawler==b.crawler,"initial roster exactly preserved");
                }
                int total=0;
                for(int d=0;d<9;d++)
                {
                    Need(g.DistrictReserveRemaining(d)==g.ConfiguredReserveCount(d),"actual latent configured count");
                    Discover(g,d);Discover(original,d);
                    int count=DistrictCount(g,d);
                    Need(count==g.ConfiguredReserveCount(d)&&g.DistrictReserveRemaining(d)==0&&g.DistrictMaterialized(d),"actual first-visit finite count");
                    total+=count;
                    for(int i=0;i<AmbientPopulationRules.MaxSlots(d);i++)
                    {
                        int id=1000+d*20+i;
                        var e=g.enemies.Find(n=>n.id==id);var baseline=original.enemies.Find(n=>n.id==id);
                        Need((e!=null)==AmbientPopulationRules.Includes(d,i,mode),"exact included identity once");
                        if(baseline!=null&&(baseline.runner||baseline.brute||baseline.crawler))
                            Need(e!=null&&e.runner==baseline.runner&&e.brute==baseline.brute&&e.crawler==baseline.crawler&&e.hp==baseline.hp,"special reserve identity/damage flags always preserved");
                        if(e!=null&&baseline!=null)
                            Need(e.x==baseline.x&&e.z==baseline.z&&e.hp==baseline.hp,"included original position and stats exact");
                        if(e!=null&&baseline==null)
                            Need(!e.runner&&!e.brute&&!e.crawler&&e.variant==InfectedVariant.Classic&&e.hp==65&&County.Zone(e.x,e.z)==d&&
                                g.Range(e.x,e.z)>=12&&!g.obstacles.Exists(b=>b.Overlaps(e.x,e.z)),"extra is ordinary, genuinely safe and distant within actual district");
                    }
                }
                Need(total==totals[(int)mode],"actual all-district population total");
                var ids=new HashSet<int>();foreach(var e in g.enemies)Need(ids.Add(e.id),"no duplicate actor IDs");
                // Death/cleanup and repeated discovery cannot spend budget again.
                var dead=g.enemies.Find(e=>e.id>=1000&&e.id<1180);int district=(dead.id-1000)/20;dead.hp=0;g.enemies.Remove(dead);
                Discover(g,4);Discover(g,district);Need(!g.enemies.Exists(e=>e.id==dead.id)&&g.DistrictReserveRemaining(district)==0,"dead/removed ordinary actor cannot be recreated");
                g=Distant(mode,out int source);int distant=DistrictCount(g,source);
                Need(distant==g.ConfiguredReserveCount(source)&&g.RegionalMoving(4)>0,"actual offscreen finite budget and real physical regional route");
                Discover(g,source);Need(DistrictCount(g,source)==distant,"already mobilized reserve never duplicated when visited");
            }
            var legacy=Start((AmbientPopulation)99);
            Need(legacy.PopulationPreset==AmbientPopulation.Standard&&legacy.ConfiguredReserveCount(2)==County.Density[2],"legacy/invalid preset falls back to standard");
            Console.WriteLine("Ambient population: actual Standard 43 / Sparse 33 / Crowded 57 outlying reserves, initial/special actors unchanged, safe extra positions, no replacement, real offscreen migration and legacy default passed");
        }
    }
}
