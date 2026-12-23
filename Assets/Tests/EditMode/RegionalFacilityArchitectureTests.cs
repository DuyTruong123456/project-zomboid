using System.Reflection;
using NUnit.Framework;
using UnityEngine;
namespace Greywood.Tests
{
    public sealed class RegionalFacilityArchitectureTests
    {
        [Test] public void ActualFacilityPartsLeaveOriginalGameplayAndRoadClear()=>RegionalFacilityArchitectureChecks.Run();
        [Test] public void RaisedStorageTankUsesBoundedMetricCylinder()
        {
            var create=typeof(GameBootstrapper).GetMethod("FacilityCylinder",BindingFlags.NonPublic|BindingFlags.Static);
            Assert.NotNull(create);var mesh=(Mesh)create.Invoke(null,null);
            try
            {
                Assert.AreEqual(102,mesh.vertexCount);Assert.AreEqual(96*3,mesh.triangles.Length);
                Assert.AreEqual(1,mesh.bounds.size.x,.001f);Assert.AreEqual(1,mesh.bounds.size.y,.001f);Assert.AreEqual(1,mesh.bounds.size.z,.001f);
                Assert.AreEqual(mesh.vertexCount,mesh.normals.Length);Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);
                foreach(var normal in mesh.normals)Assert.AreEqual(1,normal.magnitude,.001f);
            }
            finally{Object.DestroyImmediate(mesh);}
        }
    }
}
