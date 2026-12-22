namespace Greywood
{
    public enum VehicleBodyLook { Clean,Weathered,Battered,Ruined }
    public static class VehicleBodyAppearance
    {
        public static VehicleBodyLook Look(Vehicle v)
        {
            if(v.Ruined)return VehicleBodyLook.Ruined;
            int body=v.parts[(int)CarPart.Body];
            return body<60?VehicleBodyLook.Battered:body<90||v.bodyWeatherDamage>=4?VehicleBodyLook.Weathered:VehicleBodyLook.Clean;
        }
        // Actual generated chassis and wheels use these same visual dimensions
        // at creation and after streaming updates. Physics is unchanged.
        public static float BaseLift(int type)=>type!=0?.18f:0;
        public static float WheelRadius(int type)=>type!=0?.39f:.323f;
        public const int MaxWearMeshes=2,MaxMarkVertices=144;
    }
}
