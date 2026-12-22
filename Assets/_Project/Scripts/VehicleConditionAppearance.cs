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
    public static class FittedWheelAppearance
    {
        public const int MaxVertices=644;
        // Preserve the sparse/altered original wheels on wrecks and the
        // separate authored fire apparatus, even after a chassis rebuild.
        public static bool Supports(Vehicle v)=>v!=null&&(v.type==0||v.type==1)&&!v.Ruined;
        // Only the three surviving wheels on an actual overturned sedan/SUV
        // receive the shared fitted profile, with a separate worn finish.
        public static bool SupportsOverturned(Vehicle v)=>v!=null&&(v.type==0||v.type==1)&&v.wreck==Wreck.Overturned;
        public static int Segments(int type,bool economy)=>economy?12:type==0?24:28;
        public static int Spokes(int type)=>type==0?6:4;
    }
    public static class VehicleGlassFrostAppearance
    {
        public static bool Supports(Vehicle v)=>v!=null&&(v.type==0||v.type==1)&&!v.Ruined&&v.parts[(int)CarPart.Windows]>0;
        public static float Weight(Vehicle v)=>!Supports(v)?0:System.Math.Max(0,System.Math.Min(1,v.windshieldFrost));
    }
    public static class WindshieldWiperAppearance
    {
        public const float Park=-76f,SweepEnd=-14f,Cycle=1.35f,PivotHeight=.065f;
        public const float InnerArm=.31f,BladeFrom=.265f,BladeTo=.56f;
        public static float Side(int i)=>i==0?-.55f:.035f;
        public static bool Supports(Vehicle v)=>v!=null&&(v.type==0||v.type==1)&&!v.Ruined;
        public static bool Visible(Vehicle v)=>Supports(v)&&v.parts[(int)CarPart.Windows]>0;
        public static bool Sweep(Vehicle v,bool rain,bool occupied,bool reduced)=>Visible(v)&&rain&&occupied&&v.running&&!reduced&&
            v.parts[(int)CarPart.Windows]>30&&v.parts[(int)CarPart.Battery]>0;
        public static float Angle(float elapsed)
        {
            float phase=elapsed%Cycle/Cycle;
            float x=phase<.39f?phase/.39f:phase<.85f?1-(phase-.39f)/.46f:0;
            return Park+(SweepEnd-Park)*x*x*(3-2*x);
        }
    }
}
