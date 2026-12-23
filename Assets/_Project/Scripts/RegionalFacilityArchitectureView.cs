using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        static Mesh FacilityCylinder()
        {
            const int sides=24;
            var vertices=new List<Vector3>();var normals=new List<Vector3>();var uv=new List<Vector2>();var indices=new List<int>();
            void Vertex(Vector3 p,Vector3 n,Vector2 t){vertices.Add(p);normals.Add(n);uv.Add(t);}
            for(int i=0;i<=sides;i++)
            {
                float angle=i*Mathf.PI*2/sides;var n=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                Vertex(n*.5f-Vector3.up*.5f,n,new Vector2(i/(float)sides,0));
                Vertex(n*.5f+Vector3.up*.5f,n,new Vector2(i/(float)sides,1));
                if(i<sides){int a=i*2;indices.AddRange(new[]{a,a+1,a+2,a+1,a+3,a+2});}
            }
            foreach(int side in new[]{-1,1})
            {
                var n=Vector3.up*side;int center=vertices.Count;Vertex(n*.5f,n,new Vector2(.5f,.5f));
                for(int i=0;i<=sides;i++)
                {
                    float angle=i*Mathf.PI*2/sides,x=Mathf.Cos(angle),z=Mathf.Sin(angle);
                    Vertex(new Vector3(x*.5f,side*.5f,z*.5f),n,new Vector2(x*.5f+.5f,z*.5f+.5f));
                    if(i<sides)
                    {
                        int a=center+i+1;
                        if(side>0)indices.AddRange(new[]{center,a+1,a});else indices.AddRange(new[]{center,a,a+1});
                    }
                }
            }
            var mesh=new Mesh{name="Regional service tank 24-sided metric cylinder"};
            mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();
            return mesh;
        }
        // No colliders or changes to the physical parcel. Group with the roof
        // cutaway and dispose with the chunk, not the pooled imported art.
        void DressRegionalFacility(Chunk c)
        {
            var h=c.parcel;
            if(!RegionalFacilityArchitecture.Supports(h))return;
            var root=c.regionalArchitecture=new GameObject("Regional historic functional architecture").transform;
            root.position=new Vector3(h.x,h.Elevation,h.z);
            c.facade.Add(root);
            foreach(var spec in RegionalFacilityArchitecture.Parts(h))
            {
                if(spec.Detail&&(!c.detailed||economy))continue;
                if(spec.Indoor&&!c.detailed)continue;
                GameObject part;
                if(spec.Shape==FacilityPartShape.Cylinder)
                {
                    c.regionalCylinder??=FacilityCylinder();
                    part=new GameObject(spec.Name);part.AddComponent<MeshFilter>().sharedMesh=c.regionalCylinder;part.AddComponent<MeshRenderer>();
                }
                else part=VisualMesh("Cube");
                part.name=spec.Name;
                var t=part.transform;
                if(spec.Indoor)
                {
                    if(!c.regionalIndoor)
                    {
                        c.regionalIndoor=new GameObject("Historic school/retail interior fittings").transform;
                        c.regionalIndoor.position=root.position;
                    }
                    t.SetParent(c.regionalIndoor,false);c.indoor.Add(t);
                }
                else if(spec.GroundPaint)
                {
                    if(!c.regionalGround)
                    {
                        c.regionalGround=new GameObject("Playground painted rear court").transform;
                        c.regionalGround.position=root.position;
                    }
                    t.SetParent(c.regionalGround,false);
                }
                else t.SetParent(root,false);
                var size=new Vector3(spec.W,spec.H,spec.D);
                if(spec.Shape==FacilityPartShape.Beam)
                {
                    var a=new Vector3(spec.X,spec.Y,spec.Z);var b=new Vector3(spec.EndX,spec.EndY,spec.EndZ);
                    t.localPosition=(a+b)*.5f;t.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
                    size=new Vector3(spec.W,Vector3.Distance(a,b),spec.W);
                }
                else t.localPosition=new Vector3(spec.X,spec.GroundPaint?Footing(h.x+spec.X,h.z+spec.Z).y-h.Elevation+spec.Y:spec.Y,spec.Z);
                var filter=part.GetComponent<MeshFilter>();
                // Fit to actual mesh bounds. The authored low-poly unit
                // cylinder is chunk-owned and shared for tank segments.
                if(filter.sharedMesh)
                {
                    var bounds=filter.sharedMesh.bounds.size;
                    t.localScale=new Vector3(size.x/Mathf.Max(.001f,bounds.x),size.y/Mathf.Max(.001f,bounds.y),size.z/Mathf.Max(.001f,bounds.z));
                }
                part.GetComponent<MeshRenderer>().sharedMaterial=Enamel(spec.Tone);
            }
            var text=new GameObject("Historic facility stencil").AddComponent<TextMesh>();
            text.transform.SetParent(root,false);text.transform.localPosition=new Vector3(0,2.59f,-h.d-.132f);
            text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;
            text.fontSize=57;text.fontStyle=FontStyle.Bold;text.text=RegionalFacilityArchitecture.Sign(h);
            text.characterSize=Mathf.Min(.074f,RegionalFacilityArchitecture.SignWidth(h)/Mathf.Max(1,text.text.Length*4.6f));
            text.color=Tint(0xd9cfb1);
        }
    }
}
