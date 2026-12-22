using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    sealed partial class ResidentView
    {
        NeighborLook? neighborLook;
        public string NeighborName=>neighborLook?.name;
        public OriginUpperGarment NeighborGarment {get;private set;}
        readonly List<WetFabricSlot> neighborFabric=new();
        public int NeighborGrimeLook{get;private set;}
        public void UpdateNeighborGrime(float grime)
        {
            if(neighborLook==null)return;
            int level=grime<20?0:grime<50?1:grime<80?2:3;
            if(NeighborGrimeLook==level)return;
            foreach(var slot in neighborFabric)
            {
                if(level==0){slot.renderer.SetPropertyBlock(slot.dry.isEmpty?null:slot.dry,slot.index);continue;}
                slot.effect.SetColor("_BaseColor",Color.Lerp(slot.tint,new Color(.35f,.28f,.18f,slot.tint.a),level*.085f));
                slot.effect.SetFloat("_Smoothness",Mathf.Max(.055f,slot.gloss-level*.018f));
                slot.renderer.SetPropertyBlock(slot.effect,slot.index);
            }
            NeighborGrimeLook=level;
        }
        void CacheNeighborFabric()
        {
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    var mat=materials[i];if(!mat||!PlayerFabricAppearance.Fabric(mat.name))continue;
                    var slot=new WetFabricSlot{renderer=renderer,index=i,material=mat,boots=mat.name=="Cloth_boots"};
                    renderer.GetPropertyBlock(slot.dry,i);renderer.GetPropertyBlock(slot.effect,i);
                    slot.tint=slot.dry.isEmpty?mat.GetColor("_BaseColor"):slot.dry.GetColor("_BaseColor");
                    slot.gloss=slot.dry.isEmpty?mat.GetFloat("_Smoothness"):slot.dry.GetFloat("_Smoothness");
                    neighborFabric.Add(slot);
                }
            }
            NeighborGrimeLook=0;
        }

        void BuildNeighborLook(ArtLibrary art,Dictionary<string,Transform> bones,int id)
        {
            if(!NeighborAppearance.TryGet(id,out var look))return;
            neighborLook=look;
            // Only bind the selected healthy hair alongside the original fallback.
            // The real matching face/body and garments share meshes with the player;
            // bones are bound to this resident, not the player's skeleton.
            BuildOriginHead(art,bones,look.hair);BuildOriginFace(bones);BuildOriginPhysique(bones);
            ApplyOriginFace(look.shape);ApplyOriginPhysique(look.shape);SwitchHairStyle(look.hair,false);ApplyHealthyEyeFinish(art);
            var desired=OriginOutfitAppearance.MeshName(look.garment);
            if(!bones.TryGetValue(desired,out var mesh)||!mesh.GetComponent<SkinnedMeshRenderer>())desired="Cloth_jacket";
            NeighborGarment=desired=="Cloth_shirt"?OriginUpperGarment.Shirt:desired=="Cloth_hoodie"?OriginUpperGarment.Hoodie:OriginUpperGarment.Jacket;
            foreach(var kind in new[]{OriginUpperGarment.Jacket,OriginUpperGarment.Shirt,OriginUpperGarment.Hoodie})
                if(bones.TryGetValue(OriginOutfitAppearance.MeshName(kind),out var part))part.gameObject.SetActive(part.name==desired);
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mats=renderer.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    string name=mats[i].name;
                    int color=name switch {"Skin"=>look.skin,"Cloth_jacket" or "Cloth_hoodie" or "Cloth_shirt"=>look.top,
                        "Cloth_jeans"=>look.jeans,"Iris"=>OriginHeadAppearance.IrisTint(look.shape),"Hair_short02" or "Hair_short04" or "Hair_bob01" or "Hair_ponytail01" or "Hair_bob02"=>look.hairTint,_=>-1};
                    if(color<0)continue;
                    var block=new MaterialPropertyBlock();
                    block.SetColor("_BaseColor",new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255));
                    if(name!="Iris")block.SetFloat("_Smoothness",name=="Skin"?.23f:name.StartsWith("Hair_")?.24f:OriginHeadAppearance.FabricGloss(name,.12f));
                    if(mats[i].IsKeywordEnabled("_NORMALMAP"))block.SetFloat("_BumpScale",name=="Skin"?.6f:OriginHeadAppearance.NormalStrength(name));
                    renderer.SetPropertyBlock(block,i);
                }
            }
            CacheNeighborFabric();
        }
    }
}
