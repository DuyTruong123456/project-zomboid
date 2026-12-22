using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Greywood;

public static class MacBuild
{
    const string Scene="Assets/_Project/Scenes/Greywood.unity";
    const string Settings="Assets/_Project/Settings/";

    [MenuItem("Greywood/Test expedition")]
    public static void Test()
    {
        Checks.Run();
        var run=new Expedition{scares=false};
        run.enemies.Clear();
        void Walk(int direction,int frames)
        {
            for(int i=0;i<frames;i++) run.Step(direction,-direction,false,false,false,1f/60);
        }
        void Use() => run.Step(0,0,false,false,true,1f/60);
        void Check(bool value,string message)
        {
            if(!value) throw new Exception(message+" at "+run.X+", "+run.Z);
        }
        Walk(1,100);
        Check(run.AtDoor && run.X<3.7f,"Closed door");
        Use();
        Walk(1,8);
        Use();
        Check(run.Open,"Occupancy guard");
        Walk(1,190);
        Check(run.AtKit && run.X<13.2f,"Counter");
        Use();
        Check(run.Kit,"Pickup");
        Walk(-1,194);
        Check(run.Home && run.AtDoor,"Return");
        Use();
        Check(run.Done,"Shelter");
        run.Barricade();
        Check(run.boards==2,"Board");
        run.X=-1.7f; run.Z=1.8f;
        run.Consume(Item.Water);
        run.Sleep();
        Check(run.day==2 && run.rested && run.boards==1,"Sleep damage");
        run.Loot(0); run.Populate();
        var file=System.IO.Path.GetTempFileName();
        try
        {
            Check(SaveSlots.Write(file,run),"Save");
            var loaded=SaveSlots.Read(file);
            Check(loaded!=null && loaded.day==2 && loaded.bag.Count(Item.Axe)==1 &&
                loaded.boards==1 && loaded.enemies.Count==run.enemies.Count && loaded.collected[0]>0 &&
                loaded.X==run.X && loaded.minutes==run.minutes && loaded.Kit,"Restore");
            run.hardcore=true; run.health=0;
            Check(SaveSlots.Write(file,run) && SaveSlots.Read(file)==null,"Hardcore death");
            System.IO.File.WriteAllText(file,"invalid");
            Check(SaveSlots.Read(file)==null,"Invalid save");
        }
        finally { System.IO.File.Delete(file); }
        Debug.Log("Greywood systems and save round trip passed");
    }

    [MenuItem("Greywood/Build Mac")]
    public static void Build()
    {
        Test();
        PlayerSettings.productName="Greywood Silent County";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"com.Greywood.After-the-Fall");
        PlayerSettings.companyName="Greywood";
        GameIcon.Apply(UnityEditor.Build.NamedBuildTarget.Standalone);
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=800;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.SetArchitecture(UnityEditor.Build.NamedBuildTarget.Standalone,1);
        var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Settings+"Dusk.asset");
        if(!pipeline)
        {
            var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer,Settings+"Renderer.asset");
            pipeline=UniversalRenderPipelineAsset.Create(renderer);
            pipeline.shadowDistance=60;
            AssetDatabase.CreateAsset(pipeline,Settings+"Dusk.asset");
        }
        GraphicsSettings.defaultRenderPipeline=pipeline;
        QualitySettings.renderPipeline=pipeline;
        if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene))
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var bootstrap=new GameObject("Greywood").AddComponent<GameBootstrapper>();
            var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat,Settings+"Paint.mat");
            bootstrap.surface=mat;
            EditorSceneManager.SaveScene(scene,Scene);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        AssetDatabase.SaveAssets();
        var output=Environment.GetEnvironmentVariable("GREYWOOD_MAC_BUILD_PATH");
        var report=BuildPipeline.BuildPlayer(new[]{Scene},string.IsNullOrWhiteSpace(output)?"Builds/Greywood Silent County.app":output,
            BuildTarget.StandaloneOSX,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception(report.summary.result.ToString());
    }
}
