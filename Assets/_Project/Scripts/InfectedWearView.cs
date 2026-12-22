using System.Collections.Generic;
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
        Mesh civilianHeadwearMesh;
        Transform civilianHeadwear;
        public CivilianHeadwear HeadwearStyle {get;private set;}
        public bool HasCivilianHeadwear=>civilianHeadwear!=null;
        public bool CivilianHeadwearVisible=>civilianHeadwear!=null&&civilianHeadwear.gameObject.activeInHierarchy;
        void DressCivilianHead(ArtLibrary art,int id)
        {
            HeadwearStyle=InfectedAppearance.Headwear(Attire,id,kind);
            if(HeadwearStyle==CivilianHeadwear.None)return;
            // Fit to the genuine active skinned hair in its authored rest
            // pose. Only selected ordinary infected need these small meshes.
            var hair=new List<Vector3>();var sample=new Mesh();
            foreach(var r in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if(!r.enabled||!r.gameObject.activeInHierarchy||!r.name.StartsWith("Hair_"))continue;
                r.BakeMesh(sample);
                foreach(var v in sample.vertices)hair.Add(r.transform.TransformPoint(v));
            }
            Object.Destroy(sample);
            var center=head.position+Vector3.up*.16f*size;
            float top=head.position.y+.20f*size,rx=.105f*size,rz=.122f*size;
            if(hair.Count>0)
            {
                float maxY=float.NegativeInfinity;foreach(var v in hair)maxY=Mathf.Max(maxY,v.y);
                if(maxY>head.position.y+.04f*size&&maxY<head.position.y+.38f*size)
                {
                    float loX=float.PositiveInfinity,hiX=float.NegativeInfinity,loZ=float.PositiveInfinity,hiZ=float.NegativeInfinity;
                    foreach(var v in hair)if(v.y>maxY-.11f*size)
                    {loX=Mathf.Min(loX,v.x);hiX=Mathf.Max(hiX,v.x);loZ=Mathf.Min(loZ,v.z);hiZ=Mathf.Max(hiZ,v.z);}
                    center=new Vector3((loX+hiX)*.5f,maxY-.06f*size,(loZ+hiZ)*.5f);top=maxY;
                    rx=Mathf.Clamp((hiX-loX)*.5f+.012f*size,.10f*size,.155f*size);
                    rz=Mathf.Clamp((hiZ-loZ)*.5f+.012f*size,.113f*size,.17f*size);
                }
            }
            const int sides=20;
            var vertices=new List<Vector3>();var uv=new List<Vector2>();var fabric=new List<int>();var trim=new List<int>();
            void Ring(float y,float a,float b,float dz=0)
            {
                for(int n=0;n<sides;n++)
                {
                    float angle=n*2*Mathf.PI/sides;
                    var p=new Vector3(center.x+a*Mathf.Cos(angle),y,center.z+dz+b*Mathf.Sin(angle));
                    vertices.Add(head.InverseTransformPoint(p));uv.Add(new Vector2(n/(float)sides,(y-top)/(.2f*size)+.5f));
                }
            }
            void Join(int first,int second,List<int> target)
            {
                for(int n=0;n<sides;n++)
                {int a=first+n,b=first+(n+1)%sides,c=second+n,d=second+(n+1)%sides;target.Add(a);target.Add(c);target.Add(b);target.Add(b);target.Add(c);target.Add(d);}
            }
            // Worn band, wrap or crown. Rings create a tailored edge rather
            // than a sphere; the visor is a thin separate curved cloth brim.
            float bottom=top-.092f*size;
            if(HeadwearStyle==CivilianHeadwear.ClothBand)
            {
                Ring(top-.075f*size,rx*.98f,rz*.98f);Ring(top-.043f*size,rx*1.025f,rz*1.025f);
                Ring(top-.018f*size,rx,rz);Join(0,sides,trim);Join(sides,2*sides,fabric);
            }
            else
            {
                Ring(bottom,rx*.92f,rz*.92f);
                Ring(bottom+.025f*size,rx*1.02f,rz*1.02f);
                Ring(top+.005f*size,rx*1.01f,rz*1.01f);
                Ring(top+.033f*size,rx*.84f,rz*.84f);
                Ring(top+(HeadwearStyle==CivilianHeadwear.KnitCap?.062f:.050f)*size,.007f*size,.007f*size);
                Join(0,sides,trim);Join(sides,2*sides,fabric);Join(2*sides,3*sides,fabric);Join(3*sides,4*sides,fabric);
                int crown=vertices.Count;
                vertices.Add(head.InverseTransformPoint(new Vector3(center.x,top+(HeadwearStyle==CivilianHeadwear.KnitCap?.063f:.051f)*size,center.z)));
                uv.Add(new Vector2(.5f,.9f));
                for(int n=0;n<sides;n++){fabric.Add(crown);fabric.Add(4*sides+(n+1)%sides);fabric.Add(4*sides+n);}

                if(HeadwearStyle==CivilianHeadwear.WorkCap)
                {
                    int start=vertices.Count;
                    Ring(bottom-.006f*size,rx*.80f,.077f*size,rz*.85f);
                    Ring(bottom+.006f*size,rx*.80f,.077f*size,rz*.85f);
                    Join(start,start+sides,trim);
                    var c=new Vector3(center.x,bottom+.006f*size,center.z+rz*.85f);
                    int at=vertices.Count;vertices.Add(head.InverseTransformPoint(c));uv.Add(new Vector2(.5f,.5f));
                    for(int n=0;n<sides;n++){trim.Add(at);trim.Add(start+sides+(n+1)%sides);trim.Add(start+sides+n);}
                }
            }
            civilianHeadwearMesh=new Mesh{name="Fitted individual civilian "+HeadwearStyle};
            civilianHeadwearMesh.SetVertices(vertices);civilianHeadwearMesh.SetUVs(0,uv);civilianHeadwearMesh.subMeshCount=2;
            civilianHeadwearMesh.SetTriangles(fabric,0);civilianHeadwearMesh.SetTriangles(trim,1);civilianHeadwearMesh.RecalculateNormals();civilianHeadwearMesh.RecalculateBounds();
            var obj=new GameObject("Civilian headwear / "+HeadwearStyle);civilianHeadwear=obj.transform;civilianHeadwear.SetParent(head,false);
            obj.AddComponent<MeshFilter>().sharedMesh=civilianHeadwearMesh;var draw=obj.AddComponent<MeshRenderer>();
            draw.sharedMaterials=new[]{art.CivilianCloth,art.CivilianCloth};draw.shadowCastingMode=ShadowCastingMode.Off;
            var block=new MaterialPropertyBlock();var color=ColorOfWear(InfectedAppearance.HeadwearTint(id));
            block.SetColor("_BaseColor",color);block.SetFloat("_Smoothness",.05f);draw.SetPropertyBlock(block,0);
            block.SetColor("_BaseColor",Color.Lerp(color,ColorOfWear(0x383d35),.25f));draw.SetPropertyBlock(block,1);
        }
        Mesh civilianEyewearMesh;
        Transform civilianEyewear;
        public CivilianEyewear EyewearStyle {get;private set;}
        void DressCivilianEyes(ArtLibrary art,int id)
        {
            EyewearStyle=InfectedAppearance.Eyewear(Attire,id,kind);
            if(EyewearStyle==CivilianEyewear.None)return;
            // Fit real active skinned eye geometry in the source rest pose.
            var points=new List<Vector3>();var sample=new Mesh();
            foreach(var r in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if(!r.enabled||!r.gameObject.activeInHierarchy||r.name!="Eyes")continue;
                r.BakeMesh(sample);
                foreach(var v in sample.vertices)points.Add(r.transform.TransformPoint(v));
            }
            if(points.Count==0){Object.Destroy(sample);EyewearStyle=CivilianEyewear.None;return;}
            float minX=float.PositiveInfinity,maxX=float.NegativeInfinity;
            foreach(var v in points){minX=Mathf.Min(minX,v.x);maxX=Mathf.Max(maxX,v.x);}
            float mid=(minX+maxX)*.5f;var bounds=new Bounds[2];var ready=new bool[2];
            foreach(var v in points)
            {
                int i=v.x<mid?0:1;
                if(!ready[i]){bounds[i]=new Bounds(v,Vector3.zero);ready[i]=true;}else bounds[i].Encapsulate(v);
            }
            if(!ready[0]||!ready[1]){Object.Destroy(sample);EyewearStyle=CivilianEyewear.None;return;}
            float gap=bounds[1].center.x-bounds[0].center.x;
            if(gap<.035f*size||gap>.13f*size){Object.Destroy(sample);EyewearStyle=CivilianEyewear.None;return;}
            float y=(bounds[0].center.y+bounds[1].center.y)*.5f;
            float front=Mathf.Max(bounds[0].max.z,bounds[1].max.z)+.009f*size;
            // Bridge clears the real facial surface in the eye-height band.
            float bridgeY=y+.005f*size,bridgeZ=front;
            foreach(var r in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if(!r.enabled||!r.gameObject.activeInHierarchy||r.name!="Body")continue;
                r.BakeMesh(sample);
                foreach(var raw in sample.vertices)
                {
                    var v=r.transform.TransformPoint(raw);
                    if(Mathf.Abs(v.x-mid)<gap*.20f&&Mathf.Abs(v.y-bridgeY)<.007f*size)
                        bridgeZ=Mathf.Max(bridgeZ,v.z+.004f*size);
                }
            }
            Object.Destroy(sample);
            var verts=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
            void Segment(Vector3 a,Vector3 b,float thick)
            {
                Vector3 d=b-a;if(d.sqrMagnitude<.00000001f)return;
                Vector3 side=Vector3.Cross(d.normalized,Vector3.forward);
                if(side.sqrMagnitude<.01f)side=Vector3.right;else side.Normalize();
                Vector3 normal=Vector3.Cross(d.normalized,side).normalized;
                side*=thick*.5f;normal*=thick*.5f;
                int start=verts.Count;
                foreach(var p in new[]{a,b})foreach(var v in new[]{p-side-normal,p+side-normal,p+side+normal,p-side+normal})
                {verts.Add(head.InverseTransformPoint(v));uv.Add(Vector2.zero);}
                int[] ix={0,2,1,0,3,2,4,5,6,4,6,7,0,1,5,0,5,4,1,2,6,1,6,5,2,3,7,2,7,6,3,0,4,3,4,7};
                foreach(int i in ix)tris.Add(start+i);
            }
            float width=gap*.43f,height=gap*.29f,thick=.0045f*size;
            for(int i=0;i<2;i++)
            {
                const int sides=12;
                Vector3 At(int n)
                {
                    float angle=n*2*Mathf.PI/sides;
                    float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                    if(EyewearStyle==CivilianEyewear.Rectangular)
                    {c=Mathf.Sign(c)*Mathf.Pow(Mathf.Abs(c),.48f);s=Mathf.Sign(s)*Mathf.Pow(Mathf.Abs(s),.48f);}
                    return new Vector3(bounds[i].center.x+width*c,y+height*s,front);
                }
                for(int n=0;n<sides;n++)
                {
                    if(EyewearStyle==CivilianEyewear.Broken&&i==1&&n is 0 or 1 or 2)continue;
                    Segment(At(n),At(n+1),thick);
                }
                if(EyewearStyle!=CivilianEyewear.Broken||i==0)
                {
                    Vector3 a=At(i==0?6:0);
                    Segment(a,a+new Vector3((i==0?-1:1)*.004f*size,0,-.058f*size),thick);
                }
            }
            var nose=new Vector3(mid,bridgeY,bridgeZ);
            Segment(new Vector3(bounds[0].center.x+width,y,front),nose,thick);
            Segment(nose,new Vector3(bounds[1].center.x-width,y,front),thick);
            civilianEyewearMesh=new Mesh{name="Fitted individual civilian "+EyewearStyle};
            civilianEyewearMesh.SetVertices(verts);civilianEyewearMesh.SetUVs(0,uv);civilianEyewearMesh.SetTriangles(tris,0);
            civilianEyewearMesh.RecalculateNormals();civilianEyewearMesh.RecalculateBounds();
            var obj=new GameObject("Civilian eyewear / "+EyewearStyle);civilianEyewear=obj.transform;civilianEyewear.SetParent(head,false);
            obj.AddComponent<MeshFilter>().sharedMesh=civilianEyewearMesh;
            var draw=obj.AddComponent<MeshRenderer>();draw.sharedMaterial=art.BaseFinish;draw.shadowCastingMode=ShadowCastingMode.Off;
            var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",ColorOfWear(InfectedAppearance.EyewearTint(id)));
            block.SetFloat("_Smoothness",.20f);draw.SetPropertyBlock(block);
        }
        static Color ColorOfWear(int hex)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
    }
}
