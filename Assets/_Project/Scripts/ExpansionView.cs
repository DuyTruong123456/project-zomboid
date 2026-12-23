using System.Collections.Generic;
using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void ExpansionDesign(Chunk c)
        {
            var h=c.parcel;
            c.details=new GameObject("Landmark details • "+h.id).transform;
            var group=c.details;group.position=new Vector3(h.x,h.Elevation+.061f,h.z);
            if(CinemaAppearance.Supports(h))
            {
                var floor=VisualMesh("Quad");floor.name=h.id==Parcel.Cinema?"Regent auditorium carpet":"Regent booth floor";
                c.tiles=floor.transform;c.tiles.SetParent(group,false);
                c.tiles.SetPositionAndRotation(new Vector3(h.x,h.Elevation+.062f,h.z),Quaternion.Euler(90,0,0));
                c.tiles.localScale=new Vector3(h.w*2-.19f,h.d*2-.19f,1);
                floor.GetComponent<Renderer>().sharedMaterial=art.CinemaFloorFinish(h.id==Parcel.ProjectionBooth);
            }
            void TextSign(string title,float x,float y,float z,float width,int tint,bool exterior)
            {
                var items=exterior?c.facade:c.indoor;
                items.Add(Structure(group,new Vector3(x,y,z),new Vector3(width,.53f,.12f),tint));
                var words=new GameObject(title).AddComponent<TextMesh>();
                words.transform.SetParent(group,false);words.transform.localPosition=new Vector3(x,y,z-.075f);
                words.anchor=TextAnchor.MiddleCenter;words.alignment=TextAlignment.Center;
                words.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                words.GetComponent<MeshRenderer>().sharedMaterial=words.font.material;
                words.fontSize=57;words.fontStyle=FontStyle.Bold;words.characterSize=Mathf.Min(.074f,width/Mathf.Max(1,title.Length*4.6f));
                words.text=title;words.color=Tint(0xffecd4);items.Add(words.transform);
            }
            void MountedAirportSigns()
            {
                foreach(var sign in AirportAppearance.Signs(h))
                {
                    var mount=new GameObject("Airport mounted / "+sign.title).transform;
                    mount.SetParent(group,false);mount.localPosition=new Vector3(sign.x,sign.y,sign.z);
                    mount.localRotation=Quaternion.Euler(0,sign.yaw,0);
                    c.indoor.Add(mount);
                    Structure(mount,Vector3.zero,new Vector3(sign.width,.30f,.065f),sign.tint);
                    // Rear tabs meet the real wall/jamb faces rather than hanging in open circulation.
                    for(int i=-1;i<=1;i+=2)
                        Structure(mount,new Vector3(i*(sign.width*.5f-.075f),0,.045f),new Vector3(.15f,.22f,.10f),0x65747a);
                    var words=new GameObject(sign.title).AddComponent<TextMesh>();
                    words.transform.SetParent(mount,false);words.transform.localPosition=new Vector3(0,0,-.036f);
                    words.anchor=TextAnchor.MiddleCenter;words.alignment=TextAlignment.Center;
                    words.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    words.GetComponent<MeshRenderer>().sharedMaterial=words.font.material;
                    words.fontSize=57;words.fontStyle=FontStyle.Bold;words.characterSize=Mathf.Min(.046f,sign.width/Mathf.Max(1,sign.title.Length*5.8f));
                    words.color=Tint(0xffecd4);words.text=sign.title;
                }
            }
            Transform Add(float x,float y,float z,float w,float b,float d,int tone,bool outdoor=false)
            {
                var m=Structure(group,new Vector3(x,y,z),new Vector3(w,b,d),tone);
                (outdoor?c.facade:c.indoor).Add(m);return m;
            }
            if(h.id==Parcel.Cinema)
            {
                TextSign("REGENT   /   CINEMA",0,3.32f,-h.d-.16f,6.6f,0x712c43,true);
                var marquee=Rent("CinemaMarquee",group.position+new Vector3(0,2.39f,-h.d-.62f));
                c.models.Add(marquee);c.facade.Add(marquee);
                foreach(var rr in marquee.GetComponentsInChildren<Renderer>(true))
                {
                    var mats=rr.sharedMaterials;
                    for(int i=0;i<mats.Length;i++)if(mats[i].name=="CinemaMarqueeBulb")c.cinemaMarquee.Add((rr,i));
                }
                for(int side=-1;side<=1;side+=2)
                    for(int j=0;j<4;j++)
                    {
                        var at=group.position+new Vector3(side*(h.w-.17f),.58f,h.Divider-h.z+1.05f+j*1.47f);
                        var acoustic=Rent("CinemaAcousticPanel",at,side<0?90:-90);
                        c.models.Add(acoustic);c.indoor.Add(acoustic);
                    }
                var surround=Rent("CinemaScreenSurround",group.position+new Vector3(0,.60f,h.d-.19f));
                c.models.Add(surround);c.indoor.Add(surround);
                c.stageScreen=Add(0,1.67f,h.d-.268f,6.75f,1.69f,.035f,0x928473).GetComponent<Renderer>();
                Add(0,.05f,h.d-1.07f,6.8f,.115f,1.08f,0x492939);
                for(int a=-1;a<=1;a+=2)Add(a*.72f,.08f,h.Divider-h.z+3,.062f,.015f,4.91f,0xd9aa6b);
            }
            else if(h.id==Parcel.ProjectionBooth)
            {
                TextSign("FINAL SCREENING",-2.08f,2.30f,h.Divider-h.z-.15f,3.95f,0x692e3e,false);
            }
            else if(h.id==Parcel.Graveyard)
            {
                TextSign("WILLOW   CEMETERY",0,2.95f,-h.d-.18f,5.37f,0x37463c,true);
                var yard=c.grounds=new GameObject("Memorial garden").transform;
                yard.position=group.position;
                foreach(var b in h.grounds)
                {
                    Structure(yard,new Vector3(b.x-h.x,.09f,b.z-h.z),new Vector3(b.w+.25f,.16f,b.d+.17f),0x4b4b40);
                    Structure(yard,new Vector3(b.x-h.x,.5f,b.z-h.z),new Vector3(b.w,.75f,b.d),0x77736a);
                }
            }
            else if(h.id==Parcel.Crypt)
            {
                TextSign("MEMORIAL VAULT",0,2.39f,h.Divider-h.z-.15f,3.77f,0x4f4844,false);
                foreach(int side in new[]{-1,1})
                {
                    Add(side*(h.w-.55f),.63f,2.8f,.42f,1.22f,2.62f,0x696359);
                    Add(side*(h.w-.56f),1.09f,-2.2f,.53f,.22f,.32f,0xae855b);
                }
            }
            else if(h.id==Parcel.AirportCargo)
            {
                TextSign("AIR CARGO   /   02",0,3.28f,-h.d-.23f,6.8f,0x174453,true);
                MountedAirportSigns();
                c.tiles=VisualMesh("Quad").transform;c.tiles.SetParent(group,false);
                c.tiles.localPosition=Vector3.up*.003f;c.tiles.localRotation=Quaternion.Euler(90,0,0);
                c.tiles.localScale=new Vector3(2*h.w-.21f,2*h.d-.21f,1);
                c.tiles.GetComponent<Renderer>().sharedMaterial=art.MallGarageFinish(true);
                for(int side=-1;side<=1;side+=2)
                {
                    Add(side*2,.017f,-3.75f,.08f,.01f,4.2f,0xe2b843);
                    for(int i=0;i<6;i++)Add(side*(2.6f+i*.59f),.017f,-1.96f,.33f,.018f,.1f,0xe2b843);
                }
            }
            else if(h.id==Parcel.AirportTerminal)
            {
                TextSign("GREYWOOD   /   AIRPORT",0,3.35f,-h.d-.21f,7.8f,0x284951,true);
                MountedAirportSigns();
                var floor=VisualMesh("Quad");floor.name="Regional terminal durable floor";c.tiles=floor.transform;c.tiles.SetParent(group,false);
                c.tiles.SetPositionAndRotation(new Vector3(h.x,h.Elevation+.062f,h.z),Quaternion.Euler(90,0,0));
                c.tiles.localScale=new Vector3(h.w*2-.19f,h.d*2-.19f,1);
                floor.GetComponent<Renderer>().sharedMaterial=art.TerminalFloorFinish;
                float divider=h.Divider-h.z;
                var board=Rent("AirportFlightBoard",group.position+new Vector3(0,1.60f,divider-.20f),180);
                c.models.Add(board);c.indoor.Add(board);
                foreach(var rr in board.GetComponentsInChildren<Renderer>(true))
                {
                    var mats=rr.sharedMaterials;
                    for(int j=0;j<mats.Length;j++)if(mats[j].name=="AirportScreen"){c.airportBoardScreen=rr;c.airportBoardSlot=j;}
                }
                var label=new GameObject("Grounded flight status board").AddComponent<TextMesh>();
                label.transform.SetParent(group,false);label.transform.localPosition=new Vector3(0,1.94f,divider-.31f);
                label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                label.GetComponent<MeshRenderer>().sharedMaterial=label.font.material;label.fontSize=55;label.fontStyle=FontStyle.Bold;label.characterSize=.039f;label.color=Tint(0xcdedea);
                label.text=Tr("EVACUATION FLIGHT • GROUNDED");c.airportBoardText=label;c.indoor.Add(label.transform);
                for(int i=-3;i<=3;i++)Add(i*1.1f,.06f,-h.d-2.04f,.49f,.025f,.10f,0xe9be68,true);
            }
            else if(h.id==Parcel.AirportCabin)
            {
                var apron=c.grounds=new GameObject("Runway and wings").transform;apron.position=group.position;
                Structure(apron,new Vector3(0,.017f,0),new Vector3(17,.035f,22),0x62635c);
                // Threshold, illuminated edge lines and a service taxiway to cargo.
                Structure(apron,new Vector3(0,.012f,17),new Vector3(17,.034f,12.05f),0x585956);
                Structure(apron,new Vector3(-13.5f,.012f,-12.8f),new Vector3(16,.034f,5.6f),0x696a62);
                Structure(apron,new Vector3(-13.5f,.034f,-12.65f),new Vector3(15,.008f,.105f),0xe7b84a);
                Structure(apron,new Vector3(0,.01f,-14),new Vector3(12,.03f,6),0x656660);
                Structure(apron,new Vector3(0,.035f,-14),new Vector3(.11f,.01f,5.85f),0xe7b84a);
                for(int s=-1;s<=1;s+=2)
                {
                    Structure(apron,new Vector3(s*7.85f,.04f,6),new Vector3(.13f,.012f,33),0xe2e0ce);
                    for(int i=0;i<6;i++)Structure(apron,new Vector3(s*(1.5f+i),.041f,20.2f),new Vector3(.5f,.012f,3.6f),0xf5efda);
                    for(int i=0;i<9;i++)Structure(apron,new Vector3(s*8.15f,.061f,-10+i*4),new Vector3(.14f,.07f,.22f),0x5daddf,true);
                }
                for(int i=0;i<3;i++)Structure(apron,new Vector3(0,.041f,11+i*2.7f),new Vector3(.25f,.016f,1.5f),0xeeeece);
                var floor=VisualMesh("Quad");floor.name="Grounded aircraft cabin carpet";
                c.tiles=floor.transform;c.tiles.SetParent(group,false);
                c.tiles.SetPositionAndRotation(new Vector3(h.x,h.Elevation+.062f,h.z),Quaternion.Euler(90,0,0));
                c.tiles.localScale=new Vector3(h.w*2-.19f,h.d*2-.19f,1);
                floor.GetComponent<Renderer>().sharedMaterial=art.AircraftFloorFinish;
                for(int side=-1;side<=1;side+=2)
                {
                    // Exactly outside original physical side wall, no protrusion
                    // through the passenger cutaway. Static external artwork only.
                    var wing=art.Place(side<0?"AirportWingLeft":"AirportWingRight",apron.position+new Vector3(side*(h.w+2.525f),.37f,.22f));
                    wing.SetParent(apron,true);
                    for(int row=0;row<5;row++)
                    {
                        var bin=Rent("AirportOverheadBin",group.position+new Vector3(side*(h.w-.24f),1.96f,-5.35f+row*1.62f),side<0?90:-90);
                        c.models.Add(bin);c.indoor.Add(bin);
                    }
                }
                // Small flush side paint on the real upper shoulder above the cabin windows.
                for(int side=-1;side<=1;side+=2)
                {
                    var words=new GameObject("Aircraft relief livery").AddComponent<TextMesh>();
                    words.transform.SetParent(group,false);
                    words.transform.localPosition=new Vector3(side*(h.w+.15f),2.17f,-3.35f);
                    words.transform.localRotation=Quaternion.Euler(0,-side*90,0);
                    words.anchor=TextAnchor.MiddleCenter;words.alignment=TextAlignment.Center;
                    words.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    words.GetComponent<MeshRenderer>().sharedMaterial=words.font.material;words.fontSize=57;
                    words.characterSize=.046f;words.fontStyle=FontStyle.Bold;words.color=Tint(0x344c56);
                    words.text="GREYWOOD / RELIEF 07";c.facade.Add(words.transform);
                }
                TextSign("COCKPIT",0,2.29f,4.56f,1.62f,0x344c56,false);
            }
            else if(h.id==Parcel.ZooAnnex)
            {
                TextSign("WILDLIFE PARK  /  HABITATS",0,3.30f,-h.d-.19f,7.6f,0x43583c,true);
                TextSign("PREDATOR HOUSE",-h.w*.5f,2.42f,h.Divider-h.z-.17f,3.56f,0x543d32,false);
                TextSign("WOODLAND",h.w*.5f,2.42f,h.Divider-h.z-.17f,3.29f,0x3c503b,false);
                foreach(var b in h.grounds)Add(b.x-h.x,.35f,b.z-h.z,b.w,.7f,b.d,0x77705c);
                Add(-4.81f,.55f,4.43f,1.42f,1.13f,.75f,0x5e5038);
            }
            else if(h.id==Parcel.Zoo)
            {
                TextSign("GREYWOOD   WILDLIFE PARK",0,3.32f,-h.d-.2f,7.9f,0x33573b,true);
                TextSign("QUARANTINE",-h.w*.5f,2.41f,h.Divider-h.z-.17f,3.12f,0x424e39,false);
                TextSign("WATER HABITAT",h.w*.5f,2.41f,h.Divider-h.z-.17f,3.4f,0x315551,false);
                Add(4.71f,.08f,3.87f,4.43f,.10f,3.63f,0x335d5d);
                foreach(var b in h.grounds)
                    Add(b.x-h.x,.34f,b.z-h.z,b.w,.64f,b.d,0x77745c);
            }
            else
            {
                string title=h.id==Parcel.TestZone?"RED CORDON  /  CHECKPOINT":h.id==Parcel.ObservationPost?"OBSERVATION POST":h.id==Parcel.TestBunker?"SHELTER  /  CHECKPOINT":h.id==Parcel.CinderBunker?"UNDERGROUND SHELTER":"CINDER  /  RESEARCH ARCHIVE";
                TextSign(title,0,h.below==null?3.17f:2.43f,h.below==null?-h.d-.17f:h.Divider-h.z-.16f,5.7f,0x69533a,h.below==null);
                if(h.id==Parcel.TestZone)
                {
                    var yard=c.grounds=new GameObject("Cinder boundary").transform;yard.position=group.position;
                    for(int i=0;i<9;i++)
                    {
                        var marker=Structure(yard,new Vector3(8.1f,.072f,-9.2f+i*2.28f),new Vector3(1.06f,.11f,.39f),i%2==0?0xcf9f51:0x424747);
                        marker.transform.localRotation=Quaternion.Euler(0,39,0);
                    }
                }
            }
        }

        void UpdateAirportBoard(Chunk c,bool inside)
        {
            if(!c.airportBoardText)return;
            bool live=c.parcel.Power;
            bool visible=live&&inside&&game.Revealed(c.parcel,c.airportBoardText.transform.position.x,c.airportBoardText.transform.position.z);
            var txt=c.airportBoardText;txt.gameObject.SetActive(visible);
            if(visible)
            {
                string label=Tr("EVACUATION FLIGHT • GROUNDED");if(txt.text!=label)txt.text=label;
            }
            if(c.airportBoardScreen&&c.airportBoardPower!=live)
            {
                c.airportBoardPower=live;var block=new MaterialPropertyBlock();
                c.airportBoardScreen.GetPropertyBlock(block,c.airportBoardSlot);
                block.SetColor("_BaseColor",live?Tint(0x3e7076):Tint(0x26383a));
                block.SetColor("_EmissionColor",live?new Color(.07f,.18f,.20f):Color.black);
                c.airportBoardScreen.SetPropertyBlock(block,c.airportBoardSlot);
            }
        }
        void UpdateCinemaMarquee(Chunk c)
        {
            if(c.cinemaMarquee.Count==0)return;
            bool live=c.parcel.Power;if(c.cinemaMarqueeOn==live)return;c.cinemaMarqueeOn=live;
            foreach(var binding in c.cinemaMarquee)
            {
                if(!binding.renderer)continue;
                var block=new MaterialPropertyBlock();binding.renderer.GetPropertyBlock(block,binding.index);
                block.SetColor("_BaseColor",live?Tint(0xe9c889):Tint(0x746251));
                block.SetColor("_EmissionColor",live?new Color(.68f,.37f,.12f):Color.black);
                binding.renderer.SetPropertyBlock(block,binding.index);
            }
        }

        sealed class ZooRig
        {
            public Transform root,body,jaw,tail,neck,head;
            public readonly Transform[] limb=new Transform[4],knee=new Transform[4];
            public Vector3 previous;
            public float phase,motion,carcassSupport,deathPoseTime;
            public bool detailedDeer,deerPoseInitialized,detailedBear;
            public CountySeason deerSeason;
            public readonly Transform[] hoof=new Transform[4],ears=new Transform[2];
            public readonly float[] deerAnkleY=new float[4],deerAnkleZ=new float[4];
            public readonly List<DeerBinding> deerBindings=new();
        }
        readonly Dictionary<Infected,ZooRig> zooRigs=new();
        readonly List<Infected> zooRetire=new();
        ZooRig MakeZooRig(Infected e)
        {
            if(e.zooAnimal==3)return MakeWildDeerRig(e);
            if(e.zooAnimal==6)return MakeDetailedBear();
            bool wolf=e.zooAnimal==1,croc=e.zooAnimal==2,deer=e.zooAnimal==3,lion=e.zooAnimal==4,
                chimp=e.zooAnimal==5,bear=e.zooAnimal==6,snake=e.zooAnimal==7;
            bool upright=wolf || deer || lion || chimp || bear;
            var r=new ZooRig{root=new GameObject(wolf?"Quarantine wolf":croc?"Habitat crocodile":deer?"Woodland deer":lion?"Habitat lion":chimp?"Habitat chimpanzee":bear?"Woodland bear":"Habitat snake").transform};
            r.body=new GameObject("Animal body").transform;r.body.SetParent(r.root,false);
            Transform Part(string name,Transform parent,float x,float y,float z,float w,float h,float d,int color,bool rounded=true)
            {
                var mesh=VisualMesh(rounded?"Sphere":"Cube");
                mesh.name=name;var t=mesh.transform;t.SetParent(parent,false);
                t.localPosition=new Vector3(x,y,z);t.localScale=new Vector3(w,h,d);
                var rr=mesh.GetComponent<Renderer>();PrepareDeerFinish();rr.sharedMaterial=deerFinish;
                ZooFinish(rr,color,wolf||lion||chimp||bear);
                return t;
            }
            int coat=wolf?0x594e46:croc?0x555b3c:deer?0x81664d:lion?0x97683e:chimp?0x4f4844:bear?0x4a3c31:0x776346;
            int under=wolf?0x826f61:croc?0x7b7955:deer?0xb5a17f:lion?0xba9360:chimp?0x72665d:bear?0x69534a:0x9d8754;
            if(deer)r.root.localScale=e.wildDeer&&e.id!=Expedition.FirstWildDeer?new Vector3(.77f,1.42f,1.06f):new Vector3(.83f,1.55f,1.14f);
            if(lion)r.root.localScale=new Vector3(1.3f,1.19f,1.27f);
            if(chimp)r.root.localScale=new Vector3(.99f,1.06f,.68f);
            if(bear)r.root.localScale=new Vector3(1.8f,1.52f,1.43f);
            if(snake)r.root.localScale=new Vector3(.36f,.64f,1.55f);
            float height=upright?.52f:snake?.14f:.24f;
            Part("Haunch and back",r.body,0,height,0,wolf?.43f:.54f,wolf?.49f:.31f,wolf?1.01f:1.24f,coat);
            Part("Neck",r.body,0,height+.12f,.47f,wolf?.31f:.49f,wolf?.33f:.25f,.42f,under);
            Part("Head",r.body,0,height+.13f,.68f,wolf?.29f:.45f,wolf?.29f:.22f,.53f,coat);
            r.jaw=new GameObject("Jaw").transform;r.jaw.SetParent(r.body,false);r.jaw.localPosition=new Vector3(0,height+.05f,.73f);
            Part("Muzzle",r.jaw,0,-.025f,wolf?.18f:.29f,wolf?.21f:.36f,.11f,wolf?.29f:.52f,under);
            r.tail=new GameObject("Tail").transform;r.tail.SetParent(r.body,false);r.tail.localPosition=new Vector3(0,height-.08f,-.43f);
            var tail=Part("Tail segment",r.tail,0,-.12f,wolf?-.29f:-.47f,wolf?.17f:.32f,.16f,wolf?.66f:1.04f,coat);
            tail.localRotation=Quaternion.Euler(wolf?27:6,0,0);
            if(lion)Part("Mane",r.body,0,.61f,.53f,.46f,.56f,.39f,0x513623);
            if(bear)Part("Shoulder hump",r.body,0,.64f,.21f,.59f,.42f,.52f,coat);
            if(snake)
                for(int i=0;i<5;i++)Part("Coil section",r.tail,Mathf.Sin(i)*.2f,.01f,-.36f-i*.17f,.32f-i*.028f,.20f,.27f,coat);
            for(int side=-1;side<=1;side+=2)
            {
                if(deer && (!e.zooHealthy||e.wildDeer&&e.id==Expedition.FirstWildDeer))Part("Antler",r.body,side*.115f,.92f,.67f,.067f,.34f,.055f,0xc7b497,false).localEulerAngles=new Vector3(16,0,side*-35);
                if(wolf || deer || bear)Part("Ear",r.body,.105f*side,height+.31f,.62f,.081f,.22f,.095f,under,false).localEulerAngles=new Vector3(17,0,-side*14);
                Part("Eye",r.body,(wolf?.12f:.19f)*side,height+.193f,.79f,.045f,.046f,.047f,0xe2b771);
            }
            for(int i=0;i<4;i++)
            {
                int side=i%2==0?-1:1;
                var leg=r.limb[i]=new GameObject("Leg").transform;leg.SetParent(r.body,false);
                leg.localPosition=new Vector3(side*(wolf?.15f:.23f),height,i<2?.32f:-.33f);
                if(!upright)leg.localEulerAngles=new Vector3(0,0,side*37);
                Part("Leg",leg,0,upright?-.22f:-.12f,0,wolf?.128f:.17f,upright?.53f:.24f,.15f,coat);
                Part("Paw",leg,0,upright?-.442f:-.21f,.062f,wolf?.13f:.16f,.10f,.24f,under);
                if(snake)leg.gameObject.SetActive(false);
            }
            return r;
        }
        void DrawZooAnimals(float dt)
        {
            zooRetire.Clear();
            foreach(var pair in zooRigs)
            {
                if(!game.enemies.Contains(pair.Key) || game.Range(pair.Key.x,pair.Key.z)>26)
                    zooRetire.Add(pair.Key);
                else if(pair.Value.root && (pair.Key.level!=game.level || game.Range(pair.Key.x,pair.Key.z)>20 ||
                    !game.VisibleAt(pair.Key.x,pair.Key.z)||!game.WildCarcassVisible(pair.Key)))pair.Value.root.gameObject.SetActive(false);
            }
            foreach(var key in zooRetire){Destroy(zooRigs[key].root.gameObject);zooRigs.Remove(key);}
            foreach(var e in game.enemies)
            {
                if(e.zooAnimal==0 || e.level!=game.level || game.Range(e.x,e.z)>20 || !game.VisibleAt(e.x,e.z)||!game.WildCarcassVisible(e))continue;
                if(!zooRigs.TryGetValue(e,out var r))zooRigs[e]=r=MakeZooRig(e);
                bool reappearing=!r.root.gameObject.activeSelf;
                r.root.gameObject.SetActive(true);
                var pos=Footing(e.x,e.z);
                if(reappearing){r.previous=pos;r.motion=0;}
                var shift=pos-r.previous;shift.y=0;
                float travel=shift.magnitude;
                if(travel>1)travel=0;
                if(travel>.002f)r.root.rotation=Quaternion.RotateTowards(r.root.rotation,Quaternion.LookRotation(shift),360*dt);
                r.root.position=pos+Vector3.up*(e.zooAnimal==5 && e.Hidden?.59f:0);r.previous=pos;
                if(r.detailedDeer){PoseDetailedDeer(r,e,dt,travel);continue;}
                if(r.detailedBear){PoseDetailedBear(r,e,dt,travel);continue;}
                r.phase+=travel*(e.zooAnimal==1?9.5f:6);
                float stride=travel>.002f?1:0;
                r.body.localPosition=Vector3.up*(.026f*stride*Mathf.Sin(r.phase*2));
                r.body.localRotation=Quaternion.RotateTowards(r.body.localRotation,e.hp<=0?Quaternion.Euler(0,0,79):Quaternion.identity,dt*170);
                if(e.hp<=0)r.body.localPosition+=Vector3.down*(e.zooAnimal==1?.09f:.04f);
                r.tail.localRotation=Quaternion.Euler(0,19*Mathf.Sin(r.phase),0);
                r.jaw.localRotation=Quaternion.Euler(e.wind>0?24:0,0,0);
                for(int i=0;i<4;i++)r.limb[i].localRotation=Quaternion.Euler((i==0 || i==3?1:-1)*stride*31*Mathf.Sin(r.phase),0,e.zooAnimal is 2 or 7?(i%2==0?-38:38):0);
            }
        }
    }
}
