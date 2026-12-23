using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly List<RegionalShoulderPatch> regionalShoulderPlan=new(RegionalRoadShoulder.FullCap);
        readonly List<Vector3> regionalShoulderVertices=new(RegionalRoadShoulder.MaxVertices);
        readonly List<Vector3> regionalShoulderNormals=new(RegionalRoadShoulder.MaxVertices);
        readonly List<Vector2> regionalShoulderUV=new(RegionalRoadShoulder.MaxVertices);
        readonly List<int> regionalShoulderEarth=new(RegionalRoadShoulder.FullCap*24);
        readonly List<int> regionalShoulderGravel=new(RegionalRoadShoulder.FullCap*24);
        Mesh regionalShoulderMesh;
        MeshRenderer regionalShoulderRenderer;
        bool regionalShoulderEconomy;
        void UpdateRegionalRoadShoulders(bool moved)
        {
            if(!terrainRoot||!moved&&regionalShoulderEconomy==economy)return;
            regionalShoulderEconomy=economy;
            RegionalRoadShoulder.Fill(regionalShoulderPlan,game.parcels,game.X,game.Z,economy);
            if(regionalShoulderPlan.Count==0)
            {
                if(regionalShoulderRenderer)regionalShoulderRenderer.gameObject.SetActive(false);
                return;
            }
            if(!regionalShoulderRenderer)
            {
                var root=new GameObject("Regional road shoulder drifts");root.transform.SetParent(terrainRoot,false);
                regionalShoulderMesh=new Mesh{name="Bounded regional packed earth and gravel"};regionalShoulderMesh.MarkDynamic();
                root.AddComponent<MeshFilter>().sharedMesh=regionalShoulderMesh;
                regionalShoulderRenderer=root.AddComponent<MeshRenderer>();regionalShoulderRenderer.shadowCastingMode=ShadowCastingMode.Off;
                regionalShoulderRenderer.receiveShadows=true;
                regionalShoulderRenderer.sharedMaterials=new[]{art.RegionalShoulderFinish(false),art.RegionalShoulderFinish(true)};
            }
            regionalShoulderRenderer.gameObject.SetActive(true);
            regionalShoulderVertices.Clear();regionalShoulderNormals.Clear();regionalShoulderUV.Clear();
            regionalShoulderEarth.Clear();regionalShoulderGravel.Clear();
            foreach(var p in regionalShoulderPlan)
            {
                int start=regionalShoulderVertices.Count;
                for(int i=0;i<RegionalRoadShoulder.VerticesPerPatch;i++)
                {
                    var v=RegionalRoadShoulder.Vertex(p,i);
                    regionalShoulderVertices.Add(new Vector3(v.x,p.SurfaceY,v.z));
                    regionalShoulderNormals.Add(Vector3.up);
                    regionalShoulderUV.Add(new Vector2((v.x-p.X)*1.3f+StreetTracePlanner.Sample(p.Id,31),
                        (v.z-p.Z)*1.3f+StreetTracePlanner.Sample(p.Id,37)));
                }
                var target=p.Kind==RegionalShoulderKind.PackedEarth?regionalShoulderEarth:regionalShoulderGravel;
                for(int i=1;i<=8;i++)
                {
                    int next=i==8?1:i+1;
                    target.Add(start);
                    if(p.Vertical){target.Add(start+next);target.Add(start+i);}
                    else{target.Add(start+i);target.Add(start+next);}
                }
            }
            regionalShoulderMesh.Clear();
            regionalShoulderMesh.subMeshCount=2;regionalShoulderMesh.SetVertices(regionalShoulderVertices);
            regionalShoulderMesh.SetNormals(regionalShoulderNormals);regionalShoulderMesh.SetUVs(0,regionalShoulderUV);
            regionalShoulderMesh.SetTriangles(regionalShoulderEarth,0);regionalShoulderMesh.SetTriangles(regionalShoulderGravel,1);
            regionalShoulderMesh.RecalculateBounds();
        }
        void FreeRegionalRoadShoulders()
        {
            if(regionalShoulderRenderer){regionalShoulderRenderer.gameObject.SetActive(false);Destroy(regionalShoulderRenderer.gameObject);}
            if(regionalShoulderMesh)Destroy(regionalShoulderMesh);
            regionalShoulderRenderer=null;regionalShoulderMesh=null;regionalShoulderPlan.Clear();
        }
    }
}
