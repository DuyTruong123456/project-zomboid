using System;
namespace Greywood
{
    public static class OrchardFruit
    {
        public const int Count=3;
        public const float TreeX=-54;
        public static float TreeZ(int i)=>-64+i*4;
        public static int Task=>ForestGoods.RestTask+2;
    }
    public sealed partial class Expedition
    {
        public const float AppleLifetime=4320;
        public int[] appleReady=new int[OrchardFruit.Count];
        public bool AppleAvailable(int i)=>i>=0&&i<OrchardFruit.Count&&appleReady!=null&&i<appleReady.Length&&day>=appleReady[i];
        public bool OrchardGathering=>ForestBusy && forestTask>=OrchardFruit.Task && forestTask<OrchardFruit.Task+OrchardFruit.Count;
        void RestoreOrchardFruit()
        {
            if(appleReady==null)appleReady=new int[OrchardFruit.Count];
            if(appleReady.Length!=OrchardFruit.Count)Array.Resize(ref appleReady,OrchardFruit.Count);
            for(int i=0;i<appleReady.Length;i++)if(appleReady[i]<0)appleReady[i]=0;
        }
        int OrchardNear()
        {
            if(level!=0||driver!=0||inside!=null||Range(OrchardFruit.TreeX,-60)>8)return -1;
            int best=-1;float gap=1.36f;
            for(int i=0;i<OrchardFruit.Count;i++)
                for(int side=-1;side<=1;side+=2)
                {
                    float x=OrchardFruit.TreeX+side*.89f,z=OrchardFruit.TreeZ(i),d=Range(x,z);
                    if(d<gap&&Clear(X,Z,x,z)){gap=d;best=i;}
                }
            return best;
        }
        bool AppleTask(int id)=>id>=OrchardFruit.Task&&id<OrchardFruit.Task+OrchardFruit.Count;
        void LandApples(int index)
        {
            if(!AppleAvailable(index)){Tell("Picked clean • try another day");return;}
            if(!bag.AddApple(MealNow+AppleLifetime,2)){Tell("Pack full • apples left on tree");return;}
            appleReady[index]=day+2;GainSkill(PlayerSkill.Trailcraft,1);Noise(X,Z,5,"rustle");Tell("Picked two apples");
        }
    }
}

