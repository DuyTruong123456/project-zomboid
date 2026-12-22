using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class AppleBuild
{
    public static void Simulator()=>Export(true);
    public static void Device()=>Export(false);
    static void Export(bool simulator)
    {
        MacBuild.Test();
        PlayerSettings.productName="Greywood Silent County";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,"com.greywood.afterthefall");
        GameIcon.Apply(NamedBuildTarget.iOS);
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.iOS.sdkVersion=simulator?iOSSdkVersion.SimulatorSDK:iOSSdkVersion.DeviceSDK;
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/_Project/Scenes/Greywood.unity"},
            simulator?"Builds/iOSSimulator":"Builds/iOS",BuildTarget.iOS,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception(report.summary.result.ToString());
    }
}
