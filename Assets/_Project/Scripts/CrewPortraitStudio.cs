using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Camera crewPortraitCamera;
        Light[] crewPortraitLights;
        VolumeProfile crewPortraitGrade;
        RenderTexture crewPortraitTarget;
        Dictionary<GameObject,int> crewPortraitLayers;
        readonly int[] crewPhotoRequests=new int[Resident.Names.Length];
        int crewPhotoGeneration=1;
        bool crewPhotoBusy;
        void PrepareCrewPortraitStudio()
        {
            if(crewPortraitCamera)return;
            var lens=crewPortraitCamera=new GameObject("Crew portrait studio").AddComponent<Camera>();
            lens.enabled=false;lens.orthographic=true;lens.cullingMask=CrewPortraitAppearance.LightMask;
            lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=Tint(0x35413e);
            lens.nearClipPlane=.05f;lens.farClipPlane=8;lens.allowHDR=true;lens.allowMSAA=false;
            var data=lens.GetUniversalAdditionalCameraData();
            // Local camera lighting only: world shadows and world volume grade
            // remain untouched. Preserve real geometry/materials and world sun.
            data.renderShadows=false;data.renderPostProcessing=true;
            data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.volumeLayerMask=CrewPortraitAppearance.LightMask;
            var stage=new GameObject("Crew portrait color grade");stage.layer=CrewPortraitAppearance.Layer;
            stage.transform.SetParent(lens.transform,false);
            var volume=stage.AddComponent<Volume>();volume.isGlobal=true;
            crewPortraitGrade=ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile=crewPortraitGrade;
            var grade=crewPortraitGrade.Add<ColorAdjustments>();
            grade.contrast.Override(PortraitLightBalance.CrewContrast);grade.saturation.Override(PortraitLightBalance.CrewSaturation);grade.postExposure.Override(PortraitLightBalance.CrewExposure);
            crewPortraitGrade.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            crewPortraitLights=new[]{
                CrewLight("Warm key",new Vector3(-.95f,.68f,.78f),0xffe7d1,PortraitLightBalance.CrewKey),
                CrewLight("Low neutral fill",new Vector3(PortraitLightBalance.CrewFillX,PortraitLightBalance.CrewFillY,PortraitLightBalance.CrewFillZ),0xe0e7ed,PortraitLightBalance.CrewFill),
                CrewLight("Soft rim",new Vector3(.65f,.78f,3.05f),0xe3decb,PortraitLightBalance.CrewRim)
            };
        }
        Light CrewLight(string label,Vector3 position,int color,float intensity)
        {
            var obj=new GameObject("Crew studio • "+label);obj.layer=CrewPortraitAppearance.Layer;
            obj.transform.SetParent(crewPortraitCamera.transform,false);obj.transform.localPosition=position;
            obj.transform.localRotation=Quaternion.LookRotation(new Vector3(0,.035f,2.2f)-position,Vector3.up);
            var l=obj.AddComponent<Light>();l.type=LightType.Spot;l.enabled=false;
            l.cullingMask=CrewPortraitAppearance.LightMask;l.range=5;l.spotAngle=76;l.innerSpotAngle=45;
            l.color=Tint(color);l.intensity=intensity;l.shadows=LightShadows.None;l.renderMode=LightRenderMode.ForcePixel;
            return l;
        }
        void SetCrewPortraitLights(bool active)
        {
            if(crewPortraitLights==null)return;
            foreach(var l in crewPortraitLights)if(l)l.enabled=active;
        }
        void StopCrewPhotoPresentation()
        {
            if(crewPortraitCamera){crewPortraitCamera.enabled=false;crewPortraitCamera.targetTexture=null;}
            SetCrewPortraitLights(false);
            if(crewPortraitLayers!=null)
            {
                foreach(var pair in crewPortraitLayers)if(pair.Key)pair.Key.layer=pair.Value;
                crewPortraitLayers=null;
            }
        }
        IEnumerator FacePhoto(int index,ResidentView actor)
        {
            int generation=crewPhotoGeneration;crewPhotoRequests[index]=generation;
            while(crewPhotoBusy&&generation==crewPhotoGeneration)yield return null;
            if(generation!=crewPhotoGeneration)yield break;
            crewPhotoBusy=true;
            try
            {
                // Capture outside the world Update call, one actual actor at
                // a time. Never create a visible extra camera before framing.
                yield return null;
                if(generation!=crewPhotoGeneration||faces[index]||!actor.PortraitVisible)yield break;
                // Newly blinking faces wait for a naturally open frame; no
                // forced expression or gameplay pose is applied for headshots.
                for(int frames=0;frames<18&&actor.HealthyBlinkWeight>.15f;frames++)
                {
                    yield return null;
                    if(generation!=crewPhotoGeneration||!actor.PortraitVisible)yield break;
                }
                if(actor.HealthyBlinkWeight>.15f)yield break;
                PrepareCrewPortraitStudio();
                var lens=crewPortraitCamera;
                var size=CrewPortraitAppearance.Width(economy,Application.isMobilePlatform);
                crewPortraitTarget=new RenderTexture(size,size*11/8,24,RenderTextureFormat.ARGB32)
                {name="Actual resident portrait "+index,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,useMipMap=false};
                if(!crewPortraitTarget.Create())yield break;
                lens.orthographicSize=CrewPortraitAppearance.HeadSize(actor.PortraitHelmetVisible);
                crewPortraitLayers=actor.FramePortrait(lens,CrewPortraitAppearance.Layer,captureLayers:true,faceDetail:true,
                    faceAngle:CrewPortraitAppearance.Orbit(actor.ActiveHair,actor.Identity,actor.PortraitHelmetVisible));
                SetCrewPortraitLights(true);
                // URP's supported one-camera render restores the real actor
                // layers and disables studio lights before ordinary rendering.
                // Fallback uses the original one-frame mechanism, serialized.
                var request=new UniversalRenderPipeline.SingleCameraRequest{destination=crewPortraitTarget};
                if(RenderPipeline.SupportsRenderRequest(lens,request))RenderPipeline.SubmitRenderRequest(lens,request);
                else
                {
                    lens.targetTexture=crewPortraitTarget;lens.enabled=true;
                    yield return new WaitForEndOfFrame();
                }
                if(generation==crewPhotoGeneration&&crewPortraitTarget)
                {
                    faces[index]=crewPortraitTarget;crewPortraitTarget=null;
                }
            }
            finally
            {
                StopCrewPhotoPresentation();
                if(crewPortraitTarget){crewPortraitTarget.Release();Destroy(crewPortraitTarget);crewPortraitTarget=null;}
                crewPhotoBusy=false;
                if(generation==crewPhotoGeneration)crewPhotoRequests[index]=0;
            }
        }
        void ClearCrewPortraits()
        {
            crewPhotoGeneration++;
            StopCrewPhotoPresentation();
            if(crewPortraitTarget){crewPortraitTarget.Release();Destroy(crewPortraitTarget);crewPortraitTarget=null;}
            for(int i=0;i<faces.Length;i++)
            {
                if(faces[i]){faces[i].Release();Destroy(faces[i]);faces[i]=null;}
                crewPhotoRequests[i]=0;
            }
        }
        void ReleaseCrewPortraitStudio()
        {
            ClearCrewPortraits();
            if(crewPortraitGrade)Destroy(crewPortraitGrade);
            if(crewPortraitCamera)Destroy(crewPortraitCamera.gameObject);
        }
    }
}
