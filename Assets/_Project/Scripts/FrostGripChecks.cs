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
        public static void Run()
        {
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
