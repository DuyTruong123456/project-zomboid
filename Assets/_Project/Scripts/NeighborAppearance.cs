namespace Greywood
{
    // Fixed presentation of existing named people: no changes to roles, items,
    // health, skin collision, voice, behavior or save identity.
    public readonly struct NeighborLook
    {
        public readonly string name;
        public readonly SurvivorOrigin shape;
        public readonly OriginHairStyle hair;
        public readonly OriginUpperGarment garment;
        public readonly int skin,hairTint,top,jeans;
        public NeighborLook(string name,SurvivorOrigin shape,OriginHairStyle hair,OriginUpperGarment garment,int skin,int hairTint,int top,int jeans)
        {this.name=name;this.shape=shape;this.hair=hair;this.garment=garment;this.skin=skin;this.hairTint=hairTint;this.top=top;this.jeans=jeans;}
    }
    public static class NeighborAppearance
    {
        // View IDs match DrawCommunity (Nora=11) and Rowan's orchard (10).
        public static bool TryGet(int viewId,out NeighborLook look)
        {
            look=viewId switch {
                1=>new("Linh",SurvivorOrigin.Projectionist,OriginHairStyle.LayeredBob,OriginUpperGarment.Shirt,0xd1ad88,0x342c27,0x778e6a,0x4d5c52),
                2=>new("Marcus",SurvivorOrigin.RailTechnician,OriginHairStyle.ShortCropped,OriginUpperGarment.Jacket,0xa57a5b,0x342d29,0x456778,0x56636b),
                3=>new("Emily",SurvivorOrigin.ClinicAide,OriginHairStyle.TiedBack,OriginUpperGarment.Shirt,0xe4b896,0x8b6850,0x9e706b,0x5b6572),
                4=>new("Daniel",SurvivorOrigin.FireResponder,OriginHairStyle.ShortCropped,OriginUpperGarment.Jacket,0xcfa886,0x665b4b,0x887652,0x635e50),
                5=>new("Maya",SurvivorOrigin.Projectionist,OriginHairStyle.TiedBack,OriginUpperGarment.Shirt,0xc79b7b,0x422f29,0x9a886e,0x52566b),
                6=>new("Owen",SurvivorOrigin.ForestSurveyor,OriginHairStyle.Original,OriginUpperGarment.Hoodie,0xdfb28e,0x68513d,0x656d69,0x5f6056),
                7=>new("Iris",SurvivorOrigin.ClinicAide,OriginHairStyle.LayeredBob,OriginUpperGarment.Jacket,0xb78d72,0x332a24,0x756b8c,0x5e5e68),
                8=>new("Leah",SurvivorOrigin.Projectionist,OriginHairStyle.TiedBack,OriginUpperGarment.Jacket,0xd8ab87,0x5b4031,0x5b777b,0x4a565d),
                9=>new("Mateo",SurvivorOrigin.RailTechnician,OriginHairStyle.ShortCropped,OriginUpperGarment.Shirt,0xb88d65,0x443228,0x9b7150,0x6a665a),
                10=>new("Rowan",SurvivorOrigin.FireResponder,OriginHairStyle.Original,OriginUpperGarment.Jacket,0xd2ab8b,0x827468,0x796682,0x625e51),
                11=>new("Nora",SurvivorOrigin.ClinicAide,OriginHairStyle.TiedBack,OriginUpperGarment.Jacket,0xd3aa86,0x8c7049,0x527d78,0x79775a),
                _=>default};
            return look.name!=null;
        }
    }
}
