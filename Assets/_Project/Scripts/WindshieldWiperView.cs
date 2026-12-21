using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class WiperRig
        {
            public Transform root;
            public readonly Transform[] arms=new Transform[2];
            public float elapsed,angle=WindshieldWiperAppearance.Park;
        }
        void BuildWipers(CarRig car,Vehicle v)
        {
            if(!WindshieldWiperAppearance.Supports(v))return;
            // Actual front top face of the glass loft: sections 2/3,
            // vertices 4/5 are the right/left upper edges per section.
            var vertices=car.glass.GetComponent<MeshFilter>().sharedMesh.vertices;
            if(vertices.Length!=32)return;
            var top=(vertices[20]+vertices[21])*.5f;var bottom=(vertices[28]+vertices[29])*.5f;
            var axis=(top-bottom).normalized;
            var normal=Vector3.Cross(Vector3.right,axis).normalized;
            float width=Mathf.Min(vertices[20].x,vertices[28].x);
            if(width<.615f||Vector3.Distance(top,bottom)<.70f||normal.y<=0||normal.z<=0)return;
            var root=new GameObject("Windshield twin wipers").transform;
            root.SetParent(car.glass,false);root.localPosition=bottom+normal*.016f;
            root.localRotation=Quaternion.LookRotation(normal,axis);
            var rig=car.wipers=new WiperRig{root=root};
            void Part(Transform p,string name,float y,float w,float length,float thickness,int tint)
            {
                var go=VisualMesh("Cube");go.name=name;go.transform.SetParent(p,false);
                go.transform.localPosition=new Vector3(0,y,0);go.transform.localScale=new Vector3(w,length,thickness);
                var render=go.GetComponent<MeshRenderer>();render.sharedMaterial=Enamel(tint);render.shadowCastingMode=ShadowCastingMode.Off;
            }
            for(int i=0;i<2;i++)
            {
                var arm=rig.arms[i]=new GameObject("Windshield wiper pivot").transform;
                arm.SetParent(root,false);arm.localPosition=new Vector3(WindshieldWiperAppearance.Side(i),WindshieldWiperAppearance.PivotHeight,0);
                arm.localRotation=Quaternion.Euler(0,0,WindshieldWiperAppearance.Park);
                Part(arm,"Weathered pivot cap",0,.046f,.046f,.022f,0x343a39);
                Part(arm,"Painted wiper arm",WindshieldWiperAppearance.InnerArm*.5f,.018f,WindshieldWiperAppearance.InnerArm,.016f,0x393e3b);
                Part(arm,"Rubber wiper blade",(WindshieldWiperAppearance.BladeFrom+WindshieldWiperAppearance.BladeTo)*.5f,.025f,WindshieldWiperAppearance.BladeTo-WindshieldWiperAppearance.BladeFrom,.019f,0x18191b);
            }
            root.gameObject.SetActive(WindshieldWiperAppearance.Visible(v));
        }
        void UpdateWipers(CarRig car,Vehicle v,float dt)
        {
            var rig=car.wipers;if(rig==null)return;
            bool visible=WindshieldWiperAppearance.Visible(v)&&car.glass.gameObject.activeSelf;
            if(rig.root.gameObject.activeSelf!=visible)rig.root.gameObject.SetActive(visible);
            bool sweep=visible&&WindshieldWiperAppearance.Sweep(v,game.Raining,game.Car==v,economy||prefs.quietCamera);
            rig.elapsed=sweep?(rig.elapsed+Mathf.Clamp(dt,0,.10f))%WindshieldWiperAppearance.Cycle:0;
            float next=sweep?WindshieldWiperAppearance.Angle(rig.elapsed):WindshieldWiperAppearance.Park;
            if(next==rig.angle)return;
            rig.angle=next;
            var q=Quaternion.Euler(0,0,next);
            rig.arms[0].localRotation=q;rig.arms[1].localRotation=q;
        }
    }
}
