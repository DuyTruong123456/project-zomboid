using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    // World-anchored drops wrap around the camera, leaving the roof footprints dry.
    sealed class Downpour
    {
        const int Count=1650;
        readonly Vector3[] seeds=new Vector3[Count],vertices=new Vector3[Count*3];
        readonly GameObject volume=new GameObject("Downpour");
        readonly Mesh mesh=new Mesh { name="Rain streaks" };
        readonly Material rain=new Material(Resources.Load<Shader>("Art/Rain"));
        public Downpour()
        {
            var rng=new System.Random(75);
            var indices=new int[vertices.Length];
            var colors=new Color32[vertices.Length];
            for(int i=0;i<Count;i++)
            {
                seeds[i]=new Vector3(rng.Next(2600)*.01f,rng.Next(690)*.01f,rng.Next(2600)*.01f);
                for(int j=0;j<3;j++)
                {
                    int n=i*3+j;
                    indices[n]=n;
                    colors[n]=new Color32(255,255,255,(byte)(j==0?0:rng.Next(41,104)));
                }
            }
            mesh.MarkDynamic();mesh.vertices=vertices;mesh.colors32=colors;mesh.triangles=indices;
            volume.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=volume.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=rain;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
        public void Tick(Expedition g,float time,bool low)
        {
            if(volume.activeSelf!=g.Raining) volume.SetActive(g.Raining);
            if(!g.Raining) return;
            for(int i=0;i<Count;i++)
            {
                int n=i*3;
                var seed=seeds[i];
                float y=Mathf.Repeat(seed.y-time*(9+i%4),6.9f);
                float x=g.CameraX-13+Mathf.Repeat(seed.x-g.CameraX+13,26);
                float z=g.CameraZ-13+Mathf.Repeat(seed.z-g.CameraZ+13,26);
                bool covered=Mathf.Abs(x)<21 && Mathf.Abs(z)<19 && Mathf.Abs(x-16*Mathf.Round(x/16))<4.1f && Mathf.Abs(z-14*Mathf.Round(z/14))<4.1f;
                if(!covered && (Mathf.Abs(x)>25 || Mathf.Abs(z)>25))
                    foreach(var site in g.nearby) if(site.Contains(x,z)){covered=true;break;}
                if(covered || (low && i%3!=0))
                {
                    vertices[n]=vertices[n+1]=vertices[n+2]=Vector3.zero;
                    continue;
                }
                var p=new Vector3(x-y*.16f,y,z);
                var width=new Vector3(.009f,0,.009f);
                vertices[n]=p+new Vector3(-.16f,1,0)*(.16f+.054f*(i%5));
                vertices[n+1]=p-width;vertices[n+2]=p+width;
            }
            mesh.vertices=vertices;
            mesh.RecalculateBounds();
        }
        public void Release()
        {
            Object.Destroy(mesh);Object.Destroy(rain);Object.Destroy(volume);
        }
    }
}
