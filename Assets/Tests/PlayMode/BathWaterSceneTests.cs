using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class BathWaterSceneTests
{
    static Transform Residue(Fitting bath)
    {
        foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            if(t.name=="Recoverable raw bathwater"&&t.parent&&Mathf.Abs(t.parent.position.x-bath.X)<.05f&&
                Mathf.Abs(t.parent.position.z-bath.Z)<.05f&&t.gameObject.activeInHierarchy)return t;
        return null;
    }
    [UnityTest] public IEnumerator ActualBathResidueShrinksAndDisappears()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var game=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(game);
        var g=BathWaterChecks.OakBath(out var bath);
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        typeof(GameBootstrapper).GetMethod("Enter",Private).Invoke(game,new object[]{g});
        var present=typeof(GameBootstrapper).GetMethod("Present",Private);
        yield return null;
        var residue=Residue(bath);Assert.NotNull(residue);
        Assert.IsNull(residue.GetComponent<Collider>());Assert.NotNull(residue.GetComponent<MeshRenderer>());
        float full=residue.localScale.x;
        g.Act(bath,"Recover bathwater");present.Invoke(game,null);yield return null;
        residue=Residue(bath);Assert.NotNull(residue);Assert.Less(residue.localScale.x,full);
        Assert.AreEqual(1,BathWater.Remaining(bath));Assert.AreEqual(2,g.camp.jug);
        g.Act(bath,"Recover bathwater");present.Invoke(game,null);yield return null;
        Assert.IsNull(Residue(bath));Assert.AreEqual(0,BathWater.Remaining(bath));Assert.AreEqual(3,g.camp.jug);
        LogAssert.NoUnexpectedReceived();
    }
}
