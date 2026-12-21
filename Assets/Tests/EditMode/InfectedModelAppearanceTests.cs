using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class InfectedModelAppearanceTests
    {
        [Test] public void StableSameKindModelChoice()=>InfectedModelAppearanceChecks.Run();
    }
}
