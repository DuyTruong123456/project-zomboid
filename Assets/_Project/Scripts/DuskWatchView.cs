using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void DuskWatchDesign(Chunk c)
        {
            var h=c.parcel;
            float x=h.x+1.28f,z=h.z-h.d-.4f;
            var top=new GameObject("Last Light porch chime");
            c.grounds=top.transform;
            var frame=RainMaterial("Greyed porch frame",0x524c43,.11f);
            var copper=RainMaterial("Weathered chime copper",0x937652,.66f);
            var glass=RainMaterial("Last Light lamp glass",0xf2a64e,.26f);
            Transform Part(string name,float cx,float y,float cz,float w,float height,float length,Material mat,
                PrimitiveType shape=PrimitiveType.Cube)
            {
                var o=GameObject.CreatePrimitive(shape);o.name=name;o.transform.SetParent(top.transform,false);
                o.transform.localPosition=new Vector3(cx,y,cz);o.transform.localScale=new Vector3(w,height,length);
                var hit=o.GetComponent<Collider>();hit.enabled=false;Destroy(hit);
                o.GetComponent<MeshRenderer>().sharedMaterial=mat;return o.transform;
            }
            Part("Chime mount",x,2.12f,z+.13f,.36f,.06f,.38f,frame);
            var chime=new GameObject("Wind chime tubes").transform;
            chime.SetParent(top.transform,false);chime.localPosition=new Vector3(x,2.08f,z);
            Part("Chime disc",x,2.08f,z,.27f,.028f,.20f,copper);
            for(int i=0;i<5;i++)
            {
                float height=.09f+i*.025f;
                var t=Part("Copper chime tube",x+(i-2)*.045f,1.94f-height*.29f,z+(i%2)*.067f,.024f,height,.024f,copper,PrimitiveType.Cylinder);
                t.SetParent(chime,true);
            }
            c.chime=chime;
            Part("Lantern base",x+.8f,1.68f,z+.13f,.23f,.06f,.11f,frame);
            Part("Weathered lamp glass",x+.81f,1.78f,z+.145f,.135f,.225f,.11f,glass);
            Part("Lantern hood",x+.80f,1.90f,z+.14f,.24f,.06f,.18f,frame);
            var lamp=Bulb("Last Light porch lamp",new Vector3(x+.81f,1.79f,z+.03f),Tint(0xffa258),5.8f,0);
            lamp.transform.SetParent(top.transform,true);c.watchLamp=lamp;
        }

        void DuskWatchScene(Chunk c)
        {
            if(c.watchLamp==null)return;
            bool glow=game.DuskWatchSupplies&&(game.Night||game.Phase=="DUSK");
            c.watchLamp.enabled=glow;
            if(glow)c.watchLamp.intensity=2.9f*(.94f+.06f*Mathf.Sin(clock*7.8f));
            if(c.chime)c.chime.localRotation=Quaternion.Euler(0,0,game.DuskWatchClattering?Mathf.Sin(clock*3.45f)*6.1f:0);
        }
    }
}

