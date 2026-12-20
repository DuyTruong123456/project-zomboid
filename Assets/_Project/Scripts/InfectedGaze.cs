using System;
namespace Greywood
{
    public sealed partial class Infected
    {
        // A world-space facing direction is durable: a load must not turn a walker around.
        public float gazeX,gazeZ;
        public void EnsureGaze()
        {
            float length=Expedition.Distance(gazeX,gazeZ,0,0);
            if(!(length>.01f&&length<10))
            {
                double a=id*79.0*Math.PI/180;
                gazeX=(float)Math.Sin(a);gazeZ=(float)Math.Cos(a);
            }
            else if(length<.99f||length>1.01f){gazeX/=length;gazeZ/=length;}
        }
        public void FaceCue(float x,float z)
        {
            float length=Expedition.Distance(x,z,0,0);
            if(length<=.03f)return;
            gazeX=x/length;gazeZ=z/length;
        }
        public bool SeesQuietApproach(float dx,float dz,float range)
        {
            if(range<1.60f || intent==Intent.Hunt || !FieldSearch)return true;
            EnsureGaze();
            float dot=(dx*gazeX+dz*gazeZ)/Math.Max(.01f,range);
            // A quiet crouched silhouette is noticeable in the forward arc; peripheral
            // movement is visible closer in, but rear approaches need a sound or proximity.
            return dot>=.22f || dot>=-.30f && range<2.55f;
        }
    }
}

