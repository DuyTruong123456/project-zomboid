using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public void Ignition()
        {
            var v=Car;if(v==null || boarding!=0)return;
            if(v.running){v.running=false;Sound?.Invoke("door",X,Z);return;}
            if(v.Ruined || v.parts[0]<20 || v.parts[1]<5 || v.fuel<=0)
            {Tell(v.Status);Noise(X,Z,9,"stall");return;}
            v.parts[1]-=3;v.running=true;Noise(X,Z,30,"starter");
        }
        public void Horn(){if(Car is Vehicle v && v.parts[1]>0){v.parts[1]--;Noise(X,Z,48,"horn");}}
        public void Headlights(){if(Car is Vehicle v)v.lights=!v.lights && v.parts[9]>0 && v.parts[1]>0;}
        static float Towards(float a,float b,float d)=>a+Math.Max(-d,Math.Min(d,b-a));
        static bool Contact(Vehicle v,Block b,float sn,float cs)
        {
            float dx=b.x-v.x,dz=b.z-v.z,w=v.Spec.width/2,l=v.Spec.length/2;
            float a=Math.Abs(sn),c=Math.Abs(cs);
            return Math.Abs(dx)<w*c+l*a+b.w/2 && Math.Abs(dz)<l*c+w*a+b.d/2 &&
                Math.Abs(dx*cs-dz*sn)<w+(b.w*c+b.d*a)/2 && Math.Abs(dx*sn+dz*cs)<l+(b.w*a+b.d*c)/2;
        }
        bool Obstructed(Vehicle v)
        {
            float sn=v.Sin,cs=v.Cos;
            if(Math.Abs(v.x)+Math.Abs(sn)*v.Spec.length/2+Math.Abs(cs)*v.Spec.width/2>County.Edge ||
               Math.Abs(v.z)+Math.Abs(cs)*v.Spec.length/2+Math.Abs(sn)*v.Spec.width/2>County.Edge || Contact(v,door,sn,cs))return true;
            foreach(var b in obstacles)if(Contact(v,b,sn,cs))return true;
            foreach(var p in camp.people)if(p.level==0 && p.hp>0 && !p.ride.Seated && v.Contains(p.x,p.z,.28f))return true;
            return false;
        }
        void WearCar(Vehicle v,CarPart part,int n)
        {
            int i=(int)part;v.parts[i]=Math.Max(0,v.parts[i]-n);
            if(v.parts[0]<20 || v.Ruined)v.running=false;
            if(v.parts[9]==0 || v.parts[1]==0)v.lights=false;
        }
        void Crash(Vehicle v,float speed)
        {
            v.speed=speed<1?0:-v.speed*.18f;
            if(speed<1.5f || v.bump>0)return;
            int damage=(int)(speed*1.55f/v.Spec.armor);
            WearCar(v,CarPart.Body,damage);WearCar(v,CarPart.Engine,damage/2);
            WearCar(v,CarPart.Lights,damage);WearCar(v,CarPart.Suspension,damage/3);
            WearCar(v,CarPart.Brakes,damage/5);WearCar(v,CarPart.Tires,damage/2);
            if(speed>8){WearCar(v,CarPart.Windows,damage);WearCar(v,CarPart.Tank,damage/2);WearCar(v,CarPart.Doors,damage/2);}
            float harm=Math.Max(0,speed-7)*(2-v.parts[6]*.01f);
            health=Math.Max(0,health-harm);
            if(harm>0)foreach(var passenger in camp.people)
                if(passenger.hp>0&&passenger.ride.vehicle==v.id&&passenger.ride.Seated)Injure(passenger,harm*.65f,true);
            v.bump=.4f;Noise(X,Z,32,"crash");
        }
        // Game-only traction on the actual visibly frosted outdoor grass.
        // Streets/sidewalks, roofed garages, mud and open water retain their
        // original behavior; never infer an ice surface merely from winter.
        public float VehicleFrostGrip(Vehicle v)
        {
            if(v==null||CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy||County.StreetDistance(v.x,v.z)<=3.91f||
                PondWet(v.x,v.z)||PondMud(v.x,v.z)||SoundRoofed(v.x,v.z,0))return 1;
            return .86f;
        }
        public string VehicleFrostLabel=>Car!=null&&VehicleFrostGrip(Car)<1?"Frosted ground • reduced grip":null;
        void Axles(Vehicle v,float pedal,float wheel,bool hand,float dt)
        {
            var d=v.Spec;
            float road=County.StreetDistance(v.x,v.z);
            float grip=(road>3.6f?d.grip:1)*(Raining?.85f:1)*(.25f+.0075f*v.parts[3]);
            if(PondWet(v.x,v.z))grip*=.57f;else if(PondMud(v.x,v.z))grip*=.72f;
            grip*=VehicleFrostGrip(v);
            float mass=d.mass/(d.mass+trunkWeight(v));
            float speed=Math.Abs(v.speed);
            v.braking=hand || pedal*v.speed<0;
            float load=v.running && !v.braking?Math.Abs(pedal):0;
            float brake=hand?8.2f:v.braking?d.brake*(.23f+.0077f*v.parts[4]):0;
            float before=v.speed;
            if(brake>0)v.speed=Towards(v.speed,0,dt*brake*mass*grip);
            else if(load>0)
            {
                float torque=d.power*mass*grip*(.25f+.0075f*v.parts[0]);
                v.speed+=pedal*torque*dt*Math.Max(0,1-speed/(pedal<0?5:d.top));
            }
            v.speed=Towards(v.speed,0,dt*((load>0?.12f:.68f)+speed*speed*.002f+(road>3.6f?.55f:0)));
            float pull=(1-v.parts[3]*.01f)*.16f;
            v.steering=Towards(v.steering,wheel,dt*3.4f);
            float angle=(v.steering+pull)*d.steer/(1+speed*.066f);
            float rate=v.speed*(float)Math.Tan(angle)/d.wheelbase*grip*(hand?1.26f:1)*(.65f+.0035f*v.parts[5]);
            v.roll=Towards(v.roll,-rate*v.speed*(1.25f-v.parts[5]*.007f),dt*21);
            v.pitch=Towards(v.pitch,(before-v.speed)/dt*.39f,dt*15);
            float yaw=v.yaw;
            v.yaw+=rate*dt;v.x+=v.Sin*v.speed*dt;v.z+=v.Cos*v.speed*dt;
            if(Obstructed(v)){v.x=X;v.z=Z;v.yaw=yaw;Crash(v,speed);}
            else {X=v.x;Z=v.z;v.spin+=dt*v.speed*173;Bumper(v);}
            if(v.running)
            {
                v.fuel=Math.Max(0,v.fuel-d.burn*dt*(.15f+speed*.06f+load/mass));
                if(v.fuel==0){v.running=false;Tell("Out of fuel");}
            }
        }
        static float trunkWeight(Vehicle v)=>v.trunk.Load;
        public void Drive(float pedal,float wheel,bool hand,float dt)
        {
            if(health<=0)return;
            TickClock(dt);
            dt=Math.Min(.1f,Math.Max(0,dt));
            var v=Car;
            Travel(dt);Metabolism(dt,0,false,false);TickPassengerRides(dt);
            if(boarding!=0)boarding=Towards(boarding,0,dt);
            else if(v!=null)
            {
                float responseOldX=v.x,responseOldZ=v.z;
                int steps=Math.Max(1,(int)Math.Ceiling(dt*90));
                bool waiting=WaitingPassengers>0;
                if(waiting){v.speed=0;v.braking=true;}
                for(int i=0;i<steps && dt>0 && !waiting;i++)
                {
                    v.bump=Math.Max(0,v.bump-dt/steps);
                    Axles(v,pedal,wheel,hand,dt/steps);Suspension(v,dt/steps);
                }
                ResponseEngineDrive(v,responseOldX,responseOldZ);
                SyncPassengers(v);FaceX=v.Sin;FaceZ=v.Cos;
                if(v.running && (v.noise-=dt)<=0){Noise(X,Z,16+Math.Abs(v.speed)+Math.Abs(pedal)*6,"motor");v.noise=1.1f;}
            }
            float lead=v==null?0:v.speed*.32f;
            float ease=1-(float)Math.Exp(-6*dt);
            CameraX+=(X+FaceX*lead-CameraX)*ease;CameraZ+=(Z+FaceZ*lead-CameraZ)*ease;
            People(dt);Think(dt,false);
        }
    }
}
