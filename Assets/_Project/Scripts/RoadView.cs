using UnityEngine;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class CarRig
        {
            public Transform root,shell,glass,bonnet,boot,undercarriage,exteriorDetail,cabinDetail;
            public Transform[] wheel=new Transform[4],door=new Transform[2];
            public Renderer[] front=new Renderer[2],tail=new Renderer[2],reverse=new Renderer[2];
            public readonly List<Mesh> meshes=new();
            public WiperRig wipers;
            public MeshFilter[] fittedWheel;public Material[] wheelMaterials;public bool wheelEconomy;
            public Light beams;public bool ruined;
            public Transform[] windowStages;public WindowLook windowLook;public bool windowLookInitialized;
            public MaterialPropertyBlock frostBlock;public float frostWeight=-1;public Transform frostPattern;
            public Transform leakDetail;
            public Transform[] bodyWeather;public VehicleBodyLook bodyLook;public bool bodyLookInitialized;
        }
        readonly Dictionary<Vehicle,CarRig> rigs=new();
        readonly List<Vehicle> retire=new();
        readonly Dictionary<int,Material> finishes=new();
        Material Enamel(int color,bool lit=false)
        {
            int key=color+(lit?0x1000000:0);
            if(finishes.TryGetValue(key,out var m))return m;
            m=new Material(surface);m.color=Tint(color);
            m.SetFloat("_Smoothness",color==0x18191b?.14f:.54f);
            m.SetFloat("_Metallic",.29f);
            if(lit){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",(Color)Tint(color)*3.2f);}
            return finishes[key]=m;
        }
        static GameObject VisualMesh(string shape)
        {
            var go=new GameObject(shape);
            go.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>(shape+".fbx");
            go.AddComponent<MeshRenderer>();
            return go;
        }
        CarRig Coachwork(Vehicle car)
        {
            var rig=new CarRig{ruined=car.Ruined};
            const int tire=0x18191b,steel=0x93948b,trim=0x29292b,glass=0x20343b;
            bool apparatus=car.type==2,suv=car.type!=0,burn=car.wreck==Wreck.Burnt,crush=car.Ruined;
            int paint=burn?0x322922:crush?0x744637:apparatus?0x96312a:suv?0x49634e:car.id==1?0x933934:0xc1bca7;
            Transform Node(string name,Transform parent,float x=0,float y=0,float z=0)
            {
                var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=new Vector3(x,y,z);return t;
            }
            var root=rig.root=Node(car.Spec.name,null);
            var shell=rig.shell=Node("Chassis",root);
            Transform Part(Transform parent,int color,float x,float y,float z,float w,float h,float d,float tilt=0,bool round=false)
            {
                var go=VisualMesh(round?"Cylinder":"Cube");
                var t=go.transform;t.SetParent(parent,false);t.localPosition=new Vector3(x,y,z);
                t.localScale=new Vector3(w,h,d);t.localRotation=Quaternion.Euler(tilt,0,round?90:0);
                go.GetComponent<Renderer>().sharedMaterial=Enamel(color);return t;
            }
            // Transverse sections run from the rear fascia to the nose.
            Transform Loft(Transform parent,int color,params (float z,float w,float low,float high)[] sections)
            {
                var t=Node("Coachwork",parent);var pts=new List<Vector3>();var indices=new List<int>();
                void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
                foreach(var s in sections)
                {
                    int n=pts.Count;float r=(s.high-s.low)*.17f;
                    pts.Add(new Vector3(-s.w*.92f,s.low,s.z));pts.Add(new Vector3(s.w*.92f,s.low,s.z));
                    pts.Add(new Vector3(s.w,s.low+r,s.z));pts.Add(new Vector3(s.w,s.high-r,s.z));
                    pts.Add(new Vector3(s.w*.9f,s.high,s.z));pts.Add(new Vector3(-s.w*.9f,s.high,s.z));
                    pts.Add(new Vector3(-s.w,s.high-r,s.z));pts.Add(new Vector3(-s.w,s.low+r,s.z));
                    if(crush&&s.z>1.25f)
                    {
                        float pinch=VehicleWreckAppearance.FrontCrush(car);float factor=(s.z-1.25f)*pinch;
                        for(int j=n;j<n+8;j++){var p=pts[j];p.z-=factor;p.x*=1-factor*.35f;pts[j]=p;}
                    }
                    if(n>0)for(int i=0;i<8;i++){int a=n+i,b=n+(i+1)%8;Tri(a-8,b-8,a);Tri(b-8,b,a);}
                }
                int last=pts.Count-8;
                for(int i=1;i<7;i++){Tri(0,i+1,i);Tri(last,last+i,last+i+1);}
                var mesh=new Mesh();mesh.SetVertices(pts);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();rig.meshes.Add(mesh);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Enamel(color);return t;
            }
            float bed=VehicleBodyAppearance.BaseLift(car.type),roof=VehicleWreckAppearance.RoofHeight(car),rear=suv?-1.97f:-1.51f,back=suv?-1.73f:-.89f;
            shell.localPosition=Vector3.up*bed;
            Loft(shell,paint,(-2.06f,.78f,.34f,.79f),(-1.84f,.87f,.27f,.88f),(-.8f,.89f,.24f,.87f),(.82f,.89f,.24f,.83f),(1.74f,.86f,.29f,.76f),(2.05f,.76f,.32f,.65f));
            rig.glass=Loft(shell,burn?tire:glass,(rear,.8f,.81f,.89f),(back,.707f,.8f,roof-.04f),(.42f,.69f,.8f,roof-.045f),(1.17f,.78f,.77f,.84f));
            Loft(shell,paint,(back-.07f,.68f,roof-.073f,roof-.041f),(back+.16f,.71f,roof-.073f,roof+.019f),(.24f,.7f,roof-.073f,roof+.013f),(.46f,.675f,roof-.073f,roof-.038f));
            rig.bonnet=Part(shell,paint,0,.8f,1.52f,1.43f,.043f,.92f,8);
            rig.boot=Part(shell,paint,0,.85f,-1.77f,1.46f,.055f,.48f,-7);
            Part(shell,trim,0,.51f,2.054f,.94f,.25f,.05f);
            for(int j=0;j<4;j++)Part(shell,burn?tire:steel,0,.415f+j*.057f,2.083f,.88f,.012f,.016f);
            for(int i=0;i<2;i++)
            {
                float sign=i*2-1;
                Part(shell,trim,0,.331f,2.04f*sign,1.65f,.16f,.105f);
                Part(shell,steel,0,.37f,2.1f*sign,1.46f,.028f,.012f);
                Part(shell,burn?tire:0xd2bf91,0,.31f,2.105f*sign,.39f,.103f,.017f);
                rig.front[i]=Part(shell,0xb7ada0,sign*.613f,.548f,2.048f,.355f,.146f,.036f).GetComponent<Renderer>();
                rig.tail[i]=Part(shell,0x772321,sign*.596f,.639f,-2.062f,.36f,.17f,.033f).GetComponent<Renderer>();
                rig.reverse[i]=Part(shell,steel,sign*.447f,.64f,-2.085f,.072f,.084f,.026f).GetComponent<Renderer>();
                Part(shell,trim,sign*.87f,.34f,0,.045f,.09f,2.51f);
                Part(shell,trim,sign*.733f,roof*.5f+.39f,-.28f,.095f,roof-.81f,.084f);
                void Post(float a,float b)
                {
                    float h=roof-.88f;
                    Part(shell,paint,sign*.715f,.835f+h*.5f,(a+b)/2,.082f,Mathf.Sqrt(h*h+(b-a)*(b-a)),.095f,Mathf.Atan2(b-a,h)*Mathf.Rad2Deg);
                }
                Post(rear,back);Post(1.12f,.4f);
                var hinge=rig.door[i]=Node("Driver door",shell,.885f*sign,0,.82f);
                Part(hinge,paint,0,.565f,-.53f,.04f,.47f,1.051f);
                Part(hinge,trim,0,.803f,-.53f,.044f,.04f,1.06f);
                Part(hinge,steel,.032f*sign,.733f,-.914f,.04f,.038f,.162f);
                Part(hinge,paint,.081f*sign,.87f,-.08f,.18f,.10f,.12f);
                if(suv)Part(shell,trim,.56f*sign,roof+.052f,-.66f,.068f,.068f,1.94f);
            }
            if(apparatus)
            {
                Part(shell,paint,0,1.21f,-1.25f,1.75f,.92f,1.52f);
                Part(shell,0xc3ae83,0,.99f,-1.28f,1.79f,.13f,1.43f);
                for(int side=-1;side<=1;side+=2)
                {
                    // Actual apparatus compartment: recessed ribbed shutter,
                    // old trim and handle, retained even as paint wears. Pure
                    // fixed coachwork detail, not an additional cargo slot.
                    Part(shell,0x343b3a,side*.895f,1.32f,-1.23f,.042f,.61f,1.26f);
                    Part(shell,0x85867d,side*.921f,1.32f,-1.23f,.030f,.54f,1.15f);
                    for(int rib=0;rib<7;rib++)
                        Part(shell,0x4c514d,side*.941f,1.105f+rib*.070f,-1.23f,.013f,.014f,1.10f);
                    Part(shell,0x303431,side*.944f,1.19f,-1.23f,.032f,.045f,.30f);
                    Part(shell,steel,side*.961f,1.21f,-1.23f,.024f,.024f,.22f);
                    Part(shell,0x776950,side*.912f,.89f,-1.23f,.038f,.08f,1.41f);
                    Part(shell,0x3b3a32,side*.93f,.38f,-.22f,.19f,.055f,.62f);
                    Part(shell,0x792c27,side*.41f,roof+.1f,.17f,.44f,.16f,.27f);
                    Part(shell,steel,side*.69f,1.72f,-1.26f,.046f,.074f,1.79f);
                }
                for(int i=0;i<5;i++)Part(shell,steel,0,1.72f,-1.95f+i*.32f,1.39f,.045f,.044f);
            }
            for(int i=0;i<4;i++)
            {
                float sign=i%2*2-1,r=VehicleBodyAppearance.WheelRadius(car.type);
                var wheel=rig.wheel[i]=Node("Axle",root,.839f*sign,r,i<2?1.28f:-1.28f);
                if(VehicleWreckAppearance.MissingWheel(car)==i)continue;
                if(FittedWheelAppearance.Supports(car)||FittedWheelAppearance.SupportsOverturned(car))
                {BuildFittedWheel(rig,i,car.type,sign,FittedWheelAppearance.SupportsOverturned(car));continue;}
                Part(wheel,tire,0,0,0,2*r,.119f,2*r,0,true);
                Part(wheel,burn?trim:steel,.127f*sign,0,0,r*1.28f,.012f,r*1.28f,0,true);
                Part(wheel,trim,.143f*sign,0,0,r*.95f,.01f,r*.95f,0,true);
                for(int j=0;j<3;j++)Part(wheel,burn?tire:steel,.156f*sign,0,0,.015f,.04f,r*1.13f,j*60);
            }
            if(!crush)
            {
                var lamp=Node("Low beam",shell,0,.61f,2.12f);
                rig.beams=lamp.gameObject.AddComponent<Light>();rig.beams.type=LightType.Spot;
                rig.beams.color=Tint(0xffe8b8);rig.beams.range=19;rig.beams.spotAngle=62;rig.beams.innerSpotAngle=34;
                rig.beams.intensity=88;lamp.localRotation=Quaternion.Euler(8,0,0);rig.beams.enabled=false;
            }
            if(burn || car.wreck==Wreck.Crushed)
            {
                rig.glass.localScale=new Vector3(.98f,.7f,.91f);
                for(int i=0;i<9;i++)Part(shell,i%2==0?tire:trim,(i%3-1)*.43f,.89f,.9f+i*.119f,.33f,.12f,.18f,i*19);
                if(burn)rig.boot.localRotation=Quaternion.Euler(33,0,0);
            }
            if(VehicleWreckAppearance.IntactTrim(car))
            {
                var detail=rig.exteriorDetail=Node("Road-ready coachwork details",shell);
                for(int side=-1;side<=1;side+=2)
                {
                    // Small trim stays in the original visual body envelope.
                    Part(detail,trim,side*.57f,.46f,2.090f,.67f,.10f,.035f).name="Lower bumper intake";
                    Part(detail,steel,side*.65f,.617f,2.045f,.32f,.018f,.027f).name="Headlamp upper casing";
                    Part(detail,trim,side*.62f,.55f,-2.077f,.29f,.035f,.030f).name="Rear lamp casing";
                    Part(detail,0xc3b29a,side*.82f,.464f,-1.43f,.035f,.10f,.28f).name="Rear quarter trim";
                    Part(detail,trim,side*.882f,.565f,-1.25f,.023f,.026f,.58f).name="Fixed quarter body seam";
                    Part(detail,trim,side*.87f,.40f,1.35f,.021f,.05f,.35f).name="Front quarter trim";
                }
                Part(detail,steel,0,.422f,-2.095f,.56f,.021f,.029f).name="Rear bumper inset";
                Part(detail,trim,0,.446f,2.095f,.80f,.018f,.025f).name="Front lower grille trim";
            }
            // Existing glazing is opaque; expose only the fitted interior
            // when the existing state actually removes the glass.
            var cabin=rig.cabinDetail=Node("Exposed ordinary cabin fittings",shell);
            for(int side=-1;side<=1;side+=2)
            {
                Part(cabin,0x4e4b45,side*.34f,.91f,.03f,.49f,.12f,.55f).name="Front seat cushion";
                Part(cabin,0x5d5b51,side*.34f,1.08f,-.19f,.49f,.35f,.13f,-9).name="Front seat back";
                Part(cabin,0x4d4c48,side*.34f,.91f,-.79f,.49f,.11f,.36f).name="Rear seat cushion";
            }
            Part(cabin,trim,0,.93f,.73f,1.16f,.15f,.24f).name="Dashboard";
            cabin.gameObject.SetActive(false);
            if(VehicleWreckAppearance.Underbody(car))
            {
                var under=rig.undercarriage=art.Place("OverturnedWreckUnderside",Vector3.zero);
                under.SetParent(shell,false);under.localPosition=new Vector3(0,.01f,0);
                // Actual missing wheel leaves a visually exposed, inert wheel mount.
                int missing=VehicleWreckAppearance.MissingWheel(car);
                float side=missing%2==0?-1:1,z=missing<2?1.28f:-1.28f;
                Part(shell,0x5e5144,side*.81f,.27f,z,.14f,.24f,.24f).name="Exposed damaged wheel mount";
            }
            BuildWipers(rig,car);
            BuildWindowCondition(rig,car,rear,back,roof);UpdateWindowCondition(rig,car);UpdateGlassFrost(rig,car);
            BuildVehicleBodyWear(rig,car);UpdateVehicleBodyWear(rig,car);
            root.localScale=new Vector3(car.Spec.width/1.8f,1,car.Spec.length/4.2f);
            return rig;
        }
        float roadZoom;
        void UpdateVehicleLeak(CarRig r,Vehicle v)
        {
            bool show=!v.Ruined&&v.FuelLeakPerHour>0&&Mathf.Abs(v.speed)<.25f;
            if(!show){if(r.leakDetail)r.leakDetail.gameObject.SetActive(false);return;}
            if(!r.leakDetail)
            {
                // Small active wet patch extending just past the original
                // rear quarter. Render only, not a new fuel source or hazard.
                var o=new GameObject("Active damaged tank wet patch");r.leakDetail=o.transform;r.leakDetail.SetParent(r.root,false);
                var points=new List<Vector3>{Vector3.zero};var triangles=new List<int>();
                for(int i=0;i<12;i++)
                {
                    float angle=i*Mathf.PI/6,rad=.72f+.24f*Mathf.Sin(i*7+v.id);
                    points.Add(new Vector3(Mathf.Cos(angle)*rad,0,Mathf.Sin(angle)*rad));
                    triangles.Add(0);triangles.Add(1+(i+1)%12);triangles.Add(i+1);
                }
                var mesh=new Mesh{name="Small active vehicle wet patch"};mesh.SetVertices(points);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
                r.meshes.Add(mesh);o.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=o.AddComponent<MeshRenderer>();renderer.sharedMaterial=Enamel(0x292820);renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            r.leakDetail.gameObject.SetActive(true);r.leakDetail.localPosition=new Vector3(.87f,.019f,-1.65f);
            float weight=Mathf.Clamp01(v.FuelLeakPerHour/1.485f);r.leakDetail.localScale=new Vector3(.24f+.22f*weight,1,.15f+.20f*weight);
        }
        void RoadScene(float dt)
        {
            retire.Clear();
            foreach(var pair in rigs)if(pair.Value.ruined!=pair.Key.Ruined || game.level!=0 || !game.fleet.Contains(pair.Key) || game.Range(pair.Key.x,pair.Key.z)>31)retire.Add(pair.Key);
            foreach(var car in retire){var old=rigs[car];Destroy(old.root.gameObject);foreach(var mesh in old.meshes)Destroy(mesh);rigs.Remove(car);}
            if(game.level!=0)return;
            foreach(var v in game.fleet)
            {
                if(game.Range(v.x,v.z)>28)continue;
                if(!rigs.TryGetValue(v,out var r))rigs[v]=r=Coachwork(v);
                bool flip=v.wreck==Wreck.Overturned;
                r.root.SetPositionAndRotation(Footing(v.x,v.z)+Vector3.up*VehicleWreckAppearance.RootLift(v),Quaternion.Euler(0,v.yaw*Mathf.Rad2Deg,flip?180:0));
                float dent=1-v.parts[6]*.01f;
                float jolt=v.bump*Mathf.Sin(v.bump*47);
                r.shell.localRotation=Quaternion.Euler(v.pitch+v.bodyPitch+jolt*5,0,v.roll+v.bodyRoll);
                r.bonnet.localRotation=Quaternion.Euler(8-dent*29,0,dent*8);
                r.bonnet.localPosition=new Vector3(.03f*dent,.8f+.09f*dent,1.52f-.11f*dent);
                UpdateWindowCondition(r,v);UpdateGlassFrost(r,v);UpdateVehicleBodyWear(r,v);UpdateVehicleLeak(r,v);UpdateWipers(r,v,dt);UpdateFittedWheelQuality(r,v.type);
                if(r.beams){r.beams.enabled=VehicleConditionAppearance.Headlamp(v,0);r.beams.intensity=22+.66f*v.parts[9];}
                if(v==game.Car && !prefs.quietCamera)view.transform.position+=view.transform.right*jolt*.29f;
                for(int i=0;i<2;i++)
                {
                    bool high=VehicleConditionAppearance.Headlamp(v,i);
                    r.front[i].sharedMaterial=Enamel(high?0xffe5ae:v.parts[9]<30?0x1c1814:0xb7ada0,high);
                    bool tail=VehicleConditionAppearance.Tail(v),reverse=VehicleConditionAppearance.Reverse(v);
                    r.tail[i].sharedMaterial=Enamel(tail&&v.braking?0xff170a:0x772321,tail);
                    r.reverse[i].sharedMaterial=Enamel(reverse?0xffeddf:0x93948b,reverse);
                }
                r.shell.localPosition=Vector3.up*(VehicleBodyAppearance.BaseLift(v.type)+v.heave);
                for(int i=0;i<4;i++)
                {
                    var p=r.wheel[i].localPosition;
                    p.y=VehicleBodyAppearance.WheelRadius(v.type)+(v.rise==null?0:v.rise[i]);r.wheel[i].localPosition=p;
                }
                for(int i=0;i<4;i++)r.wheel[i].localRotation=Quaternion.Euler(0,i<2?v.steering*24:0,0)*Quaternion.Euler(v.spin,0,VehicleWreckAppearance.WheelRoll(v,i));
                for(int i=0;i<2;i++)
                {
                    float angle=game.doorCar==v && game.boarding!=0 && (i==0)==(game.doorSide<0)?68*Mathf.Sin(Mathf.PI*Mathf.Abs(game.boarding)/.65f):0;
                    if(v.Ruined)angle=VehicleWreckAppearance.DoorAngle(v,i);
                    r.door[i].localRotation=Quaternion.Euler(0,i==0?angle:-angle,0);
                }
            }
        }
    }
}
