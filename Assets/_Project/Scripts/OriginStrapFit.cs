using System;
using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    // Three small player-owned fabric strips. Their actual front surface
    // follows the currently posed garment, not a guessed chest-plane offset.
    // No collider, extra item, material or draw call. Each mesh has two
    // submeshes for the original textured webbing and stitched edges.
    sealed class OriginStrapFit
    {
        public const int Rows=13,Cols=5;
        public readonly Transform part;
        public readonly Mesh mesh;
        readonly Vector3[] vertices=new Vector3[Rows*Cols*2];
        readonly float[] depth=new float[Rows*Cols];
        public int LastCoveredRow {get;private set;}=Rows-1;
        public OriginStrapFit(Transform part,Mesh mesh)
        {
            this.part=part;this.mesh=mesh;
            var uv=new Vector2[vertices.Length];
            var fabric=new List<int>();var seam=new List<int>();
            void Quad(List<int> dst,int a,int b,int c,int d){dst.Add(a);dst.Add(b);dst.Add(c);dst.Add(a);dst.Add(c);dst.Add(d);}
            for(int side=0;side<2;side++)for(int y=0;y<Rows;y++)for(int x=0;x<Cols;x++)
            {
                int i=At(side,y,x);vertices[i]=new Vector3(X(x),Y(y),side==0?.5f:.35f);
                uv[i]=new Vector2((X(x)+.5f)*2,(Y(y)+.5f)*5);
            }
            for(int y=0;y<Rows-1;y++)for(int x=0;x<Cols-1;x++)
            {
                var dst=x==0||x==Cols-2?seam:fabric;
                Quad(dst,At(0,y,x),At(0,y,x+1),At(0,y+1,x+1),At(0,y+1,x));
                Quad(fabric,At(1,y,x),At(1,y+1,x),At(1,y+1,x+1),At(1,y,x+1));
            }
            for(int y=0;y<Rows-1;y++)
            {
                Quad(fabric,At(0,y,0),At(0,y+1,0),At(1,y+1,0),At(1,y,0));
                Quad(fabric,At(0,y,Cols-1),At(1,y,Cols-1),At(1,y+1,Cols-1),At(0,y+1,Cols-1));
            }
            for(int x=0;x<Cols-1;x++)
            {
                Quad(fabric,At(0,0,x),At(1,0,x),At(1,0,x+1),At(0,0,x+1));
                Quad(fabric,At(0,Rows-1,x),At(0,Rows-1,x+1),At(1,Rows-1,x+1),At(1,Rows-1,x));
            }
            mesh.MarkDynamic();mesh.vertices=vertices;mesh.uv=uv;mesh.subMeshCount=2;
            mesh.SetTriangles(fabric,0);mesh.SetTriangles(seam,1);Finish();
        }
        static int At(int side,int y,int x)=>side*Rows*Cols+y*Cols+x;
        static float X(int x)=>x switch{0=>-.46f,1=>-.38f,2=>0,3=>.38f,_=>.46f};
        static float Y(int y,float upper=.49f)=>-.49f+(upper+.49f)*y/(Rows-1);
        void Finish(){mesh.SetVertices(vertices);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();}
        // Project every actual row onto the currently posed cloth. Never
        // extrapolate the upper end across an unoccupied neckline or shoulder.
        void SampleDepth(int[] triangles,Vector3[] projected,float reach,float upper)
        {
            for(int i=0;i<depth.Length;i++)depth[i]=float.NegativeInfinity;
            for(int i=0;i+2<triangles.Length;i+=3)
            {
                Vector3 a=projected[triangles[i]],b=projected[triangles[i+1]],c=projected[triangles[i+2]];
                float loX=Mathf.Min(a.x,Mathf.Min(b.x,c.x)),hiX=Mathf.Max(a.x,Mathf.Max(b.x,c.x));
                float loY=Mathf.Min(a.y,Mathf.Min(b.y,c.y)),hiY=Mathf.Max(a.y,Mathf.Max(b.y,c.y));
                if(hiX<X(0)||loX>X(Cols-1)||hiY<Y(0,upper)||loY>Y(Rows-1,upper))continue;
                Vector3 u=b-a,v=c-a;float den=u.x*v.y-u.y*v.x;
                if(Mathf.Abs(den)<.000001f)continue;
                for(int y=0;y<Rows;y++)
                {
                    float qy=Y(y,upper);if(qy<loY||qy>hiY)continue;
                    for(int x=0;x<Cols;x++)
                    {
                        float qx=X(x);if(qx<loX||qx>hiX)continue;
                        float dx=qx-a.x,dy=qy-a.y;
                        float s=(dx*v.y-dy*v.x)/den,t=(u.x*dy-u.y*dx)/den;
                        if(s<-.001f||t<-.001f||s+t>1.001f)continue;
                        float z=a.z+s*u.z+t*v.z;
                        if(z< -reach||z>reach)continue;
                        int k=y*Cols+x;if(z>depth[k])depth[k]=z;
                    }
                }
            }
        }
        public void Fit(List<Vector3> garment,int[] triangles,Matrix4x4 garmentToStrap,Vector3[] projected)
        {
            for(int i=0;i<garment.Count;i++)projected[i]=garmentToStrap.MultiplyPoint3x4(garment[i]);
            float meter=part.TransformVector(Vector3.forward).magnitude;if(meter<.001f)return;
            float reach=.085f/meter,upper=.49f;
            SampleDepth(triangles,projected,reach,upper);
            // The longer authored route ends on actual surface at the collar.
            // If a top row has no center and substantial width hit, terminate
            // on the last genuinely supported cross-section and re-project all
            // 13 rows over that length; do not emit floating duplicate rows.
            int covered=-1;
            for(int y=Rows-1;y>=0;y--)
            {
                if(float.IsNegativeInfinity(depth[y*Cols+Cols/2]))continue;
                int hits=0;for(int x=0;x<Cols;x++)if(!float.IsNegativeInfinity(depth[y*Cols+x]))hits++;
                if(hits>=3){covered=y;break;}
            }
            if(covered<3){LastCoveredRow=Mathf.Max(0,covered);return;}
            LastCoveredRow=covered;
            if(covered<Rows-1)
            {
                upper=Y(covered);
                SampleDepth(triangles,projected,reach,upper);
            }
            // At a collar opening or loose edge, use the nearest actual
            // neighbouring fitted row, not a projection through the back.
            for(int y=0;y<Rows;y++)for(int x=0;x<Cols;x++)
            {
                int k=y*Cols+x;float z=depth[k];
                if(float.IsNegativeInfinity(z))
                {
                    float best=100;
                    for(int j=0;j<depth.Length;j++)if(!float.IsNegativeInfinity(depth[j]))
                    {
                        float d=Mathf.Abs(j/Cols-y)+.35f*Mathf.Abs(j%Cols-x);
                        if(d<best){best=d;z=depth[j];}
                    }
                }
                if(float.IsNegativeInfinity(z))z=.35f;
                // A thin, flexible textile surface with a small visible seam
                // clearance. Pose-driven rather than a permanently floating panel.
                float back=z+.0035f/meter,front=back+.0035f/meter;
                vertices[At(0,y,x)].y=vertices[At(1,y,x)].y=Y(y,upper);
                vertices[At(0,y,x)].z=front;vertices[At(1,y,x)].z=back;
            }
            Finish();
        }
    }
    sealed partial class ResidentView
    {
        readonly OriginStrapFit[] fittedStraps=new OriginStrapFit[3];
        Mesh strapBake,strapSource;
        int[] strapTriangles;
        readonly List<Vector3> strapVertices=new List<Vector3>(3000);
        Vector3[] strapProjected=new Vector3[0];
        float strapRefresh;
        int strapOrigin=-1;
        static int StrapIndex(SurvivorOrigin origin,int part)=>origin==SurvivorOrigin.ClinicAide&&part==4?0:
            origin==SurvivorOrigin.Projectionist&&part==2?1:origin==SurvivorOrigin.Projectionist&&part==3?2:-1;
        void PrepareOriginStrap(ArtLibrary art,SurvivorOrigin origin,int index,Transform part,MeshFilter filter)
        {
            int slot=StrapIndex(origin,index);if(slot<0)return;
            var mesh=art.CreateOriginFittedMesh("Origin crafted fitted strap "+slot);
            fittedStraps[slot]=new OriginStrapFit(part,mesh);filter.sharedMesh=mesh;
            if(!strapBake)strapBake=art.CreateOriginFittedMesh("Origin strap garment pose scratch");
        }
        void RefreshOriginStraps(float dt,bool portrait)
        {
            if(originGarments==null||appliedOrigin!=(int)SurvivorOrigin.ClinicAide&&appliedOrigin!=(int)SurvivorOrigin.Projectionist)return;
            var r=originGarments[(int)ActiveUpperGarment];if(!r||!r.sharedMesh||!r.sharedMesh.isReadable||!strapBake)return;
            bool changed=strapSource!=r.sharedMesh||strapOrigin!=appliedOrigin;
            strapRefresh-=dt;
            if(!portrait&&!changed&&strapRefresh>0)return;
            strapRefresh=.075f;strapOrigin=appliedOrigin;
            if(strapSource!=r.sharedMesh)
            {
                strapSource=r.sharedMesh;strapTriangles=strapSource.triangles;
                if(strapProjected.Length<strapSource.vertexCount)strapProjected=new Vector3[strapSource.vertexCount];
            }
            r.BakeMesh(strapBake);strapBake.GetVertices(strapVertices);
            int start=appliedOrigin==(int)SurvivorOrigin.ClinicAide?0:1,end=start==0?1:3;
            for(int i=start;i<end;i++)
            {
                var fit=fittedStraps[i];if(fit==null||!fit.part)continue;
                fit.Fit(strapVertices,strapTriangles,fit.part.worldToLocalMatrix*r.transform.localToWorldMatrix,strapProjected);
            }
        }
    }
}
