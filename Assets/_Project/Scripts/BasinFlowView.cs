using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class BasinFlowRig
        {
            public Transform root,ripple;
            public Transform[] droplets;
            public bool clinical,residence;
        }
        // Mount on authored Basin, not on unrelated water equipment. This is
        // purely the open tap's visual state; Fill controls real consumption.
        BasinFlowRig BuildBasinFlow(Transform model)
        {
            var root=new GameObject("Actual basin flow / visual only").transform;root.SetParent(model,false);
            var rig=new BasinFlowRig{root=root,clinical=model.name.StartsWith("MedicalWashBasin."),residence=model.name.StartsWith("ResidenceKitchenSink."),droplets=new Transform[BasinFlowAppearance.DropCount(economy)]};
            Transform Part(string name,string shape,Vector3 pos,Vector3 size,int color)
            {
                var obj=VisualMesh(shape);obj.name=name;var t=obj.transform;t.SetParent(root,false);
                t.localPosition=pos;t.localScale=size;
                var r=obj.GetComponent<Renderer>();r.sharedMaterial=Enamel(color);r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
                return t;
            }
            for(int i=0;i<rig.droplets.Length;i++)
                rig.droplets[i]=Part("Basin / falling water","Sphere",Vector3.zero,new Vector3(.019f,BasinFlowAppearance.DropHeight,.019f),i%2==0?0x93bec5:0x709da9);
            rig.ripple=Part("Basin / splash glint","Sphere",new Vector3(0,BasinFlowAppearance.Drain(rig.clinical,rig.residence),BasinFlowAppearance.SpoutZ(rig.clinical,rig.residence)),
                new Vector3(.05f,.009f,.035f),0x648c95);
            root.gameObject.SetActive(false);return rig;
        }
        void UpdateBasinFlow(Prop p)
        {
            bool flow=BasinFlowAppearance.Flowing(p.o,game);
            if(flow&&p.basinFlow==null)p.basinFlow=BuildBasinFlow(p.model);
            var rig=p.basinFlow;if(rig==null||!rig.root)return;
            if(rig.root.gameObject.activeSelf!=flow)rig.root.gameObject.SetActive(flow);
            if(!flow)return;
            for(int i=0;i<rig.droplets.Length;i++)
                rig.droplets[i].localPosition=new Vector3(0,BasinFlowAppearance.DropY(clock,i,rig.droplets.Length,prefs.quietCamera,rig.clinical,rig.residence),BasinFlowAppearance.SpoutZ(rig.clinical,rig.residence));
            float radius=BasinFlowAppearance.Ripple(clock,prefs.quietCamera);
            rig.ripple.localScale=new Vector3(radius,.009f,radius*.75f);
        }
        static void ReleaseBasinFlow(Prop p)
        {
            if(p.basinFlow==null)return;
            var root=p.basinFlow.root;
            if(root){root.gameObject.SetActive(false);root.SetParent(null,true);Destroy(root.gameObject);}
            p.basinFlow=null;
        }
    }
}
