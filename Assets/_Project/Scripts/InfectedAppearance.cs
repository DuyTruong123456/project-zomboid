namespace Greywood
{
    // The encounter ID and variant are persisted. Never derive attire from the
    // current position, current gait, HP, or random state (migrants retain clothes).
    public enum InfectedAttire { Civilian, Academic, Detention, Retail, Officer, FireCrew, Wilderness, Rain, Worksite, Patient, Listener, Shade, Mire, Authored, Military }
    public enum CivilianEyewear { None, Oval, Rectangular, Broken }
    public enum CivilianHeadwear { None, KnitCap, WorkCap, ClothBand }
    public enum CivilianWear { MendedPatch, DiagonalStrap, BreastPocket, KnitCollar, TornHem, NameStrip, ShoulderRepair, ZipGuard }
    public enum InfectedFabricPattern { Plain, Stripes, Checks }
    public enum CrowdClothingContext { Everyday, Rural, Civic, Evacuation, Market, Industrial, Woodland, Medical }
    public static class InfectedFabricAppearance
    {
        public static bool Supported(string material)=>material is "Cloth_shirt" or "Cloth_hoodie" or "Cloth_tshirt";
        public static InfectedFabricPattern Pattern(InfectedAttire attire,int id,string material)
        {
            if(attire!=InfectedAttire.Civilian||!Supported(material))return InfectedFabricPattern.Plain;
            unchecked{uint x=(uint)id^0xe834a197u;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;x^=x>>16;return (InfectedFabricPattern)(x%3);}
        }
        public static string Asset(string material,InfectedFabricPattern pattern)=>Supported(material)&&pattern!=InfectedFabricPattern.Plain?
            material.ToLowerInvariant()+"_infected_"+(pattern==InfectedFabricPattern.Stripes?"stripe":"check"):null;
        public static int IdFor(int kind,string model,string material,InfectedFabricPattern pattern,int ordinal=0)
        {
            for(int id=100;id<3000;id++)if(InfectedModelAppearance.Desired(kind,id)==model&&Pattern(InfectedAttire.Civilian,id,material)==pattern)
                {if(ordinal--<=0)return id;}
            return -1;
        }
    }
    public enum InfectedPosture { LooseArms, Slumped, Tilted, AsymmetricReach }
    public readonly struct InfectedPosturePose
    {
        public readonly float SpinePitch,SpineRoll,HeadPitch,HeadYaw,LeftArm,RightArm;
        public InfectedPosturePose(float spinePitch,float spineRoll,float headPitch,float headYaw,float leftArm,float rightArm)
        {SpinePitch=spinePitch;SpineRoll=spineRoll;HeadPitch=headPitch;HeadYaw=headYaw;LeftArm=leftArm;RightArm=rightArm;}
    }
    public static class InfectedPostureAppearance
    {
        static uint Hash(int id)
        {unchecked{uint x=(uint)id^0xa781cd53u;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);}}
        public static InfectedPosture Profile(int id)=>(InfectedPosture)(Hash(id)%4);
        public static bool Eligible(int kind,int id,InfectedVariant variant,bool armored,bool firefighter,bool injured)
            =>kind is 1 or 2&&variant==InfectedVariant.Classic&&!armored&&!firefighter&&!injured&&InfectedAppearance.Attire(id,armored,firefighter,variant)==InfectedAttire.Civilian;
        public static InfectedPosturePose Pose(int id,float phase,float moving,float weight)
        {
            float w=System.Math.Max(0,System.Math.Min(1,weight)),side=(Hash(id)&8)==0?-1:1;
            float sway=(float)System.Math.Sin(phase)*System.Math.Max(0,System.Math.Min(1,moving));
            return Profile(id) switch {
                InfectedPosture.Slumped=>new(12*w,side*2*w,13*w,0,16*w,22*w),
                InfectedPosture.Tilted=>new(3*w,side*(11+2*sway)*w,-4*w,side*9*w,side*7*w,-side*7*w),
                InfectedPosture.AsymmetricReach=>new(7*w,side*5*w,-5*w,side*5*w,(side>0?-19:23)*w,(side>0?23:-19)*w),
                _=>new(1*w,side*(3+3*sway)*w,-3*w,side*3*w,13*w,10*w)
            };
        }
    }
    public static class InfectedAppearance
    {
        public static InfectedAttire Attire(int id,bool armored,bool firefighter,InfectedVariant variant)
        {
            if(id is Parcel.CinderStalker or Parcel.CinderCrawler or Parcel.CinderSubject or Parcel.CinderSoldier or Parcel.ContainmentDrifter or Parcel.CryptKeeper or Parcel.SwarmedCorpse)return InfectedAttire.Authored;
            if(firefighter)return InfectedAttire.FireCrew;
            if(armored)return InfectedAttire.Officer;
            switch(variant)
            {
                case InfectedVariant.Bramble:return InfectedAttire.Wilderness;
                case InfectedVariant.Wader:return InfectedAttire.Rain;
                case InfectedVariant.Caller:return InfectedAttire.Worksite;
                case InfectedVariant.WardDrifter:return InfectedAttire.Patient;
                case InfectedVariant.Listener:return InfectedAttire.Listener;
                case InfectedVariant.Shade:return InfectedAttire.Shade;
                case InfectedVariant.MireCrawler:return InfectedAttire.Mire;
            }
            // Fort Ashfall uses these four fixed ordinary authored encounter IDs.
            // Listener and WardDrifter retain their existing specialized identity.
            if(variant==InfectedVariant.Classic&&id is 16550 or 16552 or 16553 or 16555)return InfectedAttire.Military;
            // Rooms.cs creates institution occupants as 9000 + floor ID * 10 + index.
            int campus=(id-9000)/10;
            if(id>=9000)
            {
                if(campus==Parcel.School || campus==Parcel.School+400)return InfectedAttire.Academic;
                if(campus==Parcel.Prison || campus==Parcel.Prison+400)return InfectedAttire.Detention;
                if(campus==Parcel.Mall || campus==Parcel.Mall+400)return InfectedAttire.Retail;
            }
            return InfectedAttire.Civilian;
        }
        static uint Hash(int id)
        {
            unchecked{uint x=(uint)id+0x9e3779b9u;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);}
        }
        public static int Pattern(int id)=>(int)(Hash(id)%4);
        // Independently salted material slots: a brown jacket does not
        // imply brown trousers, pale skin, or the same hairstyle tint.
        // Pattern remains a stable 0..3 legacy bucket for existing callers.
        static int Swatch(int id,int salt,int count)
        {
            unchecked{return (int)(Hash(id^salt)%((uint)count));}
        }
        static int Pick(int[] colors,int id,int salt)=>colors[Swatch(id,salt,colors.Length)];
        // A restrained third of the *existing* supplemental cohort wears
        // faded colours reminiscent of its original county district. This is
        // ordinary civilian styling, not a new type, armor, or role mechanic.
        // Identity is encoded in the original spawn ID, never current location.
        public static CrowdClothingContext CrowdContext(int id)
        {
            if(!Expedition.SupplementalIdentity(id))return CrowdClothingContext.Everyday;
            int key=id-Expedition.CrowdIdentityBase,slot=key%64;
            if(slot%3!=1)return CrowdClothingContext.Everyday;
            return (key/64) switch
            {
                0=>CrowdClothingContext.Rural,1=>CrowdClothingContext.Civic,2=>CrowdClothingContext.Evacuation,
                5=>CrowdClothingContext.Market,6=>CrowdClothingContext.Industrial,7=>CrowdClothingContext.Woodland,
                8=>CrowdClothingContext.Medical,_=>CrowdClothingContext.Everyday
            };
        }
        static readonly int[] RuralCrowd={0x9b956f,0x8e765e,0x77918a,0x9b8669};
        static readonly int[] CivicCrowd={0x91a3af,0xa29aaf,0x9d9285,0x767e97};
        static readonly int[] EvacuationCrowd={0xad8b62,0x89928a,0xa76b67,0x7f889d};
        static readonly int[] MarketCrowd={0xa07883,0x679b94,0x9f9171,0x8d738e};
        static readonly int[] IndustrialCrowd={0x9a704d,0x748ca4,0xb69a60,0x717e76};
        static readonly int[] WoodlandCrowd={0x8d9a71,0x90967f,0x9c8170,0x758d8a};
        static readonly int[] MedicalCrowd={0x91b6b0,0xbac4b3,0x879eb4,0xa1aaa0};
        public static int CrowdTopTint(int id)
        {
            var colors=CrowdContext(id) switch
            {
                CrowdClothingContext.Rural=>RuralCrowd,CrowdClothingContext.Civic=>CivicCrowd,
                CrowdClothingContext.Evacuation=>EvacuationCrowd,CrowdClothingContext.Market=>MarketCrowd,
                CrowdClothingContext.Industrial=>IndustrialCrowd,CrowdClothingContext.Woodland=>WoodlandCrowd,
                CrowdClothingContext.Medical=>MedicalCrowd,_=>null
            };
            return colors==null?-1:Pick(colors,id,0x405ae639);
        }
        static readonly int[] Civilian={0x837667,0x75868b,0x78645d,0x727c66,0x555e70,0x9a8669,0x6b5360,0x4f6663,0x96928a,0x7f8d78};
        // Occasional faded everyday colors remain readable at normal
        // gameplay zoom, rather than dressing every former civilian in
        // nearly identical charcoal or khaki. No special uniform changes.
        static readonly int[] CivilianContrast={0xb36669,0xc2a05d,0x79aeb0,0xc0b7a0,0x9f8daf,0xb88466};
        public const int CivilianContrastCount=6;
        public static int ContrastIndex(int id)=>Swatch(id,0x56dd4a31,4)==0?Swatch(id,0x17a9fd83,CivilianContrast.Length):-1;
        public static int ContrastIdFor(int kind,string model,int color)
        {
            for(int id=100;id<3000;id++)if(ContrastIndex(id)==color&&Attire(id,false,false,InfectedVariant.Classic)==InfectedAttire.Civilian&&InfectedModelAppearance.Desired(kind,id)==model)return id;
            return -1;
        }
        static readonly int[] Hair={0x4b4239,0x756b58,0x3e3833,0x8a8274,0x5e4435,0xaaa397,0x514344,0x373c3a};
        static readonly int[] Skin={0x9ba69e,0x83928b,0xa9b1a2,0x8d867d,0x6e7770,0xb7b1a2,0x7c7068,0x989a83};
        static readonly int[] Denim={0x646a6a,0x555e66,0x776e5e,0x66675e,0x465263,0x40463f,0x8a8374,0x64606b};
        static readonly int[] Shoes={0x494b46,0x71604e,0x45464e,0x686558,0x594843,0x858075};
        static readonly int[] Inner={0x8a8175,0x596261,0x9c978a,0x77716b,0x525a6b,0x817963,0x6c5f60,0xaaa394};
        static readonly int[] Repair={0x918a76,0x555b59,0x6b6759,0xa29a87,0x786252,0x727d79};
        static readonly int[] HeadwearColors={0x7d6a56,0x6d8279,0x6b7485,0x9c8b73,0x77555c};
        public static CivilianHeadwear Headwear(InfectedAttire attire,int id,int kind)
            =>attire!=InfectedAttire.Civilian||kind is not (1 or 2)||Swatch(id,0x6c7a1d53,4)!=0?CivilianHeadwear.None:(CivilianHeadwear)(1+Swatch(id,0x4a9d0c35,3));
        public static int HeadwearTint(int id)=>Pick(HeadwearColors,id,0x235a8f13);
        public static int HeadwearIdFor(int kind,string model,CivilianHeadwear style)
        {
            for(int id=100;id<3000;id++)
                if(InfectedModelAppearance.Desired(kind,id)==model&&Headwear(Attire(id,false,false,InfectedVariant.Classic),id,kind)==style)return id;
            return -1;
        }
        static readonly int[] EyewearColors={0x494740,0x79634f,0x5e6c67,0x714e45};
        public static CivilianEyewear Eyewear(InfectedAttire attire,int id,int kind)
            =>attire!=InfectedAttire.Civilian||kind is not (1 or 2)||Swatch(id,0x61e5d13b,5)!=0?CivilianEyewear.None:(CivilianEyewear)(1+Swatch(id,0x145c3ab7,3));
        public static int EyewearTint(int id)=>Pick(EyewearColors,id,0x1a8327d9);
        public static int EyewearIdFor(int kind,string model,CivilianEyewear style)
        {
            for(int id=100;id<3000;id++)
                if(InfectedModelAppearance.Desired(kind,id)==model&&Eyewear(Attire(id,false,false,InfectedVariant.Classic),id,kind)==style)return id;
            return -1;
        }
        public static CivilianWear Wear(int id)=>(CivilianWear)Swatch(id,0x3157da29,8);
        public static int WearIdFor(int kind,string model,CivilianWear wear)
        {
            for(int id=100;id<3000;id++)if(Wear(id)==wear&&InfectedModelAppearance.Desired(kind,id)==model)return id;
            return -1;
        }
        public static int WearTint(int id)=>Pick(Repair,id,0x467bb95d);
        public static bool IndividualSkin(InfectedAttire attire)=>attire is InfectedAttire.Civilian or InfectedAttire.Academic or InfectedAttire.Detention or InfectedAttire.Retail or InfectedAttire.Officer or InfectedAttire.FireCrew or InfectedAttire.Military;
        static int RoleTop(InfectedAttire attire,int p)=>attire switch {
            InfectedAttire.Academic=>p switch {0=>0x566677,1=>0x827e6f,2=>0x655967,_=>0x69766e},
            InfectedAttire.Detention=>p switch {0=>0x9a7858,1=>0x96826e,2=>0x896c50,_=>0xa58d6c},
            InfectedAttire.Retail=>p switch {0=>0x685a62,1=>0x5c7776,2=>0x746b61,_=>0x57616d},
            InfectedAttire.Officer=>p switch {0=>0x465766,1=>0x53636b,2=>0x3e4d5b,_=>0x4d5860},
            InfectedAttire.Military=>p switch {0=>0x555f4e,1=>0x6b6d56,2=>0x67634d,_=>0x4e5d54},
            InfectedAttire.FireCrew=>p switch {0=>0x8a7453,1=>0x7d684d,2=>0x94805d,_=>0x796d58},
            InfectedAttire.Wilderness=>p%2==0?0x677652:0x807356,InfectedAttire.Rain=>p%2==0?0x577f87:0x658581,
            InfectedAttire.Worksite=>p%2==0?0xa47d43:0x87714f,InfectedAttire.Patient=>p%2==0?0xb0c8c0:0xa7bbb5,
            InfectedAttire.Listener=>p%2==0?0x5c6470:0x68606a,InfectedAttire.Shade=>p%2==0?0x594951:0x535361,
            InfectedAttire.Mire=>p%2==0?0x536951:0x61745c,_=>-1};
        // Named special subjects remain authored; preserve non-classic type
        // identity and eyes. Individual classic adults have distinct decay
        // skin tints while retaining the existing textured skin/decay shader.
        public static int Tint(InfectedAttire attire,int id,string material)
        {
            if(attire==InfectedAttire.Authored)return -1;
            if(material=="Skin")return IndividualSkin(attire)?Pick(Skin,id,0x1387bacd):-1;
            if(material.StartsWith("Hair_"))return Pick(Hair,id,0x219635f3);
            if(material=="Cloth_boots")return attire==InfectedAttire.FireCrew?0x4b4941:attire==InfectedAttire.Rain||attire==InfectedAttire.Mire?0x454f44:Pick(Shoes,id,0x7611943d);
            if(material=="Cloth_jeans")return attire switch {
                InfectedAttire.Officer=>0x424d58,InfectedAttire.Military=>Pick(Denim,id,0x592bd8f1),InfectedAttire.FireCrew=>0x5d5141,InfectedAttire.Detention=>0x817568,
                InfectedAttire.Patient=>0x9caeaa,InfectedAttire.Rain=>0x506b70,InfectedAttire.Mire=>0x4f5b45,_=>Pick(Denim,id,0x592bd8f1)};
            if(!material.StartsWith("Cloth_"))return -1;
            if(attire==InfectedAttire.Civilian)
            {
                // Distinct actual garment materials rather than one flat
                // outfit color; new source silhouettes use these same names.
                int regionTint=CrowdTopTint(id);
                if(regionTint>=0&&(material is "Cloth_shirt" or "Cloth_hoodie" or "Cloth_jacket" or "Cloth_tshirt"))return regionTint;
                int contrast=ContrastIndex(id);
                if(contrast>=0&&(material is "Cloth_shirt" or "Cloth_hoodie" or "Cloth_jacket"))
                    return CivilianContrast[contrast];
                if(material=="Cloth_tshirt")return Pick(Inner,id,0x3a4987c5);
                return Pick(Civilian,id,material=="Cloth_hoodie"?0x28d748f1:material=="Cloth_jacket"?0x4c02ac13:0x29578ad7);
            }
            return RoleTop(attire,Pattern(id));
        }
        // Existing seven specialized silhouettes stay intact. Only classic
        // humans get restrained clothing trim, at most two physical pieces.
        public static int TrimCount(InfectedAttire attire)=>attire switch {
            InfectedAttire.Civilian or InfectedAttire.Academic or InfectedAttire.Retail or InfectedAttire.Detention=>1,
            InfectedAttire.Officer or InfectedAttire.FireCrew or InfectedAttire.Military=>2,_=>0};
    }
}
