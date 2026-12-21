using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class InfectedVoiceTests
    {
        [Test] public void RealActorStateAndHearing()=>InfectedVoiceChecks.Run();
    }
}
