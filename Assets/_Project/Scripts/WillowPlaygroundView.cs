using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Two shared batches for the actual authored Willow yard only. Meshes
        // stay cheap enough for economy, have no colliders, and are never animated.
        Mesh willowSwingMesh,willowMarkMesh;
        sealed class WillowMesh
        {
            readonly List<Vector3> p=new();
            readonly List<Vector2> uv=new();
            readonly List<int>[] t;
            public WillowMesh(int slots)
            {
                t=new List<int>[slots];for(int i=0;i<slots;i++)t[i]=new List<int>();
            }
            int Point(Vector3 v,float u,float w){int i=p.Count;p.Add(v);uv.Add(new Vector2(u,w));return i;}
            void Face(int slot,int a,int b,int c){t[slot].Add(a);t[slot].Add(b);t[slot].Add(c);}
            void Quad(int slot,int a,int b,int c,int d){Face(slot,a,b,c);Face(slot,a,c,d);}
            public void Tube(int slot,Vector3 a,Vector3 b,float radius,int sides)
            {
                var axis=(b-a).normalized;
                var right=Vector3.Cross(axis,Mathf.Abs(axis.y)>.96f?Vector3.forward:Vector3.up).normalized;
                var up=Vector3.Cross(axis,right);
                int first=p.Count;
                for(int j=0;j<2;j++)
                for(int i=0;i<=sides;i++)
                {
                    float alpha=i*Mathf.PI*2/sides;
                    var v=(j==0?a:b)+(right*Mathf.Cos(alpha)+up*Mathf.Sin(alpha))*radius;
                    Point(v,(float)i/sides,j*Vector3.Distance(a,b)*.73f);
                }
                int span=sides+1;
                for(int i=0;i<sides;i++)
                {
                    int x=first+i;
                    Quad(slot,x,x+1,x+1+span,x+span);
                }
                int lo=Point(a,.5f,.5f),hi=Point(b,.5f,.5f);
                for(int i=0;i<sides;i++)
                {
                    Face(slot,lo,first+i+1,first+i);
                    Face(slot,hi,first+span+i,first+span+i+1);
                }
            }
            public void Seat(int slot,Vector3 center,Quaternion pose)
            {
                int n=p.Count;const float w=.322f,d=.153f,h=.03f,bevel=.026f;
                var ring=new[]{new Vector2(-w+bevel,-d),new Vector2(-w,-d+bevel),new Vector2(-w,d-bevel),
                    new Vector2(-w+bevel,d),new Vector2(w-bevel,d),new Vector2(w,d-bevel),new Vector2(w,-d+bevel),new Vector2(w-bevel,-d)};
                for(int j=0;j<2;j++)foreach(var v in ring)
                    Point(center+pose*new Vector3(v.x,j==0?-h:h,v.y),.5f+v.x*1.4f,.5f+v.y*3);
                for(int i=0;i<8;i++)
                {
                    int next=(i+1)%8;
                    Quad(slot,n+i,n+next,n+8+next,n+8+i);
                }
                for(int i=1;i<7;i++)
                {
                    Face(slot,n+8,n+8+i,n+8+i+1);
                    Face(slot,n,n+i+1,n+i);
                }
            }
            int Ground(Vector2 v,float y)=>Point(new Vector3(v.x,y,v.y),v.x*.77f,v.y*.77f);
            public void Line(int slot,Vector2 a,Vector2 b,float width,float y)
            {
                var delta=(b-a).normalized;var side=new Vector2(-delta.y,delta.x)*width*.5f;
                int v=Ground(a-side,y);
                Ground(a+side*.91f,y);Ground(b+side*.86f,y);Ground(b-side,y);
                Quad(slot,v,v+1,v+2,v+3);
            }
            public void Scuff(Vector2 at,float width,float length,int seed)
            {
                int n=Ground(at,.0037f);
                const int sides=12;
                for(int i=0;i<sides;i++)
                {
                    float a=i*Mathf.PI*2/sides;
                    float uneven=.78f+.22f*((i*17+seed*23)%13)/12f;
                    Ground(at+new Vector2(Mathf.Cos(a)*width*uneven,Mathf.Sin(a)*length*uneven),.0037f);
                }
                for(int i=0;i<sides;i++)Face(0,n,n+1+(i+1)%sides,n+1+i);
            }
            public Mesh Finish(string name)
            {
                var m=new Mesh{name=name,subMeshCount=t.Length};
                m.SetVertices(p);m.SetUVs(0,uv);
                for(int i=0;i<t.Length;i++)m.SetTriangles(t[i],i,false);
                m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;
            }
        }
        Mesh WillowSwing(Block footprint)
        {
            if(willowSwingMesh)return willowSwingMesh;
            var m=new WillowMesh(4);
            float halfWidth=footprint.w*.5f,halfDepth=footprint.d*.5f;
            float leg=halfWidth-.13f,baseDepth=halfDepth-.13f,top=WillowPlaygroundAppearance.BeamHeight;
            float span=halfWidth-.045f;
            m.Tube(0,new Vector3(-span,top,0),new Vector3(span,top,0),.058f,10);
            foreach(int side in new[]{-1,1})
            {
                float x=leg*side;
                foreach(int direction in new[]{-1,1})
                {
                    var basePoint=new Vector3(x,.027f,baseDepth*direction);
                    m.Tube(1,basePoint,new Vector3(x,top-.019f,0),.046f,8);
                    m.Tube(2,basePoint-Vector3.up*.022f,basePoint+Vector3.up*.058f,.069f,8);
                }
                m.Tube(1,new Vector3(x,.84f,-.382f),new Vector3(x,.84f,.382f),.024f,6);
                var center=new Vector3(side*.72f,side<0?.53f:.56f,side<0?.03f:.175f);
                var angle=side<0?Quaternion.Euler(-2,0,1):Quaternion.Euler(-7,-9,6);
                m.Seat(3,center,angle);
                foreach(int bracket in new[]{-1,1})
                {
                    var hinge=new Vector3(center.x+bracket*.254f,top-.043f,0);
                    var eye=center+angle*new Vector3(bracket*.268f,.032f,0);
                    m.Tube(2,hinge,hinge+new Vector3(0,-.074f,0),.026f,7);
                    m.Tube(2,hinge+Vector3.down*.04f,eye,.011f,6);
                    m.Tube(2,eye-Vector3.up*.017f,eye+Vector3.up*.036f,.022f,7);
                }
            }
            return willowSwingMesh=m.Finish("Willow fitted twin swing assembly");
        }
        Mesh WillowMarks()
        {
            if(willowMarkMesh)return willowMarkMesh;
            var m=new WillowMesh(3);
            m.Scuff(new Vector2(-4.72f,4),.49f,.68f,1);
            m.Scuff(new Vector2(-3.24f,4.16f),.44f,.69f,2);
            m.Scuff(new Vector2(-5.54f,3.47f),.095f,.15f,3);
            for(int i=0;i<7;i++)
            {
                var center=new Vector2(WillowPlaygroundAppearance.PaintX(i),WillowPlaygroundAppearance.PaintZ(i));
                var a=center+new Vector2(-.275f,-.275f);var b=center+new Vector2(.275f,-.275f);
                var c=center+new Vector2(.275f,.275f);var d=center+new Vector2(-.275f,.275f);
                int slot=i%2+1;
                m.Line(slot,a,Vector2.Lerp(a,b,i==1?.60f:1),.046f,.006f);
                if(i!=4)m.Line(slot,b,Vector2.Lerp(b,c,i==6?.56f:1),.042f,.006f);
                m.Line(slot,c,Vector2.Lerp(c,d,i%3==0?.62f:.89f),.039f,.006f);
                if(i!=1)m.Line(slot,d,Vector2.Lerp(d,a,i%3==1?.58f:.95f),.038f,.006f);
                if(i%2==0)m.Line(slot,center-new Vector2(.026f,.091f),center+new Vector2(.043f,.099f),.031f,.006f);
            }
            return willowMarkMesh=m.Finish("Willow scuffed landings and faded chalk");
        }
        void DressWillowPlayground(Transform yard,Parcel h)
        {
            if(!WillowPlaygroundAppearance.TrySwing(h,out var physical))return;
            void MeshPart(string name,Mesh mesh,Vector3 position,bool shadow,params Material[] materials)
            {
                var obj=new GameObject(name);obj.transform.SetParent(yard,false);obj.transform.localPosition=position;
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;var r=obj.AddComponent<MeshRenderer>();r.sharedMaterials=materials;
                if(!shadow)r.shadowCastingMode=ShadowCastingMode.Off;
            }
            var p=new Vector3(physical.x-h.x,0,physical.z-h.z-h.d);
            MeshPart("Original standing swing pair",WillowSwing(physical),p,true,
                art.WillowYardFinish(1),art.WillowYardFinish(2),art.WillowYardFinish(3),art.WillowYardFinish(4));
            MeshPart("Faded playground scuffs and chalk",WillowMarks(),Vector3.zero,false,
                art.WillowYardFinish(5),art.WillowYardFinish(6),art.WillowYardFinish(7));
        }
        void FreeWillowPlayground()
        {
            if(willowSwingMesh)Destroy(willowSwingMesh);
            if(willowMarkMesh)Destroy(willowMarkMesh);
        }
    }
}
