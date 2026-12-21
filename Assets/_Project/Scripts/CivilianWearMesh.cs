using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    // Replaces the prior box with an actual thin layered cloth cut. No
    // alteration to imported actors, skinning, collision or equipment.
    static class CivilianWearMesh
    {
        public static Mesh Build(CivilianWear style)
        {
            var v=new List<Vector3>();var uv=new List<Vector2>();
            var tri=new List<int>[] {new(),new()};
            const int columns=9,rows=5;
            bool narrow=style is CivilianWear.DiagonalStrap or CivilianWear.KnitCollar or CivilianWear.ZipGuard;
            float Fold(float u,float b)
            {
                float crest=1-u*u;
                return .16f+crest*.18f+.045f*Mathf.Sin(u*6+b*5+(int)style)+
                    (style==CivilianWear.BreastPocket?.075f*(1-b):0);
            }
            Vector3 P(float u,float b)
            {
                float taper=style==CivilianWear.BreastPocket?Mathf.Lerp(.73f,.99f,b):.95f;
                if(narrow)taper*=.94f+.055f*Mathf.Sin(5*b+(int)style);
                float x=.5f*u*taper+.02f*Mathf.Sin(b*3+(int)style);
                float bottom=style switch {
                    CivilianWear.TornHem=>-.36f-.12f*Mathf.Abs(Mathf.Sin(u*18+1.2f)),
                    CivilianWear.KnitCollar=>-.37f-.10f*Mathf.Abs(Mathf.Sin(u*13)),
                    CivilianWear.ShoulderRepair=>-.44f+.07f*u,
                    _=>-.44f+.035f*Mathf.Sin(5*u+(int)style)
                };
                float top=.44f+.03f*Mathf.Sin(6*u+(int)style);
                return new Vector3(x,Mathf.Lerp(bottom,top,b),Fold(u,b));
            }
            int Add(Vector3 p,Vector2 map){int n=v.Count;v.Add(p);uv.Add(map);return n;}
            void Quad(int a,int b,int c,int d,int sub){tri[sub].AddRange(new[]{a,b,c,a,c,d});}
            for(int y=0;y<rows;y++)for(int x=0;x<columns;x++)
            {
                float f=x/(columns-1f),g=y/(rows-1f);Add(P(2*f-1,g),new Vector2(f,g));
            }
            for(int y=0;y<rows-1;y++)for(int x=0;x<columns-1;x++)
            {int n=y*columns+x;Quad(n,n+1,n+columns+1,n+columns,0);}
            // A thin folded back edge closes the side along the actual worn
            // silhouette. This is no solid badge-sized rectangular block.
            void Edge(int a,int b)
            {
                var p=v[a];var q=v[b];p.z-=.14f;q.z-=.14f;
                int k=Add(p,uv[a]),l=Add(q,uv[b]);
                Quad(b,a,k,l,0);
            }
            for(int x=0;x<columns-1;x++){Edge(x,x+1);Edge((rows-1)*columns+x+1,(rows-1)*columns+x);}
            for(int y=0;y<rows-1;y++){Edge((y+1)*columns,y*columns);Edge(y*columns+columns-1,(y+2)*columns-1);}
            void Thread(Vector3 a,Vector3 b,float width)
            {
                var n=new Vector2(b.y-a.y,a.x-b.x).normalized*width;
                var off=new Vector3(n.x,n.y,0);a.z+=.025f;b.z+=.025f;
                int k=Add(a-off,Vector2.zero);Add(b-off,Vector2.right);Add(b+off,Vector2.one);Add(a+off,Vector2.up);
                // Winding remains visible on the front for every thread angle.
                Quad(k,k+3,k+2,k+1,1);
            }
            int count=style==CivilianWear.ZipGuard?9:7;
            for(int i=0;i<count;i++)
            {
                float f=i/(float)count;
                if(narrow)
                {
                    float x=style==CivilianWear.ZipGuard?-.04f:.73f;
                    Thread(P(x,f+.018f),P(x,f+.086f),.014f);
                    if(style==CivilianWear.ZipGuard)Thread(P(-.31f,f+.038f),P(.25f,f+.038f),.013f);
                }
                else
                {
                    float a=Mathf.Lerp(-.83f,.83f,f),b=a+.15f;
                    float level=style==CivilianWear.BreastPocket?.80f:style==CivilianWear.TornHem?.14f:.24f;
                    Thread(P(a,level),P(b,level+.022f*Mathf.Sin(i*2.7f)),.016f);
                    if(style==CivilianWear.MendedPatch||style==CivilianWear.ShoulderRepair)
                        Thread(P(a,.66f),P(b,.71f),.014f);
                }
            }
            var mesh=new Mesh{name="Woven civilian wear / "+style};
            mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.subMeshCount=2;
            for(int i=0;i<2;i++)mesh.SetTriangles(tri[i],i);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
        }
    }
}
