using System;
using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    sealed partial class ResidentView
    {
        sealed class FaceMesh
        {
            public SkinnedMeshRenderer target;
            public Mesh original,variant;
            public Transform[] oldBones,newBones;
            public Transform oldRoot,newRoot;
            public Bounds oldBounds,newBounds;
            public readonly int[] indices={-1,-1,-1,-1};
            public int blink=-1;
        }
        FaceMesh[] faceMeshes;
        public int OriginFaceMeshCount=>faceMeshes?.Length??0;
        public OriginFaceProfile ActiveFace {get;private set;}
        // A separate compact deformation-only FBX retains exact original
        // topology, rest positions, materials, 53-bone bind matrices and skin
        // weights. Reuse existing actual renderer and skeletal animation,
        // leave the shared Resident asset and every NPC untouched.
        void BuildOriginFace(Dictionary<string,Transform> bones)
        {
            var prefab=Resources.Load<GameObject>(OriginFaceGeometry.Asset);if(!prefab)return;
            var targets=body.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var sources=prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var matches=new List<FaceMesh>(3);
            foreach(string part in new[]{"Body","Eyebrows","Eyes"})
            {
                SkinnedMeshRenderer target=null,source=null;
                foreach(var r in targets)if(r.name==part){target=r;break;}
                foreach(var r in sources)if(r.name==part){source=r;break;}
                if(!target||!source||!source.sharedMesh||!target.sharedMesh||
                    target.sharedMaterials.Length!=source.sharedMaterials.Length)return;
                var sourceBones=source.bones;var mapped=new Transform[sourceBones.Length];
                if(mapped.Length==0||source.sharedMesh.bindposes.Length!=mapped.Length)return;
                for(int i=0;i<mapped.Length;i++)
                    if(!sourceBones[i]||!bones.TryGetValue(sourceBones[i].name,out mapped[i]))return;
                Transform newRoot=null;
                if(source.rootBone&&!bones.TryGetValue(source.rootBone.name,out newRoot))return;
                var mesh=new FaceMesh{target=target,original=target.sharedMesh,variant=source.sharedMesh,
                    oldBones=target.bones,newBones=mapped,oldRoot=target.rootBone,newRoot=newRoot,
                    oldBounds=target.localBounds,newBounds=source.localBounds};
                for(int i=0;i<source.sharedMesh.blendShapeCount;i++)
                {
                    string actual=source.sharedMesh.GetBlendShapeName(i);
                    if(Matches(actual,HealthyBlinkTiming.Shape))mesh.blink=i;
                    for(int p=0;p<OriginFaceGeometry.ShapeCount;p++)
                    {
                        string shape=OriginFaceGeometry.Shape(p);
                        if(actual==shape||actual.EndsWith("."+shape,StringComparison.Ordinal))mesh.indices[p]=i;
                    }
                }
                // Body must contain all four shapes; eyes and brows must
                // align with both weathered and adult fit, even where older
                // narrow/broad shapes have no displacement.
                if(mesh.indices[3]<0||(part=="Body"&&(mesh.indices[0]<0||mesh.indices[1]<0||mesh.indices[2]<0))||
                    (part!="Body"&&mesh.indices[2]<0))return;
                matches.Add(mesh);
            }
            // Fail closed if ANY matching component is missing. No partial head
            // deformation that could misalign eyes or eyebrows.
            faceMeshes=matches.ToArray();
            // Neutral imported basis is exactly the original geometry, but
            // keeping the blink-capable copy avoids repeated mesh swaps.
            if(HasFaceBlinkAssets)ApplyOriginFace(SurvivorOrigin.Morgan);
        }
        void ApplyHealthyEyeFinish(ArtLibrary art)
        {
            if(kind!=0)return;
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if(renderer.name!="Eyes")continue;
                var materials=renderer.sharedMaterials;bool changed=false;
                for(int i=0;i<materials.Length;i++)
                {
                    var finish=art.HealthyEyeFinish(materials[i].name);
                    if(finish){materials[i]=finish;changed=true;}
                }
                if(changed)renderer.sharedMaterials=materials;
            }
        }
        void ApplyOriginFace(SurvivorOrigin origin)
        {
            if(faceMeshes==null)return;
            var profile=OriginFaceGeometry.Profile(origin);
            foreach(var part in faceMeshes)
            {
                var renderer=part.target;
                if(profile.Original&&!HasFaceBlinkAssets)
                {
                    if(renderer.sharedMesh!=part.original)
                    {
                        renderer.sharedMesh=part.original;renderer.bones=part.oldBones;
                        renderer.rootBone=part.oldRoot;renderer.localBounds=part.oldBounds;
                    }
                    continue;
                }
                if(renderer.sharedMesh!=part.variant)
                {
                    renderer.sharedMesh=part.variant;renderer.bones=part.newBones;
                    renderer.rootBone=part.newRoot;renderer.localBounds=part.newBounds;
                }
                for(int i=0;i<part.indices.Length;i++)if(part.indices[i]>=0)
                    renderer.SetBlendShapeWeight(part.indices[i],profile.At(i)*100f);
                if(part.blink>=0)renderer.SetBlendShapeWeight(part.blink,0);
            }
            ActiveFace=profile;ResetHealthyBlink();
        }
    }
}
