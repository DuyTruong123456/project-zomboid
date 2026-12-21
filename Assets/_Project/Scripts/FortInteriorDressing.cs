using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    // Render-only personal traces attached to the real furniture. Existing
    // textured models, no gameplay fitting, loot, physics or material copies.
    public static class FortInteriorDressing
    {
        public const string RootName="Fort Ashfall / abandoned personal effects";
        public readonly struct Detail
        {
            public readonly string model,name;
            public readonly Vector3 size;
            public readonly float x,z,yaw;
            public readonly int color;
            public Detail(string model,string name,float x,float z,Vector3 size,int color,float yaw=0)
            {this.model=model;this.name=name;this.x=x;this.z=z;this.size=size;this.color=color;this.yaw=yaw;}
        }
        static Detail D(string model,string name,float x,float z,float w,float h,float d,int color,float yaw=0)=>
            new Detail(model,name,x,z,new Vector3(w,h,d),color,yaw);
        public static Detail[] Plan(Fitting o)
        {
            if(o?.house==null||o.house.id is not (Parcel.MilitaryBarracks or Parcel.MilitaryAidStore))return Array.Empty<Detail>();
            if(o.kind==Fixture.Bed)
            {
                int index=0;
                foreach(var other in o.house.items)if(other.kind==Fixture.Bed){if(other==o)break;index++;}
                if(o.house.id==Parcel.MilitaryAidStore)return index==0?
                    new[]{D("Linen","Discarded folded aid linen",-.045f,0,.33f,.075f,.23f,0xc7c0a8)}:
                    new[]{D("throw_pillows_01","Flattened clean-up cushion",.035f,0,.35f,.115f,.26f,0x9aa89a),
                          D("Bandage","Empty dressing wrapper",-.095f,0,.13f,.047f,.11f,0xbda991)};
                return (index%6) switch {
                    0=>new[]{D("throw_pillows_01","Slumped olive cushion",0,-.015f,.38f,.16f,.28f,0xa4a989)},
                    1=>new[]{D("Linen","Folded gray blanket",-.025f,0,.34f,.10f,.26f,0x939e99)},
                    2=>new[]{D("vintage_suitcase","Abandoned brown overnight case",0,0,.35f,.20f,.15f,0xbba184,180)},
                    3=>new[]{D("Linen","Folded khaki blanket",-.065f,0,.21f,.095f,.24f,0xb2a085),
                             D("Journal","Closed personal diary",.085f,0,.16f,.035f,.18f,0xbfa993,180)},
                    4=>new[]{D("throw_pillows_01","Creased charcoal cushion",0,.01f,.40f,.14f,.26f,0x858d88,180)},
                    _=>new[]{D("Rucksack","Unclaimed canvas pack",-.02f,0,.31f,.20f,.23f,0x909c82)}
                };
            }
            if(o.kind==Fixture.Desk&&o.house.id==Parcel.MilitaryAidStore)
                return new[]{D("medical_box","Empty aid sorting case",-.18f,-.02f,.28f,.065f,.20f,0xb6a89b),
                    D("Linen","Old folded cleaning cloth",.23f,.03f,.20f,.048f,.17f,0xc3c6ad)};
            if(o.kind==Fixture.Desk&&o.house.id==Parcel.MilitaryBarracks)
                return new[]{D("Journal","Unclaimed closed notebook",-.15f,-.04f,.2f,.04f,.22f,0xc3b39e),
                    D("Linen","Forgotten folded cloth",.2f,.02f,.19f,.065f,.17f,0x929a86)};
            return Array.Empty<Detail>();
        }
        // Local renderer-space bounds rather than a world AABB, even for
        // rotated fixtures and models with an off-center imported pivot.
        public static bool RelativeBounds(Transform frame,Transform t,out Bounds bounds)
        {
            bounds=default;bool found=false;
            foreach(var renderer in t.GetComponentsInChildren<Renderer>(true))
            {
                if(!(renderer is MeshRenderer))continue;
                var b=renderer.localBounds;
                for(int i=0;i<8;i++)
                {
                    var p=frame.InverseTransformPoint(renderer.transform.TransformPoint(new Vector3(
                        (i&1)==0?b.min.x:b.max.x,(i&2)==0?b.min.y:b.max.y,(i&4)==0?b.min.z:b.max.z)));
                    if(!found){bounds=new Bounds(p,Vector3.zero);found=true;}
                    else bounds.Encapsulate(p);
                }
            }
            return found;
        }
        public static float SupportHeight(Fitting o,Bounds furniture)
        {
            // FBX sampled actual central mattress triangles at x ±0.23 m,
            // z ±0.14 m: approximately 0.505–0.531 m above the bottom.
            // The upper 1.127 m silhouette is a decorative metal bed frame,
            // NOT the mattress. This ratio stays valid at any model scale.
            // Desk is the existing Chest mesh; its real top is flat.
            return furniture.min.y+furniture.size.y*(o.kind==Fixture.Bed?.458f:1f);
        }
        public static Transform Attach(Fitting o,Transform furniture,Func<string,Transform> create)
        {
            var specs=Plan(o);
            if(specs.Length==0||!furniture||!RelativeBounds(furniture,furniture,out var face))return null;
            var root=new GameObject(RootName).transform;root.SetParent(furniture,false);
            foreach(var spec in specs)
            {
                var item=create(spec.model);if(!item)continue;
                item.name=spec.name;item.SetParent(root,false);item.localPosition=Vector3.zero;
                item.localRotation=Quaternion.Euler(0,spec.yaw,0);item.localScale=Vector3.one;
                if(!RelativeBounds(root,item,out var original)||original.size.x<.0001f||original.size.y<.0001f||original.size.z<.0001f)
                {Dispose(item);continue;}
                item.localScale=new Vector3(spec.size.x/original.size.x,spec.size.y/original.size.y,spec.size.z/original.size.z);
                if(!RelativeBounds(root,item,out var fitted)){Dispose(item);continue;}
                var at=new Vector3(face.center.x+face.size.x*spec.x,SupportHeight(o,face),face.center.z+face.size.z*spec.z);
                item.localPosition+=at-new Vector3(fitted.center.x,fitted.min.y,fitted.center.z);
                // Never add live colliders. Disable imported ones before
                // exposing this render-only detail to the active scene.
                foreach(var c in item.GetComponentsInChildren<Collider>(true)){c.enabled=false;if(Application.isPlaying)UnityEngine.Object.Destroy(c);else UnityEngine.Object.DestroyImmediate(c);}
                foreach(var r in item.GetComponentsInChildren<MeshRenderer>(true))
                {
                    r.shadowCastingMode=ShadowCastingMode.Off;
                    var mats=r.sharedMaterials;var block=new MaterialPropertyBlock();
                    Color tint=new Color32((byte)(spec.color>>16),(byte)(spec.color>>8),(byte)spec.color,255);
                    for(int i=0;i<mats.Length;i++)if(mats[i]&&mats[i].HasProperty("_BaseColor"))
                    {r.GetPropertyBlock(block,i);block.SetColor("_BaseColor",mats[i].GetColor("_BaseColor")*tint);block.SetFloat("_Smoothness",.12f);r.SetPropertyBlock(block,i);block.Clear();}
                }
            }
            if(root.childCount==0){Dispose(root);return null;}
            return root;
        }
        public static void Dispose(Transform root)
        {
            if(!root)return;
            root.gameObject.SetActive(false);root.SetParent(null,false);
            if(Application.isPlaying)UnityEngine.Object.Destroy(root.gameObject);
            else UnityEngine.Object.DestroyImmediate(root.gameObject);
        }
    }
    public sealed partial class GameBootstrapper
    {
        void DressFortInteriors(Chunk c)
        {
            if(!c.detailed||c.parcel.id is not (Parcel.MilitaryBarracks or Parcel.MilitaryAidStore))return;
            foreach(var p in c.props)
                p.fortDressing=FortInteriorDressing.Attach(p.o,p.model,name=>art.HasModel(name)?art.Place(name,Vector3.zero):null);
        }
        void ReleaseFortInterior(Prop p)
        {
            FortInteriorDressing.Dispose(p.fortDressing);p.fortDressing=null;
        }
    }
}
