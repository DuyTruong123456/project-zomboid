using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // One instance-owned mesh per body/quality combination. Each original
        // steer/spin axle gets one renderer, no collider or new transform state.
        readonly Mesh[] fittedWheelMeshes=new Mesh[4];

        Mesh FittedWheelMesh(int type,bool low)
        {
            int key=type*2+(low?1:0);
            if(fittedWheelMeshes[key])return fittedWheelMeshes[key];
            int segments=FittedWheelAppearance.Segments(type,low);
            float radius=VehicleBodyAppearance.WheelRadius(type);
            var pts=new List<Vector3>(FittedWheelAppearance.MaxVertices);
            var rubber=new List<int>();
            var metal=new List<int>();
            Vector3 Pt(float x,float rad,float a)=>new(x,radius*rad*Mathf.Cos(a),radius*rad*Mathf.Sin(a));
            float Angle(float s)=>s*Mathf.PI*2/segments;
            void RingStrip(List<int> target,params (float x,float r)[] rings)
            {
                int start=pts.Count;
                for(int k=0;k<rings.Length;k++)
                {
                    for(int i=0;i<segments;i++)pts.Add(Pt(rings[k].x,rings[k].r,Angle(i)));
                    if(k==0)continue;
                    int a=start+(k-1)*segments,b=a+segments;
                    for(int i=0;i<segments;i++)
                    {
                        int j=(i+1)%segments;
                        target.Add(a+i);target.Add(a+j);target.Add(b+j);
                        target.Add(a+i);target.Add(b+j);target.Add(b+i);
                    }
                }
            }
            void Cap(List<int> target,float x)
            {
                int edge=pts.Count-segments,center=pts.Count;
                pts.Add(new Vector3(x,0,0));
                for(int i=0;i<segments;i++)
                {
                    target.Add(center);target.Add(edge+i);target.Add(edge+(i+1)%segments);
                }
            }
            // Rounded shoulders and molded bead reach the actual rim. The old
            // trim floated outside the narrow cylindrical tire; no disconnected
            // rim or independent box spokes remain.
            RingStrip(rubber,(-.055f,.64f),(-.0595f,.88f),(-.043f,.967f),(-.018f,1f),
                (.078f,1f),(.106f,.968f),(.119f,.919f),(.123f,.82f),(.113f,.654f),(.109f,.61f));
            // Dished painted rim ring; back plate remains dark between the
            // spoke openings, rather than exposing the body through the hub.
            RingStrip(metal,(.115f,.656f),(.132f,.644f),(.137f,.602f),(.125f,.532f),(.119f,.497f));
            RingStrip(rubber,(.118f,.533f),(.108f,.499f));Cap(rubber,.108f);
            RingStrip(metal,(.113f,.253f),(.146f,.224f),(.158f,.158f));Cap(metal,.158f);

            int spokes=FittedWheelAppearance.Spokes(type);
            for(int i=0;i<spokes;i++)
            {
                float at=(float)i*segments/spokes;
                float fan=type==0?.22f:.36f,lean=type==0?.27f:0f;
                int n=pts.Count;
                pts.Add(Pt(.146f,.193f,Angle(at-.26f)));
                pts.Add(Pt(.127f,.546f,Angle(at+lean-fan)));
                pts.Add(Pt(.127f,.546f,Angle(at+lean+fan)));
                pts.Add(Pt(.146f,.193f,Angle(at+.26f)));
                metal.Add(n);metal.Add(n+1);metal.Add(n+2);metal.Add(n);metal.Add(n+2);metal.Add(n+3);
                if(low)continue;
                // The spoke knees look pressed rather than like flat wire.
                pts.Add(Pt(.123f,.537f,Angle(at+lean-fan)));
                pts.Add(Pt(.132f,.208f,Angle(at-.26f)));
                metal.Add(n);metal.Add(n+4);metal.Add(n+1);metal.Add(n);metal.Add(n+5);metal.Add(n+4);
            }

            var mesh=new Mesh{name=(type==0?"Sedan pressed alloy wheel ":"SUV recessed utility wheel ")+(low?"economy":"full")};
            mesh.SetVertices(pts);mesh.subMeshCount=2;mesh.SetTriangles(rubber,0);mesh.SetTriangles(metal,1);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            return fittedWheelMeshes[key]=mesh;
        }

        void BuildFittedWheel(CarRig rig,int axle,int type,float side,bool wreck=false)
        {
            var t=new GameObject("Fitted tire and recessed rim").transform;t.SetParent(rig.wheel[axle],false);
            if(side<0)t.localRotation=Quaternion.Euler(0,180,0);
            var f=t.gameObject.AddComponent<MeshFilter>();f.sharedMesh=FittedWheelMesh(type,economy);
            rig.fittedWheel??=new MeshFilter[4];rig.fittedWheel[axle]=f;rig.wheelEconomy=economy;
            var renderer=t.gameObject.AddComponent<MeshRenderer>();
            rig.wheelMaterials??=new[]{Enamel(wreck?0x282a28:0x18191b),Enamel(wreck?0x575b56:type==0?0x92918a:0x7b8487)};
            renderer.sharedMaterials=rig.wheelMaterials;
            renderer.shadowCastingMode=ShadowCastingMode.On;
        }

        void UpdateFittedWheelQuality(CarRig rig,int type)
        {
            if(rig.fittedWheel==null||rig.wheelEconomy==economy)return;
            var mesh=FittedWheelMesh(type,economy);
            foreach(var wheel in rig.fittedWheel)if(wheel)wheel.sharedMesh=mesh;
            rig.wheelEconomy=economy;
        }

        void FreeFittedWheels()
        {
            for(int i=0;i<fittedWheelMeshes.Length;i++)
            {
                if(fittedWheelMeshes[i])Destroy(fittedWheelMeshes[i]);
                fittedWheelMeshes[i]=null;
            }
        }
    }
}
