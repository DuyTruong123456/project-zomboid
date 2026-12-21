using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class CollectorRig
        {
            public Transform fill;
            public float last=-1;
        }
        readonly CollectorRig[] yardCollectors=new CollectorRig[90];
        Mesh collectorFunnelMesh;
        void CollectorFunnel(Transform root,float x,float y,float z,float tilt)
        {
            if(!collectorFunnelMesh)
            {
                const int sides=16;
                var points=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
                // Interior bowl, rolled rim, and separate exterior skin.
                var radii=new[]{.095f,.39f,.422f,.408f,.095f};
                var heights=new[]{0,.22f,.226f,.192f,-.025f};
                for(int ring=0;ring<radii.Length;ring++)for(int j=0;j<=sides;j++)
                {
                    float a=j*2*Mathf.PI/sides;
                    points.Add(new Vector3(Mathf.Cos(a)*radii[ring],heights[ring],Mathf.Sin(a)*radii[ring]));
                    uv.Add(new Vector2(j/(float)sides*2,ring*.22f));
                    if(ring>0&&j<sides)
                    {
                        int b=(ring-1)*(sides+1)+j,c=b+sides+1;
                        tri.AddRange(new[]{b,b+1,c,b+1,c+1,c});
                    }
                }
                collectorFunnelMesh=new Mesh{name="Shared weathered collector funnel"};
                collectorFunnelMesh.SetVertices(points);collectorFunnelMesh.SetUVs(0,uv);collectorFunnelMesh.SetTriangles(tri,0);
                collectorFunnelMesh.RecalculateNormals();collectorFunnelMesh.RecalculateTangents();collectorFunnelMesh.RecalculateBounds();
            }
            var go=new GameObject("Fitted metal rain catchment");var t=go.transform;t.SetParent(root,false);
            t.localPosition=new Vector3(x,y,z);t.localRotation=Quaternion.Euler(0,0,tilt);
            go.AddComponent<MeshFilter>().sharedMesh=collectorFunnelMesh;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=art.CollectorHardware;r.shadowCastingMode=ShadowCastingMode.Off;
        }
        CollectorRig BuildCollector(Transform root,Installation site,bool functional)
        {
            YardProp(root,"Barrel_01",0,0,0,.82f,.82f,1);
            float tilt=site.hp/site.MaxHealth<.36f?-8:site.hp/site.MaxHealth<.76f?-3:0;
            CollectorFunnel(root,0,1,0,tilt);
            Transform Part(string name,string shape,Vector3 at,Vector3 size,int color,bool textured=false)
            {
                var go=VisualMesh(shape);go.name=name;var t=go.transform;t.SetParent(root,false);
                t.localPosition=at;t.localScale=size;
                var r=go.GetComponent<MeshRenderer>();r.sharedMaterial=textured?art.CollectorHardware:Enamel(color);
                r.shadowCastingMode=ShadowCastingMode.Off;return t;
            }
            Part("Recessed intake strainer","Cylinder",new Vector3(0,1.005f,0),new Vector3(.18f,.012f,.18f),0x353b37);
            Part("Fitted spigot neck","Cube",new Vector3(-.14f,.22f,-.425f),new Vector3(.07f,.055f,.16f),0x543a24,true);
            Part("Spigot turn tab","Cube",new Vector3(-.14f,.263f,-.467f),new Vector3(.13f,.033f,.047f),0x735843);
            Part("Raw tank sight gauge frame","Cube",new Vector3(.33f,.50f,-.344f),new Vector3(.106f,.62f,.046f),0x394341);
            Part("Sight gauge pale backing","Cube",new Vector3(.33f,.50f,-.372f),new Vector3(.071f,.57f,.013f),0x9c9c83);
            if(!functional)return null;
            var fill=Part("Actual shared raw tank fill","Cube",new Vector3(.33f,.22f,-.385f),new Vector3(.059f,.005f,.012f),0x466b62);
            fill.gameObject.SetActive(false);return new CollectorRig{fill=fill};
        }
        static void UpdateCollector(CollectorRig rig,Settlement owner,bool shown)
        {
            if(rig==null||!rig.fill||!shown)return;
            float value=CollectorAppearance.Fill(owner);
            if(rig.last==value)return;
            rig.last=value;
            if(rig.fill.gameObject.activeSelf!=(value>0))rig.fill.gameObject.SetActive(value>0);
            var size=rig.fill.localScale;size.y=CollectorAppearance.GaugeHeight*value;rig.fill.localScale=size;
            var at=rig.fill.localPosition;at.y=CollectorAppearance.GaugeBottom+size.y*.5f;rig.fill.localPosition=at;
        }
    }
}
