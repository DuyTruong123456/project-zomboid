using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class RecoveryMarkerRig
        {
            public Transform root;public Renderer lens;
            public RecoveryMarkerState state=RecoveryMarkerState.Absent;
            public float nextCheck;
        }
        void DressRecoveryMarker(Chunk c)
        {
            if(!c.detailed||!RecoveryMarkerAppearance.Supported(c.parcel))return;
            var h=c.parcel;int i=RecoveryMarkerAppearance.WallIndex(h);
            if(i<0||i>=c.walls.Count)return;
            var wall=c.walls[i];var segment=h.walls[i];
            var renderers=wall.GetComponentsInChildren<Renderer>();
            if(renderers.Length==0)return;
            Bounds bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            var root=new GameObject(h.id==Parcel.Mercy?"Recovered clinic service marker":"Municipal pump service marker").transform;
            // Actual façade wall, not on a claimed doorway or fragile aperture.
            root.position=new Vector3(segment.x,h.Elevation+1.29f,bounds.min.z-.025f);
            root.SetParent(wall,true);
            float width=Mathf.Min(.72f,segment.w*.72f);
            Renderer Piece(string label,float x,float y,float z,float w,float height,int color)
            {
                var go=VisualMesh("Cube");go.name=label;
                var t=go.transform;
                // Hold fixed world dimensions despite pooled wall scale.
                t.position=root.position+new Vector3(x*width,y,z);
                t.localScale=new Vector3(w*width,height,.024f);t.SetParent(root,true);
                var r=go.GetComponent<Renderer>();r.sharedMaterial=DecayFinish(color);r.shadowCastingMode=ShadowCastingMode.Off;return r;
            }
            Piece("Reclaimed painted metal",0,0,0,1,.43f,0x484b43);
            Piece("Faded service inset",0,.018f,-.016f,.92f,.34f,0xa39d83);
            if(h.id==Parcel.Mercy)
            {
                // Muted pale-green first-aid emblem, no protected red cross.
                Piece("Care emblem upright",-.22f,.028f,-.032f,.13f,.24f,0x55776b);
                Piece("Care emblem crossbar",-.22f,.028f,-.047f,.36f,.09f,0x55776b);
            }
            else
            {
                // Three old blue water lines, not an actual interactive control.
                for(int k=0;k<3;k++)Piece("Water service stripe",-.21f,.105f-k*.075f,-.032f,.37f,.029f,0x4b7077);
            }
            Piece("Indicator bezel",.25f,.017f,-.032f,.28f,.19f,0x3b413a);
            var lens=Piece("Service indicator (visual)",.25f,.017f,-.047f,.19f,.124f,0x474d43);
            c.recoveryMarker=new RecoveryMarkerRig{root=root,lens=lens};
            root.gameObject.SetActive(false);
            UpdateRecoveryMarker(c,true);
        }
        void UpdateRecoveryMarker(Chunk c,bool force=false)
        {
            var mark=c.recoveryMarker;if(mark==null||!mark.root)return;
            // Existing gates may inspect workers and hostiles. Sample only
            // twice per second, for the two known detailed landmarks.
            if(!force&&Time.unscaledTime<mark.nextCheck)return;
            mark.nextCheck=Time.unscaledTime+.5f;
            var next=RecoveryMarkerAppearance.Status(game,c.parcel);
            if(next==mark.state)return;
            mark.state=next;mark.root.gameObject.SetActive(next!=RecoveryMarkerState.Absent);
            mark.lens.sharedMaterial=next switch {
                RecoveryMarkerState.ServiceReady=>Enamel(0x79cca1,true),
                RecoveryMarkerState.PoweredWaiting=>Enamel(0xd5a659,true),
                _=>DecayFinish(0x474d43)};
        }
        void ReleaseRecoveryMarker(Chunk c)
        {
            var mark=c.recoveryMarker;if(mark==null)return;
            if(mark.root){mark.root.gameObject.SetActive(false);Destroy(mark.root.gameObject);}
            c.recoveryMarker=null;
        }
    }
}
