using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Soil and crop forms are purely visual, built within the reserved bed.
        // No edible root/fruit exists until actual harvest; no additional pickups.
        void GardenDetail(Transform root,Installation site)
        {
            var look=GardenAppearance.Look(site);int count=0,cap=GardenAppearance.PieceCap(economy);
            const int dark=0x594838;
            void Part(string label,string shape,float x,float y,float z,float w,float h,float d,int color,float yaw=0,float roll=0)
            {
                if(count>=cap)return;
                var o=VisualMesh(shape);o.name="Garden detail / "+label;var t=o.transform;
                t.SetParent(root,false);t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,h,d);
                t.localRotation=Quaternion.Euler(0,yaw,roll);var r=o.GetComponent<Renderer>();
                r.sharedMaterial=DecayFinish(color);r.shadowCastingMode=ShadowCastingMode.Off;count++;
            }
            // Use the existing genuine textured plant assets instead of a
            // solid green sphere; leave ripe fruit on the outside of the
            // foliage so it is actually visible from the game camera.
            void Leaves(string label,string model,float x,float y,float z,float w,float h,float d,int color,float yaw,float lean)
            {
                if(count>=cap)return;
                var holder=YardProp(root,model,x,y,z,w,d,h,yaw);
                holder.localRotation=Quaternion.Euler(0,0,lean);
                foreach(var renderer in holder.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if(count>=cap){renderer.enabled=false;continue;}
                    renderer.name="Garden detail / "+label;
                    renderer.shadowCastingMode=ShadowCastingMode.Off;
                    var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",Tint(color));
                    renderer.SetPropertyBlock(block);count++;
                }
            }
            // Raised dark moist or pale dry furrows; rows remain even when empty.
            Part("Soil bed","Cube",0,.075f,0,1.43f,.11f,.94f,look.SoilColor);
            for(int row=0;row<2;row++)
                Part("Cultivation ridge","Cube",0,.14f,(row-.5f)*.47f,1.35f,.09f,.32f,look.SoilColor);
            if(look.Stage==0)
            {
                for(int i=0;i<(economy?3:6);i++)
                    Part("Worked soil","Cube",(i%3-1)*.45f,.19f,(i/3-.5f)*.46f,.16f,.035f,.12f,dark,i*27);
                return;
            }
            for(int i=0;i<GardenAppearance.Rows(economy);i++)
            {
                float x=(i%3-1)*.45f,z=((economy?i%2:i/3)-.5f)*.46f;
                float variation=1+(i%3-1)*.07f,h=look.Height*variation,w=look.Spread*variation;
                float lean=look.Thirsty?22:look.Overripe*12;
                Part("Crop stem","Cylinder",x,.18f+h*.34f,z,.035f,h*.34f,.035f,look.LeafColor,0,lean);
                // The actual stem and ripe fruit remain separate visible
                // render-only pieces. The fruit offset is measured beyond
                // the leaf width, never buried in a solid foliage blob.
                if(look.Fruit&&i<Mathf.Max(1,GardenAppearance.Rows(economy)-look.Overripe))
                {
                    float fruit=look.Crop==7?.18f:look.Crop==4?.095f:.095f;
                    Part(look.Overripe>0?"Late crop":"Ripe crop","Sphere",x+w*.60f,.18f+(look.Crop==7?.07f:h*.48f),z-w*.20f,fruit,
                        look.Crop==4?fruit*1.8f:fruit*.95f,fruit,look.FruitColor);
                }
                string leafModel=look.Crop==0||look.Crop==1||look.Crop==3||look.Crop==5?"fern_02":"weed_plant_02";
                Leaves("Crop foliage",leafModel,x,.18f+h*.16f,z,w,h*.76f,w*.85f,look.LeafColor,i*57,lean);
                if(!look.Fruit&&!economy&&(look.Crop==5||look.Crop==1||look.Crop==3))
                    Leaves("Leaf fan","fern_02",x-w*.25f,.18f+h*.10f,z,w*.64f,h*.52f,w*.70f,look.LeafColor,i*31,-19);
            }
        }
    }
}
