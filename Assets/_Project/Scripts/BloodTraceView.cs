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
                        var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);obj.name="Fading trail mark";
                        var hit=obj.GetComponent<Collider>();hit.enabled=false;Destroy(hit);
                        obj.GetComponent<Renderer>().sharedMaterial=Enamel(0x65352d);
                        traceMarks[i]=obj.transform;
                    }
                    float size=Mathf.Lerp(.07f,.18f,Mathf.Clamp01(mark.life/Expedition.BloodTraceLifetime));
                    var t=traceMarks[i];t.gameObject.SetActive(true);t.position=Footing(mark.x,mark.z)+Vector3.up*.014f;
                    t.localScale=new Vector3(size,.009f,size*.63f);
                    t.GetComponent<Renderer>().sharedMaterial=CurrentGore==GoreDetail.Off?Enamel(0x645f55):Enamel(0x65352d);
                    t.rotation=Quaternion.Euler(0,mark.id*37%180,0);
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
            public float life,size;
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
        Mesh combatBlotMesh;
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
            if(combatBlotMesh)Destroy(combatBlotMesh);
        }
        Mesh CombatBlot()
        {
            if(combatBlotMesh)return combatBlotMesh;
            var v=new System.Collections.Generic.List<Vector3>();var triangles=new System.Collections.Generic.List<int>();
            void Blob(float x,float z,float radius,float aspect,int count,int seed)
            {
                int b=v.Count;v.Add(new Vector3(x,0,z));
                for(int i=0;i<count;i++)
                {
                    float angle=i*Mathf.PI*2/count,rough=1+.19f*Mathf.Sin(i*2.67f+seed*.73f)+.09f*Mathf.Cos(i*4.1f);
                    v.Add(new Vector3(x+Mathf.Cos(angle)*radius*rough,0,z+Mathf.Sin(angle)*radius*aspect*rough));
                }
                for(int i=0;i<count;i++)triangles.AddRange(new[]{b,b+1+(i+1)%count,b+1+i});
            }
            Blob(0,0,.41f,.73f,13,7);Blob(.51f,.14f,.105f,.72f,8,3);Blob(-.40f,.29f,.079f,.7f,7,4);
            Blob(.15f,-.42f,.054f,.83f,7,5);Blob(-.51f,-.18f,.044f,.8f,7,8);
            combatBlotMesh=new Mesh{name="Original irregular fictional impact stain"};
            combatBlotMesh.SetVertices(v);combatBlotMesh.SetTriangles(triangles,0);combatBlotMesh.RecalculateNormals();combatBlotMesh.RecalculateBounds();return combatBlotMesh;
        }
        Transform CombatRenderObject(string title,Mesh mesh,Material material)
        {
            var o=new GameObject(title);o.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rr=o.AddComponent<MeshRenderer>();rr.sharedMaterial=material;
            rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;rr.receiveShadows=false;
            return o.transform;
        }
        void SpawnCombatStain(Vector3 at,int floor,int seed,float size)
        {
            if(floor!=game.level||game.WalkingStairs||game.obstacles.Exists(b=>b.Overlaps(at.x,at.z))||
                floor==0&&game.PondWet(at.x,at.z)||!game.VisibleAt(at.x,at.z))return;
            int atSlot=stainCursor++%CombatStainCapacity;var s=combatStains[atSlot]??=new ImpactStain();
            if(!s.root)s.root=CombatRenderObject("Physical contact ground stain",CombatBlot(),Enamel(0x742f2b));
            s.floor=floor;s.life=45;s.size=size;s.exposed=floor==0&&!game.RainVisualCovered(at.x,at.z);
            s.root.position=Footing(at.x,at.z)+Vector3.up*.013f;s.root.rotation=Quaternion.Euler(0,seed*37%360,0);
            s.root.localScale=new Vector3(size,1,size);s.root.gameObject.SetActive(true);
        }
        void SpawnActorContactMark(Transform anchor,Vector3 point,Vector3 direction,CombatImpact impact)
        {
            if(!anchor||direction.sqrMagnitude<.001f)return;
            var mark=combatSurfaceMarks[surfaceCursor++%CombatSurfaceCapacity]??=new ImpactSurfaceMark();
            if(!mark.root)mark.root=CombatRenderObject("Temporary bone-attached blood mark",CombatBlot(),Enamel(0x812b30));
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
                if(!d.root)d.root=CombatRenderObject("Fictional impact droplet",Resources.GetBuiltinResource<Mesh>("Sphere.fbx"),Enamel(0xa12629));
                Vector3 steer=Quaternion.Euler(0,R(-73,73),0)*direction;
                d.position=point+new Vector3(R(-.04f,.04f),R(-.025f,.035f),R(-.04f,.04f));
                d.velocity=steer*R(.48f,1.65f)+Vector3.up*R(.54f,1.25f);
                d.floor=impact.Floor;d.stairs=impact.OnStairs;d.life=1.25f;d.seed=impact.Id*29+i;d.size=R(.037f,.083f);
                d.mark=i<(economy||prefs.quietCamera?2:4);d.active=true;
                d.root.SetPositionAndRotation(d.position,Quaternion.FromToRotation(Vector3.up,d.velocity.normalized));
                d.root.localScale=new Vector3(d.size,d.size*1.45f,d.size);d.root.gameObject.SetActive(true);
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
                        SpawnCombatStain(new Vector3(next.x,ground,next.z),d.floor,d.seed,.32f+d.size*2.5f);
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
                if(visible){float size=s.size*Mathf.Lerp(.40f,1,Mathf.Clamp01(s.life/9));s.root.localScale=new Vector3(size,1,size);}
            }
        }
        void FreeBloodTraces()
        {
            foreach(var t in traceMarks)if(t)Destroy(t.gameObject);
        }
    }
}
