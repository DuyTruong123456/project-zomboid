using System;

namespace Greywood
{
    public static class CrowRoosts
    {
        public const float FlightSeconds=2.8f;
        public readonly struct Roost
        {
            public readonly float x,z;
            public readonly string name;
            public Roost(float x,float z,string name){this.x=x;this.z=z;this.name=name;}
        }
        public static readonly Roost[] All={
            new(-121.1f,66.8f,"Alderbreak trail"),
            new(-132.6f,72.25f,"Reedwater bank"),
            new(46.5f,32f,"Mercy approach"),
            new(-14.5f,-89f,"Police yard")
        };
    }
    public sealed partial class Expedition
    {
        [NonSerialized] readonly float[] crowFlight=new float[CrowRoosts.All.Length];
        [NonSerialized] readonly float[] crowRest=new float[CrowRoosts.All.Length];
        [NonSerialized] readonly float[] crowDX=new float[CrowRoosts.All.Length];
        [NonSerialized] readonly float[] crowDZ=new float[CrowRoosts.All.Length];
        public float CrowFlight(int i)=>crowFlight[i];
        public (float x,float z) CrowHeading(int i)=>(crowDX[i],crowDZ[i]);
        public bool CrowPerched(int i)=>level==0 && !Night && !Raining && crowRest[i]<=0 && crowFlight[i]<=0;
        void ScatterCrows(int i,float x,float z)
        {
            var a=CrowRoosts.All[i];
            if(!CrowPerched(i) || Range(a.x,a.z)>24)return;
            float dx=a.x-x,dz=a.z-z,len=Distance(x,z,a.x,a.z);
            if(len<.2f){dx=i%2==0?.82f:-.82f;dz=.57f;len=1;}
            crowDX[i]=dx/len;crowDZ[i]=dz/len;
            crowFlight[i]=CrowRoosts.FlightSeconds;crowRest[i]=14+3*i;
            Sound?.Invoke("crow",a.x,a.z);
        }
        void CrowNoise(float x,float z,float loudness)
        {
            if(level!=0 || Night || Raining || loudness<8)return;
            for(int i=0;i<CrowRoosts.All.Length;i++)
            {
                var a=CrowRoosts.All[i];
                float gap=Distance(x,z,a.x,a.z);
                if(gap>Math.Min(13,loudness*.62f))continue;
                if(loudness<20 && !Clear(x,z,a.x,a.z))continue;
                ScatterCrows(i,x,z);
            }
        }
        void CrowStep(float dt)
        {
            if(dt<=0)return;
            for(int i=0;i<CrowRoosts.All.Length;i++)
            {
                var a=CrowRoosts.All[i];
                crowFlight[i]=Math.Max(0,crowFlight[i]-dt);
                if(level!=0 || Range(a.x,a.z)>24)
                {
                    crowRest[i]=Math.Max(0,crowRest[i]-dt);continue;
                }
                if(Night || Raining)continue;
                if(crowRest[i]>0)
                {
                    // Don't reappear in a spectator's face or beside a resident infected.
                    if(Range(a.x,a.z)>7 && !enemies.Exists(e=>e.hp>0 && !e.zooHealthy && e.level==0 &&
                        Distance(e.x,e.z,a.x,a.z)<4))
                        crowRest[i]=Math.Max(0,crowRest[i]-dt);
                    continue;
                }
                if(Range(a.x,a.z)<2.75f && Clear(X,Z,a.x,a.z)){ScatterCrows(i,X,Z);continue;}
                foreach(var e in enemies)
                    if(e.hp>0 && !e.zooHealthy && e.level==0 && !e.Hidden &&
                       Distance(e.x,e.z,a.x,a.z)<3.15f && Clear(e.x,e.z,a.x,a.z))
                    {ScatterCrows(i,e.x,e.z);break;}
            }
        }
    }
}
