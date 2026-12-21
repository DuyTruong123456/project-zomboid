using System;
namespace Greywood
{
    public sealed partial class Infected
    {
        public float shadeRecoil,shadeCooldown;
        [NonSerialized] public bool shadeProwl;
        public bool ShadeShield=>variant==InfectedVariant.Shade&&shadeRecoil>0;
        public void RestoreShade()
        {
            shadeProwl=false;
            if(variant!=InfectedVariant.Shade||!(shadeRecoil>=0&&shadeRecoil<=.72f))shadeRecoil=0;
            if(variant!=InfectedVariant.Shade||!(shadeCooldown>=0&&shadeCooldown<=4.5f))shadeCooldown=0;
        }
    }
    public sealed partial class Expedition
    {
        public const int ShadeEncounter=16479;
        public bool ShadeDark=>Night||Dusk||inside!=null&&!inside.Power;
        bool ShadeReaction(Infected e,float dt,float range)
        {
            if(e.variant!=InfectedVariant.Shade)return false;
            e.shadeCooldown=Math.Max(0,e.shadeCooldown-dt);e.shadeProwl=false;
            if(e.crawler||!ShadeDark){e.shadeRecoil=0;return false;}
            float dx=e.x-X,dz=e.z-Z,dot=(dx*FaceX+dz*FaceZ)/Math.Max(.01f,range);
            bool beam=flashlight&&battery>0&&driver==0&&range<7.2f&&dot>.84f&&VisualClear(X,Z,e.x,e.z);
            if(beam&&e.shadeCooldown<=0&&e.shadeRecoil<=0&&e.stagger<=0)
            {
                e.shadeRecoil=.72f;e.shadeCooldown=4.5f;e.wind=0;e.intent=Intent.Hunt;
                e.tx=X;e.tz=Z;e.memory=5;e.ResetSweep();Sound?.Invoke("shade",e.x,e.z);
            }
            if(e.shadeRecoil>0)
            {
                e.shadeRecoil=Math.Max(0,e.shadeRecoil-dt);e.wind=0;e.cooldown=Math.Max(e.cooldown,.26f);
                // Shield the face and back away briefly, never through a wall.
                float k=dt*1.72f/Math.Max(.01f,range);
                if(Free(e.x+dx*k,e.z))e.x+=dx*k;
                if(Free(e.x,e.z+dz*k))e.z+=dz*k;
                e.FaceCue(X-e.x,Z-e.z);return true;
            }
            e.shadeProwl=e.intent==Intent.Hunt&&range>1.55f&&range<6.8f&&dot<.12f&&!beam;
            return false;
        }
        void ShadeTravel()
        {
            if(level!=0||inside!=null||!scares||!ShadeDark||surveyed.Contains(ShadeEncounter)||enemies.Count>508||Range(Reedwater.CabinX,Reedwater.CabinZ)>32)return;
            // Only spawn the extra dusk encounter on an actual clear, unobserved woodland approach.
            foreach(var center in new (float x,float z)[]{(-127.8f,74.4f),(-135.9f,75.9f),(-119.7f,70.2f),(-138.5f,81.2f)})
            {
                for(int n=0;n<20;n++)
                {
                    float a=n*2.399963f,r=n==0?0:.35f+n*.085f;
                    float x=center.x+r*(float)Math.Cos(a),z=center.z+r*(float)Math.Sin(a);
                    float range=Range(x,z);
                    if(range<14||range>27||!Free(x,z)||enemies.Exists(e=>e.hp>0&&e.level==0&&Distance(e.x,e.z,x,z)<1.25f))continue;
                    if(nearby.Exists(h=>h.Contains(x,z)))continue;
                    surveyed.Add(ShadeEncounter);enemies.Add(Infected.Wild(16470,x,z,InfectedVariant.Shade));return;
                }
            }
        }
    }
}

