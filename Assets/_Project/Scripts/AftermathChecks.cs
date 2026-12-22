using System;
using System.Linq;

namespace Greywood
{
    public static class AftermathChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Aftermath: "+why);}
        public static Expedition Scene(out Infected feeder,out AftermathBody body)
        {
            var g=new Expedition{Open=true,scares=false,silence=999,minutes=720};
            for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
            g.EnableAftermath();
            foreach(var b in g.aftermathBodies)
            {
                if(!AftermathAppearance.AuthoredDamage(b.id))continue;
                for(int k=0;k<24;k++)
                {
                    float a=k*(float)Math.PI/12;
                    g.X=g.CameraX=b.TorsoX+11*(float)Math.Cos(a);g.Z=g.CameraZ=b.TorsoZ+11*(float)Math.Sin(a);
                    g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                    if(g.obstacles.Exists(o=>o.Overlaps(g.X,g.Z)||o.Overlaps(b.TorsoX,b.TorsoZ))||!g.VisibleAt(b.x,b.z))continue;
                    for(int j=0;j<16;j++)
                    {
                        float f=j*(float)Math.PI/8,x=b.TorsoX+.83f*(float)Math.Cos(f),z=b.TorsoZ+.83f*(float)Math.Sin(f);
                        if(g.Range(x,z)<8.5f||g.obstacles.Exists(o=>o.Overlaps(x,z))||!g.Clear(x,z,b.TorsoX,b.TorsoZ,movement:true,padding:.025f))continue;
                        feeder=new Infected(1001,x,z);g.enemies.Add(feeder);g.scares=true;body=b;return g;
                    }
                }
            }
            throw new Exception("No actual authored corpse accessible from an outside free camera position");
        }
        public static void Run()
        {
            var g=Scene(out var e,out var b);
            Need(g.aftermathVersion==Expedition.AftermathLayoutVersion&&g.aftermathBodies.Count>=5&&g.aftermathBodies.Count<=Expedition.MaxAftermathBodies,"finite actual site bodies");
            var sites=g.aftermathBodies.Select(x=>x.site).Distinct().Count();
            Need(sites==g.aftermathBodies.Count&&g.aftermathBodies.Select(x=>x.id).Distinct().Count()==sites,"stable unique identities and sites");
            foreach(var corpse in g.aftermathBodies)
            {
                var h=g.ByKey(corpse.site);Need(h!=null&&!h.Contains(corpse.x,corpse.z)&&!g.PondWet(corpse.x,corpse.z),"actual landmark placement");
            }
            string layout=String.Join("|",g.aftermathBodies.Select(x=>$"{x.id}:{x.x}:{x.z}:{x.yaw}"));g.EnableAftermath();
            Need(layout==String.Join("|",g.aftermathBodies.Select(x=>$"{x.id}:{x.x}:{x.z}:{x.yaw}")),"no duplicate authored bodies");
            int hp=e.hp,kills=g.kills,stock=g.bag.Count(Item.Food),noise=0;g.Sound=(a,x,z)=>noise++;
            float playerHp=g.health;
            for(int j=0;j<120&&!e.Feeding;j++)g.Think(.05f,true);
            Need(e.Feeding&&e.feedingAuthored&&e.feedingId==b.id&&Expedition.Distance(e.x,e.z,b.TorsoX,b.TorsoZ)>.62f,"actual local authored body feeding");
            Need(e.hp==hp&&g.kills==kills&&g.health==playerHp&&g.bag.Count(Item.Food)==stock&&noise==0,"does not grant healing, rewards, harm or sound");
            g.Noise(e.x+1,e.z,8,"clatter");
            Need(!e.Feeding&&e.feeding==FeedingPhase.None&&e.intent==Intent.Investigate,"real accepted noise immediately interrupts");
            g=Scene(out e,out b);g.Think(.05f,true);Need(e.Feeding,"eligible local body");
            g.difficulty=Expedition.BabyDifficulty;float ex=e.x,ez=e.z;
            for(int j=0;j<20;j++)g.Think(.05f,true);
            Need(e.feeding==FeedingPhase.None&&e.x==ex&&e.z==ez,"Baby stays passive, stationary");
            g=Scene(out e,out b);g.Think(.05f,true);Need(e.Feeding,"target before removal");
            g.aftermathBodies.Remove(b);g.Think(.05f,true);
            Need(e.feeding==FeedingPhase.None,"missing corpse interrupts; no ghost coordinate");
            g=Scene(out e,out b);g.Think(.05f,true);
            g.X=e.x-.45f;g.Z=e.z;g.Refresh(true);g.Think(.05f,false);
            Need(e.feeding==FeedingPhase.None&&e.intent==Intent.Hunt,"real visible threat preempts feeding");
            // An actual ordinary deceased infected can be inspected by the same
            // rule without changing its health, original corpse ID or timer.
            g=Scene(out e,out b);g.aftermathBodies.Clear();
            var deceased=new Infected(1002,b.TorsoX,b.TorsoZ){hp=0,intent=Intent.Dead,ambientRespawnDue=9000,ambientRespawnGeneration=2};
            g.enemies.Add(deceased);g.Think(.05f,true);
            Need(e.Feeding&&!e.feedingAuthored&&e.feedingId==deceased.id&&deceased.hp==0&&deceased.ambientRespawnDue==9000,"actual established corpse and existing renewal timeline");
            deceased.hp=65;g.Think(.05f,true);Need(!e.Feeding,"no feeding on a renewed living actor");
            Need(AftermathAppearance.Detail(2,true)==GoreDetail.Limited&&AftermathAppearance.Detail(-9,false)==GoreDetail.Off&&
                !AftermathAppearance.GroundStain(GoreDetail.Off)&&!AftermathAppearance.ExtraDamage(GoreDetail.Limited),"visual accessibility only");
            Need(AftermathAppearance.CorpseRelief(GoreDetail.Full,true,true,false,b.id)&&
                !AftermathAppearance.CorpseRelief(GoreDetail.Full,false,true,true,b.id)&&
                !AftermathAppearance.CorpseRelief(GoreDetail.Full,true,false,false,1001)&&
                AftermathAppearance.CorpseRelief(GoreDetail.Full,true,false,true,1001)&&
                !AftermathAppearance.CorpseRelief(GoreDetail.Off,true,true,true,b.id)&&
                !AftermathAppearance.CorpseRelief(GoreDetail.Limited,true,true,true,b.id),"stylized under-clothing damage strictly gated to eligible dead bodies at Full");
            Console.WriteLine("Aftermath: finite stable layout, existing bodies, feeding, real cue/threat/Baby interruption, no damage/reward/sound and visual accessibility verified.");
        }
    }
}
