using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class AftermathTests
{
    [Test] public void ActualAftermathBehavior()=>AftermathChecks.Run();
    [Test] public void UnderClothingDamageReliefIsBoundedAndLimitedToDeadFullMode()
    {
        var mesh=AftermathDamageMesh.Build();
        try
        {
            Assert.LessOrEqual(mesh.vertexCount,AftermathDamageMesh.MaxVertices);
            Assert.AreEqual(AftermathDamageMesh.MaterialCount,mesh.subMeshCount);
            int triangles=0;for(int i=0;i<mesh.subMeshCount;i++){int count=(int)mesh.GetIndexCount(i);Assert.Greater(count,0);triangles+=count/3;}
            Assert.LessOrEqual(triangles,AftermathDamageMesh.MaxTriangles);
            Assert.LessOrEqual(mesh.bounds.size.x,.27f);Assert.LessOrEqual(mesh.bounds.size.z,.35f);Assert.LessOrEqual(mesh.bounds.size.y,.025f);
            int id=Enumerable.Range(Expedition.AftermathBodyBase,Expedition.MaxAftermathBodies).First(AftermathAppearance.AuthoredDamage);
            Assert.IsTrue(AftermathAppearance.CorpseRelief(GoreDetail.Full,true,true,false,id));
            Assert.IsFalse(AftermathAppearance.CorpseRelief(GoreDetail.Full,false,true,true,id));
            Assert.IsFalse(AftermathAppearance.CorpseRelief(GoreDetail.Off,true,true,true,id));
            Assert.IsFalse(AftermathAppearance.CorpseRelief(GoreDetail.Limited,true,true,true,id));
        }
        finally{Object.DestroyImmediate(mesh);}
    }
    [Test] public void CorpseIdentityPersistsWithoutTransientFeedingReplay()
    {
        var g=AftermathChecks.Scene(out var e,out _);
        g.Think(.05f,true);Assert.IsTrue(e.Feeding);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.IsTrue(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.IsNotNull(loaded);
            Assert.AreEqual(g.aftermathVersion,loaded.aftermathVersion);
            Assert.AreEqual(g.aftermathBodies.Select(v=>v.id),loaded.aftermathBodies.Select(v=>v.id));
            for(int i=0;i<g.aftermathBodies.Count;i++)
            {
                Assert.AreEqual(g.aftermathBodies[i].x,loaded.aftermathBodies[i].x);
                Assert.AreEqual(g.aftermathBodies[i].z,loaded.aftermathBodies[i].z);
                Assert.AreEqual(g.aftermathBodies[i].yaw,loaded.aftermathBodies[i].yaw);
            }
            Assert.AreEqual(FeedingPhase.None,loaded.enemies.Find(v=>v.id==e.id).feeding);
            Assert.AreEqual(g.kills,loaded.kills);
        }
        finally{File.Delete(file);}
    }
}
