using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Mesh gasFasciaMesh,gasApronMesh;
        sealed class GasStopMesh
        {
            readonly List<Vector3> positions=new();
            readonly List<Vector2> uv=new();
            readonly List<int>[] triangles;
            public GasStopMesh(int slots)
            {
                triangles=new List<int>[slots];for(int i=0;i<slots;i++)triangles[i]=new List<int>();
            }
            public void Face(int paint,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float spread=1)
            {
                int n=positions.Count;positions.Add(a);positions.Add(b);positions.Add(c);positions.Add(d);
                float w=Vector3.Distance(a,b)*spread,h=Vector3.Distance(a,d)*spread;
                uv.Add(Vector2.zero);uv.Add(new Vector2(w,0));uv.Add(new Vector2(w,h));uv.Add(new Vector2(0,h));
                var t=triangles[paint];t.Add(n);t.Add(n+1);t.Add(n+2);t.Add(n);t.Add(n+2);t.Add(n+3);
            }
            public void Box(int paint,Vector3 at,Vector3 size,Quaternion pose)
            {
                Vector3 C(float x,float y,float z)=>at+pose*Vector3.Scale(size,new Vector3(x*.5f,y*.5f,z*.5f));
                var a=C(-1,-1,-1);var b=C(1,-1,-1);var c=C(1,-1,1);var d=C(-1,-1,1);
                var e=C(-1,1,-1);var f=C(1,1,-1);var g=C(1,1,1);var h=C(-1,1,1);
                Face(paint,a,e,f,b,.9f);Face(paint,c,g,h,d,.9f);
                Face(paint,a,d,h,e,.9f);Face(paint,b,f,g,c,.9f);
                Face(paint,e,h,g,f,.9f);Face(paint,a,b,c,d,.9f);
            }
            public Mesh Finish(string name)
            {
                var mesh=new Mesh{name=name,subMeshCount=triangles.Length};mesh.SetVertices(positions);mesh.SetUVs(0,uv);
                for(int i=0;i<triangles.Length;i++)mesh.SetTriangles(triangles[i],i,false);
                mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
            }
        }
        Mesh GasStationFascia(float span,float left,float right)
        {
            if(gasFasciaMesh)return gasFasciaMesh;
            var m=new GasStopMesh(4);
            void Box(int p,float x,float y,float z,float w,float h,float d)
                =>m.Box(p,new Vector3(x,y,z),new Vector3(w,h,d),Quaternion.identity);
            // The roof and its supports stop well above the real entry route:
            // no forecourt posts added to any walkable ground.
            Box(0,0,2.60f,-.665f,span,.17f,1.33f);
            Box(1,0,2.63f,-1.33f,span,.26f,.09f);
            Box(2,0,2.51f,-1.383f,span-.035f,.023f,.017f);
            foreach(float x in new[]{left,right})
            {
                Box(0,x,2.44f,-.06f,.14f,.24f,.135f);
                var a=new Vector3(x,2.35f,-.082f);var b=new Vector3(x,2.53f,-.75f);
                m.Box(0,(a+b)*.5f,new Vector3(.056f,.056f,Vector3.Distance(a,b)),Quaternion.LookRotation(b-a));
                // Old underside fixture, deliberately a dull face with no light.
                Box(0,x,2.487f,-.69f,.91f,.058f,.135f);
                Box(2,x,2.453f,-.69f,.74f,.013f,.086f);
                // Stripped original-shaped oil dispenser case, wall-mounted
                // behind the existing physical frontage clearance. No hose,
                // usable control, resource or forward ground-standing plinth.
                bool east=x>0;
                Box(0,x,.85f,-.147f,.76f,1.48f,.143f);
                Box(1,x,1.03f,-.233f,.64f,1.035f,.045f);
                Box(0,x,1.62f,-.208f,.68f,.115f,.124f);
                Box(3,x,1.365f,-.265f,.475f,.28f,.027f);
                Box(2,x,1.399f,-.283f,.34f,.09f,.009f);
                Box(3,x+(east?.11f:-.17f),1.40f,-.29f,.10f,.096f,.008f);
                Box(3,x,.746f,-.259f,.44f,.32f,.026f);
                // Diagonal remnants of shut-off tape; no new keypad/display.
                m.Box(2,new Vector3(x,.933f,-.279f),new Vector3(east?.22f:.49f,.04f,.009f),
                    Quaternion.Euler(0,0,east?-13:16));
            }
            return gasFasciaMesh=m.Finish("Original Gas station fascia and out-of-service cabinets");
        }
        Mesh GasStationApron(Parcel lot,float doorZ)
        {
            if(gasApronMesh)return gasApronMesh;
            var m=new GasStopMesh(1);
            Vector3 Ground(float x,float z)
            {
                // Project low paint only onto the existing terrain; neither
                // loading a floor nor changing power adds a raised pad.
                return new Vector3(x,Footing(lot.x+x,doorZ+z).y-Elevation+.0055f,z);
            }
            void Paint(float left,float right,float back,float front,float ragged)
            {
                m.Face(0,Ground(left,back),Ground(left+ragged,front),Ground(right,front),Ground(right-ragged,back),4);
            }
            // Remnants of two old lane edges flank the central door approach.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.45f;
                Paint(x-.034f,x+.034f,-2.4f,-1.85f,.009f);
                Paint(x-.034f,x+.026f,-3.27f,-2.58f,.015f);
                float left=side<0?-2.18f:1.58f,right=side<0?-1.55f:2.22f;
                Paint(left,right,-1.83f,-1.77f,.032f);
            }
            return gasApronMesh=m.Finish("Faded Gas station forecourt paint");
        }
        void DressGasStation(Chunk c)
        {
            var h=c.parcel;
            if(!GasStopAppearance.TryFront(h,out var door,out var left,out var right))return;
            float span=Mathf.Min(h.w*2-.45f,7.14f);
            var root=c.grounds=new GameObject("Gas station roadside frontage").transform;
            root.position=new Vector3(h.x,.016f,door.Z);c.facade.Add(root);
            void Part(string name,Mesh mesh,Vector3 offset,bool shadow,params Material[] materials)
            {
                var o=new GameObject(name);o.transform.SetParent(root,false);o.transform.localPosition=offset;
                o.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=o.AddComponent<MeshRenderer>();renderer.sharedMaterials=materials;
                if(!shadow)renderer.shadowCastingMode=ShadowCastingMode.Off;
            }
            Part("Canopy and stripped fuel cabinets",GasStationFascia(span,left.x-h.x,right.x-h.x),Vector3.zero,true,
                art.GasStopFinish(0),art.GasStopFinish(1),art.GasStopFinish(2),art.GasStopFinish(3));
            Part("Abraded forecourt edge paint",GasStationApron(h,door.Z),new Vector3(0,-.016f,0),false,art.GasStopFinish(4));
            var sign=new GameObject("Faded MARKET ROW FUEL letters").AddComponent<TextMesh>();
            sign.transform.SetParent(root,false);sign.transform.localPosition=new Vector3(0,2.646f,-1.384f);
            sign.anchor=TextAnchor.MiddleCenter;sign.alignment=TextAlignment.Center;
            sign.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            sign.GetComponent<MeshRenderer>().sharedMaterial=sign.font.material;
            sign.fontStyle=FontStyle.Bold;sign.fontSize=64;sign.characterSize=.043f;
            sign.text="MARKET ROW  FUEL";sign.color=Tint(0xc4baa3);
        }
        void FreeGasStation()
        {
            if(gasFasciaMesh)Destroy(gasFasciaMesh);
            if(gasApronMesh)Destroy(gasApronMesh);
        }
    }
}
