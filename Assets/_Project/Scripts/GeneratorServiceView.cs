using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class GeneratorServiceRig
        {
            public Transform root;
            public Renderer indicator,exhaust;
            public Mesh mesh;
            public Vector3 origin;
            public Vector3[] vertices;
            public Color[] colors;
            public int seed,count;
            public GeneratorServiceLook state=(GeneratorServiceLook)(-1);
        }
        readonly GeneratorServiceRig[] yardGeneratorDetails=new GeneratorServiceRig[90];

        // Render-only fittings mount on the actual visible machine's measured
        // local bounds. No colliders, inventory, extra point lights or actual smoke.
        GeneratorServiceRig BuildGeneratorService(Transform parent,Transform measured,int seed)
        {
            if(!parent||!measured)return null;
            var renderers=measured.GetComponentsInChildren<Renderer>(true);
            var bounds=new Bounds();bool found=false;
            foreach(var renderer in renderers)
            {
                if(!(renderer is MeshRenderer||renderer is SkinnedMeshRenderer))continue;
                var b=renderer.localBounds;
                for(int i=0;i<8;i++)
                {
                    var p=new Vector3((i&1)==0?b.min.x:b.max.x,(i&2)==0?b.min.y:b.max.y,(i&4)==0?b.min.z:b.max.z);
                    p=parent.InverseTransformPoint(renderer.transform.TransformPoint(p));
                    if(!found){bounds=new Bounds(p,Vector3.zero);found=true;}else bounds.Encapsulate(p);
                }
            }
            if(!found||bounds.size.x<.05f||bounds.size.y<.05f||bounds.size.z<.05f)return null;
            var root=new GameObject("Generator service detail").transform;root.SetParent(parent,false);
            var size=bounds.size;var center=bounds.center;
            var rig=new GeneratorServiceRig{root=root,seed=seed,count=GeneratorServiceAppearance.WispCount(economy)};
            Transform Part(string title,Vector3 pos,Vector3 dimensions,Material material)
            {
                var obj=VisualMesh("Cube");obj.name=title;var t=obj.transform;
                t.SetParent(root,false);t.localPosition=pos;t.localScale=dimensions;
                var r=obj.GetComponent<Renderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;
                return t;
            }
            float w=Mathf.Min(.24f,size.x*.22f),d=Mathf.Min(.17f,size.z*.23f);
            var panel=new Vector3(center.x+size.x*.21f,bounds.max.y+.023f,center.z-size.z*.16f);
            Part("Generator / weathered meter housing",panel,new Vector3(w,.045f,d),DecayFinish(0x343b37));
            rig.indicator=Part("Generator / service indicator",panel+Vector3.up*.030f,new Vector3(w*.69f,.018f,d*.63f),Enamel(0x3b413a)).GetComponent<Renderer>();
            var vent=new Vector3(center.x-size.x*.28f,bounds.max.y+.025f,center.z+size.z*.19f);
            Part("Generator / soot dark vent",vent,new Vector3(Mathf.Min(.13f,size.x*.16f),.05f,Mathf.Min(.14f,size.z*.18f)),DecayFinish(0x35332e));
            rig.origin=vent+Vector3.up*.026f;
            var plume=new GameObject("Generator / exhaust wisps");plume.transform.SetParent(root,false);
            rig.mesh=new Mesh{name="Generator exhaust batch"};rig.mesh.MarkDynamic();
            rig.vertices=new Vector3[rig.count*4];rig.colors=new Color[rig.count*4];
            var uv=new Vector2[rig.count*4];var indices=new int[rig.count*6];
            for(int i=0;i<rig.count;i++)
            {
                int n=i*4,k=i*6;
                uv[n]=Vector2.zero;uv[n+1]=Vector2.right;uv[n+2]=Vector2.one;uv[n+3]=Vector2.up;
                indices[k]=n;indices[k+1]=indices[k+4]=n+1;indices[k+2]=indices[k+3]=n+3;indices[k+5]=n+2;
            }
            rig.mesh.vertices=rig.vertices;rig.mesh.uv=uv;rig.mesh.triangles=indices;
            plume.AddComponent<MeshFilter>().sharedMesh=rig.mesh;
            if(!embers)embers=new Material(Resources.Load<Shader>("Art/Embers"));
            rig.exhaust=plume.AddComponent<MeshRenderer>();rig.exhaust.sharedMaterial=embers;
            rig.exhaust.shadowCastingMode=ShadowCastingMode.Off;rig.exhaust.receiveShadows=false;rig.exhaust.enabled=false;
            return rig;
        }
        void UpdateGeneratorService(GeneratorServiceRig rig,GeneratorServiceLook state,bool visible)
        {
            if(rig==null||!rig.root)return;
            bool show=visible&&state!=GeneratorServiceLook.Absent;
            if(rig.root.gameObject.activeSelf!=show)rig.root.gameObject.SetActive(show);
            bool running=show&&GeneratorServiceAppearance.Running(state);
            rig.exhaust.enabled=running;
            if(!show)return;
            if(rig.state!=state)
            {
                rig.state=state;
                rig.indicator.sharedMaterial=state switch
                {
                    GeneratorServiceLook.Running=>Enamel(0x87a96a,true),
                    GeneratorServiceLook.LowFuel=>Enamel(0xb88c4b,true),
                    GeneratorServiceLook.Broken=>Enamel(0x60453d),
                    _=>Enamel(0x3b413a)
                };
            }
            if(!running)return;
            for(int i=0;i<rig.count;i++)
            {
                var s=GeneratorServiceAppearance.Wisp(rig.seed,i,rig.count,clock,prefs.quietCamera);
                Vector3 p=rig.origin+new Vector3(s.X,s.Y,s.Z);
                Vector3 side=rig.root.InverseTransformVector(view.transform.right*s.Radius);
                Vector3 up=rig.root.InverseTransformVector(view.transform.up*s.Radius*1.18f);
                int k=i*4;
                rig.vertices[k]=p-side-up;rig.vertices[k+1]=p+side-up;
                rig.vertices[k+2]=p+side+up;rig.vertices[k+3]=p-side+up;
                rig.colors[k]=rig.colors[k+1]=rig.colors[k+2]=rig.colors[k+3]=new Color(.23f,.22f,.20f,s.Opacity);
            }
            rig.mesh.vertices=rig.vertices;rig.mesh.colors=rig.colors;rig.mesh.RecalculateBounds();
        }
        static void ReleaseGeneratorService(GeneratorServiceRig rig)
        {
            if(rig==null)return;
            if(rig.root){rig.root.gameObject.SetActive(false);rig.root.SetParent(null,true);Destroy(rig.root.gameObject);}
            if(rig.mesh)Destroy(rig.mesh);
        }
        void FreeGeneratorServices()
        {
            foreach(var c in chunks.Values)
                foreach(var p in c.props){ReleaseGeneratorService(p.generatorService);p.generatorService=null;}
            for(int i=0;i<yardGeneratorDetails.Length;i++)
            {ReleaseGeneratorService(yardGeneratorDetails[i]);yardGeneratorDetails[i]=null;}
        }
    }
}
