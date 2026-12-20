using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class CrowBird
        {
            public Transform root,body,left,right;
        }
        const int BirdsPerRoost=5;
        CrowBird[][] crowRigs=new CrowBird[CrowRoosts.All.Length][];
        Material crowDark,crowWing,crowBeak;
        static Mesh crowWingMesh;
        Mesh WingMesh()
        {
            if(crowWingMesh!=null)return crowWingMesh;
            var mesh=new Mesh{name="Crow tapered flight feather"};
            mesh.vertices=new[]{new Vector3(0,0,.10f),new Vector3(.40f,.015f,.035f),
                new Vector3(.56f,0,-.05f),new Vector3(.25f,0,-.13f),new Vector3(.02f,0,-.11f)};
            mesh.triangles=new[]{0,1,2,0,2,3,0,3,4,2,1,0,3,2,0,4,3,0};
            mesh.normals=new[]{Vector3.up,Vector3.up,Vector3.up,Vector3.up,Vector3.up};mesh.RecalculateBounds();crowWingMesh=mesh;return mesh;
        }
        CrowBird MakeCrow(int site,int n)
        {
            if(!crowDark)
            {
                crowDark=WoodlandFinish("Crow dark feather",0x24272e,.13f);
                crowWing=WoodlandFinish("Crow flight feathers",0x343e45,.19f);
                crowBeak=WoodlandFinish("Crow beak",0x625446,.25f);
            }
            var b=new CrowBird{root=new GameObject("Outdoor crow "+site+"-"+n).transform};
            b.body=new GameObject("Crow body pivot").transform;b.body.SetParent(b.root,false);
            Transform Shape(string name,PrimitiveType kind,Vector3 p,Vector3 scale,Material skin)
            {
                var obj=GameObject.CreatePrimitive(kind);obj.name=name;var t=obj.transform;
                t.SetParent(b.body,false);t.localPosition=p;t.localScale=scale;
                var hit=obj.GetComponent<Collider>();hit.enabled=false;Destroy(hit);
                obj.GetComponent<Renderer>().sharedMaterial=skin;return t;
            }
            Shape("Crow black body",PrimitiveType.Sphere,new Vector3(0,.04f,-.025f),new Vector3(.16f,.15f,.32f),crowDark);
            Shape("Crow head",PrimitiveType.Sphere,new Vector3(0,.12f,.14f),Vector3.one*.126f,crowDark);
            Shape("Crow bill",PrimitiveType.Cube,new Vector3(0,.10f,.218f),new Vector3(.043f,.036f,.09f),crowBeak);
            Shape("Crow tail",PrimitiveType.Cube,new Vector3(0,.012f,-.205f),new Vector3(.13f,.018f,.19f),crowWing);
            Transform Wing(string name,int side)
            {
                var w=new GameObject(name).transform;w.SetParent(b.body,false);
                w.localPosition=new Vector3(side*.045f,.075f,-.015f);
                var feather=new GameObject("Feather surface");feather.transform.SetParent(w,false);
                feather.transform.localScale=new Vector3(side,1,1);
                feather.AddComponent<MeshFilter>().sharedMesh=WingMesh();feather.AddComponent<MeshRenderer>().sharedMaterial=crowWing;
                return w;
            }
            b.left=Wing("Crow left wing",-1);b.right=Wing("Crow right wing",1);
            return b;
        }
        void DrawCrows()
        {
            for(int i=0;i<CrowRoosts.All.Length;i++)
            {
                var a=CrowRoosts.All[i];
                bool flying=game.CrowFlight(i)>0;
                bool show=inRun && game.level==0 && game.inside==null && game.Range(a.x,a.z)<23 &&
                    (flying || game.CrowPerched(i));
                if(show && crowRigs[i]==null)
                {
                    crowRigs[i]=new CrowBird[BirdsPerRoost];
                    for(int j=0;j<BirdsPerRoost;j++)crowRigs[i][j]=MakeCrow(i,j);
                }
                if(crowRigs[i]==null)continue;
                float p=1-game.CrowFlight(i)/CrowRoosts.FlightSeconds;
                var heading=game.CrowHeading(i);var dir=new Vector3(heading.x,0,heading.z);
                var side=new Vector3(-dir.z,0,dir.x);
                for(int j=0;j<BirdsPerRoost;j++)
                {
                    var bird=crowRigs[i][j];bird.root.gameObject.SetActive(show);
                    if(!show)continue;
                    float t=j*2.399963f, radius=.28f+j*.21f;
                    var off=new Vector3(Mathf.Cos(t)*radius,0,Mathf.Sin(t)*radius);
                    float flight=flying?Mathf.Clamp01(p-j*.033f):0;
                    float progress=flight*(.55f+.45f*flight);
                    var shift=dir*progress*(10+j*.42f)+side*Mathf.Sin(flight*Mathf.PI)*(j-2)*.45f;
                    var point=Footing(a.x+off.x+shift.x,a.z+off.z+shift.z);
                    bird.root.position=point+Vector3.up*(flying?.10f+flight*3.65f+.10f*Mathf.Sin(j+flight*9)*Mathf.Min(1,flight*3):.10f);
                    bird.root.rotation=flying && dir.sqrMagnitude>.1f?Quaternion.LookRotation(dir):Quaternion.Euler(0,j*137+i*62+Mathf.Sin(clock*.8f+j)*8,0);
                    float flap=Mathf.Sin(clock*21+j*1.3f);
                    bird.left.localRotation=flying?Quaternion.Euler(0,0,-flap*52):Quaternion.Euler(0,-68,10);
                    bird.right.localRotation=flying?Quaternion.Euler(0,0,flap*52):Quaternion.Euler(0,68,-10);
                    bird.left.localScale=bird.right.localScale=flying?Vector3.one:Vector3.one*.60f;
                    bird.body.localRotation=Quaternion.Euler(flying?-12+5*flap:Mathf.Max(0,Mathf.Sin(clock*2+j)*12),0,0);
                }
            }
        }
    }
}
