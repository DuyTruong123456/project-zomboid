using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Ceiling rail with short bunched, fully-retracted cloth at the
        // head of a real bed. Never hangs across aisle or changes sight rules.
        // A single two-slot textured mesh follows existing interior reveal
        // and decay lifetime, without a light, collider, fixture, or loot.
        sealed class CubicleMesh
        {
            readonly List<Vector3> points=new();
            readonly List<Vector2> uv=new();
            readonly List<int>[] tris={new(),new()};
            public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int slot,float u=1,float v=1,bool both=false)
            {
                int n=points.Count;points.Add(a);points.Add(b);points.Add(c);points.Add(d);
                uv.Add(Vector2.zero);uv.Add(new Vector2(u,0));uv.Add(new Vector2(u,v));uv.Add(new Vector2(0,v));
                tris[slot].AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                if(both)
                {
                    n=points.Count;points.Add(a);points.Add(d);points.Add(c);points.Add(b);
                    uv.Add(Vector2.zero);uv.Add(new Vector2(0,v));uv.Add(new Vector2(u,v));uv.Add(new Vector2(u,0));
                    tris[slot].AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                }
            }
            public void Box(Vector3 q,Vector3 size)
            {
                var r=size*.5f;
                Vector3 P(int a,int b,int c)=>q+new Vector3(a*r.x,b*r.y,c*r.z);
                void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d)=>Face(a,d,c,b,0);
                Panel(P(-1,-1,-1),P(-1,-1,1),P(1,-1,1),P(1,-1,-1));
                Panel(P(-1,1,-1),P(1,1,-1),P(1,1,1),P(-1,1,1));
                Panel(P(-1,-1,-1),P(1,-1,-1),P(1,1,-1),P(-1,1,-1));
                Panel(P(1,-1,1),P(-1,-1,1),P(-1,1,1),P(1,1,1));
                Panel(P(-1,-1,1),P(-1,-1,-1),P(-1,1,-1),P(-1,1,1));
                Panel(P(1,-1,-1),P(1,-1,1),P(1,1,1),P(1,1,-1));
            }
            public Mesh Build()
            {
                var m=new Mesh{name="Mercy retracted cubicle tracks and cloth"};
                m.SetVertices(points);m.SetUVs(0,uv);m.subMeshCount=2;
                for(int i=0;i<2;i++)m.SetTriangles(tris[i],i);
                m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;
            }
        }
        void DressHospitalCubicles(Chunk c)
        {
            if(!c.detailed||c.decay==null)return;
            foreach(var plan in HospitalCubicleAppearance.Layout(c.parcel,economy))
            {
                var b=new CubicleMesh();int seed=plan.Bed;
                float Rand(int n)=>FixtureWearPlanner.Sample(seed,1540+n);
                // Two low profiles of the track, entirely within bed perimeter
                // and above head height, with fasteners/anchors rather than
                // an unrealistic solid panel overhead.
                b.Box(new Vector3(0,2.42f,.365f),new Vector3(1.72f,.065f,.074f));
                b.Box(new Vector3(.83f,2.42f,.03f),new Vector3(.072f,.065f,.65f));
                foreach(float x in new[]{-.78f,.78f})
                    b.Box(new Vector3(x,2.455f,.365f),new Vector3(.106f,.044f,.106f));
                int folds=economy?5:9;
                const float start=-.88f,end=-.29f;
                for(int i=0;i<folds;i++)
                {
                    float x=Mathf.Lerp(start,end,(float)i/folds),next=Mathf.Lerp(start,end,(i+1f)/folds);
                    float z=.346f+(i%2==0?.046f:-.046f),nz=.346f+(i%2==0?-.046f:.046f);
                    float low=1.22f+(Rand(i)-.5f)*.16f,lowNext=1.22f+(Rand(i+1)-.5f)*.16f;
                    // Restrained torn hem on a static fold; leave all cloth
                    // parked over the original mattress, never in the aisle.
                    var a=new Vector3(x,2.34f,z);var q=new Vector3(next,2.34f,nz);
                    var r=new Vector3(next,lowNext,nz-.009f);var d=new Vector3(x,low,z-.009f);
                    b.Face(a,q,r,d,1,.34f,1.18f,true);
                    if(i%2==0)b.Box(new Vector3(x,2.372f,.365f),new Vector3(.027f,.069f,.038f));
                }
                var root=DecayNode(c,"Ward cubicle • "+plan.Bed,new Vector3(plan.X,c.parcel.Elevation,plan.Z));
                var mesh=b.Build();c.decay.meshes.Add(mesh);
                root.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=root.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterials=new[]{art.HospitalCubicleFinish(false),art.HospitalCubicleFinish(true)};
                renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;
                c.indoor.Add(root);
            }
        }
    }
}
