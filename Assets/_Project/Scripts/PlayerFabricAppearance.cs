namespace Greywood
{
    public enum FabricWetLook { Dry, Damp, Soaked }
    // Generic lower-body wound presentation only. The simulation does
    // not claim a particular injured side; a subtle asymmetric gait is an
    // animation choice, never a second movement multiplier.
    public static class PlayerInjuryGaitAppearance
    {
        public static float Weight(float legWound,bool walking)
            =>!walking||float.IsNaN(legWound)?0:System.Math.Max(0,System.Math.Min(1,(legWound-5)/25));
        public static float Flex(float phase)=>.35f+.65f*System.Math.Max(0,(float)System.Math.Sin(phase));
        public static float Roll(float phase)=>2.5f+2.5f*(float)System.Math.Sin(phase);
    }
    public static class PlayerFatigueAppearance
    {
        public static float Weight(float fatigue,float energy,bool ready)
        {
            if(!ready)return 0;
            float tired=System.Math.Max(0,System.Math.Min(1,(fatigue-72)/22));
            float drained=System.Math.Max(0,System.Math.Min(1,(.25f-energy)/.25f));
            return System.Math.Max(tired,drained);
        }
    }
    public static class PlayerFabricAppearance
    {
        // Mirrors existing WetState thresholds. No independent weather clock,
        // gear damage, altered chill rate, or persistent cosmetic state.
        public static FabricWetLook Look(float wetness)=>float.IsNaN(wetness)||wetness<15?FabricWetLook.Dry:wetness<55?FabricWetLook.Damp:FabricWetLook.Soaked;
        public static int MudLevel(int steps)=>steps<=0?0:steps>=6?3:(steps+1)/2;
        public static float MudBlend(int level)=>level<=0?0:level>=3?.48f:level*.16f;
        public static bool Fabric(string material)=>material=="Cloth_tshirt"||material=="Cloth_jacket"||material=="Cloth_hoodie"||
            material=="Cloth_shirt"||material=="Cloth_jeans"||material=="Cloth_boots";
        public static float Shade(FabricWetLook look,bool boots)=>look switch {
            FabricWetLook.Damp=>boots?.92f:.90f,FabricWetLook.Soaked=>boots?.82f:.72f,_=>1f};
        public static float Gloss(FabricWetLook look,float dry,bool boots)=>look switch {
            FabricWetLook.Damp=>dry+(boots?.07f:.04f),
            FabricWetLook.Soaked=>dry+(boots?.14f:.10f),_=>dry};
    }
}
