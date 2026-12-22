using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void UpdateBathWater(Prop p)
        {
            int n=BathWater.Remaining(p.o);bool recessed=p.model.name.StartsWith("ResidenceBathtub.");
            if(n>0&&p.bathWater==null)
            {
                // Existing Bath mesh: 1.54 x .61 inset top at local y=.51
                // with .024 thickness. A shallow murky residue overlays that
                // actual fixture top, not a standing water/collision volume.
                var go=VisualMesh(recessed?"Cylinder":"Cube");go.name="Recoverable raw bathwater";
                var t=p.bathWater=go.transform;t.SetParent(p.model,false);
                t.localPosition=new Vector3(0,BathWater.ResidueHeight(n,recessed),0);
                var r=go.GetComponent<Renderer>();r.sharedMaterial=RainMaterial("Murky residual bathwater",0x7d8068,.24f);
                r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            }
            if(!p.bathWater)return;
            p.bathWater.gameObject.SetActive(n>0&&!p.o.state.broken);
            if(n>0)
            {
                p.bathWater.localPosition=new Vector3(0,BathWater.ResidueHeight(n,recessed),0);
                p.bathWater.localScale=new Vector3(BathWater.ResidueWidth(n,BathWater.Capacity(p.o),recessed),recessed?.003f:.006f,recessed?.34f:.52f);
            }
        }
        static void ReleaseBathWater(Prop p)
        {
            if(!p.bathWater)return;
            p.bathWater.gameObject.SetActive(false);p.bathWater.SetParent(null,true);Destroy(p.bathWater.gameObject);p.bathWater=null;
        }
    }
}
