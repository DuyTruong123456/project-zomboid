using UnityEngine;
namespace Greywood
{
    sealed partial class ResidentView
    {
        float blinkSeconds;
        float smokeBlinkOverride=-1;
        // Only the actual isolated native visual fixture can hold a real
        // source eyelid weight through an end-of-frame camera capture.
        internal void HoldSmokeBlink(float? weight)
        {
            if(!System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-healthyBlinkSmoke"))return;
            smokeBlinkOverride=weight.HasValue?Mathf.Clamp01(weight.Value):-1;
            SetHealthyBlinkWeight(weight??0);
        }
        public float HealthyBlinkWeight {get;private set;}
        bool blinkDirty=true;
        public bool HealthyBlinkReady=>TryBlinkTargets(out _,out _,out _,out _);
        bool HasFaceBlinkAssets=>faceMeshes!=null&&faceMeshes.Length==3&&faceMeshes[0].blink>=0&&faceMeshes[1].blink>=0;
        bool TryBlinkTargets(out SkinnedMeshRenderer eyelids,out int lidIndex,out SkinnedMeshRenderer brows,out int browIndex)
        {
            eyelids=brows=null;lidIndex=browIndex=-1;
            if(kind!=0||!HasFaceBlinkAssets)return false;
            var skin=faceMeshes[0];var hair=faceMeshes[1];
            if(skin.target.sharedMesh==skin.variant){eyelids=skin.target;lidIndex=skin.blink;}
            else if(physiqueMeshes!=null)
                foreach(var p in physiqueMeshes)
                    if(p.body&&p.target.sharedMesh==p.variant&&p.blink>=0){eyelids=p.target;lidIndex=p.blink;break;}
            if(hair.target.sharedMesh==hair.variant){brows=hair.target;browIndex=hair.blink;}
            return eyelids&&brows&&lidIndex>=0&&browIndex>=0;
        }
        // Also useful for exact open/closed native visual test without faking
        // geometry or advancing actual health/game state. Both parts update
        // together; the genuine source eyeballs have zero blink displacement.
        void SetHealthyBlinkWeight(float weight)
        {
            weight=Mathf.Clamp01(weight);
            if(!blinkDirty&&Mathf.Abs(weight-HealthyBlinkWeight)<.001f)return;
            if(!TryBlinkTargets(out var lids,out int li,out var brows,out int bi))return;
            lids.SetBlendShapeWeight(li,weight*100);
            brows.SetBlendShapeWeight(bi,weight*100);
            HealthyBlinkWeight=weight;blinkDirty=false;
        }
        void ResetHealthyBlink()
        {
            blinkSeconds=0;blinkDirty=true;smokeBlinkOverride=-1;
            SetHealthyBlinkWeight(0);
        }
        void TickHealthyBlink(float dt,bool dead)
        {
            if(faceMeshes==null)return;
            if(smokeBlinkOverride>=0){SetHealthyBlinkWeight(smokeBlinkOverride);return;}
            float step=Mathf.Clamp(dt,0,.25f);
            blinkSeconds+=step;
            // Newly selected origins restart the visual timing; named actors
            // use distinct stable view IDs. No NPC simulation time changed.
            int seed=Identity*31+(appliedOrigin<0?0:appliedOrigin+1);
            float next=dead?Mathf.MoveTowards(HealthyBlinkWeight,1,step*10):HealthyBlinkTiming.Sample(seed,blinkSeconds);
            SetHealthyBlinkWeight(next);
        }
    }
}
