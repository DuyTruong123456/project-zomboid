using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly Transform[] traceMarks=new Transform[Expedition.MaxBloodTraces];
        void DrawBloodTraces()
        {
            for(int i=0;i<traceMarks.Length;i++)
            {
                var mark=i<game.bloodTraces.Count?game.bloodTraces[i]:null;
                bool show=mark!=null&&mark.floor==game.level&&mark.life>0&&game.Range(mark.x,mark.z)<20&&game.VisibleAt(mark.x,mark.z);
                if(show)
                {
                    if(!traceMarks[i])
                    {
                        traceMarks[i]=CombatRenderObject("Fading irregular trail mark",StainMesh(StainFamily.Trace,mark.id),StainFinish(StainFamily.Trace,mark.id));
                    }
                    float size=Mathf.Lerp(.07f,.18f,Mathf.Clamp01(mark.life/Expedition.BloodTraceLifetime));
                    var t=traceMarks[i];t.gameObject.SetActive(true);t.position=Footing(mark.x,mark.z)+Vector3.up*.014f;
                    t.localScale=new Vector3(size,1,size*(.78f+.28f*StainUnit(mark.id,2)));
                    t.GetComponent<MeshFilter>().sharedMesh=StainMesh(StainFamily.Trace,mark.id);
                    t.GetComponent<Renderer>().sharedMaterial=CurrentGore==GoreDetail.Off?StainFinish(StainFamily.Trace,0,true):StainFinish(StainFamily.Trace,mark.id);
                    // Use the previous actual on-foot trace direction when
                    // available. A teleport/floor break retains stable local rotation.
                    float yaw=mark.id*37%180;
                    if(i>0&&game.bloodTraces[i-1] is BloodTrace previous&&previous.floor==mark.floor&&previous.id==mark.id-1)
                    {
                        var delta=new Vector2(mark.x-previous.x,mark.z-previous.z);
                        if(delta.sqrMagnitude>.05f&&delta.sqrMagnitude<4)yaw=Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg;
                    }
                    t.rotation=Quaternion.Euler(0,yaw,0);
                }
                else if(traceMarks[i])traceMarks[i].gameObject.SetActive(false);
            }
        }
        // Dedicated bounded aesthetic physics pool. No collider, damage,
        // ballistic gameplay, AI scent source or save state is added.
        sealed class ImpactDrop
        {
            public Transform root;
            public Vector3 position,velocity;
            public int floor,seed;
            public float life,size;
            public bool active,stairs,mark;
        }
        sealed class ImpactStain
        {
            public Transform root;
            public int floor;
            public float life,size,stretch;
            public bool exposed;
        }
        sealed class ImpactSurfaceMark
        {
            public Transform root;
            public float life;
            public int floor;
            public bool stairs;
        }
        const int CombatDropCapacity=96,CombatStainCapacity=36,CombatSurfaceCapacity=24;
        readonly ImpactDrop[] combatDrops=new ImpactDrop[CombatDropCapacity];
        readonly ImpactStain[] combatStains=new ImpactStain[CombatStainCapacity];
        readonly ImpactSurfaceMark[] combatSurfaceMarks=new ImpactSurfaceMark[CombatSurfaceCapacity];
        enum StainFamily { Trace, Contact, Pool }
        const int StainVariants=8;
        readonly Mesh[,] stainMeshes=new Mesh[3,StainVariants];
        readonly Material[,] stainFinishes=new Material[3,4];
        Material neutralStain;
        static uint StainHash(int seed,int channel)
        {
            unchecked{uint h=(uint)seed*0x9e3779b9u+(uint)channel*0x85ebca6bu;h^=h>>16;h*=0x7feb352du;h^=h>>15;h*=0x846ca68bu;return h^(h>>16);}
        }
        static float StainUnit(int seed,int channel)=>(StainHash(seed,channel)&65535u)/65535f;
        Mesh StainMesh(StainFamily family,int seed)=>StainMeshVariant(family,(int)(StainHash(seed,5)%StainVariants));
        Expedition impactViewRun;
        int impactCursor,dropCursor,stainCursor,surfaceCursor;
        float lastImpactClock;
        CombatImpactKind lastVisibleImpactKind;
        Vector3 lastVisibleImpactPoint;
        int ActiveCombatDrops=>System.Array.FindAll(combatDrops,d=>d!=null&&d.active&&d.root&&d.root.gameObject.activeSelf).Length;
        int ActiveCombatStains=>System.Array.FindAll(combatStains,d=>d!=null&&d.life>0&&d.root&&d.root.gameObject.activeSelf).Length;
        int ActiveCombatSurfaceMarks=>System.Array.FindAll(combatSurfaceMarks,d=>d!=null&&d.life>0&&d.root&&d.root.gameObject.activeInHierarchy).Length;
        void ClearCombatImpactVisuals()
        {
            foreach(var d in combatDrops)if(d!=null){d.active=false;if(d.root)d.root.gameObject.SetActive(false);}
            foreach(var s in combatStains)if(s!=null){s.life=0;if(s.root)s.root.gameObject.SetActive(false);}
            foreach(var m in combatSurfaceMarks)if(m!=null){m.life=0;if(m.root){m.root.gameObject.SetActive(false);m.root.SetParent(null,true);}}
            dropCursor=stainCursor=surfaceCursor=0;
        }
        void FreeCombatImpactVisuals()
        {
            foreach(var d in combatDrops)if(d?.root)Destroy(d.root.gameObject);
            foreach(var s in combatStains)if(s?.root)Destroy(s.root.gameObject);
            foreach(var m in combatSurfaceMarks)if(m?.root)Destroy(m.root.gameObject);
            foreach(var mesh in stainMeshes)if(mesh)Destroy(mesh);
            foreach(var material in stainFinishes)if(material)Destroy(material);
            if(neutralStain)Destroy(neutralStain);
        }
        Mesh StainMeshVariant(StainFamily family,int variant)
        {
            int category=(int)family;
            var cached=stainMeshes[category,variant];if(cached)return cached;
            var v=new System.Collections.Generic.List<Vector3>();var triangles=new System.Collections.Generic.List<int>();
            int salt=variant+category*29+107;
            // Original asymmetrical painted silhouettes, never circular decals.
            // The pointed tips and detached small droplets share a single mesh;
            // local +Z points along an actual landing/movement direction.
            void Patch(float x,float z,float width,float length,int count,int seed,float tip)
            {
                int b=v.Count;v.Add(new Vector3(x,0,z));
                float phase=StainUnit(seed,0)*Mathf.PI*2;
                for(int i=0;i<count;i++)
                {
                    float angle=i*Mathf.PI*2/count;
                    float wave=.19f*Mathf.Sin(angle*3+phase)+.11f*Mathf.Sin(angle*7-phase);
                    float rough=.73f+StainUnit(seed,i+11)*.35f+wave;
                    float forward=Mathf.Max(0,Mathf.Sin(angle));
                    float rear=Mathf.Max(0,-Mathf.Sin(angle));
                    // Different long and short radii even on adjacent vertices,
                    // with a forward lobe rather than a symmetric radial stamp.
                    float edge=rough+(i%5==variant%5?.22f:0);
                    v.Add(new Vector3(x+Mathf.Cos(angle)*width*edge,0,
                        z+Mathf.Sin(angle)*length*edge*(1+tip*forward-.18f*rear)));
                }
                for(int i=0;i<count;i++){triangles.Add(b);triangles.Add(b+1+(i+1)%count);triangles.Add(b+1+i);}
            }
            if(family==StainFamily.Trace)
            {
                Patch(-.035f,-.08f,.18f+StainUnit(salt,3)*.09f,.26f,15,salt,.36f);
                Patch(.09f,.24f,.075f,.11f,9,salt+31,.42f);
                if(variant%2==0)Patch(-.16f,.43f,.043f,.065f,7,salt+53,.35f);
            }
            else if(family==StainFamily.Contact)
            {
                Patch(-.035f,-.09f,.21f+StainUnit(salt,3)*.11f,.29f,23,salt,.40f);
                // Narrow irregular off-axis streaks and small discrete droplets.
                // The furthest edge stays within the existing tiny visual footprint.
                Patch(.14f,.28f,.043f,.13f,11,salt+33,.65f);
                Patch(-.22f,.30f,.06f,.09f,9,salt+61,.48f);
                for(int j=0;j<3+variant%3;j++)
                {
                    float x=(StainUnit(salt,j+81)-.5f)*.76f,z=.19f+StainUnit(salt,j+93)*.42f;
                    float w=.019f+.03f*StainUnit(salt,j+113);
                    Patch(x,z,w,w*(1.15f+StainUnit(salt,j+123)),7,salt+j*17+71,.35f);
                }
            }
            else
            {
                Patch(-.07f,-.15f,.36f,.35f,27,salt,.25f);
                Patch(.17f,.23f,.18f,.19f,15,salt+19,.28f);
                Patch(-.35f,.19f,.09f,.115f,11,salt+55,.4f);
                Patch(.26f,.49f,.043f,.09f,9,salt+72,.35f);
                Patch(-.23f,.55f,.025f,.048f,7,salt+93,.28f);
            }
            var mesh=new Mesh{name="Original irregular "+family+" mark "+variant};
            mesh.SetVertices(v);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            return stainMeshes[category,variant]=mesh;
        }
        Material StainFinish(StainFamily family,int seed,bool neutral=false)
        {
            if(neutral)
            {
                if(!neutralStain){neutralStain=new Material(surface){name="Neutral abstract trace"};neutralStain.color=Tint(0x645f55);neutralStain.SetFloat("_Metallic",0);neutralStain.SetFloat("_Smoothness",.04f);}
                return neutralStain;
            }
            int category=(int)family,tone=(int)(StainHash(seed,11)%4);
            var m=stainFinishes[category,tone];if(m)return m;
            int color=family==StainFamily.Trace?(tone switch{0=>0x653129,1=>0x59312a,2=>0x702d2b,_=>0x5b2b26}):
                family==StainFamily.Contact?(tone switch{0=>0x752825,1=>0x842b28,2=>0x642520,_=>0x762d2a}):
                (tone switch{0=>0x4c2925,1=>0x56302b,2=>0x542723,_=>0x60312c});
            m=new Material(surface){name="Matte nonmetallic "+family+" mark "+tone};m.color=Tint(color);
            m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",family==StainFamily.Contact?.17f:.07f);
            return stainFinishes[category,tone]=m;
        }
        void ApplyStain(Transform root,StainFamily family,int seed)
        {
            root.GetComponent<MeshFilter>().sharedMesh=StainMesh(family,seed);
            root.GetComponent<Renderer>().sharedMaterial=StainFinish(family,seed);
        }
        Transform CombatRenderObject(string title,Mesh mesh,Material material)
        {
            var o=new GameObject(title);o.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rr=o.AddComponent<MeshRenderer>();rr.sharedMaterial=material;
            rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;rr.receiveShadows=false;
            return o.transform;
        }
        void SpawnCombatStain(Vector3 at,int floor,int seed,float size,Vector3 velocity)
        {
            if(floor!=game.level||game.WalkingStairs||game.obstacles.Exists(b=>b.Overlaps(at.x,at.z))||
                floor==0&&game.PondWet(at.x,at.z)||!game.VisibleAt(at.x,at.z))return;
            int atSlot=stainCursor++%CombatStainCapacity;var s=combatStains[atSlot]??=new ImpactStain();
            if(!s.root)s.root=CombatRenderObject("Physical contact ground stain",StainMesh(StainFamily.Contact,seed),StainFinish(StainFamily.Contact,seed));
            ApplyStain(s.root,StainFamily.Contact,seed);
            s.floor=floor;s.life=45;s.size=size;s.exposed=floor==0&&!game.RainVisualCovered(at.x,at.z);
            s.root.position=Footing(at.x,at.z)+Vector3.up*.013f;
            var travel=new Vector2(velocity.x,velocity.z);float yaw=travel.sqrMagnitude>.015f?Mathf.Atan2(travel.x,travel.y)*Mathf.Rad2Deg:seed*37%360;
            s.root.rotation=Quaternion.Euler(0,yaw,0);s.stretch=.85f+Mathf.Min(.55f,travel.magnitude*.28f);
            s.root.localScale=new Vector3(size,1,size*s.stretch);s.root.gameObject.SetActive(true);
        }
        void SpawnActorContactMark(Transform anchor,Vector3 point,Vector3 direction,CombatImpact impact)
        {
            if(!anchor||direction.sqrMagnitude<.001f)return;
            var mark=combatSurfaceMarks[surfaceCursor++%CombatSurfaceCapacity]??=new ImpactSurfaceMark();
            if(!mark.root)mark.root=CombatRenderObject("Temporary bone-attached blood mark",StainMesh(StainFamily.Contact,impact.Id),StainFinish(StainFamily.Contact,impact.Id));
            ApplyStain(mark.root,StainFamily.Contact,impact.Id);
            var t=mark.root;t.SetParent(null,true);
            var normal=-direction.normalized;
            t.SetPositionAndRotation(point+normal*.012f,Quaternion.FromToRotation(Vector3.up,normal)*Quaternion.Euler(0,impact.Id*47%360,0));
            float size=impact.Zone==ZoneHit.Torso?.23f:.16f;t.localScale=new Vector3(size,1,size);
            // Follows the actual animated bone, never modifies shared skinned
            // meshes/materials or adds collision. Retired with the actor/run.
            t.SetParent(anchor,true);t.gameObject.SetActive(true);
            mark.life=22;mark.floor=impact.Floor;mark.stairs=impact.OnStairs;
        }
        void SpawnCombatBurst(CombatImpact impact)
        {
            if(impact.Floor!=game.level&&!(impact.OnStairs&&game.WalkingStairs)||
                !impact.OnStairs&&!game.VisibleAt(impact.X,impact.Z)||game.Range(impact.X,impact.Z)>21)return;
            var direction=new Vector3(impact.DirX,0,impact.DirZ).normalized;
            Vector3 point=Vector3.zero;Transform anchor=null;
            bool found=false;
            if(impact.Kind==CombatImpactKind.PlayerBite)found=survivor.TryCombatContact(impact.Zone,direction,out point,out anchor);
            else
            {
                int index=game.enemies.FindIndex(e=>e.id==impact.TargetId);
                if(index>=0&&index<walkers.Count&&walkers[index]!=null)found=walkers[index].TryCombatContact(impact.Zone,direction,out point,out anchor);
            }
            // A removed/streamed actor cannot create an invisible remote cue.
            if(!found)return;
            if(Vector2.Distance(new Vector2(point.x,point.z),new Vector2(impact.X,impact.Z))>1.35f)return;
            lastVisibleImpactKind=impact.Kind;lastVisibleImpactPoint=point;
            SpawnActorContactMark(anchor,point,direction,impact);
            int count=economy||prefs.quietCamera?5:impact.Kind==CombatImpactKind.Shot?13:impact.Kind==CombatImpactKind.Melee?10:9;
            var rng=new System.Random(impact.Id*161+17);float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
            for(int i=0;i<count;i++)
            {
                int slot=dropCursor++%CombatDropCapacity;var d=combatDrops[slot]??=new ImpactDrop();
                if(!d.root)d.root=CombatRenderObject("Fictional impact droplet",Resources.GetBuiltinResource<Mesh>("Sphere.fbx"),StainFinish(StainFamily.Contact,impact.Id*29+i));
                Vector3 steer=Quaternion.Euler(0,R(-73,73),0)*direction;
                d.position=point+new Vector3(R(-.04f,.04f),R(-.025f,.035f),R(-.04f,.04f));
                d.velocity=steer*R(.48f,1.65f)+Vector3.up*R(.54f,1.25f);
                d.floor=impact.Floor;d.stairs=impact.OnStairs;d.life=1.25f;d.seed=impact.Id*29+i;d.size=R(.018f,.055f);
                d.mark=i<(economy||prefs.quietCamera?2:4);d.active=true;
                d.root.GetComponent<Renderer>().sharedMaterial=StainFinish(StainFamily.Contact,d.seed);
                d.root.SetPositionAndRotation(d.position,Quaternion.FromToRotation(Vector3.up,d.velocity.normalized));
                d.root.localScale=new Vector3(d.size,d.size*(1.6f+StainUnit(d.seed,3)*1.4f),d.size);d.root.gameObject.SetActive(true);
            }
        }
        void DrawCombatImpactVisuals(float dt)
        {
            if(impactViewRun!=game)
            {
                ClearCombatImpactVisuals();impactViewRun=game;impactCursor=game.combatImpactSerial;lastImpactClock=game.MealNow;
            }
            if(!inRun){ClearCombatImpactVisuals();return;}
            if(CurrentGore==GoreDetail.Off){ClearCombatImpactVisuals();impactCursor=game.combatImpactSerial;return;}
            if(mode!=ScreenMode.Play)return;
            if(impactCursor>game.combatImpactSerial){ClearCombatImpactVisuals();impactCursor=0;}
            foreach(var impact in game.combatImpacts)
            {
                if(impact.Id<=impactCursor)continue;
                SpawnCombatBurst(impact);impactCursor=impact.Id;
            }
            float clockChange=Mathf.Clamp(game.MealNow-lastImpactClock,0,180);lastImpactClock=game.MealNow;
            foreach(var d in combatDrops)
            {
                if(d==null||!d.active)continue;
                if(d.floor!=game.level&&!(d.stairs&&game.WalkingStairs))
                {d.active=false;d.root.gameObject.SetActive(false);continue;}
                d.life-=dt;
                d.velocity+=Vector3.down*(4.8f*dt);
                Vector3 next=d.position+d.velocity*dt;
                // Use the actual game world wall intervals for this cosmetic
                // contact simulation; no particles fly through solid walls.
                if(!d.stairs&&!game.Clear(d.position.x,d.position.z,next.x,next.z,movement:true,padding:.015f))
                {next.x=d.position.x;next.z=d.position.z;d.velocity.x*= -.2f;d.velocity.z*= -.2f;}
                float ground=d.stairs?FloorHeight+.054f:Footing(next.x,next.z).y;
                if(next.y<=ground+.012f||d.life<=0)
                {
                    if(d.mark&&!d.stairs&&next.y<=ground+.05f)
                        SpawnCombatStain(new Vector3(next.x,ground,next.z),d.floor,d.seed,.20f+d.size*2.1f,d.velocity);
                    d.active=false;d.root.gameObject.SetActive(false);continue;
                }
                d.position=next;d.root.position=next;
                if(d.velocity.sqrMagnitude>.01f)d.root.rotation=Quaternion.FromToRotation(Vector3.up,d.velocity.normalized);
                d.root.gameObject.SetActive(d.stairs||game.VisibleAt(next.x,next.z));
            }
            foreach(var m in combatSurfaceMarks)
            {
                if(m==null||m.life<=0||!m.root)continue;
                m.life-=clockChange;
                if(m.life<=0){m.root.gameObject.SetActive(false);m.root.SetParent(null,true);continue;}
                m.root.gameObject.SetActive((m.floor==game.level||(m.stairs&&game.WalkingStairs))&&game.Range(m.root.position.x,m.root.position.z)<22&&
                    (m.stairs||game.VisibleAt(m.root.position.x,m.root.position.z)));
            }
            foreach(var s in combatStains)
            {
                if(s==null||s.life<=0)continue;
                s.life-=clockChange*(s.exposed&&game.Raining?3.4f:1);
                bool visible=s.life>0&&s.floor==game.level&&!game.WalkingStairs&&game.Range(s.root.position.x,s.root.position.z)<22&&game.VisibleAt(s.root.position.x,s.root.position.z);
                s.root.gameObject.SetActive(visible);
                if(visible){float size=s.size*Mathf.Lerp(.40f,1,Mathf.Clamp01(s.life/9));s.root.localScale=new Vector3(size,1,size*s.stretch);}
            }
        }
        void FreeBloodTraces()
        {
            foreach(var t in traceMarks)if(t)Destroy(t.gameObject);
        }
    }
}
