using System;
using UnityEngine;

namespace Greywood
{
    sealed partial class ResidentView
    {
        // Render-only inert pose context; never inserted in the population,
        // resident list, save data or simulation. Avoid inheriting player gear.
        static readonly Resident authoredBodyPose=new Resident{id=0,hp=0};
        public bool AftermathGrounded=>root&&root.gameObject.activeInHierarchy&&(fall>=.99f||fallen&&age>=1.4f);
        public bool AppliedFeedingPose{get;private set;}
        public Vector3 AftermathTorso=>spine.position;
        public void ApplyAftermathDetail(GoreDetail detail)
        {
            // Keep injury silhouette and collision/actual ragdoll state intact.
            // Detached surfaces and red wound tint are purely presentational.
            if(wound)wound.SetColor("_BaseColor",detail==GoreDetail.Off?new Color(.23f,.23f,.21f):
                detail==GoreDetail.Limited?new Color(.12f,.045f,.028f):new Color(.125f,.012f,.008f));
            foreach(var part in pieces)
                if(part&&part.name=="Detached section")part.SetActive(detail==GoreDetail.Full&&root.gameObject.activeInHierarchy);
        }
        public void PoseAuthoredBody(AftermathBody scene,Vector3 floor,Expedition world)
        {
            // This is already-deceased finite scenery, not a fresh defeat:
            // directly sample a grounded pose; no fall/reaction/sound replay.
            forward=Quaternion.Euler(0,scene.yaw,0)*Vector3.forward;fallDirection=forward;fall=1;
            moving=running=duck=flinch=0;
            Tick(floor,0,false,true,0,0,false,false,forward,0,world,npc:authoredBodyPose);
        }
        public void ColorAuthoredBody(int identity)
        {
            int value=AftermathAppearance.Cloth(identity);
            var tint=new Color32((byte)(value>>16),(byte)(value>>8),(byte)value,255);
            var block=new MaterialPropertyBlock();
            foreach(var renderer in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    if(!materials[i]||!PlayerFabricAppearance.Fabric(materials[i].name))continue;
                    renderer.GetPropertyBlock(block,i);
                    block.SetColor("_BaseColor",tint);block.SetFloat("_Smoothness",.09f);
                    renderer.SetPropertyBlock(block,i);block.Clear();
                }
            }
        }
    }
    public sealed partial class GameBootstrapper
    {
        sealed class AuthoredCorpseRig
        {
            public ResidentView actor;
            public int identity;
        }
        readonly AuthoredCorpseRig[] corpseRigs=new AuthoredCorpseRig[Expedition.MaxAftermathBodies];
        readonly Transform[] corpseMarks=new Transform[20];
        readonly Transform[] corpseDamage=new Transform[8];
        Expedition lastAftermathRun;
        GoreDetail CurrentGore=>AftermathAppearance.Detail(prefs.gore,prefs.quietCamera);
        int activeCorpseMarks,activeCorpseDamage;
        int VisibleAuthoredCorpses
        {
            get
            {
                int count=0;foreach(var c in corpseRigs)if(c?.actor!=null&&c.actor.AftermathGrounded)count++;
                return count;
            }
        }
        void DrawAftermath()
        {
            if(lastAftermathRun!=game)
            {
                foreach(var r in corpseRigs)r?.actor?.Release();
                Array.Clear(corpseRigs,0,corpseRigs.Length);lastAftermathRun=game;
            }
            activeCorpseMarks=activeCorpseDamage=0;
            var detail=CurrentGore;
            bool scene=inRun&&!game.WalkingStairs;
            // Small finite pool; each mark is a shared irregular mesh on the
            // actual surface beneath a currently visible grounded corpse.
            void Mark(ResidentView actor,int seed)
            {
                if(!scene||actor==null||!actor.AftermathGrounded||!AftermathAppearance.GroundStain(detail)||
                   activeCorpseMarks>=corpseMarks.Length)return;
                var p=actor.AftermathTorso;
                if(game.Range(p.x,p.z)>18||!game.VisibleAt(p.x,p.z)||game.obstacles.Exists(b=>b.Overlaps(p.x,p.z))||
                   game.level==0&&game.PondWet(p.x,p.z))return;
                float at=Footing(p.x,p.z).y;
                if(p.y<at-.06f||p.y>at+.57f)return;
                int slot=activeCorpseMarks++;
                var t=corpseMarks[slot];
                if(!t)t=corpseMarks[slot]=CombatRenderObject("Persistent corpse floor stain",CombatBlot(),Enamel(0x54352c));
                t.position=new Vector3(p.x,at+.017f,p.z);
                t.rotation=Quaternion.Euler(0,seed%360,0);
                float size=(detail==GoreDetail.Full?.91f:.51f)+Mathf.Abs(seed%9)*.025f;
                t.localScale=new Vector3(size,1,size*.85f);t.gameObject.SetActive(true);
                // Full mode adds a restrained, stylized dark damaged garment
                // patch only on the actual grounded corpse; no detached
                // decorative body parts, no injury invented on living actors.
                if(!AftermathAppearance.ExtraDamage(detail)||activeCorpseDamage>=corpseDamage.Length)return;
                int idx=activeCorpseDamage++;
                var patch=corpseDamage[idx];
                if(!patch)patch=corpseDamage[idx]=CombatRenderObject("Weathered corpse garment damage",CombatBlot(),Enamel(0x643024));
                patch.position=p+Vector3.up*.105f;
                patch.rotation=Quaternion.Euler(0,seed*13%360,0);
                patch.localScale=new Vector3(.22f,1,.33f);patch.gameObject.SetActive(true);
            }
            for(int i=0;i<corpseRigs.Length;i++)
            {
                var b=i<game.aftermathBodies.Count?game.aftermathBodies[i]:null;
                var r=corpseRigs[i];
                bool visible=scene&&game.level==0&&b!=null&&game.Range(b.x,b.z)<16&&game.VisibleAt(b.x,b.z)&&
                    !game.obstacles.Exists(o=>o.Overlaps(b.x,b.z))&&!game.PondWet(b.x,b.z);
                if(!visible){r?.actor?.Hide();continue;}
                if(r==null||r.identity!=b.id)
                {
                    r?.actor?.Release();
                    r=corpseRigs[i]=new AuthoredCorpseRig{identity=b.id,actor=new ResidentView(art,0,b.id)};
                    r.actor.ColorAuthoredBody(b.id);
                }
                r.actor.PoseAuthoredBody(b,Footing(b.x,b.z),game);
                Mark(r.actor,b.id);
            }
            if(scene)
            {
                // Existing dead actors stay their own actual bodies. Population
                // renewal, living actors and mission state are never decor.
                for(int i=0;i<game.enemies.Count&&i<walkers.Count;i++)
                {
                    var e=game.enemies[i];if(!game.IsOrdinaryBody(e)||e.level!=game.level)continue;
                    Mark(walkers[i],e.id);
                }
                for(int i=0;i<game.camp.people.Count&&i<neighbors.Length;i++)
                {
                    var p=game.camp.people[i];if(p.hp<=0&&p.level==game.level&&!p.stair.Active&& !p.ride.Seated)Mark(neighbors[i],p.id);
                }
            }
            for(int i=activeCorpseMarks;i<corpseMarks.Length;i++)if(corpseMarks[i])corpseMarks[i].gameObject.SetActive(false);
            for(int i=activeCorpseDamage;i<corpseDamage.Length;i++)if(corpseDamage[i])corpseDamage[i].gameObject.SetActive(false);
        }
        void FreeAftermath()
        {
            foreach(var r in corpseRigs)r?.actor?.Release();
            foreach(var t in corpseMarks)if(t)Destroy(t.gameObject);
            foreach(var t in corpseDamage)if(t)Destroy(t.gameObject);
        }
    }
}
