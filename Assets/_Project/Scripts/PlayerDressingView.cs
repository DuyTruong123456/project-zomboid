using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    sealed partial class ResidentView
    {
        sealed class DressingSurface
        {
            public SkinnedMeshRenderer overlay,outfit;
            public Mesh source,mesh;
            public bool attempted;
            public int profile=-1;
        }
        DressingSurface[] dressingSurfaces;
        SkinnedMeshRenderer dressingJeans;
        Material dressingFinish;
        Texture2D dressingCloth;
        MaterialPropertyBlock dressingBlock;
        int dressingTint=-1;

        // Render the recorded regions, not invented locations or left/right
        // wounds. A lower-region treatment is shown as neutral gaiter cuffs.
        public int PlayerDressingRegions {get;private set;}
        void UpdatePlayerDressing(Expedition game,bool hidden)
        {
            if(kind!=0||Identity!=0)return;
            var regions=hidden?DressingRegion.None:PlayerDressingAppearance.Regions(game);
            if(regions==DressingRegion.None)
            {
                if(PlayerDressingRegions!=0)ClearPlayerDressing();
                return;
            }
            dressingSurfaces??=new DressingSurface[2];
            PlayerDressingRegions=0;
            SetDressingSurface(0,originGarments?[(int)ActiveUpperGarment],(regions&DressingRegion.Upper)!=0);
            SetDressingSurface(1,dressingJeans,(regions&DressingRegion.Lower)!=0);
            foreach(var d in dressingSurfaces)if(d?.overlay&&d.overlay.gameObject.activeSelf)
                PlayerDressingRegions|=d==dressingSurfaces[0]?1:2;
            if(PlayerDressingRegions==0)return;
            // Two muted, non-graphic fabric finishes running from the actual
            // dressing clock and actual soaking, not a separate treatment state.
            int tint=PlayerDressingAppearance.Fabric(game);
            if(tint==dressingTint)return;
            dressingTint=tint;dressingBlock??=new MaterialPropertyBlock();
            dressingBlock.SetColor("_BaseColor",tint switch {
                3=>new Color(.60f,.58f,.50f,1),2=>new Color(.72f,.70f,.62f,1),
                1=>new Color(.80f,.77f,.67f,1),_=>Color.white});
            foreach(var d in dressingSurfaces)if(d?.overlay)d.overlay.SetPropertyBlock(dressingBlock);
        }
        void ClearPlayerDressing()
        {
            PlayerDressingRegions=0;dressingTint=-1;
            if(dressingSurfaces==null)return;
            foreach(var d in dressingSurfaces)if(d?.overlay)d.overlay.gameObject.SetActive(false);
        }
        void ReleasePlayerDressing()
        {
            if(dressingSurfaces!=null)foreach(var d in dressingSurfaces)if(d?.mesh)Object.Destroy(d.mesh);
            if(dressingFinish)Object.Destroy(dressingFinish);
            if(dressingCloth)Object.Destroy(dressingCloth);
        }
        void SetDressingSurface(int index,SkinnedMeshRenderer outfit,bool active)
        {
            var d=dressingSurfaces[index];
            if(!active||!outfit)
            {
                if(d?.overlay&&d.overlay.gameObject.activeSelf)d.overlay.gameObject.SetActive(false);
                return;
            }
            if(d==null)dressingSurfaces[index]=d=new DressingSurface();
            if(!d.attempted||d.outfit!=outfit||d.source!=outfit.sharedMesh)
            {
                if(d.overlay){d.overlay.gameObject.SetActive(false);Object.Destroy(d.overlay.gameObject);}
                if(d.mesh)Object.Destroy(d.mesh);
                d.overlay=null;d.mesh=null;d.source=outfit.sharedMesh;d.outfit=outfit;d.attempted=true;d.profile=-1;
                BuildDressingSurface(d,index==0);
                dressingTint=-1;
            }
            if(!d.overlay)return;
            if(d.profile!=appliedOrigin)
            {
                d.profile=appliedOrigin;
                if(d.source.isReadable)for(int i=0;i<d.mesh.blendShapeCount;i++)
                    d.overlay.SetBlendShapeWeight(i,d.outfit.GetBlendShapeWeight(i));
            }
            if(!d.overlay.gameObject.activeSelf)d.overlay.gameObject.SetActive(true);
        }

        void BuildDressingSurface(DressingSurface surface,bool upper)
        {
            // Stock Morgan's production FBX is non-readable. The existing
            // readable physique asset has the identical neutral geometry,
            // fitted clothes and a validated map onto the exact same rig.
            PhysiqueMesh fit=null;
            if(physiqueMeshes!=null)
                foreach(var p in physiqueMeshes)if(p.target==surface.outfit){fit=p;break;}
            if(fit==null)return;
            bool current=surface.source&&surface.source.isReadable;
            var actual=current?surface.source:fit.variant;
            var bones=current?surface.outfit.bones:fit.newBones;
            var anchor=current?surface.outfit.rootBone:fit.newRoot;
            if(!actual||!actual.isReadable||bones==null)return;
            var bind=actual.bindposes;var vertices=actual.vertices;var normals=actual.normals;
            if(bind.Length!=bones.Length||vertices.Length!=normals.Length)return;

            bool Point(string name,out Vector3 result)
            {
                for(int i=0;i<bones.Length;i++)if(bones[i]&&bones[i].name==name)
                {result=bind[i].inverse.MultiplyPoint3x4(Vector3.zero);return true;}
                result=default;return false;
            }
            string nearL=upper?"upperarm_l":"foot_l",nearR=upper?"upperarm_r":"foot_r";
            string farL=upper?"spine_01":"calf_l",farR=upper?"spine_01":"calf_r";
            if(!Point(nearL,out var l)||!Point(nearR,out var r)||!Point(farL,out var a)||!Point(farR,out var b))return;
            float width=Vector3.Distance(l,r);
            float distance=upper?Vector3.Distance((l+r)*.5f,a):.5f*(Vector3.Distance(l,a)+Vector3.Distance(r,b));
            if(width<.001f||distance<.001f)return;

            var uv=new Vector2[vertices.Length];var triangles=actual.triangles;var kept=new List<int>(1000);
            var skin=upper?actual.boneWeights:null;
            var limb=upper?new bool[bones.Length]:null;
            if(upper)for(int i=0;i<bones.Length;i++)
            {
                string n=bones[i]?bones[i].name:"";
                limb[i]=n.Contains("arm_")||n.StartsWith("hand_")||n.StartsWith("index_")||n.StartsWith("middle_")||
                    n.StartsWith("thumb_")||n.StartsWith("pinky_")||n.StartsWith("ring_");
            }
            float LimbWeight(BoneWeight v)=>(limb[v.boneIndex0]?v.weight0:0)+(limb[v.boneIndex1]?v.weight1:0)+
                (limb[v.boneIndex2]?v.weight2:0)+(limb[v.boneIndex3]?v.weight3:0);
            void Project(Quaternion sourceAxis)
            {
                Vector3 vl=sourceAxis*l,vr=sourceAxis*r,va=sourceAxis*a,vb=sourceAxis*b;
                Vector3 right=(vl-vr).normalized,up=upper?((vl+vr)*.5f-va).normalized:((va+vb-vl-vr)*.5f).normalized;
                Vector3 depth=Vector3.Cross(right,up).normalized;
                if(depth.sqrMagnitude<.9f)return;
                for(int i=0;i<vertices.Length;i++)
                {
                    var p=vertices[i];var center=upper?va:Vector3.Dot(p-(vl+vr)*.5f,right)>0?vl:vr;
                    var delta=p-center;
                    float cross=Vector3.Dot(delta,right)/width;
                    float height=Vector3.Dot(delta,up)/distance;
                    float v=upper?(height-.50f+cross*.13f)/.43f+.5f:(height-.46f)/.27f+.5f;
                    // Actual skin weights exclude the sleeve's lower bleed
                    // into the torso projection. Keep source-normal offset,
                    // not a detached sheet or cylindrical limb assumption.
                    if(upper&&(Mathf.Abs(cross)>.76f||skin.Length==vertices.Length&&LimbWeight(skin[i])>.62f))v=3;
                    uv[i]=new Vector2(Vector3.Dot(delta,depth)/width*2+cross*1.4f,v);
                }
                for(int i=0;i<triangles.Length;i+=3)
                {
                    int x=triangles[i],y=triangles[i+1],z=triangles[i+2];
                    float p=uv[x].y,q=uv[y].y,s=uv[z].y;
                    if(upper&&(p==3||q==3||s==3))continue;
                    if(Mathf.Min(p,Mathf.Min(q,s))>.91f||Mathf.Max(p,Mathf.Max(q,s))<.09f)continue;
                    kept.Add(x);kept.Add(y);kept.Add(z);
                }
            }
            Project(Quaternion.identity);
            // The source FBX stores its raw garment as Z-up and its link
            // matrices as Y-up; Unity generally reconciles them on import.
            // Preserve both exact importer conventions rather than assuming
            // an arbitrary geometry offset when no source faces intersect.
            if(kept.Count<12){kept.Clear();Project(Quaternion.Euler(90,0,0));}
            if(kept.Count<12){kept.Clear();Project(Quaternion.Euler(-90,0,0));}
            for(int i=0;i<vertices.Length;i++)vertices[i]+=normals[i]*(distance*.0065f);
            if(kept.Count<12||kept.Count>PlayerDressingAppearance.MaxIndices)return;
            // Clone retains exact weighted vertices, bind pose and all
            // physique blend keys. Only bounded intersecting surface triangles
            // and a new cloth projection get drawn.
            var mesh=surface.mesh=Object.Instantiate(actual);mesh.name=upper?"Fitted upper dressing":"Fitted ankle dressing";
            mesh.vertices=vertices;mesh.uv=uv;mesh.subMeshCount=1;mesh.SetTriangles(kept,0,false);
            var go=new GameObject(mesh.name);go.layer=surface.outfit.gameObject.layer;go.transform.SetParent(surface.outfit.transform,false);
            var renderer=surface.overlay=go.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh=mesh;renderer.bones=bones;renderer.rootBone=anchor;
            renderer.localBounds=surface.outfit.localBounds;renderer.quality=surface.outfit.quality;
            renderer.sharedMaterial=DressingFinish();
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;
        }

        Material DressingFinish()
        {
            if(dressingFinish)return dressingFinish;
            const int w=64,h=128;
            dressingCloth=new Texture2D(w,h,TextureFormat.RGBA32,true){name="Original woven field cloth",wrapModeU=TextureWrapMode.Repeat,wrapModeV=TextureWrapMode.Clamp};
            var pixels=new Color32[w*h];
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                float edges=.022f*Mathf.Sin(x*Mathf.PI*2/w*3)+.008f*Mathf.Sin(x*Mathf.PI*2/w*11);
                float v=(float)y/(h-1)-edges;
                byte alpha=(byte)(v>.11f&&v<.89f?255:0);
                float fold=(v*4.8f)%1f;
                int shade=(int)(208+9*Mathf.Sin(x*Mathf.PI*2/w)*Mathf.Cos(y*.09f))+(x+y)%3*4-(fold<.14f?25:fold<.23f?10:0);
                pixels[y*w+x]=new Color32((byte)(shade+6),(byte)shade,(byte)(shade-15),alpha);
            }
            dressingCloth.SetPixels32(pixels);dressingCloth.Apply(true,true);
            dressingFinish=new Material(traumaMaterial){name="Layered linen dressing",renderQueue=2450};
            dressingFinish.SetTexture("_BaseMap",dressingCloth);dressingFinish.SetColor("_BaseColor",Color.white);
            dressingFinish.SetFloat("_Smoothness",.15f);dressingFinish.SetFloat("_Metallic",0);
            dressingFinish.SetFloat("_AlphaClip",1);dressingFinish.SetFloat("_Cutoff",.45f);
            dressingFinish.EnableKeyword("_ALPHATEST_ON");return dressingFinish;
        }
    }
}
