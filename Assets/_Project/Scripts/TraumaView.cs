using System.Collections.Generic;
using UnityEngine;

namespace Greywood
{
    sealed partial class ResidentView
    {
        // Simulate a metre-scale copy of the skeleton. Imported bone scale and
        // animation parents never reach PhysX. Each slot has its own floor and walls.
        static readonly bool[] slots=new bool[12];
        int slot=-1,removed;
        bool fallen;
        float age;
        GameObject stage;
        Vector3 offset;
        Infected subject;
        readonly List<(Transform bone,Rigidbody rb)> links=new();
        readonly List<(SkinnedMeshRenderer skin,Mesh original)> skins=new();
        readonly List<Mesh> fragments=new();
        readonly List<GameObject> pieces=new();
        readonly Material traumaMaterial;
        Material wound;
        public bool ChangedGait(Infected e)=>subject==e && e.crawler && (e.missing&12)!=0;
        public Vector3 Skull=>head.position;
        public int Bodies=>links.Count;
        public int Sections=>pieces.Count;
        // Keep the source individual's actual material overrides on existing
        // detached render sections; neither shared materials nor meshes are edited.
        static void CopySectionFinish(Renderer source,Renderer destination)
        {
            var block=new MaterialPropertyBlock();
            source.GetPropertyBlock(block);
            if(!block.isEmpty)destination.SetPropertyBlock(block);
            for(int i=0;i<source.sharedMaterials.Length;i++)
            {
                block.Clear();source.GetPropertyBlock(block,i);
                if(!block.isEmpty)destination.SetPropertyBlock(block,i);
            }
        }
        void Settle()
        {
            if(slot<0)return;
            slots[slot]=false;slot=-1;
            if(stage){stage.SetActive(false);Object.Destroy(stage);}
            links.Clear();
        }
        void ClearTrauma()
        {
            Settle();
            foreach(var pair in skins)if(pair.skin){Object.Destroy(pair.skin.sharedMesh);pair.skin.sharedMesh=pair.original;}
            foreach(var part in pieces)if(part)Object.Destroy(part);
            foreach(var mesh in fragments)Object.Destroy(mesh);
            if(wound)Object.Destroy(wound);
            pieces.Clear();fragments.Clear();skins.Clear();fallen=false;subject=null;removed=0;
        }
        bool Stage(Vector3 pos,Expedition world)
        {
            age=0;
            if(slot>=0)return true;
            slot=System.Array.IndexOf(slots,false);
            if(slot<0)return false;
            slots[slot]=true;
            stage=new GameObject("Impact simulation "+slot);
            offset=new Vector3(slot*32,-40,0)-pos;
            void Box(Vector3 center,Vector3 dimensions)
            {
                var box=stage.AddComponent<BoxCollider>();
                box.center=center+offset;box.size=dimensions;
            }
            Box(pos-Vector3.up*.16f,new Vector3(18,.32f,18));
            foreach(var b in world.obstacles)
            {
                if(Mathf.Abs(b.x-pos.x)>4+b.w*.5f || Mathf.Abs(b.z-pos.z)>4+b.d*.5f || b.Overlaps(pos.x,pos.z))continue;
                float height=Mathf.Min(b.w,b.d)<.28f?2.7f:.91f;
                Box(new Vector3(b.x,pos.y+height*.5f,b.z),new Vector3(b.w,height,b.d));
            }
            return true;
        }
        Rigidbody Link(Transform bone,Vector3 end,float radius,float mass,Rigidbody parent=null,float swing=40,bool hinge=false)
        {
            var proxy=new GameObject(bone.name);
            var t=proxy.transform;t.SetParent(stage.transform,false);
            t.SetPositionAndRotation(bone.position+offset,bone.rotation);
            var rb=proxy.AddComponent<Rigidbody>();
            rb.mass=mass;rb.solverIterations=14;rb.solverVelocityIterations=5;
            rb.angularDamping=.85f;rb.maxAngularVelocity=11;
            rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            var shape=new GameObject("Bone volume").transform;
            shape.SetParent(t,false);
            var axis=end-bone.position;
            shape.position=t.position+axis*.5f;
            if(axis.sqrMagnitude>.00001f)shape.rotation=Quaternion.FromToRotation(Vector3.up,axis.normalized);
            var c=shape.gameObject.AddComponent<CapsuleCollider>();
            c.radius=radius;c.height=Mathf.Max(radius*2,axis.magnitude+radius*.74f);
            if(parent)
            {
                var joint=proxy.AddComponent<CharacterJoint>();
                joint.connectedBody=parent;joint.enableProjection=true;
                joint.projectionDistance=.035f;joint.projectionAngle=12;
                var lateral=hinge?root.right:axis.normalized;
                joint.axis=t.InverseTransformDirection(lateral);
                var cross=Vector3.Cross(lateral,Vector3.up);
                if(cross.sqrMagnitude<.01f)cross=Vector3.Cross(lateral,Vector3.forward);
                joint.swingAxis=t.InverseTransformDirection(cross.normalized);
                joint.lowTwistLimit=new SoftJointLimit{limit=hinge?(bone==knees[0] || bone==knees[1]?-106:-14):-28};
                joint.highTwistLimit=new SoftJointLimit{limit=hinge?(bone==knees[0] || bone==knees[1]?14:106):28};
                joint.swing1Limit=new SoftJointLimit{limit=swing};joint.swing2Limit=new SoftJointLimit{limit=swing*.8f};
            }
            links.Add((bone,rb));return rb;
        }
        // Sample the actual skinned surface. Fingertips, sleeves and boots extend
        // beyond the conservative solver capsules and vary between the four rigs.
        float lift,nextFit;
        void FitFloor(float floor)
        {
            var sample=new Mesh();
            float bottom=float.MaxValue;
            var vertices=new List<Vector3>();
            foreach(var skin in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if(!skin.enabled || !VisibleInRig(skin.transform))continue;
                skin.BakeMesh(sample);sample.GetVertices(vertices);
                var up=skin.transform.localToWorldMatrix.GetRow(1);
                foreach(var v in vertices)
                    bottom=Mathf.Min(bottom,up.x*v.x+up.y*v.y+up.z*v.z+up.w);
            }
            Object.Destroy(sample);
            if(bottom==float.MaxValue)return;
            lift=Mathf.Clamp(floor+.004f-bottom,0,.26f);
        }
        bool VisibleInRig(Transform part)
        {
            for(var t=part;t && t!=root;t=t.parent)if(!t.gameObject.activeSelf)return false;
            return true;
        }
        void StartFall(Infected e,Vector3 pos,Expedition world)
        {
            if(fallen || !Stage(pos,world))return;
            fallen=true;lift=0;nextFit=.2f;
            Transform pelvis=spine.parent;
            var hips=Link(pelvis,spine.position,.145f*size,13);
            var torso=Link(spine,Vector3.Lerp(spine.position,head.position,.81f),.166f*size,25,hips,31);
            if((removed&16)==0)Link(head,head.position+(head.position-spine.position).normalized*.13f,.113f*size,5,torso,34);
            for(int i=0;i<2;i++)
            {
                if((removed&(1<<i))==0)
                {
                    var upper=Link(arms[i],elbows[i].position,.068f*size,2.7f,torso,82);
                    Link(elbows[i],Vector3.LerpUnclamped(elbows[i].position,hands[i].position,1.32f),.058f*size,2,upper,12,true);
                }
                if((removed&(4<<i))==0)
                {
                    var leg=Link(thighs[i],knees[i].position,.093f*size,8,hips,57);
                    var shin=Link(knees[i],feet[i].position,.071f*size,4,leg,9,true);
                    Link(feet[i],toes[i].position,.065f*size,1,shin,22);
                }
            }
            var direction=new Vector3(e.impulseX,0,e.impulseZ);
            if(direction.sqrMagnitude<.1f)direction=forward;
            bool road=e.struck>0 || e.prone>0;
            torso.AddForceAtPosition(direction*(road?32:54),head.position+offset,ForceMode.Impulse);
            hips.AddForce((road?-16:11)*direction,ForceMode.Impulse);
            foreach(var skin in body.GetComponentsInChildren<SkinnedMeshRenderer>())skin.updateWhenOffscreen=true;
        }
        void Cut(int bit,bool eject,Vector3 pos,Expedition world)
        {
            Transform joint=bit==16?head:bit<4?arms[bit-1]:thighs[bit/8];
            var pivot=joint.position;
            if(skins.Count==0)
                foreach(var skin in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    skins.Add((skin,skin.sharedMesh));skin.sharedMesh=Object.Instantiate(skin.sharedMesh);
                }
            Transform loose=null;
            if(eject && Stage(pos,world))
            {
                loose=new GameObject("Detached section").transform;
                loose.SetPositionAndRotation(pivot,joint.rotation);
                pieces.Add(loose.gameObject);
                var tip=bit==16?pivot+Vector3.up*.16f:bit<4?hands[bit-1].position:feet[bit/8].position;
                var rb=Link(loose,tip,bit==16?.126f:bit<4?.072f:.09f,bit<4?4:8);
                rb.linearVelocity=root.right*((bit&5)!=0?-1.37f:1.37f)+Vector3.up*1.25f;
                rb.angularVelocity=root.forward*5;
            }
            foreach(var (skin,original) in skins)
            {
                var bones=skin.bones;
                var belongs=new bool[bones.Length];bool any=false;
                for(int j=0;j<bones.Length;j++)if(bones[j] && bones[j].IsChildOf(joint))any=belongs[j]=true;
                if(!any)continue;
                var weights=original.boneWeights;
                if(weights.Length==0)continue;
                bool Match(int v)=>belongs[weights[v].boneIndex0];
                Mesh retained=skin.sharedMesh;
                Mesh baked=null;
                bool detach=loose && skin.gameObject.activeInHierarchy;
                if(detach){baked=new Mesh();skin.BakeMesh(baked);}
                bool hasGeometry=false;
                for(int i=0;i<retained.subMeshCount;i++)
                {
                    var triangles=retained.GetTriangles(i);
                    var keep=new List<int>();var off=new List<int>();
                    for(int j=0;j<triangles.Length;j+=3)
                    {
                        int a=triangles[j],b=triangles[j+1],c=triangles[j+2];
                        int votes=(Match(a)?1:0)+(Match(b)?1:0)+(Match(c)?1:0);
                        var into=votes>=2?off:keep;
                        into.Add(a);into.Add(b);into.Add(c);
                    }
                    // Each original triangle goes to exactly one mesh, including materials
                    // which contributed nothing to this detached section.
                    if(baked)baked.SetTriangles(off,i,false);
                    if(off.Count==0)continue;
                    hasGeometry=true;
                    retained.SetTriangles(keep,i,false);
                }
                if(!baked)continue;
                if(!hasGeometry){Object.Destroy(baked);continue;}
                var points=baked.vertices;
                for(int i=0;i<points.Length;i++)points[i]=loose.InverseTransformPoint(skin.transform.TransformPoint(points[i]));
                baked.vertices=points;baked.RecalculateNormals();baked.RecalculateBounds();fragments.Add(baked);
                var visual=new GameObject("Section mesh");visual.transform.SetParent(loose,false);
                visual.AddComponent<MeshFilter>().sharedMesh=baked;
                var section=visual.AddComponent<MeshRenderer>();section.sharedMaterials=skin.sharedMaterials;
                CopySectionFinish(skin,section);
            }
            if(!wound)
            {
                wound=new Material(traumaMaterial);
                wound.SetColor("_BaseColor",new Color(.125f,.012f,.008f));wound.SetFloat("_Smoothness",.15f);
            }
            void Cap(Transform anchor)
            {
                var cap=new GameObject("Wound cap");
                cap.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
                cap.AddComponent<MeshRenderer>().sharedMaterial=wound;
                cap.transform.position=pivot;
                Vector3 axis=joint.position-joint.parent.position;
                if(axis.sqrMagnitude>.0001f)cap.transform.rotation=Quaternion.FromToRotation(Vector3.up,axis);
                cap.transform.localScale=new Vector3(1,.42f,.9f)*(bit<4?.134f:bit==16?.12f:.183f)*size;
                cap.transform.SetParent(anchor,true);pieces.Add(cap);
            }
            Cap(joint.parent);if(loose)Cap(loose);
            removed|=bit;
        }
        bool Trauma(Infected e,Vector3 pos,Expedition world,float dt)
        {
            if(subject!=e){ClearTrauma();subject=e;initialized=false;fall=0;lift=0;}
            if(!initialized)return false;
            if(removed!=e.missing)
            {
                for(int bit=1;bit<=16;bit*=2)if((e.missing&bit)!=0 && (removed&bit)==0)Cut(bit,(e.fresh&bit)!=0,pos,world);
                e.fresh=0;
            }
            if(e.hp<=0 && !fallen)StartFall(e,pos,world);
            AdvanceTrauma(dt,true);
            return fallen;
        }

        void AdvanceTrauma(float dt,bool visible)
        {
            if(slot<0)return;
            // A room cutaway or brief camera change must not freeze a fall in midair.
            age+=dt;
            bool fit=fallen && (visible && age>=nextFit || age>3.4f);
            void Pose(float height)
            {
                foreach(var (bone,rb) in links)
                    bone.SetPositionAndRotation(rb.position-offset+(bone.parent?Vector3.up*height:Vector3.zero),rb.rotation);
            }
            if(visible || age>3.4f)Pose(fit?0:lift);
            if(fit)
            {
                FitFloor(root.position.y);Pose(lift);
                nextFit=age+(age<1.4f?.116f:.48f);
            }
            if(age>3.4f)Settle();
        }
    }
}
