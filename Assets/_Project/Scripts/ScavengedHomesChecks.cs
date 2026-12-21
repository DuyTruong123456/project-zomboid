using System;
using System.Linq;
namespace Greywood
{
    public static class ScavengedHomesChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Scavenged homes: "+why);}
        public static void Run()
        {
            for(int i=0;i<SurvivorBackground.Count;i++)
            {
                var a=new Expedition{scares=false};var b=new Expedition{scares=false};
                Need(a.ChooseOrigin((SurvivorOrigin)i)&&b.ChooseOrigin((SurvivorOrigin)i),"actual matching origins");
                Need(a.ChooseStartChallenge(StartChallenge.Standard)&&b.ChooseStartChallenge(StartChallenge.ScavengedHomes),"actual opt-in challenge");
                Need(a.Stage==b.Stage&&a.Origin==b.Origin&&a.enemies.Count==b.enemies.Count&&a.bag.Load==b.bag.Load,"same story, starting supplies and population");
                int reduced=0;var homes=new System.Collections.Generic.HashSet<int>();
                foreach(var h in a.parcels)
                {
                    var other=b.ByKey(h.id);
                    foreach(var f in h.items)
                    {
                        var o=other.items.Find(x=>x.id==f.id);int delta=f.state.stock-o.state.stock;
                        if(delta==0)continue;
                        Need(Expedition.ScavengedHome(h.id)&&f.Container&&delta==1&&o.state.stock>=1&&f.loot is Item.Food or Item.Bandage or Item.Antiseptic,"finite original ordinary stock only");
                        Need(!o.state.searched&&o.state.open==f.state.open&&b.changes.Contains(o.state),"actual unknown contents and durable fixture delta");
                        reduced++;homes.Add(h.id);
                    }
                    if(h.above!=null)foreach(var f in h.above.items)Need(f.state.stock==b.ByKey(h.above.id).items.Find(x=>x.id==f.id).state.stock,"upper story stocks unchanged");
                }
                Need(homes.Count==10&&reduced>=10&&reduced<=30,"ten actual homes reduced boundedly "+homes.Count+"/"+reduced);
                Need(a.shelter.items.All(f=>b.shelter.items.Find(o=>o.id==f.id).state.stock==f.state.stock),"shelter unchanged");
                Need(!b.ChooseStartChallenge(StartChallenge.Standard),"no applying another preset");
            }
            Console.WriteLine("Scavenged homes: all six actual origins, ten ordinary homes, no unique/story/starting stocks, durable finite changes passed");
        }
    }
}
