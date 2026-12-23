using System.Collections.Generic;
using UnityEngine;

namespace Greywood
{
    // Sample the imported skeletal clips at traveled distance. Joint offsets are applied
    // after sampling, so a strike or a limp can blend over the gait without accumulating.
    sealed partial class ResidentView
    {
        readonly Transform jug,hikerDressing,fieldDressing,courierParcel;
        readonly Transform root,body,spine,head,pack,weapon,axe,pistol,rifle,knife,spear,hammer,helmet;
        readonly Transform[] arms=new Transform[2],elbows=new Transform[2],hands=new Transform[2];
        readonly Transform[] thighs=new Transform[2],knees=new Transform[2],feet=new Transform[2];
        readonly Transform[,,] fingers=new Transform[2,4,3];
        readonly Animation motion;
        readonly AnimationState idle,walk,run,maul,recoil;
        public string VisualModel {get;private set;}
        static readonly string[] Gaits={"walk","shamble","pursuit","trudge","drag"};
        static readonly float[] Strides={1.83f,1.44f,3.12f,1.53f,1.06f};
        readonly Transform[] toes=new Transform[2];
        Vector3 fallDirection;
        float clearance=1,guard;
        public void ApplyOriginLook(SurvivorOrigin origin)
        {
            // NPCs and infected do not share the player's cosmetic state.
            if(kind!=0 || originWear==null)return;
            if((uint)origin>=SurvivorBackground.Count)origin=SurvivorOrigin.Morgan;
            if(appliedOrigin==(int)origin)return;
            UpdatePlayerWetLook(0);
            appliedOrigin=(int)origin;SwitchOriginWear(origin);SwitchOriginHair(origin,false);ApplyOriginFace(origin);ApplyOriginPhysique(origin);SwitchOriginOutfit(origin,false);
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mats=renderer.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    if(origin==SurvivorOrigin.Morgan)
                    {
                        if(!MorganMaterialAppearance.Apply(renderer,i,mats[i]))renderer.SetPropertyBlock(null,i);
                        continue;
                    }
                    string name=mats[i].name;int color=name switch
                    {
                        "Skin"=>OriginHeadAppearance.Skin(origin),
                        "Iris"=>OriginHeadAppearance.IrisTint(origin),
                        "Cloth_jacket" or "Cloth_hoodie"=>SurvivorBackground.Accent(origin),
                        "Cloth_shirt"=>OriginOutfitAppearance.ShirtTint(origin),
                        "Cloth_jeans"=>OriginHeadAppearance.Jeans(origin),
                        "Hair_short04" or "Hair_short02" or "Hair_bob01" or "Hair_ponytail01" or "Hair_bob02"=>OriginHeadAppearance.HairTint(origin),
                        _=>-1
                    };
                    bool fabric=PlayerFabricAppearance.Fabric(name);
                    if(color<0&&!fabric){renderer.SetPropertyBlock(null,i);continue;}
                    var block=new MaterialPropertyBlock();
                    Color palette=color<0?mats[i].GetColor("_BaseColor"):(Color)new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255);
                    block.SetColor("_BaseColor",palette);
                    if(fabric)block.SetFloat("_Smoothness",OriginHeadAppearance.FabricGloss(name,mats[i].GetFloat("_Smoothness")));
                    if(mats[i].IsKeywordEnabled("_NORMALMAP"))block.SetFloat("_BumpScale",OriginFabricDetailAppearance.NormalStrength(name,origin));
                    if(name=="Skin")block.SetFloat("_Smoothness",OriginFabricDetailAppearance.SkinGloss(origin));
                    else if(name.StartsWith("Hair_"))block.SetFloat("_Smoothness",OriginFabricDetailAppearance.HairGloss(origin));
                    renderer.SetPropertyBlock(block,i);
                }
            }
            CachePlayerFabric();ClearPlayerDressing();
        }
        public Dictionary<GameObject,int> FramePortrait(Camera lens,int layer=28,bool fullBody=false,bool captureLayers=false,bool faceDetail=false,float faceAngle=0)
        {
            var layers=captureLayers?new Dictionary<GameObject,int>():null;
            foreach(var child in root.GetComponentsInChildren<Renderer>(true))
            {
                var obj=child.gameObject;
                if(layers!=null&&!layers.ContainsKey(obj))layers.Add(obj,obj.layer);
                obj.layer=layer;
            }
            lens.cullingMask=1<<layer;
            var center=head.position-Vector3.up*(faceDetail?-.015f:fullBody?.72f:.21f);
            if(faceDetail)
            {
                // The relaxed idle can turn the real head. Follow that pose to
                // show the face rather than the back of asymmetric hair.
                var ahead=Vector3.ProjectOnPlane(head.rotation*Quaternion.Inverse(restHead)*Vector3.forward,Vector3.up);
                if(ahead.sqrMagnitude<.01f)ahead=root.forward;
                var angle=Quaternion.AngleAxis(faceAngle,Vector3.up)*ahead.normalized;
                lens.transform.position=center+angle*2.2f+Vector3.up*.08f;
            }
            else lens.transform.position=center+root.forward*2.2f+root.right*.58f+Vector3.up*(fullBody?.10f:.22f);
            lens.transform.LookAt(center);
            return layers;
        }
        public bool PortraitVisible=>kind==0&&root&&root.gameObject.activeInHierarchy;
        public bool PortraitHelmetVisible=>helmet&&helmet.gameObject.activeSelf;
        public bool WardrobeHandsFree=>!weapon.gameObject.activeSelf&&!axe.gameObject.activeSelf&&!pistol.gameObject.activeSelf&&(!rifle||!rifle.gameObject.activeSelf)&&!knife.gameObject.activeSelf&&!spear.gameObject.activeSelf&&!hammer.gameObject.activeSelf;
        public Vector3 WorkGrip=>hands[1].position;
        public Vector3 Muzzle=>rifle && rifle.gameObject.activeSelf?rifle.position+rifle.up*.1f-rifle.right*.47f:pistol.position+pistol.up*.107f-pistol.right*.108f;
        readonly int kind;
        readonly Transform officerHelmet;
        readonly Transform wildHat;
        public InfectedVariant Variant{get;}
        public bool Armored=>officerHelmet!=null && !Firefighter;
        public bool Firefighter{get;}
        readonly Quaternion restSpine,restHead;
        readonly float size;
        float descent;
        float cycle,elapsed,moving,running,duck,fall,flinch;
        public ResidentShelterPose AppliedShelterPose {get;private set;}
        public float ShelterPoseWeight {get;private set;}
        public bool ResidentWashingPose {get;private set;}
        public float PlayerExhaustionWeight {get;private set;}
        public float PlayerLegLimpWeight {get;private set;}
        Vector3 previous,forward;
        bool initialized;
        public ResidentView(ArtLibrary art,int type,int id,bool armored=false,bool firefighter=false,InfectedVariant variant=InfectedVariant.Classic)
        {
            Identity=id;kind=type;Firefighter=firefighter;traumaMaterial=art.BaseFinish;Variant=variant;
            size=variant==InfectedVariant.Bramble?.94f:variant==InfectedVariant.Wader?1.095f:variant==InfectedVariant.Shade?.98f:
                type==3?1.21f:type==2?1.0f:type==0?1.075f:1.01f;
            root=new GameObject(type==0?(id==0?"Survivor":"Neighbor "+id):"Infected "+id).transform;
            VisualModel=InfectedModelAppearance.Desired(type,id,armored,firefighter,variant);
            if(!art.HasModel(VisualModel))VisualModel=InfectedModelAppearance.BaseModel(type);
            body=art.Place(VisualModel,Vector3.zero,0,size,type==0?-id:variant==InfectedVariant.Classic?type:9+(int)variant);
            body.SetParent(root,false);
            var bones=new Dictionary<string,Transform>();
            foreach(var t in body.GetComponentsInChildren<Transform>(true)) bones[t.name]=t;
            if(type==0)
            {
                bones["Cloth_hoodie"].gameObject.SetActive(false);
                bones["Cloth_shirt"].gameObject.SetActive(false);
            }

            spine=bones["spine_01"]; head=bones["head"];
            for(int i=0;i<2;i++)
            {
                string side=i==0?"_l":"_r";
                int digit=0;
                foreach(var name in new[]{"index","middle","ring","pinky"})
                {
                    for(int link=0;link<3;link++) fingers[i,digit,link]=bones[name+"_0"+(link+1)+side];
                    digit++;
                }
                arms[i]=bones["upperarm"+side]; elbows[i]=bones["lowerarm"+side]; hands[i]=bones["hand"+side];
                thighs[i]=bones["thigh"+side]; knees[i]=bones["calf"+side]; feet[i]=bones["foot"+side];toes[i]=bones["ball"+side];
            }
            if(type==0 && id==0){BuildOriginWear(art);BuildOriginHead(art,bones);BuildOriginFace(bones);BuildOriginPhysique(bones);CacheOriginOutfit(bones);ApplyPlayerFabricDetail(art);ApplyHealthyEyeFinish(art);}
            else if(type==0)BuildNeighborLook(art,bones,id);
            if(type==0 && id>0)
            {
                var wrap=GameObject.CreatePrimitive(PrimitiveType.Cylinder);wrap.name="Survivor field dressing";
                var axis=elbows[0].position-hands[0].position;
                wrap.transform.SetPositionAndRotation(Vector3.Lerp(elbows[0].position,hands[0].position,.37f),Quaternion.FromToRotation(Vector3.up,axis));
                wrap.transform.localScale=new Vector3(.126f,.07f,.126f);wrap.transform.SetParent(elbows[0],true);
                if(wrap.TryGetComponent<Collider>(out var c)){c.enabled=false;Object.Destroy(c);}
                var renderer=wrap.GetComponent<Renderer>();renderer.sharedMaterial=art.BaseFinish;
                var tint=new MaterialPropertyBlock();tint.SetColor("_BaseColor",new Color32(210,201,179,255));renderer.SetPropertyBlock(tint);
                fieldDressing=wrap.transform;wrap.SetActive(false);
            }
            if(type==0 && id==11)
            {
                // A visible leg dressing appears only after actual aid.
                var wrap=GameObject.CreatePrimitive(PrimitiveType.Cylinder);wrap.name="Hiker leg dressing";
                var axis=knees[0].position-feet[0].position;
                wrap.transform.SetPositionAndRotation(Vector3.Lerp(feet[0].position,knees[0].position,.47f),Quaternion.FromToRotation(Vector3.up,axis));
                wrap.transform.localScale=new Vector3(.185f,.055f,.185f);
                wrap.transform.SetParent(knees[0],true);
                if(wrap.TryGetComponent<Collider>(out var collider)){collider.enabled=false;Object.Destroy(collider);}
                var renderer=wrap.GetComponent<Renderer>();renderer.sharedMaterial=art.BaseFinish;
                var tint=new MaterialPropertyBlock();tint.SetColor("_BaseColor",new Color32(204,195,166,255));renderer.SetPropertyBlock(tint);
                hikerDressing=wrap.transform;wrap.SetActive(false);
            }
            if(id is Parcel.CinderStalker or Parcel.CinderCrawler or Parcel.CinderSubject or Parcel.CinderSoldier or Parcel.ContainmentDrifter or Parcel.CryptKeeper or Parcel.SwarmedCorpse)
            {
                var look=new MaterialPropertyBlock();
                Color tint=id==Parcel.CinderStalker?new Color(.49f,.62f,.58f):id==Parcel.CinderCrawler?new Color(.52f,.49f,.36f):
                    id==Parcel.CinderSubject?new Color(.59f,.55f,.57f):id==Parcel.CinderSoldier?new Color(.42f,.57f,.39f):
                    id==Parcel.ContainmentDrifter?new Color(.47f,.58f,.43f):new Color(.42f,.37f,.34f);
                look.SetColor("_BaseColor",tint);
                foreach(var skin in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))skin.SetPropertyBlock(look);
            }
            if(variant!=InfectedVariant.Classic)
                wildHat=WildOutfit(art,id,variant);
            if(type!=0){DressInfected(art,id,armored,firefighter,variant);DressCivilianHead(art,id);DressCivilianEyes(art,id);}
            restHead=Quaternion.Inverse(root.rotation)*head.rotation;
            restSpine=Quaternion.Inverse(root.rotation)*spine.rotation;
            if(armored || firefighter)
            {
                officerHelmet=art.Place("Helmet",head.position+Vector3.up*.13f,0,.96f);
                officerHelmet.name=firefighter?"Firefighter helmet":"Officer helmet";
                if(firefighter)
                {
                    var coating=new MaterialPropertyBlock();
                    coating.SetColor("_BaseColor",new Color(.41f,.19f,.07f));
                    foreach(var mesh in officerHelmet.GetComponentsInChildren<Renderer>())mesh.SetPropertyBlock(coating);
                }
                officerHelmet.SetParent(head,true);
            }
            if(kind==0)
            {
                pack=art.Place("Pack",Vector3.zero,0,.91f);
                weapon=art.Place("Bat",Vector3.zero);
                axe=art.Place("wooden_axe",Vector3.zero,0,1.27f);
                pistol=art.Place("service_pistol",Vector3.zero);
                if(id==0){rifle=art.Place("FieldRifle",Vector3.zero);rifle.SetParent(root,false);rifle.gameObject.SetActive(false);}
                knife=art.Place("Knife",Vector3.zero);
                spear=art.Place("Spear",Vector3.zero);
                hammer=art.Place("Hammer",Vector3.zero);
                helmet=art.Place("Helmet",Vector3.zero,0,.79f);
                if(id>0)
                {
                    courierParcel=new GameObject("Courier parcel").transform;courierParcel.SetParent(pack,false);
                    courierParcel.localPosition=new Vector3(0,-.10f,.19f);
                    void ParcelPart(string label,Vector3 pos,Vector3 size,int color)
                    {
                        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=label;
                        o.transform.SetParent(courierParcel,false);o.transform.localPosition=pos;o.transform.localScale=size;
                        if(o.TryGetComponent<Collider>(out var collider)){collider.enabled=false;Object.Destroy(collider);}
                        var renderer=o.GetComponent<Renderer>();renderer.sharedMaterial=art.BaseFinish;
                        var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255));
                        block.SetFloat("_Metallic",0);block.SetFloat("_Smoothness",.10f);renderer.SetPropertyBlock(block);
                    }
                    ParcelPart("Canvas supply bundle",Vector3.zero,new Vector3(.29f,.24f,.17f),0x9c8a6f);
                    foreach(int side in new[]{-1,1})ParcelPart("Cargo tie",new Vector3(side*.082f,0,.09f),new Vector3(.025f,.245f,.012f),0x3f4338);
                    ParcelPart("Supply label",new Vector3(0,.025f,.098f),new Vector3(.065f,.05f,.006f),0xe9dec4);
                    courierParcel.gameObject.SetActive(false);
                    jug=new GameObject("Water container").transform;
                    jug.SetParent(root,false);
                    var bottle=art.Place("plastic_bottle_gallon",Vector3.zero);
                    var bounds=bottle.GetComponentInChildren<Renderer>().bounds;
                    bottle.position=-bounds.center;bottle.SetParent(jug,false);
                    jug.localScale=Vector3.one*(.31f/Mathf.Max(.01f,bounds.size.y));
                    jug.gameObject.SetActive(false);
                }
                foreach(var prop in new[]{pack,pistol,axe,weapon,knife,spear,hammer,helmet}) prop.SetParent(root,false);
            }
            motion=body.GetComponent<Animation>();
            motion.playAutomatically=false;
            motion.Stop();
            idle=State(type==0?"idle_look":"lurk");walk=State(Gaits[type]);
            if(type==0) run=State("run");
            else {maul=State("maul");recoil=State("recoil");}
            motion.cullingType=AnimationCullingType.AlwaysAnimate;
            elapsed=id*.77f;
            forward=Quaternion.Euler(0,type==0?126:id*79,0)*Vector3.forward;
        }
        // Accessories are painted, low-poly gameplay silhouettes attached to the live skeleton.
        Transform WildOutfit(ArtLibrary art,int id,InfectedVariant variant)
        {
            Transform Shape(string name,PrimitiveType mesh,Transform parent,Vector3 center,Vector3 shape,int color,float tilt=0)
            {
                var obj=GameObject.CreatePrimitive(mesh);obj.name=name;
                obj.transform.SetPositionAndRotation(center,Quaternion.Euler(0,0,tilt));
                obj.transform.localScale=shape;
                obj.transform.SetParent(parent,true);
                if(obj.TryGetComponent<Collider>(out var collider)){collider.enabled=false;Object.Destroy(collider);}
                var r=obj.GetComponent<Renderer>();r.sharedMaterial=art.BaseFinish;
                var tint=new MaterialPropertyBlock();
                tint.SetColor("_BaseColor",new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255));
                r.SetPropertyBlock(tint);
                return obj.transform;
            }
            if(variant==InfectedVariant.Bramble)
            {
                // The bedroll and narrow olive shoulders still read when the lurker crouches or falls.
                var center=spine.position+Vector3.up*.12f-Vector3.forward*.14f;
                Shape("Bramble canvas pack",PrimitiveType.Cube,spine,center,new Vector3(.31f,.38f,.19f),0x5f573b,(id%3-1)*7);
                Shape("Bramble bedroll",PrimitiveType.Capsule,spine,center+Vector3.up*.18f,
                    new Vector3(.13f,.245f,.12f),0xbc9c69,89);
                return Shape("Bramble knit cap",PrimitiveType.Sphere,head,head.position+Vector3.up*.175f,
                    new Vector3(.215f,.125f,.235f),0x56633c);
            }
            if(variant==InfectedVariant.Wader)
            {
                var hood=Shape("Wader waterproof hood",PrimitiveType.Sphere,head,
                    head.position+Vector3.up*.137f-Vector3.forward*.048f,
                    new Vector3(.272f,.248f,.247f),0x4f8693);
                Shape("Wader rain visor",PrimitiveType.Cube,hood,head.position+Vector3.up*.20f+Vector3.forward*.091f,
                    new Vector3(.235f,.046f,.15f),0x84a8a5);
                // Use the ankle and calf rather than free objects so pieces follow the real gait.
                for(int j=0;j<2;j++)
                    Shape("Wader rubber gaiter",PrimitiveType.Capsule,knees[j],
                        Vector3.Lerp(feet[j].position,knees[j].position,.26f),new Vector3(.142f,.23f,.136f),0x30474a);
                return hood;
            }
            if(variant==InfectedVariant.WardDrifter)
            {
                var at=spine.position+Vector3.up*.075f;
                Shape("Ward patient pale gown",PrimitiveType.Cube,spine,at+Vector3.forward*.118f,
                    new Vector3(.334f,.35f,.035f),0xbcd5cf);
                Shape("Ward patient pocket",PrimitiveType.Cube,spine,at+new Vector3(.085f,.09f,.143f),
                    new Vector3(.074f,.082f,.025f),0x7caaad);
                for(int j=0;j<2;j++)
                    Shape("Hospital wrist band",PrimitiveType.Cube,hands[j],hands[j].position,
                        new Vector3(.095f,.055f,.10f),j==0?0x96bcd7:0xd6d6c6);
                return Shape("Ward patient head dressing",PrimitiveType.Sphere,head,head.position+Vector3.up*.15f,
                    new Vector3(.23f,.105f,.233f),0xe0dcd0);
            }
            if(variant==InfectedVariant.MireCrawler)
            {
                var center=spine.position+Vector3.up*.09f;
                Shape("Mire algae mantle",PrimitiveType.Capsule,spine,center-Vector3.forward*.12f,
                    new Vector3(.31f,.23f,.17f),0x4f6543,90);
                for(int j=0;j<3;j++)Shape("Mire reed strands",PrimitiveType.Capsule,spine,
                    center+new Vector3((j-1)*.10f,.06f,-.16f),new Vector3(.035f,.16f,.04f),j==1?0x8f8150:0x617c45,(j-1)*21);
                Shape("Mire mud-stained torn wrap",PrimitiveType.Cube,spine,center+Vector3.forward*.12f,
                    new Vector3(.31f,.23f,.034f),0x55635a);
                return Shape("Mire silt cap",PrimitiveType.Sphere,head,head.position+Vector3.up*.155f,
                    new Vector3(.24f,.12f,.23f),0x36564f);
            }
            if(variant==InfectedVariant.Shade)
            {
                var center=spine.position+Vector3.up*.13f;
                Shape("Shade plum poncho",PrimitiveType.Cube,spine,center+Vector3.forward*.12f,new Vector3(.39f,.39f,.036f),0x493641);
                Shape("Shade shoulder mantle",PrimitiveType.Capsule,spine,center+Vector3.up*.13f,new Vector3(.13f,.25f,.18f),0x343b43,90);
                Shape("Shade courier satchel",PrimitiveType.Cube,spine,center+new Vector3(.17f,-.17f,-.12f),new Vector3(.23f,.22f,.13f),0x52463e,-17);
                Shape("Shade pale torn scarf",PrimitiveType.Capsule,spine,center+Vector3.up*.24f,new Vector3(.13f,.15f,.21f),0xb9b5a8,90);
                return Shape("Shade faded beanie",PrimitiveType.Sphere,head,head.position+Vector3.up*.17f,new Vector3(.23f,.13f,.235f),0x353642);
            }
            if(variant==InfectedVariant.Listener)
            {
                var hood=Shape("Listener dark hood",PrimitiveType.Sphere,head,head.position+Vector3.up*.13f-Vector3.forward*.04f,
                    new Vector3(.265f,.23f,.244f),0x444954);
                Shape("Listener faded eye wrap",PrimitiveType.Cube,hood,head.position+Vector3.up*.07f+Vector3.forward*.095f,
                    new Vector3(.235f,.063f,.085f),0x343947);
                Shape("Listener utility collar",PrimitiveType.Capsule,spine,spine.position+Vector3.up*.21f,
                    new Vector3(.31f,.13f,.22f),0x53505c,90);
                return hood;
            }
            var torso=spine.position+Vector3.up*.10f;
            foreach(int sign in new[]{-1,1})
            {
                var mid=torso+Vector3.forward*(sign*.125f);
                Shape("Caller safety panel",PrimitiveType.Cube,spine,mid,new Vector3(.36f,.29f,.035f),0xbd731f);
                Shape("Caller reflective band",PrimitiveType.Cube,spine,mid+Vector3.up*.045f+Vector3.forward*(sign*.02f),
                    new Vector3(.35f,.044f,.022f),0xe5ce7a,-10);
            }
            return Shape("Caller orange hard hat",PrimitiveType.Sphere,head,head.position+Vector3.up*.18f,
                new Vector3(.266f,.14f,.274f),0xd58831);
        }
        AnimationState State(string name)
        {
            var s=motion["Armature|"+name];
            s.speed=0; s.wrapMode=WrapMode.Loop;
            return s;
        }
        static void Blend(AnimationState s,float time,float weight)
        {
            s.enabled=weight>.0001f; s.weight=weight;s.normalizedTime=Mathf.Repeat(time,1);
        }
        void Grip(int side,Vector3 axis,bool trigger)
        {
            var wrist=hands[side];
            var knuckle=fingers[side,1,0];
            var palm=Quaternion.LookRotation(knuckle.position-wrist.position,
                fingers[side,0,0].position-fingers[side,3,0].position);
            var facing=Vector3.ProjectOnPlane(forward,axis);
            if(facing.sqrMagnitude<.01f) facing=Vector3.Cross(root.right,axis);
            wrist.rotation=Quaternion.LookRotation(facing,axis)*Quaternion.Inverse(palm)*wrist.rotation;
            for(int digit=0;digit<4;digit++)
            {
                float bend=(side==1?-1:1)*(trigger && digit==0?.33f:1);
                for(int joint=0;joint<3;joint++)
                    fingers[side,digit,joint].Rotate(axis,bend*(joint==0?48:joint==1?68:43),Space.World);
            }
        }
        static float Room(Expedition world,Vector3 origin,Vector3 dir,float extent)
        {
            var end=origin+dir*extent;
            if(world.Clear(origin.x,origin.z,end.x,end.z)) return extent;
            for(float d=.12f;d<extent;d+=.11f)
            {
                var p=origin+dir*d;
                if(!world.Clear(origin.x,origin.z,p.x,p.z)) return d;
            }
            return extent;
        }
        // Two-bone IK preserves arm lengths and selects the outward elbow solution.
        void Reach(int i,Vector3 target,Vector3 pole)
        {
            var a=arms[i];var b=elbows[i];var c=hands[i];
            var offset=target-a.position;
            var dir=offset.normalized;
            float upper=Vector3.Distance(a.position,b.position),lower=Vector3.Distance(b.position,c.position);
            float d=Mathf.Clamp(offset.magnitude,Mathf.Abs(upper-lower)+.001f,upper+lower-.001f);
            float x=(upper*upper-lower*lower+d*d)/(2*d);
            var goal=dir*x+Vector3.ProjectOnPlane(pole,dir).normalized*Mathf.Sqrt(Mathf.Max(0,upper*upper-x*x));
            var elbow=b.position;
            a.rotation=Quaternion.FromToRotation(elbow-a.position,goal)*a.rotation;
            b.rotation=Quaternion.FromToRotation(c.position-b.position,a.position+dir*d-b.position)*b.rotation;
        }
        public float CrouchBlend=>duck;
        public InfectedPosture VisualPosture=>InfectedPostureAppearance.Profile(Identity);
        public InfectedPosturePose AppliedPosture{get;private set;}
        public bool TryCombatContact(ZoneHit zone,Vector3 direction,out Vector3 at,out Transform anchor)
        {
            at=Vector3.zero;anchor=null;if(!root||!root.gameObject.activeInHierarchy)return false;
            int side=Vector3.Dot(root.right,-direction)>=0?1:0;
            switch(zone)
            {
                case ZoneHit.Head:anchor=head;at=head.position;break;
                case ZoneHit.Arm:anchor=arms[side];at=Vector3.Lerp(arms[side].position,elbows[side].position,.48f);break;
                case ZoneHit.Leg:anchor=thighs[side];at=Vector3.Lerp(thighs[side].position,knees[side].position,.55f);break;
                default:anchor=spine;at=Vector3.Lerp(spine.position,(arms[0].position+arms[1].position)*.5f,.52f);break;
            }
            // The actual animated bone provides the point; a small surface
            // offset toward the contacting direction is render-only.
            if(direction.sqrMagnitude>.001f)at-=direction.normalized*(zone==ZoneHit.Torso?.12f:.065f)*size;
            return !float.IsNaN(at.x)&&!float.IsNaN(at.y)&&!float.IsNaN(at.z);
        }
        public int Type=>kind;
        public void Release(){ReleasePlayerDressing();ClearTrauma();if(civilianHeadwearMesh)Object.Destroy(civilianHeadwearMesh);if(civilianEyewearMesh)Object.Destroy(civilianEyewearMesh);if(root)Object.Destroy(root.gameObject);}
        public void Hide(){if(root.gameObject.activeSelf){foreach(var p in pieces)if(p && !p.transform.parent)p.SetActive(false);root.gameObject.SetActive(false);}}
        public void Cull(float dt){Hide();AdvanceTrauma(dt,false);}
        public void Reset() { ResidentWashingPose=false;AppliedShelterPose=default;ShelterPoseWeight=0;PlayerExhaustionWeight=PlayerLegLimpWeight=0;ResetHealthyBlink();UpdatePlayerWetLook(0);UpdateNeighborGrime(0);ClearPlayerDressing();ClearTrauma();initialized=false; fall=0; duck=0; moving=running=guard=flinch=0;clearance=1; }
        public void Tick(Vector3 pos,float dt,bool crouch,bool dead,float hit,float swing,bool gun,bool chopping,
                         Vector3 look,float bite,Expedition world,float reload=0,ZoneHit zone=ZoneHit.Torso,Resident npc=null,Infected infected=null,bool wardrobePreview=false)
        {
            AppliedPosture=default;
            AppliedShelterPose=default;ResidentWashingPose=false;
            AppliedFeedingPose=false;
            if(!root.gameObject.activeSelf){root.gameObject.SetActive(true);foreach(var p in pieces)if(p && !p.transform.parent)p.SetActive(true);}
            if(hikerDressing)hikerDressing.gameObject.SetActive(npc!=null&&npc.id==HikerRescue.Index&&npc.aided);
            if(fieldDressing)fieldDressing.gameObject.SetActive(npc!=null&&npc.woundDressing>0);
            if(officerHelmet && infected!=null)officerHelmet.gameObject.SetActive((infected.missing&16)==0);
            if(wildHat && infected!=null)wildHat.gameObject.SetActive((infected.missing&16)==0);
            if(civilianHeadwear&&infected!=null)civilianHeadwear.gameObject.SetActive((infected.missing&16)==0);
            if(civilianEyewear&&infected!=null)civilianEyewear.gameObject.SetActive((infected.missing&16)==0);
            if(infected!=null && Trauma(infected,pos,world,dt))return;
            var delta=initialized?pos-previous:Vector3.zero;
            previous=pos; initialized=true;
            delta.y=0; // Stair elevation must not pitch the facing vector.
            float d=delta.magnitude;
            float speed=dt>.0001f?d/dt:0;
            if(d>1) { speed=0;d=0;delta=Vector3.zero; }
            Vector3 direction=look.sqrMagnitude>.001f?look:delta;
            if(!dead && direction.sqrMagnitude>.0000001f)
                forward=gun?direction.normalized:Vector3.RotateTowards(forward,direction.normalized,dt*(swing>0?24:12),0);
            bool grounded=infected!=null && (infected.Hidden || infected.prone>0 || dead && (infected.axisX!=0 || infected.axisZ!=0));
            if(grounded)
            {
                fallDirection=new Vector3(infected.axisX,0,infected.axisZ);
                if(fallDirection.sqrMagnitude<.1f)fallDirection=Vector3.right;
                forward=fallDirection;
            }
            if(dead && !grounded && fall==0)
            {
                // Choose a clear landing arc, including the head and shoulders.
                fallDirection=forward;
                float best=-1;
                for(int i=0;i<16;i++)
                {
                    var v=Quaternion.Euler(0,22.5f*i,0)*forward;
                    float score=Room(world,pos,v,1.86f*size)+Vector3.Dot(v,forward)*.08f;
                    if(score>best) { best=score;fallDirection=v; }
                }
            }
            if(dead) forward=Vector3.RotateTowards(forward,fallDirection,dt*14,0);
            root.SetPositionAndRotation(pos,Quaternion.LookRotation(forward));
            float k=1-Mathf.Exp(-13*dt);
            moving=Mathf.Lerp(moving,speed>.09f?1:0,k);
            running=Mathf.Lerp(running,speed>3.4f?1:0,k);
            bool feedingPose=infected!=null&&infected.Feeding&&!dead&&hit<=0&&speed<.16f;
            duck=Mathf.MoveTowards(duck,crouch||feedingPose?1:0,dt*5);
            fall=infected!=null && infected.Hidden?1:grounded?Mathf.MoveTowards(fall,1,dt*10):dead?Mathf.MoveTowards(fall,1,dt*1.58f):Mathf.MoveTowards(fall,0,dt*2.4f);
            flinch=Mathf.MoveTowards(flinch,Mathf.Clamp01(hit*3.2f),dt*12);
            elapsed+=dt*(1-fall);
            cycle+=d/Mathf.Lerp(Strides[kind],3.34f,kind==0?running:0);
            float pain=dead?0:Mathf.Clamp01(hit/.42f);
            float lunge=dead?0:bite;
            float action=kind==0?0:Mathf.Max(pain,lunge);
            float gait=moving*(1-fall);
            Blend(idle,elapsed/idle.length,(1-gait)*(1-action));
            Blend(walk,cycle,gait*(1-action)*(kind==0?1-running:1));
            if(kind==0) Blend(run,cycle,gait*running);
            else
            {
                Blend(recoil,.1f+.84f*(1-pain),pain>0?action:0);
                Blend(maul,.23f+.72f*(1-lunge),pain>0?0:action);
            }
            motion.enabled=true;
            motion.Sample();
            motion.enabled=false;
            TickHealthyBlink(dt,dead);
            UpdateOriginOutfit(world.gear[1]>0,wardrobePreview);
            UpdatePlayerDressing(world,dead||wardrobePreview);
            // The clothing selector uses the actual animated survivor's relaxed
            // idle mesh, not the generic gameplay weapon-ready stance.
            if(wardrobePreview&&originWear!=null)
            {
                PlayerExhaustionWeight=PlayerLegLimpWeight=0;
                body.localRotation=Quaternion.identity;body.localPosition=Vector3.zero;
                foreach(var gearView in new[]{weapon,axe,pistol,rifle,knife,spear,hammer,helmet,pack})
                    if(gearView)gearView.gameObject.SetActive(false);
                UpdateOriginHairHelmet(false);RefreshOriginStraps(dt,true);return;
            }
            float collapse=Mathf.SmoothStep(0,1,fall);
            bool crawl=kind==4 || infected!=null && infected.crawler;
            descent=kind==4?1:crawl?Mathf.MoveTowards(descent,1,dt*2.95f):0;
            float reachGround=Mathf.SmoothStep(0,1,descent);
            float curl=Mathf.Sin(fall*Mathf.PI);
            float phase=cycle*2*Mathf.PI;
            float tilt=Mathf.Max(reachGround,collapse)*91;
            body.localRotation=Quaternion.Euler(tilt,0,collapse*5);
            body.localPosition=Vector3.zero;
            void Pitch(Transform t,float degrees) => t.Rotate(root.right,degrees,Space.World);
            if(kind==0)
            {
                Pitch(spine,duck*26-flinch*19*(1-collapse)+curl*24);
                Pitch(head,-duck*15+flinch*10*(1-collapse));
            }
            else
            {
                Pitch(spine,(crawl?28:kind==2?-22:kind==3?-14:-19)*collapse);
                Pitch(head,collapse*(crawl?36:10));
                if(!crawl) { Pitch(spine,-curl*12); Pitch(head,-(kind==2?26:14)*(1-collapse)); }
                if(feedingPose)
                {
                    // A planted, asymmetric crouch using the actual skeleton,
                    // with no extra lunge, collision, or model state change.
                    float lean=36+duck*24+3*Mathf.Sin(elapsed*4.1f);
                    Pitch(spine,lean);Pitch(head,33+6*Mathf.Sin(elapsed*4.1f));
                }
                if(!dead && infected!=null && infected.Calling)
                {
                    float cry=Mathf.Sin(Mathf.PI*Mathf.Clamp01((12-infected.callDelay)/.6f));
                    Pitch(spine,-13*cry);Pitch(head,-23*cry);
                    Pitch(arms[0],-17*cry);Pitch(arms[1],-17*cry);
                }
            }
            for(int i=0;i<2;i++)
            {
                float side=i*2-1;
                float bend=duck*45+curl*32;
                Pitch(thighs[i],-bend); Pitch(knees[i],bend*1.82f+collapse*(i==0?14:27)); Pitch(feet[i],-.82f*bend);
                if(crawl)
                {
                    Pitch(feet[i],-57);
                    Pitch(thighs[i],4*(1-collapse));
                }
                if(kind>0)
                {
                    float relaxed=(1-collapse)*(1-lunge)*(1-pain);
                    if(!crawl)
                    {
                        Pitch(arms[i],-(kind==1?30+side*19:kind==3?19:14)*relaxed);
                        Pitch(elbows[i],-(kind==2?31:12)*relaxed);
                        arms[i].Rotate(forward,side*(kind==3?24:13)*relaxed,Space.World);
                    }
                    arms[i].Rotate(forward,side*collapse*52,Space.World);
                    Pitch(arms[i],-collapse*38);
                }
            }
            // Stable individual upper-body presentation, independent of the
            // actual locomotion clip, attack logic, foot contact and AI. Fade
            // completely for real injury, attacks, recoil or ground poses.
            if(infected!=null&&!dead&&!crawl&&!grounded&&!feedingPose&&InfectedPostureAppearance.Eligible(kind,infected.id,infected.variant,infected.armored,infected.firefighter,infected.injury!=Affliction.Normal))
            {
                float weight=(1-collapse)*(1-lunge)*(1-pain);
                AppliedPosture=InfectedPostureAppearance.Pose(infected.id,phase,moving,weight);
                Pitch(spine,AppliedPosture.SpinePitch);spine.Rotate(forward,AppliedPosture.SpineRoll,Space.World);
                Pitch(head,AppliedPosture.HeadPitch);head.Rotate(Vector3.up,AppliedPosture.HeadYaw,Space.World);
                Pitch(arms[0],AppliedPosture.LeftArm);Pitch(arms[1],AppliedPosture.RightArm);
            }
            // Blend a small asymmetric, lower-body injury gait over the
            // actual sampled walking clip before anchoring both soles.
            // Do not change game movement, contact, stairs, aim or attacks.
            if(kind==0&&Identity==0&&npc==null)
            {
                bool walking=!dead&&!wardrobePreview&&speed>.10f&&speed<3.4f&&!crouch&&duck<.15f&&hit<=.01f&&swing<=0&&reload<=0&&
                    look.sqrMagnitude<.01f&&!world.Combat&&!world.HandsBusy&&world.driver==0&&world.boarding==0&&!world.WalkingStairs;
                float target=PlayerInjuryGaitAppearance.Weight(world.legWound,walking);
                PlayerLegLimpWeight=!walking||target<=0?0:Mathf.MoveTowards(PlayerLegLimpWeight,target,dt*4);
                if(PlayerLegLimpWeight>0)
                {
                    float w=PlayerLegLimpWeight,flex=PlayerInjuryGaitAppearance.Flex(phase)*w,roll=PlayerInjuryGaitAppearance.Roll(phase)*w;
                    Pitch(thighs[0],4*flex);Pitch(knees[0],11*flex);Pitch(feet[0],-4*flex);
                    spine.Rotate(forward,roll,Space.World);head.Rotate(forward,-roll*.45f,Space.World);
                }
            }
            // Anchor the lowest sole during crouches and the chest during a fall.
            float ground=pos.y;
            float h=Mathf.Min(feet[0].position.y,feet[1].position.y)-(kind==3?.079f:.073f)*size;
            h=Mathf.Min(h,Mathf.Min(toes[0].position.y,toes[1].position.y)-(kind==3?.024f:.018f)*size);
            float settle=collapse*(kind==3?.249f:kind==2?.212f:kind==0?.234f:.206f)*size;
            float z=0;
            if(crawl)
            {
                settle=Mathf.Lerp(ground-h,(.272f+.012f*collapse)*size,reachGround);
                z=-.95f*size*reachGround;
            }
            else if(grounded)z=-.85f*collapse;
            else if(collapse>0)
                z=-Mathf.Max(0,1.74f*size-Room(world,pos,forward,1.74f*size))*collapse;
            body.localPosition=new Vector3(0,crawl?settle:Mathf.Lerp(ground-h,settle,collapse),z);
            if(kind!=0)
            {
                
                if(infected!=null&&infected.variant==InfectedVariant.Shade&&!dead)
                {
                    if(infected.ShadeShield)
                    {
                        float shield=Mathf.Clamp01(infected.shadeRecoil/.18f);
                        Pitch(spine,-10*shield);Pitch(head,19*shield);
                        Pitch(arms[0],-45*shield);Pitch(elbows[0],-38*shield);
                        Pitch(arms[1],-18*shield);
                    }
                    else if(infected.shadeProwl)Pitch(spine,16);
                }
                if(infected!=null && infected.variant==InfectedVariant.WardDrifter && infected.Rushing)
                {
                    Pitch(spine,14*(1-collapse));Pitch(head,-7*(1-collapse));
                }
                if(infected!=null && infected.variant==InfectedVariant.Listener && infected.intent==Intent.Investigate)
                {
                    float listen=infected.ListeningForCue?16+5*Mathf.Sin(elapsed*8):9*Mathf.Sin(elapsed*4);
                    head.Rotate(forward,listen*(1-collapse),Space.World);
                }
                if(infected!=null && infected.injury==Affliction.Limping)
                {
                    Pitch(knees[0],23*(1-collapse));
                    spine.Rotate(forward,12*Mathf.Sin(phase)*(1-collapse),Space.World);
                    Pitch(spine,13*(1-collapse));
                }
                if(infected!=null && infected.injury==Affliction.Dragging)
                {
                    Pitch(thighs[1],18);Pitch(knees[1],43);
                    Pitch(spine,8*Mathf.Sin(phase));
                }
                if(pain>0)
                {
                    float impulse=Mathf.Sin(pain*Mathf.PI);
                    if(zone==ZoneHit.Head)Pitch(head,-impulse*37);
                    if(zone==ZoneHit.Leg){Pitch(thighs[0],-impulse*32);Pitch(knees[0],impulse*47);}
                    if(zone==ZoneHit.Arm)arms[1].Rotate(forward,impulse*49,Space.World);
                    if(zone==ZoneHit.Torso)Pitch(spine,-impulse*18);
                }
                if(feedingPose)
                {
                    AppliedFeedingPose=true;
                    for(int i=0;i<2;i++)
                    {
                        float side=i*2-1;
                        var palm=pos+forward*(.58f+.10f*side*Mathf.Sin(elapsed*4.1f))+root.right*(side*.18f)+Vector3.up*.18f;
                        Reach(i,palm,root.right*side*.72f+Vector3.up*.14f);
                    }
                }
                if(crawl && kind!=4 && !dead)BraceCrawl(ground);
                if(!feedingPose&&(crawl || collapse>0 || lunge>0))
                {
                    for(int i=0;i<2;i++)
                    {
                        float side=i*2-1;
                        var palm=pos+root.right*side*.27f+forward*(.64f+.23f*side*Mathf.Sin(phase)*moving+.19f*lunge)
                            +Vector3.up*(.08f+.12f*moving*Mathf.Max(0,side*Mathf.Cos(phase)));
                        var prone=pos+forward*((1.30f+.17f*side)*size+z)+root.right*side*.48f*size+Vector3.up*(kind==3?.18f:.133f);
                        var swipe=pos+forward*.97f+root.right*side*.18f+Vector3.up*(1.27f*size+.14f*side);
                        var target=crawl?Vector3.Lerp(hands[i].position,palm,reachGround):Vector3.Lerp(hands[i].position,swipe,lunge);
                        if(!crawl) target=Vector3.Lerp(target,prone,collapse);
                        Reach(i,target,root.right*side-forward*.55f+Vector3.up*(kind==3?.55f:.11f));
                        if(crawl || collapse>.7f)
                        {
                            var finger=fingers[i,1,0].position-hands[i].position;
                            hands[i].rotation=Quaternion.FromToRotation(finger,forward+root.right*side*.32f)*hands[i].rotation;
                        }
                    }
                }
                return;
            }
            bool working=npc!=null && npc.task>0 && !npc.team && npc.swing<=0 && !dead;
            bool washing=npc!=null&&npc.washState==2&&npc.activity=="Washing clothes"&&!npc.team&&!dead&&hit<=0&&swing<=0&&speed<.12f;
            ResidentWashingPose=washing;
            bool manual=washing||working && npc.job!=Duty.Builder && npc.job!=Duty.Mechanic;
            float rhythm=washing?elapsed*5.1f:working?npc.task*5.1f:0;
            if(npc!=null && !dead)
            {
                if(working)
                {
                    Pitch(head,19+5*Mathf.Cos(rhythm));
                    Pitch(spine,(manual?14:6)+5*Mathf.Sin(rhythm));
                }
                else if(npc.hp<45)
                {
                    Pitch(spine,12+moving*6*Mathf.Sin(phase));
                    spine.Rotate(forward,5+moving*4*Mathf.Cos(phase),Space.World);
                }
                else if(swing<=0 && look.sqrMagnitude<.01f)
                    head.Rotate(Vector3.up,Mathf.Sin(elapsed*1.44f)*(npc.job==Duty.Guard?37:13)*(1-.7f*moving),Space.World);
            }
            var tool=(npc==null?world.Primary:working?Item.Hammer:Item.Wood) switch {Item.Knife=>knife,Item.Spear=>spear,Item.Hammer=>hammer,Item.Axe=>axe,_=>weapon};
            bool thrust=tool==knife || tool==spear;
            helmet.gameObject.SetActive(npc==null?world.gear[0]>0:npc.id==1);
            UpdateOriginHairHelmet(helmet.gameObject.activeSelf);

            pack.localScale=Vector3.one*(npc!=null&&npc.salvageLoad>0?1.26f:npc!=null&&npc.courier.HasCargo?1.09f:npc!=null || world.gear[4]==0?.91f:1.22f);
            if(courierParcel)courierParcel.gameObject.SetActive(npc!=null&&npc.courier.HasCargo);
            float stroke=Mathf.Sin(swing*Mathf.PI);
            float progress=1-swing;
            float wind=Mathf.SmoothStep(0,1,progress/.29f);
            float drive=Mathf.SmoothStep(0,1,(progress-.29f)/.37f);
            float recover=Mathf.SmoothStep(0,1,(progress-.66f)/.34f);
            float hook=wind*(1-recover);
            float fire=gun?Mathf.Exp(-progress*7)*Mathf.Sin(progress*11):0;
            float load=Mathf.Sin(reload*Mathf.PI);
            float twist=manual?8*Mathf.Sin(rhythm):working?7-13*drive:gun?-15:hook*(37-77*drive);
            spine.Rotate(Vector3.up,twist,Space.World);
            Pitch(spine,manual?0:gun?-fire*6:stroke*11);
            // Actual low player stamina or long-day fatigue softens idle
            // carriage only. No movement, aim, attack or collision effects.
            if(kind==0&&Identity==0&&npc==null)
            {
                bool ready=!dead&&!wardrobePreview&&moving<.12f&&duck<.1f&&hit<=.01f&&swing<=0&&reload<=0&&
                    look.sqrMagnitude<.01f&&!gun&&!world.Combat&&!world.HandsBusy&&world.driver==0&&world.boarding==0&&!world.WalkingStairs;
                float target=PlayerFatigueAppearance.Weight(world.fatigue,world.Energy,ready);
                PlayerExhaustionWeight=!ready?0:Mathf.MoveTowards(PlayerExhaustionWeight,target,dt*3);
                if(PlayerExhaustionWeight>0)
                {
                    float w=PlayerExhaustionWeight;
                    Pitch(spine,w*(10+1.25f*Mathf.Sin(elapsed*3.2f)));
                    Pitch(head,w*5);
                }
            }

            var right=root.right;
            var up=Vector3.up;
            float sweep=thrust?0:chopping?13-24*drive:63-118*drive;
            var lane=Quaternion.AngleAxis(sweep,up)*forward;
            var shoulder=(arms[0].position+arms[1].position)*.5f;
            var aim=shoulder+forward*(.49f-.24f*load-.07f*fire)+right*.057f+up*(.02f+fire*.14f-load*.22f);
            // Raise equipment before it meets a solid footprint. Release more slowly than we brace.
            float front=Room(world,pos,forward,1.65f);
            float sideSpace=Room(world,pos,right,.72f);
            float brace=gun?Mathf.Clamp01((1.04f-front)/.48f):
                Mathf.Max(Mathf.Clamp01((1.6f-Room(world,pos,lane,1.65f))/1.07f),Mathf.Clamp01((.66f-sideSpace)/.35f));
            guard=Mathf.Max(brace,Mathf.MoveTowards(guard,0,dt*7));
            var tucked=pos+up*(shoulder.y-pos.y-.18f)+forward*.044f+right*.105f;
            if(working && !manual)
            {
                // Use a short vertical stroke above the workbench instead of a combat sweep.
                var high=shoulder+right*.19f+forward*.28f+up*.17f;
                var low=shoulder+right*.12f+forward*.42f-up*.35f;
                Reach(1,Vector3.Lerp(low,high,wind*(1-drive)),right-up);
                Reach(0,shoulder-right*.22f+forward*.27f-up*.37f,-right-up);
            }
            else if(gun)
            {
                aim=Vector3.Lerp(aim,tucked,guard);
                Reach(1,aim,right-up*1.3f);
                Reach(0,hands[1].position-right*.066f-up*(.034f+.22f*load),-right-up);
            }
            else
            {
                float space=Room(world,pos,lane,1.55f);
                clearance=Mathf.MoveTowards(clearance,Mathf.Clamp01((space-.34f)/1.15f),dt*16);
                var rest=shoulder+right*.275f+forward*.18f-up*.42f;
                var cut=shoulder+lane*(.27f+.22f*clearance)+up*((chopping?.285f:.1f)-drive*(chopping?.68f:.43f));
                Reach(1,Vector3.Lerp(Vector3.Lerp(rest,cut,hook),tucked,guard),right-up);
                Reach(0,shoulder-right*.22f+forward*(.14f+.16f*stroke)-up*(.42f-.32f*stroke),-right-up);
            }
            if(thrust && swing>0)
                Reach(1,shoulder+forward*(.23f+.32f*stroke)+right*.14f-up*.19f,right-up);
            bool forestBusy=npc==null && world.ForestBusy;
            bool busy=npc==null && (forestBusy || world.searching!=null || world.pushTime>0 || world.grab>0);
            if(busy)
            {
                var target=world.searching;
                float stretch=target!=null || forestBusy?Mathf.Sin(elapsed*13):Mathf.Sin(world.pushTime*7.48f);
                float height=forestBusy?(world.OrchardGathering?1.48f:.26f):target==null?1.2f:target.height+(target.kind switch {
                    Fixture.Wardrobe or Fixture.Bookcase=>1.28f,Fixture.Fridge=>.99f,
                    Fixture.Drawer or Fixture.Case or Fixture.Box=>.44f,_=>.69f});
                float low=Mathf.Clamp01((1.27f-height)/.9f);
                Pitch(spine,target==null&&!forestBusy?10:11+low*29);
                Pitch(head,target==null&&!forestBusy?0:7+low*9);
                shoulder=(arms[0].position+arms[1].position)*.5f;
                for(int i=0;i<2;i++)
                {
                    float sign=i*2-1;
                    Vector3 goal=shoulder+right*sign*.17f+forward*(.32f+.18f*stretch)-up*.06f;
                    if(target!=null)
                    {
                        var reachOffset=new Vector3(target.X-pos.x,0,target.Z-pos.z);
                        goal=pos+reachOffset.normalized*Mathf.Max(.23f,reachOffset.magnitude-.36f+sign*.091f*stretch)
                            +right*sign*.145f+up*(height+.06f*Mathf.Sin(elapsed*8+sign));
                    }
                    if(forestBusy)
                    {
                        var f=world.ForestTarget();var reachOffset=new Vector3(f.x-pos.x,0,f.z-pos.z);
                        goal=pos+Vector3.ClampMagnitude(reachOffset,.63f)+right*sign*.14f+up*(height+.07f*stretch);
                    }
                    Reach(i,goal,right*sign-up);
                }
            }
            if(manual)
            {
                float pulse=Mathf.Sin(rhythm),circle=Mathf.Cos(rhythm);
                for(int i=0;i<2;i++)
                {
                    float side=i*2-1;
                    var offset=washing?new Vector3(side*.105f+.045f*pulse,-.38f+side*.065f*circle,.34f+side*.075f*pulse):npc.job switch
                    {
                        Duty.Cook=>i==0?new Vector3(-.19f,-.33f,.32f):new Vector3(.05f+circle*.13f,-.29f,.38f+pulse*.11f),
                        Duty.Water=>new Vector3(side*.14f,-.28f+side*.12f*pulse,.36f+.09f*circle),
                        Duty.Medic=>new Vector3(side*.09f,-.35f+.05f*pulse,.35f),
                        Duty.Scavenger=>new Vector3(side*.21f,-.37f-.12f*pulse,.25f+.11f*circle),
                        _=>new Vector3(side*.17f,-.43f+.12f*side*pulse,.32f+.13f*side*circle)
                    };
                    Reach(i,shoulder+root.rotation*offset,right*side-up);
                }
            }
            if(jug)
            {
                bool pour=manual && npc.job==Duty.Water;
                jug.gameObject.SetActive(pour);
                if(pour)jug.SetPositionAndRotation((hands[0].position+hands[1].position)*.5f,
                    root.rotation*Quaternion.Euler(35+32*Mathf.Cos(rhythm),0,Mathf.Sin(rhythm)*38));
            }
            if(npc==null && world.switching>0)
            {
                float lower=Mathf.Sin(Mathf.PI*world.switching/.34f);
                for(int i=0;i<2;i++)
                {
                    float side=2*i-1;
                    var waist=pos+right*side*.215f+forward*.092f+up*.82f;
                    Reach(i,Vector3.Lerp(hands[i].position,waist,lower),right*side-up);
                }
            }
            var shelterPose=ResidentShelterPoseAppearance.Look(world,npc,working||gun||chopping||dead||crouch||
                swing>0||hit>0||reload>0||speed>.10f||moving>.12f||fall>0);
            if(shelterPose!=ResidentShelterPose.Standing&&Room(world,pos,forward,.36f)<.29f)shelterPose=ResidentShelterPose.Standing;
            // Enter softly, leave immediately for the real action/foot gait.
            ShelterPoseWeight=shelterPose==ResidentShelterPose.Standing?0:Mathf.MoveTowards(ShelterPoseWeight,1,dt*3.3f);
            AppliedShelterPose=shelterPose;
            bool emptyHands=npc!=null&&(!npc.armed||npc.wear>=100);
            if(ShelterPoseWeight>0)
            {
                float w=ShelterPoseWeight,side=ResidentShelterPoseAppearance.Asymmetry(npc.id);
                bool cold=shelterPose==ResidentShelterPose.ColdHuddle;
                // Only upper-body bones. Foot placement and frame's original
                // body displacement have already been anchored above.
                Pitch(spine,ResidentShelterPoseAppearance.ShoulderPitch(shelterPose)*w);
                spine.Rotate(forward,side*(cold?3.5f:2)*w,Space.World);
                Pitch(head,(cold?6:2)*w);
                var chest=(arms[0].position+arms[1].position)*.5f;
                var left=chest+right*(cold?(emptyHands?.076f:-.048f):-.105f)+forward*(cold?.235f:.162f)-up*(cold?.205f:.34f);
                Reach(0,Vector3.Lerp(hands[0].position,left,w),-right-up);
                // Armed NPCs keep the original, existing equipment-ready hand.
                if(emptyHands)
                {
                    var rightHand=chest+right*(cold?-.06f:.11f)+forward*(cold?.292f:.17f)-up*(cold?.26f:.40f);
                    Reach(1,Vector3.Lerp(hands[1].position,rightHand,w),right-up);
                }
            }
            if(flinch>0)
            {
                // Infected recoil follows its own accepted impact impulse,
                // never the player's old bite direction.
                var reaction=infected!=null?new Vector3(infected.impulseX,0,infected.impulseZ):new Vector3(world.injuryX,0,world.injuryZ);
                if(reaction.sqrMagnitude>.001f)
                {
                    spine.Rotate(forward,Mathf.Clamp(Vector3.Dot(right,reaction),-1,1)*flinch*24,Space.World);
                    float pitch=Vector3.Dot(forward,reaction.normalized)*flinch*(infected!=null?15:9);
                    Pitch(spine,pitch);
                }
            }
            if(collapse>0)
            {
                for(int i=0;i<2;i++)
                {
                    float side=i*2-1;
                    var target=pos+forward*(1.41f+z+.18f*side)+right*side*.5f+up*.12f;
                    Reach(i,Vector3.Lerp(hands[i].position,target,collapse),right*side+up*.22f);
                    if(collapse>.6f)
                    {
                        var fingersOut=fingers[i,1,0].position-hands[i].position;
                        hands[i].rotation=Quaternion.FromToRotation(fingersOut,forward+right*side*.3f)*hands[i].rotation;
                    }
                }
            }
            var idleAxis=(up*.75f+right*.53f+forward*.26f).normalized;
            var outward=Vector3.ProjectOnPlane(idleAxis,up).normalized;
            if(Room(world,pos,outward,1)<.96f) idleAxis=(up-forward*.12f).normalized;
            var cutAxis=(lane*clearance+up*(1.25f-2.17f*drive+(1-clearance)*1.6f)).normalized;
            var axis=Vector3.Slerp(idleAxis,cutAxis,hook);
            var tip=hands[1].position+axis*.9f;
            if(!gun && (!world.Clear(pos.x,pos.z,tip.x,tip.z) || tip.y<pos.y+.12f)) guard=1;
            axis=Vector3.Slerp(axis,up,guard);
            if(working && !manual)axis=Vector3.Slerp(forward,up,wind*(1-drive));
            var blade=Vector3.ProjectOnPlane(forward,axis);
            if(blade.sqrMagnitude<.001f) blade=Vector3.Cross(right,axis);
            if(thrust && guard<.1f){axis=Vector3.Slerp(idleAxis,forward,stroke);blade=Vector3.Cross(right,axis);}
            var q=Quaternion.LookRotation(blade,axis);
            if(!manual && collapse<.5f && !(emptyHands&&ShelterPoseWeight>0)) Grip(1,gun?up:axis,gun);
            if(gun) Grip(0,up,false);
            Vector3 grip=fingers[1,1,0].position-root.right*.021f;
            var crown=head.rotation*Quaternion.Inverse(restHead);
            helmet.SetPositionAndRotation(head.position+crown*Vector3.up*.112f,crown);
            var torso=spine.rotation*Quaternion.Inverse(restSpine);
            pack.SetPositionAndRotation(spine.position+torso*new Vector3(0,.235f,-.19f),
                torso*Quaternion.Euler(0,180,0));
            bool carry=!manual && !busy && fall<.5f && (npc==null?Mathf.Abs(world.switching-.17f)>.034f:npc.task>0 || npc.Active && npc.armed && npc.wear<100);
            weapon.gameObject.SetActive(carry && !gun && tool==weapon);
            knife.gameObject.SetActive(carry && !gun && tool==knife);
            spear.gameObject.SetActive(carry && !gun && tool==spear);
            hammer.gameObject.SetActive(carry && !gun && tool==hammer);
            axe.gameObject.SetActive(carry && !gun && tool==axe);
            bool longarm=gun && npc==null && world.RifleDrawn && rifle;
            pistol.gameObject.SetActive(carry && gun && !longarm);
            if(rifle)rifle.gameObject.SetActive(carry && longarm);
            if(gun)
            {
                var rotation=root.rotation*Quaternion.Euler(0,90,-fire*24+load*33-guard*68);
                if(longarm)rifle.SetPositionAndRotation(grip-rotation*new Vector3(.01f,.032f,0),rotation);
                else pistol.SetPositionAndRotation(grip-rotation*new Vector3(.077f,.032f,0),rotation);
            }
            else
            {
                tool.SetPositionAndRotation(grip-q*new Vector3(0,tool==knife?.06f:.12f,chopping?-.09f:0),q);
            }
            if(carry)
            {
                var prop=gun?(longarm?rifle:pistol):tool;
                var bounds=longarm?new Bounds(prop.position+prop.rotation*new Vector3(-.12f,.08f,0),new Vector3(.5f,.25f,.5f)):prop.GetComponent<Renderer>().bounds;
                var offset=Vector3.zero;
                void Avoid(Block b)
                {
                    float dx=pos.x-b.x,dz=pos.z-b.z;
                    float x=Mathf.Abs(dx)-b.w*.5f,z=Mathf.Abs(dz)-b.d*.5f;
                    if(Mathf.Max(x,z)>1.75f) return;
                    var center=bounds.center+offset;
                    if(Mathf.Abs(center.x-b.x)>=b.w*.5f+bounds.extents.x ||
                       Mathf.Abs(center.z-b.z)>=b.d*.5f+bounds.extents.z) return;
                    if(x>z) offset.x+=b.x+Mathf.Sign(dx)*(b.w*.5f+bounds.extents.x+.01f)-center.x;
                    else offset.z+=b.z+Mathf.Sign(dz)*(b.d*.5f+bounds.extents.z+.01f)-center.z;
                }
                if(!world.Open) Avoid(world.door);
                foreach(var box in world.obstacles) Avoid(box);
                if(offset.sqrMagnitude>.000001f)
                {
                    // Correct the whole reach so the hand stays on the grip.
                    var wrist=hands[1].rotation;
                    Reach(1,hands[1].position+offset,right-up);
                    hands[1].rotation=wrist;
                    prop.position+=offset;
                }
            }
            RefreshOriginStraps(dt,false);
        }
    }
}
