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
        public int VisibleDrops{get;private set;}
        public int CoveredDrops{get;private set;}
        public int ProjectedDrops{get;private set;}
        Vector3 viewDirection=Quaternion.Euler(38,-45,0)*Vector3.forward;
        public void SetViewDirection(Vector3 direction){if(Mathf.Abs(direction.y)>.1f)viewDirection=direction;}
        // A rain streak physically outside can still project over the removed
        // roof in an orthographic cutaway. Mask its view ray over the actual
        // current room, retaining all rain visibly outside that silhouette.
        bool CutawayProjection(Expedition g,Vector3 p)
        {
            var room=g.Home?g.shelter:g.inside;if(room==null)return false;
            float floor=room.Elevation,t=(floor-p.y)/viewDirection.y;
            var at=p+viewDirection*t;return room.Contains(at.x,at.z);
        }
        bool Roofed(Expedition g,Vector3 p,Vector3 top)=>g.RainVisualCovered(p.x,p.z)||g.RainVisualCovered(top.x,top.z);
        public bool RoofsClear(Expedition g)
        {
            if(!volume.activeSelf)return true;
            for(int n=0;n<vertices.Length;n+=3)
            {
                if(vertices[n]==Vector3.zero&&vertices[n+1]==Vector3.zero&&vertices[n+2]==Vector3.zero)continue;
                var p=(vertices[n+1]+vertices[n+2])*.5f;
                if(Roofed(g,p,vertices[n])||CutawayProjection(g,p)||CutawayProjection(g,vertices[n]))return false;
            }
            return true;
        }
        public void Tick(Expedition g,float time,bool low)
        {
            VisibleDrops=CoveredDrops=ProjectedDrops=0;
            bool show=g.Raining&&!(g.level!=0&&g.ByKey(g.level) is Parcel floor&&floor.Elevation<0);
            if(volume.activeSelf!=show) volume.SetActive(show);
            if(!show) return;
            for(int i=0;i<Count;i++)
            {
                int n=i*3;
                var seed=seeds[i];
                float y=Mathf.Repeat(seed.y-time*(9+i%4),6.9f);
                float x=g.CameraX-13+Mathf.Repeat(seed.x-g.CameraX+13,26);
                float z=g.CameraZ-13+Mathf.Repeat(seed.z-g.CameraZ+13,26);
                var p=new Vector3(x-y*.16f,y,z);
                var top=p+new Vector3(-.16f,1,0)*(.16f+.054f*(i%5));
                // Test the actual wind-shifted streak endpoints. The old
                // road-grid approximation leaked rain into cutaway houses.
                bool covered=Roofed(g,p,top);
                bool projected=!covered&&(CutawayProjection(g,p)||CutawayProjection(g,top));
                if(covered)CoveredDrops++;if(projected)ProjectedDrops++;
                if(covered||projected || (low && i%3!=0))
                {
                    vertices[n]=vertices[n+1]=vertices[n+2]=Vector3.zero;
                    continue;
                }
                VisibleDrops++;
                var width=new Vector3(.009f,0,.009f);
                vertices[n]=top;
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
