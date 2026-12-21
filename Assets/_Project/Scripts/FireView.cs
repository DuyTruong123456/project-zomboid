using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    // One bounded dynamic batch per visible fire, including smoke and sparks.
    sealed class FireView
    {
        const int Count=92;
        readonly GameObject source=new("Burn site");
        readonly Mesh mesh=new(){name="Heat plume"};
        readonly Vector3[] points=new Vector3[Count*4];
        readonly Color[] colors=new Color[Count*4];
        readonly Light glow;
        public FireView(Material material)
        {
            mesh.MarkDynamic();
            var uv=new Vector2[Count*4];var indices=new int[Count*6];
            for(int j=0;j<Count;j++)
            {
                int n=j*4,k=j*6;
                uv[n]=Vector2.zero;uv[n+1]=Vector2.right;uv[n+2]=Vector2.one;uv[n+3]=Vector2.up;
                indices[k]=n;indices[k+1]=indices[k+4]=n+1;indices[k+2]=indices[k+3]=n+3;indices[k+5]=n+2;
            }
            mesh.vertices=points;mesh.uv=uv;mesh.triangles=indices;
            source.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=source.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;
            glow=source.AddComponent<Light>();glow.color=new Color(1,.26f,.045f);glow.range=6;
        }
        public void Hide()=>source.SetActive(false);
        public void Release(){Object.Destroy(mesh);Object.Destroy(source);}
        public void Draw(Vector3 at,float t,float intensity,Transform camera,bool low)
        {
            source.SetActive(true);source.transform.position=at+Vector3.up*.8f;
            glow.intensity=intensity*(13+3*Mathf.Sin(t*18)+2*Mathf.Cos(t*31));glow.enabled=!low || intensity>.6f;
            for(int j=0;j<Count;j++)
            {
                bool smoke=j<27,spark=j>=72;
                float age=Mathf.Repeat(j*.618034f+t*(smoke?.32f:spark?.94f:1.51f),1);
                float angle=j*5.13f;
                float radius=smoke?.68f+age*1.32f:spark?.027f:.42f-age*.24f;
                float drift=smoke?age*1.35f:age*.24f;
                Vector3 p=new Vector3(.49f*Mathf.Sin(angle)+drift+.12f*Mathf.Sin(angle+t*7),
                    -.7f+age*(smoke?4.4f:spark?2.85f:1.26f)+(smoke?.64f:0),.43f*Mathf.Cos(angle));
                p*=Mathf.Sqrt(intensity);
                Vector3 side=camera.right*radius,up=camera.up*radius*(smoke?1.1f:1.65f);
                int k=j*4;
                points[k]=p-side-up;points[k+1]=p+side-up;points[k+2]=p+side+up;points[k+3]=p-side+up;
                var c=smoke?new Color(.068f,.064f,.061f,.52f):new Color(1,.52f-.42f*age,.044f,.94f);
                c.a*=intensity*(1-age*age);
                if(low && j%2==1)c.a=0;
                colors[k]=colors[k+1]=colors[k+2]=colors[k+3]=c;
            }
            mesh.vertices=points;mesh.colors=colors;mesh.RecalculateBounds();
        }
    }
    public sealed partial class GameBootstrapper
    {
        readonly FireView[] plumes=new FireView[6];
        Material embers;
        void FireScene()
        {
            int used=0;float loud=0;
            void Emit(float x,float z,float y,float intensity)
            {
                if(used>=plumes.Length || game.level!=0 || game.Range(x,z)>19)return;
                if(!embers)embers=new Material(Resources.Load<Shader>("Art/Embers"));
                var fx=plumes[used]??=new FireView(embers);
                fx.Draw(Footing(x,z)+Vector3.up*y,clock+used*3.74f,intensity,view.transform,economy);used++;
                loud=Mathf.Max(loud,intensity*Mathf.Clamp01(1-game.Range(x,z)/13));
            }
            if(game.FieldFireLit)Emit(Foxglove.RingX,Foxglove.RingZ,-.22f,.32f);
            foreach(var f in game.fires)if(f.Active)
            {
                bool roof=f.building!=0 && game.inside?.id!=f.building;
                Emit(f.x,f.z,roof?2.52f:f.car!=0?.83f:.28f,f.intensity);
            }
            foreach(var e in game.enemies)if(e.level==0 && e.burning>0 && e.hp>0 && game.VisibleAt(e.x,e.z))
                Emit(e.x,e.z,.5f,.45f);
            for(int i=used;i<plumes.Length;i++)plumes[i]?.Hide();
            sounds.fireLevel=loud;DrawBlazeAftermath();
        }
    }
}
