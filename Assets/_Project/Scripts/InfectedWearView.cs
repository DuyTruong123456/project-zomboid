using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    sealed partial class ResidentView
    {
        public int Identity {get;private set;}
        public InfectedAttire Attire {get;private set;}
        public int InfectedTrimCount {get;private set;}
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
                    block.SetFloat("_Smoothness",.11f);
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
                var mesh=go.AddComponent<MeshFilter>();mesh.sharedMesh=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
                var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=art.BaseFinish;r.shadowCastingMode=ShadowCastingMode.Off;
                block.SetColor("_BaseColor",ColorOfWear(tint));block.SetFloat("_Smoothness",.08f);r.SetPropertyBlock(block);block.Clear();
                InfectedTrimCount++;
            }
            int p=InfectedAppearance.Pattern(id);
            switch(Attire)
            {
                case InfectedAttire.Civilian:
                    // A worn contrasting rectangular patch, different position
                    // and thread shade per person; narrower than a single pocket.
                    Trim("Faded fabric mend",new Vector3(p%2==0?-.09f:.09f,.10f,.14f),new Vector3(.073f,.065f,.012f),p<2?0x918a76:0x555b59,p%2==0?-9:7);break;
                case InfectedAttire.Academic:
                    Trim("Worn knit neck strip",new Vector3(0,.19f,.135f),new Vector3(.056f,.19f,.018f),0x887268,9);break;
                case InfectedAttire.Detention:
                    Trim("Faded laundry ID patch",new Vector3(-.085f,.14f,.142f),new Vector3(.09f,.049f,.012f),0xc1b59a,-4);break;
                case InfectedAttire.Retail:
                    Trim("Old stitched name tab",new Vector3(.083f,.14f,.144f),new Vector3(.088f,.037f,.013f),0xa5a99a,5);break;
                case InfectedAttire.Officer:
                    Trim("Uniform shoulder seam",new Vector3(-.115f,.19f,.125f),new Vector3(.11f,.038f,.016f),0x9a9482,11);
                    Trim("Uniform stitched breast panel",new Vector3(.083f,.10f,.145f),new Vector3(.09f,.08f,.017f),0x8b8d84);break;
                case InfectedAttire.FireCrew:
                    Trim("Dulled front coat tape",new Vector3(0,.055f,.15f),new Vector3(.32f,.05f,.02f),0xb1a16c);
                    Trim("Dulled back coat tape",new Vector3(0,.055f,-.14f),new Vector3(.32f,.05f,.02f),0xb1a16c);break;
            }
        }
        static Color ColorOfWear(int hex)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
    }
}
