using Greywood;
using NUnit.Framework;
public sealed class MilitaryCompoundAppearanceTests
{
    [Test] public void SignsAreScopedAndMatchedFencePiecesNeverBridgeGaps()
    {
        Assert.False(MilitaryCompoundAppearance.Supports(74));Assert.False(MilitaryCompoundAppearance.Supports(78));
        for(int id=75;id<=77;id++)
        {
            Assert.True(MilitaryCompoundAppearance.Supports(id));StringAssert.StartsWith("FORT ASHFALL",MilitaryCompoundAppearance.Sign(id));
        }
        foreach(var b in new[]{new Block(-192,-90,20,.22f),new Block(-168,-90,20,.22f),new Block(-192,-48,20,.22f),new Block(-168,-48,20,.22f),new Block(-202,-81.5f,.22f,17),new Block(-202,-56.5f,.22f,17),new Block(-158,-81.5f,.22f,17),new Block(-158,-56.5f,.22f,17)})
        foreach(bool economy in new[]{false,true})
        {
            var parts=MilitaryCompoundAppearance.Fence(b,economy);
            Assert.That(parts.Count,Is.InRange(4,MilitaryCompoundAppearance.MaxPosts(economy)+3));
            foreach(var p in parts)
            {
                Assert.True(MilitaryCompoundAppearance.Inside(b,p));
                Assert.That(p.Y+p.H*.5f,Is.InRange(0f,1.77f));Assert.Greater(p.W,0);Assert.Greater(p.D,0);
            }
        }
    }
}
