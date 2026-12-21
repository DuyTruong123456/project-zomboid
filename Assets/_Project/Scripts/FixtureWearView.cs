using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        struct WearTint
        {
            public Renderer renderer;public int index;public Color original;
            public float smoothness;public bool smooth;
        }
        sealed class FixtureMark
        {
            public Transform root;public Mesh mesh;public Renderer renderer;public Color original;
        }
        sealed class FixtureWearRig
        {
            public FixtureWearProfile profile;
            public WearTint[] body,moving,content;
            public FixtureMark exterior,empty;
            public FixtureWearState state=(FixtureWearState)(-1);
            public int tier=-2;
        }
        static readonly int BaseColorId=Shader.PropertyToID("_BaseColor"),SmoothnessId=Shader.PropertyToID("_Smoothness");
        MaterialPropertyBlock fixtureWearBlock; // allocate only on main-thread chunk creation

        WearTint[] CaptureWear(Transform target,Color? tint=null)
        {
            if(!target)return null;
            var bindings=new List<WearTint>();
            foreach(var renderer in target.GetComponentsInChildren<Renderer>(true))
            {
                if(!renderer)continue;
                // Never trample another system's property block, e.g. special
                // security/scene UI or a pooled model that has its own override.
                fixtureWearBlock.Clear();renderer.GetPropertyBlock(fixtureWearBlock);
                if(!fixtureWearBlock.isEmpty)continue;
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    var m=materials[i];
                    if(!m||!m.HasProperty(BaseColorId))continue;
                    fixtureWearBlock.Clear();renderer.GetPropertyBlock(fixtureWearBlock,i);
                    if(!fixtureWearBlock.isEmpty)continue;
                    bool smooth=m.HasProperty(SmoothnessId);
                    bindings.Add(new WearTint{renderer=renderer,index=i,original=m.GetColor(BaseColorId)*(tint??Color.white),smooth=smooth,
                        smoothness=smooth?m.GetFloat(SmoothnessId):0});
                }
            }
            return bindings.ToArray();
        }
        void PaintWear(WearTint[] targets,float shade,float warmth,float roughness)
        {
            if(targets==null)return;
            foreach(var t in targets)
            {
                if(!t.renderer)continue;
                fixtureWearBlock.Clear();
                Color c=t.original;c.r*=shade*(1+warmth);c.g*=shade;c.b*=shade*(1-warmth);
                fixtureWearBlock.SetColor(BaseColorId,c);
                if(t.smooth)fixtureWearBlock.SetFloat(SmoothnessId,t.smoothness*roughness);
                t.renderer.SetPropertyBlock(fixtureWearBlock,t.index);
            }
        }
        static void ClearWear(WearTint[] targets)
        {
            if(targets==null)return;
            foreach(var t in targets)if(t.renderer)t.renderer.SetPropertyBlock(null,t.index);
        }

        // Choose the largest flat-looking visual panel, not the gameplay collision
        // footprint. Do not add exterior scratches to a curved cloth/porcelain mesh.
        static bool WearSurface(Transform target,bool top,out Bounds face)
        {
            face=default;float best=0;
            if(!target)return false;
            foreach(var renderer in target.GetComponentsInChildren<MeshRenderer>(true))
            {
                var local=renderer.localBounds;
                var a=local.min;var b=local.max;
                Vector3 Point(float x,float y,float z)=>target.InverseTransformPoint(renderer.transform.TransformPoint(new Vector3(x,y,z)));
                var candidate=new Bounds(Point(a.x,a.y,a.z),Vector3.zero);
                for(int i=0;i<8;i++)candidate.Encapsulate(Point((i&1)!=0?b.x:a.x,(i&2)!=0?b.y:a.y,(i&4)!=0?b.z:a.z));
                var size=candidate.size;
                float side=top?size.z:size.y,area=size.x*side;
                if(size.x<.19f||side<.16f||area<=best)continue;
                if(!top && size.z>Mathf.Min(size.x,side)*.34f+.065f)continue;
                // Flat top furniture/crates are selected on a broad renderer.
                best=area;face=candidate;
            }
            return best>0;
        }
        FixtureMark MakeFixtureMark(Prop p,Transform target,Bounds face,bool top,bool interior,int tint)
        {
            var pts=new List<Vector3>(96);var triangles=new List<int>(144);
            var b=face.min;var s=face.size;
            float span=top?s.z:s.y;
            float z=interior?b.z-.0028f:face.max.z+.0028f;
            float y=face.max.y+.0028f;
            // Parametric points all within visual panel edge, no hovering scraps
            // or extra items. A rear door mark is only exposed when actually opened.
            Vector3 Point(float a,float v)=> top?new Vector3(b.x+a*s.x,y,b.z+v*span):new Vector3(b.x+a*s.x,b.y+v*span,z);
            void Quad(float x,float y0,float w,float h,float slant=0)
            {
                var a=Point(x,y0);var b0=Point(x+w,y0);var c=Point(x+w+slant,y0+h);var d=Point(x+slant,y0+h);
                int n=pts.Count;pts.Add(a);pts.Add(b0);pts.Add(c);pts.Add(d);pts.Add(a);pts.Add(b0);pts.Add(c);pts.Add(d);
                triangles.AddRange(new[]{n,n+1,n+2,n,n+2,n+3,n+6,n+5,n+4,n+7,n+6,n+4});
            }
            int key=p.o.id;
            float seed(int n)=>FixtureWearPlanner.Sample(key,200+n);
            if(interior)
            {
                // Bare rubbed shelf/inside door with three pale scuff lines. It
                // deliberately resembles no collectable or quest item.
                Quad(.25f,.34f,.38f,.075f,.045f);
                Quad(.31f,.46f,.28f,.026f,-.025f);
                Quad(.38f,.51f,.19f,.018f,.042f);
            }
            else
            {
                // Chipped paint around handle and edges; tabletop water/scuff
                // streaks and crate rub marks follow distinct deterministic seeds.
                int count=economy?3:6;
                for(int i=0;i<count;i++)
                {
                    float x=.13f+seed(i*4)*.57f,y0=.13f+seed(i*4+1)*.64f;
                    float width=.035f+seed(i*4+2)*.095f;
                    float height=.010f+seed(i*4+3)*.016f;
                    Quad(x,y0,width,height,(seed(50+i)-.5f)*.060f);
                }
                if(p.wear.profile.family==FixtureWearFamily.Enamel)
                {
                    // A modest drip stain at the low panel edge rather than a
                    // fake cracked glass/siege effect or colored status marker.
                    Quad(.17f,.13f,.024f,.13f,.017f);Quad(.23f,.13f,.018f,.085f,-.011f);
                }
                else if(top)
                {
                    // A worn corner seam and short rubbed parallel scratch.
                    Quad(.20f,.22f,.32f,.014f,.025f);Quad(.24f,.26f,.21f,.012f,-.02f);
                }
            }
            var mesh=new Mesh{name="Fixture weathering detail"};mesh.SetVertices(pts);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            var node=new GameObject(interior?"Fixture wear / known empty rub":"Fixture wear / surface scratches");
            var root=node.transform;root.SetParent(target,false);
            node.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=node.AddComponent<MeshRenderer>();renderer.sharedMaterial=DecayFinish(tint);
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;
            // Existing visibility comes entirely from the attached animated
            // parent. No collider, fitting, labels, lights or physics.
            if(interior)node.SetActive(false);
            return new FixtureMark{root=root,renderer=renderer,mesh=mesh,original=Tint(tint)};
        }
        void DressFixtureWear(Chunk c)
        {
            if(!c.detailed)return;
            fixtureWearBlock??=new MaterialPropertyBlock();
            var chosen=FixtureWearPlanner.Decals(c.parcel,economy);
            foreach(var p in c.props)
            {
                if(!FixtureWearPlanner.Supports(p.o))continue;
                Color compoundTint=Tint(MilitaryCompoundAppearance.FixtureColor(p.o));
                var rig=p.wear=new FixtureWearRig{profile=FixtureWearPlanner.Profile(p.o),
                    body=CaptureWear(p.model,compoundTint),moving=CaptureWear(p.moving,compoundTint)};
                if(!chosen.Contains(p.o.id))continue;
                bool top=!p.moving;
                Transform target=top?p.model:p.moving;
                if(!WearSurface(target,top,out var face))continue;
                rig.exterior=MakeFixtureMark(p,target,face,top,false,rig.profile.markTint);
                // An open cabinet's reverse surface can show actual empty
                // abrasion only if the resident knows the container was emptied.
                // Never use the reverse on a tabletop or solid drawer volume.
                if(!top && p.o.Container && p.o.kind is Fixture.Fridge or Fixture.Freezer or Fixture.Cupboard or Fixture.Medicine or Fixture.Wardrobe)
                    rig.empty=MakeFixtureMark(p,target,face,false,true,0xc2b59a);
            }
        }
        void CaptureWearContent(Prop p)
        {
            if(p.wear==null || !p.content)return;
            p.wear.content=CaptureWear(p.content);p.wear.tier=-2;
        }
        static void ClearWearContent(Prop p)
        {
            if(p.wear==null)return;
            ClearWear(p.wear.content);p.wear.content=null;p.wear.tier=-2;
        }
        void AnimateFixtureWear(Prop p)
        {
            var rig=p.wear;if(rig==null)return;
            var state=FixtureWearPlanner.VisibleState(p.o);
            if(rig.state!=state)
            {
                rig.state=state;float shade=rig.profile.shade*FixtureWearPlanner.StateShade(state);
                PaintWear(rig.body,shade,rig.profile.warmth,rig.profile.roughness);
                PaintWear(rig.moving,shade,rig.profile.warmth,rig.profile.roughness);
                if(rig.exterior!=null&&rig.exterior.renderer)
                {
                    fixtureWearBlock.Clear();
                    var color=rig.exterior.original*(state==FixtureWearState.Broken?.75f:state==FixtureWearState.EmptyOpen?.88f:1f);color.a=rig.exterior.original.a;
                    fixtureWearBlock.SetColor(BaseColorId,color);
                    rig.exterior.renderer.SetPropertyBlock(fixtureWearBlock);
                }
            }
            if(rig.empty!=null&&rig.empty.root)
            {
                bool exposed=state==FixtureWearState.EmptyOpen&&p.progress>.72f;
                if(rig.empty.root.gameObject.activeSelf!=exposed)rig.empty.root.gameObject.SetActive(exposed);
            }
            int tier=FixtureWearPlanner.ContentWearTier(p.o);
            if(rig.tier!=tier)
            {
                rig.tier=tier;
                if(rig.content!=null)PaintWear(rig.content,FixtureWearPlanner.ContentShade(tier),0,tier>0?.80f:1f);
            }
        }
        static void ReleaseFixtureMark(FixtureMark mark)
        {
            if(mark==null)return;
            if(mark.root){mark.root.gameObject.SetActive(false);mark.root.SetParent(null,true);Destroy(mark.root.gameObject);}
            if(mark.mesh)Destroy(mark.mesh);
        }
        static void ReleaseFixtureWear(Prop p)
        {
            var rig=p.wear;if(rig==null)return;
            ClearWear(rig.body);ClearWear(rig.moving);ClearWearContent(p);
            ReleaseFixtureMark(rig.exterior);ReleaseFixtureMark(rig.empty);p.wear=null;
        }
        void FreeFixtureWear()
        {
            foreach(var c in chunks.Values)foreach(var p in c.props)ReleaseFixtureWear(p);
        }
    }
}
