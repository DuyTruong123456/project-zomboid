using System.Collections.Generic;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class FortInteriorDressingTests
{
    static Transform Asset(string name)
    {
        var prefab=Resources.Load<GameObject>("Art/Models/"+name);
        Assert.NotNull(prefab,name+" is an actual imported art asset");
        return Object.Instantiate(prefab).transform;
    }
    [Test] public void ActualBarracksAndAidFixturesHaveDistinctBoundedPlansWithoutInventoryChanges()
    {
        var g=new Expedition();var barracks=g.ByKey(Parcel.MilitaryBarracks);var aid=g.ByKey(Parcel.MilitaryAidStore);
        var beds=barracks.items.Where(o=>o.kind==Fixture.Bed).ToArray();Assert.AreEqual(6,beds.Length);
        var arrangements=new HashSet<string>();int count=0;
        foreach(var o in beds)
        {
            var specs=FortInteriorDressing.Plan(o);Assert.That(specs.Length,Is.InRange(1,2));count+=specs.Length;
            arrangements.Add(string.Join("/",specs.Select(d=>d.name)));Assert.Zero(o.state.stock);
        }
        Assert.AreEqual(6,arrangements.Count);
        foreach(var o in aid.items)count+=FortInteriorDressing.Plan(o).Length;
        foreach(var o in barracks.items.Where(o=>o.kind!=Fixture.Bed))count+=FortInteriorDressing.Plan(o).Length;
        Assert.That(count,Is.InRange(10,16));Assert.AreEqual(4,aid.Find(Fixture.Medicine).state.stock);
        Assert.IsEmpty(FortInteriorDressing.Plan(g.shelter.Find(Fixture.Bed)));Assert.IsEmpty(FortInteriorDressing.Plan(aid.Find(Fixture.Medicine)));
        Assert.True(g.parcels.Where(h=>!h.MilitarySite).SelectMany(h=>h.items).All(o=>FortInteriorDressing.Plan(o).Length==0));
    }
    [Test] public void ActualImportedBedAndDeskGeometryGroundsDetailAndMatchesCutawayLifecycle()
    {
        var g=new Expedition();
        foreach(var site in new[]{g.ByKey(Parcel.MilitaryBarracks),g.ByKey(Parcel.MilitaryAidStore)})
        foreach(var o in site.items.Where(o=>o.kind is Fixture.Bed or Fixture.Desk))
        {
            var model=Asset(MilitaryCompoundAppearance.BarracksBunk(o)?"FortBarracksBunk":MilitaryCompoundAppearance.AidCot(o)?"FortAidCot":"FortWorkDesk");Transform root=null;
            try {
                model.SetPositionAndRotation(new Vector3(o.X,.053f,o.Z),Quaternion.Euler(0,o.yaw,0));
                Assert.True(FortInteriorDressing.RelativeBounds(model,model,out var before));
                root=FortInteriorDressing.Attach(o,model,Asset);Assert.NotNull(root);Assert.AreSame(model,root.parent);
                Assert.AreEqual(FortInteriorDressing.Plan(o).Length,root.childCount);
                var footprints=new List<Bounds>();
                foreach(Transform child in root)
                {
                    Assert.True(FortInteriorDressing.RelativeBounds(model,child,out var occupied));
                    Assert.That(occupied.min.y,Is.EqualTo(FortInteriorDressing.SupportHeight(o,before)).Within(.002f));
                    Assert.Greater(occupied.min.x,before.min.x);Assert.Less(occupied.max.x,before.max.x);
                    Assert.Greater(occupied.min.z,before.min.z);Assert.Less(occupied.max.z,before.max.z);
                    Assert.Zero(child.GetComponentsInChildren<Collider>(true).Length);
                    foreach(var prev in footprints)
                        Assert.False(Mathf.Min(prev.max.x,occupied.max.x)>Mathf.Max(prev.min.x,occupied.min.x)+.002f&&
                            Mathf.Min(prev.max.z,occupied.max.z)>Mathf.Max(prev.min.z,occupied.min.z)+.002f,"two props do not overlap");
                    footprints.Add(occupied);
                }
                if(o.kind==Fixture.Bed)
                    Assert.That(FortInteriorDressing.SupportHeight(o,before)-before.min.y,Is.EqualTo(MilitaryCompoundAppearance.BarracksBunk(o)?.55f:.66f).Within(.001f),"true original authored mattress height, not upper rail");
                var part=root.GetChild(0);Vector3 old=part.position;
                model.position+=new Vector3(3,0,-2);Assert.That(Vector3.Distance(part.position,old+new Vector3(3,0,-2)),Is.LessThan(.001f));
                model.gameObject.SetActive(false);Assert.False(root.gameObject.activeInHierarchy,"prop hidden with actual furniture/cutaway");
                model.gameObject.SetActive(true);Assert.True(root.gameObject.activeInHierarchy);
                FortInteriorDressing.Dispose(root);Assert.True(root==null);Assert.Null(model.Find(FortInteriorDressing.RootName),"no stale pooled child");
            }
            finally {if(root)FortInteriorDressing.Dispose(root);Object.DestroyImmediate(model.gameObject);}
        }
    }
}
