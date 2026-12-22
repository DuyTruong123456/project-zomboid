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
            else if(h.id==Parcel.AirportTerminal)
            {
                TextSign("GREYWOOD   /   AIRFIELD",0,3.35f,-h.d-.21f,7.8f,0x284951,true);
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
                TextSign("CHECK-IN",-6.35f,2.26f,-h.d+1.75f,2.5f,0x375b67,false);
                TextSign("DEPARTURES",-6.35f,2.26f,-2.2f,2.5f,0x375b67,false);
                TextSign("APRON / GATE",0,2.32f,h.d-.17f,3.3f,0x375b67,false);
                TextSign("DISPATCH",-4.55f,2.34f,h.Divider-h.z-.15f,3.0f,0x2a4956,false);
                TextSign("BAGGAGE",4.55f,2.34f,h.Divider-h.z-.15f,3.0f,0x2a4956,false);
                for(int i=-3;i<=3;i++)Add(i*1.1f,.06f,-h.d-2.04f,.49f,.025f,.10f,0xe9be68,true);
            }
            else if(h.id==Parcel.AirportCabin)
            {
                var apron=c.grounds=new GameObject("Runway and wings").transform;apron.position=group.position;
                Structure(apron,new Vector3(0,.017f,0),new Vector3(17,.035f,22),0x62635c);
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
                TextSign("RELIEF FLIGHT",0,2.69f,-h.d-.15f,3.54f,0x34595f,true);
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
            public float phase;
        }
        readonly Dictionary<Infected,ZooRig> zooRigs=new();
        readonly List<Infected> zooRetire=new();
        ZooRig MakeWildDeerRig(Infected e)
        {
            bool buck=e.id==Expedition.FirstWildDeer;
            var r=new ZooRig{root=new GameObject("Woodland deer").transform};r.root.localScale=Vector3.one*(buck?1.05f:.93f);
            Transform Joint(string name,Transform parent,Vector3 pos)
            {var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=pos;return t;}
            r.body=Joint("Deer articulated body",r.root,Vector3.zero);
            int coat=buck?0x876548:e.id%2==0?0x9f7f59:0x76604a,light=0xc4af8c,black=0x312d28;
            Transform Part(string name,Transform parent,Vector3 pos,Vector3 dimensions,int color,string shape="Sphere")
            {
                var o=VisualMesh(shape);o.name=name;var t=o.transform;t.SetParent(parent,false);t.localPosition=pos;t.localScale=dimensions;
                var renderer=o.GetComponent<Renderer>();renderer.sharedMaterial=Enamel(color);
                var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",Tint(color));block.SetFloat("_Metallic",0);block.SetFloat("_Smoothness",.09f);renderer.SetPropertyBlock(block);return t;
            }
            void Link(string name,Transform parent,Vector3 from,Vector3 to,float width,int color)
            {var axis=to-from;var part=Part(name,parent,(from+to)*.5f,new Vector3(width,axis.magnitude*.5f,width),color,"Cylinder");part.localRotation=Quaternion.FromToRotation(Vector3.up,axis);}
            Part("Lean torso",r.body,new Vector3(0,.85f,0),new Vector3(.43f,.38f,1.06f),coat);
            Part("Chest",r.body,new Vector3(0,.88f,.33f),new Vector3(.40f,.43f,.44f),coat);
            Part("Hind haunch",r.body,new Vector3(0,.84f,-.33f),new Vector3(.42f,.42f,.43f),coat);
            Part("Pale belly",r.body,new Vector3(0,.72f,-.01f),new Vector3(.31f,.17f,.73f),light);
            r.neck=Joint("Wild deer articulated neck",r.body,new Vector3(0,.91f,.28f));
            var neck=Part("Slender raised neck",r.neck,new Vector3(0,.17f,.16f),new Vector3(.25f,.49f,.27f),coat);
            neck.localRotation=Quaternion.Euler(35,0,0);
            r.head=Joint("Deer head and ears",r.neck,new Vector3(0,.34f,.26f));
            Part("Deer head",r.head,new Vector3(0,.008f,.05f),new Vector3(.25f,.23f,.32f),coat);
            r.jaw=Joint("Muzzle",r.head,new Vector3(0,-.06f,.15f));
            Part("Narrow muzzle",r.jaw,new Vector3(0,0,.043f),new Vector3(.17f,.115f,.23f),light);
            Part("Dark nose",r.jaw,new Vector3(0,.012f,.144f),new Vector3(.105f,.068f,.055f),black);
            foreach(int side in new[]{-1,1})
            {
                var ear=Part("Pointed ear",r.head,new Vector3(side*.12f,.13f,-.04f),new Vector3(.080f,.23f,.09f),coat);
                ear.localRotation=Quaternion.Euler(-20,0,side*-31);
                Part("Inner ear",ear,new Vector3(0,0,.036f),new Vector3(.61f,.7f,.22f),light);
                Part("Eye",r.head,new Vector3(side*.117f,.033f,.11f),new Vector3(.039f,.041f,.047f),black);
                if(buck)
                {
                    var a=new Vector3(side*.075f,.10f,-.035f);var b=new Vector3(side*.20f,.36f,-.12f);
                    var end=new Vector3(side*.29f,.51f,-.19f);
                    Link("Antler beam",r.head,a,b,.045f,0xc8b59a);Link("Antler upper",r.head,b,end,.032f,0xc8b59a);
                    Link("Antler branch",r.head,Vector3.Lerp(a,b,.55f),new Vector3(side*.15f,.40f,.035f),.028f,0xc8b59a);
                    Link("Antler tine",r.head,b,new Vector3(side*.31f,.42f,-.02f),.025f,0xc8b59a);
                }
            }
            r.tail=Joint("Short deer tail",r.body,new Vector3(0,.92f,-.53f));
            Part("White tail tuft",r.tail,new Vector3(0,-.035f,-.08f),new Vector3(.19f,.16f,.25f),light).localRotation=Quaternion.Euler(-25,0,0);
            for(int i=0;i<4;i++)
            {
                int side=i%2==0?-1:1;bool front=i<2;
                var thigh=r.limb[i]=Joint("Deer upper leg",r.body,new Vector3(side*.155f,.79f,front?.30f:-.32f));
                var upper=Part("Upper leg",thigh,new Vector3(0,-.17f,front?0:.035f),new Vector3(front?.11f:.15f,.39f,.13f),coat);
                if(!front)upper.localRotation=Quaternion.Euler(-12,0,0);
                var knee=r.knee[i]=Joint("Deer knee",thigh,new Vector3(0,-.35f,front?0:.065f));
                Part("Lower slender leg",knee,new Vector3(0,-.17f,-.022f),new Vector3(.071f,.37f,.079f),coat);
                Part("Cloven hoof",knee,new Vector3(0,-.365f,.027f),new Vector3(.10f,.095f,.16f),black);
            }
            return r;
        }
        ZooRig MakeZooRig(Infected e)
        {
            if(e.wildDeer)return MakeWildDeerRig(e);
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
                mesh.GetComponent<Renderer>().sharedMaterial=Enamel(color);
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
                r.root.gameObject.SetActive(true);
                var pos=Footing(e.x,e.z);
                var shift=pos-r.previous;shift.y=0;
                float travel=shift.magnitude;
                if(travel>1)travel=0;
                if(travel>.002f)r.root.rotation=Quaternion.RotateTowards(r.root.rotation,Quaternion.LookRotation(shift),360*dt);
                r.root.position=pos+Vector3.up*(e.zooAnimal==5 && e.Hidden?.59f:0);r.previous=pos;r.phase+=travel*(e.zooAnimal==1?9.5f:6);
                float stride=travel>.002f?1:0;
                r.body.localPosition=Vector3.up*(.026f*stride*Mathf.Sin(r.phase*2));
                r.body.localRotation=Quaternion.RotateTowards(r.body.localRotation,e.hp<=0?Quaternion.Euler(0,0,79):Quaternion.identity,dt*170);
                if(e.hp<=0)r.body.localPosition+=Vector3.down*(e.zooAnimal==1?.09f:.04f);
                r.tail.localRotation=Quaternion.Euler(0,19*Mathf.Sin(r.phase),0);
                r.jaw.localRotation=Quaternion.Euler(e.wind>0?24:0,0,0);
                if(e.wildDeer)
                {
                    float amplitude=e.wildFear>0?43:24;
                    for(int i=0;i<4;i++)
                    {
                        float offset=(i==0||i==3?0:Mathf.PI),phase=r.phase+offset;
                        r.limb[i].localRotation=Quaternion.Euler(stride*amplitude*Mathf.Sin(phase),0,0);
                        r.knee[i].localRotation=Quaternion.Euler(-stride*Mathf.Max(0,Mathf.Sin(phase+.8f))*31,0,0);
                    }
                    bool graze=e.hp>0&&e.wildFear<=0&&stride==0&&e.wildPause>1;
                    r.neck.localRotation=Quaternion.RotateTowards(r.neck.localRotation,Quaternion.Euler(graze?38:e.wildFear>0?-8:0,0,0),dt*85);
                    r.head.localRotation=Quaternion.Euler(graze?12:0,stride==0&&e.hp>0?Mathf.Sin(clock*.72f+e.id)*9:0,0);
                }
                else for(int i=0;i<4;i++)r.limb[i].localRotation=Quaternion.Euler((i==0 || i==3?1:-1)*stride*31*Mathf.Sin(r.phase),0,e.zooAnimal is 2 or 7?(i%2==0?-38:38):0);
            }
        }
    }
}
