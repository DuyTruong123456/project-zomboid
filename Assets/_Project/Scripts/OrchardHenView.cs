using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class HenPenRig
        {
            public Transform bird,head,feed,water;
            public Transform[] eggs;
        }
        HenPenRig BuildHenPen(Transform orchard)
        {
            var root=new GameObject("Orchard hen pen").transform;root.SetParent(orchard,false);
            root.localPosition=new Vector3(OrchardHen.X,0,OrchardHen.Z);
            var wood=RainMaterial("Hen weathered timber",0x736047,.12f);
            var wire=RainMaterial("Hen dull wire",0x66675c,.23f);
            var earth=RainMaterial("Hen scratched earth",0x857752,.10f);
            var metal=RainMaterial("Hen basin metal",0x575d56,.30f);
            var straw=RainMaterial("Hen nest straw",0xa08d58,.08f);
            var feather=RainMaterial("Hen chest feathers",0xb28b60,.12f);
            var pale=RainMaterial("Hen wing feathers",0xddd0ad,.14f);
            var dark=RainMaterial("Hen tail feathers",0x66503b,.13f);
            var red=RainMaterial("Hen comb",0xa34438,.15f);
            var beak=RainMaterial("Hen beak and legs",0xc89b57,.18f);
            var eye=RainMaterial("Hen eye",0x242522,.31f);
            var egg=RainMaterial("Hen eggshell",0xf0e0c1,.19f);
            var water=RainMaterial("Hen basin water",0x698b94,.35f);
            var feed=RainMaterial("Hen fruit feed",0xa86b4c,.10f);
            Transform Joint(string name,Transform parent,Vector3 pos)
            {var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=pos;return t;}
            Transform Part(string name,Transform parent,PrimitiveType shape,Vector3 pos,Vector3 size,Material finish)
            {
                var o=GameObject.CreatePrimitive(shape);o.name=name;var t=o.transform;t.SetParent(parent,false);
                t.localPosition=pos;t.localScale=size;
                var col=o.GetComponent<Collider>();col.enabled=false;Destroy(col);
                var renderer=o.GetComponent<Renderer>();renderer.sharedMaterial=finish;renderer.shadowCastingMode=ShadowCastingMode.On;
                return t;
            }
            const float wall=OrchardHen.Half;
            Part("Hen scratched earth",root,PrimitiveType.Cube,new Vector3(0,.011f,0),new Vector3(2.38f,.022f,2.38f),earth);
            foreach(int side in new[]{-1,1})
            {
                for(int i=0;i<5;i++)
                {
                    float a=-wall+i*wall*.5f;
                    Part("Pen upright",root,PrimitiveType.Cube,new Vector3(side*wall,.39f,a),new Vector3(.075f,.78f,.075f),wood);
                    Part("Pen upright",root,PrimitiveType.Cube,new Vector3(a,.39f,side*wall),new Vector3(.075f,.78f,.075f),wood);
                }
                foreach(float y in new[]{.22f,.44f,.67f})
                {
                    Part("Wire pen rail",root,PrimitiveType.Cube,new Vector3(side*wall,y,0),new Vector3(.025f,.025f,2.48f),wire);
                    Part("Wire pen rail",root,PrimitiveType.Cube,new Vector3(0,y,side*wall),new Vector3(2.48f,.025f,.025f),wire);
                }
            }
            // A separate low lean-to on the north-west side is the animal's
            // rain/night destination, not a new accessible storage fixture.
            var roof=RainMaterial("Hen patched roofing",0x585951,.19f);
            Part("Hen roost straw mat",root,PrimitiveType.Cube,new Vector3(-.66f,.035f,.64f),new Vector3(.72f,.04f,.73f),straw);
            foreach(float x in new[]{-1.05f,-.27f})
            {
                Part("Hen roost upright",root,PrimitiveType.Cube,new Vector3(x,.40f,.25f),new Vector3(.055f,.80f,.055f),wood);
                Part("Hen roost upright",root,PrimitiveType.Cube,new Vector3(x,.33f,1.04f),new Vector3(.055f,.66f,.055f),wood);
            }
            Part("Hen roost rain cover",root,PrimitiveType.Cube,new Vector3(-.66f,.75f,.64f),new Vector3(.91f,.06f,.90f),roof).localRotation=Quaternion.Euler(10,0,0);
            Part("Hen roost back board",root,PrimitiveType.Cube,new Vector3(-.66f,.27f,1.04f),new Vector3(.79f,.52f,.045f),wood);
            // Covered fixed nest beside the accessible east-side hatch.
            Part("Nest timber box",root,PrimitiveType.Cube,new Vector3(.84f,.15f,.68f),new Vector3(.54f,.30f,.62f),wood);
            Part("Nest rain cover",root,PrimitiveType.Cube,new Vector3(.84f,.68f,.96f),new Vector3(.66f,.065f,.29f),wood).localRotation=Quaternion.Euler(-8,0,0);
            Part("Nest straw",root,PrimitiveType.Sphere,new Vector3(.84f,.31f,.68f),new Vector3(.46f,.11f,.46f),straw);
            var rig=new HenPenRig{eggs=new Transform[2]};
            for(int i=0;i<2;i++)rig.eggs[i]=Part("Visible laid orchard egg "+i,root,PrimitiveType.Sphere,
                new Vector3(.77f+i*.145f,.38f,.68f),new Vector3(.13f,.105f,.17f),egg);
            Part("Refill feed trough",root,PrimitiveType.Cube,new Vector3(-1.04f,.13f,0),new Vector3(.36f,.22f,.68f),wood);
            rig.feed=Part("Visible paid feed",root,PrimitiveType.Cube,new Vector3(-1.04f,.25f,0),new Vector3(.29f,.035f,.57f),feed);
            Part("Refill water basin",root,PrimitiveType.Cylinder,new Vector3(0,.09f,-1.02f),new Vector3(.47f,.09f,.47f),metal);
            rig.water=Part("Visible paid water",root,PrimitiveType.Cylinder,new Vector3(0,.18f,-1.02f),new Vector3(.39f,.013f,.39f),water);
            Part("Egg cooking stand",root,PrimitiveType.Cube,new Vector3(1.72f,.34f,0),new Vector3(.42f,.68f,.42f),wood);
            Part("Egg cooking pan",root,PrimitiveType.Cylinder,new Vector3(1.72f,.72f,0),new Vector3(.40f,.035f,.40f),metal);
            Part("Egg cooking pan handle",root,PrimitiveType.Cube,new Vector3(1.72f,.72f,.31f),new Vector3(.07f,.04f,.29f),metal);
            // Articulated hen: jointed head/neck peck, two legs, wings and
            // layered tail feathers. Pure visual rig follows persisted animal.
            rig.bird=Joint("Living orchard hen",root,Vector3.zero);
            Part("Hen round body",rig.bird,PrimitiveType.Sphere,new Vector3(0,.29f,0),new Vector3(.34f,.31f,.49f),feather);
            foreach(int side in new[]{-1,1})
            {
                Part("Hen folded wing",rig.bird,PrimitiveType.Sphere,new Vector3(side*.135f,.30f,.005f),new Vector3(.19f,.21f,.35f),pale);
                Part("Hen leg",rig.bird,PrimitiveType.Cylinder,new Vector3(side*.076f,.085f,.015f),new Vector3(.038f,.075f,.038f),beak);
                Part("Hen toes",rig.bird,PrimitiveType.Cube,new Vector3(side*.076f,.025f,.055f),new Vector3(.09f,.028f,.13f),beak);
            }
            for(int i=-1;i<=1;i++)
            {
                var tail=Part("Hen layered tail feather",rig.bird,PrimitiveType.Sphere,new Vector3(i*.052f,.40f,-.21f),new Vector3(.11f,.33f,.15f),dark);
                tail.localRotation=Quaternion.Euler(-43,0,i*12);
            }
            rig.head=Joint("Hen pecking neck",rig.bird,new Vector3(0,.39f,.15f));
            Part("Hen neck",rig.head,PrimitiveType.Sphere,new Vector3(0,.05f,.03f),new Vector3(.18f,.24f,.20f),pale);
            Part("Hen head",rig.head,PrimitiveType.Sphere,new Vector3(0,.14f,.065f),new Vector3(.19f,.18f,.21f),feather);
            Part("Hen small beak",rig.head,PrimitiveType.Sphere,new Vector3(0,.12f,.177f),new Vector3(.07f,.07f,.115f),beak);
            for(int side=-1;side<=1;side+=2)Part("Hen dark eye",rig.head,PrimitiveType.Sphere,new Vector3(side*.085f,.155f,.097f),new Vector3(.032f,.032f,.025f),eye);
            for(int i=0;i<3;i++)Part("Hen comb",rig.head,PrimitiveType.Sphere,new Vector3(0,.235f+i%2*.015f,.025f+i*.045f),new Vector3(.055f,.083f,.055f),red);
            return rig;
        }
        void PresentHenPen(HenPenRig r)
        {
            if(r==null)return;
            r.bird.localPosition=new Vector3(game.henX-OrchardHen.X,0,game.henZ-OrchardHen.Z);
            Vector3 facing=new Vector3(game.henFacingX,0,game.henFacingZ);
            if(facing.sqrMagnitude>.01f)r.bird.localRotation=Quaternion.LookRotation(facing);
            r.head.localRotation=Quaternion.Euler(game.henPecking?31+17*Mathf.Sin(game.minutes*.62f):4*Mathf.Sin(game.minutes*.8f),0,0);
            r.bird.gameObject.SetActive(game.VisibleAt(game.henX,game.henZ));
            for(int i=0;i<r.eggs.Length;i++)r.eggs[i].gameObject.SetActive(i<game.henEggs);
            r.feed.gameObject.SetActive(game.henFeed>0);r.water.gameObject.SetActive(game.henWater>0);
        }
    }
}
