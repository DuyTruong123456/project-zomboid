using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class ResidentialDrainRig
        {
            public Transform root;
            public Mesh mesh;
            public ResidentialDrainLayout layout;
            public Vector3 outlet,gap;
        }
        // One compact textured mesh for the original eave and its pipe. World
        // lengths generate UVs, then vertices return to the actual roof parent
        // to keep original scaling, floor height, visibility and cutaway.
        sealed class DrainMesh
        {
            readonly Transform roof;
            readonly List<Vector3> points=new();
            readonly List<Vector2> uv=new();
            readonly List<int>[] triangles={new(),new()};
            public DrainMesh(Transform roof){this.roof=roof;}
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outward,int slot)
            {
                if(Vector3.Dot(Vector3.Cross(b-a,c-a),outward)<0)(b,d)=(d,b);
                int n=points.Count;
                points.Add(roof.InverseTransformPoint(a));points.Add(roof.InverseTransformPoint(b));
                points.Add(roof.InverseTransformPoint(c));points.Add(roof.InverseTransformPoint(d));
                float w=Vector3.Distance(a,b)*1.35f,h=Vector3.Distance(a,d)*1.35f;
                uv.Add(Vector2.zero);uv.Add(new Vector2(w,0));uv.Add(new Vector2(w,h));uv.Add(new Vector2(0,h));
                triangles[slot].AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
            }
            public void Beam(Vector3 a,Vector3 b,float width,float depth,int slot=0)
            {
                Vector3 axis=(b-a).normalized;
                if((a-b).sqrMagnitude<.00001f)return;
                Vector3 right=Vector3.Cross(axis,Vector3.up);
                right=right.sqrMagnitude<.0001f?Vector3.right:right.normalized;
                Vector3 up=Vector3.Cross(right,axis).normalized;
                Vector3 r=right*(width*.5f),u=up*(depth*.5f);
                Vector3 a0=a-r-u,a1=a+r-u,a2=a+r+u,a3=a-r+u,b0=b-r-u,b1=b+r-u,b2=b+r+u,b3=b-r+u;
                Face(a0,a1,b1,b0,-up,slot);Face(a1,a2,b2,b1,right,slot);
                Face(a2,a3,b3,b2,up,slot);Face(a3,a0,b0,b3,-right,slot);
                Face(a0,a3,a2,a1,-axis,slot);Face(b0,b1,b2,b3,axis,slot);
            }
            public Mesh Build()
            {
                var mesh=new Mesh{name="Residential gutter and downpipe"};
                mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.subMeshCount=2;
                for(int i=0;i<2;i++)mesh.SetTriangles(triangles[i],i);
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
            }
        }
        static bool RenderBounds(Transform t,out Bounds bounds)
        {
            bounds=default;if(!t)return false;
            var rr=t.GetComponentsInChildren<MeshRenderer>(true);if(rr.Length==0)return false;
            bounds=rr[0].bounds;for(int i=1;i<rr.Length;i++)bounds.Encapsulate(rr[i].bounds);
            return true;
        }
        // A decorated wall's aggregate renderer bounds also include the
        // new address plate, paper and paint decals. The drainage interface
        // is the actual imported wall plane, not the protruding face of
        // these independent non-structural patches. Use the same source
        // geometry both before dressing and in native/scene audits.
        static bool DrainWallSurfaceBounds(Chunk c,int wallIndex,out Bounds bounds)
        {
            bounds=default;
            if(c==null||wallIndex<0||wallIndex>=c.walls.Count||!c.walls[wallIndex])return false;
            bool found=false;
            foreach(var r in c.walls[wallIndex].GetComponentsInChildren<MeshRenderer>(true))
            {
                if(c.decay!=null&&c.decay.roots.Exists(t=>t&&(r.transform==t||r.transform.IsChildOf(t))))continue;
                if(!found){bounds=r.bounds;found=true;}else bounds.Encapsulate(r.bounds);
            }
            return found;
        }
        void DressResidentialDrainage(Chunk c)
        {
            if(!c.detailed||c.roofFinish==null||!ResidentialDrainAppearance.TryLayout(c.parcel,out var layout)||
                !RenderBounds(c.roof,out var roofBounds)||!DrainWallSurfaceBounds(c,layout.Wall,out var wallBounds))return;
            // Verify actual physical imported eave projection before building.
            // An unsupported or differently oriented roof remains unchanged.
            float wallZ=wallBounds.min.z,baseY=c.parcel.Elevation;
            if(roofBounds.min.z>wallZ-.025f||roofBounds.min.y<baseY+2.1f||
                layout.X<roofBounds.min.x+.16f||layout.X>roofBounds.max.x-.16f)return;
            float y=roofBounds.min.y+.045f,z=roofBounds.min.z-.042f;
            float left=roofBounds.min.x+.12f,right=roofBounds.max.x-.12f;
            if(layout.Coverage<1)
            {
                if(layout.Side<0)right=Mathf.Max(layout.X+.20f,Mathf.Lerp(left,right,layout.Coverage));
                else left=Mathf.Min(layout.X-.20f,Mathf.Lerp(right,left,layout.Coverage));
            }
            if(right-left<.85f||layout.X<left+.025f||layout.X>right-.025f)return;
            var builder=new DrainMesh(c.roof);
            Vector3 P(float x,float v,float d)=>new Vector3(x,v,d);
            // A real open U-profile, with low folded rim and darker channel.
            builder.Beam(P(left,y,z),P(right,y,z),.15f,.019f);
            foreach(int side in new[]{-1,1})
                builder.Beam(P(left,y+.040f,z+side*.069f),P(right,y+.040f,z+side*.069f),.018f,.075f);
            int clips=economy?2:4;
            for(int i=0;i<clips;i++)
            {
                float x=Mathf.Lerp(left+.22f,right-.22f,i/(clips-1f));
                builder.Beam(P(x,y-.018f,z+.085f),P(x,y-.018f,z-.077f),.032f,.026f,1);
            }
            // Outlet and short top elbow hug the actual facade plane. Aged
            // roofs may be missing just the very bottom shoe, not an opening.
            // Keep the widest actual bracket clear of the front wall while
            // still hugging the facade. Broad family roofs otherwise allow
            // the transformed mesh bound to intrude slightly into the plaster.
            float pipeZ=wallZ-.062f,xp=layout.X;
            var top=P(xp,y-.015f,z);
            var elbow=P(xp,y-.26f,z);
            var inlet=P(xp,y-.50f,pipeZ);
            var foot=P(xp,baseY+(layout.MissingShoe?.74f:.32f),pipeZ);
            builder.Beam(top,elbow,.11f,.11f);builder.Beam(elbow,inlet,.09f,.09f);
            builder.Beam(inlet,foot,.082f,.082f);
            if(!layout.MissingShoe)builder.Beam(foot,P(xp,baseY+.24f,pipeZ-.135f),.087f,.087f);
            for(int i=0;i<(economy?1:2);i++)
            {
                float height=Mathf.Lerp(inlet.y,foot.y,(i+1f)/(economy?2:3));
                builder.Beam(P(xp,height-.034f,pipeZ),P(xp,height+.034f,pipeZ),.108f,.108f,1);
            }
            var go=new GameObject("Weathered residential eave drainage");var root=go.transform;root.SetParent(c.roof,false);
            var mesh=builder.Build();go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterials=new[]{art.ResidentialRoofFinish(ResidentialRoofAppearance.Key(c.parcel),true),DecayFinish(0x63594d)};
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;
            c.roofDrain=new ResidentialDrainRig{root=root,mesh=mesh,layout=layout,
                outlet=layout.MissingShoe?foot:P(xp,baseY+.24f,pipeZ-.135f),
                gap=P(layout.Side<0?right:left,y,z)};
        }
        void ReleaseResidentialDrainage(Chunk c)
        {
            var rig=c.roofDrain;if(rig==null)return;
            HideGutterRunoff(rig);
            // Detach the disabled child before the roof can be rented again
            // in this frame; delayed Unity destruction cannot leak dressing.
            if(rig.root)
            {
                rig.root.gameObject.SetActive(false);rig.root.SetParent(null,true);Destroy(rig.root.gameObject);
            }
            if(rig.mesh)Destroy(rig.mesh);
            c.roofDrain=null;
        }
    }
}
