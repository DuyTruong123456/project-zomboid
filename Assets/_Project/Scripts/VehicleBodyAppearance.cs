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
    // Pure, deterministic visualization of the existing saved wreck states.
    // Never modify the physical footprint, parts, loot, or driving behavior.
    public static class VehicleWreckAppearance
    {
        public static Wreck Style(Vehicle v)=>v.Ruined&&v.wreck==Wreck.None?Wreck.Crushed:v.wreck;
        public static float RoofHeight(Vehicle v)
        {
            float intact=v.type==0?1.39f:1.68f;
            if(v.type==2)return intact;
            return Style(v) switch {Wreck.Overturned=>intact-.22f,Wreck.Crushed=>intact-.13f,Wreck.Burnt=>intact-.08f,_=>intact};
        }
        public static float RootLift(Vehicle v)=>Style(v)==Wreck.Overturned?RoofHeight(v)+VehicleBodyAppearance.BaseLift(v.type)+.035f:0;
        public static int MissingWheel(Vehicle v)=>Style(v)==Wreck.Burnt?1:Style(v)==Wreck.Overturned?2+(v.id&1):-1;
        public static float WheelRoll(Vehicle v,int i)=>Style(v)==Wreck.Overturned&&i!=MissingWheel(v)?(i%2==0?-10:8):0;
        public static float DoorAngle(Vehicle v,int i)=>Style(v) switch
        {
            Wreck.Burnt=>i==0?46:0,Wreck.Overturned=>i==(v.id&1)?35:10,Wreck.Crushed=>i==1?19:0,_=>0
        };
        public static bool Underbody(Vehicle v)=>Style(v)==Wreck.Overturned;
        public static bool IntactTrim(Vehicle v)=>v!=null&&!v.Ruined&&(v.type==0||v.type==1);
        public static float FrontCrush(Vehicle v)=>Style(v) switch
        {Wreck.Overturned=>.10f,Wreck.Crushed=>.19f,Wreck.Burnt=>.07f,_=>0};
    }
}
