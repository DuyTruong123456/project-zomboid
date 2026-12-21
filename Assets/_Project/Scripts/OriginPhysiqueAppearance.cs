namespace Greywood
{
    public readonly struct OriginPhysiqueProfile
    {
        public readonly float lean,stocky;
        public OriginPhysiqueProfile(float lean,float stocky){this.lean=lean;this.stocky=stocky;}
        public bool Original=>lean==0&&stocky==0;
        public float At(int index)=>index==0?lean:stocky;
    }
    public static class OriginPhysiqueAppearance
    {
        public const string Asset="Art/Models/ResidentPhysiqueVariants";
        public static string Shape(int index)=>index==0?"Physique_Lean":"Physique_Stocky";
        public static OriginPhysiqueProfile Profile(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>new(.68f,0),SurvivorOrigin.RailTechnician=>new(0,1),
            SurvivorOrigin.ForestSurveyor=>new(.45f,0),SurvivorOrigin.Projectionist=>new(1,0),
            SurvivorOrigin.FireResponder=>new(0,.83f),_=>new(0,0)};
        // Median measured forward fabric displacement for actual generated
        // jacket and hoodie source morphs (metres, before resident scaling).
        public static float ForwardShift(OriginPhysiqueProfile p,OriginAnchor anchor)=>anchor switch {
            OriginAnchor.Waist=>-.0034f*p.lean+.0041f*p.stocky,
            OriginAnchor.Chest=>-.00345f*p.lean+.0024f*p.stocky,_=>0};
    }
}
