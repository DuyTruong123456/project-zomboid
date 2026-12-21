namespace Greywood
{
    public enum OriginHairStyle { Original, ShortCropped, LayeredBob, TiedBack, OpenBob }
    public static class OriginHeadAppearance
    {
        // Natural individual palettes over the actual healthy textured rig.
        // These are independent of stats, background gear or current wetness.
        public static OriginHairStyle Hair(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>OriginHairStyle.TiedBack,
            SurvivorOrigin.Projectionist=>OriginHairStyle.OpenBob,
            SurvivorOrigin.RailTechnician or SurvivorOrigin.FireResponder=>OriginHairStyle.ShortCropped,
            _=>OriginHairStyle.Original};
        public static int Skin(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>0xd6aa88,
            SurvivorOrigin.RailTechnician=>0xb7825e,
            SurvivorOrigin.ForestSurveyor=>0xe0b88c,
            SurvivorOrigin.Projectionist=>0xc9977b,
            SurvivorOrigin.FireResponder=>0xbda18a,SurvivorOrigin.Morgan=>0xd6ad96,_=>-1};
        public static int HairTint(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>0x49352c,
            SurvivorOrigin.RailTechnician=>0x352e28,
            SurvivorOrigin.ForestSurveyor=>0x73603f,
            SurvivorOrigin.Projectionist=>0x6b4534,
            SurvivorOrigin.FireResponder=>0x80766b,_=>-1};
        public static int Jeans(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>0x525e68,SurvivorOrigin.RailTechnician=>0x675f4d,
            SurvivorOrigin.ForestSurveyor=>0x465549,SurvivorOrigin.Projectionist=>0x515464,
            SurvivorOrigin.FireResponder=>0x716455,_=>-1};
        public static float FabricGloss(string material,float baseline)=>material switch {
            "Cloth_jacket" or "Cloth_hoodie"=>.13f,"Cloth_jeans" or "Cloth_shirt" or "Cloth_tshirt"=>.10f,
            "Cloth_boots"=>.24f,_=>baseline};
        public static int IrisTint(SurvivorOrigin origin)=>origin switch {
            SurvivorOrigin.ClinicAide=>0x98805a,SurvivorOrigin.Projectionist=>0x795340,
            SurvivorOrigin.RailTechnician=>0x68513b,SurvivorOrigin.ForestSurveyor=>0x7b8c87,
            SurvivorOrigin.FireResponder=>0x656d76,_=>-1};
        public static float NormalStrength(string material,SurvivorOrigin origin)=>material=="Skin"&&(origin==SurvivorOrigin.ClinicAide||origin==SurvivorOrigin.Projectionist)?.60f:NormalStrength(material);
        public static float NormalStrength(string material)=>material switch {
            "Skin"=>.93f,"Cloth_jacket" or "Cloth_jeans" or "Cloth_boots"=>1.04f,_=>.80f};
        public static string MeshName(OriginHairStyle style)=>style switch {
            OriginHairStyle.ShortCropped=>"Hair_short04",OriginHairStyle.LayeredBob=>"Hair_bob01",OriginHairStyle.TiedBack=>"Hair_ponytail01",OriginHairStyle.OpenBob=>"Hair_bob02",_=>"Hair_short02"};
    }

    // Finish-only identity tuning over the real existing face/hair/outfit.
    // The other three origins (including revised Morgan) keep their current finish.
    public static class OriginFabricDetailAppearance
    {
        public static bool Refined(SurvivorOrigin origin)=>origin is SurvivorOrigin.ClinicAide or SurvivorOrigin.Projectionist or SurvivorOrigin.ForestSurveyor;
        public static bool Supported(string material)=>material is "Cloth_shirt" or "Cloth_hoodie";
        public static string NormalMap(string material)=>material switch
        {
            "Cloth_shirt"=>"cloth_shirt_playerDetail_N",
            "Cloth_hoodie"=>"cloth_hoodie_playerDetail_N",_=>null
        };
        public static float NormalStrength(string material,SurvivorOrigin origin)=>Refined(origin)&&Supported(material)?.93f:OriginHeadAppearance.NormalStrength(material,origin);
        // Preserve established natural skin tones and original source-normal
        // strength (notably the soft adult fits), reduce the plastic glint.
        public static float SkinGloss(SurvivorOrigin origin)=>origin switch
        {
            SurvivorOrigin.ClinicAide=>.17f,SurvivorOrigin.Projectionist=>.18f,SurvivorOrigin.ForestSurveyor=>.16f,_=>.23f
        };
        public static float HairGloss(SurvivorOrigin origin)=>origin switch
        {
            SurvivorOrigin.ClinicAide=>.19f,SurvivorOrigin.Projectionist=>.21f,SurvivorOrigin.ForestSurveyor=>.20f,_=>.24f
        };
    }
}
