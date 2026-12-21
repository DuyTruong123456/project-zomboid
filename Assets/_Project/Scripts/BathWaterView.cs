using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void UpdateBathWater(Prop p)
        {
            int n=BathWater.Remaining(p.o);
            if(n>0&&p.bathWater==null)
            {
                // Existing Bath mesh: 1.54 x .61 inset top at local y=.51
                // with .024 thickness. A shallow murky residue overlays that
                // actual fixture top, not a standing water/collision volume.
                var go=VisualMesh("Cube");go.name="Recoverable raw bathwater";
                var t=p.bathWater=go.transform;t.SetParent(p.model,false);
                t.localPosition=new Vector3(0,.528f,0);
                var r=go.GetComponent<Renderer>();r.sharedMaterial=RainMaterial("Murky residual bathwater",0x7d8068,.24f);
                r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            }
            if(!p.bathWater)return;
            p.bathWater.gameObject.SetActive(n>0&&!p.o.state.broken);
            if(n>0)
                p.bathWater.localScale=new Vector3(.64f+.78f*n/Mathf.Max(1,BathWater.Capacity(p.o)),.006f,.52f);
        }
        static void ReleaseBathWater(Prop p)
        {
            if(!p.bathWater)return;
            p.bathWater.gameObject.SetActive(false);p.bathWater.SetParent(null,true);Destroy(p.bathWater.gameObject);p.bathWater=null;
        }
    }
}
