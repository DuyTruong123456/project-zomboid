using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    sealed partial class ResidentView
    {
        // Healthy alternate hair fit uses the same original body profile;
        // infected hair geometry is not compatible despite equal bind matrices.
        // No duplicate animation, body or infected skin is instantiated.
        SkinnedMeshRenderer[] originHair;
        OriginHairStyle selectedHair;
        bool hairHelmet;
        public OriginHairStyle ActiveHair=>selectedHair;
        public int VisibleHairCount
        {
            get
            {
                if(originHair==null)return 0;
                int n=0;foreach(var r in originHair)if(r&&r.gameObject.activeSelf)n++;return n;
            }
        }
        void BuildOriginHead(ArtLibrary art,Dictionary<string,Transform> bones,OriginHairStyle? only=null)
        {
            originHair=new SkinnedMeshRenderer[5];
            foreach(var r in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if(r.name==OriginHeadAppearance.MeshName(OriginHairStyle.Original)){originHair[0]=r;break;}
            // Original healthy renderer is the authoritative local transform.
            // The new source was exported with identical healthy body fit,
            // reference pose, mesh-local axes and skeletal bind data.
            var prefab=Resources.Load<GameObject>("Art/Models/ResidentHealthyHair");
            void Rebind(GameObject source,OriginHairStyle style)
            {
                if(only.HasValue&&only.Value!=style||!source||!originHair[0])return;
                SkinnedMeshRenderer src=null;
                string name=OriginHeadAppearance.MeshName(style);
                foreach(var r in source.GetComponentsInChildren<SkinnedMeshRenderer>(true))if(r.name==name){src=r;break;}
                if(!src||!src.sharedMesh)return;
                var sourceBones=src.bones;var mapped=new Transform[sourceBones.Length];
                if(sourceBones.Length==0||src.sharedMesh.bindposes.Length!=sourceBones.Length)return;
                for(int i=0;i<mapped.Length;i++)
                    if(!sourceBones[i]||!bones.TryGetValue(sourceBones[i].name,out mapped[i]))return;
                var original=originHair[0];
                var go=new GameObject(name);go.SetActive(false);
                var t=go.transform;t.SetParent(original.transform.parent,false);
                t.localPosition=original.transform.localPosition;t.localRotation=original.transform.localRotation;t.localScale=original.transform.localScale;
                var skin=go.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=src.sharedMesh;
                skin.bones=mapped;skin.rootBone=original.rootBone;skin.localBounds=src.localBounds;
                skin.quality=src.quality;skin.updateWhenOffscreen=src.updateWhenOffscreen;
                // Use existing healthy alpha-cut texture material; never the
                // infected mesh's shader/skin/vertex-color tint.
                var mats=src.sharedMaterials;
                var healthy=art.HealthyHair(name);
                for(int i=0;i<mats.Length;i++)mats[i]=healthy;
                skin.sharedMaterials=mats;
                originHair[(int)style]=skin;
            }
            Rebind(prefab,OriginHairStyle.ShortCropped);
            Rebind(prefab,OriginHairStyle.LayeredBob);
            Rebind(Resources.Load<GameObject>("Art/Models/ResidentOpenFringeHair"),OriginHairStyle.TiedBack);
            if(!only.HasValue||only.Value==OriginHairStyle.OpenBob)
                Rebind(Resources.Load<GameObject>("Art/Models/ResidentOpenBobHair"),OriginHairStyle.OpenBob);
            SwitchOriginHair(SurvivorOrigin.Morgan,false);
        }
        void SwitchOriginHair(SurvivorOrigin origin,bool helmeted)
        {
            if(originHair==null)return;
            SwitchHairStyle(OriginHeadAppearance.Hair(origin),helmeted);
        }
        void SwitchHairStyle(OriginHairStyle chosen,bool helmeted)
        {
            if(originHair==null)return;
            if(!originHair[(int)chosen])chosen=OriginHairStyle.Original;
            selectedHair=chosen;hairHelmet=helmeted;
            for(int i=0;i<originHair.Length;i++)if(originHair[i])
                originHair[i].gameObject.SetActive(!helmeted&&i==(int)chosen);
        }
        void UpdateOriginHairHelmet(bool helmeted)
        {
            if(originHair==null||helmeted==hairHelmet)return;
            if(neighborLook.HasValue)SwitchHairStyle(neighborLook.Value.hair,helmeted);
            else SwitchOriginHair(appliedOrigin>=0?(SurvivorOrigin)appliedOrigin:SurvivorOrigin.Morgan,helmeted);
        }
    }
}
