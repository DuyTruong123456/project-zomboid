using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Low land near the pond and farm collects predictable morning mist. No
        // per-save random roll: a resumed game keeps the same weather.
        public float MistAt(float x,float z)
        {
            float morning=Math.Max(0,Math.Min(1,Math.Min((minutes-285)/65,(515-minutes)/105)));
            if(morning<=0)return 0;
            float pond=Math.Max(0,Math.Min(1,(27-Distance(x,z,Reedwater.X,Reedwater.Z))/12));
            float farms=.63f*Math.Max(0,Math.Min(1,(25-Distance(x,z,-45,-60))/12));
            return morning*Math.Max(pond,farms)*(Raining?.72f:1)*(day%3==0?.77f:1);
        }
        public float Mist=>level==0&&!Indoors?MistAt(X,Z):0;
        public float MistSight(float x,float z)=>1-.29f*Math.Max(Mist,MistAt(x,z));
    }
}

