using System;
using System.Collections.Generic;
namespace Greywood
{
    [Serializable] public sealed class Blaze
    {
        public float x,z,intensity,age;
        public int building,car;
        public bool charred;
        public bool Active=>!charred && intensity>0;
    }
    public sealed partial class Expedition
    {
        public List<Blaze> fires=new(){
            new(){x=9.66f,z=-9,car=3,intensity=.92f},
            new(){x=-2.89f,z=11.54f,building=81,intensity=.69f},
            new(){x=-2.89f,z=12.83f,building=81},
            new(){x=-16,z=-9.4f,charred=true},StationBlaze()
        };
        public float smokeDose;
        public bool FireNear(float a,float b,float radius)
        {
            if(level!=0)return false;
            foreach(var f in fires)if(f.Active && Distance(a,b,f.x,f.z)<radius)return true;
            return false;
        }
        public Blaze ReachFire()
        {
            if(driver!=0 || level!=0)return null;
            Blaze target=null;float best=3.1f;
            foreach(var f in fires)if(f.Active && Range(f.x,f.z)<best && (f.building==0 || inside?.id==f.building))
            {best=Range(f.x,f.z);target=f;}
            return target;
        }
        public void Douse()
        {
            var f=ReachFire();if(f==null)return;
            if(camp.jug>0)camp.jug--;
            else if(!bag.Take(Item.Water)){Tell("Fill the jug or bring a water bottle");return;}
            f.intensity=Math.Max(0,f.intensity-.55f);Sound?.Invoke("pour",f.x,f.z);
            if(f.intensity<=0){f.charred=true;Tell("Fire out • check adjacent fuel");}
            else Tell("Fire reduced • use another litre");
        }
        void Heat(float minutesPassed)
        {
            bool breathing=false;
            foreach(var f in fires)
            {
                if(!f.Active)continue;
                f.age+=minutesPassed;
                if(f.building==81 && f.age>=45 && f.intensity>.6f && !fires[2].charred && fires[2].age==0)
                {
                    fires[2].intensity=.56f;
                    var crate=ByKey(81).Find(Fixture.Box);
                    if(!crate.state.removed){crate.state.stock=0;crate.state.condition=0;crate.state.broken=true;Changed(crate);}
                }
                if(f.age>180)f.intensity=Math.Max(0,f.intensity-minutesPassed*(Raining && f.car!=0?.009f:.003f));
                if(f.intensity<=0){f.charred=true;continue;}
                if(level!=0 || Range(f.x,f.z)>23)continue;
                float distance=Range(f.x,f.z);
                if(distance<3.3f && (f.building==0 || inside?.id==f.building))
                {
                    breathing=true;smokeDose=Math.Min(100,smokeDose+minutesPassed*f.intensity*2.5f);
                    if(distance<1.34f || smokeDose>60)
                    {
                        health=Math.Max(0,health-minutesPassed*f.intensity*(distance<1.34f?4:1));
                        damageFlash=.15f;
                    }
                }
                foreach(var e in enemies)if(e.level==0 && e.hp>0 && Distance(e.x,e.z,f.x,f.z)<1.28f)e.burning=4;
            }
            if(!breathing)smokeDose=Math.Max(0,smokeDose-minutesPassed*1.5f);
        }
        // Match resident emergency heat avoidance and navigation margins.
        // No change to player heat/smoke damage or the real active blaze list.
        const float ResidentHeatRadius=2.85f,ResidentHeatPlan=2.95f;
        static float BlazeSegmentGap(Blaze f,float x,float z,float a,float b)
        {
            float dx=a-x,dz=b-z,len=dx*dx+dz*dz;
            float t=len<.000001f?0:Math.Max(0,Math.Min(1,((f.x-x)*dx+(f.z-z)*dz)/len));
            return Distance(x+dx*t,z+dz*t,f.x,f.z);
        }
        bool HeatOnRoute(float x,float z,float a,float b,float radius=2.75f)
        {
            if(Distance(x,z,a,b)<.001f)return false;
            foreach(var f in fires)if(f.Active&&BlazeSegmentGap(f,x,z,a,b)<radius)return true;
            return false;
        }
        bool ResidentHeatStep(Resident p,float x,float z)
        {
            if(p.level!=0)return true;
            foreach(var f in fires)if(f.Active)
            {
                float before=p.Gap(f.x,f.z);
                if(before<ResidentHeatRadius)
                {
                    // An actor already in danger may leave it, but never
                    // voluntarily move deeper or enter an additional blaze.
                    if(BlazeSegmentGap(f,p.x,p.z,x,z)<before-.0001f)return false;
                }
                else if(BlazeSegmentGap(f,p.x,p.z,x,z)<ResidentHeatRadius)return false;
            }
            return true;
        }
        float ClosestBlazeGap(float x,float z)
        {
            float gap=float.PositiveInfinity;
            foreach(var f in fires)if(f.Active)gap=Math.Min(gap,Distance(x,z,f.x,f.z));
            return gap;
        }
        bool EscapeHeat(Resident p,float dt)
        {
            if(!FireNear(p.x,p.z,ResidentHeatRadius))return false;
            p.activity="Escaping heat";p.task=0;
            float step=dt*3,best=ClosestBlazeGap(p.x,p.z),tx=p.x,tz=p.z;
            for(int i=0;i<16;i++)
            {
                float angle=i*(float)Math.PI/8;
                float x=p.x+step*(float)Math.Cos(angle),z=p.z+step*(float)Math.Sin(angle);
                if(!Free(x,z)||!Clear(p.x,p.z,x,z,movement:true,padding:.28f)||
                   (Car?.Contains(x,z,.44f)??false)||!ResidentHeatStep(p,x,z))continue;
                float gap=ClosestBlazeGap(x,z);
                if(gap>best+.0001f){best=gap;tx=x;tz=z;}
            }
            // If no physically legal outward step exists, retain the current
            // location rather than clipping a wall or choosing deeper heat.
            p.faceX=tx-p.x;p.faceZ=tz-p.z;p.x=tx;p.z=tz;return true;
        }
    }
}
