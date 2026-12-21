using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // A dedicated, on-demand studio for the **actual** gameplay survivor.
        // The studio is invisible to ordinary world rendering and runs for only
        // the existing portrait capture frame. Economy/mobile retain the old RT.
        const int PortraitLayer=28;
        const int PortraitLightMask=1<<PortraitLayer;
        Light[] portraitStudioLights;
        VolumeProfile portraitStudioGrade;
        int PortraitTargetWidth=>economy||Application.isMobilePlatform?256:512;
        void PreparePortraitStudio()
        {
            portraitCamera.clearFlags=CameraClearFlags.SolidColor;
            portraitCamera.backgroundColor=Tint(0x35413e);
            portraitCamera.nearClipPlane=.05f;portraitCamera.farClipPlane=8;
            portraitCamera.allowHDR=true;portraitCamera.allowMSAA=false;
            var cameraData=portraitCamera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing=true;
            cameraData.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cameraData.volumeLayerMask=PortraitLightMask;
            var stage=new GameObject("Portrait color grade");stage.layer=PortraitLayer;
            stage.transform.SetParent(portraitCamera.transform,false);
            var volume=stage.AddComponent<Volume>();volume.isGlobal=true;
            portraitStudioGrade=ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile=portraitStudioGrade;
            var grade=portraitStudioGrade.Add<ColorAdjustments>();
            grade.contrast.Override(5);grade.saturation.Override(-8);grade.postExposure.Override(-.16f);
            portraitStudioGrade.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            portraitStudioLights=new[]{
                PortraitLight("Warm key",new Vector3(-1.25f,1.1f,.75f),0xffe6ce,2.3f),
                PortraitLight("Cool fill",new Vector3(1.20f,.36f,.80f),0xc6d6e8,1.24f),
                PortraitLight("Rim",new Vector3(.72f,1.05f,3.15f),0xe1dbc9,1.65f)
            };
        }
        Light PortraitLight(string label,Vector3 at,int color,float intensity)
        {
            var obj=new GameObject("Portrait studio • "+label);obj.layer=PortraitLayer;
            obj.transform.SetParent(portraitCamera.transform,false);
            obj.transform.localPosition=at;
            obj.transform.localRotation=Quaternion.LookRotation(new Vector3(0,.12f,2.3f)-at,Vector3.up);
            var light=obj.AddComponent<Light>();light.type=LightType.Spot;
            light.enabled=false;light.cullingMask=PortraitLightMask;
            light.range=5.5f;light.spotAngle=77;light.innerSpotAngle=45;
            light.color=Tint(color);light.intensity=intensity;
            light.shadows=LightShadows.None;light.renderMode=LightRenderMode.ForcePixel;
            return light;
        }
        void EnsurePortraitTarget()
        {
            int width=PortraitTargetWidth;
            if(portrait&&portrait.width==width)return;
            if(portrait){portraitCamera.targetTexture=null;portrait.Release();Destroy(portrait);}
            portrait=new RenderTexture(width,width*11/8,24,RenderTextureFormat.ARGB32)
            { name="Actual survivor studio",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,useMipMap=false };
            portraitCamera.targetTexture=portrait;
        }
        void SetPortraitStudio(bool active)
        {
            if(portraitStudioLights==null)return;
            foreach(var stage in portraitStudioLights)if(stage)stage.enabled=active;
        }
        void ReleasePortraitStudio()
        {
            SetPortraitStudio(false);
            if(portraitStudioGrade)Destroy(portraitStudioGrade);
            if(portrait)portrait.Release();
        }
    }
}
