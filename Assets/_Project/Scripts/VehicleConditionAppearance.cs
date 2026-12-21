namespace Greywood
{
    public enum WindowLook { Clear, Hairline, Fractured, Missing }
    public static class VehicleConditionAppearance
    {
        public static WindowLook Windows(Vehicle vehicle)
        {
            int condition=vehicle.parts[(int)CarPart.Windows];
            return condition<=0?WindowLook.Missing:condition<=30?WindowLook.Fractured:condition<=75?WindowLook.Hairline:WindowLook.Clear;
        }
        public static bool Powered(Vehicle v)=>!v.Ruined&&v.parts[(int)CarPart.Battery]>0&&v.parts[(int)CarPart.Lights]>0;
        public static bool Headlamp(Vehicle v,int side)=>Powered(v)&&v.lights&&v.parts[(int)CarPart.Lights]>side*29;
        public static bool Tail(Vehicle v)=>Powered(v)&&(v.braking||v.lights);
        public static bool Reverse(Vehicle v)=>Powered(v)&&v.speed<-.1f;
        public static int Pattern(int id){unchecked{return (int)((uint)(id*2654435761L)>>29);}}
        // A lightweight surface batch per damage stage. Four actual glazing
        // panels, no invisible loot indicators or independent pane hit points.
        public const int MaxWindowMeshes=3,MaxPanels=4;
    }
}
