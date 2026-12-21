using System;
using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Mesh pineFull,pineMedium,pineEconomy;
        readonly Mesh[] birchCrownMeshes=new Mesh[3]; // unchanged summer source
        readonly Mesh[,] seasonalBirchMeshes=new Mesh[4,WoodlandSeasonalAppearance.VariantCount];
        readonly List<(int variant,MeshFilter filter)> woodlandBirchSeasonal=new();
        CountySeason? appliedBirchSeason;
        readonly List<(Reedwater.Tree tree,MeshFilter filter)> woodlandPineLods=new();
        readonly int[] pineNearest=new int[WoodlandNaturalAppearance.NearPineCap];
        readonly float[] pineNearestDistance=new float[WoodlandNaturalAppearance.NearPineCap];
        // Extract only the actual original Poly Haven sapling foliage slot.
        // Original trunk geometry is intentionally excluded: all established
        // world trunks, radii, physical obstacles, species and yaw remain.
        void BuildNaturalWoodlandMeshes()
        {
            var source=Resources.Load<GameObject>("Art/Models/pine_sapling_small");
            if(source)
            {
                foreach(var filter in source.GetComponentsInChildren<MeshFilter>(true))
                {
                    var renderer=filter.GetComponent<MeshRenderer>();var original=filter.sharedMesh;
                    if(!renderer||!original||!original.isReadable)continue;
                    var mats=renderer.sharedMaterials;int slot=Array.FindIndex(mats,m=>m&&m.name=="PH_pine_sapling_small_1");
                    if(slot<0||slot>=original.subMeshCount)continue;
                    var vertices=original.vertices;var normals=original.normals;var uv=original.uv;var indices=original.GetTriangles(slot);
                    if(indices.Length<3000||indices.Length/3>WoodlandNaturalAppearance.PineFullCap||uv.Length!=vertices.Length||normals.Length!=vertices.Length)continue;
                    var local=source.transform.worldToLocalMatrix*filter.transform.localToWorldMatrix;
                    bool mirrored=local.determinant<0;var normalMatrix=local.inverse.transpose;var bounds=new Bounds(local.MultiplyPoint3x4(vertices[indices[0]]),Vector3.zero);
                    foreach(int index in indices)bounds.Encapsulate(local.MultiplyPoint3x4(vertices[index]));
                    float width=Mathf.Max(bounds.size.x,bounds.size.z),height=bounds.size.y;
                    if(width<.001f||height<.001f)continue;
                    var points=new Vector3[vertices.Length];var direction=new Vector3[vertices.Length];
                    for(int i=0;i<vertices.Length;i++)
                    {
                        var p=local.MultiplyPoint3x4(vertices[i]);var n=normalMatrix.MultiplyVector(normals[i]);
                        points[i]=new Vector3((p.x-bounds.center.x)/width,(p.y-bounds.min.y)/height,(p.z-bounds.center.z)/width);
                        direction[i]=new Vector3(n.x*width,n.y*height,n.z*width).normalized;
                    }
                    Mesh Foliage(int cap,string name)
                    {
                        int count=indices.Length/3;var order=new int[count];var area=new float[count];
                        for(int i=0;i<count;i++){order[i]=i;int j=i*3;area[i]=Vector3.Cross(points[indices[j+1]]-points[indices[j]],points[indices[j+2]]-points[indices[j]]).sqrMagnitude;}
                        // The largest actual source branch/needle faces survive
                        // first; remaining faces are distributed over the source
                        // by a deterministic hash, retaining fine outer tips.
                        Array.Sort(order,(a,b)=>{int c=area[b].CompareTo(area[a]);return c!=0?c:a.CompareTo(b);});
                        int preserve=Mathf.Min(count,cap/5);
                        uint Hash(int value)
                        {
                            unchecked{uint k=(uint)value+0x9e3779b9u;k=(k^(k>>16))*0x7feb352du;k=(k^(k>>15))*0x846ca68bu;return k^(k>>16);}
                        }
                        if(preserve<count)Array.Sort(order,preserve,count-preserve,Comparer<int>.Create((a,b)=>Hash(a).CompareTo(Hash(b))));
                        var selected=new bool[count];for(int i=0;i<Mathf.Min(cap,count);i++)selected[order[i]]=true;
                        var dst=new Dictionary<int,int>();var v=new List<Vector3>();var n=new List<Vector3>();var u=new List<Vector2>();var t=new List<int>();
                        for(int i=0;i<count;i++)if(selected[i])for(int j=0;j<3;j++)
                        {
                            int sourceIndex=indices[i*3+(mirrored&&j>0?3-j:j)];
                            if(!dst.TryGetValue(sourceIndex,out int next))
                            {next=v.Count;dst[sourceIndex]=next;v.Add(points[sourceIndex]);n.Add(direction[sourceIndex]);u.Add(uv[sourceIndex]);}
                            t.Add(next);
                        }
                        var mesh=new Mesh{name=name};mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetUVs(0,u);mesh.SetTriangles(t,0);mesh.RecalculateTangents();mesh.RecalculateBounds();
                        reedwaterMeshes.Add(mesh);return mesh;
                    }
                    pineFull=Foliage(WoodlandNaturalAppearance.PineFullCap,"Original pine foliage · full");
                    pineMedium=Foliage(WoodlandNaturalAppearance.PineMediumCap,"Original pine foliage · medium");
                    pineEconomy=Foliage(WoodlandNaturalAppearance.PineEconomyCap,"Original pine foliage · economy");
                    break;
                }
            }
            for(int i=0;i<birchCrownMeshes.Length;i++)
            {
                birchCrownMeshes[i]=BuildBirchBranchSpray(i,CountySeason.Summer);
                seasonalBirchMeshes[(int)CountySeason.Summer,i]=birchCrownMeshes[i];
                seasonalBirchMeshes[(int)CountySeason.Autumn,i]=BuildBirchBranchSpray(i,CountySeason.Autumn);
                seasonalBirchMeshes[(int)CountySeason.Winter,i]=BuildBirchBranchSpray(i,CountySeason.Winter);
                seasonalBirchMeshes[(int)CountySeason.Spring,i]=BuildBirchBranchSpray(i,CountySeason.Spring);
            }
        }
        Mesh BuildBirchBranchSpray(int variant,CountySeason season)
        {
            var v=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>[] {new(),new()};
            var rng=new System.Random(21846+variant*819);
            float R(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
            void Branch(Vector3 a,Vector3 b,float radius)
            {
                var axis=(b-a).normalized;var right=Vector3.Cross(axis,Vector3.up).normalized;
                if(right.sqrMagnitude<.01f)right=Vector3.right;
                var up=Vector3.Cross(right,axis);int start=v.Count;const int sides=5;
                for(int end=0;end<2;end++)for(int j=0;j<=sides;j++)
                {
                    float angle=j*2*Mathf.PI/sides;float r=radius*(end==0?1:.25f);
                    v.Add((end==0?a:b)+(right*Mathf.Cos(angle)+up*Mathf.Sin(angle))*r);
                    uv.Add(new Vector2(j/(float)sides,end*.75f));
                }
                for(int j=0;j<sides;j++){int x=start+j,y=x+sides+1;triangles[0].AddRange(new[]{x,y,x+1,x+1,y,y+1});}
            }
            void Leaf(Vector3 center,Vector3 axis,float span,float width,int index)
            {
                var direction=axis.normalized;var side=Vector3.Cross(direction,Vector3.up).normalized;
                if(side.sqrMagnitude<.01f)side=Vector3.right;
                // Tilt the actual photographic leaf around its branch axis.
                side=Quaternion.AngleAxis(R(-42,42),direction)*side;
                // Consume the exact original random draw even on the leaves
                // that have fallen. Every branch/retained leaf stays in its
                // original position, with identical rest shape and sway.
                if(!WoodlandSeasonalAppearance.KeepLeaf(season,index,variant))return;
                var normal=Vector3.Cross(side,direction).normalized;
                int at=v.Count;
                for(int row=0;row<3;row++)
                {
                    float u=row*.5f;var p=center+direction*((u-.5f)*span)+normal*(row==1?.008f:0);
                    v.Add(p-side*width*.5f);v.Add(p+side*width*.5f);
                    // Exact cropped UV islands from the original credited
                    // broadleaf photograph/alpha mask. Alternate healthy and
                    // russet leaves; no arbitrary atlas noise or new alpha art.
                    bool yellow=WoodlandSeasonalAppearance.Russet(season,index,variant);
                    if(yellow)
                    {
                        float vy=Mathf.Lerp(.42f,.87f,u);uv.Add(new Vector2(.019f,vy));uv.Add(new Vector2(.249f,vy));
                    }
                    else
                    {
                        bool narrow=(index+variant)%3==0;
                        float ux=Mathf.Lerp(narrow?.265f:.243f,narrow?.728f:.695f,u);
                        uv.Add(new Vector2(ux,narrow?.554f:.715f));uv.Add(new Vector2(ux,narrow?.695f:.992f));
                    }
                }
                for(int j=0;j<2;j++){int n=at+j*2;// The top side must face daylight; reversed winding lit the
                // visible upper leaf as an underside even at noon.
                triangles[1].AddRange(new[]{n,n+1,n+2,n+1,n+3,n+2});}
            }
            int leaf=0;
            for(int i=0;i<7;i++)
            {
                float a=i*2*Mathf.PI/7+R(-.24f,.24f),rad=R(.15f,.21f);
                Vector3 direction=new(Mathf.Cos(a),0,Mathf.Sin(a));
                var start=new Vector3(0,R(.57f,.68f),0);
                var mid=direction*(rad*.53f)+Vector3.up*R(.72f,.79f);
                var end=direction*rad+Vector3.up*R(.79f,.86f);
                Branch(start,mid,.011f);Branch(mid,end,.007f);
                for(int j=0;j<6;j++)
                {
                    float f=.25f+j*.145f;var anchor=Vector3.Lerp(mid,end,f);
                    var lateral=Vector3.Cross(Vector3.up,direction);var petiole=anchor+lateral*R(-.037f,.037f)+Vector3.up*R(-.018f,.025f);
                    Branch(anchor,petiole+direction*.011f,.0019f);
                    for(int k=0;k<4;k++)
                    {
                        float aa=a+k*1.57f+R(-.42f,.42f);
                        var axis=new Vector3(Mathf.Cos(aa),R(-.52f,.63f),Mathf.Sin(aa));
                        var center=petiole+axis.normalized*R(.016f,.035f);
                        Leaf(center,axis,R(.072f,.104f),R(.045f,.073f),leaf++);
                    }
                }
            }
            for(int i=0;i<24;i++)
            {
                float a=R(0,Mathf.PI*2),r=R(.025f,.11f);var axis=new Vector3(Mathf.Cos(a),R(-.25f,.75f),Mathf.Sin(a));
                Leaf(new Vector3(Mathf.Cos(a)*r,R(.83f,.931f),Mathf.Sin(a)*r),axis,R(.065f,.095f),R(.042f,.064f),leaf++);
            }
            var mesh=new Mesh{name="Natural birch branch spray "+variant+(season==CountySeason.Summer?"":" · "+season)};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.subMeshCount=2;
            for(int i=0;i<2;i++)mesh.SetTriangles(triangles[i],i);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();reedwaterMeshes.Add(mesh);return mesh;
        }
        void UpdateSeasonalBirch()
        {
            // The only persistent source is the current game calendar. When
            // entering/loading another season use the corresponding existing
            // shared mesh; no per-frame allocations, no material mutation.
            var season=game.CalendarDate.Season;
            if(appliedBirchSeason==season)return;
            appliedBirchSeason=season;
            foreach(var pair in woodlandBirchSeasonal)
            {
                var desired=seasonalBirchMeshes[(int)season,pair.variant];
                if(pair.filter&&desired&&pair.filter.sharedMesh!=desired)pair.filter.sharedMesh=desired;
            }
        }
        void UpdateNaturalWoodlandLods()
        {
            if(!pineFull||!pineMedium||!pineEconomy)return;
            for(int i=0;i<pineNearest.Length;i++){pineNearest[i]=-1;pineNearestDistance[i]=float.PositiveInfinity;}
            if(!economy)
                for(int i=0;i<woodlandPineLods.Count;i++)
                {
                    var pair=woodlandPineLods[i];float dx=pair.tree.x-game.X,dz=pair.tree.z-game.Z,d=dx*dx+dz*dz;
                    if(!WoodlandNaturalAppearance.NearPine(d,economy))continue;
                    for(int j=0;j<pineNearest.Length;j++)if(d<pineNearestDistance[j])
                    {
                        for(int k=pineNearest.Length-1;k>j;k--){pineNearest[k]=pineNearest[k-1];pineNearestDistance[k]=pineNearestDistance[k-1];}
                        pineNearest[j]=i;pineNearestDistance[j]=d;break;
                    }
                }
            for(int i=0;i<woodlandPineLods.Count;i++)
            {
                var filter=woodlandPineLods[i].filter;Mesh desired=economy?pineEconomy:pineMedium;
                if(!economy)for(int j=0;j<pineNearest.Length;j++)if(pineNearest[j]==i){desired=pineFull;break;}
                if(filter&&filter.sharedMesh!=desired)filter.sharedMesh=desired;
            }
        }
    }
}
