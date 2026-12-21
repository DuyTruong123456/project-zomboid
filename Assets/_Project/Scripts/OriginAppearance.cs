namespace Greywood
{
    // Cosmetic clothing only; never an equipment slot, resource, extra armor or
    // world-interaction object. A shared authored spec feeds the actual body rig,
    // the selector caption and pure validation.
    public enum OriginAnchor { Waist, Chest, Neck, LeftUpperArm }
    public enum OriginShape { Cube, Sphere, Cylinder }
    public readonly struct OriginWearPart
    {
        public readonly string label;
        public readonly OriginAnchor anchor;
        public readonly OriginShape shape;
        public readonly float x,y,z,w,h,d,roll,pitch;
        public readonly int tint;
        public OriginWearPart(string label,OriginAnchor anchor,OriginShape shape,float x,float y,float z,float w,float h,float d,int tint,float roll=0,float pitch=0)
        {
            this.label=label;this.anchor=anchor;this.shape=shape;this.x=x;this.y=y;this.z=z;
            this.w=w;this.h=h;this.d=d;this.tint=tint;this.roll=roll;this.pitch=pitch;
        }
    }
    public static class OriginAppearance
    {
        static readonly OriginWearPart[] Morgan={};
        static readonly OriginWearPart[] Clinic={
            new("Canvas medical satchel",OriginAnchor.Waist,OriginShape.Cube,-.155f,.045f,.163f,.23f,.235f,.105f,0x637f7b,-5),
            new("Satchel flap",OriginAnchor.Waist,OriginShape.Cube,-.155f,.112f,.220f,.226f,.074f,.030f,0x9baea1,-5),
            new("Satchel woven seam",OriginAnchor.Waist,OriginShape.Cube,-.155f,-.022f,.218f,.185f,.015f,.018f,0x9baea1,-5),
            new("Satchel closure",OriginAnchor.Waist,OriginShape.Cube,-.155f,.077f,.243f,.040f,.032f,.012f,0x7a6547,-5),
            new("Cross-body clinic strap",OriginAnchor.Chest,OriginShape.Cube,.002f,-.038f,.162f,.053f,.380f,.026f,0x466663,-35),
            new("Faded clinic armband",OriginAnchor.LeftUpperArm,OriginShape.Cylinder,0,0,0,.18f,.045f,.18f,0xc7d2c6),
            new("Clinic band stitching",OriginAnchor.LeftUpperArm,OriginShape.Cylinder,0,.036f,0,.185f,.009f,.185f,0x739791)
        };
        static readonly OriginWearPart[] Rail={
            new("Left work-harness webbing",OriginAnchor.Chest,OriginShape.Cube,-.108f,.005f,.160f,.057f,.36f,.023f,0x66533d,3),
            new("Right work-harness webbing",OriginAnchor.Chest,OriginShape.Cube,.108f,.005f,.160f,.057f,.36f,.023f,0x66533d,-3),
            new("Left faded visibility strip",OriginAnchor.Chest,OriginShape.Cube,-.108f,.083f,.176f,.043f,.112f,.013f,0xc3a369,3),
            new("Right faded visibility strip",OriginAnchor.Chest,OriginShape.Cube,.108f,.083f,.176f,.043f,.112f,.013f,0xc3a369,-3),
            new("Harness chest buckle",OriginAnchor.Chest,OriginShape.Cube,0,-.052f,.178f,.125f,.041f,.024f,0x93958a),
            new("Work belt",OriginAnchor.Waist,OriginShape.Cube,0,.056f,.159f,.355f,.051f,.035f,0x554638),
            new("Flattened technician pouch",OriginAnchor.Waist,OriginShape.Cube,-.163f,-.012f,.183f,.164f,.188f,.105f,0x836b48),
            new("Technician pouch fastening",OriginAnchor.Waist,OriginShape.Cube,-.163f,.036f,.241f,.143f,.045f,.016f,0xbba078)
        };
        static readonly OriginWearPart[] Forest={
            new("Weathered neck scarf",OriginAnchor.Neck,OriginShape.Cylinder,0,-.025f,0,.213f,.033f,.222f,0x9c8054),
            new("Folded neck scarf edge",OriginAnchor.Neck,OriginShape.Cylinder,0,-.040f,.003f,.218f,.012f,.228f,0xc4aa78),
            new("Short scarf fold",OriginAnchor.Chest,OriginShape.Cube,-.055f,.080f,.169f,.097f,.143f,.025f,0xb2986b,19),
            new("Weathered survey map pouch",OriginAnchor.Waist,OriginShape.Cube,-.131f,.071f,.170f,.190f,.225f,.094f,0x59634b,-7),
            new("Map pouch top flap",OriginAnchor.Waist,OriginShape.Cube,-.131f,.134f,.224f,.189f,.071f,.029f,0x8b8863,-7),
            new("Map pouch cloth tab",OriginAnchor.Waist,OriginShape.Cube,-.131f,.099f,.242f,.055f,.045f,.013f,0xc1ab78,-7),
            new("Survey pouch strap",OriginAnchor.Chest,OriginShape.Cube,.010f,-.055f,.155f,.039f,.329f,.022f,0x686349,-29)
        };
        static readonly OriginWearPart[] Cinema={
            new("Projectionist ticket pouch",OriginAnchor.Waist,OriginShape.Cube,.14f,.03f,.19f,.17f,.17f,.08f,0x46354f),
            new("Ticket pouch crease",OriginAnchor.Waist,OriginShape.Cube,.14f,.086f,.235f,.15f,.03f,.016f,0xa18a9d),
            new("Projectionist lanyard left",OriginAnchor.Chest,OriginShape.Cube,-.038f,.028f,.17f,.022f,.20f,.018f,0xd1bc85,-18),
            new("Projectionist lanyard right",OriginAnchor.Chest,OriginShape.Cube,.038f,.028f,.17f,.022f,.20f,.018f,0xd1bc85,18),
            new("Regent staff badge",OriginAnchor.Chest,OriginShape.Cube,0,-.087f,.19f,.093f,.102f,.025f,0x6f566f),
            new("Regent badge stripe",OriginAnchor.Chest,OriginShape.Cube,0,-.067f,.207f,.076f,.012f,.012f,0xd1bc85)
        };
        static readonly OriginWearPart[] Fire={
            new("Responder utility belt",OriginAnchor.Waist,OriginShape.Cube,0,.06f,.17f,.35f,.06f,.04f,0x534943),
            new("Responder buckle",OriginAnchor.Waist,OriginShape.Cube,0,.06f,.20f,.08f,.046f,.022f,0xb89e79),
            new("Responder radio case",OriginAnchor.Chest,OriginShape.Cube,-.13f,.06f,.18f,.096f,.17f,.06f,0x323b38),
            new("Responder radio aerial",OriginAnchor.Chest,OriginShape.Cube,-.13f,.16f,.18f,.022f,.11f,.019f,0x323b38),
            new("Responder chest safety stripe",OriginAnchor.Chest,OriginShape.Cube,.06f,-.09f,.17f,.22f,.045f,.022f,0xd5c05f),
            new("Responder sleeve stripe",OriginAnchor.LeftUpperArm,OriginShape.Cylinder,0,0,0,.185f,.055f,.185f,0xd5c05f),
            new("Responder glove pouch",OriginAnchor.Waist,OriginShape.Cube,.14f,-.02f,.19f,.14f,.15f,.10f,0x755d49)
        };
        static OriginWearPart[] Parts(SurvivorOrigin id)=>id switch
        {
            SurvivorOrigin.ClinicAide=>Clinic,SurvivorOrigin.RailTechnician=>Rail,
            SurvivorOrigin.ForestSurveyor=>Forest,SurvivorOrigin.Projectionist=>Cinema,SurvivorOrigin.FireResponder=>Fire,_=>Morgan
        };
        public static int Count(SurvivorOrigin id)=>Parts(id).Length;
        public static OriginWearPart Part(SurvivorOrigin id,int index)=>Parts(id)[index];
        public static bool Hooded(SurvivorOrigin id)=>id==SurvivorOrigin.ForestSurveyor;
        public static string Caption(SurvivorOrigin id)=>id switch
        {
            SurvivorOrigin.ClinicAide=>"Canvas satchel and armband",
            SurvivorOrigin.RailTechnician=>"Work harness and pouch",
            SurvivorOrigin.ForestSurveyor=>"Hood, scarf and map pouch",
            SurvivorOrigin.Projectionist=>"Regent badge and ticket pouch",
            SurvivorOrigin.FireResponder=>"Responder radio and safety stripes",
            _=>"Original travel jacket"
        };
    }
}
