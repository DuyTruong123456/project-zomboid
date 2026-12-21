using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    sealed partial class ResidentView
    {
        // Created once in the actual player's bind pose; all parts attach to live
        // bones. Only one background cohort is active at a time, never per-NPC.
        Transform[][] originWear;
        Vector3[][] originWearRest,originWearForward;
        int appliedOrigin=-1;
        const string OriginWearPrefix="Origin wear / ";
        void BuildOriginWear(ArtLibrary art)
        {
            originWear=new Transform[SurvivorBackground.Count][];
            originWearRest=new Vector3[SurvivorBackground.Count][];originWearForward=new Vector3[SurvivorBackground.Count][];
            Vector3 shoulders=(arms[0].position+arms[1].position)*.5f;
            // Waist and shoulder midpoint follow the same spine used by the
            // backpack, but every pouch is on the front/left and flat.
            for(int i=0;i<SurvivorBackground.Count;i++)
            {
                var origin=(SurvivorOrigin)i;originWear[i]=new Transform[OriginAppearance.Count(origin)];
                originWearRest[i]=new Vector3[originWear[i].Length];originWearForward[i]=new Vector3[originWear[i].Length];
                for(int k=0;k<originWear[i].Length;k++)
                {
                    var spec=OriginAppearance.Part(origin,k);
                    Transform bone=spine;Vector3 center=spine.position;Quaternion frame=Quaternion.identity;
                    switch(spec.anchor)
                    {
                        case OriginAnchor.Chest:center=Vector3.Lerp(spine.position,shoulders,.60f);break;
                        case OriginAnchor.Neck:center=head.position-Vector3.up*.05f;break;
                        case OriginAnchor.LeftUpperArm:
                            bone=arms[0];center=Vector3.Lerp(arms[0].position,elbows[0].position,.43f);
                            frame=Quaternion.FromToRotation(Vector3.up,elbows[0].position-arms[0].position);break;
                    }
                    // Keep the pose-relative frame, then attach to the anatomical
                    // bone preserving world dimensions; no manual per-frame updates.
                    var piece=new GameObject(OriginWearPrefix+spec.label);
                    var t=piece.transform;
                    t.SetPositionAndRotation(center+frame*new Vector3(spec.x,spec.y,spec.z),frame*Quaternion.Euler(spec.pitch,0,spec.roll));
                    t.localScale=new Vector3(spec.w,spec.h,spec.d);
                    t.SetParent(bone,true);
                    var mesh=piece.AddComponent<MeshFilter>();
                    var style=OriginAccessoryAppearance.Style(spec);
                    mesh.sharedMesh=art.OriginWearMesh(style);
                    PrepareOriginStrap(art,origin,k,t,mesh);
                    var renderer=piece.AddComponent<MeshRenderer>();
                    renderer.sharedMaterials=new[]{art.OriginWearMaterial(style),art.BaseFinish};
                    renderer.shadowCastingMode=OriginAccessoryAppearance.CastsShadow(style)?ShadowCastingMode.On:ShadowCastingMode.Off;
                    renderer.receiveShadows=true;
                    Color tint=new Color32((byte)(spec.tint>>16),(byte)(spec.tint>>8),(byte)spec.tint,255);
                    var color=new MaterialPropertyBlock();color.SetColor("_BaseColor",tint);
                    color.SetFloat("_Metallic",0);color.SetFloat("_Smoothness",.09f);renderer.SetPropertyBlock(color);
                    // Muted stitches/sewn edges use second shared matte finish;
                    // preserve the exact role colour on the textured primary.
                    var seam=new MaterialPropertyBlock();
                    var thread=Color.Lerp(tint,new Color(.57f,.52f,.43f),.37f);
                    seam.SetColor("_BaseColor",thread);seam.SetFloat("_Metallic",0);
                    seam.SetFloat("_Smoothness",.12f);renderer.SetPropertyBlock(seam,1);
                    // No primitive factory/collider, no real slot or usable item.
                    originWear[i][k]=t;originWearRest[i][k]=t.localPosition;
                    originWearForward[i][k]=bone.InverseTransformVector(Vector3.forward*size);piece.SetActive(false);
                }
            }
        }
        void SwitchOriginWear(SurvivorOrigin origin)
        {
            if(originWear==null)return;
            int chosen=(int)origin;
            for(int i=0;i<originWear.Length;i++)foreach(var part in originWear[i])
                if(part)part.gameObject.SetActive(i==chosen);
        }
        void FitOriginWear(OriginPhysiqueProfile profile)
        {
            if(originWear==null)return;
            // Move the front fabric straps/patches/pouches by the measured
            // median clothing surface shift in this same authored bind frame.
            // Bone attachment/rotation/scale stays exactly the original.
            for(int i=0;i<originWear.Length;i++)for(int k=0;k<originWear[i].Length;k++)
            {
                var part=originWear[i][k];if(!part)continue;
                var spec=OriginAppearance.Part((SurvivorOrigin)i,k);
                float shift=i==appliedOrigin&&spec.z>0?OriginPhysiqueAppearance.ForwardShift(profile,spec.anchor)+OriginOutfitAppearance.ForwardShift(ActiveUpperGarment,spec.anchor):0;
                part.localPosition=originWearRest[i][k]+originWearForward[i][k]*shift;
            }
        }
        public int OriginAccessoryCount
        {
            get
            {
                if(originWear==null)return 0;
                int count=0;
                foreach(var group in originWear)foreach(var part in group)if(part&&part.gameObject.activeSelf)count++;
                return count;
            }
        }
        // Useful for a real-player screenshot smoke: all visible parts must be
        // exactly the current cohort and have their actual render-only components.
        public bool OriginAccessoriesMatch(SurvivorOrigin origin)
        {
            if(originWear==null)return origin==SurvivorOrigin.Morgan;
            for(int i=0;i<originWear.Length;i++)for(int k=0;k<originWear[i].Length;k++)
            {
                var part=originWear[i][k];
                if(!part || part.gameObject.activeSelf!=(i==(int)origin) || part.GetComponent<Collider>() ||
                    !part.TryGetComponent<MeshFilter>(out var mesh) || !mesh.sharedMesh ||
                    !part.TryGetComponent<MeshRenderer>(out var renderer) || !renderer.sharedMaterial || !renderer.HasPropertyBlock())return false;
                var anchor=OriginAppearance.Part((SurvivorOrigin)i,k).anchor;
                if(part.parent!=(anchor==OriginAnchor.LeftUpperArm?arms[0]:spine))return false;
            }
            return OriginAccessoryCount==OriginAppearance.Count(origin);
        }
    }
}
