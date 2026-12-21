using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        ResidentView merchantView;
        string tradeResponse="";
        void OrchardDesign(Chunk c)
        {
            var root=new GameObject("Rowan's orchard barter").transform;c.grounds=root;
            var wood=RainMaterial("Orchard weathered wood",0x795f42,.12f);
            var cloth=RainMaterial("Orchard purple canvas",0x634c66,.14f);
            var light=RainMaterial("Orchard canvas stripe",0xc9b892,.14f);
            var leaf=RainMaterial("Orchard leaves",0x657a3d,.13f);
            var leafShade=RainMaterial("Orchard shaded foliage",0x516a37,.12f);
            var leafLight=RainMaterial("Orchard sunlit foliage",0x84944f,.13f);
            var fruit=RainMaterial("Orchard apples",0xbf563b,.18f);
            Transform Part(string name,PrimitiveType kind,float x,float y,float z,float a,float b,float d,Material m)
            {
                var o=GameObject.CreatePrimitive(kind);o.name=name;var t=o.transform;t.SetParent(root,false);
                t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(a,b,d);
                var col=o.GetComponent<Collider>();col.enabled=false;Destroy(col);o.GetComponent<Renderer>().sharedMaterial=m;return t;
            }
            float x0=OrchardTrade.TableX,z0=OrchardTrade.TableZ;
            Part("Barter table",PrimitiveType.Cube,x0,.82f,z0,1.9f,.15f,.85f,wood);
            foreach(float dx in new[]{-.82f,.82f})foreach(float dz in new[]{-.32f,.32f})
                Part("Barter table leg",PrimitiveType.Cube,x0+dx,.41f,z0+dz,.11f,.8f,.11f,wood);
            // Short shade, leaving the actual meeting spot open and readable from the isometric camera.
            foreach(float dx in new[]{-.9f,.9f})
                Part("Tarp post",PrimitiveType.Cube,x0+dx,1.37f,z0+.36f,.07f,2.74f,.07f,wood);
            for(int i=0;i<7;i++)
            {
                var tarp=Part("Striped tarp",PrimitiveType.Cube,x0-.9f+i*.3f,2.46f,z0+.20f,.30f,.06f,.83f,i%2==0?cloth:light);
                tarp.rotation=Quaternion.Euler(14,0,0);
            }
            Part("Orchard sign",PrimitiveType.Cube,x0,1.76f,z0+.41f,1.9f,.46f,.08f,wood);
            var sign=new GameObject("ORCHARD SWAP").AddComponent<TextMesh>();sign.transform.SetParent(root,false);
            sign.transform.localPosition=new Vector3(x0,1.77f,z0+.357f);sign.anchor=TextAnchor.MiddleCenter;sign.alignment=TextAlignment.Center;
            sign.fontSize=54;sign.characterSize=.055f;sign.text="ORCHARD SWAP";sign.color=Tint(0xf0e4cc);
            sign.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
            Part("Reserve crate",PrimitiveType.Cube,x0+1.35f,.34f,z0+.3f,.75f,.68f,.70f,wood);
            c.tradeStock=new Transform[4];
            string[] names={"Beans basket","Water bottles","Dressing box","Scrap tray"};
            int[] colors={0x807d4a,0x6b9dae,0xcec5a6,0x8b887a};
            for(int i=0;i<4;i++)
            {
                float x=x0-.64f+i*.43f;
                var crate=Part(names[i],PrimitiveType.Cube,x,1.02f,z0,.34f,.26f,.45f,RainMaterial(names[i],colors[i],.2f));
                c.tradeStock[i]=crate;
            }
            c.henPen=BuildHenPen(root);
            c.appleFruits=new Transform[OrchardFruit.Count][];
            for(int i=0;i<OrchardFruit.Count;i++)
            {
                float x=OrchardFruit.TreeX,z=OrchardFruit.TreeZ(i);
                Part("Orchard apple trunk",PrimitiveType.Cylinder,x,.94f,z,.42f,.94f,.42f,wood);
                for(int side=-1;side<=1;side+=2)
                {
                    var branch=Part("Orchard branch",PrimitiveType.Cylinder,x+side*.29f,1.50f,z+side*.06f,.12f,.40f,.12f,wood);
                    branch.rotation=Quaternion.Euler(0,0,-side*38);
                }
                Part("Apple central crown",PrimitiveType.Sphere,x,2.24f,z,1.58f,1.44f,1.48f,leaf);
                Part("Apple lower crown",PrimitiveType.Sphere,x-.62f,1.93f,z-.20f,1.34f,1.15f,1.31f,leafShade);
                Part("Apple south crown",PrimitiveType.Sphere,x+.25f,1.87f,z-.54f,1.20f,1.08f,1.31f,leaf);
                Part("Apple upper crown",PrimitiveType.Sphere,x+.55f,2.18f,z+.32f,1.32f,1.30f,1.34f,leafLight);
                Part("Apple north crown",PrimitiveType.Sphere,x-.26f,2.10f,z+.54f,1.30f,1.12f,1.35f,leafShade);
                c.appleFruits[i]=new Transform[2];
                c.appleFruits[i][0]=Part("Ripe orchard apple "+i+" A",PrimitiveType.Sphere,x+.64f,1.59f,z-.68f,.19f,.18f,.19f,fruit);
                c.appleFruits[i][1]=Part("Ripe orchard apple "+i+" B",PrimitiveType.Sphere,x-.64f,1.68f,z+.65f,.19f,.18f,.19f,fruit);
            }
        }
        void OrchardScene(Chunk c)
        {
            PresentHenPen(c.henPen);
            if(c.appleFruits!=null)for(int i=0;i<c.appleFruits.Length;i++)foreach(var f in c.appleFruits[i])if(f)f.gameObject.SetActive(game.AppleAvailable(i));
            if(c.tradeStock==null)return;
            for(int i=0;i<c.tradeStock.Length;i++)if(c.tradeStock[i])c.tradeStock[i].gameObject.SetActive(game.TradeRemaining(i)>0);
        }
        void DrawMerchant(float dt)
        {
            var p=game.OrchardMerchant;
            if(!inRun||game.level!=0||p==null||game.Range(p.x,p.z)>19||!game.VisibleAt(p.x,p.z)){merchantView?.Hide();return;}
            merchantView??=new ResidentView(art,0,10);
            merchantView.Tick(Footing(p.x,p.z),dt,false,p.hp<=0,p.hurt,0,false,false,new Vector3(p.faceX,0,p.faceZ),0,game,0,ZoneHit.Torso,p);
        }
        void TradePanel()
        {
            Panel(new Rect(-inset/scale,-topInset/scale,Screen.width/scale,Screen.height/scale),new Color(.02f,.025f,.02f,.55f));
            float x=w/2-430;
            Panel(new Rect(x,106,860,610),ink);
            Text(x+31,128,540,"ROWAN  /  ORCHARD SWAP",28,Gold);
            Text(x+617,135,220,Tr("Health")+"  "+Mathf.CeilToInt(game.traderHp)+"%",17,game.traderHp<50?Red:Green);
            Text(x+617,160,220,Tr("Trust")+"  "+Tr(game.TraderTrustLabel),16,Gold);
            Text(x+31,183,794,Tr("Dry daylight only. Stock is limited; one exchange per offer each day."),18,Ivory,47);
            Text(x+32,239,335,Tr("You give"),18,Green);Text(x+350,239,305,Tr("You receive"),18,Green);
            for(int i=0;i<OrchardTrade.Offers.Length;i++)
            {
                var o=OrchardTrade.Offers[i];float y=278+i*70;
                Panel(new Rect(x+28,y-4,804,1),Tint(0x454b3b));
                int have=Pack.Perishable(o.give)?game.bag.FreshPerishableCount(o.give,game.MealNow):game.bag.Count(o.give),left=game.TradeRemaining(i),cost=game.TradeCost(i);
                Icon((int)o.give,x+30,y,50);Icon((int)o.get,x+345,y,50);
                Text(x+88,y+2,244,Tr(o.give==Item.Fish?"Fresh fish":o.give==Item.Apple?"Fresh apples":Pack.Labels[(int)o.give])+" ×"+cost+"  /  "+Tr("Have")+" "+have,19,have>=cost?Ivory:Red);
                Text(x+404,y+2,217,Tr(Pack.Labels[(int)o.get])+" ×"+o.count,19,Ivory);
                if(left==0)Text(x+663,y+12,150,Tr("Sold out today"),17,Gold);
                else if(Button(x+655,y,172,Tr("Exchange"),have>=cost && game.CanTrade,48,18))tradeResponse=game.Exchange(i);
            }
            Panel(new Rect(x+28,541,804,1),Tint(0x454b3b));
            if(game.traderReliefDone)
                Text(x+32,551,790,Tr("Relief delivered • food barter now costs 1 scrap."),17,Green,41);
            else if(game.traderTrust>=1)
            {
                Text(x+32,548,612,Tr("Relief request • 2 clean water + 1 bandage. Receive fuel and a lasting food discount."),17,Gold,45);
                if(Button(x+655,548,172,Tr("Deliver aid"),game.CanDeliverTraderRelief&&game.bag.Count(Item.Water)>=2&&game.bag.Count(Item.Bandage)>0,42,16))
                    tradeResponse=game.DeliverTraderRelief();
            }
            else Text(x+32,550,790,Tr("Trade or help Rowan to build trust and unlock mutual aid."),17,Green,42);
            Text(x+32,602,610,Tr(tradeResponse),18,tradeResponse=="Trade complete"||tradeResponse=="Rowan treated"||tradeResponse=="Relief delivered"?Green:Gold,38);
            if(game.CanAidMerchant && Button(x+655,599,172,Tr("Bandage Rowan"),game.bag.Count(Item.Bandage)>0,41,16))tradeResponse=game.AidMerchant();
            if(Button(x+32,659,796,"Leave",false,40,18))Show(ScreenMode.Play);

        }
    }
}

