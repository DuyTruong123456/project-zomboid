using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly List<RoadVergeSpot> vergePlan=new(VergeGrowthAppearance.FullCap);
        readonly List<Vector3> vergeVertices=new(VergeGrowthAppearance.MaxVertices);
        readonly List<Vector3> vergeNormals=new(VergeGrowthAppearance.MaxVertices);
        readonly List<Vector2> vergeUv=new(VergeGrowthAppearance.MaxVertices);
        readonly List<int> vergeTriangles=new(VergeGrowthAppearance.MaxVertices*3/2);
        Mesh vergeMesh;
        MeshRenderer vergeRenderer;
        int vergeDay=-1,vergeCalendar=-1,vergeStage=-1;
        CountySeason vergeSeason;
        bool vergeEconomy;
        int vergeBuildRevision;

        void UpdateVergeGrowth(bool moved)
        {
            if(!terrainRoot)return;
            int d=game.day,calendar=game.CalendarOffset;
            bool quality=economy!=vergeEconomy;
            if(!moved&&!quality&&d==vergeDay&&calendar==vergeCalendar)return;
            int stage=VergeGrowthAppearance.Stage(d);var season=game.CalendarDate.Season;
            bool change=stage!=vergeStage||season!=vergeSeason||quality;
            vergeDay=d;vergeCalendar=calendar;vergeStage=stage;vergeSeason=season;vergeEconomy=economy;
            if(stage==0)
            {
                if(vergeRenderer&&vergeRenderer.gameObject.activeSelf)vergeRenderer.gameObject.SetActive(false);
                vergePlan.Clear();return;
            }
            if(!moved&&!change)return;
            VergeGrowthAppearance.Fill(vergePlan,game.parcels,game.X,game.Z,economy);
            if(vergePlan.Count==0)
            {
                if(vergeRenderer)vergeRenderer.gameObject.SetActive(false);
                return;
            }
            if(!vergeRenderer)
            {
                var obj=new GameObject("Living outer curb cracks");
                obj.transform.SetParent(terrainRoot,false);
                vergeMesh=new Mesh{name="Shared roadside grass cracks"};vergeMesh.MarkDynamic();
                obj.AddComponent<MeshFilter>().sharedMesh=vergeMesh;
                vergeRenderer=obj.AddComponent<MeshRenderer>();vergeRenderer.shadowCastingMode=ShadowCastingMode.Off;
                vergeRenderer.receiveShadows=true;
            }
            if(change||!vergeRenderer.sharedMaterial)vergeRenderer.sharedMaterial=art.VergeGrowthFinish(season);
            vergeRenderer.gameObject.SetActive(true);
            vergeVertices.Clear();vergeNormals.Clear();vergeUv.Clear();vergeTriangles.Clear();
            float height=VergeGrowthAppearance.Height(stage,season);
            int shoots=VergeGrowthAppearance.Tufts(stage,season);
            foreach(var s in vergePlan)
            {
                float R(int key)=>StreetTracePlanner.Sample(s.Id,key);
                var forward=s.Vertical?Vector3.forward:Vector3.right;
                var lateral=s.Vertical?Vector3.right:Vector3.forward;
                for(int i=0;i<shoots;i++)
                {
                    float step=i switch {0=>0,1=>.145f,2=>-.17f,_=>.31f};
                    var foot=new Vector3(s.X,s.CurbTop-.001f,s.Z)+forward*step+lateral*((R(70+i)-.5f)*.027f);
                    float h=height*(.84f+R(31+i)*.29f);
                    float half=(stage==1?.069f:stage==2?.085f:.097f)*(.83f+R(41+i)*.17f);
                    float angle=R(11+i)*180;
                    int cardCount=economy?1:2;
                    for(int card=0;card<cardCount;card++)
                    {
                        var right=Quaternion.Euler(0,angle+card*88,0)*Vector3.right*half;
                        var bend=forward*((R(58+i)-.5f)*.084f);
                        float u=(R(93+i)>.48f?.5f:0)+.010f;
                        int at=vergeVertices.Count;
                        vergeVertices.Add(foot-right);vergeVertices.Add(foot+right);
                        vergeVertices.Add(foot+right+bend+Vector3.up*h);vergeVertices.Add(foot-right+bend+Vector3.up*h);
                        vergeUv.Add(new Vector2(u,.012f));vergeUv.Add(new Vector2(u+.48f,.012f));
                        vergeUv.Add(new Vector2(u+.48f,.988f));vergeUv.Add(new Vector2(u,.988f));
                        // Lit card normals point toward open sky, not at the
                        // player or the clock; no per-frame motion or flicker.
                        for(int n=0;n<4;n++)vergeNormals.Add(Vector3.up);
                        vergeTriangles.Add(at);vergeTriangles.Add(at+1);vergeTriangles.Add(at+2);
                        vergeTriangles.Add(at);vergeTriangles.Add(at+2);vergeTriangles.Add(at+3);
                    }
                }
            }
            vergeMesh.Clear(false);vergeMesh.SetVertices(vergeVertices);vergeMesh.SetUVs(0,vergeUv);
            vergeMesh.SetNormals(vergeNormals);vergeMesh.SetTriangles(vergeTriangles,0,true);
            vergeBuildRevision++;
        }
        void ClearVergeGrowth()
        {
            if(vergeRenderer)vergeRenderer.gameObject.SetActive(false);
            vergePlan.Clear();vergeDay=vergeStage=-1;
        }
        void FreeVergeGrowth()
        {
            ClearVergeGrowth();if(vergeMesh)Destroy(vergeMesh);
        }
    }
}
