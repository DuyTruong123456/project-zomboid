namespace Greywood
{
    // Three real composite shapes imported from the same licensed source
    // mesh as the healthy resident; weight combinations stay inside a
    // convex envelope to avoid exaggerated, intersecting facial features.
    public readonly struct OriginFaceProfile
    {
        public readonly float narrow,broad,weathered;
        public OriginFaceProfile(float narrow,float broad,float weathered){this.narrow=narrow;this.broad=broad;this.weathered=weathered;}
        public bool Original=>narrow==0&&broad==0&&weathered==0;
        public float At(int i)=>i==0?narrow:i==1?broad:weathered;
    }
    public static class OriginFaceGeometry
    {
        public const string Asset="Art/Models/ResidentFaceVariants";
        public static string Shape(int i)=>i==0?"Face_Narrow":i==1?"Face_Broad":"Face_Weathered";
        public static OriginFaceProfile Profile(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>new(.96f,0,0),
            SurvivorOrigin.RailTechnician=>new(0,.94f,0),
            SurvivorOrigin.ForestSurveyor=>new(.15f,0,.65f),
            SurvivorOrigin.Projectionist=>new(.58f,.17f,.15f),
            SurvivorOrigin.FireResponder=>new(0,.25f,.73f),
            _=>new(0,0,0)};
    }
}
