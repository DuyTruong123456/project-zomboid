using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class BlazeTrace
        {
            public Blaze source;public Transform root;public Mesh mesh;
            public bool low;
        }
        // Current county has five actual authored fire slots, one car excluded.
        // Never generate soot on car rigs, double existing wreck visuals, or
        // grow an unbounded dynamic collection.
        readonly BlazeTrace[] blazeTraces=new BlazeTrace[5];
        BlazeTrace BuildBlazeTrace(Blaze fire,Parcel house,float radius,int seed)
        {
            var decal=new DecayMesh();int sides=BlazeAftermathAppearance.Sides(economy);
            Vector3 Point(int k,float scale,float lift)
            {
                int i=k%sides;float angle=(float)i/sides*Mathf.PI*2;
                float edge=BlazeAftermathAppearance.Edge(seed,i);
                return new Vector3(Mathf.Cos(angle)*radius*scale*edge,lift,Mathf.Sin(angle)*radius*scale*edge);
            }
            // Irregular low matte ash/char rings, broken lighter outer tips,
            // then small angular blackened flakes embedded in the same mesh.
            for(int i=0;i<sides;i++)
            {
                var a=Point(i,.54f,.002f);var b=Point(i+1,.54f,.002f);
                decal.Quad(Vector3.zero+Vector3.up*.002f,a,b,b,1);
                decal.Quad(a,Point(i,.80f,.001f),Point(i+1,.80f,.001f),b,0);
                if((i+seed)%4!=0)
                    decal.Quad(Point(i,.80f,.001f),Point(i,1,0),Point(i+1,1,0),Point(i+1,.80f,.001f),i%3==0?2:0);
                float ang=i*2.399f;float dist=radius*(.23f+.44f*BlazeAftermathAppearance.Edge(seed,i+100));
                Vector3 center=new Vector3(Mathf.Cos(ang)*dist,.006f,Mathf.Sin(ang)*dist);
                float chip=radius*.075f;
                decal.Quad(center+new Vector3(-chip,0,-chip*.42f),center+new Vector3(chip*.7f,0,-chip*.72f),
                    center+new Vector3(chip*.45f,0,chip*.53f),center+new Vector3(-chip*.55f,0,chip*.8f),i%3==0?2:1);
            }
            var go=new GameObject(fire.building==0?"Burn aftermath / ash on ground":"Burn aftermath / soot on floor");
            var root=go.transform;root.SetParent(terrainRoot,false);
            float y=fire.building==0?Footing(fire.x,fire.z).y+.018f:house.Elevation+.098f;
            root.position=new Vector3(fire.x,y,fire.z);
            var m=decal.Build();m.name="Baked soot and ash";go.AddComponent<MeshFilter>().sharedMesh=m;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterials=new[]{DecayFinish(0x554c40),DecayFinish(0x302d28),DecayFinish(0x80766a)};
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;
            return new BlazeTrace{source=fire,root=root,mesh=m,low=economy};
        }
        void FreeBlazeTrace(int index)
        {
            var trace=blazeTraces[index];if(trace==null)return;
            if(trace.root){trace.root.gameObject.SetActive(false);Destroy(trace.root.gameObject);}
            if(trace.mesh)Destroy(trace.mesh);
            blazeTraces[index]=null;
        }
        void FreeBlazeAftermath()
        {
            for(int i=0;i<blazeTraces.Length;i++)FreeBlazeTrace(i);
        }
        void DrawBlazeAftermath()
        {
            int used=0;
            for(int i=0;i<blazeTraces.Length;i++)
            {
                var fire=i<game.fires.Count?game.fires[i]:null;
                bool eligible=BlazeAftermathAppearance.Present(fire)&&used<BlazeAftermathAppearance.MaxPatches&&game.Range(fire.x,fire.z)<21;
                if(!eligible){FreeBlazeTrace(i);continue;}
                used++;
                Parcel house=fire.building==0?null:game.ByKey(fire.building);
                bool visible=game.level==0&&(house==null?fire.building==0&&game.VisibleAt(fire.x,fire.z):
                    game.inside==house&&game.Revealed(house,fire.x,fire.z));
                if(!visible)
                {
                    if(blazeTraces[i]?.root)blazeTraces[i].root.gameObject.SetActive(false);
                    continue;
                }
                if(blazeTraces[i]!=null&&(blazeTraces[i].source!=fire||blazeTraces[i].low!=economy))FreeBlazeTrace(i);
                if(blazeTraces[i]==null)
                {
                    float radius=BlazeAftermathAppearance.Radius(fire,house);
                    if(radius<.18f)continue;
                    blazeTraces[i]=BuildBlazeTrace(fire,house,radius,i*73+fire.building+11);
                }
                blazeTraces[i].root.gameObject.SetActive(true);
            }
        }
    }
}
