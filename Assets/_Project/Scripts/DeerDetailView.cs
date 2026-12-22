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
