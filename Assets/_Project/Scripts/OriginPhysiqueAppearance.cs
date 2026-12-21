namespace Greywood
{
    public readonly struct OriginPhysiqueProfile
    {
        public readonly float lean,stocky,fittedAdult;
        public OriginPhysiqueProfile(float lean,float stocky,float fittedAdult=0){this.lean=lean;this.stocky=stocky;this.fittedAdult=fittedAdult;}
        public bool Original=>lean==0&&stocky==0&&fittedAdult==0;
        public float At(int index)=>index==0?lean:index==1?stocky:fittedAdult;
    }
    public static class OriginPhysiqueAppearance
    {
        public const string Asset="Art/Models/ResidentPhysiqueVariants";
        public const int ShapeCount=3;
        public static string Shape(int index)=>index==0?"Physique_Lean":index==1?"Physique_Stocky":"Physique_FittedAdult";
        public static OriginPhysiqueProfile Profile(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>new(.68f,0,1),SurvivorOrigin.RailTechnician=>new(0,1),
            SurvivorOrigin.ForestSurveyor=>new(.45f,0),SurvivorOrigin.Projectionist=>new(1,0,.78f),
            SurvivorOrigin.FireResponder=>new(0,.83f),_=>new(0,0)};
        // Median measured forward fabric displacement for actual generated
        // jacket and hoodie source morphs (metres, before resident scaling).
        public static float ForwardShift(OriginPhysiqueProfile p,OriginAnchor anchor)=>anchor switch {
            OriginAnchor.Waist=>-.0034f*p.lean+.0041f*p.stocky+.00024f*p.fittedAdult,
            OriginAnchor.Chest=>-.00345f*p.lean+.0024f*p.stocky,_=>0};
    }
}
