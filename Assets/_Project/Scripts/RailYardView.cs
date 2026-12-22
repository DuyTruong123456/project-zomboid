using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void RailYardDesign(Chunk c)
        {
            var h=c.parcel;var root=new GameObject("Sawtooth freight yard").transform;c.grounds=root;
            var timber=RainMaterial("Rail weathered ties",0x514235,.15f);
            var steel=RainMaterial("Rail steel",0x6e7473,.46f);
            var dark=RainMaterial("Rail running gear",0x252a2b,.31f);
            var safety=RainMaterial("Rail maintenance yellow",0xbfa350,.2f);
            Transform Part(string name,PrimitiveType kind,float x,float y,float z,float w,float height,float depth,Material m,
                Quaternion rotation=default)
            {
                var o=GameObject.CreatePrimitive(kind);o.name=name;var t=o.transform;t.SetParent(root,false);
                t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,height,depth);
                t.localRotation=rotation==default?Quaternion.identity:rotation;
                var hit=o.GetComponent<Collider>();hit.enabled=false;Destroy(hit);o.GetComponent<Renderer>().sharedMaterial=m;return t;
            }
            // The authored visual envelopes match the existing collision blocks;
            // track/ballast are scenery, so the original walkable grade is preserved.
            Transform Stock(string model,string label,float x,float y,float z)
            {
                var t=art.Place(model,new Vector3(x,y,z));
                t.SetParent(root,true);t.name=label;return t;
            }
            const float trackBase=-.02f,railHead=.35f;
            foreach(float x in new[]{RailYard.TrackX,RailYard.Track2X})
            {
                Stock("SawtoothTrackSection","Detailed ballast and sleepers",x,trackBase,RailYard.Z);
                foreach(int side in new[]{-1,1})
                    Part("Rail end cap",PrimitiveType.Cube,x+side*.69f,railHead,141.0f,.19f,.22f,.48f,steel);
                Part("Buffer stop",PrimitiveType.Cube,x,.56f,141.0f,1.7f,.23f,.27f,safety);
                for(int j=-1;j<=1;j+=2)Part("Buffer support",PrimitiveType.Cube,x+j*.56f,.35f,141.0f,.14f,.70f,.33f,timber);
            }
            Stock("SawtoothFreightBoxcar","Abandoned boxcar chassis",RailYard.TrackX,railHead,RailYard.WagonZ);
            Stock("SawtoothMaintenanceTrolley","Maintenance flat trolley",RailYard.Track2X,railHead,RailYard.TrolleyZ);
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
