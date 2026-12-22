using System;
using System.Collections.Generic;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public class DeerAppearanceTests
{
    [Test] public void EveryOriginalAnatomicalSectionHasClosedFiniteGeometry()
    {
        foreach(DeerPart part in Enum.GetValues(typeof(DeerPart)))
        {
            var fitted=DeerAppearance.Build(part);
            var mesh=fitted.Mesh;
            try
            {
                Assert.Greater(mesh.vertexCount,30,part.ToString());
                Assert.Less(mesh.vertexCount,1800,part.ToString());
                Assert.AreEqual(mesh.vertexCount,fitted.Vertices.Length);
                Assert.AreEqual(mesh.vertexCount,mesh.normals.Length);
                Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);
                Assert.AreEqual(mesh.subMeshCount,fitted.Slots.Length);
                Assert.AreEqual(fitted.Slots.Length,fitted.Slots.Distinct().Count());
                Assert.True(fitted.Vertices.All(p=>!float.IsNaN(p.x+p.y+p.z)&&!float.IsInfinity(p.x+p.y+p.z)));
                Assert.True(mesh.normals.All(n=>Mathf.Abs(n.magnitude-1)<.01f));
                // Weld only the UV seam by quantised physical position. Every
                // edge of each closed loft has exactly two incident faces.
                var coords=new Dictionary<Vector3Int,int>();
                int[] weld=new int[mesh.vertexCount];
                for(int i=0;i<weld.Length;i++)
                {
                    var v=fitted.Vertices[i];var key=new Vector3Int(Mathf.RoundToInt(v.x*100000),Mathf.RoundToInt(v.y*100000),Mathf.RoundToInt(v.z*100000));
                    if(!coords.TryGetValue(key,out int index))coords[key]=index=coords.Count;
                    weld[i]=index;
                }
                var edges=new Dictionary<(int,int),int>();
                void Edge(int a,int b){var e=(Math.Min(a,b),Math.Max(a,b));edges.TryGetValue(e,out int n);edges[e]=n+1;}
                int tris=0;
                for(int s=0;s<mesh.subMeshCount;s++)
                {
                    var ids=mesh.GetTriangles(s);Assert.Greater(ids.Length,0);Assert.AreEqual(0,ids.Length%3);
                    for(int i=0;i<ids.Length;i+=3)
                    {
                        int a=ids[i],b=ids[i+1],c=ids[i+2];
                        Assert.Greater(Vector3.Cross(fitted.Vertices[b]-fitted.Vertices[a],fitted.Vertices[c]-fitted.Vertices[a]).sqrMagnitude,1e-15f,part.ToString());
                        Edge(weld[a],weld[b]);Edge(weld[b],weld[c]);Edge(weld[c],weld[a]);tris++;
                    }
                }
                Assert.True(edges.Values.All(n=>n==2),part+" watertight seam audit");
                Assert.Less(tris,2000);
            }
            finally{UnityEngine.Object.DestroyImmediate(mesh);}
        }
    }
    [Test] public void SilhouetteAndClovenHoovesFitTheActualAnatomicalRig()
    {
        var body=DeerAppearance.Build(DeerPart.Torso);var neck=DeerAppearance.Build(DeerPart.Neck);
        var head=DeerAppearance.Build(DeerPart.Head);var hoof=DeerAppearance.Build(DeerPart.Hoof);
        try
        {
            Assert.That(body.Mesh.bounds.size.z,Is.InRange(1.20f,1.30f));
            Assert.That(body.Mesh.bounds.size.x,Is.InRange(.40f,.48f));
            Assert.That(body.Mesh.bounds.max.y,Is.InRange(1.05f,1.17f));
            Assert.That(neck.Mesh.bounds.size.y,Is.InRange(.41f,.65f));
            Assert.That(head.Mesh.bounds.size.z,Is.InRange(.38f,.48f));
            Assert.That(hoof.Mesh.bounds.min.y,Is.InRange(-.09f,-.08f));
            Assert.True(hoof.Vertices.Any(v=>v.x<-.005f));
            Assert.True(hoof.Vertices.Any(v=>v.x>.005f));
            Assert.False(hoof.Vertices.Any(v=>Mathf.Abs(v.x)<.001f),"visible actual cloven gap");
            Assert.True(body.Slots.Contains(DeerTone.Pale)&&body.Slots.Contains(DeerTone.Back));
        }
        finally
        {foreach(var f in new[]{body,neck,head,hoof})UnityEngine.Object.DestroyImmediate(f.Mesh);}
    }
    [Test] public void GroundFittedGaitMaintainsSegmentLengthsAndHoofEndpoints()
    {
        foreach(bool flee in new[]{false,true})
        foreach(float motion in new[]{0f,.4f,1f})
        for(int frame=0;frame<120;frame++)
        {
            float phase=frame/120f,bob=motion*(-(flee?.058f:.032f)+(flee?.028f:.015f)*Mathf.Sin(phase*Mathf.PI*4));
            float[] y=new float[4],z=new float[4];
            for(int i=0;i<4;i++)
            {
                var step=DeerAppearance.FootTravel(i,phase,flee,motion);
                y[i]=DeerAppearance.HoofHeight+step.y+(i%2==0?-.08f:.05f);z[i]=DeerAppearance.Hip(i).z+step.x;
                bob=Mathf.Min(bob,DeerAppearance.MaximumBodyBob(i,y[i],z[i]));
                Assert.GreaterOrEqual(step.y,-.000001f);
            }
            for(int i=0;i<4;i++)
            {
                var hip=DeerAppearance.Hip(i);var fit=DeerAppearance.SolveLeg(i,y[i]-bob,z[i]);
                float a=i<2?DeerAppearance.FrontUpper:DeerAppearance.RearUpper,b=i<2?DeerAppearance.FrontLower:DeerAppearance.RearLower;
                Assert.True(fit.Reachable);
                Assert.AreEqual(a,Vector3.Distance(hip,fit.UpperEnd),.0001f);
                Assert.AreEqual(b,Vector3.Distance(fit.UpperEnd,fit.FootEnd),.0001f);
                Assert.AreEqual(y[i]-bob,fit.FootEnd.y,.0001f);Assert.AreEqual(z[i],fit.FootEnd.z,.0001f);
                var knee=hip+fit.Upper*Vector3.down*a;
                var foot=knee+fit.Upper*fit.Lower*Vector3.down*b;
                Assert.Less(Vector3.Distance(knee,fit.UpperEnd),.0001f);
                Assert.Less(Vector3.Distance(foot,fit.FootEnd),.0001f,$"actual solved transform endpoint: flee={flee}, motion={motion}, frame={frame}, leg={i}");
                Assert.Less(Vector3.Distance(fit.Upper*fit.Lower*fit.Hoof*Vector3.up,Vector3.up),.0001f);
            }
        }
        Assert.AreEqual(Vector2.zero,DeerAppearance.FootTravel(0,.36f,false,0));
    }
    [Test] public void OriginalBearAnatomyAndGroundFittedLegsAreBounded()
    {
        var torso=DeerAppearance.BuildBearBody();var head=DeerAppearance.BuildBearHead();
        try
        {
            Assert.That(torso.Mesh.bounds.size.z,Is.InRange(1.42f,1.48f));
            Assert.That(torso.Mesh.bounds.size.x,Is.InRange(.70f,.76f));
            Assert.That(torso.Mesh.bounds.max.y,Is.InRange(1.07f,1.16f));
            Assert.That(head.Mesh.bounds.size.z,Is.InRange(.49f,.54f));
            Assert.That(head.Mesh.bounds.min.z,Is.InRange(-.175f,-.15f),"rear skull fits the actual head joint");
            Assert.That(head.Mesh.bounds.max.z,Is.InRange(.36f,.38f),"muzzle end retains the actual nasal anchor");
            Assert.That(head.Mesh.bounds.size.x,Is.InRange(.39f,.44f));
            foreach(var mesh in new[]{torso,head})
            {
                Assert.True(mesh.Vertices.All(p=>!float.IsNaN(p.x+p.y+p.z)&&!float.IsInfinity(p.x+p.y+p.z)));
                Assert.True(mesh.Mesh.normals.All(n=>Mathf.Abs(n.magnitude-1)<.01f));
                // The same closed loft manifold audit as the deer.
                var coords=new Dictionary<Vector3Int,int>();int[] welded=new int[mesh.Vertices.Length];
                for(int i=0;i<welded.Length;i++)
                {
                    var v=mesh.Vertices[i];var key=new Vector3Int(Mathf.RoundToInt(v.x*100000),Mathf.RoundToInt(v.y*100000),Mathf.RoundToInt(v.z*100000));
                    if(!coords.TryGetValue(key,out int id))coords[key]=id=coords.Count;
                    welded[i]=id;
                }
                var edges=new Dictionary<(int,int),int>();
                void Edge(int a,int b){var k=(Math.Min(a,b),Math.Max(a,b));edges.TryGetValue(k,out int n);edges[k]=n+1;}
                for(int slot=0;slot<mesh.Mesh.subMeshCount;slot++)
                {
                    var tris=mesh.Mesh.GetTriangles(slot);
                    for(int j=0;j<tris.Length;j+=3){Edge(welded[tris[j]],welded[tris[j+1]]);Edge(welded[tris[j+1]],welded[tris[j+2]]);Edge(welded[tris[j+2]],welded[tris[j]]);}
                }
                Assert.True(edges.Values.All(n=>n==2));
            }
            foreach(float motion in new[]{0f,.4f,1f})for(int frame=0;frame<120;frame++)
            {
                float phase=frame/120f,bob=motion*(-.026f+.013f*Mathf.Sin(phase*Mathf.PI*4));
                float[] y=new float[4],z=new float[4];
                for(int i=0;i<4;i++)
                {
                    var step=DeerAppearance.BearFootTravel(i,phase,motion);y[i]=DeerAppearance.BearPawHeight+step.y+(i%2==0?-.08f:.05f);z[i]=DeerAppearance.BearHip(i).z+step.x;
                    bob=Mathf.Min(bob,DeerAppearance.BearMaximumBob(i,y[i],z[i]));
                }
                for(int i=0;i<4;i++)
                {
                    var hip=DeerAppearance.BearHip(i);var fit=DeerAppearance.SolveBearLeg(i,y[i]-bob,z[i]);
                    Assert.True(fit.Reachable);
                    var knee=hip+fit.Upper*Vector3.down*DeerAppearance.BearUpper;
                    var foot=knee+fit.Upper*fit.Lower*Vector3.down*DeerAppearance.BearLower;
                    Assert.Less(Vector3.Distance(foot,fit.FootEnd),.0001f);
                    Assert.AreEqual(y[i]-bob,fit.FootEnd.y,.0001f);
                    Assert.AreEqual(z[i],fit.FootEnd.z,.0001f);
                    Assert.Less(Vector3.Distance(fit.Upper*fit.Lower*fit.Hoof*Vector3.up,Vector3.up),.0001f);
                }
            }
        }
        finally{UnityEngine.Object.DestroyImmediate(torso.Mesh);UnityEngine.Object.DestroyImmediate(head.Mesh);}
    }
    [Test] public void FiniteHerdGetsStableDistinctCoatsAndBuckWithoutChangingIdentity()
    {
        int id=Expedition.FirstWildDeer;
        Assert.True(DeerAppearance.Buck(id,true,true));Assert.False(DeerAppearance.Buck(id+1,true,true));Assert.False(DeerAppearance.Buck(id+2,true,true));
        Assert.AreNotEqual(DeerAppearance.BuildScale(id,true,true),DeerAppearance.BuildScale(id+2,true,true));
        Assert.AreNotEqual(DeerAppearance.Tone(DeerTone.Coat,id,true,true,CountySeason.Summer),DeerAppearance.Tone(DeerTone.Coat,id+1,true,true,CountySeason.Summer));
        Assert.AreNotEqual(DeerAppearance.Tone(DeerTone.Coat,id,true,true,CountySeason.Winter),DeerAppearance.Tone(DeerTone.Coat,id,true,true,CountySeason.Summer));
        Assert.That(DeerAppearance.Tone(DeerTone.Pale,id,true,true,CountySeason.Winter),Is.GreaterThan(DeerAppearance.Tone(DeerTone.Back,id,true,true,CountySeason.Winter)));
    }
}
