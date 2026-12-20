using System;
namespace Greywood
{
    public sealed partial class Infected
    {
        public bool MireInShallows=>variant==InfectedVariant.MireCrawler&&level==0&&Reedwater.Wet(x,z);
        public float MireCrawlSpeed=>MireInShallows?1.72f:.64f;
    }
    public sealed partial class Expedition
    {
        public const int MireEncounter=16037;
        void MireTravel()
        {
            if(level!=0||inside!=null||!scares||surveyed.Contains(MireEncounter)||Range(Reedwater.X,Reedwater.Z)>20||enemies.Count>508)return;
            // A separate bounded reed-bed encounter, without changing the five
            // original woodland infected or adding an actor at the player's feet.
            for(int i=0;i<72;i++)
            {
                double a=i*2.399963;float fraction=.87f+.045f*(i%3);
                float x=Reedwater.X+Reedwater.RX*fraction*(float)Math.Cos(a);
                float z=Reedwater.Z+Reedwater.RZ*fraction*(float)Math.Sin(a);
                float range=Range(x,z);
                if(range<14||range>28||!PondWet(x,z)||Reedwater.Shore(x,z)<Reedwater.DeepEdge+.055f||
                    !Free(x,z)||enemies.Exists(e=>e.hp>0&&e.level==0&&Distance(x,z,e.x,e.z)<1.15f))continue;
                surveyed.Add(MireEncounter);enemies.Add(Infected.Wild(16036,x,z,InfectedVariant.MireCrawler));return;
            }
        }
    }
}

