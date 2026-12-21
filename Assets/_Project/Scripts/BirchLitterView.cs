using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform birchLitter;
        MeshFilter birchLitterFilter;
        readonly Mesh[,] birchLitterMeshes=new Mesh[2,2];
        // Both seasonal densities use the same original leaf sites and real
        // opaque/alpha cutout leaf photograph as the corrected birch crowns.
        void BuildBirchLitter()
        {
            var layout=BirchLitterAppearance.Layout(game.parcels);
            for(int a=0;a<2;a++)for(int q=0;q<2;q++)
            {
                var season=a==0?CountySeason.Autumn:CountySeason.Winter;
                var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
                foreach(var leaf in layout)
                {
                    if(!BirchLitterAppearance.Keeps(leaf,season,q==1))continue;
                    float angle=leaf.Angle*Mathf.Deg2Rad;
                    var axis=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                    var side=new Vector3(-axis.z,0,axis.x);
                    // The actual woodland terrain is -.09 and its existing
                    // leaf duff sits at -.083. Tiny leaf curl sits just above.
                    var p=new Vector3(leaf.X,-.079f+(leaf.Sample%3)*.0006f,leaf.Z);
                    bool narrow=(leaf.Sample+leaf.Tree)%5==0;
                    for(int i=0;i<3;i++)
                    {
                        var center=p+axis*(leaf.Length*(i-1)*.5f)+Vector3.up*(i==1?.005f:0);
                        var width=side*(leaf.Length*(narrow?.22f:.30f));
                        v.Add(center-width);v.Add(center+width);
                        float u=i*.5f;
                        if(narrow)
                        {
                            float x=Mathf.Lerp(.265f,.728f,u);
                            uv.Add(new Vector2(x,.554f));uv.Add(new Vector2(x,.695f));
                        }
                        else
                        {
                            float z=Mathf.Lerp(.42f,.87f,u);
                            uv.Add(new Vector2(.019f,z));uv.Add(new Vector2(.249f,z));
                        }
                    }
                    int n=v.Count-6;
                    for(int i=0;i<2;i++){int k=n+i*2;tris.AddRange(new[]{k,k+1,k+2,k+1,k+3,k+2});}
                }
                birchLitterMeshes[a,q]=WoodlandMesh("Alderbreak fallen leaves "+season+(q==1?" economy":""),v,tris,false,uv);
            }
            birchLitter=WoodlandPiece(reedwaterRoot,"Seasonal birch ground litter",birchLitterMeshes[0,0],
                art.WoodlandDetail("WoodlandFallenLeaf"),Vector3.zero,Vector3.one,shadow:false);
            birchLitterFilter=birchLitter.GetComponent<MeshFilter>();
            birchLitter.gameObject.SetActive(false);
        }
        void UpdateBirchLitter()
        {
            if(!birchLitter)return;
            var season=game.CalendarDate.Season;
            bool show=BirchLitterAppearance.Shows(season);
            if(birchLitter.gameObject.activeSelf!=show)birchLitter.gameObject.SetActive(show);
            if(!show)return;
            var desired=birchLitterMeshes[season==CountySeason.Autumn?0:1,economy?1:0];
            if(birchLitterFilter.sharedMesh!=desired)birchLitterFilter.sharedMesh=desired;
        }
    }
}
