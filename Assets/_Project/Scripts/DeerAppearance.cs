using System;
using System.Collections.Generic;
using UnityEngine;

namespace Greywood
{
    // Original metre-scale visual anatomy. No collider, hitbox, movement,
    // harvest, encounter or save state depends on these visual dimensions.
    public enum DeerPart { Torso, Neck, Head, Jaw, Ear, Antlers, Tail, FrontUpper, FrontLower, RearUpper, RearLower, Hoof }
    public enum DeerTone { Coat, Back, Pale, Dark, Ear, Antler }
    public static class DeerAppearance
    {
        public const float FrontUpper=.415f,FrontLower=.420f,RearUpper=.435f,RearLower=.435f,HoofHeight=.085f;
        public static readonly Vector3 NeckPivot=new Vector3(0,.925f,.365f),HeadPivot=new Vector3(0,.405f,.285f);
        public static readonly Vector3 TailPivot=new Vector3(0,1.016f,-.562f);
        public static Vector3 Hip(int i)=>new Vector3((i%2==0?-1:1)*(i<2?.142f:.165f),i<2?.897f:.887f,i<2?.352f:-.401f);
        public static bool Buck(int id,bool wild,bool healthy)=>wild?id==Expedition.FirstWildDeer:!healthy;
        public static float BuildScale(int id,bool wild,bool healthy)
            => Buck(id,wild,healthy)?1.04f: wild&&id==Expedition.FirstWildDeer+2?.88f:.95f;
        public static float BuildWidth(int id,bool wild,bool healthy)
            => Buck(id,wild,healthy)?1.03f:wild&&id==Expedition.FirstWildDeer+2?.94f:.96f;
        public static int Tone(DeerTone tone,int id,bool wild,bool healthy,CountySeason season)
        {
            bool buck=Buck(id,wild,healthy);
            int group=wild&&id==Expedition.FirstWildDeer+1?1:wild&&id==Expedition.FirstWildDeer+2?2:0;
            if(tone==DeerTone.Dark)return healthy?0x383027:0x4f4c42;
            if(tone==DeerTone.Antler)return 0xbca788;
            if(tone==DeerTone.Ear)return healthy?0xb99181:0x82766b;
            if(tone==DeerTone.Pale)return season==CountySeason.Winter?0xe1d6c3:0xd5c5aa;
            if(!healthy)return tone==DeerTone.Back?0x574f45:0x827a65;
            if(season==CountySeason.Winter)
                return tone==DeerTone.Back?(buck?0x655b50:0x746959):(group==1?0x968e7e:0x8e8576);
            if(season==CountySeason.Autumn)
                return tone==DeerTone.Back?0x795942:(group==1?0xb48e60:group==2?0xa38362:0xa07d56);
            if(season==CountySeason.Spring)
                return tone==DeerTone.Back?0x795538:(group==1?0xb18a5a:group==2?0xa17b52:0xa27e53);
            return tone==DeerTone.Back?(buck?0x765238:0x886243):(group==1?0xbc925f:group==2?0xb48254:0xa87a50);
        }
        public static float CycleLength(bool flee)=>flee?1.16f:.74f;
        public static float PhaseOffset(int leg,bool flee)
            => flee?(leg<2?(leg==0?0:.09f):(leg==2?.47f:.56f)):(leg==0?0:leg==1?.50f:leg==2?.73f:.23f);
        // The support phase travels backwards by actual cycle distance. It is
        // driven by observed world travel, not the passage of frame time.
        public static Vector2 FootTravel(int leg,float cycles,bool flee,float motion)
        {
            float p=Mathf.Repeat(cycles+PhaseOffset(leg,flee),1),stance=flee?.52f:.66f;
            float distance=CycleLength(flee)*stance;
            float forward,lift=0;
            if(p<stance)forward=distance*(.5f-p/stance);
            else
            {
                float s=(p-stance)/(1-stance);
                forward=Mathf.Lerp(-distance*.5f,distance*.5f,Mathf.SmoothStep(0,1,s));
                lift=(flee?.22f:.117f)*Mathf.Sin(s*Mathf.PI);
            }
            return new Vector2(forward*motion,lift*motion);
        }
        public static float MaximumBodyBob(int leg,float footY,float ankleZ)
        {
            float length=leg<2?FrontUpper+FrontLower:RearUpper+RearLower;
            Vector3 hip=Hip(leg);float dz=ankleZ-hip.z;
            return footY-hip.y+Mathf.Sqrt(Mathf.Max(0,(length-.001f)*(length-.001f)-dz*dz));
        }
        public readonly struct LegPose
        {
            public readonly Vector3 UpperEnd,FootEnd;
            public readonly Quaternion Upper,Lower,Hoof;
            public readonly bool Reachable;
            public LegPose(Vector3 knee,Vector3 foot,Quaternion upper,Quaternion lower,Quaternion hoof,bool reachable)
            {UpperEnd=knee;FootEnd=foot;Upper=upper;Lower=lower;Hoof=hoof;Reachable=reachable;}
        }
        // Analytic sagittal two-link fitting. The joint bends rearward to read
        // naturally against the hock. Both segments retain their exact length.
        public static LegPose SolveLeg(int i,float ankleY,float ankleZ)
        {
            Vector3 hip=Hip(i);
            float a=i<2?FrontUpper:RearUpper,b=i<2?FrontLower:RearLower;
            Vector2 requested=new Vector2(ankleY-hip.y,ankleZ-hip.z);
            float raw=requested.magnitude,max=a+b-.0005f,min=Mathf.Abs(a-b)+.0005f;
            bool reachable=raw>=min&&raw<=max;
            Vector2 dir=raw>.0001f?requested/raw:Vector2.left;
            float d=Mathf.Clamp(raw,min,max),along=(a*a+d*d-b*b)/(2*d);
            Vector2 perp=new Vector2(-dir.y,dir.x);
            Vector2 k=dir*along+perp*Mathf.Sqrt(Mathf.Max(0,a*a-along*along)),f=dir*d;
            Vector3 u=new Vector3(0,k.x,k.y),l=new Vector3(0,f.x-k.x,f.y-k.y);
            // The entire solution lies in the sagittal Y/Z plane. Unity's
            // general FromToRotation can snap almost parallel vectors to
            // identity, visibly breaking the exact lower-joint endpoint.
            // Construct the exact signed X rotation instead, including tiny
            // angles, preserving the already solved lengths and hoof contact.
            Quaternion Sagittal(Vector3 v)
            {
                float half=Mathf.Atan2(-v.z,-v.y)*.5f;
                return new Quaternion(Mathf.Sin(half),0,0,Mathf.Cos(half));
            }
            Quaternion upper=Sagittal(u),worldLower=Sagittal(l);
            return new LegPose(hip+u,hip+new Vector3(0,f.x,f.y),upper,Quaternion.Inverse(upper)*worldLower,Quaternion.Inverse(worldLower),reachable);
        }
        public readonly struct FittedMesh
        {
            public readonly Mesh Mesh;
            public readonly DeerTone[] Slots;
            public readonly Vector3[] Vertices;
            public FittedMesh(Mesh mesh,DeerTone[] slots,Vector3[] vertices){Mesh=mesh;Slots=slots;Vertices=vertices;}
        }
        readonly struct Ring
        {
            public readonly Vector3 c;
            public readonly float w,h;
            public Ring(float x,float y,float z,float w,float h){c=new Vector3(x,y,z);this.w=w;this.h=h;}
        }
        sealed class Builder
        {
            readonly List<Vector3> pos=new(),norm=new();
            readonly List<Vector2> uv=new();
            readonly List<int>[] faces=new List<int>[6];
            public Builder(){for(int i=0;i<faces.Length;i++)faces[i]=new List<int>();}
            // Closed loft with an explicit central spine, smooth radial
            // section normals and UVs. No built-in scaled spheres/cylinders.
            public void Loft(Ring[] rings,int sides,Func<int,float,DeerTone> color,bool alongX=false)
            {
                int start=pos.Count;
                float length=0;
                for(int i=1;i<rings.Length;i++)length+=Vector3.Distance(rings[i-1].c,rings[i].c);
                float dist=0;
                for(int i=0;i<rings.Length;i++)
                {
                    var ring=rings[i];
                    if(i>0)dist+=Vector3.Distance(rings[i-1].c,ring.c);
                    Vector3 tangent=(rings[Math.Min(rings.Length-1,i+1)].c-rings[Math.Max(0,i-1)].c).normalized;
                    Vector3 right=alongX?Vector3.forward:Vector3.right;
                    right=(right-tangent*Vector3.Dot(right,tangent)).normalized;
                    if(right.sqrMagnitude<.1f)right=Vector3.Cross(Vector3.up,tangent).normalized;
                    Vector3 top=Vector3.Cross(tangent,right).normalized;
                    for(int j=0;j<=sides;j++)
                    {
                        float angle=-Mathf.PI*.5f+Mathf.PI*2*j/sides,cs=Mathf.Cos(angle),sn=Mathf.Sin(angle);
                        pos.Add(ring.c+right*(ring.w*cs)+top*(ring.h*sn));
                        norm.Add((right*(cs/ring.w)+top*(sn/ring.h)).normalized);
                        uv.Add(new Vector2((float)j/sides,dist/Mathf.Max(.01f,length)));
                    }
                }
                // Shape-derived surface normals use successive physical
                // section contours, including narrowing at muzzle/tendons and
                // widening at shoulders. Duplicate UV seam vertices share
                // the same derivative instead of drawing a visible stripe.
                for(int i=0;i<rings.Length;i++)for(int j=0;j<=sides;j++)
                {
                    int j0=(j+sides-1)%sides,j1=(j+1)%sides;
                    Vector3 around=pos[start+i*(sides+1)+j1]-pos[start+i*(sides+1)+j0];
                    Vector3 along=pos[start+Math.Min(rings.Length-1,i+1)*(sides+1)+j%sides]-
                        pos[start+Math.Max(0,i-1)*(sides+1)+j%sides];
                    Vector3 fitted=Vector3.Cross(around,along).normalized;
                    if(fitted.sqrMagnitude>.5f)norm[start+i*(sides+1)+j]=fitted;
                }
                for(int i=0;i<rings.Length-1;i++)
                for(int j=0;j<sides;j++)
                {
                    int a=start+i*(sides+1)+j,b=a+1,c=a+sides+1,d=c+1;
                    var tris=faces[(int)color(i,-Mathf.PI*.5f+Mathf.PI*2*(j+.5f)/sides)];
                    tris.Add(a);tris.Add(b);tris.Add(c);tris.Add(b);tris.Add(d);tris.Add(c);
                }
                // Cap geometry shares the physical boundary, but separate
                // planar normal at the terminal face keeps the distal shape.
                for(int end=0;end<2;end++)
                {
                    int i=end==0?0:rings.Length-1,edge=start+i*(sides+1);
                    Vector3 tangent=(rings[Math.Min(rings.Length-1,i+1)].c-rings[Math.Max(0,i-1)].c).normalized*(end==0?-1:1);
                    int center=pos.Count;pos.Add(rings[i].c);norm.Add(tangent);uv.Add(new Vector2(.5f,.5f));
                    for(int j=0;j<sides;j++)
                    {
                        var tris=faces[(int)color(Mathf.Min(i,rings.Length-2),-Mathf.PI*.5f+Mathf.PI*2*(j+.5f)/sides)];
                        tris.Add(center);
                        tris.Add(edge+(end==0?j+1:j));tris.Add(edge+(end==0?j:j+1));
                    }
                }
            }
            public FittedMesh Finish(string name)
            {
                var mesh=new Mesh{name=name};mesh.SetVertices(pos);mesh.SetNormals(norm);mesh.SetUVs(0,uv);
                var slots=new List<DeerTone>();
                for(int i=0;i<faces.Length;i++)if(faces[i].Count>0)slots.Add((DeerTone)i);
                mesh.subMeshCount=slots.Count;
                for(int i=0;i<slots.Count;i++)mesh.SetTriangles(faces[(int)slots[i]],i,false);
                mesh.RecalculateBounds();return new FittedMesh(mesh,slots.ToArray(),pos.ToArray());
            }
        }
        static Ring R(float y,float z,float w,float h)=>new Ring(0,y,z,w,h);
        static DeerTone Coat(int i,float a)=>Mathf.Sin(a)>.66f?DeerTone.Back:Mathf.Sin(a)<-.73f?DeerTone.Pale:DeerTone.Coat;
        static DeerTone SolidCoat(int i,float a)=>DeerTone.Coat;
        static DeerTone Dark(int i,float a)=>DeerTone.Dark;
        static DeerTone Antler(int i,float a)=>DeerTone.Antler;
        // Independent original bear anatomy uses the same proven closed
        // loft builder, not the deer silhouette or an enlarged primitive.
        public static FittedMesh BuildBearBody()
        {
            var m=new Builder();
            m.Loft(new[]{R(.64f,-.79f,.095f,.115f),R(.66f,-.67f,.232f,.235f),
                R(.67f,-.44f,.326f,.294f),R(.69f,-.19f,.357f,.318f),
                R(.755f,.07f,.366f,.344f),R(.79f,.29f,.335f,.334f),
                R(.76f,.49f,.257f,.263f),R(.745f,.655f,.115f,.137f)},24,Coat);
            return m.Finish("Original bear ribcage shoulder and haunch");
        }
        public static FittedMesh BuildBearHead()
        {
            var m=new Builder();
            // Keep the occipital ring almost level with the next section.
            // Its tilted cross-section otherwise projects .07m behind the
            // intended joint and overlaps the neck, lengthening the skull.
            m.Loft(new[]{R(.060f,-.155f,.095f,.12f),R(.065f,-.08f,.195f,.175f),
                R(.055f,.056f,.207f,.163f),R(.018f,.17f,.162f,.126f),
                R(-.022f,.252f,.121f,.09f),R(-.035f,.338f,.091f,.062f),
                R(-.032f,.365f,.046f,.036f)},22,
                (i,a)=>i>=4?DeerTone.Pale:Mathf.Sin(a)>.70f?DeerTone.Back:DeerTone.Coat);
            return m.Finish("Original bear broad skull and tapered muzzle");
        }
        public const float BearUpper=.32f,BearLower=.25f,BearPawHeight=.075f,BearCycle=.68f;
        public static Vector3 BearHip(int i)=>new((i%2==0?-1:1)*.235f,.60f,i<2?.365f:-.43f);
        public static Vector2 BearFootTravel(int leg,float cycles,float motion)
        {
            float p=Mathf.Repeat(cycles+(leg==0||leg==3?0:.5f),1),stance=.69f,distance=BearCycle*stance;
            if(p<stance)return new Vector2(distance*(.5f-p/stance)*motion,0);
            float s=(p-stance)/(1-stance);
            return new Vector2(Mathf.Lerp(-distance*.5f,distance*.5f,Mathf.SmoothStep(0,1,s))*motion,.085f*Mathf.Sin(s*Mathf.PI)*motion);
        }
        public static float BearMaximumBob(int leg,float footY,float ankleZ)
        {
            var hip=BearHip(leg);float len=BearUpper+BearLower-.001f,dz=ankleZ-hip.z;
            return footY-hip.y+Mathf.Sqrt(Mathf.Max(0,len*len-dz*dz));
        }
        public static LegPose SolveBearLeg(int i,float ankleY,float ankleZ)
        {
            var hip=BearHip(i);float a=BearUpper,b=BearLower;
            var requested=new Vector2(ankleY-hip.y,ankleZ-hip.z);
            float raw=requested.magnitude,max=a+b-.0005f,min=Mathf.Abs(a-b)+.0005f;
            bool reachable=raw>=min&&raw<=max;
            var dir=raw>.0001f?requested/raw:Vector2.left;
            float d=Mathf.Clamp(raw,min,max),along=(a*a+d*d-b*b)/(2*d);
            var perp=new Vector2(-dir.y,dir.x);
            var k=dir*along+perp*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));var f=dir*d;
            var u=new Vector3(0,k.x,k.y);var l=new Vector3(0,f.x-k.x,f.y-k.y);
            Quaternion Rot(Vector3 v){float half=Mathf.Atan2(-v.z,-v.y)*.5f;return new Quaternion(Mathf.Sin(half),0,0,Mathf.Cos(half));}
            var upper=Rot(u);var lower=Rot(l);
            return new LegPose(hip+u,hip+new Vector3(0,f.x,f.y),upper,Quaternion.Inverse(upper)*lower,Quaternion.Inverse(lower),reachable);
        }
        public static FittedMesh Build(DeerPart part)
        {
            var m=new Builder();
            switch(part)
            {
                case DeerPart.Torso:
                    // Rounded hindquarters, tucked flank, deep ribcage and
                    // raised shoulder in a continuous hide profile.
                    m.Loft(new[]{R(.87f,-.635f,.060f,.089f),R(.88f,-.556f,.166f,.185f),R(.88f,-.405f,.214f,.239f),
                        R(.89f,-.248f,.181f,.215f),R(.84f,-.073f,.202f,.231f),R(.845f,.132f,.228f,.252f),
                        R(.865f,.305f,.214f,.248f),R(.902f,.45f,.173f,.207f),R(.943f,.559f,.113f,.133f),R(.971f,.59f,.039f,.061f)},20,
                        (i,a)=>i<2&&Mathf.Sin(a)<.18f?DeerTone.Pale:Coat(i,a));break;
                case DeerPart.Neck:
                    m.Loft(new[]{R(-.045f,-.052f,.158f,.152f),R(.066f,.045f,.139f,.164f),R(.180f,.102f,.109f,.141f),
                        R(.292f,.18f,.086f,.111f),R(.386f,.263f,.084f,.091f),R(.438f,.302f,.068f,.071f)},16,
                        (i,a)=>Mathf.Sin(a)<-.38f?DeerTone.Pale:Coat(i,a));break;
                case DeerPart.Head:
                    // Long deer-shaped face, distinct orbit, sloping bridge,
                    // jawline and short dark nasal pad. No separate block head.
                    m.Loft(new[]{R(.013f,-.103f,.065f,.077f),R(.042f,-.056f,.116f,.112f),R(.045f,.05f,.123f,.102f),
                       R(.019f,.131f,.089f,.085f),R(-.015f,.212f,.061f,.06f),R(-.027f,.28f,.054f,.043f),
                       R(-.018f,.304f,.048f,.032f),R(-.013f,.316f,.022f,.015f)},18,
                       (i,a)=>i>=5?(Mathf.Sin(a)<-.38f?DeerTone.Pale:DeerTone.Dark):Mathf.Sin(a)<-.46f?DeerTone.Pale:Coat(i,a));
                    // Lateral eyes with tapered orbital surrounds are dark,
                    // not bright predator eyes.
                    foreach(int sign in new[]{-1,1})
                    {
                        m.Loft(new[]{new Ring(sign*.102f,.066f,.068f,.013f,.013f),new Ring(sign*.119f,.061f,.081f,.024f,.021f),
                            new Ring(sign*.126f,.059f,.095f,.011f,.011f)},10,Dark,true);
                    }
                    break;
                case DeerPart.Jaw:
                    m.Loft(new[]{R(-.016f,0,.068f,.037f),R(-.028f,.057f,.055f,.038f),R(-.027f,.133f,.035f,.025f),
                        R(-.018f,.18f,.026f,.014f),R(-.013f,.199f,.012f,.009f)},12,
                        (i,a)=>Mathf.Sin(a)<.4f?DeerTone.Pale:DeerTone.Dark);
                    break;
                case DeerPart.Ear:
                    m.Loft(new[]{R(0,0,.031f,.025f),R(.055f,-.005f,.054f,.021f),R(.115f,-.026f,.061f,.023f),
                         R(.17f,-.044f,.046f,.018f),R(.216f,-.063f,.022f,.011f),R(.236f,-.070f,.004f,.004f)},12,
                         (i,a)=>Mathf.Sin(a)<-.14f&&i>0&&i<4?DeerTone.Ear:i>=4?DeerTone.Back:DeerTone.Coat);
                    break;
                case DeerPart.Tail:
                    m.Loft(new[]{R(0,0,.064f,.055f),R(-.026f,-.066f,.085f,.068f),R(-.066f,-.136f,.073f,.054f),
                       R(-.101f,-.193f,.038f,.026f),R(-.12f,-.218f,.005f,.007f)},14,
                       (i,a)=>Mathf.Sin(a)>.16f?DeerTone.Pale:DeerTone.Coat);break;
                case DeerPart.Antlers:
                    foreach(int sign in new[]{-1,1})
                    {
                        Ring A(float x,float y,float z,float radius)=>new Ring(sign*x,y,z,radius,radius);
                        m.Loft(new[]{A(.067f,.102f,-.032f,.031f),A(.105f,.21f,-.07f,.028f),A(.196f,.31f,-.116f,.023f),
                            A(.275f,.37f,-.073f,.018f),A(.291f,.445f,.016f,.011f),A(.272f,.519f,.084f,.0025f)},10,Antler);
                        m.Loft(new[]{A(.106f,.209f,-.07f,.019f),A(.107f,.294f,.017f,.013f),A(.121f,.343f,.062f,.003f)},9,Antler);
                        m.Loft(new[]{A(.196f,.31f,-.116f,.017f),A(.205f,.409f,-.145f,.011f),A(.194f,.49f,-.148f,.0025f)},9,Antler);
                        m.Loft(new[]{A(.274f,.365f,-.075f,.012f),A(.335f,.426f,-.063f,.008f),A(.351f,.497f,-.045f,.0025f)},9,Antler);
                    }
                    break;
                case DeerPart.FrontUpper:
                    m.Loft(new[]{R(.075f,0,.062f,.099f),R(-.025f,-.002f,.083f,.112f),R(-.13f,-.012f,.058f,.072f),
                       R(-.24f,.007f,.036f,.043f),R(-.363f,0,.028f,.030f),R(-FrontUpper,0,.030f,.032f),
                       R(-FrontUpper-.028f,0,.024f,.027f)},12,SolidCoat);break;
                case DeerPart.RearUpper:
                    m.Loft(new[]{R(.08f,0,.075f,.126f),R(-.025f,.022f,.106f,.146f),R(-.14f,.024f,.080f,.102f),
                       R(-.255f,.017f,.045f,.061f),R(-.365f,-.005f,.031f,.039f),R(-RearUpper,0,.032f,.033f),
                       R(-RearUpper-.029f,0,.025f,.027f)},14,SolidCoat);break;
                case DeerPart.FrontLower:
                case DeerPart.RearLower:
                    float len=part==DeerPart.FrontLower?FrontLower:RearLower;
                    m.Loft(new[]{R(.028f,0,.026f,.029f),R(-.012f,0,.031f,.035f),R(-.082f,.001f,.020f,.023f),
                        R(-.205f,.004f,.017f,.022f),R(-len+.075f,.003f,.024f,.027f),R(-len+.015f,0,.028f,.032f),
                        R(-len-.015f,0,.023f,.028f)},12,(i,a)=>i>=4?DeerTone.Back:Coat(i,a));break;
                case DeerPart.Hoof:
                    // Two separate wedge-like toes, flat sole, visible cleft
                    // between them instead of cylinders or square feet.
                    foreach(int side in new[]{-1,1})
                    {
                        float x=side*.025f;
                        m.Loft(new[]{new Ring(x,-.041f,-.043f,.018f,.039f),new Ring(x,-.042f,-.013f,.022f,.043f),
                            new Ring(x,-.05f,.036f,.023f,.035f),new Ring(x,-.058f,.078f,.021f,.027f),
                            new Ring(x,-.06f,.091f,.009f,.024f)},12,Dark);
                    }
                    break;
            }
            return m.Finish("Original anatomically fitted deer "+part);
        }
    }
}
