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
            var classic=new Expedition{scares=false};classic.ChooseOrigin(SurvivorOrigin.Morgan);classic.ChooseStartChallenge(StartChallenge.ScavengedHomes);
            string Fingerprint(int code,SurvivorOrigin origin)
            {
                var g=new Expedition{scares=false};var basis=new Expedition{scares=false};g.ChooseOrigin(origin);basis.ChooseOrigin(origin);
                Need(g.ChooseStartChallenge(StartChallenge.ScavengedHomes,code)&&g.scavengedLayoutCode==code,"actual saved layout code");
                var signature=new System.Text.StringBuilder();int count=0;var homes=new System.Collections.Generic.HashSet<int>();
                foreach(var h in basis.parcels)foreach(var f in h.items)
                {
                    var o=g.ByKey(h.id).items.Find(x=>x.id==f.id);int delta=f.state.stock-o.state.stock;
                    if(delta==0)continue;
                    Need(Expedition.ScavengedHome(h.id)&&f.Container&&delta==1&&o.state.stock>=1&&f.loot is Item.Food or Item.Bandage or Item.Antiseptic,"seed alters only eligible ordinary stock");
                    Need(!o.state.searched&&o.state.open==f.state.open&&g.changes.Contains(o.state),"seed writes actual finite unknown inventory");
                    signature.Append(h.id).Append(':').Append(f.id).Append(';');count++;homes.Add(h.id);
                }
                Need(homes.Count==10&&count>=10&&count<=30&&g.bag.Load==basis.bag.Load&&g.Stage==basis.Stage,"bounded safe seeded home changes");
                return signature.ToString();
            }
            string one=Fingerprint(123456,SurvivorOrigin.Morgan);
            Need(one==Fingerprint(123456,SurvivorOrigin.ClinicAide),"same code yields same real stock across origins");
            Need(one!=Fingerprint(654321,SurvivorOrigin.Morgan),"different codes vary actual stock");
            Fingerprint(999999,SurvivorOrigin.Morgan);
            Need(ChallengeStarts.LayoutCode(-1)==0&&ChallengeStarts.LayoutCode(1000000)==999999,"safe seed bounds");
            Need(classic.scavengedLayoutCode==0,"legacy classic default");
            Console.WriteLine("Scavenged homes: all six actual origins, ten ordinary homes, no unique/story/starting stocks, durable finite changes passed");
        }
    }
}
