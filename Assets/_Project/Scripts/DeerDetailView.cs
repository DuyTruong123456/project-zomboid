using System;
using System.Collections.Generic;
using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class DeerBinding
        {
            public MeshRenderer renderer;
            public DeerAppearance.FittedMesh asset;
        }
        readonly Dictionary<DeerPart,DeerAppearance.FittedMesh> detailedDeerMeshes=new();
        Material deerFinish;
        Texture2D deerFur;
        DeerAppearance.FittedMesh bearBodyMesh,bearHeadMesh;
        DeerAppearance.FittedMesh FittedDeerMesh(DeerPart part)
        {
            if(!detailedDeerMeshes.TryGetValue(part,out var asset))
                detailedDeerMeshes[part]=asset=DeerAppearance.Build(part);
            return asset;
        }
        void PrepareDeerFinish()
        {
            if(deerFinish)return;
            deerFinish=new Material(surface){name="Matte original deer coat",enableInstancing=true};
            deerFinish.SetColor("_BaseColor",Color.white);deerFinish.SetFloat("_Metallic",0);
            deerFinish.SetFloat("_Smoothness",.08f);
            // Original, inexpensive small texture of fine irregular short
            // fur flecks. Muted gray albedo modulates the anatomical material
            // colour; no external art, no repeated feather-scale ridges.
            const int n=64;
            deerFur=new Texture2D(n,n,TextureFormat.RGBA32,true,false){name="Original short directional deer fur",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4};
            var pixels=new Color32[n*n];
            uint Hash(int a,int b){unchecked{uint h=(uint)(a*374761393+b*668265263);h=(h^(h>>13))*1274126177;return h^(h>>16);}}
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                float t=(Hash(x,((y+1)%n)/4)%41)*.75f+(Hash(x,(y+n-1)%n/4)%31)*.35f+(Hash(x,y)%17);
                byte v=(byte)Mathf.Clamp(202+t,202,255);pixels[y*n+x]=new Color32(v,v,v,255);
            }
            deerFur.SetPixels32(pixels);deerFur.Apply(true,true);
        }
        void FreeWildlifeDetail()
        {
            foreach(var mesh in detailedDeerMeshes.Values)if(mesh.Mesh)Destroy(mesh.Mesh);
            detailedDeerMeshes.Clear();
            if(bearBodyMesh.Mesh)Destroy(bearBodyMesh.Mesh);
            if(bearHeadMesh.Mesh)Destroy(bearHeadMesh.Mesh);
            if(deerFinish)Destroy(deerFinish);
            if(deerFur)Destroy(deerFur);
        }
        static Transform DeerJoint(string name,Transform parent,Vector3 pos)
        {
            var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=pos;return t;
        }
        Transform DeerSection(ZooRig rig,DeerPart part,string name,Transform parent,Vector3 pos)
        {
            var asset=FittedDeerMesh(part);
            var t=DeerJoint(name,parent,pos);var filter=t.gameObject.AddComponent<MeshFilter>();filter.sharedMesh=asset.Mesh;
            var renderer=t.gameObject.AddComponent<MeshRenderer>();var mats=new Material[asset.Slots.Length];
            for(int i=0;i<mats.Length;i++)mats[i]=deerFinish;
            renderer.sharedMaterials=mats;rig.deerBindings.Add(new DeerBinding{renderer=renderer,asset=asset});return t;
        }
        void UpdateDeerCoat(ZooRig r,Infected e,CountySeason season)
        {
            var block=new MaterialPropertyBlock();
            foreach(var binding in r.deerBindings)
            {
                for(int i=0;i<binding.asset.Slots.Length;i++)
                {
                    var slot=binding.asset.Slots[i];block.Clear();
                    block.SetColor("_BaseColor",Tint(DeerAppearance.Tone(slot,e.id,e.wildDeer,e.zooHealthy,season)));
                    block.SetFloat("_Metallic",0);
                    block.SetFloat("_Smoothness",slot==DeerTone.Dark?.25f:slot==DeerTone.Antler?.19f:.07f);
                    block.SetTexture("_BaseMap",slot is DeerTone.Coat or DeerTone.Back or DeerTone.Pale or DeerTone.Ear?deerFur:Texture2D.whiteTexture);
                    binding.renderer.SetPropertyBlock(block,i);
                }
            }
            r.deerSeason=season;
        }
        // Fur uses the existing bounded original texture, never the metallic
        // vehicle paint material used by the previous primitive zoo rig.
        void ZooFinish(Renderer renderer,int color,bool fur,int slot=0)
        {
            PrepareDeerFinish();
            var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",Tint(color));
            block.SetFloat("_Metallic",0);block.SetFloat("_Smoothness",fur?.075f:.22f);
            block.SetTexture("_BaseMap",fur?deerFur:Texture2D.whiteTexture);
            renderer.SetPropertyBlock(block,slot);
        }
        void BearSection(DeerAppearance.FittedMesh asset,Transform parent,string name)
        {
            var t=DeerJoint(name,parent,Vector3.zero);t.gameObject.AddComponent<MeshFilter>().sharedMesh=asset.Mesh;
            var rr=t.gameObject.AddComponent<MeshRenderer>();var mats=new Material[asset.Slots.Length];
            for(int i=0;i<mats.Length;i++)mats[i]=deerFinish;
            rr.sharedMaterials=mats;
            for(int i=0;i<mats.Length;i++)ZooFinish(rr,asset.Slots[i] switch {DeerTone.Back=>0x423328,DeerTone.Pale=>0x7d6855,_=>0x544438},true,i);
        }
        ZooRig MakeDetailedBear()
        {
            PrepareDeerFinish();if(!bearBodyMesh.Mesh)bearBodyMesh=DeerAppearance.BuildBearBody();if(!bearHeadMesh.Mesh)bearHeadMesh=DeerAppearance.BuildBearHead();
            var r=new ZooRig{root=new GameObject("Woodland bear").transform,detailedBear=true};
            r.body=DeerJoint("Articulated bear trunk",r.root,Vector3.zero);
            BearSection(bearBodyMesh,r.body,"Continuous bear torso and shoulder");
            r.head=DeerJoint("Bear head joint",r.body,new Vector3(0,.745f,.585f));BearSection(bearHeadMesh,r.head,"Continuous bear skull and muzzle");
            Transform Shape(string name,Transform parent,Vector3 p,Vector3 scale,int tone,bool fur=true)
            {
                var obj=VisualMesh("Sphere");obj.name=name;var t=obj.transform;t.SetParent(parent,false);t.localPosition=p;t.localScale=scale;
                var renderer=obj.GetComponent<Renderer>();renderer.sharedMaterial=deerFinish;ZooFinish(renderer,tone,fur);return t;
            }
            foreach(int side in new[]{-1,1})
            {
                Shape("Rounded bear ear",r.head,new Vector3(side*.147f,.178f,-.018f),new Vector3(.139f,.146f,.091f),0x4f3c33);
                Shape("Ear inner",r.head,new Vector3(side*.151f,.184f,.016f),new Vector3(.085f,.09f,.031f),0x7f6857);
                Shape("Small dark bear eye",r.head,new Vector3(side*.151f,.075f,.148f),new Vector3(.036f,.037f,.036f),0x201b18,false);
            }
            Shape("Bear nasal pad",r.head,new Vector3(0,-.031f,.35f),new Vector3(.122f,.081f,.085f),0x292322,false);
            r.jaw=DeerJoint("Bear lower jaw",r.head,new Vector3(0,-.075f,.14f));
            Shape("Lower bear muzzle",r.jaw,new Vector3(0,-.035f,.115f),new Vector3(.17f,.107f,.242f),0x735c49);
            r.tail=DeerJoint("Short bear tail",r.body,new Vector3(0,.60f,-.75f));
            Shape("Short fur tail",r.tail,new Vector3(0,-.03f,-.045f),new Vector3(.12f,.135f,.15f),0x4b392d);
            for(int i=0;i<4;i++)
            {
                r.limb[i]=DeerJoint("Bear limb joint",r.body,DeerAppearance.BearHip(i));
                Shape("Sturdy upper bear limb",r.limb[i],new Vector3(0,-.135f,0),new Vector3(.255f,.365f,.32f),0x4e3d32);
                r.knee[i]=DeerJoint("Bear knee joint",r.limb[i],Vector3.down*DeerAppearance.BearUpper);
                Shape("Bear lower limb",r.knee[i],new Vector3(0,-.10f,0),new Vector3(.184f,.26f,.215f),0x59483a);
                r.hoof[i]=DeerJoint("Ground-fitted bear paw",r.knee[i],Vector3.down*DeerAppearance.BearLower);
                Shape("Broad bear paw",r.hoof[i],new Vector3(0,-.025f,.036f),new Vector3(.222f,.10f,.27f),0x3b2f26);
            }
            return r;
        }
        void PoseDetailedBear(ZooRig r,Infected e,float dt,float travel)
        {
            if(e.hp<=0)
            {
                // Settle on the true rendered surfaces, not a guessed large
                // downward offset. Recompute only while the bounded fall
                // is animating, then reuse the support value.
                if(r.deathPoseTime<1.2f)
                {
                    r.deathPoseTime+=dt;r.body.localPosition=Vector3.zero;
                    r.body.localRotation=Quaternion.RotateTowards(r.body.localRotation,Quaternion.Euler(0,0,79),dt*180);
                    for(int i=0;i<4;i++)
                    {
                        r.limb[i].localRotation=Quaternion.RotateTowards(r.limb[i].localRotation,Quaternion.Euler(i<2?46:-38,0,0),dt*180);
                        r.knee[i].localRotation=Quaternion.RotateTowards(r.knee[i].localRotation,Quaternion.Euler(58,0,0),dt*180);
                        r.hoof[i].localRotation=Quaternion.RotateTowards(r.hoof[i].localRotation,Quaternion.identity,dt*180);
                    }
                    r.jaw.localRotation=Quaternion.identity;
                    float low=float.PositiveInfinity;var local=r.root.worldToLocalMatrix;
                    foreach(var filter in r.body.GetComponentsInChildren<MeshFilter>())
                    {
                        if(!filter.sharedMesh)continue;
                        var matrix=local*filter.transform.localToWorldMatrix;
                        if(filter.sharedMesh.isReadable)
                            foreach(var v in filter.sharedMesh.vertices)low=Mathf.Min(low,matrix.MultiplyPoint3x4(v).y);
                        else
                        {
                            // A Unity built-in primitive may not expose CPU
                            // vertices on a player build; use its real local
                            // bounds conservatively rather than accessing an
                            // unreadable mesh or dropping the corpse.
                            var bb=filter.sharedMesh.bounds;
                            for(int x=0;x<2;x++)for(int y=0;y<2;y++)for(int z=0;z<2;z++)
                                low=Mathf.Min(low,matrix.MultiplyPoint3x4(new Vector3(x==0?bb.min.x:bb.max.x,y==0?bb.min.y:bb.max.y,z==0?bb.min.z:bb.max.z)).y);
                        }
                    }
                    r.carcassSupport=float.IsInfinity(low)?0:-low;
                }
                r.body.localPosition=Vector3.up*r.carcassSupport;return;
            }
            r.deathPoseTime=0;
            r.body.localRotation=Quaternion.identity;
            float moving=travel>.001f?Mathf.Clamp01(travel/Mathf.Max(.001f,dt)/.65f):0;
            r.motion=Mathf.MoveTowards(r.motion,moving,dt*4);
            r.phase=Mathf.Repeat(r.phase+travel/DeerAppearance.BearCycle,1);
            float bob=r.motion*(-.026f+.013f*Mathf.Sin(r.phase*Mathf.PI*4));
            for(int i=0;i<4;i++)
            {
                var hip=DeerAppearance.BearHip(i);var step=DeerAppearance.BearFootTravel(i,r.phase,r.motion);
                float z=hip.z+step.x;var world=r.root.TransformPoint(new Vector3(hip.x,0,z));
                float dy=Mathf.Clamp(Footing(world.x,world.z).y-r.root.position.y,-.10f,.10f);
                r.deerAnkleY[i]=DeerAppearance.BearPawHeight+step.y+dy;r.deerAnkleZ[i]=z;
                bob=Mathf.Min(bob,DeerAppearance.BearMaximumBob(i,r.deerAnkleY[i],z));
            }
            r.body.localPosition=Vector3.up*bob;
            for(int i=0;i<4;i++)
            {
                var fit=DeerAppearance.SolveBearLeg(i,r.deerAnkleY[i]-bob,r.deerAnkleZ[i]);
                r.limb[i].localRotation=fit.Upper;r.knee[i].localRotation=fit.Lower;r.hoof[i].localRotation=fit.Hoof;
            }
            r.head.localRotation=Quaternion.Euler(e.wind>0?-7:Mathf.Sin(clock*.8f)*4,Mathf.Sin(clock*.57f)*6,0);
            r.jaw.localRotation=Quaternion.Euler(e.wind>0?21:0,0,0);
        }
        ZooRig MakeWildDeerRig(Infected e)
        {
            PrepareDeerFinish();
            var r=new ZooRig{root=new GameObject("Woodland deer").transform,detailedDeer=true};
            float height=DeerAppearance.BuildScale(e.id,e.wildDeer,e.zooHealthy),width=DeerAppearance.BuildWidth(e.id,e.wildDeer,e.zooHealthy);
            r.root.localScale=new Vector3(height*width,height,height);
            r.body=DeerJoint("Deer articulated body",r.root,Vector3.zero);
            DeerSection(r,DeerPart.Torso,"Continuous shaped deer ribcage and haunch",r.body,Vector3.zero);
            r.neck=DeerJoint("Wild deer articulated neck",r.body,DeerAppearance.NeckPivot);
            DeerSection(r,DeerPart.Neck,"Tapered deer neck",r.neck,Vector3.zero);
            r.head=DeerJoint("Deer head and ears",r.neck,DeerAppearance.HeadPivot);
            DeerSection(r,DeerPart.Head,"Long deer face, nasal pad and eyes",r.head,Vector3.zero);
            r.jaw=DeerJoint("Muzzle",r.head,new Vector3(0,-.037f,.108f));
            DeerSection(r,DeerPart.Jaw,"Articulated lower mandible",r.jaw,Vector3.zero);
            for(int i=0;i<2;i++)
            {
                int side=i==0?-1:1;
                r.ears[i]=DeerJoint("Independent deer ear",r.head,new Vector3(side*.091f,.103f,-.035f));
                r.ears[i].localRotation=Quaternion.Euler(-9,0,side*-48);
                DeerSection(r,DeerPart.Ear,"Tapered leaf-shaped pinna",r.ears[i],Vector3.zero);
            }
            if(DeerAppearance.Buck(e.id,e.wildDeer,e.zooHealthy))
                DeerSection(r,DeerPart.Antlers,"Branched tapered antlers",r.head,Vector3.zero);
            r.tail=DeerJoint("Short deer tail",r.body,DeerAppearance.TailPivot);
            DeerSection(r,DeerPart.Tail,"Tapered tail and pale underside",r.tail,Vector3.zero);
            for(int i=0;i<4;i++)
            {
                bool front=i<2;float upper=front?DeerAppearance.FrontUpper:DeerAppearance.RearUpper;
                float lower=front?DeerAppearance.FrontLower:DeerAppearance.RearLower;
                r.limb[i]=DeerJoint(front?"Deer foreleg":"Deer hindquarter",r.body,DeerAppearance.Hip(i));
                DeerSection(r,front?DeerPart.FrontUpper:DeerPart.RearUpper,"Anatomical tapered upper leg",r.limb[i],Vector3.zero);
                r.knee[i]=DeerJoint(front?"Deer carpal joint":"Deer hock joint",r.limb[i],Vector3.down*upper);
                DeerSection(r,front?DeerPart.FrontLower:DeerPart.RearLower,"Slender cannon bone and fetlock",r.knee[i],Vector3.zero);
                r.hoof[i]=DeerJoint("Ground-fitted hoof pivot",r.knee[i],Vector3.down*lower);
                DeerSection(r,DeerPart.Hoof,"Actual paired cloven toes",r.hoof[i],Vector3.zero);
            }
            UpdateDeerCoat(r,e,game.CalendarDate.Season);return r;
        }
        void PoseDetailedDeer(ZooRig r,Infected e,float dt,float travel)
        {
            var season=game.CalendarDate.Season;
            if(r.deerSeason!=season)UpdateDeerCoat(r,e,season);
            bool initial=!r.deerPoseInitialized;r.deerPoseInitialized=true;
            if(e.hp<=0)
            {
                // A collapsed animal is lowered to its actual transformed
                // mesh support, not an arbitrary offset or a floating sphere.
                r.deathPoseTime+=dt;
                if(r.deathPoseTime<=1.8f)
                {
                    r.body.localPosition=Vector3.zero;
                    // Loaded/streamed-in carcasses are already lying down;
                    // only a newly dead visible animal animates its collapse.
                    void Fallen(Transform t,Quaternion target,float speed)
                        =>t.localRotation=initial?target:Quaternion.RotateTowards(t.localRotation,target,dt*speed);
                    Fallen(r.body,Quaternion.Euler(0,0,e.id%2==0?88:-88),200);
                    Fallen(r.neck,Quaternion.Euler(27,0,0),170);
                    Fallen(r.head,Quaternion.Euler(-8,0,0),120);
                    Fallen(r.jaw,Quaternion.Euler(7,0,0),90);
                    r.tail.localRotation=Quaternion.identity;
                    for(int i=0;i<4;i++)
                    {
                        Fallen(r.limb[i],Quaternion.Euler(i<2?38:-42,0,0),240);
                        Fallen(r.knee[i],Quaternion.Euler(i<2?61:79,0,0),240);
                        Fallen(r.hoof[i],Quaternion.Euler(-12,0,0),180);
                    }
                    float low=float.PositiveInfinity;var local=r.root.worldToLocalMatrix;
                    foreach(var binding in r.deerBindings)
                    {
                        Matrix4x4 matrix=local*binding.renderer.transform.localToWorldMatrix;
                        foreach(var v in binding.asset.Vertices)low=Mathf.Min(low,matrix.MultiplyPoint3x4(v).y);
                    }
                    r.carcassSupport=float.IsInfinity(low)?0:-low;if(initial)r.deathPoseTime=2;
                }
                r.body.localPosition=Vector3.up*r.carcassSupport;
                return;
            }
            r.deathPoseTime=0;
            bool flee=e.wildDeer?e.wildFear>0:travel/Mathf.Max(.001f,dt)>1.8f;
            float moving=travel>.001f?Mathf.Clamp01(travel/Mathf.Max(.001f,dt)/(flee?2.2f:.45f)):0;
            r.motion=Mathf.MoveTowards(r.motion,moving,dt*(moving>r.motion?5.0f:4.0f));
            r.phase=Mathf.Repeat(r.phase+travel/(DeerAppearance.CycleLength(flee)*r.root.localScale.z),1);
            float bob=r.motion*(-(flee?.058f:.032f)+(flee?.028f:.015f)*Mathf.Sin(r.phase*Mathf.PI*4));
            r.body.localRotation=Quaternion.RotateTowards(r.body.localRotation,Quaternion.identity,dt*240);
            for(int i=0;i<4;i++)
            {
                Vector3 hip=DeerAppearance.Hip(i);Vector2 step=DeerAppearance.FootTravel(i,r.phase,flee,r.motion);
                // Terrain is sampled where the individual hoof actually
                // lands. Root scale and torso bob are accounted for separately.
                float ankleZ=hip.z+step.x;
                Vector3 world=r.root.TransformPoint(new Vector3(hip.x,0,ankleZ));
                float dy=Mathf.Clamp((Footing(world.x,world.z).y-r.root.position.y)/r.root.localScale.y,-.14f,.14f);
                r.deerAnkleY[i]=DeerAppearance.HoofHeight+step.y+dy;r.deerAnkleZ[i]=ankleZ;
                // Lower the visual torso when a low/outstretched hoof would
                // otherwise exceed the real combined leg length.
                bob=Mathf.Min(bob,DeerAppearance.MaximumBodyBob(i,r.deerAnkleY[i],ankleZ));
            }
            r.body.localPosition=Vector3.up*bob;
            for(int i=0;i<4;i++)
            {
                var pose=DeerAppearance.SolveLeg(i,r.deerAnkleY[i]-bob,r.deerAnkleZ[i]);
                r.limb[i].localRotation=pose.Upper;r.knee[i].localRotation=pose.Lower;r.hoof[i].localRotation=pose.Hoof;
            }
            bool graze=e.wildDeer&&e.wildFear<=0&&r.motion<.06f&&e.wildPause>1;
            float neckPitch=graze?119:flee?-13:0;
            r.neck.localRotation=Quaternion.RotateTowards(r.neck.localRotation,Quaternion.Euler(neckPitch,0,0),dt*110);
            r.head.localRotation=Quaternion.RotateTowards(r.head.localRotation,Quaternion.Euler(graze?-48:flee?8:0,
                r.motion<.12f?Mathf.Sin(clock*.72f+e.id)*13:0,0),dt*115);
            r.jaw.localRotation=Quaternion.Euler(e.wind>0?24:graze?3+Mathf.Sin(clock*9)*2:0,0,0);
            for(int i=0;i<2;i++)
            {
                int sign=i==0?-1:1;
                r.ears[i].localRotation=Quaternion.RotateTowards(r.ears[i].localRotation,
                    Quaternion.Euler(flee?-15:-6,sign*(flee?21:11+Mathf.Sin(clock*.83f+i*2+e.id)*8),sign*(flee?-25:-48)),dt*185);
            }
            r.tail.localRotation=Quaternion.Euler(flee?63:4+Mathf.Sin(clock*1.9f+e.id)*6,Mathf.Sin(clock*2.4f+e.id)*7,0);
        }
    }
}
