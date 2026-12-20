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
        bool HeatOnRoute(float x,float z,float a,float b)
        {
            float dx=a-x,dz=b-z,len=dx*dx+dz*dz;
            if(len<.001f)return false;
            foreach(var f in fires)if(f.Active)
            {
                float t=Math.Max(0,Math.Min(1,((f.x-x)*dx+(f.z-z)*dz)/len));
                if(Distance(x+dx*t,z+dz*t,f.x,f.z)<2.75f)return true;
            }
            return false;
        }
        bool EscapeHeat(Resident p,float dt)
        {
            if(!FireNear(p.x,p.z,2.85f))return false;
            p.activity="Escaping heat";p.task=0;
            float best=0,dx=0,dz=0;
            for(int i=0;i<12;i++)
            {
                float a=(float)Math.Cos(i*.523599f),b=(float)Math.Sin(i*.523599f);
                if(!Free(p.x+a*.42f,p.z+b*.42f))continue;
                float gap=10;
                foreach(var f in fires)if(f.Active)gap=Math.Min(gap,Distance(p.x+a,p.z+b,f.x,f.z));
                if(gap>best){best=gap;dx=a;dz=b;}
            }
            p.x+=dx*dt*3;p.z+=dz*dt*3;
            return true;
        }
    }
}
