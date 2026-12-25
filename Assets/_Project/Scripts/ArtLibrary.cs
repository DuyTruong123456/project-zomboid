using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    // Share one material per finish across furniture, architecture and outfits.
    sealed class ArtLibrary
    {
        readonly Material paint;
        public Material HomeFinish(string key,int style)=>Surface(key,100+style);
        public Material BaseFinish=>paint;
        public Material BlackridgeSteel=>Surface("Pipe",0);
        public Material BlackridgePanel=>Surface("Enamel",0);
        readonly Mesh[] civilianSeamMeshes=new Mesh[8];
        public Mesh CivilianSeam(CivilianWear style)=>civilianSeamMeshes[(int)style]??=CivilianWearMesh.Build(style);
        public Material CivilianCloth=>Surface("Pack",0);
        public Material CollectorHardware=>Surface("Pipe",0);
        public Material BlackridgeFloorFinish(bool upper)=>Surface(upper?"BlackridgeCellFloor":"BlackridgeIntakeFloor",0);
        public Material FortFloorFinish(bool aid)=>Surface(aid?"FortAidFloor":"FortUtilityFloor",0);
        public Material MallGarageFinish(bool deck)=>Surface(deck?"MallGarageDeck":"MallGarageAsphalt",0);
        public Material PoliceFloorFinish(bool upper)=>Surface(upper?"PoliceDetentionFloor":"PoliceReceptionFloor",0);
        public Material FireFloorFinish(bool upper)=>Surface(upper?"FireTrainingFloor":"FireServiceFloor",0);
        public Material CinemaFloorFinish(bool booth)=>Surface(booth?"CinemaBoothFloor":"CinemaAuditoriumFloor",0);
        public Material AircraftFloorFinish=>Surface("AirportCabinFloor",0);
        public Material TerminalFloorFinish=>Surface("AirportTerminalFloor",0);
        public Material WoodlandDetail(string key)=>Surface(key,0);
        public Material ResidenceFloorFinish(ResidenceFinish finish)=>Surface("ResidenceFloor"+finish,0);
        public Material ClinicalDispensingFloor=>Surface("MedicalDispensingFloor",0);
        public Material MercyApproachFinish=>Surface("MercyApproachConcrete",0);
        public Material HospitalCubicleFinish(bool fabric)=>Surface(fabric?"HospitalPleat":"HospitalRail",0);
        public Material VergeGrowthFinish(CountySeason season)=>Surface("RoadVerges", (int)season);
        public Material RegionalShoulderFinish(bool gravel)
        {
            var mat=Surface(gravel?"RegionalRoadGravel":"RegionalRoadPackedEarth",0);
            if(streetCondition!=(StreetSurfaceCondition)(-1))ApplyRegionalShoulderWeather(mat,gravel);
            return mat;
        }
        public Material GasStopFinish(int piece)=>Surface("GasStop",piece);
        public Material WillowYardFinish(int piece)=>Surface("WillowYard",piece);
        public Material HealthyHair(string name)=>Surface(name,0);
        readonly Dictionary<string,Material> healthyEyeFinishes=new();
        // The pinned source Cornea is a translucent untextured outer shell.
        // Its UV points directly to the black texture swatch; assigning the
        // old opaque eye map to it physically hides the iris and sclera.
        // All healthy opt-in actors share these separate materials; do not
        // mutate the existing infected/NPC surface cache.
        public Material HealthyEyeFinish(string name)
        {
            if(name!="Eye"&&name!="Iris"&&name!="Cornea")return null;
            if(healthyEyeFinishes.TryGetValue(name,out var cached))return cached;
            var source=name=="Cornea"?Resources.Load<Material>("Art/HealthyCornea"):Surface(name,0);
            var m=new Material(source?source:paint){name=name,enableInstancing=true};
            if(name=="Cornea")
            {
                m.SetTexture("_BaseMap",Texture2D.whiteTexture);m.SetColor("_BaseColor",new Color(1,1,1,.08f));
                m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",.97f);
                m.SetFloat("_Surface",1);m.SetFloat("_Blend",0);m.SetFloat("_AlphaClip",0);
                m.SetFloat("_SrcBlend",(int)BlendMode.SrcAlpha);m.SetFloat("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_SrcBlendAlpha",(int)BlendMode.One);m.SetFloat("_DstBlendAlpha",(int)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite",0);m.SetFloat("_Cull",(int)CullMode.Back);
                m.DisableKeyword("_ALPHATEST_ON");m.DisableKeyword("_ALPHAPREMULTIPLY_ON");m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.SetOverrideTag("RenderType","Transparent");m.renderQueue=(int)RenderQueue.Transparent;
                m.SetShaderPassEnabled("ShadowCaster",false);m.SetShaderPassEnabled("DepthOnly",false);
                m.SetShaderPassEnabled("DepthNormals",false);
            }
            else
            {
                m.SetFloat("_Smoothness",name=="Eye"?.75f:.70f);
                m.SetColor("_BaseColor",name=="Eye"?Color.white:ColorOf(0x6d4728));
            }
            healthyEyeFinishes[name]=m;return m;
        }

        readonly Dictionary<OriginAccessoryStyle,Mesh> originAccessoryMeshes=new();
        readonly List<Mesh> originFittedMeshes=new();
        public Mesh CreateOriginFittedMesh(string name){var m=new Mesh{name=name};originFittedMeshes.Add(m);return m;}
        public Mesh OriginWearMesh(OriginAccessoryStyle style)
        {
            if(!originAccessoryMeshes.TryGetValue(style,out var mesh))
                originAccessoryMeshes[style]=mesh=OriginAccessoryMesh.Build(style);
            return mesh;
        }
        public Material OriginWearMaterial(OriginAccessoryStyle style)=>style switch {
            OriginAccessoryStyle.Hardware=>Surface("Steel",0),
            OriginAccessoryStyle.WeatheredBadge=>paint,
            _=>Surface("Pack",0)};
        readonly Dictionary<string,GameObject> originals=new();
        readonly Dictionary<(string,int),Material> finishes=new();
        readonly Dictionary<string,Material> playerFabricDetails=new();
        // Two bounded player-only materials. The real imported garment albedo,
        // shader and native settings are retained; existing NPC/infected
        // shirt/hoodie surface cache entries are never mutated.
        public Material PlayerFabricDetail(string name)
        {
            if(!OriginFabricDetailAppearance.Supported(name))return null;
            if(playerFabricDetails.TryGetValue(name,out var found))return found;
            var original=Surface(name,0);
            var normal=Resources.Load<Texture2D>("Art/Maps/"+OriginFabricDetailAppearance.NormalMap(name));
            if(!normal)return original; // safe fallback if an asset is unavailable
            var detail=new Material(original){name=name,enableInstancing=true};
            detail.SetTexture("_BumpMap",normal);detail.EnableKeyword("_NORMALMAP");detail.SetFloat("_BumpScale",.8f);
            return playerFabricDetails[name]=detail;
        }
        readonly Dictionary<string,Texture2D> maps=new();
        public Texture2D InfectedFabricTexture(string material,InfectedFabricPattern pattern)
        {
            string asset=InfectedFabricAppearance.Asset(material,pattern);
            if(asset==null)return null;
            if(!maps.TryGetValue(asset,out var texture))maps[asset]=texture=Resources.Load<Texture2D>("Art/Maps/"+asset);
            return texture;
        }
        readonly Dictionary<int,Material> templates=new();
        public ArtLibrary(Material surface) { paint=surface; }

        static Color ColorOf(int hex)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
        public Material RegionalIntersectionFinish(int variant)=>Surface("worn_asphalt",variant);
        Material Surface(string key,int variant)
        {
            if(finishes.TryGetValue((key,variant),out var result)) return result;
            string map=key;
            int color=0xffffff;
            float gloss=.19f,metal=0;
            bool cut=false;
            Color glow=Color.black;
            switch(key)
            {
                case "Plaster":
                    map=variant==0?"blue_plaster_weathered":variant==1?"painted_brick":
                        variant%2==0?"rough_plaster_brick":"peeling_painted_wall";
                    color=variant==0?0xabc2b7:variant==1?0xc7d0c1:0xd3bfa0; break;
                case "Floor":
                    map=variant==0?"old_wooden_floor_02":variant==1?"old_linoleum_flooring_01":
                        variant%2==0?"wood_planks_dirt":"cracked_concrete_02";
                    color=0xcdbda8;break;
                case "ResidenceFloorHoneyBoards":map="old_wooden_floor_02";color=0xc6ad8b;gloss=.20f;break;
                case "ResidenceFloorDarkBoards":map="wood_planks_dirt";color=0x95816b;gloss=.14f;break;
                case "ResidenceFloorCabinBoards":map="old_wooden_floor_02";color=0xa98c6c;gloss=.08f;break;
                case "ResidenceFloorBirch":map="wood_planks_dirt";color=0xe5cba0;gloss=.19f;break;
                case "ResidenceFloorAsh":map="wood_planks_dirt";color=0x8a999c;gloss=.12f;break;
                case "ResidenceFloorRedwood":map="old_wooden_floor_02";color=0xac6350;gloss=.23f;break;
                case "ResidenceFloorIndigo":map="dirty_carpet";color=0x415479;gloss=.04f;break;
                case "ResidenceFloorPlum":map="dirty_carpet";color=0x81485c;gloss=.04f;break;
                case "ResidenceFloorSand":map="dirty_carpet";color=0xd2ab74;gloss=.04f;break;
                case "ResidenceFloorBlueCarpet":map="dirty_carpet";color=0x718492;gloss=.055f;break;
                case "ResidenceFloorOliveCarpet":map="dirty_carpet";color=0x879076;gloss=.055f;break;
                case "ResidenceFloorRussetCarpet":map="dirty_carpet";color=0x986d64;gloss=.055f;break;
                case "ResidenceFloorCreamVinyl":map="old_linoleum_flooring_01";color=0xe2d9c0;gloss=.27f;break;
                case "ResidenceFloorSlateVinyl":map="medical_vinyl_sheet";color=0x8aaba9;gloss=.21f;break;
                case "RailBallast":map="rail_ballast";color=0xbeb6a7;gloss=.10f;break;
                case "RegionalRoadPackedEarth":map="woodland_packed_trail";color=0xb5a38b;gloss=.08f;break;
                case "RegionalRoadGravel":map="rail_ballast";color=0xaaa398;gloss=.10f;break;
                case "RailTie":map="wood_planks_dirt";color=0x7c6855;gloss=.14f;break;
                case "RailPaint":map="rusty_painted_metal";color=0xa96745;gloss=.23f;metal=.22f;break;
                case "RailDoor":map="rusty_painted_metal";color=0x86614b;gloss=.20f;metal=.22f;break;
                case "RailRust":map="rusty_painted_metal";color=0x84614c;gloss=.18f;metal=.27f;break;
                case "RailDark":map="rusty_painted_metal";color=0x565e5c;gloss=.30f;metal=.51f;break;
                case "RailSteel":map=null;color=0x858c8c;gloss=.48f;metal=.67f;break;
                case "RailStencil":map="rusty_painted_metal";color=0xc8bca0;gloss=.20f;break;
                case "RailSafety":map="rusty_painted_metal";color=0xb59846;gloss=.23f;metal=.22f;break;
                case "RailCargo":map="wood_planks_dirt";color=0x967b59;gloss=.13f;break;
                case "RoadVerges":
                    map="roadside_weed_rgba";cut=true;gloss=.08f;
                    color=variant switch {1=>0xffe0b8,2=>0xe8d3a4,3=>0xf0ffd8,_=>0xf0ffd2};break;
                case "GasStop":
                    map=variant==4?"plastered_wall_02":"rusty_painted_metal";
                    color=variant switch {0=>0x8c8c7b,1=>0x94554b,2=>0xb29c75,3=>0x403e39,_=>0x9b8c6d};
                    gloss=variant==4?.12f:.23f;metal=variant==4?0:.10f;break;
                case "WillowYard":
                    map=variant switch {0=>"worn_asphalt",4=>"wood_planks_dirt",5=>"cracked_concrete_02",
                        6 or 7=>"plastered_wall_02",_=>"rusty_painted_metal"};
                    color=variant switch {0=>0x8c9a8b,1=>0xa08a60,2=>0x895d4d,3=>0x736d60,
                        4=>0x705a49,5=>0x6c695c,6=>0xa59773,7=>0xb2ad93,_=>0x657c74};
                    gloss=variant is 1 or 2 or 3 or 8?.23f:.10f;
                    metal=variant is 1 or 2 or 3 or 8?.11f:0;
                    break;
                case "MallScreen":map=null;color=0x354b4d;gloss=.54f;glow=new Color(.035f,.09f,.09f);break;
                case "MallDisplayLight":map=null;color=0x8c8065;gloss=.28f;glow=new Color(.18f,.13f,.065f);break;
                case "MallForm":map=null;color=0xb4aa93;gloss=.19f;break;
                case "MallFabricOchre":map="mall_fabric";color=0x98633c;gloss=.08f;break;
                case "MallFabricMoss":map="mall_fabric";color=0x657a5b;gloss=.08f;break;
                case "FortPanel":map="rusty_painted_metal";color=0x9aa48c;gloss=.18f;break;
                case "FortRoofSheet":map="rusty_painted_metal";color=0x838f79;gloss=.23f;metal=.13f;break;
                case "FortGlass":map=null;color=0x536c70;gloss=.68f;break;
                case "FortUtilityFloor":map="concrete_pavement_02";color=0xa8aba0;gloss=.16f;break;
                case "MercyApproachConcrete":map="cracked_concrete_02";color=0xa9aca3;gloss=.11f;break;
                case "FortAidFloor":map="medical_vinyl_sheet";color=0xdde2d6;gloss=.26f;break;
                case "FortSteel":map="rusty_painted_metal";color=0x687762;gloss=.31f;metal=.39f;break;
                case "FortCanvas":map="mall_fabric";color=0x87906c;gloss=.10f;break;
                case "FortBedding":map="mall_fabric";color=0xb1ad91;gloss=.09f;break;
                case "FortRubber":map=null;color=0x2e342f;gloss=.12f;break;
                case "FortLaminate":map="plastered_wall_02";color=0x9b9b80;gloss=.29f;break;
                case "FortAidVinyl":map=null;color=0x769b91;gloss=.40f;break;
                case "FortPale":map=null;color=0xc8c9b5;gloss=.27f;break;
                case "MallCladding":map="rusty_painted_metal";color=0xbcc5bf;gloss=.29f;break;
                case "MallStone":map="concrete_pavement_02";color=0xadb5af;gloss=.17f;break;
                case "MallPlaster":map="plastered_wall_02";color=0xd4dad0;gloss=.16f;break;
                case "MallGarageAsphalt":map="worn_asphalt";color=0xa4a39c;gloss=.16f;break;
                case "MallGarageDeck":map="concrete_pavement_02";color=0xb8b3a7;gloss=.13f;break;
                case "MallRubber":map=null;color=0x252c2c;gloss=.12f;break;
                case "MallLaminate":map=null;color=0x617f7d;gloss=.34f;break;
                case "MallSteel":map=null;color=0x858e89;gloss=.44f;metal=.55f;break;
                case "MallDark":map=null;color=0x29383a;gloss=.19f;break;
                case "MallGlass":map=null;color=0x577c7d;gloss=.72f;break;
                case "MallBoard":map="mall_cardboard";color=0xa58a64;gloss=.12f;break;
                case "MallTape":map=null;color=0xc1b194;gloss=.43f;break;
                case "MallPaper":map=null;color=0xcbc9b3;gloss=.11f;break;
                case "SchoolBrick":map="school_brick";color=0xe8d9cf;gloss=.12f;break;
                case "SchoolStone":map="concrete_pavement_02";color=0xc2bdb1;gloss=.14f;break;
                case "SchoolWallPaint":map="plastered_wall_02";color=0xdbded0;gloss=.15f;break;
                case "SchoolGlass":map=null;color=0x536e70;gloss=.72f;break;
                case "SchoolLaminate":map=null;color=0x7f9b88;gloss=.31f;break;
                case "SchoolBirch":map="wood_planks_dirt";color=0xc2b295;gloss=.28f;break;
                case "SchoolSteel":map=null;color=0x707d78;gloss=.41f;metal=.58f;break;
                case "SchoolRubber":map=null;color=0x2d3532;gloss=.17f;break;
                case "SchoolPlastic":map=null;color=0x5d836d;gloss=.33f;break;
                case "PoliceReceptionFloor":map="civic_terrazzo";color=0xd5d9d6;gloss=.29f;break;
                case "PoliceLaminate":map=null;color=0x465963;gloss=.32f;break;
                case "PoliceStone":map="plastered_wall_02";color=0x9daba8;gloss=.42f;break;
                case "PoliceSteel":map=null;color=0x747e83;gloss=.43f;metal=.66f;break;
                case "PoliceRubber":map=null;color=0x252d31;gloss=.12f;break;
                case "PoliceMasonry":map="painted_brick";color=0xb3ada0;gloss=.13f;break;
                case "PolicePlinth":map="cracked_concrete_02";color=0x6a7271;gloss=.15f;break;
                case "PoliceWallPaint":map="plastered_wall_02";color=0xd3d0c3;gloss=.16f;break;
                case "PoliceGlass":map=null;color=0x526d7b;gloss=.74f;break;
                case "FireRedPaint":map="rusty_painted_metal";color=0x9a4738;gloss=.27f;metal=.18f;break;
                case "FirePowderSteel":map=null;color=0x8b9293;gloss=.42f;metal=.63f;break;
                case "FireDarkRubber":map=null;color=0x3a3d3a;gloss=.12f;break;
                case "FireFadedLabel":map=null;color=0xc6bea1;gloss=.09f;break;
                case "FireBrick":map="painted_brick";color=0xa25b46;gloss=.14f;break;
                case "FireConcrete":map="cracked_concrete_02";color=0xa7aaa0;gloss=.12f;break;
                case "FireGlass":map=null;color=0x536b70;gloss=.70f;break;
                case "FireInteriorPaint":map="plastered_wall_02";color=0xcac7b8;gloss=.17f;break;
                case "FireServiceFloor":map="concrete_pavement_02";color=0x898e85;gloss=.14f;break;
                case "FireTrainingFloor":map="medical_vinyl_sheet";color=0xd3cdb8;gloss=.27f;break;
                case "CinemaFabric":map="denim_fabric";color=0x8c3e50;gloss=.13f;break;
                case "CinemaCurtain":map="denim_fabric";color=0x642b41;gloss=.08f;break;
                case "CinemaShell":map=null;color=0x3b303a;gloss=.26f;break;
                case "CinemaSteel":map=null;color=0x8e9495;gloss=.45f;metal=.56f;break;
                case "CinemaRubber":map=null;color=0x302d30;gloss=.13f;break;
                case "CinemaLens":map=null;color=0x37525b;gloss=.71f;glow=new Color(.001f,.002f,.002f);break;
                case "CinemaStone":map="plastered_wall_02";color=0xc8ae84;gloss=.18f;break;
                case "CinemaBand":map=null;color=0x7e3548;gloss=.28f;break;
                case "CinemaGold":map=null;color=0xa98a50;gloss=.44f;metal=.57f;break;
                case "CinemaGlass":map=null;color=0x4b6064;gloss=.65f;break;
                case "CinemaMarqueeBulb":map=null;color=0x746251;gloss=.53f;glow=new Color(.001f,.001f,.001f);break;
                case "CinemaAuditoriumFloor":map="dirty_carpet";color=0x7c3445;gloss=.07f;break;
                case "CinemaBoothFloor":map="medical_vinyl_sheet";color=0xc9bdad;gloss=.24f;break;
                case "AirportLaminate":map=null;color=0xa5b3b6;gloss=.38f;break;
                case "AirportSteel":map=null;color=0x969fa3;gloss=.52f;metal=.68f;break;
                case "AirportDark":map=null;color=0x3d5260;gloss=.26f;break;
                case "AirportFabric":map="denim_fabric";color=0x577c8d;gloss=.16f;break;
                case "AirportRubber":map=null;color=0x30383b;gloss=.12f;break;
                case "AirportScreen":map=null;color=0x385459;gloss=.65f;glow=new Color(.001f,.001f,.001f);break;
                case "AirportAluminum":map=null;color=0xb9c5c7;gloss=.42f;metal=.48f;break;
                case "AirportHullStripe":map=null;color=0x436f7e;gloss=.34f;break;
                case "AirportGlass":map=null;color=0x536c77;gloss=.66f;break;
                case "AirportCabinFloor":map="dirty_carpet";color=0x536577;gloss=.09f;break;
                case "AirportTerminalFloor":map="concrete_pavement_02";color=0xb1b8b2;gloss=.24f;break;
                case "AirportWallPaint":map="plastered_wall_02";color=0xd1d6cf;gloss=.18f;break;
                case "AirportConcrete":map="cracked_concrete_02";color=0x9ca7a5;gloss=.14f;break;
                case "WildBerryLeaf":map=null;color=0x557c43;gloss=.18f;break;
                case "WildBerryStem":map=null;color=0x5c6340;gloss=.11f;break;
                case "WildBerryFruit":map=null;color=0x74354c;gloss=.38f;break;
                case "WildBerryHighlight":map=null;color=0x91485a;gloss=.44f;break;
                case "PoliceDetentionFloor":map="cracked_concrete_02";color=0x929c9b;gloss=.09f;break;
                case "WoodlandCedarBark":map="PH_pine_sapling_small_0";color=0xb3a58d;gloss=.08f;break;
                case "WoodlandBirchBark":map="woodland_birch_bark";color=0xf0f0e4;gloss=.08f;break;
                case "WoodlandDeadBark":map="PH_dead_tree_trunk_0";color=0xb7b0a0;gloss=.06f;break;
                case "WoodlandPineFoliage":map="PH_pine_sapling_small_1";color=0xa7b5a0;gloss=.08f;break;
                case "WoodlandFallenLeaf":map="woodland_broadleaf_rgba";color=0xb6a17d;cut=true;gloss=.12f;break;
                case "WoodlandBroadleaf":map="woodland_broadleaf_rgba";color=0xffffff;cut=true;gloss=.12f;break;
                case "WoodlandTrail":map="woodland_packed_trail";color=0xc6b49a;gloss=.06f;break;
                case "WoodlandDuff":map="leafy_grass";color=0x8d8064;gloss=.04f;break;
                case "Panel": map="wood_plank_wall"; color=variant==0?0x617871:0x747366;break;
                case "ResidenceApplianceEnamel":map=null;color=0xcac6b4;gloss=.30f;metal=.12f;break;
                case "ResidenceApplianceSteel":map=null;color=0x858b89;gloss=.32f;metal=.51f;break;
                case "ResidenceApplianceTrim":map=null;color=0x303434;gloss=.12f;break;
                case "ResidenceApplianceGlass":map=null;color=0x26363a;gloss=.57f;break;
                case "ResidenceChillerLiner":map=null;color=0xd0d3c6;gloss=.28f;break;
                case "ResidencePorcelain":map=null;color=0xd6d4c9;gloss=.40f;break;
                case "ResidenceWardrobeWood":map="wood_planks_dirt";color=0xa58c70;gloss=.10f;break;
                case "ResidenceWardrobePanel":map="wood_planks_dirt";color=0xc2a78b;gloss=.14f;break;
                case "ResidenceWardrobeFabricA":map=null;color=0x65735e;gloss=.05f;break;
                case "ResidenceWardrobeFabricB":map=null;color=0x827c66;gloss=.05f;break;
                case "ResidenceWardrobeFabricC":map=null;color=0x697383;gloss=.05f;break;
                case "ResidenceBedFrame":map="wood_planks_dirt";color=0x725640;gloss=.13f;break;
                case "ResidenceBedSlat":map="wood_planks_dirt";color=0x977957;gloss=.11f;break;
                case "ResidenceBedTicking":map="denim_fabric";color=0xb3aa97;gloss=.06f;break;
                case "ResidenceBedLinen":map="denim_fabric";color=0xc9c1ad;gloss=.05f;break;
                case "ResidenceBedQuilt":map="denim_fabric";color=0x778779;gloss=.04f;break;
                case "ResidenceBedSeam":map="denim_fabric";color=0x4f6056;gloss=.04f;break;
                case "ResidenceHamperFrame":map=null;color=0x6e5740;gloss=.08f;break;
                case "ResidenceHamperReedA":map=null;color=0xb09a76;gloss=.06f;break;
                case "ResidenceHamperReedB":map=null;color=0x8d7555;gloss=.07f;break;
                case "ResidenceHamperLining":map="denim_fabric";color=0x89877a;gloss=.04f;break;
                case "ResidenceClockCase":map="wood_planks_dirt";color=0x76604c;gloss=.16f;break;
                case "ResidenceClockRim":map=null;color=0xa59772;gloss=.34f;metal=.55f;break;
                case "ResidenceClockDial":map=null;color=0xd0c8ab;gloss=.09f;break;
                case "ResidenceClockInk":map=null;color=0x292c28;gloss=.12f;break;
                case "ResidenceWasherWindow":map=null;color=0x8da6a6;gloss=.55f;break;
                case "ResidenceWasherCloth":map=null;color=0x7f9182;gloss=.05f;break;
                case "ResidenceShowerTile":map=null;color=0xa9afa3;gloss=.30f;break;
                case "ResidenceShowerCloth":map=null;color=0x84948c;gloss=.05f;break;
                case "ResidencePorcelainInner":map=null;color=0xa9b4ae;gloss=.34f;break;
                case "ResidenceChillerBin":map=null;color=0x8eaaa3;gloss=.30f;break;
                case "ResidenceKitchenCabinet":map="wood_planks_dirt";color=0xa49785;gloss=.17f;break;
                case "Enamel": map="plastered_wall_02"; color=0xe6deca;break;
                case "Door": map="wood_plank_wall"; color=0xe49257;break;
                case "Trim": map="wood_planks_dirt"; color=0x584438;break;
                case "ResidenceRoofPanel":case "ResidenceRoofRib":
                    bool rib=key=="ResidenceRoofRib";
                    map=ResidentialRoofAppearance.Map(variant,rib);color=ResidentialRoofAppearance.Color(variant,rib);
                    gloss=ResidentialRoofAppearance.Gloss(variant,rib,StreetSurfaceCondition.Dry,false);
                    break;
                case "Grip": map="brown_leather"; color=0x604438;break;
                case "Pack": map="denim_fabric"; color=0x997c56;break;
                case "Pipe":map="rusty_painted_metal";color=0x53838c;break;
                // Medical surfaces share six purposeful physical finishes.
                case "MedicalDispensingFloor":map="medical_vinyl_sheet";color=0xe4e9e3;gloss=.28f;break;
                case "MedicalWallPaint":map="blue_plaster_weathered";color=0xd2d8cc;gloss=.18f;break;
                case "MedicalWallGuard":map="plastered_wall_02";color=0xa1b7af;gloss=.30f;break;
                case "MedicalWallRail":map=null;color=0x587f7e;gloss=.34f;break;
                case "MedicalRoofSurface":map="worn_asphalt";color=0x62696a;gloss=.13f;break;
                case "MedicalRoofSeam":map=null;color=0x40494a;gloss=.16f;break;
                case "MedicalExteriorPanel":map="plastered_wall_02";color=0xb5b7af;gloss=.14f;break;
                case "MedicalExteriorBase":map="cracked_concrete_02";color=0x878c89;gloss=.08f;break;
                case "MedicalWindowGlass":map=null;color=0x53737a;gloss=.69f;break;
                case "MedicalWardStatus":map=null;color=0x303b3c;gloss=.41f;break;
                case "MercyEntryDiffuser":map=null;color=0x4d615f;gloss=.34f;break;
                case "MedicalSteel":map=null;color=0x9ba6ab;gloss=.48f;metal=.72f;break;
                case "MedicalPlastic":map=null;color=0xc6c9be;gloss=.54f;break;
                case "MedicalCeramic":map=null;color=0xd8dcd2;gloss=.68f;break;
                case "MedicalWorktop":map="plastered_wall_02";color=0x9caeaa;gloss=.36f;break;
                case "MedicalVinyl":map=null;color=0x577d83;gloss=.42f;break;
                case "MedicalTray":map=null;color=0x58736e;gloss=.29f;break;
                case "MedicalPaper":map=null;color=0xb7b09a;gloss=.08f;break;
                case "MedicalLinen":map="medical_linen";color=0xe1ded0;gloss=.13f;break;
                case "MedicalRubber":map=null;color=0x30363b;gloss=.15f;break;
                case "MedicalLedgerPaper":map=null;color=0xc5bca2;gloss=.08f;break;
                case "MedicalLedgerInk":map=null;color=0x3d4847;gloss=.07f;break;
                case "MedicalLedgerTab":map=null;color=0x81352d;gloss=.16f;break;
                case "MedicalControl":map=null;color=0x39494e;gloss=.38f;break;
                case "BlackridgeIntakeFloor":map="civic_terrazzo";color=0xa8aea7;gloss=.21f;break;
                case "BlackridgeCellFloor":map="cracked_concrete_02";color=0x929b91;gloss=.13f;break;
                case "BlackridgeConcrete":map="cracked_concrete_02";color=0xb2afa5;gloss=.11f;break;
                case "BlackridgePaint":map="plastered_wall_02";color=0xc3c4b4;gloss=.17f;break;
                case "BlackridgeLower":map="peeling_painted_wall";color=0x7f9186;gloss=.15f;break;
                case "BlackridgeTrim":map="plastered_wall_02";color=0x777b70;gloss=.14f;break;
                case "BlackridgeSteel":map="rusty_painted_metal";color=0x69746e;gloss=.29f;metal=.28f;break;
                case "BlackridgeMattress":map="medical_linen";color=0xa5aa92;gloss=.19f;break;
                case "BlackridgeLinen":map="medical_linen";color=0xc0b39a;gloss=.13f;break;
                case "BlackridgeLaminate":map="old_wooden_floor_02";color=0xa18a66;gloss=.22f;break;
                case "BlackridgeRubber":map=null;color=0x303a34;gloss=.14f;break;
                // Corroded underside: neutral steel and dark road-soiled
                // floor, with the existing source normal but no red-painted
                // albedo on every piece. Rust remains localized to edge trim.
                case "WreckDark":map=null;color=0x4a5050;gloss=.19f;metal=.22f;break;
                case "WreckRust":map="rusty_painted_metal";color=0x746f63;gloss=.16f;metal=.18f;break;
                case "WreckSteel":map=null;color=0x838887;gloss=.32f;metal=.52f;break;
                case "WreckDust":map="cracked_concrete_02";color=0x736d5c;gloss=.12f;break;
                case "PublicLightSteel":map=null;color=0x79817d;gloss=.25f;break;
                case "PublicLightShell":map=null;color=0xb9bbaa;gloss=.28f;break;
                case "PublicLightDark":map=null;color=0x323d3d;gloss=.18f;break;
                case "PublicLightDiffuser":map=null;color=0xb9c5c1;gloss=.36f;glow=new Color(.02f,.03f,.03f);break;
                case "PublicLightWarm":map=null;color=0xd6ba87;gloss=.32f;glow=new Color(.03f,.02f,.01f);break;
                case "PublicLightBrass":map=null;color=0x7b5c38;gloss=.35f;break;
                case "MedicalLampDiffuser":map=null;color=0xb9c5c1;gloss=.36f;glow=new Color(.02f,.03f,.03f);break;
                case "MedicalDisplay":map=null;color=0x223a38;gloss=.51f;glow=new Color(.012f,.035f,.028f);break;
                case "HospitalRail":map="rusty_painted_metal";color=0xb0b6af;gloss=.19f;metal=.13f;break;
                case "HospitalPleat":map="denim_fabric";color=0x91aaa3;gloss=.05f;break;
                case "Steel":map=null;color=0x91a1aa;gloss=.48f;metal=.48f;break;
                case "Rubber":map=null;color=0x283039;break;
                case "Sage":map="denim_fabric";color=0x708753;break;
                case "Lake":map=null;color=0x37779b;break;
                case "Brass":map=null;gloss=.56f;metal=.47f;color=0xb58c53;break;
                case "Glass":map=null;gloss=.8f;color=0x344b52;glow=new Color(.045f,.068f,.082f);break;
                case "Shade":map=null;color=0x8e8876;break;
                case "Rug":map="dirty_carpet";color=0xb3674c;break;
                case "Braid":map="dirty_carpet";color=0xddb877;break;
                case "Stripe":map="plastered_wall_02";color=0xc49443;break;
                case "Chalk":map="plastered_wall_02";color=0xbdbca8;break;
                case "AppleSkin":map=null;color=0xbb3020;gloss=.35f;break;
                case "AppleStem":map=null;color=0x634226;gloss=.14f;break;
                case "AppleLeaf":map=null;color=0x4f7836;gloss=.20f;break;
                case "VenisonMeat":map=null;color=0x833b36;gloss=.31f;break;
                case "VenisonFat":map=null;color=0xd9bda0;gloss=.21f;break;
                case "FishBack":map=null;color=0x537a72;gloss=.38f;break;
                case "FishBelly":map=null;color=0xc7d1bd;gloss=.28f;break;
                case "FishFin":map=null;color=0x708d86;gloss=.16f;break;
                case "FishEye":map=null;color=0x212b28;gloss=.42f;break;
                case "Rescue":map=null;color=0xcc291e;glow=new Color(.36f,.02f,.005f);break;
                case "leafy_grass":color=0x9a9c76;break;
                case "worn_asphalt":color=0x939797;gloss=.28f;break;
                case "concrete_pavement_02":color=0xb9b1a8;break;
                case "Skin":map="skin";color=variant==0?0xedc4a6:0x9ba69e;break;
                case "Hair_short04":map="hair_short04";color=0x615a4e;cut=true;break;
                case "Hair_bob01":map="hair_bob01";color=0x342621;cut=true;break;
                case "Hair_bob02":map="hair_bob02";color=0x3b2a1e;cut=true;break;
                case "Hair_ponytail01":map="hair_ponytail01";color=0x49352c;cut=true;break;
                case "Teeth":map="teeth";color=0xc2b38f;break;
                case "Cloth_tshirt":map="cloth_tshirt";color=variant==3?0x9e753c:0x62859b;break;
                case "Eyebrow":map="eyebrow";cut=true;break;
                case "Eye":case "Cornea":case "Iris": map="eye";gloss=.42f;break;
                case "Hair_short02":map="hair_short02";color=variant==0?0x523521:0x63594b;cut=true;break;
                case "Cloth_jeans":map="cloth_jeans";color=variant==0?0x879ca6:0x918580;break;
                case "Cloth_boots":map="cloth_boots";color=0x7e6651;break;
                case "Cloth_jacket":map="cloth_jacket";color=variant==0?0xffa04c:0x6c715c;break;
                case "Cloth_hoodie":map="cloth_hoodie";color=variant==2?0xbe4837:0x728479;break;
                case "Cloth_shirt":map="cloth_shirt";color=variant==3?0x5c564e:0xc4c1a6;break;
                case "PH_street_lamp_01_1":case "PH_street_lamp_01_2":glow=Color.white;break;
                case "PH_vintage_oil_lamp_2":glow=new Color(5,2,.6f);break;
                case "PH_vintage_oil_lamp_0":glow=new Color(.44f,.16f,.02f);break;
                case "PH_medical_box_0":color=0xf35c45;break;
                case "PH_grass_medium_01_0":case "PH_fern_02_0":case "PH_weed_plant_02_0":
                    cut=true;color=0xafaa85;break;
                case "PH_pine_sapling_small_1":color=0x889b84;break;
            }
            if(key=="Plaster" && variant>=110 && variant<116)
            {
                map=variant switch {110=>"painted_brick",111=>"wood_plank_wall",112=>"rough_plaster_brick",
                    113=>"blue_plaster_weathered",114=>"peeling_painted_wall",_=>"plastered_wall_02"};
                color=variant switch {110=>0xb26650,111=>0xa97f50,112=>0xe2d3bb,113=>0x79a4bb,114=>0x9ca576,_=>0xe8b96e};
            }
            if(variant>=ResidentialIdentity.PaletteBase&&variant<ResidentialIdentity.PaletteBase+ResidentialIdentity.PaletteCount)
            {
                int style=variant-ResidentialIdentity.PaletteBase;
                if(key=="ResidenceApplianceEnamel")color=style switch {0=>0xc9c4b0,1=>0x8e9f95,2=>0xbab5ac,3=>0xb1b7bd,4=>0xb6ad91,_=>0x9baca6};
                else if(key=="ResidenceKitchenCabinet")color=style switch {0=>0xb19f87,1=>0x71867b,2=>0x957b64,3=>0xa8a9a0,4=>0x88735c,_=>0x899b87};
                else if(key=="ResidenceBedFrame")color=style switch {0=>0x725640,1=>0x666d65,2=>0x88624a,3=>0x95856e,4=>0x5d4935,_=>0x657267};
                else if(key=="ResidenceBedQuilt")color=style switch {0=>0x778779,1=>0x70849b,2=>0x987263,3=>0xa39480,4=>0x6f7462,_=>0x8b8075};
                else if(key=="ResidenceBedSeam")color=style switch {0=>0x4f6056,1=>0x485f79,2=>0x6b493c,3=>0x796b58,4=>0x484d40,_=>0x64574c};
                else if(key=="ResidenceHamperFrame")color=style switch {0=>0x6e5740,1=>0x626458,2=>0x684c39,3=>0x8b7354,4=>0x64533a,_=>0x6a6d62};
                else if(key=="ResidenceHamperReedA")color=style switch {0=>0xb09a76,1=>0x949b85,2=>0xb28a69,3=>0xc0ad8a,4=>0xb19b6f,_=>0xa9ad98};
                else if(key=="ResidenceHamperReedB")color=style switch {0=>0x8d7555,1=>0x777e6b,2=>0x907052,3=>0xa28c69,4=>0x907849,_=>0x858b7c};
                else if(key=="ResidenceClockCase")color=style switch {0=>0x76604c,1=>0x535a50,2=>0x86634b,3=>0x9a8262,4=>0x634735,_=>0x71796f};
                else if(key=="ResidenceWardrobeWood")color=style switch {0=>0xa28b70,1=>0x89918a,2=>0x907663,3=>0xb2a18e,4=>0x8f7e60,_=>0x919d87};
                else if(key=="ResidenceWardrobePanel")color=style switch {0=>0xc2aa8a,1=>0xa0aca3,2=>0xa9896d,3=>0xc4b6a6,4=>0xaf9a73,_=>0xafbaa2};
                else if(key=="ResidenceShowerTile")color=style switch {0=>0xb9b6a0,1=>0x92aca0,2=>0xb7a69e,3=>0x9daeb5,4=>0xc4b99d,_=>0x9faea5};
                else if(key=="ResidenceShowerCloth")color=style switch {0=>0x768c95,1=>0x82947b,2=>0xa09a86,3=>0x8995a1,4=>0x97867a,_=>0x7b8e83};
                else if(key=="ResidencePorcelain")color=style switch {0=>0xd7d0b8,1=>0xd1d8cd,2=>0xe2d8cb,3=>0xc8d2d4,4=>0xded6c0,_=>0xcdd9d1};
                else if(key=="Plaster")
                {
                    map=style switch {0=>"plastered_wall_02",1=>"blue_plaster_weathered",2=>"peeling_painted_wall",3=>"plastered_wall_02",4=>"rough_plaster_brick",_=>"wood_plank_wall"};
                    color=style switch {0=>0xe2d3b6,1=>0xb9c9c6,2=>0xcab7a1,3=>0xbbb7cd,4=>0xd0c5b8,_=>0xc3a58d};
                }
                else if(key is "Door" or "Panel" or "Trim")
                    color=style switch {0=>0xb39a7a,1=>0x83958f,2=>0x756253,3=>0xcbc0ab,4=>0x8c7260,_=>0x9c7854};
                else if(key is "Rug" or "SchoolPlastic" or "PoliceLaminate" or "PoliceVinyl")
                    color=style switch {0=>0x787f69,1=>0x6b7f96,2=>0x845650,3=>0x92867e,4=>0x815a47,_=>0xa18769};
                else if(key.StartsWith("PH_vintage_day_bed_")||key.StartsWith("PH_wooden_table_02_")||key.StartsWith("PH_wooden_bookshelf_worn_"))
                    color=style switch {0=>0xe4c7a3,1=>0xc1d1d8,2=>0xba9b90,3=>0xe3dccc,4=>0xc7c9ae,_=>0xceae87};
            }
            if(variant<0){
                if(key=="Skin")color=variant==-2?0xbb8366:variant==-11?0xc5a588:0xeac1a2;
                if(variant==-11 && key=="Cloth_jeans")color=0x77765a;
                if(key=="Cloth_jacket")color=variant switch {-1=>0x7ba966,-2=>0x547b99,-3=>0xc75040,-10=>0x754cb2,-11=>0x397e82,_=>0xbc9d5a};
            }
            if(variant>=10 && variant<=14)
            {
                if(key=="Skin") color=variant==10?0x889984:variant==11?0x91a5a3:variant==13?0xb7bcb0:variant==14?0x989990:0xa19a85;
                else if(key=="Cloth_jeans" || key=="Cloth_boots")
                    color=variant==10?0x6e5b42:variant==11?0x385c66:variant==13?0x8eaaa8:variant==14?0x403e4b:0x555254;
                else if(key.StartsWith("Cloth_"))
                    color=variant==10?0x617b49:variant==11?0x578e99:variant==13?0xb6d1c8:variant==14?0x5b6078:0xc58a40;
            }
            if(variant==16)
            {
                if(key=="Skin")color=0x839b90;
                else if(key=="Cloth_jeans"||key=="Cloth_boots")color=0x4a5140;
                else if(key.StartsWith("Cloth_"))color=0x456862;
            }
            if(variant==15)
            {
                if(key=="Skin")color=0xadb9bf;
                else if(key=="Cloth_jeans"||key=="Cloth_boots")color=0x353942;
                else if(key.StartsWith("Cloth_"))color=0x514451;
            }
            if(RegionalRoadAppearance.IsVariant(variant)&&(key=="worn_asphalt"||key=="concrete_pavement_02"))
                color=RegionalRoadAppearance.DryTint(variant,key=="worn_asphalt");
            Texture2D Load(string id)
            {
                if(id==null) return null;
                if(!maps.TryGetValue(id,out Texture2D tex)) maps[id]=tex=Resources.Load<Texture2D>("Art/Maps/"+id);
                return tex;
            }
            var baseMap=Load(map);
            var normal=key is "WreckDark" or "WreckSteel"?Load("rusty_painted_metal_N"):map==null||key=="RoadVerges"?null:Load((key is "MedicalLinen" or "BlackridgeLinen" or "BlackridgeMattress")?"denim_fabric_N":key=="WoodlandBirchBark"?"PH_pine_sapling_small_0_N":key is "WoodlandTrail" or "RegionalRoadPackedEarth"?"leafy_grass_N":key is "WoodlandBroadleaf" or "WoodlandFallenLeaf"?"PH_weed_plant_02_0_N":map+"_N");
            if(map!=null && !baseMap) Debug.LogError("Missing surface "+map);
            int flags=(normal?1:0)+(cut?2:0)+(glow!=Color.black?4:0);
            if(!templates.TryGetValue(flags,out var template))
                templates[flags]=template=flags==0?paint:Resources.Load<Material>("Art/Surface"+flags);
            var mat=new Material(template){name=key,enableInstancing=true};
            if(variant>0 && (key=="Skin" || key.StartsWith("Cloth_")))
                mat.shader=Resources.Load<Shader>("Art/Decay");
            mat.SetColor("_BaseColor",ColorOf(color));
            mat.SetFloat("_Smoothness",gloss);
            mat.SetFloat("_Metallic",metal);
            if(baseMap) mat.SetTexture("_BaseMap",baseMap);
            if(normal)
            {
                mat.SetTexture("_BumpMap",normal); mat.EnableKeyword("_NORMALMAP");
                mat.SetFloat("_BumpScale",key is "WreckDark" or "WreckSteel"?.27f:key=="WreckRust"?.45f:(key is "MedicalLinen" or "BlackridgeLinen" or "BlackridgeMattress")?.30f:key is "ResidenceBedTicking" or "ResidenceBedLinen" or "ResidenceBedQuilt" or "ResidenceBedSeam" or "FortCanvas" or "FortBedding" or "MallBoard" or "MallFabricOchre" or "MallFabricMoss" or "PoliceReceptionFloor" or "MedicalDispensingFloor" or "FireTrainingFloor" or "CinemaBoothFloor" or "CinemaFabric" or "CinemaCurtain"?.33f:key is "WoodlandBirchBark" or "WoodlandTrail"?.48f:.8f);
            }
            if(key is "BlackridgeCellFloor" or "BlackridgeIntakeFloor" or "FortUtilityFloor" or "FortAidFloor" or "MedicalDispensingFloor" or "FireServiceFloor" or "FireTrainingFloor" or "CinemaAuditoriumFloor" or "CinemaBoothFloor" or "AirportCabinFloor" or "AirportTerminalFloor")
            {
                var repeat=Vector2.one*4f;mat.SetTextureScale("_BaseMap",repeat);if(normal)mat.SetTextureScale("_BumpMap",repeat);
            }
            if(key is "MallGarageAsphalt" or "MallGarageDeck"){var repeat=new Vector2(6,3.2f);mat.SetTextureScale("_BaseMap",repeat);if(normal)mat.SetTextureScale("_BumpMap",repeat);}
            if(key=="WillowYard"&&variant==0)
            {
                var repeat=new Vector2(4.8f,2.56f);
                mat.SetTextureScale("_BaseMap",repeat);if(normal)mat.SetTextureScale("_BumpMap",repeat);
            }
            if(key is "PoliceReceptionFloor" or "PoliceDetentionFloor")
            {
                var repeat=Vector2.one*PoliceInteriorAppearance.Repeat(key=="PoliceDetentionFloor");
                mat.SetTextureScale("_BaseMap",repeat);if(normal)mat.SetTextureScale("_BumpMap",repeat);
            }
            if(key is "ResidenceRoofPanel" or "ResidenceRoofRib")
            {
                bool roofRib=key=="ResidenceRoofRib";
                // Vary the actual existing stain pattern across bounded roof
                // palettes without separate textures or another mesh layer.
                var offset=new Vector2(ResidentialRoofAppearance.OffsetU(variant,roofRib),ResidentialRoofAppearance.OffsetV(variant,roofRib));
                mat.SetTextureOffset("_BaseMap",offset);
                if(normal)mat.SetTextureOffset("_BumpMap",offset);
            }
            if(key=="ResidenceWasherWindow")
            {
                var c=ColorOf(color);c.a=.23f;mat.SetColor("_BaseColor",c);
                mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",0);mat.SetFloat("_AlphaClip",0);
                mat.SetFloat("_SrcBlend",(int)BlendMode.SrcAlpha);mat.SetFloat("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_SrcBlendAlpha",(int)BlendMode.One);mat.SetFloat("_DstBlendAlpha",(int)BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite",0);mat.DisableKeyword("_ALPHATEST_ON");mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.SetOverrideTag("RenderType","Transparent");
                mat.renderQueue=(int)RenderQueue.Transparent;mat.SetShaderPassEnabled("ShadowCaster",false);
            }
            if(cut)
            {
                mat.SetFloat("_AlphaClip",1);mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetFloat("_Cutoff",key=="RoadVerges"?.22f:.43f);mat.renderQueue=2450;
            }
            if(cut || key=="FishFin" || key.StartsWith("Cloth_") || key.StartsWith("PH_pine") || key=="WoodlandPineFoliage")
                mat.SetFloat("_Cull",(int)CullMode.Off);
            if(glow!=Color.black||key=="MedicalWardStatus"||key=="MercyEntryDiffuser") { mat.SetColor("_EmissionColor",glow);mat.EnableKeyword("_EMISSION"); }
            finishes[(key,variant)]=mat;
            if(RegionalRoadAppearance.IsVariant(variant)&&
                (key=="worn_asphalt"||key=="concrete_pavement_02")&&streetCondition!=(StreetSurfaceCondition)(-1))
                ApplyStreetWeatherMaterial(mat,RegionalRoadAppearance.DryTint(variant,key=="worn_asphalt"),key=="worn_asphalt");
            return mat;
        }
        public bool HasModel(string id)
        {
            if(!originals.TryGetValue(id,out var asset))originals[id]=asset=Resources.Load<GameObject>("Art/Models/"+id);
            return asset;
        }
        public Transform Place(string id,Vector3 pos,float yaw=0,float scale=1,int variant=0)
        {
            if(!originals.TryGetValue(id,out GameObject asset))
                originals[id]=asset=Resources.Load<GameObject>("Art/Models/"+id);
            var root=Object.Instantiate(asset,pos,Quaternion.Euler(0,yaw,0)).transform;
            root.name=id;
            root.localScale*=scale;
            foreach(var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var mats=r.sharedMaterials;
                for(int j=0;j<mats.Length;j++)
                {
                    string key=mats[j].name;
                    // Only the two road-surface slots get bounded geography
                    // variants. Preserve original stripe/chalk/drain/curb
                    // materials and do not proliferate copies of them.
                    int finish=id=="Street"&&RegionalRoadAppearance.IsVariant(variant)&&
                        key!="worn_asphalt"&&key!="concrete_pavement_02"?0:variant;
                    mats[j]=Surface(key,finish);
                }
                r.sharedMaterials=mats;
            }
            return root;
        }
        StreetSurfaceCondition roofCondition=StreetSurfaceCondition.Dry;
        bool roofSubdued;
        void ApplyRoofWeather(Material mat,int key,bool rib)
        {
            Color c=ColorOf(ResidentialRoofAppearance.Color(key,rib));float shade=ResidentialRoofAppearance.Shade(roofCondition);
            mat.SetColor("_BaseColor",new Color(c.r*shade,c.g*shade,c.b*shade,c.a));
            mat.SetFloat("_Smoothness",ResidentialRoofAppearance.Gloss(key,rib,roofCondition,roofSubdued));
            mat.SetFloat("_BumpScale",StreetWeatherAppearance.Bump(roofCondition));
        }
        public Material ResidentialRoofFinish(int key,bool rib)
        {
            var m=Surface(rib?"ResidenceRoofRib":"ResidenceRoofPanel",key);
            ApplyRoofWeather(m,key,rib);return m;
        }
        // Mutates only bounded dedicated shared roof materials, never the
        // original global trim / rust finishes used by walls and fixtures.
        void ResidentialRoofWeather(StreetSurfaceCondition condition,bool subdued)
        {
            if(roofCondition==condition&&roofSubdued==subdued)return;
            roofCondition=condition;roofSubdued=subdued;
            for(int i=0;i<ResidentialRoofAppearance.PaletteCount;i++)
            {
                if(finishes.TryGetValue(("ResidenceRoofPanel",i),out var panel))ApplyRoofWeather(panel,i,false);
                if(finishes.TryGetValue(("ResidenceRoofRib",i),out var rib))ApplyRoofWeather(rib,i,true);
            }
        }
        StreetSurfaceCondition streetCondition=(StreetSurfaceCondition)(-1);
        bool streetSubdued;
        void ApplyStreetWeatherMaterial(Material mat,int baseline,bool asphalt)
        {
            Color dry=ColorOf(baseline);float shade=StreetWeatherAppearance.Shade(streetCondition,asphalt);
            mat.SetColor("_BaseColor",new Color(dry.r*shade,dry.g*shade,dry.b*shade,dry.a));
            mat.SetFloat("_Smoothness",StreetWeatherAppearance.Gloss(streetCondition,asphalt,streetSubdued));
            mat.SetFloat("_BumpScale",StreetWeatherAppearance.Bump(streetCondition));
        }
        void ApplyRegionalShoulderWeather(Material mat,bool gravel)
        {
            Color dry=ColorOf(gravel?0xaaa398:0xb5a38b);float shade=RegionalRoadShoulder.Shade(streetCondition);
            mat.SetColor("_BaseColor",new Color(dry.r*shade,dry.g*shade,dry.b*shade,dry.a));
            mat.SetFloat("_Smoothness",RegionalRoadShoulder.Gloss(streetCondition,gravel,streetSubdued));
            mat.SetFloat("_BumpScale",StreetWeatherAppearance.Bump(streetCondition)*(gravel?.70f:.55f));
        }
        public void StreetWeather(StreetSurfaceCondition condition,bool subdued)
        {
            ResidentialRoofWeather(condition,subdued);
            if(streetCondition==condition&&streetSubdued==subdued)return;
            streetCondition=condition;streetSubdued=subdued;
            // Legacy base + a bounded 18 regional palettes, still two actual
            // original shared texture/normal slots. No per-tile instances or
            // per-frame renderer scans; update only on weather/quality change.
            void Apply(int variant)
            {
                if(finishes.TryGetValue(("worn_asphalt",variant),out var asphalt))
                    ApplyStreetWeatherMaterial(asphalt,RegionalRoadAppearance.DryTint(variant,true),true);
                if(finishes.TryGetValue(("concrete_pavement_02",variant),out var pavement))
                    ApplyStreetWeatherMaterial(pavement,RegionalRoadAppearance.DryTint(variant,false),false);
            }
            Apply(0);
            for(int i=0;i<RegionalRoadAppearance.VariantCount;i++)Apply(RegionalRoadAppearance.FirstVariant+i);
            if(finishes.TryGetValue(("RegionalRoadPackedEarth",0),out var earth))ApplyRegionalShoulderWeather(earth,false);
            if(finishes.TryGetValue(("RegionalRoadGravel",0),out var gravel))ApplyRegionalShoulderWeather(gravel,true);
        }
        GroundFrost groundFrost=(GroundFrost)(-1);
        Texture groundDryMap;Color groundDryTint;
        public void GroundFrostWeather(GroundFrost condition)
        {
            if(!finishes.TryGetValue(("leafy_grass",0),out var grass)||groundFrost==condition)return;
            if(!groundDryMap){groundDryMap=grass.GetTexture("_BaseMap");groundDryTint=grass.GetColor("_BaseColor");}
            if(condition==GroundFrost.None)
            {grass.SetTexture("_BaseMap",groundDryMap);grass.SetColor("_BaseColor",groundDryTint);groundFrost=condition;return;}
            string key=CountyFrostAppearance.Map(condition);
            if(!maps.TryGetValue(key,out var frost))maps[key]=frost=Resources.Load<Texture2D>("Art/Maps/"+key);
            if(!frost)return;
            grass.SetTexture("_BaseMap",frost);
            grass.SetColor("_BaseColor",Color.Lerp(groundDryTint,new Color(.91f,.94f,.99f),condition==GroundFrost.Heavy?.64f:.34f));
            groundFrost=condition;
        }
        public void LightLamps(float strength)
        {
            var amber=new Color(3.8f,2.28f,.9f)*strength;
            finishes[("PH_street_lamp_01_1",0)].SetColor("_EmissionColor",amber);
            finishes[("PH_street_lamp_01_2",0)].SetColor("_EmissionColor",amber);
        }
        public void Release()
        {
            foreach(var m in finishes.Values) Object.Destroy(m);
            foreach(var m in playerFabricDetails.Values)if(m)Object.Destroy(m);
            playerFabricDetails.Clear();
            foreach(var mesh in civilianSeamMeshes)if(mesh)Object.Destroy(mesh);
            foreach(var mesh in originAccessoryMeshes.Values)if(mesh)Object.Destroy(mesh);
            foreach(var eye in healthyEyeFinishes.Values)if(eye)Object.Destroy(eye);
            healthyEyeFinishes.Clear();
            foreach(var mesh in originFittedMeshes)if(mesh)Object.Destroy(mesh);
            originFittedMeshes.Clear();
        }
    }
}
