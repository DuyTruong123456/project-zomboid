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
        // Camera audit uses existing spawned actors and unchanged authored terrain.
        // Find an actual standing point with a dense group within view; no actor
        // is relocated or created for the screenshot.
        public static int CrowdView(Expedition g,int district)
        {
            var group=g.enemies.FindAll(e=>e.level==0&&e.hp>0&&County.Zone(e.x,e.z)==district);
            var ordered=new List<(float x,float z,int count)>();
            foreach(var e in group)
            {
                if(!Expedition.SupplementalIdentity(e.id))continue;
                for(int i=0;i<8;i++)
                {
                    double a=i*Math.PI/4;float x=e.x+3.0f*(float)Math.Cos(a),z=e.z+3.0f*(float)Math.Sin(a);
                    if(County.Zone(x,z)!=district)continue;
                    int n=group.FindAll(q=>Expedition.Distance(x,z,q.x,q.z)<8.5f).Count;
                    if(n>=3)ordered.Add((x,z,n));
                }
            }
            ordered.Sort((a,b)=>b.count.CompareTo(a.count));
            foreach(var v in ordered)
            {
                g.X=g.CameraX=v.x;g.Z=g.CameraZ=v.z;g.Refresh(true);
                if(!g.Clear(v.x,v.z,v.x,v.z,movement:true,padding:.25f)||g.PondWet(v.x,v.z)||g.inside!=null)continue;
                int visible=group.FindAll(e=>Expedition.Distance(v.x,v.z,e.x,e.z)<8.5f&&g.Clear(v.x,v.z,e.x,e.z)).Count;
                if(visible<3)continue;
                g.Travel(0);g.Plant();return visible;
            }
            return 0;
        }
        public static Expedition Distant(AmbientPopulation population,out int source,int code=0)
        {
            var g=new Expedition{ambientPopulation=population,roamingLayoutCode=code,scares=true,silence=999,minutes=740};g.enemies.Clear();
            g.Refresh(true);g.Travel(0);
            // Actual existing loud fictional game sound, no new spawner.
            g.Noise(0,0,40,"clatter");g.Noise(0,0,40,"clatter");g.Advance(20);
            source=-1;for(int d=0;d<9;d++)if(d!=4&&g.DistrictMaterialized(d)&&!g.explored.Contains(d)){source=d;break;}
            Need(source>=0,"actual adjacent offscreen reserve mobilized");
            return g;
        }
        public static void RoamingCodes()
        {
            int changed=0,total=0;
            var a=Start(AmbientPopulation.Crowded);a.roamingLayoutCode=123456;
            var b=Start(AmbientPopulation.Crowded);b.roamingLayoutCode=123456;
            var c=Start(AmbientPopulation.Crowded);c.roamingLayoutCode=654321;
            var legacy=Start(AmbientPopulation.Crowded);
            for(int d=0;d<9;d++)
            {
                Discover(a,d);Discover(b,d);Discover(c,d);Discover(legacy,d);
                Need(DistrictCount(a,d)==DistrictCount(b,d)&&DistrictCount(a,d)==DistrictCount(c,d)&&DistrictCount(a,d)==a.ConfiguredReserveCount(d),"actual finite population count unchanged by code");
                for(int i=0;i<AmbientPopulationRules.MaxSlots(d);i++)
                {
                    int id=1000+d*20+i;var x=a.enemies.Find(e=>e.id==id);var y=b.enemies.Find(e=>e.id==id);var z=c.enemies.Find(e=>e.id==id);var old=legacy.enemies.Find(e=>e.id==id);
                    if(x==null)continue;
                    total++;Need(y!=null&&z!=null&&old!=null&&x.x==y.x&&x.z==y.z&&x.hp==old.hp,"same exact code and approach deterministic, original actor identity and stats");
                    if(AmbientPopulationRules.OrdinarySlot(d,i))
                    {
                        if(x.x!=z.x||x.z!=z.z)changed++;
                        Need(County.Zone(x.x,x.z)==d&&a.Range(x.x,x.z)>=12&&!a.obstacles.Exists(q=>q.Overlaps(x.x,x.z)),"real safe seeded placement inside actual district "+d+"/"+id+" position "+x.x+","+x.z+" actual zone "+County.Zone(x.x,x.z)+" range "+a.Range(x.x,x.z)+" obstructed "+a.obstacles.Exists(q=>q.Overlaps(x.x,x.z))+" original "+old.x+","+old.z);
                    }
                    else Need(x.x==old.x&&x.z==old.z&&z.x==old.x&&z.z==old.z,"special original coordinates unchanged");
                }
            }
            Need(total==57&&changed>=12,"actual same county has distinct ordinary approach layout");
            var seen=new HashSet<int>();for(int i=0;i<54;i++)Need(seen.Add(AmbientPopulationRules.RoadCandidate(123456,0,0,i)),"seed reorders all 54 safe search slots exactly once");
            var distant=Distant(AmbientPopulation.Crowded,out int source,123456);
            int count=DistrictCount(distant,source);
            Need(count==distant.ConfiguredReserveCount(source)&&distant.RegionalMoving(4)>0,"actual seeded offscreen reserve still uses real migration");
            Discover(distant,source);Need(DistrictCount(distant,source)==count,"seeded distant identities never duplicate");
            a.roamingLayoutCode=-4;Need(a.RoamingLayoutCode==0,"invalid code normalizes original");
            Console.WriteLine("Roaming layout codes: same-code actual identity positions, different-code ordinary variation, finite original budget, safe road geometry and special slots retained");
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
            RoamingCodes();
            Console.WriteLine("Ambient population: actual Standard 43 / Sparse 33 / Crowded 57 outlying reserves, initial/special actors unchanged, safe extra positions, no replacement, real offscreen migration and legacy default passed");
        }
        public static void ExpandedRenewal()
        {
            foreach(AmbientPopulation mode in Enum.GetValues(typeof(AmbientPopulation)))
            {
                var g=Start(mode);g.EnablePopulationRenewal();
                int crawlers=0,landmarkCrowds=0;
                var ids=new HashSet<int>();
                for(int d=0;d<9;d++)
                {
                    Discover(g,d);g.PopulateSupplementalDistrict(d);
                    Need(g.SupplementalCount(d)==g.SupplementalBudget(d),"actual full supplemental district "+d+" "+mode+" "+g.SupplementalCount(d)+"/"+g.SupplementalBudget(d));
                    foreach(var e in g.enemies)
                        if(e.id>=Expedition.SupplementalId(d,0)&&e.id<Expedition.SupplementalId(d,64))
                        {
                            Need(County.Zone(e.x,e.z)==d&&ids.Add(e.id),"actual unique authored district placement");
                            if(e.crawler)crawlers++;
                            foreach(int landmark in new[]{88,Parcel.Police,Parcel.Mercy,Parcel.School,Parcel.Prison,Parcel.Mall,Parcel.Market,RailYard.Id,Parcel.MilitaryCheckpoint,Parcel.AirportTerminal})
                            {
                                var h=g.ByKey(landmark);if(h!=null&&Expedition.Distance(e.x,e.z,h.x,h.z)<=Math.Max(h.w,h.d)+11){landmarkCrowds++;break;}
                            }
                        }
                }
                Need(g.enemies.Count==g.ConfiguredExpandedPopulation,"actual total triple "+mode+" "+g.enemies.Count+"/"+g.ConfiguredExpandedPopulation);
                Need(crawlers>=10,"actual visibly increased crawler count");
                Need(landmarkCrowds>=12,"actual crowded approaches to landmarks: "+landmarkCrowds);
                if(mode==AmbientPopulation.Crowded)
                {
                    int existing=g.enemies.Count;
                    int visible=CrowdView(g,2);
                    Need(visible>=3&&g.enemies.Count==existing,"real dense crowd viewpoint without altering actors");
                    Console.WriteLine("Crowded actual viewpoint: "+visible+" visible existing ground-level actors within 8.5m");
                }
                int total=g.enemies.Count;for(int d=0;d<9;d++){Discover(g,d);g.PopulateSupplementalDistrict(d);}
                Need(g.enemies.Count==total,"visited supplemental actors do not duplicate");
                Console.WriteLine("Expanded "+mode+": "+total+" ambient infected, "+crawlers+" supplemental crawlers, "+landmarkCrowds+" near actual landmarks");
            }
            var world=new Expedition{scares=false,minutes=720,silence=999,difficulty=Expedition.BabyDifficulty};
            world.EnablePopulationRenewal();
            var dead=world.enemies.Find(e=>Expedition.SupplementalIdentity(e.id));
            Need(dead!=null,"actual supplemental actor");
            int id=dead.id,kills=world.kills;dead.hp=0;dead.intent=Intent.Dead;world.RecordAmbientDeath(dead);
            double due=dead.ambientRespawnDue;
            Need(Math.Abs(due-(world.day*1440d+world.minutes+world.clockResidual+Expedition.RenewalMinutes))<.01,"three full days from accepted death");
            world.X=world.CameraX=dead.x;world.Z=world.CameraZ=dead.z;world.Refresh(true);world.Travel(0);
            world.Advance(Expedition.RenewalMinutes-1);
            Need(world.enemies.Find(e=>e.id==id)==dead&&dead.hp<=0,"no early renewal");
            world.Advance(2);
            Need(world.enemies.Find(e=>e.id==id)==dead&&dead.hp<=0,"no corpse disappearance while player nearby");
            world.X=world.CameraX=0;world.Z=world.CameraZ=0;world.Refresh(true);world.Travel(0);
            world.RenewAmbientPopulation();var renewed=world.enemies.Find(e=>e.id==id);
            Need(renewed!=dead&&renewed.hp>0&&renewed.ambientRespawnGeneration==1&&renewed.ambientRespawnDue==0&&world.kills==kills&&world.Range(renewed.x,renewed.z)>=28,"actual safe renewal and no new kill credit");
            float x=renewed.x,z=renewed.z;world.Noise(x,z,30,"door");world.Think(.05f,false);Need(renewed.x==x&&renewed.z==z&&renewed.intent==Intent.Idle,"Baby mode still passive after renewal");
            var unique=new Infected(Parcel.PoliceOfficer,0,0){hp=0};world.enemies.Add(unique);world.RecordAmbientDeath(unique);
            Need(unique.ambientRespawnDue==0,"unique authored mission never respawns");
            foreach(int policy in new[]{1,2})
            {
                var custom=new Expedition{scares=false,minutes=720,silence=999,populationRenewalPolicy=policy,difficulty=Expedition.BabyDifficulty};
                custom.EnablePopulationRenewal();
                var corpse=custom.enemies.Find(e=>Expedition.SupplementalIdentity(e.id));
                Need(corpse!=null,"actual optional-policy ordinary actor");corpse.hp=0;corpse.intent=Intent.Dead;custom.RecordAmbientDeath(corpse);
                if(policy==1)Need(Math.Abs(corpse.ambientRespawnDue-(custom.day*1440d+custom.minutes+custom.clockResidual+7*1440))<.01,"actual week policy deadline");
                else Need(corpse.ambientRespawnDue==0,"disabled policy creates no due time");
                custom.X=custom.CameraX=0;custom.Z=custom.CameraZ=0;custom.Refresh(true);custom.Travel(0);
                custom.Advance(Expedition.RenewalMinutes+2);custom.RenewAmbientPopulation();
                Need(custom.enemies.Find(e=>e.id==corpse.id)==corpse&&corpse.hp<=0,"optional policy does not renew at three days");
                custom.Advance(4*1440);custom.RenewAmbientPopulation();
                var current=custom.enemies.Find(e=>e.id==corpse.id);
                Need(policy==1?current!=corpse&&current.hp>0:current==corpse&&corpse.hp<=0,"actual requested seven-day or disabled renewal remains true");
            }
            Console.WriteLine("Population renewal: triple real budgets, unique IDs, actual crawler cohorts, full three-day default, optional week/off, no nearby pop or mission revival, Baby passivity.");
        }
    }
}
