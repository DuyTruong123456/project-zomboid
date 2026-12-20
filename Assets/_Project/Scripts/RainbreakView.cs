using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Material[] rainFinishes;
        Material RainMaterial(string name,int color,float smooth)
        {
            if(rainFinishes!=null)
                foreach(var m in rainFinishes)if(m!=null && m.name==name)return m;
            var made=WoodlandFinish(name,color,smooth);
            int n=rainFinishes?.Length??0;
            System.Array.Resize(ref rainFinishes,n+1);rainFinishes[n]=made;return made;
        }
        void RainbreakDesign(Chunk c)
        {
            var top=new GameObject("Rainbreak turnout");
            c.grounds=top.transform;
            var h=c.parcel;
            var finish=RainMaterial("Rainbreak timber",0x625447,.10f);
            var canvas=RainMaterial("Crinkled rainbreak canvas",0x4e6054,.31f);
            var iron=RainMaterial("Rainbreak metal",0x393e39,.46f);
            var bulb=RainMaterial("Trail-crew lantern glass",0xe0a853,.24f);
            Transform Beam(string name,float x,float y,float z,float w,float d,float length,
                Material mat,float tilt=0)
            {
                var box=GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name=name;var t=box.transform;t.SetParent(top.transform,false);
                t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,d,length);
                t.localRotation=Quaternion.Euler(tilt,0,0);
                var hit=box.GetComponent<Collider>();hit.enabled=false;Destroy(hit);
                box.GetComponent<MeshRenderer>().sharedMaterial=mat;
                return t;
            }
            float wall=h.z-h.d;
            for(int side=-1;side<=1;side+=2)
            {
                Beam("Turnout post",h.x+side*2.19f,.99f,wall-2.36f,.15f,2.24f,.15f,finish);
                Beam("Awning side brace",h.x+side*2.15f,2.19f,wall-1.28f,.18f,.14f,2.61f,finish,-10);
            }
            Beam("Awning front rail",h.x,2.0f,wall-2.38f,4.54f,.14f,.13f,finish);
            for(int i=-2;i<=2;i++)
                Beam("Rain-slick tarp panel",h.x+i*.9f,2.21f+(i%2)*.014f,wall-1.23f,.91f,.038f,2.68f,canvas,-10);
            Beam("Tarp skirt",h.x,1.94f,wall-2.55f,4.53f,.18f,.05f,canvas);
            Beam("Milepost sign",h.x-1.08f,1.8f,wall-2.61f,1.96f,.26f,.06f,iron);
            var words=new GameObject("RAINBREAK TURNOUT").AddComponent<TextMesh>();
            words.transform.SetParent(top.transform,false);words.transform.localPosition=new Vector3(h.x-1.08f,1.8f,wall-2.65f);
            words.anchor=TextAnchor.MiddleCenter;words.alignment=TextAlignment.Center;words.fontSize=44;
            words.characterSize=.062f;words.text="RAINBREAK TURNOUT";words.color=Tint(0xe6e0bb);
            words.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
            Beam("Crew lantern arm",h.x+1.64f,1.82f,wall-2.43f,.48f,.065f,.062f,iron);
            Beam("Crew lantern glass",h.x+1.78f,1.63f,wall-2.46f,.18f,.27f,.17f,bulb);
            Beam("Crew lantern cage",h.x+1.78f,1.8f,wall-2.46f,.24f,.064f,.23f,iron);
            Beam("Crew lantern foot",h.x+1.78f,1.47f,wall-2.46f,.25f,.059f,.24f,iron);
            var lamp=Bulb("Trail-crew lamp",new Vector3(h.x+1.78f,1.64f,wall-2.48f),Tint(0xffb45e),5.6f,0);
            lamp.transform.SetParent(top.transform,true);c.rainLamp=lamp;
        }

        void RainbreakLamp(Chunk c)
        {
            if(c.rainLamp==null)return;
            bool glows=game.RainbreakSupplies && (game.Raining || game.Night);
            c.rainLamp.enabled=glows;
            if(glows)c.rainLamp.intensity=(game.Night?3.8f:2.35f)*(1+.045f*Mathf.Sin(clock*7));
        }
    }
}

