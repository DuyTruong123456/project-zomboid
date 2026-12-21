using System;
using System.Collections.Generic;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;
public sealed class OriginStrapNecklineTests
{
    [Test] public void MissingUpperClothShortensRealStripAndRestoresWithoutDegenerateRows()
    {
        var part=new GameObject("Synthetic cloth projection test");var mesh=new Mesh();
        try
        {
            part.transform.localScale=new Vector3(.053f,.512f,.026f);
            var type=typeof(GameBootstrapper).Assembly.GetType("Greywood.OriginStrapFit");
            Assert.NotNull(type);var fit=Activator.CreateInstance(type,new object[]{part.transform,mesh});
            var method=type.GetMethod("Fit");var coverage=type.GetProperty("LastCoveredRow");
            var triangle=new[]{0,1,2,0,2,3};
            var projected=new Vector3[4];
            void Surface(float upper)
            {
                var garment=new List<Vector3>{new(-.6f,-.6f,.3f),new(.6f,-.6f,.3f),new(.6f,upper,.3f),new(-.6f,upper,.3f)};
                method.Invoke(fit,new object[]{garment,triangle,Matrix4x4.identity,projected});
            }
            Surface(.20f);
            Assert.That((int)coverage.GetValue(fit),Is.InRange(7,9));
            Assert.AreEqual(130,mesh.vertexCount);Assert.AreEqual(2,mesh.subMeshCount);
            var vertices=mesh.vertices;
            Assert.LessOrEqual(mesh.bounds.max.y,.20f);
            for(int row=1;row<13;row++)
            {
                int i=row*5+2;Assert.Greater(vertices[i].y,vertices[i-5].y);
                Assert.That((vertices[i].z-.3f)*.026f,Is.InRange(.0068f,.0072f));
            }
            Surface(.6f);Assert.AreEqual(12,coverage.GetValue(fit));Assert.Greater(mesh.bounds.max.y,.48f);
            Assert.AreEqual(130,mesh.vertexCount);Assert.AreEqual(2,mesh.subMeshCount);
        }
        finally{Object.DestroyImmediate(part);Object.DestroyImmediate(mesh);}
    }
}
