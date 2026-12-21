using System;
using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    sealed partial class ResidentView
    {
        sealed class PhysiqueMesh
        {
            public SkinnedMeshRenderer target;
            public Mesh original,variant;
            public Transform[] oldBones,newBones;
            public Transform oldRoot,newRoot;
            public Bounds oldBounds,newBounds;
            public bool body;
            public readonly int[] physique={-1,-1,-1};
            public readonly int[] face={-1,-1,-1,-1};
            public int blink=-1;
        }
        PhysiqueMesh[] physiqueMeshes;
        public int OriginPhysiqueMeshCount=>physiqueMeshes?.Length??0;
        public OriginPhysiqueProfile ActivePhysique {get;private set;}
        // A separately imported healthy combined Body+five wardrobe mesh asset,
        // with the same four facial Body morphs as the existing face asset.
        // Swap only the actual player's renderers, never clothing/equipment
        // game items, bones, collision, IK, animations or NPC asset references.
        void BuildOriginPhysique(Dictionary<string,Transform> bones)
        {
            var prefab=Resources.Load<GameObject>(OriginPhysiqueAppearance.Asset);if(!prefab)return;
            var targetMeshes=body.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var sources=prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var matches=new List<PhysiqueMesh>(6);
            foreach(string name in new[]{"Body","Cloth_jacket","Cloth_hoodie","Cloth_jeans","Cloth_boots","Cloth_shirt"})
            {
                SkinnedMeshRenderer target=null,source=null;
                foreach(var r in targetMeshes)if(r.name==name){target=r;break;}
                foreach(var r in sources)if(r.name==name){source=r;break;}
                if(!target||!source||!target.sharedMesh||!source.sharedMesh||target.sharedMaterials.Length!=source.sharedMaterials.Length)return;
                var sourceBones=source.bones;var mapped=new Transform[sourceBones.Length];
                if(mapped.Length==0||source.sharedMesh.bindposes.Length!=mapped.Length)return;
                for(int i=0;i<mapped.Length;i++)
                    if(!sourceBones[i]||!bones.TryGetValue(sourceBones[i].name,out mapped[i]))return;
                Transform newRoot=null;
                if(source.rootBone&&!bones.TryGetValue(source.rootBone.name,out newRoot))return;
                var item=new PhysiqueMesh{target=target,original=target.sharedMesh,variant=source.sharedMesh,
                    oldBones=target.bones,newBones=mapped,oldRoot=target.rootBone,newRoot=newRoot,
                    oldBounds=target.localBounds,newBounds=source.localBounds,body=name=="Body"};
                for(int i=0;i<source.sharedMesh.blendShapeCount;i++)
                {
                    string actual=source.sharedMesh.GetBlendShapeName(i);
                    if(item.body&&Matches(actual,HealthyBlinkTiming.Shape))item.blink=i;
                    for(int j=0;j<OriginPhysiqueAppearance.ShapeCount;j++)if(Matches(actual,OriginPhysiqueAppearance.Shape(j)))item.physique[j]=i;
                    if(item.body)for(int j=0;j<OriginFaceGeometry.ShapeCount;j++)if(Matches(actual,OriginFaceGeometry.Shape(j)))item.face[j]=i;
                }
                if(item.physique[0]<0||item.physique[1]<0||
                    (name!="Cloth_boots"&&item.physique[2]<0)||
                    item.body&&(item.face[0]<0||item.face[1]<0||item.face[2]<0||item.face[3]<0))return;
                matches.Add(item);
            }
            // All six matching components or none. Never reshape skin without
            // matching worn garments, or omit face alignment by partially loading.
            physiqueMeshes=matches.ToArray();
        }
        static bool Matches(string actual,string shape)=>actual==shape||actual.EndsWith("."+shape,StringComparison.Ordinal);
        void ApplyOriginPhysique(SurvivorOrigin origin)
        {
            var profile=OriginPhysiqueAppearance.Profile(origin);
            if(physiqueMeshes==null||OriginFaceMeshCount!=3)profile=new OriginPhysiqueProfile(0,0);
            if(physiqueMeshes!=null)
                foreach(var part in physiqueMeshes)
                {
                    var r=part.target;
                    if(profile.Original)
                    {
                        // ApplyOriginFace ran directly before this method, so
                        // Body already has the correct original or face asset.
                        if(!part.body&&r.sharedMesh!=part.original)
                        {r.sharedMesh=part.original;r.bones=part.oldBones;r.rootBone=part.oldRoot;r.localBounds=part.oldBounds;}
                        continue;
                    }
                    if(r.sharedMesh!=part.variant)
                    {r.sharedMesh=part.variant;r.bones=part.newBones;r.rootBone=part.newRoot;r.localBounds=part.newBounds;}
                    for(int i=0;i<OriginPhysiqueAppearance.ShapeCount;i++)
                        if(part.physique[i]>=0)r.SetBlendShapeWeight(part.physique[i],profile.At(i)*100);
                    if(part.body)
                    {
                        // Identical face morph geometry in the combined new Body
                        // asset; existing brows/eyes remain on the face asset.
                        var face=OriginFaceGeometry.Profile(origin);
                        for(int i=0;i<OriginFaceGeometry.ShapeCount;i++)r.SetBlendShapeWeight(part.face[i],face.At(i)*100);
                        if(part.blink>=0)r.SetBlendShapeWeight(part.blink,0);
                    }
                }
            ActivePhysique=profile;FitOriginWear(profile);ResetHealthyBlink();
        }
    }
}
