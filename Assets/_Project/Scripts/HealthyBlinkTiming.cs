using System;
namespace Greywood
{
    // Visual-only deterministic timing. Each healthy actor's actual eyelids
    // blink irregularly, with a short closure and occasional natural double
    // blink. No shared random, save field, stats, dialogue or simulation effect.
    public static class HealthyBlinkTiming
    {
        public const string Shape="Face_Blink";
        public const float Window=4.8f;
        static uint Hash(int id,int cycle)
        {
            unchecked
            {
                uint n=(uint)id*0x9e3779b9u+(uint)cycle*0x85ebca6bu+0x5bd1e995u;
                n^=n>>16;n*=0x7feb352du;n^=n>>15;n*=0x846ca68bu;return n^(n>>16);
            }
        }
        static float Smooth(float v){v=Math.Max(0,Math.Min(1,v));return v*v*(3-2*v);}
        static float Pulse(float t,float duration)
        {
            if(t<0||t>=duration)return 0;
            float p=t/duration;
            if(p<.36f)return Smooth(p/.36f);
            if(p<.52f)return 1;
            return 1-Smooth((p-.52f)/.48f);
        }
        public static float Sample(int id,float seconds)
        {
            if(float.IsNaN(seconds)||float.IsInfinity(seconds)||seconds<0)return 0;
            // Float precision is plenty for the active session; wrapping at
            // a distant deterministic window avoids integer overflow.
            seconds%=Window*100000;
            int cycle=(int)(seconds/Window);float t=seconds-cycle*Window;
            uint h=Hash(id,cycle);
            float start=1.10f+(h&0xffff)/65535f*2.15f;
            float duration=.18f+((h>>16)&255)/255f*.055f;
            float primary=Pulse(t-start,duration);
            if((h>>28)==0)primary=Math.Max(primary,Pulse(t-start-duration-.12f,duration*.92f));
            return primary;
        }
    }
}
