using Greywood;
using NUnit.Framework;

public sealed class CharacterSelectionRulesTests
{
    [Test] public void EveryOriginHasExactlyOneReadableCardAndNoFooterOverlap()
    {
        Assert.AreEqual(3,CharacterSelectionRules.PerPage);
        Assert.AreEqual(2,CharacterSelectionRules.PageCount);
        int index=0;
        for(int page=0;page<CharacterSelectionRules.PageCount;page++)
        {
            Assert.AreEqual(index,CharacterSelectionRules.First(page));
            for(;index<CharacterSelectionRules.End(page);index++)
            {
                var origin=(SurvivorOrigin)index;
                Assert.True(CharacterSelectionRules.Valid(origin));Assert.AreEqual(page,CharacterSelectionRules.PageFor(origin));
            }
        }
        Assert.AreEqual(SurvivorBackground.Count,index);
        Assert.False(CharacterSelectionRules.Valid((SurvivorOrigin)(-1)));
        Assert.False(CharacterSelectionRules.Valid((SurvivorOrigin)99));
        Assert.AreEqual(0,CharacterSelectionRules.ClampPage(-7));Assert.AreEqual(1,CharacterSelectionRules.ClampPage(99));
        for(int row=0;row<3;row++)
        {
            float y=CharacterSelectionRules.CardY(row);
            Assert.LessOrEqual(y+76+45,y+140);
            Assert.Less(y+17+45,y+76);
            if(row<2)Assert.Less(y+140,CharacterSelectionRules.CardY(row+1));
        }
        Assert.Less(CharacterSelectionRules.CardY(2)+140,674);
    }

    [Test] public void ExplicitChoiceChangesDefaultNameButPreservesExactCustomCallsign()
    {
        Assert.AreEqual("Inez Shaw",CharacterSelectionRules.NameForChoice("Morgan",SurvivorOrigin.Morgan,SurvivorOrigin.Projectionist));
        Assert.AreEqual("Calder Reed",CharacterSelectionRules.NameForChoice(" ",SurvivorOrigin.Projectionist,SurvivorOrigin.FireResponder));
        Assert.AreEqual("Shelter",CharacterSelectionRules.NameForChoice("Shelter",SurvivorOrigin.Morgan,SurvivorOrigin.Projectionist));
        Assert.AreEqual("Tên riêng",CharacterSelectionRules.NameForChoice("Tên riêng",SurvivorOrigin.Morgan,SurvivorOrigin.FireResponder));
        var game=new Expedition{callsign="Shelter"};
        foreach(SurvivorOrigin id in System.Enum.GetValues(typeof(SurvivorOrigin)))
        {
            // The preview only reads actual authored cosmetic descriptors.
            Assert.True(CharacterSelectionRules.Valid(id));Assert.NotNull(OriginAppearance.Caption(id));
            Assert.NotNull(SurvivorBackground.StartKit(id));
            Assert.NotNull(SurvivorBackground.Context(id));
            for(int n=0;n<OriginAppearance.Count(id);n++)Assert.NotNull(OriginAppearance.Part(id,n).label);
        }
        Assert.AreEqual("Shelter",game.callsign);Assert.False(game.originChosen);Assert.AreEqual(6,game.rounds);
        Assert.AreEqual(0,game.SkillPointsEarned);Assert.AreEqual(0,game.entries.Count);
    }

    [Test] public void PreviewLabelsLocalizedWithoutChangingActualCharacterNames()
    {
        foreach(string text in new[]{"Preview appearance","Actual survivor clothing","Preparing preview…","Starting kit","Clothing preview only. Starting equipment is listed separately.","Back to survivors"})
        {
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true),text);
            Assert.AreEqual(text,FieldLocalization.Translate(text,false));
        }
        foreach(SurvivorOrigin id in System.Enum.GetValues(typeof(SurvivorOrigin)))
            Assert.AreEqual(SurvivorBackground.Name(id),FieldLocalization.Translate(SurvivorBackground.Name(id),true));
    }
}
