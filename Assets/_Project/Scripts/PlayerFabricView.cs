using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    sealed partial class ResidentView
    {
        sealed class WetFabricSlot
        {
            public Renderer renderer;public int index;
            public Material material;
            public MaterialPropertyBlock dry=new(),effect=new();
            public Color tint;public float gloss;
            public bool boots;
        }
        List<WetFabricSlot> wetFabric;
        public FabricWetLook PlayerWetLook {get;private set;}
        public int PlayerFabricSlots=>wetFabric?.Count??0;
        // Only the real player's skinned clothing slots. Do not attach any
        // effects to bare skin/hair or metal origin accessories; preserve their
        // authored palette/attachments and the shared resident material library.
        void CachePlayerFabric()
        {
            if(originWear==null)return;
            if(wetFabric==null)
            {
                wetFabric=new List<WetFabricSlot>(8);
                foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var materials=renderer.sharedMaterials;
                    for(int i=0;i<materials.Length;i++)
                    {
                        var mat=materials[i];if(!mat||!PlayerFabricAppearance.Fabric(mat.name))continue;
                        wetFabric.Add(new WetFabricSlot{renderer=renderer,index=i,material=mat,boots=mat.name=="Cloth_boots"});
                    }
                }
            }
            // Origin palette may replace indexed property blocks. Capture the
            // exact new dry state, including empty blocks for Morgan or a slot
            // with untouched shared fabric. Reuse both blocks thereafter.
            foreach(var slot in wetFabric)
            {
                slot.dry.Clear();slot.effect.Clear();
                slot.renderer.GetPropertyBlock(slot.dry,slot.index);
                slot.renderer.GetPropertyBlock(slot.effect,slot.index);
                // Existing origin code writes BaseColor only when it has an
                // authored override; all other native clothing has no block.
                slot.tint=slot.dry.isEmpty?slot.material.GetColor("_BaseColor"):slot.dry.GetColor("_BaseColor");
                slot.gloss=slot.material.GetFloat("_Smoothness");
                if(appliedOrigin>0)slot.gloss=OriginHeadAppearance.FabricGloss(slot.material.name,slot.gloss);
            }
            PlayerWetLook=FabricWetLook.Dry;
        }
        public void UpdatePlayerWetLook(float wetness)
        {
            if(originWear==null)return; // actual player only, not NPC or infected
            if(wetFabric==null)CachePlayerFabric();
            var next=PlayerFabricAppearance.Look(wetness);
            if(next==PlayerWetLook)return;
            foreach(var slot in wetFabric)
            {
                if(next==FabricWetLook.Dry)
                {
                    slot.renderer.SetPropertyBlock(slot.dry.isEmpty?null:slot.dry,slot.index);
                    continue;
                }
                var c=slot.tint;float shade=PlayerFabricAppearance.Shade(next,slot.boots);
                slot.effect.SetColor("_BaseColor",new Color(c.r*shade,c.g*shade,c.b*shade,c.a));
                slot.effect.SetFloat("_Smoothness",PlayerFabricAppearance.Gloss(next,slot.gloss,slot.boots));
                slot.renderer.SetPropertyBlock(slot.effect,slot.index);
            }
            PlayerWetLook=next;
        }
    }
}
