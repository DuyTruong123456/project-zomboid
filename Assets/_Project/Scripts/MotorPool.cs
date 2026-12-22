using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum CarPart { Engine,Battery,Tank,Tires,Brakes,Suspension,Body,Windows,Doors,Lights }
    public enum Wreck { None,Burnt,Overturned,Crushed }
    [Serializable] public sealed class Vehicle
    {
        public int id,type;
        public Wreck wreck;
        public float x,z,yaw,fuel,speed,steering;
        public bool owned,locked,running,lights;
        public int[] parts={100,100,100,100,100,100,100,100,100,100};
        public Pack trunk=new();
        [NonSerialized] public float spin,noise,bump,pitch,roll;
        public float alarm,charge,windshieldFrost,bodyWeatherMinutes;
        public int bodyWeatherDamage;
        [NonSerialized] public bool frostRoofKnown,frostRoofed;
        [NonSerialized] public float frostRoofX,frostRoofZ;
        [NonSerialized] public int footprint=-1;
        [NonSerialized] public bool braking;
        [NonSerialized] public float heave,vertical,bodyPitch,bodyRoll;
        [NonSerialized] public float[] rise=new float[4];
        public float FuelLeakPerMinute=>fuel<=0?0:Math.Max(0,45-parts[(int)CarPart.Tank])*.00055f;
        public float FuelLeakPerHour=>60*FuelLeakPerMinute;
        public VehicleDefinition Spec=>VehicleDefinition.Types[type];
        public bool Ruined=>wreck!=Wreck.None || parts[6]<=0;
        public float Sin=>(float)Math.Sin(yaw);
        public float Cos=>(float)Math.Cos(yaw);
        public float AtX(float side,float front)=>x+Cos*side+Sin*front;
        public float AtZ(float side,float front)=>z-Sin*side+Cos*front;
        public float Side(float a,float b)=>(a-x)*Cos-(b-z)*Sin;
        public float Front(float a,float b)=>(a-x)*Sin+(b-z)*Cos;
        public bool Contains(float a,float b,float margin)=>Math.Abs(Side(a,b))<Spec.width*.5f+margin && Math.Abs(Front(a,b))<Spec.length*.5f+margin;
        public string Status=>Ruined?(wreck==Wreck.None?"Destroyed":wreck.ToString()):locked?"Locked":parts[8]==0?"Door jammed":parts[0]<20?"Engine failed":parts[1]<5?"Flat battery":fuel<=0?"Empty tank":parts[3]<15?"Flat tires":parts[6]<60?"Damaged":"Operational";
        public static Vehicle Create(int id,int type,float x,float z,float yaw,float fuel,Wreck wreck=Wreck.None)
        {
            var v=new Vehicle{id=id,type=type,x=x,z=z,yaw=yaw,fuel=fuel,wreck=wreck};
            v.trunk.limit=v.Spec.storage;
            if(wreck!=Wreck.None){v.parts[0]=v.parts[7]=v.parts[1]=0;v.parts[6]=8;}
            return v;
        }
    }
    public sealed partial class Expedition
    {
        public const int FireEngineId=11;
        public static Vehicle StationEngine()
        {
            var v=Vehicle.Create(FireEngineId,2,21.88f,-9.6f,0,8);
            v.parts[0]=16;v.parts[6]=72;v.parts[3]=68;
            v.trunk.Add(Item.Water,2);v.trunk.Add(Item.Parts,2);
            return v;
        }
        public int motorVersion=1,driver;
        public List<Vehicle> fleet=Fleet();
        static List<Vehicle> Fleet()
        {
            var car=Vehicle.Create(1,0,6.7f,6,0,5);
            car.parts[0]=77;car.parts[6]=84;car.trunk.Add(Item.Parts,2);
            var suv=Vehicle.Create(2,1,9.2f,-17,3.11f,0);
            suv.trunk.Add(Item.Parts,3);suv.parts[3]=57;
            var burn=Vehicle.Create(3,0,9.4f,-10,.27f,0,Wreck.Burnt);
            burn.trunk.Add(Item.Parts,2);
            var flip=Vehicle.Create(4,0,6.4f,25,-.36f,4,Wreck.Overturned);
            flip.trunk.Add(Item.Fuel);flip.trunk.Add(Item.Bandage);
            var pile=Vehicle.Create(5,0,11.3f,28.4f,.94f,0,Wreck.Crushed);
            pile.trunk.Add(Item.Hammer);pile.trunk.Add(Item.Cloth);
            var fleet=new List<Vehicle>{car,suv,burn,flip,pile};
            var locked=Vehicle.Create(6,1,-61.4f,48,.06f,7);locked.locked=true;
            locked.trunk.Add(Item.Cell);locked.trunk.Add(Item.Food,2);fleet.Add(locked);
            var donor=Vehicle.Create(7,0,58.8f,-43,3.09f,10);donor.parts[1]=0;
            donor.trunk.Add(Item.Parts,3);fleet.Add(donor);
            var crash=Vehicle.Create(8,1,97.4f,62,-.15f,6);
            crash.parts[0]=14;crash.parts[6]=37;crash.parts[2]=26;fleet.Add(crash);
            fleet.Add(Vehicle.Create(9,0,-149,115,.4f,0,Wreck.Burnt));
            fleet.Add(Vehicle.Create(10,0,149,-79,-.12f,2,Wreck.Crushed));
            fleet.Add(StationEngine());
            return fleet;
        }
        public Vehicle Car=>driver==0?null:fleet.Find(v=>v.id==driver);
        public Vehicle NearCar()
        {
            if(level==0 && climb<=0 && driver==0)
                foreach(var v in fleet)if(v.Contains(X,Z,1.35f) && Access(v))return v;
            return null;
        }
        bool Access(Vehicle v)
        {
            float a=v.Side(X,Z),b=v.Front(X,Z);
            float t=Math.Max(Math.Abs(a)/(v.Spec.width*.5f+.06f),Math.Abs(b)/(v.Spec.length*.5f+.06f));
            return Clear(X,Z,v.AtX(a/Math.Max(1,t),b/Math.Max(1,t)),v.AtZ(a/Math.Max(1,t),b/Math.Max(1,t)),v.footprint);
        }
        void ParkedBlocks()
        {
            if(level!=0)return;
            foreach(var v in fleet)if(driver!=v.id && Range(v.x,v.z)<48)
            {
                v.footprint=obstacles.Count;
                for(int j=-2;j<=2;j++)
                {
                    float l=v.Spec.length/5,w=v.Spec.width;
                    float a=Math.Abs(v.Cos),b=Math.Abs(v.Sin);
                    obstacles.Add(new Block(v.AtX(0,j*l),v.AtZ(0,j*l),w*a+l*b,w*b+l*a));
                }
            }
        }
        bool ValidFleet()
        {
            if(motorVersion!=1 || fleet==null || fleet.Count==0 || fleet.Count>100 || driver!=0 && level!=0)return false;
            var ids=new HashSet<int>();
            foreach(var v in fleet)
            {
                if(v==null || v.id<=0 || !ids.Add(v.id) || (uint)v.type>=VehicleDefinition.Types.Length || (uint)v.wreck>3 ||
                    !(Math.Abs(v.x)<=County.Edge && Math.Abs(v.z)<=County.Edge && Math.Abs(v.yaw)<100000 && Math.Abs(v.speed)<=40 && Math.Abs(v.steering)<=1 &&
                    v.fuel>=0 && v.fuel<=v.Spec.tank) || v.parts==null || v.parts.Length!=10 || Array.Exists(v.parts,n=>n<0 || n>100) ||
                    !(v.alarm>=0 && v.alarm<=9 && Math.Abs(v.charge)<=1) || v.trunk==null || v.trunk.limit!=v.Spec.storage || !v.trunk.Valid() || v.id!=driver && (v.running || v.speed!=0))return false;
                v.windshieldFrost=!VehicleGlassFrostAppearance.Supports(v)||float.IsNaN(v.windshieldFrost)?0:Math.Clamp(v.windshieldFrost,0,1);
                v.frostRoofKnown=false;
                v.bodyWeatherDamage=v.Ruined||v.type==2?0:Math.Clamp(v.bodyWeatherDamage,0,Math.Min(16,100-v.parts[(int)CarPart.Body]));
                v.bodyWeatherMinutes=v.Ruined||v.type==2||float.IsNaN(v.bodyWeatherMinutes)?0:Math.Clamp(v.bodyWeatherMinutes,0,VehicleBodyWeatherThreshold-.001f);

            }
            return driver==0 || ids.Contains(driver) && Range(Car.x,Car.z)<.01f;
        }
        [NonSerialized] public float boarding,doorSide,doorX,doorZ;
        [NonSerialized] public Vehicle doorCar;
        public bool Board(Vehicle v)
        {
            if(v==null || NearCar()!=v || v.Ruined || v.locked || v.parts[8]==0 || grab>0 || searching!=null || boarding!=0)return false;
            if(!PreparePassengers(v))return false;
            doorX=X;doorZ=Z;doorSide=v.Side(X,Z)<0?-1:1;doorCar=v;boarding=.65f;
            driver=v.id;v.owned=true;X=CameraX=v.x;Z=CameraZ=v.z;vx=vz=0;flashlight=false;
            Refresh(true);Noise(X,Z,6,"door");return true;
        }
        public bool Disembark()
        {
            var v=Car;
            if(v==null || boarding!=0 || Math.Abs(v.speed)>.35f){Tell("Stop before leaving");return false;}
            for(int i=0;i<4;i++)
            {
                float side=i%2==0?-1:1,front=i<2?.36f:-.78f;
                float a=v.AtX(side*(v.Spec.width/2+.85f),front),b=v.AtZ(side*(v.Spec.width/2+.85f),front);
                if(!Free(a,b) || !Clear(v.x,v.z,a,b) || enemies.Exists(e=>e.hp>0 && e.level==0 && Distance(a,b,e.x,e.z)<1.2f) ||
                    camp.people.Exists(p=>p.level==0 && !p.ride.Seated && p.Gap(a,b)<.8f))continue;
                doorX=X=a;doorZ=Z=b;doorSide=side;boarding=-.65f;doorCar=v;
                driver=0;v.speed=0;v.running=v.lights=false;Refresh(true);CancelPassengerApproach(v);Noise(X,Z,6,"door");return true;
            }
            Tell("Exits blocked");return false;
        }
    }
}
