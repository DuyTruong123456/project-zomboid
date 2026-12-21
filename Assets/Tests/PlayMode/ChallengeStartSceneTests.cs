using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public sealed class ChallengeStartSceneTests
{
    [UnityTest] public IEnumerator ActualNewGameCreationSelectsChallengeAndCharacterWithoutTouchingSaveSlots()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;var type=typeof(GameBootstrapper);
        type.GetField("smoke",flags).SetValue(c,true);
        type.GetField("selectedOrigin",flags).SetValue(c,SurvivorOrigin.FireResponder);
        type.GetField("nameField",flags).SetValue(c,"Test callsign");
        type.GetField("selectedStartChallenge",flags).SetValue(c,StartChallenge.LeanSupplies);
        type.GetField("levelIndex",flags).SetValue(c,1);
        type.GetMethod("Begin",flags).Invoke(c,null);yield return null;
        var g=c.Current;Assert.AreEqual(StartChallenge.LeanSupplies,g.StartPreset);
        Assert.AreEqual(SurvivorOrigin.FireResponder,g.Origin);Assert.AreEqual("Test callsign",g.callsign);
        Assert.AreEqual(1,g.difficulty);Assert.AreEqual(1.25f,g.pressure);
        Assert.AreEqual(0,g.bag.Count(Item.Food));Assert.AreEqual(2,g.bag.Count(Item.Bandage));
        Assert.AreEqual(2,g.bag.Count(Item.Water));Assert.AreEqual(1,g.rounds);
        Assert.AreEqual(0,g.Stage);Assert.True(g.Home);Assert.False(g.ChooseStartChallenge(StartChallenge.ExhaustedArrival));
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
