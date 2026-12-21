using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    sealed partial class ResidentView
    {
        public int Identity {get;private set;}
        public InfectedAttire Attire {get;private set;}
        public int InfectedTrimCount {get;private set;}
        // Native visual QA reads the actual indexed renderer block.
        public bool FabricMatches(ArtLibrary art,string material,InfectedFabricPattern pattern)
        {
            var desired=art.InfectedFabricTexture(material,pattern);var block=new MaterialPropertyBlock();
            if(pattern!=InfectedFabricPattern.Plain&&!desired)return false;
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mats=renderer.sharedMaterials;
                for(int i=0;i<mats.Length;i++)if(mats[i].name==material)
                {
                    renderer.GetPropertyBlock(block,i);
                    return block.GetTexture("_BaseMap")==desired&&mats[i].GetTexture("_BaseMap")&&mats[i].GetTexture("_BaseMap")!=desired;
                }
            }
            return false;
        }
        public bool GarmentTintMatches(string material,int expected)
        {
            var block=new MaterialPropertyBlock();Color color=ColorOfWear(expected);
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if(!renderer.gameObject.activeInHierarchy)continue;
                var mats=renderer.sharedMaterials;
                for(int i=0;i<mats.Length;i++)if(mats[i].name==material)
                {
                    renderer.GetPropertyBlock(block,i);Color actual=block.GetColor("_BaseColor");
                    return Mathf.Abs(actual.r-color.r)<.004f&&Mathf.Abs(actual.g-color.g)<.004f&&Mathf.Abs(actual.b-color.b)<.004f;
                }
            }
            return false;
        }
        void DressInfected(ArtLibrary art,int id,bool armored,bool firefighter,InfectedVariant variant)
        {
            Attire=InfectedAppearance.Attire(id,armored,firefighter,variant);
            if(Attire==InfectedAttire.Authored)return;
            var block=new MaterialPropertyBlock();
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mats=renderer.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    int tint=InfectedAppearance.Tint(Attire,id,mats[i].name);
                    if(tint<0)continue;
                    renderer.GetPropertyBlock(block,i);
                    block.SetColor("_BaseColor",ColorOfWear(tint));
                    var fabric=art.InfectedFabricTexture(mats[i].name,InfectedFabricAppearance.Pattern(Attire,id,mats[i].name));
                    if(fabric)block.SetTexture("_BaseMap",fabric);
                    block.SetFloat("_Smoothness",mats[i].name=="Skin"?.20f:mats[i].name.StartsWith("Hair_")?.17f:.11f);
                    renderer.SetPropertyBlock(block,i);
                    block.Clear();
                }
            }
            // These shallow garment details follow the torso even when the rig
            // crouches/falls. Never use a collider, prop, loose/lootable item.
            void Trim(string name,Vector3 offset,Vector3 dimensions,int tint,float roll=0)
            {
                var go=new GameObject("Infected wear / "+name);
                var t=go.transform;
                t.SetPositionAndRotation(spine.position+offset,Quaternion.Euler(0,0,roll));
                t.localScale=dimensions;t.SetParent(spine,true);
                bool civilian=Attire==InfectedAttire.Civilian;
                var mesh=go.AddComponent<MeshFilter>();mesh.sharedMesh=civilian?art.CivilianSeam(InfectedAppearance.Wear(id)):Resources.GetBuiltinResource<Mesh>("Cube.fbx");
                var r=go.AddComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.Off;
                if(civilian)r.sharedMaterials=new[]{art.CivilianCloth,art.CivilianCloth};else r.sharedMaterial=art.BaseFinish;
                Color fabricTint=ColorOfWear(tint);
                block.SetColor("_BaseColor",fabricTint);block.SetFloat("_Smoothness",.08f);r.SetPropertyBlock(block);
                if(civilian)
                {
                    block.SetColor("_BaseColor",Color.Lerp(fabricTint,ColorOfWear(0xaca48a),.51f));
                    block.SetFloat("_Smoothness",.04f);r.SetPropertyBlock(block,1);
                }
                block.Clear();
                InfectedTrimCount++;
            }
            switch(Attire)
            {
                case InfectedAttire.Civilian:
                    // Each individual gets one actual shallow fabric shape.
                    // Keep the same bounded render-only object count but vary
                    // size, silhouette, material color, and its torso position.
                    int color=InfectedAppearance.WearTint(id);
                    switch(InfectedAppearance.Wear(id))
                    {
                        case CivilianWear.MendedPatch:
                            Trim("Faded fabric mend",new Vector3(-.09f,.10f,.144f),new Vector3(.083f,.071f,.012f),color,-9);break;
                        case CivilianWear.DiagonalStrap:
                            Trim("Worn cloth sling",new Vector3(.015f,.11f,.149f),new Vector3(.041f,.275f,.015f),color,-33);break;
                        case CivilianWear.BreastPocket:
                            Trim("Stitched breast pocket",new Vector3(.092f,.10f,.148f),new Vector3(.095f,.086f,.018f),color,3);break;
                        case CivilianWear.KnitCollar:
                            Trim("Frayed knit neck strip",new Vector3(.015f,.22f,.14f),new Vector3(.057f,.14f,.018f),color,16);break;
                        case CivilianWear.TornHem:
                            Trim("Uneven sewn hem",new Vector3(-.045f,-.065f,.147f),new Vector3(.16f,.043f,.018f),color,7);break;
                        case CivilianWear.NameStrip:
                            Trim("Faded laundry name strip",new Vector3(.09f,.16f,.149f),new Vector3(.115f,.032f,.014f),color,-3);break;
                        case CivilianWear.ShoulderRepair:
                            Trim("Shoulder fabric repair",new Vector3(-.11f,.20f,.142f),new Vector3(.092f,.067f,.014f),color,26);break;
                        case CivilianWear.ZipGuard:
                            Trim("Old zip guard",new Vector3(-.012f,.075f,.15f),new Vector3(.045f,.21f,.016f),color,2);break;
                    }
                    break;
                case InfectedAttire.Academic:
                    Trim("Worn knit neck strip",new Vector3(0,.19f,.135f),new Vector3(.056f,.19f,.018f),0x887268,9);break;
                case InfectedAttire.Detention:
                    Trim("Faded laundry ID patch",new Vector3(-.085f,.14f,.142f),new Vector3(.09f,.049f,.012f),0xc1b59a,-4);break;
                case InfectedAttire.Retail:
                    Trim("Old stitched name tab",new Vector3(.083f,.14f,.144f),new Vector3(.088f,.037f,.013f),0xa5a99a,5);break;
                case InfectedAttire.Officer:
                    Trim("Uniform shoulder seam",new Vector3(-.115f,.19f,.125f),new Vector3(.11f,.038f,.016f),0x9a9482,11);
                    Trim("Uniform stitched breast panel",new Vector3(.083f,.10f,.145f),new Vector3(.09f,.08f,.017f),0x8b8d84);break;
                case InfectedAttire.Military:
                    Trim("Faded service name tab",new Vector3(.09f,.155f,.147f),new Vector3(.13f,.036f,.014f),0x8e8d72,2);
                    Trim("Worn shoulder fabric patch",new Vector3(-.113f,.19f,.135f),new Vector3(.081f,.071f,.015f),0x696f57,13);break;
                case InfectedAttire.FireCrew:
                    Trim("Dulled front coat tape",new Vector3(0,.055f,.15f),new Vector3(.32f,.05f,.02f),0xb1a16c);
                    Trim("Dulled back coat tape",new Vector3(0,.055f,-.14f),new Vector3(.32f,.05f,.02f),0xb1a16c);break;
            }
        }
        static Color ColorOfWear(int hex)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
    }
}
