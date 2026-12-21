using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        const float InfectedSpacing=.67f;
        // Eight stable opposite directions. Exact overlaps are real gameplay
        // positions, not just a visual artifact; resolve them without jitter,
        // teleporting, randomness, or an independent destination.
        static void OverlapAxis(int first,int second,bool firstBeforeSecond,out float x,out float z)
        {
            uint hash=unchecked((uint)Math.Min(first,second)*0x9e3779b9u ^ (uint)Math.Max(first,second)*0x85ebca6bu);
            hash^=hash>>16;
            const float diagonal=.70710678f;
            (x,z)=(hash&7u) switch
            {
                0=>(1f,0f),1=>(diagonal,diagonal),2=>(0f,1f),3=>(-diagonal,diagonal),
                4=>(-1f,0f),5=>(-diagonal,-diagonal),6=>(0f,-1f),_=>(diagonal,-diagonal)
            };
            if(first>second || first==second&&!firstBeforeSecond){x=-x;z=-z;}
        }

        // This runs only in the ordinary humanoid locomotion branch: attacks,
        // wind-up, siege, pinned, stationary or stair motion remain independent.
        // Separation is steering paid for from that actor's already-computed
        // step, including its actual injury, weather and locomotion modifiers.
        void SteerInfectedCrowd(Infected actor,float dt,ref float dx,ref float dz)
        {
            float budgetSquared=dx*dx+dz*dz;
            if(!(budgetSquared>1e-10f) || dt<=0)return;
            float spaceSquared=InfectedSpacing*InfectedSpacing;
            float repelX=0,repelZ=0;
            bool contact=false;
            for(int i=0;i<enemies.Count;i++)
            {
                var other=enemies[i];
                if(other==actor || other.level!=actor.level || other.hp<=0 || other.stair.InFlight)continue;
                float x=actor.x-other.x,z=actor.z-other.z;
                float squared=x*x+z*z;
                if(!(squared<spaceSquared))continue;
                contact=true;
                float gap;
                if(squared<=1e-6f)
                {
                    // Stable pair ordering handles exact overlap. IDs are
                    // ordinarily unique; list order is only a duplicate-ID fallback.
                    OverlapAxis(actor.id,other.id,actor.id!=other.id||enemies.IndexOf(actor)<i,out x,out z);
                    gap=0;
                }
                else
                {
                    gap=(float)Math.Sqrt(squared);x/=gap;z/=gap;
                }
                float pressure=dt*4*(InfectedSpacing-gap);
                repelX+=x*pressure;repelZ+=z*pressure;
            }
            if(!contact)return;
            float budget=(float)Math.Sqrt(budgetSquared),forwardX=dx/budget,forwardZ=dz/budget;
            float repelSquared=repelX*repelX+repelZ*repelZ;
            // A dense cluster cannot sum dozens of pushes into a launch.
            if(repelSquared>budgetSquared)
            {
                float scale=budget/(float)Math.Sqrt(repelSquared);
                repelX*=scale;repelZ*=scale;
            }
            // Queue behind another body if needed, but maintain at least a
            // little forward intent. Collision may still stop that step.
            float along=repelX*forwardX+repelZ*forwardZ;
            if(along<-.72f*budget)
            {
                float correct=-.72f*budget-along;
                repelX+=forwardX*correct;repelZ+=forwardZ*correct;
            }
            dx+=repelX;dz+=repelZ;
            float finalSquared=dx*dx+dz*dz;
            if(finalSquared>budgetSquared)
            {
                float scale=budget/(float)Math.Sqrt(finalSquared);dx*=scale;dz*=scale;
            }
        }
    }
}
