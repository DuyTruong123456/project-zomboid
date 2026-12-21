using System;
namespace Greywood
{
    public static class FrostGripChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Frost grip: "+why);}
        public static Expedition Car(bool frost)
        {
            var g=VehicleRainChecks.Cabin(100,false,frost?CountySeasonChecks.FrostDay():1,325);
            var v=g.Car;v.x=g.X=g.CameraX=-90;v.z=g.Z=g.CameraZ=49;v.yaw=0;v.speed=6;g.Refresh(true);g.Travel(0);g.enemies.Clear();
            Need(County.StreetDistance(v.x,v.z)>3.91f&&g.VehicleFrostGrip(v)==(frost?.86f:1),"actual exposed grass under vehicle");
            return g;
        }
        public static float Brake(Expedition g)
        {
            var v=g.Car;int condition=v.parts[(int)CarPart.Body];
            for(int i=0;i<8;i++)g.Drive(0,0,true,.05f);
            Need(v.speed>=0&&v.parts[(int)CarPart.Body]==condition,"actual controlled braking without collision");
            return v.speed;
        }
        public static Expedition InfectedRoad(bool frost,bool runner,out Infected e)
        {
            var g=CountySeasonChecks.Outside(frost?CountySeasonChecks.FrostDay():1,325);
            e=new Infected(9934,g.X,g.Z+5,runner){intent=Intent.Investigate,tx=g.X,tz=g.Z,memory=99};
            float x=e.x,z=e.z;Need(!g.obstacles.Exists(o=>o.Overlaps(x,z))&&g.Clear(g.X,g.Z,x,z),"actual unobstructed actor on frosted grass");
            g.enemies.Add(e);return g;
        }
        public static void InfectedGrip()
        {
            foreach(bool runner in new[]{false,true})
            {
                var cold=InfectedRoad(true,runner,out var e);var dry=InfectedRoad(false,runner,out var d);
                float expected=runner?.85f:.90f;
                Need(cold.InfectedFrostGrip(e)==expected&&dry.InfectedFrostGrip(d)==1,"actual individual winter grip, no warm change");
                float x=e.x,z=e.z;
                for(int i=0;i<8;i++){cold.Think(.05f,false);dry.Think(.05f,false);}
                float c=Expedition.Distance(x,z,e.x,e.z),w=Expedition.Distance(x,z,d.x,d.z);
                Need(c>0&&w>c&&Math.Abs(c/w-expected)<.09f,"real bounded movement step on same physical surface "+c+"/"+w);
                e.x=8;e.z=10;Need(cold.InfectedFrostGrip(e)==1,"actual paved surface unchanged");
                e.x=-90;e.z=54;cold.minutes=390;Need(cold.InfectedFrostGrip(e)==1,"light or melted frost unchanged");
                cold.minutes=325;e.level=Parcel.PoliceFloor;Need(cold.InfectedFrostGrip(e)==1,"other floor unchanged");
                e.level=0;e.crawler=true;Need(cold.InfectedFrostGrip(e)==.96f,"ordinary crawling smaller change");
                e.zooAnimal=1;Need(cold.InfectedFrostGrip(e)==1,"unrelated wildlife unchanged");
            }
            Console.WriteLine("Infected frost grip: actual ordinary/runner locomotion, bounded cold grass effect, pavement, floor, wildlife and light frost exclusions passed");
        }
        public static void Run()
        {
            InfectedGrip();
            var winter=Car(true);var warm=Car(false);
            Need(winter.VehicleFrostLabel=="Frosted ground • reduced grip"&&warm.VehicleFrostLabel==null,"actual surface status");
            float w=Brake(winter),a=Brake(warm);
            Need(w>a+.12f&&w<6,"actual real braking weaker only on frosted grass "+w+"/"+a);
            var v=winter.Car;v.x=winter.X=8;v.z=winter.Z=10;winter.Refresh(true);winter.Travel(0);
            Need(winter.VehicleFrostGrip(v)==1&&winter.VehicleFrostLabel==null,"actual paved road retains original handling");
            v.x=winter.X=-90;v.z=winter.Z=49;winter.minutes=390;winter.Refresh(true);winter.Travel(0);
            Need(winter.VehicleFrostGrip(v)==1,"actual lighter/melted frost restores original grip");
            Console.WriteLine("Frost grip: actual boarded vehicle/braking, bounded heavy frost handling, paved roads and lighter frost unchanged passed");
        }
    }
}
