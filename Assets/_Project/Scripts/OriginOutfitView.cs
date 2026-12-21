using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    sealed partial class ResidentView
    {
        SkinnedMeshRenderer[] originGarments;
        bool outfitInitialized;
        public OriginUpperGarment ActiveUpperGarment {get;private set;}
        public int VisibleUpperGarments
        {
            get
            {
                if(originGarments==null)return 0;
                int count=0;foreach(var r in originGarments)if(r&&r.gameObject.activeSelf)count++;return count;
            }
        }
        void CacheOriginOutfit(Dictionary<string,Transform> bones)
        {
            if(originWear==null)return;
            originGarments=new SkinnedMeshRenderer[3];
            for(int i=0;i<originGarments.Length;i++)
            {
                string name=OriginOutfitAppearance.MeshName((OriginUpperGarment)i);
                if(bones.TryGetValue(name,out var node))originGarments[i]=node.GetComponent<SkinnedMeshRenderer>();
            }
            // Original authored shirt and hoodie were already fitted with
            // same-body geometry. Missing alternative fails to existing jacket.
            if(!originGarments[0]){originGarments=null;return;}
            SwitchOriginOutfit(SurvivorOrigin.Morgan,false);
        }
        void SwitchOriginOutfit(SurvivorOrigin origin,bool coatEquipped,bool wardrobePreview=false)
        {
            if(originGarments==null)return;
            var next=OriginOutfitAppearance.Resolve(origin,coatEquipped,wardrobePreview);
            if(!originGarments[(int)next]||!originGarments[(int)next].sharedMesh)next=OriginUpperGarment.Jacket;
            if(outfitInitialized&&next==ActiveUpperGarment)return;
            outfitInitialized=true;ActiveUpperGarment=next;
            for(int i=0;i<originGarments.Length;i++)if(originGarments[i])
                originGarments[i].gameObject.SetActive(i==(int)next);
            FitOriginWear(ActivePhysique);
        }
        void UpdateOriginOutfit(bool coatEquipped,bool wardrobePreview)
        {
            if(originGarments==null)return;
            SwitchOriginOutfit(appliedOrigin>=0?(SurvivorOrigin)appliedOrigin:SurvivorOrigin.Morgan,coatEquipped,wardrobePreview);
        }
    }
}
