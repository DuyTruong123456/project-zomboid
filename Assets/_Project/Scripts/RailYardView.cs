using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void RailYardDesign(Chunk c)
        {
            var h=c.parcel;var root=new GameObject("Sawtooth freight yard").transform;c.grounds=root;
            var ballast=RainMaterial("Rail ballast gravel",0x625c51,.10f);
            var timber=RainMaterial("Rail weathered ties",0x514235,.15f);
            var steel=RainMaterial("Rail steel",0x6e7473,.46f);
            var rust=RainMaterial("Oxidized freight car",0x8a4835,.18f);
            var dark=RainMaterial("Rail running gear",0x252a2b,.31f);
            var safety=RainMaterial("Rail maintenance yellow",0xbfa350,.2f);
            var cargo=RainMaterial("Freight crates",0x8e7654,.13f);
            Transform Part(string name,PrimitiveType kind,float x,float y,float z,float w,float height,float depth,Material m,
                Quaternion rotation=default)
            {
                var o=GameObject.CreatePrimitive(kind);o.name=name;var t=o.transform;t.SetParent(root,false);
                t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,height,depth);
                t.localRotation=rotation==default?Quaternion.identity:rotation;
                var hit=o.GetComponent<Collider>();hit.enabled=false;Destroy(hit);o.GetComponent<Renderer>().sharedMaterial=m;return t;
            }
            foreach(float x in new[]{RailYard.TrackX,RailYard.Track2X})
            {
                Part("Ballast track bed",PrimitiveType.Cube,x,-.08f,RailYard.Z,2.80f,.11f,34.0f,ballast);
                for(int n=0;n<43;n++)Part("Timber sleeper",PrimitiveType.Cube,x,-.022f,RailYard.Z-16.8f+n*.8f,
                    2.45f,.105f,.22f,timber);
                foreach(int side in new[]{-1,1})
                {
                    Part("Steel rail",PrimitiveType.Cube,x+side*.69f,.045f,RailYard.Z,.095f,.105f,34.0f,steel);
                    Part("Rail end cap",PrimitiveType.Cube,x+side*.69f,.10f,141.0f,.19f,.22f,.48f,steel);
                }
                Part("Buffer stop",PrimitiveType.Cube,x,.48f,141.0f,1.7f,.23f,.27f,safety);
                for(int j=-1;j<=1;j+=2)Part("Buffer support",PrimitiveType.Cube,x+j*.56f,.31f,141.0f,.14f,.64f,.33f,timber);
            }
            float rx=RailYard.TrackX,rz=RailYard.WagonZ;
            Part("Abandoned boxcar chassis",PrimitiveType.Cube,rx,.48f,rz,2.58f,.31f,7.72f,dark);
            Part("Boxcar side panels",PrimitiveType.Cube,rx,1.47f,rz,2.56f,1.75f,7.48f,rust);
            Part("Boxcar riveted roof",PrimitiveType.Cube,rx,2.42f,rz,2.73f,.18f,7.62f,dark);
            foreach(int side in new[]{-1,1})
            {
                for(int n=0;n<10;n++)Part("Boxcar reinforcing rib",PrimitiveType.Cube,rx+side*1.30f,1.48f,rz-3.4f+n*.76f,
                    .085f,1.71f,.11f,dark);
                Part("Boxcar sliding door",PrimitiveType.Cube,rx+side*1.34f,1.48f,rz,.075f,1.66f,2.13f,timber);
                for(int j=0;j<4;j++)
                    Part("Boxcar wheel",PrimitiveType.Cylinder,rx+side*.76f,.34f,rz-2.8f+j*1.85f,.62f,.105f,.62f,dark,Quaternion.Euler(0,0,90));
            }
            float tx=RailYard.Track2X,tz=RailYard.TrolleyZ;
            Part("Maintenance flat trolley",PrimitiveType.Cube,tx,.40f,tz,2.15f,.24f,3.32f,safety);
            foreach(int side in new[]{-1,1})for(int j=0;j<2;j++)
                Part("Trolley wheel",PrimitiveType.Cylinder,tx+side*.70f,.24f,tz+(j*2-1)*.95f,.42f,.10f,.42f,dark,Quaternion.Euler(0,0,90));
            Part("Crated maintenance parts",PrimitiveType.Cube,tx-.45f,.79f,tz-.62f,.72f,.58f,.92f,cargo);
            Part("Crated spare tools",PrimitiveType.Cube,tx+.44f,.72f,tz+.56f,.82f,.43f,.85f,cargo);
            Part("Freight signal mast",PrimitiveType.Cube,RailYard.MastX,1.12f,RailYard.MastZ,.14f,2.25f,.15f,dark);
            Part("Signal housing",PrimitiveType.Cube,RailYard.MastX,2.1f,RailYard.MastZ,.35f,.52f,.23f,steel);
            c.railLens=Part("Freight signal lens",PrimitiveType.Sphere,RailYard.MastX,2.12f,RailYard.MastZ-.14f,.23f,.23f,.10f,Enamel(0x7e3731));
            c.railLamp=Bulb("Rail yard indication",new Vector3(RailYard.MastX,2.12f,RailYard.MastZ-.18f),Tint(0xf03d2e),5,0);
            c.railLamp.transform.SetParent(root,true);
            Part("Freight sign board",PrimitiveType.Cube,h.x,2.0f,h.z-h.d-.16f,3.8f,.42f,.12f,dark);
            var words=new GameObject("SAWTOOTH FREIGHT").AddComponent<TextMesh>();words.transform.SetParent(root,false);
            words.transform.localPosition=new Vector3(h.x,2.0f,h.z-h.d-.228f);words.anchor=TextAnchor.MiddleCenter;words.alignment=TextAlignment.Center;
            words.fontSize=56;words.characterSize=.082f;words.text="SAWTOOTH FREIGHT";words.color=Tint(0xece2cd);
            words.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
        void RailYardScene(Chunk c)
        {
            if(!c.railLamp)return;
            bool powered=c.parcel.Power,green=game.SignalLive;
            int color=green?0x64ce79:0xee4e35;
            c.railLens.GetComponent<Renderer>().sharedMaterial=Enamel(powered?color:0x6e443c,powered);
            c.railLamp.enabled=powered;c.railLamp.color=Tint(color);
            c.railLamp.intensity=powered?(green?2.65f:2.85f+.34f*Mathf.Sin(clock*7)):0;
        }
    }
}
