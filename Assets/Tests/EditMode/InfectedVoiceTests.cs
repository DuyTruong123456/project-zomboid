using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class InfectedVoiceTests
    {
        [Test] public void RealActorStateAndHearing()=>InfectedVoiceChecks.Run();
        [Test] public void AcceptedAudibleCaptionsAreBoundedAndBilingual()
        {
            InfectedVoiceChecks.Captions();
            foreach(InfectedVocal cue in System.Enum.GetValues(typeof(InfectedVocal)))
            {string label=InfectedCaptionState.SoundLabel(cue);Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
            Assert.AreNotEqual("Infected sound captions",FieldLocalization.Translate("Infected sound captions",true));
        }
    }
}
