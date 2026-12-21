using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class GutterFlowSlot
        {
            public ResidentialDrainRig source;
            public Transform outlet,gap;
        }
        readonly GutterFlowSlot[] gutterFlow=new GutterFlowSlot[GutterRunoffAppearance.FullCap];
        readonly ResidentialDrainRig[] gutterNear=new ResidentialDrainRig[GutterRunoffAppearance.FullCap];
        readonly float[] gutterDistances=new float[GutterRunoffAppearance.FullCap];
        Mesh gutterDropMesh;
        Material gutterDropMaterial;
        Transform gutterFlowRoot;
        void PrepareGutterFlow()
        {
            var shader=Resources.Load<Shader>("Art/Rain");if(!shader)return;
            gutterDropMaterial=new Material(shader){name="Existing rain • gutter droplets"};
            // Two crossed tapered ribbons; three broken alpha-gradient drops.
            // Every vertex is below its source and inside a fixed small envelope.
            var p=new Vector3[24];var colors=new Color32[24];var indices=new int[36];
            int at=0,tri=0;
            for(int plane=0;plane<2;plane++)for(int bead=0;bead<3;bead++)
            {
                float top=bead==0?0:bead==1?-.44f:-.79f;
                float bottom=bead==0?-.33f:bead==1?-.66f:-1f;
                var side=plane==0?Vector3.right:Vector3.forward;
                p[at]=Vector3.up*top-side*.32f;p[at+1]=Vector3.up*top+side*.32f;
                p[at+2]=Vector3.up*bottom+side*.11f;p[at+3]=Vector3.up*bottom-side*.11f;
                byte alpha=(byte)(bead==0?176:bead==1?138:103);
                colors[at]=colors[at+1]=new Color32(255,255,255,alpha);
                colors[at+2]=colors[at+3]=new Color32(255,255,255,36);
                indices[tri++]=at;indices[tri++]=at+1;indices[tri++]=at+2;
                indices[tri++]=at;indices[tri++]=at+2;indices[tri++]=at+3;at+=4;
            }
            gutterDropMesh=new Mesh{name="Shared broken gutter droplets",vertices=p,colors32=colors,triangles=indices};
            gutterDropMesh.RecalculateBounds();
            gutterFlowRoot=new GameObject("Residential rainwater runoff pool").transform;
            gutterFlowRoot.SetParent(terrainRoot,false);
            Transform Stream(string name)
            {
                var go=new GameObject(name);go.transform.SetParent(gutterFlowRoot,false);
                go.AddComponent<MeshFilter>().sharedMesh=gutterDropMesh;
                var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=gutterDropMaterial;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
                go.SetActive(false);return go.transform;
            }
            for(int i=0;i<gutterFlow.Length;i++)gutterFlow[i]=new GutterFlowSlot{outlet=Stream("Downpipe discharge"),gap=Stream("Broken gutter dripping")};
        }
        static void HideGutterSlot(GutterFlowSlot slot)
        {
            if(slot==null||slot.source==null)return;
            slot.source=null;slot.outlet.gameObject.SetActive(false);slot.gap.gameObject.SetActive(false);
        }
        void HideGutterRunoff(ResidentialDrainRig rig)
        {
            foreach(var slot in gutterFlow)if(slot?.source==rig)HideGutterSlot(slot);
            for(int i=0;i<gutterNear.Length;i++)if(gutterNear[i]==rig)gutterNear[i]=null;
        }
        void UpdateGutterRunoff()
        {
            if(!game.Raining||game.level!=0)
            {
                foreach(var slot in gutterFlow)HideGutterSlot(slot);
                System.Array.Clear(gutterNear,0,gutterNear.Length);
                return;
            }
            int cap=economy?GutterRunoffAppearance.EconomyCap:GutterRunoffAppearance.FullCap;
            for(int i=0;i<gutterNear.Length;i++){gutterNear[i]=null;gutterDistances[i]=float.PositiveInfinity;}
            foreach(var c in chunks.Values)
            {
                var rig=c.roofDrain;if(rig==null||!rig.root)continue;
                float x=rig.outlet.x-game.X,z=rig.outlet.z-game.Z,d=x*x+z*z;
                if(!GutterRunoffAppearance.Visible(true,rig.root.gameObject.activeInHierarchy,d))continue;
                for(int j=0;j<cap;j++)if(d<gutterDistances[j])
                {
                    for(int k=cap-1;k>j;k--){gutterNear[k]=gutterNear[k-1];gutterDistances[k]=gutterDistances[k-1];}
                    gutterNear[j]=rig;gutterDistances[j]=d;break;
                }
            }
            if(gutterNear[0]==null&&!gutterFlowRoot)return;
            if(!gutterFlowRoot)PrepareGutterFlow();
            if(!gutterFlowRoot)return;
            for(int i=0;i<gutterFlow.Length;i++)
            {
                var slot=gutterFlow[i];var rig=gutterNear[i];
                if(rig==null){HideGutterSlot(slot);continue;}
                slot.source=rig;var layout=rig.layout;
                float phase=clock*8.4f+rig.outlet.x*.83f;
                float pulse=prefs.quietCamera||economy?1:.89f+.10f*Mathf.Sin(phase);
                void Flow(Transform t,Vector3 at,float width,float length)
                {
                    t.position=at;t.localScale=new Vector3(width,length*pulse,width);
                    if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
                }
                Flow(slot.outlet,rig.outlet,layout.MissingShoe?.095f:.072f,GutterRunoffAppearance.OutletLength(layout));
                if(GutterRunoffAppearance.HasGap(layout))Flow(slot.gap,rig.gap,.068f,GutterRunoffAppearance.GapLength);
                else if(slot.gap.gameObject.activeSelf)slot.gap.gameObject.SetActive(false);
            }
        }
        void FreeGutterRunoff()
        {
            if(gutterFlowRoot)Destroy(gutterFlowRoot.gameObject);
            if(gutterDropMesh)Destroy(gutterDropMesh);
            if(gutterDropMaterial)Destroy(gutterDropMaterial);
            System.Array.Clear(gutterFlow,0,gutterFlow.Length);System.Array.Clear(gutterNear,0,gutterNear.Length);
        }
    }
}
