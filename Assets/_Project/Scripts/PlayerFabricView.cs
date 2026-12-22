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
        public int PlayerMudLook {get;private set;}
        public int PlayerGrimeLook {get;private set;}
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
            // exact new dry state including Morgan’s textured fabric overrides
            // and any untouched shared material. Reuse both blocks thereafter.
            foreach(var slot in wetFabric)
            {
                slot.dry.Clear();slot.effect.Clear();
                slot.renderer.GetPropertyBlock(slot.dry,slot.index);
                slot.renderer.GetPropertyBlock(slot.effect,slot.index);
                // Existing origin code writes BaseColor only when it has an
                // authored override; all other native clothing has no block.
                slot.tint=slot.dry.isEmpty?slot.material.GetColor("_BaseColor"):slot.dry.GetColor("_BaseColor");
                slot.gloss=slot.material.GetFloat("_Smoothness");
                if(appliedOrigin>=0&&!slot.dry.isEmpty)slot.gloss=slot.dry.GetFloat("_Smoothness");
            }
            PlayerWetLook=FabricWetLook.Dry;PlayerMudLook=0;PlayerGrimeLook=0;
        }
        public void UpdatePlayerWetLook(float wetness)=>UpdatePlayerFabric(wetness,0);
        public void UpdatePlayerFabric(float wetness,int mudSteps)=>UpdatePlayerCondition(wetness,mudSteps,0);
        public void UpdatePlayerCondition(float wetness,int mudSteps,float grime)
        {
            if(originWear==null)return; // actual player only, not NPC or infected
            if(wetFabric==null)CachePlayerFabric();
            var next=PlayerFabricAppearance.Look(wetness);int mud=PlayerFabricAppearance.MudLevel(mudSteps);
            int dirt=grime<20?0:grime<50?1:grime<80?2:3;
            if(next==PlayerWetLook&&mud==PlayerMudLook&&dirt==PlayerGrimeLook)return;
            foreach(var slot in wetFabric)
            {
                int sole=slot.boots?mud:0;
                if(next==FabricWetLook.Dry&&sole==0&&dirt==0)
                {
                    slot.renderer.SetPropertyBlock(slot.dry.isEmpty?null:slot.dry,slot.index);
                    continue;
                }
                var c=slot.tint;float shade=PlayerFabricAppearance.Shade(next,slot.boots);
                var wet=new Color(c.r*shade,c.g*shade,c.b*shade,c.a);
                // Existing actual carried mud loads only the original boot
                // material. Retain source texture, normals and all body slots.
                if(sole>0)wet=Color.Lerp(wet,new Color(.45f,.30f,.17f,c.a),PlayerFabricAppearance.MudBlend(sole));
                if(dirt>0)wet=Color.Lerp(wet,new Color(.35f,.28f,.18f,c.a),dirt*.085f);
                slot.effect.SetColor("_BaseColor",wet);
                float gloss=PlayerFabricAppearance.Gloss(next,slot.gloss,slot.boots);
                if(sole>0)gloss=Mathf.Max(0,gloss-.025f*sole);
                slot.effect.SetFloat("_Smoothness",gloss);
                slot.renderer.SetPropertyBlock(slot.effect,slot.index);
            }
            PlayerWetLook=next;PlayerMudLook=mud;PlayerGrimeLook=dirt;
        }
    }
}
