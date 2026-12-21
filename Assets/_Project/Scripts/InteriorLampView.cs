using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class InteriorLampRig
        {
            public Fitting panel,generator;public LampShade[] shades;
            public bool lit;public int condition=-1;
        }
        sealed class LampShade
        {
            public Renderer renderer;public int index;
            public Color dry;public MaterialPropertyBlock baseline=new(),lit=new();
        }
        void CacheInteriorLamp(Prop p)
        {
            if(!InteriorLampAppearance.Supported(p.o)||!p.bulb)return;
            var slots=new List<LampShade>(2);
            // Lamp.fbx has Enamel (shade) and Brass (base). Don't replace the
            // shared textured material or change other fixtures with Enamel.
            foreach(var r in p.model.GetComponentsInChildren<Renderer>())
            {
                var mats=r.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    var m=mats[i];if(!m||m.name!="Enamel")continue;
                    var slot=new LampShade{renderer=r,index=i,dry=m.GetColor("_BaseColor")};
                    r.GetPropertyBlock(slot.baseline,i);r.GetPropertyBlock(slot.lit,i);
                    if(!slot.baseline.isEmpty)slot.dry=slot.baseline.GetColor("_BaseColor");
                    slots.Add(slot);
                }
            }
            p.interiorLamp=new InteriorLampRig{panel=p.o.house.Find(Fixture.Panel),generator=p.o.house.Find(Fixture.Generator),shades=slots.ToArray()};
        }
        void UpdateInteriorLamp(Prop p,Vector3 pos,Quaternion q)
        {
            var rig=p.interiorLamp;var s=p.o.state;
            // Match actual Parcel.Power rule without its per-frame Find calls.
            bool powered=p.o.house.MainsAvailable&&rig.panel?.state.on==true||rig.generator?.state.on==true&&rig.generator.state.fuel>0;
            bool live=InteriorLampAppearance.Live(powered,s.on,s.broken,s.removed);
            p.bulb.enabled=live;
            p.bulb.transform.position=pos+Vector3.up*1.62f+q*Vector3.forward*.31f;
            p.bulb.range=game.Night?8.5f:6;
            bool warm=InteriorLampAppearance.WarmShade(p.o.id);
            float strength=InteriorLampAppearance.Strength(p.o.id,s.condition,live,clock,prefs.flash,economy||prefs.quietCamera);
            p.bulb.intensity=(game.Night?7.2f:4)*strength;
            p.bulb.color=Tint(InteriorLampAppearance.Damaged(s.condition)?0xffb575:warm?0xffbd79:0xffd3a2);
            int damaged=InteriorLampAppearance.Damaged(s.condition)?1:0;
            if(rig.lit==live&&rig.condition==damaged)return;
            rig.lit=live;rig.condition=damaged;
            foreach(var slot in rig.shades)
            {
                if(!live){slot.renderer.SetPropertyBlock(slot.baseline.isEmpty?null:slot.baseline,slot.index);continue;}
                Color target=Tint(damaged!=0?0xc9ad79:warm?0xffd092:0xffe2b5);
                slot.lit.SetColor("_BaseColor",Color.Lerp(slot.dry,target,.55f));
                slot.renderer.SetPropertyBlock(slot.lit,slot.index);
            }
        }
        void HideInteriorLamp(Prop p)
        {
            var rig=p.interiorLamp;if(rig==null||!rig.lit)return;
            foreach(var slot in rig.shades)slot.renderer.SetPropertyBlock(slot.baseline.isEmpty?null:slot.baseline,slot.index);
            rig.lit=false;rig.condition=-1;
        }
        void ReleaseInteriorLamp(Prop p)
        {
            HideInteriorLamp(p);p.interiorLamp=null;
        }
    }
}
