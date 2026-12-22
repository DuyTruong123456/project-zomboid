using System.Collections.Generic;
using UnityEngine;

namespace Greywood
{
    // A tiny, deliberately stylized under-clothing relief. It reads at the
    // game's isometric scale as a torn dark opening with muted organic forms,
    // not a free detached prop. Shared mesh; no physics, colliders or anatomy
    // simulation. Position is supplied by the settled corpse's real torso.
    public static class AftermathDamageMesh
    {
        public const int MaxVertices=88,MaxTriangles=120,MaterialCount=4;
        public static Mesh Build()
        {
            const int edgeCount=12,lobeCount=7;
            var v=new List<Vector3>();
            var triangles=new List<int>[] {new(),new(),new(),new()};
            int Add(float x,float y,float z){v.Add(new Vector3(x,y,z));return v.Count-1;}
            void Face(int material,int a,int b,int c){triangles[material].Add(a);triangles[material].Add(b);triangles[material].Add(c);}
            var outer=new int[edgeCount];var inner=new int[edgeCount];
            for(int i=0;i<edgeCount;i++)
            {
                float a=i*Mathf.PI*2/edgeCount;
                float edge=1+.14f*Mathf.Sin(i*4.12f)+.06f*Mathf.Cos(i*2.27f);
                float crease=1+.11f*Mathf.Sin(i*3.53f+.4f);
                outer[i]=Add(Mathf.Cos(a)*.112f*edge,.0035f+Mathf.Abs(Mathf.Sin(i*2.7f))*.002f,Mathf.Sin(a)*.147f*edge);
                inner[i]=Add(Mathf.Cos(a)*.079f*crease,.002f,Mathf.Sin(a)*.112f*crease);
            }
            int baseCenter=Add(0,.0015f,0);
            for(int i=0;i<edgeCount;i++)
            {
                int j=(i+1)%edgeCount;
                Face(0,baseCenter,inner[j],inner[i]);
                // Irregular cloth lip covers the relief's boundary.
                Face(1,outer[i],inner[j],inner[i]);
                Face(1,outer[i],outer[j],inner[j]);
            }
            void Lobe(float x,float z,float rx,float rz,float y,int seed,int mat)
            {
                var lower=new int[lobeCount];var shoulder=new int[lobeCount];
                for(int i=0;i<lobeCount;i++)
                {
                    float a=i*Mathf.PI*2/lobeCount,rough=1+.1f*Mathf.Sin(seed*.73f+i*3.33f);
                    lower[i]=Add(x+Mathf.Cos(a)*rx*rough,.0025f,z+Mathf.Sin(a)*rz*rough);
                    shoulder[i]=Add(x+Mathf.Cos(a)*rx*.74f*rough,y*.70f,z+Mathf.Sin(a)*rz*.73f*rough);
                }
                int top=Add(x+rx*.12f,y,z-rz*.08f);
                for(int i=0;i<lobeCount;i++)
                {
                    int j=(i+1)%lobeCount;
                    Face(mat,lower[i],shoulder[j],shoulder[i]);
                    Face(mat,lower[i],lower[j],shoulder[j]);
                    Face(mat,top,shoulder[j],shoulder[i]);
                }
            }
            // Low-relief organic forms sit within the dark opening and never
            // extend beyond the torn cloth rim or far off the body surface.
            Lobe(-.028f,.020f,.041f,.053f,.018f,17,2);
            Lobe(.033f,-.034f,.032f,.045f,.014f,7,3);
            Lobe(.021f,.062f,.035f,.035f,.011f,11,2);
            var mesh=new Mesh{name="Stylized under-clothing corpse relief"};
            mesh.SetVertices(v);mesh.subMeshCount=MaterialCount;
            for(int i=0;i<MaterialCount;i++)mesh.SetTriangles(triangles[i],i);
            mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
    }
}
