using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Pooled by trunk design. The lid pivots on the rear edge of a hollow body.
        Transform BuildCountyTrunk(int style)
        {
            var root=new GameObject("Trunk").transform;
            float h=style switch {1=>.34f,2=>.26f,3=>.39f,_=>.32f};
            float w=style==4?.55f:.64f,d=style==3?.34f:.4f;
            Material body=style switch {1=>art.HomeFinish("Door",2),2=>Enamel(0x445246),
                3=>art.HomeFinish("Trim",0),_=>Enamel(0x286a84)};
            Material trim=style switch {1=>Enamel(0x493128),2=>art.BlackridgeSteel,
                3=>Enamel(0x48251e),_=>Enamel(0xe6deca)};
            void Part(Transform t,float x,float y,float z,float a,float b,float c,Material finish)
            {
                var v=Structure(t,new Vector3(x,y,z),new Vector3(a,b,c),0x37302b);
                v.GetComponent<Renderer>().sharedMaterial=finish;
            }
            Part(root,0,.022f,0,w,.044f,d,trim);
            var lid=new GameObject("Lid").transform;lid.SetParent(root,false);lid.localPosition=new Vector3(0,h,-d/2);
            Part(lid,0,.035f,d/2,w+.016f,.07f,d+.016f,style==4?trim:body);
            foreach(int side in new[]{-1,1})
            {
                Part(root,side*(w/2-.018f),h/2,0,.036f,h,d,body);
                Part(root,0,h/2,side*(d/2-.018f),w-.072f,h,.036f,body);
                float x=side*w*.32f;
                Part(root,x,h/2,d/2,.042f,h,.018f,trim);
                Part(lid,x,.036f,d/2,.042f,.079f,d+.025f,trim);
                Part(lid,x,.014f,d+.018f,.056f,.09f,.017f,Enamel(style==3?0xd4a455:0xa3a79d));
                if(style==2)Part(root,side*w/2,.15f,0,.035f,.04f,.14f,trim);
            }
            if(style==1)for(int i=1;i<4;i++)Part(root,0,i*h/4,d/2,.61f,.008f,.007f,trim);
            if(style==4)Part(root,0,h*.62f,d/2,.145f,.062f,.018f,trim);
            else Part(root,0,h*.6f,d/2+.02f,.16f,.036f,.046f,trim);
            return root;
        }

        void DressSeatOrChest(Transform root,string model,int style)
        {
            if(style==0)return;
            var wood=art.HomeFinish("Door",style);
            void Trim(float x,float y,float z,float w,float h,float d,Material mat)
            {
                var t=Structure(root,new Vector3(x,y,z),new Vector3(w,h,d),0x392f27);
                t.GetComponent<Renderer>().sharedMaterial=mat;
            }
            if(model=="Chest")
            {
                int rows=style%3+1;
                for(int i=0;i<rows;i++)
                {
                    float y=.04f+(i+.5f)*.36f/rows;
                    Trim(0,y,.317f,.66f,.36f/rows-.012f,.038f,wood);
                    Trim(0,y,.35f,style%2==0?.19f:.064f,.032f,.036f,Enamel(style%2==0?0xbabbac:0xaa803f));
                }
                foreach(int s in new[]{-1,1})Trim(s*.346f,.38f,.295f,.04f,.76f,.049f,wood);
                return;
            }
            // Keep the imported seat and the support plane for loose cushions.
            if(style%2==1)
            {
                Trim(0,.18f,0,2.04f,.085f,.86f,wood);
                foreach(int s in new[]{-1,1})Trim(s*.96f,.7f,0,.168f,.048f,.88f,wood);
            }
            if(style>=2)
            {
                float x=style%2==0?-.57f:.57f;
                var cloth=art.HomeFinish("Rug",(style+2)%6);
                Trim(x,.985f,-.35f,.43f,.032f,.278f,cloth);
                Trim(x,.718f,-.211f,.43f,.54f,.034f,cloth);
                Trim(x,.471f,.112f,.43f,.03f,.636f,cloth);
                Trim(x,.354f,.435f,.43f,.264f,.032f,cloth);
                for(int i=0;i<2;i++)Trim(x,.26f+i*.043f,.453f,.43f,.014f,.006f,Enamel(0xead9be));
            }
        }
    }
}
