using System;
using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class OriginOutfitAppearanceTests
{
    [Test] public void RealEquipmentTogglesVisibleRoleOutfitWithoutChangingGameState()
    {
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            var g=new Expedition{scares=false};Assert.True(g.ChooseOrigin(origin));
            var original=OriginOutfitAppearance.Base(origin);
            Assert.AreEqual(origin is SurvivorOrigin.ClinicAide or SurvivorOrigin.Projectionist?OriginUpperGarment.Shirt:
                origin==SurvivorOrigin.ForestSurveyor?OriginUpperGarment.Hoodie:OriginUpperGarment.Jacket,original);
            g.bag=new Pack{limit=90};Assert.True(g.bag.Add(Item.Coat));
            int slot=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Coat);
            g.Equip(slot);Assert.AreEqual((int)Item.Coat+1,g.gear[1]);
            Assert.AreEqual(OriginUpperGarment.Jacket,OriginOutfitAppearance.Resolve(origin,g.gear[1]>0));
            Assert.AreEqual(original,OriginOutfitAppearance.Resolve(origin,g.gear[1]>0,true));
            g.Unequip(1);Assert.AreEqual(0,g.gear[1]);Assert.AreEqual(original,OriginOutfitAppearance.Resolve(origin,g.gear[1]>0));
        }
        Assert.AreNotEqual(OriginOutfitAppearance.ShirtTint(SurvivorOrigin.ClinicAide),OriginOutfitAppearance.ShirtTint(SurvivorOrigin.Projectionist));
        Assert.AreEqual(-.022f,OriginOutfitAppearance.ForwardShift(OriginUpperGarment.Shirt,OriginAnchor.Waist));
        Assert.AreEqual(-.024f,OriginOutfitAppearance.ForwardShift(OriginUpperGarment.Shirt,OriginAnchor.Chest));
        Assert.AreEqual(0,OriginOutfitAppearance.ForwardShift(OriginUpperGarment.Jacket,OriginAnchor.Chest));
    }
}
