using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    // Tiny baked meshes replace hard primitive solids, preserving their exact
    // authored attachment transforms and envelope. Two submeshes: original
    // textured fabric/leather surface, and stitched seam or weathered inlay.
    static class OriginAccessoryMesh
    {
        sealed class Builder
        {
            readonly List<Vector3> vertices=new();
            readonly List<Vector2> uv=new();
            readonly List<int>[] tris={new(),new()};
            public int Add(Vector3 p,Vector2 map){int i=vertices.Count;vertices.Add(p);uv.Add(map);return i;}
            public void Tri(int a,int b,int c,int sub=0){tris[sub].Add(a);tris[sub].Add(b);tris[sub].Add(c);}
            public void Quad(int a,int b,int c,int d,int sub=0){Tri(a,b,c,sub);Tri(a,c,d,sub);}
            public void Flat(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int sub=1)
            {
                int i=Add(a,new Vector2(0,0));Add(b,new Vector2(1,0));Add(c,new Vector2(1,1));Add(d,new Vector2(0,1));
                Quad(i,i+1,i+2,i+3,sub);
            }
            public Mesh Finish(string name)
            {
                var mesh=new Mesh{name="Origin crafted "+name};
                mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.subMeshCount=2;
                for(int i=0;i<2;i++)mesh.SetTriangles(tris[i],i);
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                return mesh;
            }
        }
        static Vector2 Round(int index,float radius)
        {
            int k=index%16,corner=k/4,step=k%4;
            float a=(corner*90+step*30)*Mathf.Deg2Rad;
            float x=(corner==0||corner==3?1:-1)*(.5f-radius);
            float y=(corner<=1?1:-1)*(.5f-radius);
            return new Vector2(x+radius*Mathf.Cos(a),y+radius*Mathf.Sin(a));
        }
        static Mesh Pad(OriginAccessoryStyle style)
        {
            var b=new Builder();float r=OriginAccessoryAppearance.Corner(style);
            bool pouch=style==OriginAccessoryStyle.PaddedPouch;
            bool badge=style==OriginAccessoryStyle.WeatheredBadge;
            bool hardware=style==OriginAccessoryStyle.Hardware;
            // Soft front panel and shallow bevels. Pockets keep a fuller middle
            // while webbing/flaps remain thin and follow the original clothing.
            float[] z={-.5f,-.32f,.30f,.43f,.5f};
            float[] scales=pouch?new[]{.82f,.98f,1,.92f,.71f}:new[]{.91f,1,1,.93f,.82f};
            for(int ring=0;ring<z.Length;ring++)
            {
                // Wrapped side UVs keep the original normal texture meaningful
                // even on a nearly vertical, narrow side wall.
                for(int i=0;i<=16;i++)
                {
                    var p=Round(i,r)*scales[ring];
                    b.Add(new Vector3(p.x,p.y,z[ring]),new Vector2(i*2f/16,(z[ring]+.5f)*2));
                }
                if(ring>0)for(int i=0;i<16;i++)
                {
                    int a=(ring-1)*17+i,c=a+1;b.Quad(a,c,c+17,a+17);
                }
            }
            int Cap(bool front)
            {
                int center=b.Add(new Vector3(0,0,front?.5f:-.5f),Vector2.one);
                for(int i=0;i<16;i++)
                {
                    var p=Round(i,r)*scales[front?4:0];
                    b.Add(new Vector3(p.x,p.y,front?.5f:-.5f),new Vector2((p.x+.5f)*2,(p.y+.5f)*2));
                }
                for(int i=0;i<16;i++)
                    if(front)b.Tri(center,center+1+i,center+1+(i+1)%16,badge?1:0);
                    else b.Tri(center,center+1+(i+1)%16,center+1+i);
                return center;
            }
            Cap(false);Cap(true);
            if(!hardware)
            {
                // Rounded sewn front perimeter. Stitches lie on the raised
                // face, never protrude beyond the original primitive envelope.
                float inset=badge?.69f:.64f;
                for(int i=0;i<16;i++)
                {
                    var p=Round(i,r)*inset;var q=Round((i+1)%16,r)*inset;
                    var a=Vector2.Lerp(p,q,.18f);var c=Vector2.Lerp(p,q,.82f);
                    float wide=badge?.022f:.009f;
                    Vector2 dir=(c-a).normalized;var n=new Vector2(-dir.y,dir.x)*wide;
                    b.Flat(new Vector3(a.x-n.x,a.y-n.y,.501f),new Vector3(c.x-n.x,c.y-n.y,.501f),
                        new Vector3(c.x+n.x,c.y+n.y,.501f),new Vector3(a.x+n.x,a.y+n.y,.501f));
                }
                if(pouch||style==OriginAccessoryStyle.FoldedFlap)
                {
                    // Two low irregular thread lines suggest stitched folded
                    // canvas, not discrete fake pockets, supplies or tools.
                    for(int i=0;i<6;i++)
                    {
                        float x=-.24f+i*.082f,y=-.20f+.016f*Mathf.Sin(i*1.65f);
                        b.Flat(new Vector3(x,y,.502f),new Vector3(x+.055f,y+.006f,.502f),
                            new Vector3(x+.055f,y+.015f,.502f),new Vector3(x,y+.009f,.502f));
                    }
                }
            }
            else
            {
                // A worn inset glint on actual hardware rather than shiny box.
                b.Flat(new Vector3(-.27f,.19f,.501f),new Vector3(.22f,.19f,.501f),
                    new Vector3(.22f,.23f,.501f),new Vector3(-.27f,.23f,.501f));
            }
            return b.Finish(style.ToString());
        }
        static Mesh Band(OriginAccessoryStyle style)
        {
            var b=new Builder();const int n=20;
            bool scarf=style==OriginAccessoryStyle.FoldedScarf;
            int rings=scarf?5:3;
            int At(int i,int ring,bool inner)=>((inner?rings:0)+ring)*(n+1)+i;
            Vector3 Point(int i,int j,bool inner)
            {
                float a=i*Mathf.PI*2/n,y=-1+2f*j/(rings-1);
                float fold=scarf?.025f*Mathf.Sin(a*3+j*1.7f):.007f*Mathf.Sin(a*5);
                float radius=inner?.425f:(scarf?.48f:.492f)+fold-(j==0||j==rings-1?.012f:0);
                if(radius>.5f)radius=.5f;
                return new Vector3(Mathf.Cos(a)*radius,y,Mathf.Sin(a)*radius);
            }
            for(int side=0;side<2;side++)for(int j=0;j<rings;j++)for(int i=0;i<=n;i++)
            {
                var p=Point(i,j,side==1);
                b.Add(p,new Vector2(i*2f/n,(p.y+1)*.5f));
            }
            for(int i=0;i<n;i++)
            {
                int k=i+1;
                for(int j=1;j<rings;j++)
                {
                    b.Quad(At(i,j-1,false),At(i,j,false),At(k,j,false),At(k,j-1,false));
                    b.Quad(At(i,j-1,true),At(k,j-1,true),At(k,j,true),At(i,j,true));
                }
                // Separate UV islands for annular edging give stable normal
                // tangents; open centre remains unchanged.
                b.Flat(Point(i,0,false),Point(k,0,false),Point(k,0,true),Point(i,0,true));
                b.Flat(Point(i,rings-1,false),Point(i,rings-1,true),Point(k,rings-1,true),Point(k,rings-1,false));
            }
            return b.Finish(style.ToString());
        }
        public static Mesh Build(OriginAccessoryStyle style)=>style is OriginAccessoryStyle.ClothBand or OriginAccessoryStyle.FoldedScarf?Band(style):Pad(style);
    }
}
