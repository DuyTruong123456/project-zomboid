using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    sealed class GroundMist
    {
        const int Count=52;
        readonly Vector3[] seeds=new Vector3[Count],verts=new Vector3[Count*4];
        readonly Color32[] colors=new Color32[Count*4];
        readonly GameObject cloud=new("Morning ground mist");
        readonly Mesh mesh=new(){name="Low drifting mist"};
        readonly Material finish=new(Resources.Load<Shader>("Art/Mist"));
        public GroundMist()
        {
            var rng=new System.Random(172);var uv=new Vector2[Count*4];var tris=new int[Count*6];
            for(int i=0;i<Count;i++)
            {
                seeds[i]=new Vector3((float)rng.NextDouble()*30,(float)rng.NextDouble(),(float)rng.NextDouble()*30);
                int n=i*4,k=i*6;uv[n]=Vector2.zero;uv[n+1]=Vector2.right;uv[n+2]=Vector2.one;uv[n+3]=Vector2.up;
                tris[k]=n;tris[k+1]=tris[k+4]=n+1;tris[k+2]=tris[k+3]=n+3;tris[k+5]=n+2;
            }
            mesh.MarkDynamic();mesh.vertices=verts;mesh.uv=uv;mesh.triangles=tris;
            cloud.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=cloud.AddComponent<MeshRenderer>();r.sharedMaterial=finish;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        }
        public void Tick(Expedition g,Transform camera,float time,bool low)
        {
            bool active=g.level==0&&g.Mist>.02f;
            if(cloud.activeSelf!=active)cloud.SetActive(active);
            if(!active)return;
            for(int i=0;i<Count;i++)
            {
                var seed=seeds[i];int n=i*4;
                float x=g.CameraX-15+Mathf.Repeat(seed.x+time*(.13f+seed.y*.12f)-g.CameraX+15,30);
                float z=g.CameraZ-15+Mathf.Repeat(seed.z+time*.09f-g.CameraZ+15,30);
                float fog=g.MistAt(x,z);
                if(low&&i%2!=0)fog=0;
                if(fog>.01f)foreach(var h in g.nearby)if(h.Contains(x,z)){fog=0;break;}
                if(fog<=.01f){for(int j=0;j<4;j++){verts[n+j]=Vector3.zero;colors[n+j]=new Color32(0,0,0,0);}continue;}
                float width=2.3f+seed.y*3.6f,height=.28f+seed.y*.40f;
                var p=new Vector3(x,.30f+seed.y*.45f+.06f*Mathf.Sin(time*.4f+i),z);
                Vector3 side=camera.right*width,up=camera.up*height;
                verts[n]=p-side-up;verts[n+1]=p+side-up;verts[n+2]=p+side+up;verts[n+3]=p-side+up;
                var c=new Color(.69f,.75f,.73f,.22f*fog*(.75f+seed.y*.25f));
                for(int j=0;j<4;j++)colors[n+j]=c;
            }
            mesh.vertices=verts;mesh.colors32=colors;mesh.RecalculateBounds();
        }
        public void Release(){Object.Destroy(mesh);Object.Destroy(finish);Object.Destroy(cloud);}
    }
    public sealed partial class GameBootstrapper
    {
        GroundMist groundMist;
        void DrawGroundMist()
        {
            if(game.Mist>.02f&&groundMist==null)groundMist=new GroundMist();
            groundMist?.Tick(game,view.transform,clock,economy);
        }
    }
}

