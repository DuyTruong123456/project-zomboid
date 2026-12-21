using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Roof still shelters a rider: broken actual glazing allows only
        // partial wind/rain ingress. No new window inventory or save fields.
        public float VehicleRainIngress
        {
            get
            {
                var v=Car;if(v==null)return 0;
                int glass=v.parts[(int)CarPart.Windows];
                float movement=Math.Min(1,Math.Abs(v.speed)/12);
                if(glass<=0)return .67f+.15f*movement;
                if(glass<=30)return .16f+.08f*movement;
                return 0;
            }
        }
        public string VehicleRainLabel=>VehicleRainIngress<=0||!Raining?null:
            Car.parts[(int)CarPart.Windows]<=0?"Rain enters broken glazing":"Rain seeps through damaged glazing";
    }
}
