namespace Greywood
{
    public enum OriginUpperGarment { Jacket,Hoodie,Shirt }
    public static class OriginOutfitAppearance
    {
        public static OriginUpperGarment Base(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide or SurvivorOrigin.Projectionist=>OriginUpperGarment.Shirt,
            SurvivorOrigin.ForestSurveyor=>OriginUpperGarment.Hoodie,_=>OriginUpperGarment.Jacket};
        public static OriginUpperGarment Resolve(SurvivorOrigin origin,bool coatEquipped,bool wardrobePreview=false)
            =>coatEquipped&&!wardrobePreview?OriginUpperGarment.Jacket:Base(origin);
        public static string MeshName(OriginUpperGarment style)=>style switch {
            OriginUpperGarment.Hoodie=>"Cloth_hoodie",OriginUpperGarment.Shirt=>"Cloth_shirt",_=>"Cloth_jacket"};
        public static int ShirtTint(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>0x86a7a1, // washed clinic teal, natural cotton
            SurvivorOrigin.Projectionist=>0x766779, // muted theater staff plum
            _=>SurvivorBackground.Accent(origin)};
        // Actual source cloth front surface sampled in the matching lean
        // morphs: shirt fronts sit ~22mm waist/24mm chest behind the jacket.
        // Re-seat only existing front-anchored pieces, not arm/neck pieces.
        public static float ForwardShift(OriginUpperGarment style,OriginAnchor anchor)
            =>style==OriginUpperGarment.Shirt?anchor switch {OriginAnchor.Waist=>-.022f,OriginAnchor.Chest=>-.024f,_=>0}:0;
    }
}
