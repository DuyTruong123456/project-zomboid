using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class AndroidBuild
{
    public static void Build()
    {
        MacBuild.Test();
        PlayerSettings.productName="Greywood Silent County";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.greywood.afterthefall");
        GameIcon.Apply(NamedBuildTarget.Android);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/_Project/Scenes/Greywood.unity"},
            "Builds/Greywood.apk",BuildTarget.Android,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception(report.summary.result.ToString());
    }
}
