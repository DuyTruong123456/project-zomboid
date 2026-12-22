using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform Structure(Transform parent,Vector3 at,Vector3 dimensions,int color,bool glow=false)
        {
            var part=VisualMesh("Cube");
            part.transform.SetParent(parent,false);
            part.transform.localPosition=at;part.transform.localScale=dimensions;
            part.GetComponent<Renderer>().sharedMaterial=Enamel(color,glow);
            return part.transform;
        }
        void Gate(Prop prop)
        {
            var h=prop.o.house;
            if(FireStationAppearance.ServiceShutter(prop.o))
            {
                prop.gate=art.Place("FireServiceShutter",Vector3.zero);return;
            }
            var gate=new GameObject(prop.o.Title).transform;
            prop.gate=gate;
            void Bar(float x,float y,float w,float d,int color)=>Structure(gate,new Vector3(x,y,0),new Vector3(w,d,.076f),color);
            if(h.Campus==Parcel.Prison || h.id==Parcel.PoliceFloor)
            {
                for(int i=-6;i<=6;i++)Bar(i*.15f,1.12f,.044f,2.24f,0x313d40);
                foreach(float y in new[]{.12f,.98f,2.16f})Bar(0,y,1.92f,.106f,0x536069);
                Bar(.67f,1,.31f,.28f,0xb15b2a);
            }
            else if(h.Campus==Parcel.Mall)
            {
                for(int i=0;i<17;i++)Bar(0,.067f+.13f*i,1.99f,.12f,i<2?0xbc7133:0x62787c);
            }
            else
            {
                for(int i=0;i<3;i++)Structure(gate,new Vector3(0,.68f+.47f*i,-.1f),new Vector3(2.22f,.18f,.08f),0x996238).localRotation=Quaternion.Euler(0,0,i==1?18:-6);
            }
        }
        void Exterior(Chunk c)
        {
            var h=c.parcel;
            bool garage=h.id==Parcel.Mall,school=h.id==Parcel.School;
            var origin=new Vector3(h.x,-.09f,h.z+h.d);
            var yard=c.grounds=new GameObject(h.name+" grounds").transform;
            yard.position=origin;
            Transform Part(float a,float y,float b,float w,float height,float d,int color,bool powered=false)
                =>Structure(yard,new Vector3(a,y,b),new Vector3(w,height,d),color,powered);
            var slab=Part(0,-.05f,4,15,.10f,8,school?0x506960:0x555452);
            if(school){slab.name="Willow original yard slab";slab.GetComponent<MeshRenderer>().sharedMaterial=art.WillowYardFinish(0);}
            if(garage)
            {
                slab.GetComponent<MeshRenderer>().sharedMaterial=art.MallGarageFinish(false);
                c.deck=Part(0,3.15f,4,15,.34f,8,0x65635d);
                c.deck.GetComponent<MeshRenderer>().sharedMaterial=art.MallGarageFinish(true);
                foreach(int s in new[]{-1,1})
                {
                    var car=Rent("covered_car",origin+new Vector3(s*5,.01f,4),s>0?0:180,.94f);
                    c.models.Add(car);
                    foreach(int k in new[]{1,7})
                    {
                        Part(s*7,1.5f,k,.37f,3,.37f,0x847e73);
                        for(int j=0;j<4;j++)Part(s*7,.28f+j*.31f,k,.39f,.13f,.39f,0xe4aa38);
                    }
                    for(int k=1;k<=3;k++)Part(s*(k*2.5f-1.2f),.005f,4,.065f,.01f,5.4f,0xe0cf98);
                    Part(s*3,2.93f,4,.16f,.055f,1.5f,0xf0ca93,true).SetParent(c.deck,true);
                }
                return;
            }
            int steel=school?0x44736c:0x545656;
            foreach(var b in h.grounds)
            {
                if(b.w>.15f && b.d>.15f)continue;
                float a=b.x-h.x,z=b.z-origin.z;
                float top=school?1.14f:2.35f;
                void Fence(Transform part)
                {
                    if(school)part.GetComponent<MeshRenderer>().sharedMaterial=art.WillowYardFinish(8);
                }
                for(int i=0;i<=4;i++)
                    Fence(Part(a+(i-2)*b.w/4,top/2,z+(i-2)*b.d/4,.096f,top,.096f,steel));
                for(int j=0;j<(school?3:7);j++)
                    Fence(Part(a,.27f+j*.31f,z,b.w,.048f,b.d,steel));
            }
            if(school)
            {
                DressWillowPlayground(yard,h);
                Part(4,.5f,4,1.85f,.12f,.58f,0xb68451).GetComponent<MeshRenderer>().sharedMaterial=art.WillowYardFinish(4);
                for(int i=-1;i<=1;i+=2)Part(4+i*.71f,.25f,4,.11f,.5f,.56f,steel);
                return;
            }
            foreach(int s in new[]{-1,1})
            {
                Part(5*s,1.31f,4,.21f,2.62f,.21f,steel);
                Part(5*s,2.69f,4,.12f,.97f,1.56f,0xdbd3b8);
                Part(4.72f*s,2.27f,4,.56f,.065f,.58f,0xbe5924);
                Part(0,.01f,4+3*s,10.84f,.012f,.053f,0xbdbfb4);
                Part(s*5.4f,.01f,4,.053f,.012f,6,0xbdbfb4);
            }
            Part(0,.01f,4,.053f,.012f,6,0xbdbfb4);
        }
        void FireDesign(Chunk c)
        {
            var h=c.parcel;bool upper=h.below!=null;
            var root=c.details=new GameObject("Fire station fittings").transform;
            root.position=new Vector3(h.x,upper?2.864f:.064f,h.z);
            var floor=VisualMesh("Quad");floor.name=upper?"Fire training floor":"Fire concrete service floor";
            c.tiles=floor.transform;c.tiles.SetParent(root,false);
            c.tiles.SetPositionAndRotation(new Vector3(h.x,h.Elevation+.062f,h.z),Quaternion.Euler(90,0,0));
            c.tiles.localScale=new Vector3(h.w*2-.19f,h.d*2-.19f,1);
            floor.GetComponent<Renderer>().sharedMaterial=art.FireFloorFinish(upper);
            var group=upper?c.indoor:c.facade;
            float z=upper?h.Divider-h.z-.15f:-h.d-.16f;
            group.Add(Structure(root,new Vector3(0,upper?2.45f:3.22f,z),new Vector3(4.32f,.51f,.12f),0x7b342a));
            var sign=new GameObject(upper?"TRAINING TOWER":"GREYWOOD FIRE & RESCUE").AddComponent<TextMesh>();
            sign.transform.SetParent(root,false);sign.transform.localPosition=new Vector3(0,upper?2.45f:3.22f,z-.076f);
            sign.anchor=TextAnchor.MiddleCenter;sign.alignment=TextAlignment.Center;
            sign.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            sign.GetComponent<MeshRenderer>().sharedMaterial=sign.font.material;
            sign.fontSize=54;sign.fontStyle=FontStyle.Bold;sign.characterSize=upper?.076f:.057f;
            sign.text=sign.name;sign.color=Tint(0xffebcd);group.Add(sign.transform);
        }
        void PoliceDesign(Chunk c)
        {
            var h=c.parcel;
            var root=c.details=new GameObject("Police station fittings").transform;
            root.position=new Vector3(h.x,h.below==null?.064f:2.864f,h.z);
            DressPoliceFloor(c,root);
            void Sign(string text,float x,float y,float z,float width,bool outside=false)
            {
                var trim=Structure(root,new Vector3(x,y,z),new Vector3(width,.47f,.12f),0x233847);
                var letters=new GameObject(text).AddComponent<TextMesh>();
                letters.transform.SetParent(root,false);letters.transform.localPosition=new Vector3(x,y,z-.074f);
                letters.anchor=TextAnchor.MiddleCenter;letters.alignment=TextAlignment.Center;
                letters.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                letters.GetComponent<MeshRenderer>().sharedMaterial=letters.font.material;
                letters.fontSize=56;letters.fontStyle=FontStyle.Bold;
                letters.characterSize=Mathf.Min(.067f,width/(text.Length*4.6f));
                letters.text=text;letters.color=Tint(0xffebcd);
                var list=outside?c.facade:c.indoor;list.Add(trim);list.Add(letters.transform);
            }
            if(h.below==null)
            {
                Sign("GREYWOOD POLICE",0,3.22f,-h.d-.16f,5.4f,true);
                Sign("RECEPTION",-2.28f,2.18f,-h.d+2.85f,2.3f);
            }
            else
            {
                float divider=h.Divider-h.z;
                Sign("HOLDING",-h.w/2,2.42f,divider-.13f,2.24f);
                Sign("EVIDENCE",h.w/2,2.42f,divider-.13f,2.24f);
                Sign("DETENTION CONTROL",-2.05f,2.18f,-h.d+1.2f,3.65f);
                for(int side=-1;side<=1;side+=2)
                    c.indoor.Add(Structure(root,new Vector3(side*(h.w-1),.91f,divider-.14f),new Vector3(1.35f,.12f,.09f),0xd69942));
            }
        }
        void UpdateMallDisplays(Chunk c)
        {
            if(c.mallDisplays.Count==0||c.mallDisplayPower==c.parcel.Power)return;
            bool live=c.parcel.Power;c.mallDisplayPower=live;
            var block=new MaterialPropertyBlock();
            foreach(var binding in c.mallDisplays)
            {
                if(!binding.renderer)continue;
                binding.renderer.GetPropertyBlock(block,binding.index);
                block.SetColor("_BaseColor",live?Tint(binding.light?0xc8b78a:0x5f8081):Tint(binding.light?0x6e6b57:0x26393a));
                block.SetColor("_EmissionColor",live?(binding.light?new Color(.18f,.13f,.065f):new Color(.035f,.09f,.09f)):Color.black);
                binding.renderer.SetPropertyBlock(block,binding.index);block.Clear();
            }
        }
        void CampusDesign(Chunk c)
        {
            var h=c.parcel;
            bool upper=h.below!=null,school=h.Campus==Parcel.School,jail=h.Campus==Parcel.Prison;
            int accent=school?0x225849:jail?0x304555:0x226372;
            int bright=school?0xf3c959:jail?0xe48036:0xf29670;
            float border=h.Divider-h.z;
            var root=c.details=new GameObject(h.name+" details").transform;
            root.position=new Vector3(h.x,upper?2.864f:.064f,h.z);
            Transform Block(float x,float y,float z,float w,float height,float d,int color,bool lit=false,bool indoor=true)
            {
                var p=Structure(root,new Vector3(x,y,z),new Vector3(w,height,d),color,lit);
                (indoor?c.indoor:c.facade).Add(p);return p;
            }
            void Sign(string text,float x,float y,float z,float width,bool indoor=true)
            {
                Block(x,y,z,width,.59f,.1f,accent,false,indoor);
                Block(x,y-.31f,z,width,.039f,.11f,bright,true,indoor);
                var sign=new GameObject(text).AddComponent<TextMesh>();
                sign.transform.SetParent(root,false);
                sign.transform.localPosition=new Vector3(x,y,z-.065f);
                sign.anchor=TextAnchor.MiddleCenter;sign.alignment=TextAlignment.Center;
                sign.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                sign.GetComponent<MeshRenderer>().sharedMaterial=sign.font.material;
                sign.fontSize=60;sign.fontStyle=FontStyle.Bold;
                sign.characterSize=Mathf.Min(.078f,width/(text.Length*4.6f));
                sign.text=text;sign.color=Tint(0xffeac3);
                (indoor?c.indoor:c.facade).Add(sign.transform);
            }
            if(!upper)
            {
                Sign(school?"WILLOW   ACADEMY":jail?"BLACKRIDGE   /   INTAKE":"G A L L E R I A",0,3.36f,-h.d-.18f,6,false);
                if(jail){Block(0,2.68f,-h.d-.85f,6,.15f,1.76f,accent,false,false);
                    for(int i=-2;i<=2;i++)Block(i,2.57f,-h.d-1.51f,.69f,.046f,.11f,0xffdb92,true,false);}
            }
            // A separate interior surface keeps the roof cutaway and room masks intact.
            var floor=VisualMesh("Quad");c.tiles=floor.transform;
            c.tiles.SetParent(root,false);c.tiles.localRotation=Quaternion.Euler(90,0,0);
            c.tiles.localScale=new Vector3(2*h.w-.2f,2*h.d-.2f,1);
            floor.GetComponent<Renderer>().sharedMaterial=jail?art.BlackridgeFloorFinish(upper):TiledFloor(school?2:4);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*h.w*.5f;
                string title=school?(upper?(side<0?"02   CLASS  2B":"GYMNASIUM"):(side<0?"PRINCIPAL":"CAFETERIA")):
                    jail?(upper?(side<0?"A   /   01":"B   /   02"):(side<0?"CONTROL":"INFIRMARY")):
                    upper?(side<0?"SECURITY":"MERIDIAN"):(side<0?"VOLT +":"OUTFITTERS");
                Sign(title,x,2.42f,border-.15f,3.14f);
                for(int k=-1;k<=1;k+=2)
                {
                    float a=x+k*(h.w*.25f+.5f);
                    Block(a,1.08f,border-.126f,h.w*.5f-1,.15f,.05f,accent);
                    if(jail)for(int j=-3;j<=3;j++)Block(a+j*.29f,.15f,border-.17f,.13f,.27f,.015f,bright).localRotation=Quaternion.Euler(0,0,-34);
                    if(!school && !jail)
                    {
                        // Real static storefront component inside the old
                        // decorative bounds, not extra collision or inventory.
                        Transform Display(string model,float at,float y,float z)
                        {
                            var t=Rent(model,root.position+new Vector3(at,y,z),180);
                            c.models.Add(t);c.indoor.Add(t);
                            foreach(var renderer in t.GetComponentsInChildren<Renderer>(true))
                            {
                                var mats=renderer.sharedMaterials;
                                for(int index=0;index<mats.Length;index++)
                                {
                                    if(mats[index].name=="MallScreen")c.mallDisplays.Add((renderer,index,false));
                                    else if(mats[index].name=="MallDisplayLight")c.mallDisplays.Add((renderer,index,true));
                                }
                            }
                            return t;
                        }
                        Display("MallDisplayPanel",a,0,border-.29f);
                        int displayCount=economy?2:3;
                        for(int j=0;j<displayCount;j++)
                        {
                            float b=a+(j-(displayCount-1)*.5f)*.91f;
                            if(!upper&&side<0)Display("MallDemoMonitor",b,.536f,border-.34f);
                            else if(side>0)Display((j+k+side)%2==0?"MallDisplayBustOchre":"MallDisplayBustMoss",b,.536f,border-.34f);
                        }
                    }
                }
            }
            if(school)
            {
                if(upper)
                {
                    Block(-3.8f,1.43f,h.d-.15f,5.2f,1.62f,.07f,0x774f2b);
                    Block(-3.8f,1.43f,h.d-.21f,5.05f,1.49f,.07f,0x133f36);
                    Sign("ROLL CALL    /    17   PRESENT",-3.8f,1.66f,h.d-.32f,4.55f);
                    for(int j=0;j<17;j++)Block(-5.47f+j*.2f,1.07f,h.d-.28f,.022f,.19f,.017f,0xe2d7b4);
                    for(int i=0;i<4;i++)Block(1.3f+i*1.56f,.023f,3.5f,.073f,.01f,5.65f,0xe5d8b4);
                    Block(3.8f,1.8f,h.d-.18f,1.5f,.85f,.11f,0xf6eace);
                    Block(3.8f,1.41f,h.d-.49f,.53f,.052f,.58f,0xc14921);
                }
                // Actual fitted original school belongings are authored on
                // each desk's mesh by DressFortInteriors. No duplicate fake
                // book blocks floating over the new writing surface.
            }
            else if(jail)
            {
                for(int i=0;i<9;i++)Block(-.85f+i*.21f,.14f,border-.14f,.052f,.28f,.023f,0x9e5720);
                for(int i=0;i<6;i++)
                {
                    float a=(upper?-3:-h.w/2)+(i%3-1)*1.02f,b=upper?-1.31f:h.d-.36f,y=1.33f+i/3*.65f;
                    Block(a,y,b,.98f,.62f,.12f,0x182125);Block(a,y,b-.072f,.88f,.52f,.03f,i==2?0x151616:0x486f6a,true);
                    Block(a-.34f,y+.17f,b-.097f,.06f,.04f,.02f,0xe54827,true);
                }
            }
            else
            {
                for(int i=0;i<2;i++)
                {
                    var rail=Block(h.w-1.6f+(i==0?-.75f:.75f),upper?.54f:1.95f,-h.d/2,.096f,.16f,upper?6:6.55f,0x17373d);
                    if(!upper)rail.localRotation=Quaternion.Euler(-24,0,0);
                }
                if(!upper)for(int i=0;i<4;i++)
                {
                    Block(-8.1f+1.38f*i,1.28f,-h.d-1,.075f,2.6f,.075f,0x586365,false,false);
                    Block(-8.1f+1.38f*i,.008f,-h.d-3,.078f,.025f,4.1f,0xf1ebcc,false,false);
                }
            }
        }
    }
}
