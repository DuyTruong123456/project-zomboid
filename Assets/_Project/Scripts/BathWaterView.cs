using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Explicit, unit-diameter planar surface. The built-in cylinder's
        // imported dimensions/pivot are not a safe assumption for a shallow
        // liquid overlay: the actual first native capture showed a visible
        // patch extending outside the hollow ceramic.
        static Mesh BathResidueDisc()
        {
            const int sides=40;
            var v=new Vector3[sides+1];var uv=new Vector2[sides+1];var normals=new Vector3[sides+1];
            var triangles=new int[sides*3];uv[0]=new Vector2(.5f,.5f);normals[0]=Vector3.up;
            for(int i=0;i<sides;i++)
            {
                float a=i*Mathf.PI*2/sides;
                v[i+1]=new Vector3(.5f*Mathf.Cos(a),0,.5f*Mathf.Sin(a));
                uv[i+1]=new Vector2(v[i+1].x+.5f,v[i+1].z+.5f);normals[i+1]=Vector3.up;
                triangles[i*3]=0;triangles[i*3+1]=(i+1)%sides+1;triangles[i*3+2]=i+1;
            }
            var mesh=new Mesh{name="Contained bath residue disc"};mesh.vertices=v;mesh.uv=uv;mesh.normals=normals;mesh.triangles=triangles;
            mesh.RecalculateBounds();return mesh;
        }
        void UpdateBathWater(Prop p)
        {
            int n=BathWater.Remaining(p.o);bool recessed=p.model.name.StartsWith("ResidenceBathtub.");
            if(n>0&&p.bathWater==null)
            {
                // Existing Bath mesh: 1.54 x .61 inset top at local y=.51
                // with .024 thickness. A shallow murky residue overlays that
                // actual fixture top, not a standing water/collision volume.
                GameObject go;
                if(recessed)
                {
                    go=new GameObject("Contained bath residue");
                    go.AddComponent<MeshFilter>().sharedMesh=BathResidueDisc();go.AddComponent<MeshRenderer>();
                }
                else go=VisualMesh("Cube");
                go.name="Recoverable raw bathwater";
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
            var mesh=p.bathWater.GetComponent<MeshFilter>().sharedMesh;
            if(mesh&&mesh.name=="Contained bath residue disc")Destroy(mesh);
            p.bathWater.gameObject.SetActive(false);p.bathWater.SetParent(null,true);Destroy(p.bathWater.gameObject);p.bathWater=null;
        }
    }
}
