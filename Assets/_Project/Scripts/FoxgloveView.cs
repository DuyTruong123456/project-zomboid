using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        GameObject foxTent1,foxTent2,foxFly;
        void UpdateFoxglove()
        {
            bool At(float x,float z,float w,float d)=>game.level==0 && Mathf.Abs(game.X-x)<w && Mathf.Abs(game.Z-z)<d;
            if(foxTent1)foxTent1.SetActive(!At(Foxglove.TentX,Foxglove.TentZ,.98f,1.16f));
            if(foxTent2)foxTent2.SetActive(!At(Foxglove.Tent2X,Foxglove.Tent2Z,.98f,1.16f));
            if(foxFly)foxFly.SetActive(!At(Foxglove.TarpX,Foxglove.TarpZ,1.25f,1.10f));
        }
        void BuildFoxglove()
        {
            var parent=new GameObject("Foxglove campground").transform;parent.SetParent(reedwaterRoot,false);
            var canvas=WoodlandFinish("Camp faded olive canvas",0x53673e,.12f);
            var rust=WoodlandFinish("Camp russet canvas",0x895344,.16f);
            var tarp=WoodlandFinish("Camp rainfly",0x8b7954,.20f);
            if(canvas.HasProperty("_Cull"))canvas.SetInt("_Cull",0);if(rust.HasProperty("_Cull"))rust.SetInt("_Cull",0);
            var wood=WoodlandFinish("Camp rough posts",0x74614a);
            var earth=WoodlandFinish("Camp compacted dirt",0x9b8762);
            var stone=WoodlandFinish("Campfire stone",0x777568);
            var textColor=Tint(0xe8dcca);
            Transform Part(Transform root,string name,PrimitiveType kind,Vector3 pos,Vector3 scale,Material m,float yaw=0)
            {
                var obj=GameObject.CreatePrimitive(kind);obj.name=name;var t=obj.transform;t.SetParent(root,false);
                t.localPosition=pos;t.localScale=scale;t.localRotation=Quaternion.Euler(0,yaw,0);
                var hit=obj.GetComponent<Collider>();hit.enabled=false;Destroy(hit);obj.GetComponent<Renderer>().sharedMaterial=m;return t;
            }
            var campTrail=Part(parent,"Foxglove approach trail",PrimitiveType.Cube,new Vector3(-142.58f,-.076f,80.18f),
                new Vector3(1.92f,.014f,4.8f),earth,-10);
            foreach(var (x,z) in new[]{(Foxglove.TentX,Foxglove.TentZ),(Foxglove.Tent2X,Foxglove.Tent2Z)})
            {
                var t=new GameObject("Open A-frame camp tent").transform;t.SetParent(parent,false);t.localPosition=new Vector3(x,-.06f,z);
                var m=new Mesh{name="Tent canvas geometry"};
                m.vertices=new[]{new Vector3(-1.08f,0,-1.13f),new Vector3(1.08f,0,-1.13f),new Vector3(0,1.48f,-1.13f),
                    new Vector3(-1.08f,0,1.13f),new Vector3(1.08f,0,1.13f),new Vector3(0,1.48f,1.13f)};
                m.triangles=new[]{0,2,5,0,5,3,2,1,4,2,4,5,3,5,4};
                m.normals=new[]{new Vector3(-.81f,.59f,0),new Vector3(.81f,.59f,0),Vector3.up,new Vector3(-.72f,.51f,.42f),new Vector3(.72f,.51f,.42f),new Vector3(0,.71f,.71f)};m.RecalculateBounds();reedwaterMeshes.Add(m);
                var fabric=new GameObject("Weathered tent canvas");fabric.transform.SetParent(t,false);
                fabric.AddComponent<MeshFilter>().sharedMesh=m;fabric.AddComponent<MeshRenderer>().sharedMaterial=z==Foxglove.TentZ?canvas:rust;
                if(z==Foxglove.TentZ)foxTent1=fabric;else foxTent2=fabric;
                Part(t,"Tent ground sheet",PrimitiveType.Cube,new Vector3(0,.02f,0),new Vector3(1.98f,.04f,2.14f),wood);
                Part(t,"Tent sleeping mat",PrimitiveType.Cube,new Vector3(.12f,.062f,.07f),new Vector3(.72f,.10f,1.78f),tarp);
                Part(t,"Tent folded blanket",PrimitiveType.Cube,new Vector3(.12f,.133f,.42f),new Vector3(.66f,.052f,.83f),z==Foxglove.TentZ?canvas:rust);
                Part(t,"Tent pillow",PrimitiveType.Cube,new Vector3(.12f,.14f,.76f),new Vector3(.54f,.09f,.33f),earth);
                Part(t,"Ridge pole",PrimitiveType.Cube,new Vector3(0,1.43f,0),new Vector3(.065f,.065f,2.37f),wood);
            }
            var shelter=new GameObject("Foxglove rain tarp").transform;shelter.SetParent(parent,false);
            shelter.localPosition=new Vector3(Foxglove.TarpX,-.06f,Foxglove.TarpZ);
            foreach(int side in new[]{-1,1})foreach(int back in new[]{-1,1})
                Part(shelter,"Tarp pole",PrimitiveType.Cube,new Vector3(side*1.24f,.90f,back*1.03f),new Vector3(.14f,1.85f,.14f),wood);
            var cover=Part(shelter,"Rainfly canvas",PrimitiveType.Cube,new Vector3(0,1.86f,0),
                new Vector3(2.72f,.055f,2.40f),tarp);
            cover.localRotation=Quaternion.Euler(0,0,7);foxFly=cover.gameObject;
            var fire=new GameObject("Cold campfire ring").transform;fire.SetParent(parent,false);
            fire.localPosition=new Vector3(Foxglove.RingX,-.055f,Foxglove.RingZ);
            for(int i=0;i<9;i++)
            {
                float a=i*6.283185f/9;
                Part(fire,"Campfire basalt",PrimitiveType.Sphere,new Vector3(Mathf.Cos(a)*.43f,.095f,Mathf.Sin(a)*.43f),
                    new Vector3(.22f,.19f,.25f),stone);
            }
            for(int i=0;i<3;i++)
                Part(fire,"Cold firewood",PrimitiveType.Cube,new Vector3(0,.105f+i*.055f,0),new Vector3(.61f,.09f,.12f),wood,30+i*65);
            var sign=Part(parent,"Foxglove sign post",PrimitiveType.Cube,new Vector3(-143.9f,.75f,81.05f),
                new Vector3(.10f,1.54f,.10f),wood);
            Part(parent,"Foxglove camp sign",PrimitiveType.Cube,new Vector3(-143.9f,1.34f,81.05f),
                new Vector3(1.87f,.29f,.08f),wood);
            var tag=new GameObject("FOXGLOVE CAMP").AddComponent<TextMesh>();tag.transform.SetParent(parent,false);
            tag.transform.localPosition=new Vector3(-143.9f,1.34f,81.0f);tag.anchor=TextAnchor.MiddleCenter;tag.alignment=TextAlignment.Center;
            tag.fontSize=48;tag.characterSize=.064f;tag.text="FOXGLOVE CAMP";tag.color=textColor;
            tag.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
    }
}
