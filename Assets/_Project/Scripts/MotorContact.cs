using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        void Bumper(Vehicle v)
        {
            float speed=Math.Abs(v.speed);if(speed==0)return;
            foreach(var e in enemies)
            {
                if(e.level!=0 || e.hp<=0 || e.prone>0 || Math.Abs(e.x-X)>4 || Math.Abs(e.z-Z)>4 || !v.Contains(e.x,e.z,.24f))continue;
                float side=v.Side(e.x,e.z),ahead=v.Front(e.x,e.z)*Math.Sign(v.speed);
                if(ahead<0 && Math.Abs(side)>.6f)continue;
                // A second push can pin a staggered target before its hit cooldown ends.
                bool pinned=ahead>=0 && ahead<v.Spec.length*.5f-.08f;
                if(e.struck>0 && !pinned)continue;
                e.struck=.85f;e.wind=0;e.stagger=Math.Min(1.4f,.32f+speed*.09f);
                bool down=pinned || speed>=3 || e.crawler || e.Hidden;
                if(e.Hidden)e.injury=Affliction.Normal;
                if(down)
                {
                    e.prone=1.7f;e.axisX=v.Cos;e.axisZ=-v.Sin;
                }
                float impulse=down?Math.Min(3,speed*.24f):speed*.84f,sign=side>=0?1:-1;
                e.throwX=v.Sin*Math.Sign(v.speed)*impulse+v.Cos*sign*(down?.24f:2);
                e.throwZ=v.Cos*Math.Sign(v.speed)*impulse-v.Sin*sign*(down?.24f:2);
                int damage=(int)(speed*(speed<3?3:8)*v.Spec.mass/1290);
                e.hp-=damage;
                e.impulseX=v.Sin*Math.Sign(v.speed);e.impulseZ=v.Cos*Math.Sign(v.speed);
                if(speed>9)e.Sever(side>0?4:8);
                if(e.hp<=0){e.intent=Intent.Dead;if(e.wildDeer)WildDeerDied(e);else kills++;RecordAmbientDeath(e);}
                else e.limp=2.2f;
                float loss=(e.brute?170:73)/v.Spec.mass;
                v.speed*=1-loss;
                if(speed>=.65f)WearCar(v,CarPart.Body,Math.Max(1,(int)(speed*.35f/v.Spec.armor)));
                WearCar(v,CarPart.Engine,(int)(speed*.14f/v.Spec.armor));
                v.bump=.22f;Sound?.Invoke("hit",e.x,e.z);
            }
        }
        // Each tire samples a rounded, grounded torso. Hold contact through a stop,
        // and release only once the tire clears it so reverse crossings count again.
        void Suspension(Vehicle v,float dt)
        {
            if(v.rise==null)v.rise=new float[4];
            Array.Clear(v.rise,0,4);
            float track=v.Spec.width*.46f,axle=v.Spec.wheelbase*.5f;
            float sn=v.Sin,cs=v.Cos;
            foreach(var e in enemies)
            {
                if(e.level!=0 || Math.Abs(e.x-X)>4 || Math.Abs(e.z-Z)>4 || e.hp>0 && e.prone<=0 && !e.crawler)
                {e.wheels=0;continue;}
                float ux=e.axisX,uz=e.axisZ;
                if(ux==0 && uz==0){ux=1;}
                int mask=0;
                for(int i=0;i<4;i++)
                {
                    float lat=i%2==0?-track:track,fwd=i<2?axle:-axle;
                    float dx=X+lat*cs+fwd*sn-e.x,dz=Z-lat*sn+fwd*cs-e.z;
                    float along=Math.Max(-.68f,Math.Min(.68f,dx*ux+dz*uz));
                    dx-=along*ux;dz-=along*uz;
                    float curve=1-(dx*dx+dz*dz)/.24f;
                    if(curve<=0)continue;
                    float height=(e.brute?.275f:.217f)*(1-.57f*Math.Abs(along));
                    v.rise[i]=Math.Max(v.rise[i],curve*height);
                    mask|=1<<i;
                }
                if((mask & ~e.wheels)!=0 && Math.Abs(v.speed)>.22f)
                {
                    if(Math.Abs(v.speed)>7)e.Sever(v.Side(e.x,e.z)>0?1:2);
                    if(e.hp>0)
                    {
                        e.hp-=(int)((21+Math.Abs(v.speed)*5)*v.Spec.mass/1290);
                        if(e.hp<=0){e.intent=Intent.Dead;if(e.wildDeer)WildDeerDied(e);else kills++;RecordAmbientDeath(e);}else e.prone=2;
                    }
                    v.speed=Towards(v.speed,0,.22f*1290/v.Spec.mass);
                    Sound?.Invoke("thump",e.x,e.z);
                }
                e.wheels=mask;
            }
            float front=(v.rise[0]+v.rise[1])*.5f,rear=(v.rise[2]+v.rise[3])*.5f;
            float stiffness=290+v.parts[5]*1.1f;
            v.vertical+=((.5f*(front+rear)-v.heave)*stiffness-v.vertical*24)*dt;
            v.heave+=v.vertical*dt;
            v.bodyPitch+=((rear-front)*57/v.Spec.wheelbase-v.bodyPitch)*dt*19;
            v.bodyRoll+=((v.rise[1]+v.rise[3]-v.rise[0]-v.rise[2])*14/track-v.bodyRoll)*dt*17;
        }
        void Knockback(Infected e,float dt)
        {
            int n=Math.Max(1,(int)Math.Ceiling(dt*60));
            for(int i=0;i<n;i++)
            {
                float a=e.x+e.throwX*dt/n,b=e.z+e.throwZ*dt/n;
                if(Free(a,b)){e.x=a;e.z=b;}else{e.throwX=e.throwZ=0;break;}
            }
            float slow=(float)Math.Exp(-4*dt);
            e.throwX*=slow;e.throwZ*=slow;e.struck=Math.Max(0,e.struck-dt);
        }
        bool Siege(Vehicle v,Infected e)
        {
            if(BabyPassive(e)||e.prone>0 || !v.Contains(e.x,e.z,.48f) || !Clear(X,Z,e.x,e.z))return false;
            e.tx=X;e.tz=Z;e.intent=Intent.Hunt;e.memory=4;e.wind=0;
            if(Math.Abs(v.speed)>2 || e.cooldown>0)return true;
            e.cooldown=e.runner?1.05f:1.56f;
            int force=e.brute?30:14;
            if(v.parts[7]>0 && v.parts[8]>0)
            {
                WearCar(v,CarPart.Windows,(int)(force/v.Spec.armor));
                WearCar(v,CarPart.Doors,force/4);
                Sound?.Invoke(v.parts[7]==0?"glass":"knock",e.x,e.z);
                if(v.parts[7]==0)Tell("Windows smashed • drive away");
            }
            else
            {
                // A broken window exposes the closest occupied seat, not only the driver.
                Resident target=null;float gap=Range(e.x,e.z);
                foreach(var p in camp.people)
                {
                    if(p.hp<=0||p.ride.vehicle!=v.id||!p.ride.Seated)continue;
                    float d=p.Gap(e.x,e.z);if(d<gap){target=p;gap=d;}
                }
                if(target!=null)Injure(target,force*.62f*pressure,true);
                else {health=Math.Max(0,health-force*.62f*pressure);damageFlash=.33f;}
                Sound?.Invoke("bite",e.x,e.z);
            }
            return true;
        }
    }
}
