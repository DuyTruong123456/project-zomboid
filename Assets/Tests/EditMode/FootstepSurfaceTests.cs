using Greywood;
using NUnit.Framework;
public sealed class FootstepSurfaceTests
{
        [Test] public void FrostPrintsHaveFiniteActualGroundAndNoCarry(){FootstepSurfaceChecks.FrostPrintChecks();}

    [Test] public void ActualColdGroundFootstepCue(){FootstepSurfaceChecks.FrostChecks();}
    [Test] public void RealSurfaceAndMovementNoise()=>FootstepSurfaceChecks.Run();
    [Test] public void ActualCarriedMudTracksPersistAndFade()
    {
        FootstepSurfaceChecks.MudChecks();var g=FootstepSurfaceChecks.MudTracks();
        string path=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(g.mudTracks.Count,copy.mudTracks.Count);Assert.AreEqual(g.mudBootSteps,copy.mudBootSteps);
            Assert.AreEqual(g.mudBootUntil,copy.mudBootUntil,.001f);
            Assert.AreEqual(g.mudTracks[1].x,copy.mudTracks[1].x,.001f);
            Assert.AreEqual(g.mudTracks[1].life,copy.mudTracks[1].life,.001f);
            copy.Advance(13);Assert.Zero(copy.mudTracks.Count);
        }
        finally{System.IO.File.Delete(path);}
    }
}
