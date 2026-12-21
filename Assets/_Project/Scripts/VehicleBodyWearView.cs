using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Two lightweight fixed-body patina batches; true body integrity alone
        // controls visibility. Never add collisions, supplies or other effects.
        // Fixed quarters avoid the actual hinged doors and animated bonnet.
        void BuildVehicleBodyWear(CarRig rig,Vehicle v)
        {
            rig.bodyWeather=new Transform[VehicleBodyAppearance.MaxWearMeshes];
            for(int tier=0;tier<2;tier++)
            {
                var obj=new GameObject(tier==0?"Weathered body scratches":"Battered body flaking paint");
                obj.transform.SetParent(rig.shell,false);rig.bodyWeather[tier]=obj.transform;
                var pts=new List<Vector3>(120);var tris=new List<int>(180);
                // Stable variation from real car ID, not global random state.
                uint state=unchecked((uint)(v.id*1664525+1013904223+tier*7919));
                float R(){state=state*1664525u+1013904223u;return (state>>8)*(1f/16777216f);}
                void Patch(float side,float z,float y,float length,float height)
                {
                    // Five irregular edge vertices and a center; use a narrow
                    // scratch/paint chip shape, no large floating quad.
                    int n=pts.Count;float x=side*.895f;
                    pts.Add(new Vector3(x,y,z));
                    for(int j=0;j<5;j++)
                    {
                        float a=j*Mathf.PI*2/5;
                        float radius=.53f+.37f*R();
                        pts.Add(new Vector3(x,y+Mathf.Sin(a)*height*radius,z+Mathf.Cos(a)*length*radius));
                    }
                    for(int j=0;j<5;j++)
                    {
                        int b=n+1+j,c=n+1+(j+1)%5;
                        if(side>0){tris.Add(n);tris.Add(c);tris.Add(b);}
                        else{tris.Add(n);tris.Add(b);tris.Add(c);}
                    }
                }
                // Rear quarter and forward lower edge, away from doors,
                // wheels and the existing separate glass damage overlays.
                for(int side=-1;side<=1;side+=2)
                for(int i=0;i<(tier==0?5:7);i++)
                {
                    float z=(i%2==0?-1.34f:1.27f)+(R()-.5f)*.19f;
                    float y=.41f+R()*.21f;
                    Patch(side,z,y,tier==0?.105f+R()*.14f:.18f+R()*.12f,tier==0?.012f+R()*.025f:.035f+R()*.035f);
                }
                var mesh=new Mesh{name=tier==0?"Body surface scratches":"Body flaked paint"};
                mesh.SetVertices(pts);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
                rig.meshes.Add(mesh);
                var filter=obj.AddComponent<MeshFilter>();filter.sharedMesh=mesh;
                var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterial=Enamel(tier==0?0x554b3a:0x493127);
                renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;
                obj.SetActive(false);
            }
        }
        void UpdateVehicleBodyWear(CarRig rig,Vehicle v)
        {
            var next=VehicleBodyAppearance.Look(v);
            if(rig.bodyLookInitialized&&rig.bodyLook==next)return;
            rig.bodyLookInitialized=true;rig.bodyLook=next;
            if(rig.bodyWeather==null)return;
            rig.bodyWeather[0].gameObject.SetActive(next is VehicleBodyLook.Weathered or VehicleBodyLook.Battered);
            rig.bodyWeather[1].gameObject.SetActive(next==VehicleBodyLook.Battered);
        }
    }
}
