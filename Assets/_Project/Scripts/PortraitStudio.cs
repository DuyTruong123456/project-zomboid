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
            grade.contrast.Override(PortraitLightBalance.FullContrast);grade.saturation.Override(PortraitLightBalance.FullSaturation);grade.postExposure.Override(PortraitLightBalance.FullExposure);
            portraitStudioGrade.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            portraitStudioLights=new[]{
                PortraitLight("Warm key",new Vector3(-1.25f,1.1f,.75f),0xffe6ce,PortraitLightBalance.FullKey),
                PortraitLight("Cool fill",new Vector3(1.20f,.36f,.80f),0xc6d6e8,PortraitLightBalance.FullFill),
                PortraitLight("Rim",new Vector3(.72f,1.05f,3.15f),0xe1dbc9,PortraitLightBalance.FullRim)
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
        // Close face photography uses a modest lower neutral fill, while the
        // existing full outfit and field-record studio remain exactly as before.
        // Independent design switch, no gameplay light/material changes.
        const bool ClosePortraitFillEnabled=true;
        void SetPortraitCloseFill(bool closeFace)
        {
            if(portraitStudioLights==null||portraitStudioLights.Length<3)return;
            bool fillMode=ClosePortraitFillEnabled&&closeFace;
            var key=portraitStudioLights[0];var fill=portraitStudioLights[1];var rim=portraitStudioLights[2];
            key.intensity=fillMode?PortraitLightBalance.CloseKey:PortraitLightBalance.FullKey;
            fill.intensity=fillMode?PortraitLightBalance.CloseFill:PortraitLightBalance.FullFill;
            fill.color=Tint(fillMode?PortraitLightBalance.CloseFillColor:0xc6d6e8);
            var at=fillMode?new Vector3(PortraitLightBalance.CloseFillX,PortraitLightBalance.CloseFillY,PortraitLightBalance.CloseFillZ):new Vector3(1.20f,.36f,.80f);
            fill.transform.localPosition=at;
            fill.transform.localRotation=Quaternion.LookRotation(new Vector3(0,.12f,2.3f)-at,Vector3.up);
            rim.intensity=fillMode?PortraitLightBalance.CloseRim:PortraitLightBalance.FullRim;
            if(portraitStudioGrade&&portraitStudioGrade.TryGet<ColorAdjustments>(out var grade))
            {
                grade.contrast.Override(fillMode?PortraitLightBalance.CloseContrast:PortraitLightBalance.FullContrast);
                grade.saturation.Override(fillMode?PortraitLightBalance.CloseSaturation:PortraitLightBalance.FullSaturation);
                grade.postExposure.Override(fillMode?PortraitLightBalance.CloseExposure:PortraitLightBalance.FullExposure);
            }
        }
        void SetMorganNeckFill()
        {
            if(portraitStudioLights==null||portraitStudioLights.Length<3)return;
            var fill=portraitStudioLights[1];
            var at=new Vector3(PortraitLightBalance.MorganFillX,PortraitLightBalance.MorganFillY,PortraitLightBalance.MorganFillZ);
            fill.transform.localPosition=at;
            fill.transform.localRotation=Quaternion.LookRotation(new Vector3(0,PortraitLightBalance.MorganFillAimY,PortraitLightBalance.MorganFillAimZ)-at,Vector3.up);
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
