using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly Dictionary<(Mesh,string),Mesh> junctionClipped=new();
        readonly List<Transform> junctions=new();
        Mesh junctionAsphalt;
        readonly struct StreetVertex
        {
            public readonly Vector3 position,normal;
            public readonly Vector4 tangent;
            public readonly Vector2 uv,uv2;
            public readonly Color color;
            public readonly float along;
            public StreetVertex(Vector3 p,Vector3 n,Vector4 t,Vector2 uv,Vector2 uv2,Color color,float z)
            {position=p;normal=n;tangent=t;this.uv=uv;this.uv2=uv2;this.color=color;along=z;}
            public static StreetVertex At(StreetVertex a,StreetVertex b,float z)
            {
                float t=(z-a.along)/(b.along-a.along);
                return new StreetVertex(Vector3.LerpUnclamped(a.position,b.position,t),
                    Vector3.LerpUnclamped(a.normal,b.normal,t).normalized,Vector4.LerpUnclamped(a.tangent,b.tangent,t),
                    Vector2.LerpUnclamped(a.uv,b.uv,t),Vector2.LerpUnclamped(a.uv2,b.uv2,t),
                    Color.LerpUnclamped(a.color,b.color,t),z);
            }
        }
        // Sutherland-Hodgman clip in root-longitudinal space. Retain original
        // source triangle winding, UVs, normals/tangents and submesh slots.
        static Mesh ClipStreetMesh(Mesh source,Matrix4x4 relative,(float min,float max)[] keep,Material[] slots)
        {
            var pos=source.vertices;var normals=source.normals;var tangents=source.tangents;
            var uv=source.uv;var uv2=source.uv2;var colors=source.colors;
            var sourceVertices=new StreetVertex[pos.Length];
            for(int i=0;i<pos.Length;i++)sourceVertices[i]=new StreetVertex(pos[i],
                normals.Length==pos.Length?normals[i]:Vector3.up,tangents.Length==pos.Length?tangents[i]:new Vector4(1,0,0,1),
                uv.Length==pos.Length?uv[i]:Vector2.zero,uv2.Length==pos.Length?uv2[i]:Vector2.zero,
                colors.Length==pos.Length?colors[i]:Color.white,relative.MultiplyPoint3x4(pos[i]).z);
            var p=new List<Vector3>();var n=new List<Vector3>();var t=new List<Vector4>();
            var u=new List<Vector2>();var u2=new List<Vector2>();var c=new List<Color>();
            var tris=new List<int>[source.subMeshCount];
            var a=new List<StreetVertex>(6);var b=new List<StreetVertex>(6);
            void Clip(List<StreetVertex> input,List<StreetVertex> output,float edge,bool above)
            {
                output.Clear();if(input.Count==0)return;
                var last=input[input.Count-1];bool inside=above?last.along>=edge:last.along<=edge;
                foreach(var next in input)
                {
                    bool accept=above?next.along>=edge:next.along<=edge;
                    if(accept!=inside)output.Add(StreetVertex.At(last,next,edge));
                    if(accept)output.Add(next);
                    last=next;inside=accept;
                }
            }
            void Emit(StreetVertex q)
            {p.Add(q.position);n.Add(q.normal);t.Add(q.tangent);u.Add(q.uv);u2.Add(q.uv2);c.Add(q.color);}
            for(int slot=0;slot<source.subMeshCount;slot++)
            {
                var target=tris[slot]=new List<int>();var src=source.GetTriangles(slot);
                // The original grate assembly is a single located drain.
                // If the crossing slices its footprint, omit that entire
                // assembly rather than showing rusty half-grates at corners.
                if(slot<slots.Length&&slots[slot]&&(slots[slot].name=="Trim"||slots[slot].name=="rusty_painted_metal")&&
                    !System.Array.Exists(keep,k=>k.min<=1.50f&&k.max>=2.50f))continue;
                for(int i=0;i<src.Length;i+=3)foreach(var span in keep)
                {
                    a.Clear();a.Add(sourceVertices[src[i]]);a.Add(sourceVertices[src[i+1]]);a.Add(sourceVertices[src[i+2]]);
                    Clip(a,b,span.min,true);Clip(b,a,span.max,false);
                    if(a.Count<3)continue;
                    for(int j=1;j<a.Count-1;j++)
                    {
                        if(Vector3.Cross(a[j].position-a[0].position,a[j+1].position-a[0].position).sqrMagnitude<1e-14f)continue;
                        int v=p.Count;Emit(a[0]);Emit(a[j]);Emit(a[j+1]);target.Add(v);target.Add(v+1);target.Add(v+2);
                    }
                }
            }
            var mesh=new Mesh{name="Street original geometry • clipped junction arms"};mesh.indexFormat=p.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16;
            mesh.SetVertices(p);mesh.SetNormals(n);mesh.SetTangents(t);mesh.SetUVs(0,u);
            if(uv2.Length==pos.Length)mesh.SetUVs(1,u2);
            if(colors.Length==pos.Length)mesh.SetColors(c);
            mesh.subMeshCount=source.subMeshCount;for(int slot=0;slot<tris.Length;slot++)mesh.SetTriangles(tris[slot],slot,false);
            mesh.RecalculateBounds();
            // Static clipped meshes need no CPU arrays in the shipped player.
            // Keep Editor arrays for exact native mesh geometry regression.
            if(!Application.isEditor)mesh.UploadMeshData(true);
            return mesh;
        }
        void ClipStreetJunctionArm(Transform tile,bool vertical,int along)
        {
            if(!RegionalRoadIntersection.Modified(vertical,along))return;
            var keep=RegionalRoadIntersection.Keep(vertical,along);
            string key=string.Join(";",System.Linq.Enumerable.Select(keep,k=>k.min.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+":"+k.max.ToString("R",System.Globalization.CultureInfo.InvariantCulture)));
            foreach(var filter in tile.GetComponentsInChildren<MeshFilter>(true))
            {
                var source=filter.sharedMesh;
                if(!source)continue;
                // Imported Street is the only source made CPU-readable.
                if(!source.isReadable)throw new System.InvalidOperationException("Street FBX requires Read/Write for real junction clipping");
                if(!junctionClipped.TryGetValue((source,key),out var mesh))
                {mesh=ClipStreetMesh(source,tile.worldToLocalMatrix*filter.transform.localToWorldMatrix,keep,filter.GetComponent<MeshRenderer>().sharedMaterials);junctionClipped.Add((source,key),mesh);}
                filter.sharedMesh=mesh;
            }
        }
        void BuildStreetIntersections()
        {
            // At the four open ends the asphalt source tops differ by 13mm
            // between horizontal/vertical tiles; match opposite side heights
            // with a compact 3x3 central mesh. UV scale matches source asphalt.
            const float half=RegionalRoadIntersection.Half,overlap=.011f;
            float h=half+overlap;var v=new Vector3[9];var uv=new Vector2[9];
            for(int z=0;z<3;z++)for(int x=0;x<3;x++)
            {
                float px=(x-1)*h,pz=(z-1)*h;
                float y=x!=1&&z==1?.006f:z!=1&&x==1?-.007f:-.0005f;
                v[z*3+x]=new Vector3(px,y,pz);uv[z*3+x]=new Vector2(px/4.8f,pz/4.8f);
            }
            var tri=new List<int>(24);
            for(int z=0;z<2;z++)for(int x=0;x<2;x++){int a=z*3+x;tri.AddRange(new[]{a,a+3,a+1,a+1,a+3,a+4});}
            junctionAsphalt=new Mesh{name="Continuous asphalt junction • original 5m carriageway"};
            junctionAsphalt.vertices=v;junctionAsphalt.uv=uv;junctionAsphalt.triangles=tri.ToArray();
            junctionAsphalt.RecalculateNormals();junctionAsphalt.RecalculateTangents();junctionAsphalt.RecalculateBounds();
            foreach(int x in County.RoadsX)foreach(int z in County.RoadsZ)
            {
                var root=new GameObject("Continuous street intersection").transform;
                root.SetParent(terrainRoot,false);root.position=new Vector3(x,0,z);
                root.gameObject.AddComponent<MeshFilter>().sharedMesh=junctionAsphalt;
                root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=art.RegionalIntersectionFinish(RegionalRoadAppearance.At(true,x,Mathf.RoundToInt(z/9f)).Variant);
                junctions.Add(root);
            }
        }
        void FreeStreetIntersections()
        {
            foreach(var mesh in junctionClipped.Values)if(mesh)Destroy(mesh);
            junctionClipped.Clear();if(junctionAsphalt)Destroy(junctionAsphalt);junctionAsphalt=null;junctions.Clear();
        }
    }
}
