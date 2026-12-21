namespace Greywood
{
    // Three identity shapes retain their convex envelope. A fourth source
    // adult shape is registered to the actual eyes and blended independently
    // for the two authored adult women, without altering body/rig height.
    public readonly struct OriginFaceProfile
    {
        public readonly float narrow,broad,weathered,adultSoft;
        public OriginFaceProfile(float narrow,float broad,float weathered,float adultSoft=0){this.narrow=narrow;this.broad=broad;this.weathered=weathered;this.adultSoft=adultSoft;}
        public bool Original=>narrow==0&&broad==0&&weathered==0&&adultSoft==0;
        public float At(int i)=>i==0?narrow:i==1?broad:i==2?weathered:adultSoft;
    }
    public static class OriginFaceGeometry
    {
        public const string Asset="Art/Models/ResidentFaceVariants";
        public const int ShapeCount=4;
        public static string Shape(int i)=>i==0?"Face_Narrow":i==1?"Face_Broad":i==2?"Face_Weathered":"Face_AdultSoft";
        public static OriginFaceProfile Profile(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>new(.65f,0,0,1),
            SurvivorOrigin.RailTechnician=>new(0,.94f,0),
            SurvivorOrigin.ForestSurveyor=>new(.15f,0,.65f),
            SurvivorOrigin.Projectionist=>new(.42f,.10f,.10f,.85f),
            SurvivorOrigin.FireResponder=>new(0,.25f,.73f),
            _=>new(0,0,0)};
    }
}
