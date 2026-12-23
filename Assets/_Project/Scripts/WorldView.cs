using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Light sun,torch,flash,localGlow;
        static float FloorElevation(int id)=>id==0?0:id is Parcel.Crypt or Parcel.CinderBunker?-2.8f:2.8f;
        float Elevation=>FloorElevation(game.level);
        float FloorHeight=>game.WalkingStairs?game.StairHeight:game.climb>0?Mathf.Lerp(Elevation,FloorElevation(game.fromLevel),game.climb):Elevation;
        float roomShade=1;
        Downpour weather;
        VolumeProfile grading;
        ResidentView survivor;
        readonly List<ResidentView> walkers=new();
        bool economy;
        float attackTime,gunTime,clock,reloadTime;
        Vector3 attackDirection;
        void PrepareWorld()
        {
            art=new ArtLibrary(surface);
            catalog=Resources.Load<ItemCatalog>("Art/Catalog");
            // The interaction cue is not a flashlight or scene light.
            // Keep the original warmth/readable UI without clipping nearby
            // porcelain, appliances and player apparel into bright white.
            highlight=Bulb("Focus",Vector3.zero,Tint(0xffc66b),2.05f,.34f);
            weather=new Downpour();
            sounds=new Soundscape();
            sounds.Attach(game);
            RenderSettings.ambientMode=AmbientMode.Trilight;
            sun=new GameObject("Low sun").AddComponent<Light>();
            sun.type=LightType.Directional;
            sun.shadowBias=.35f;
            sun.shadowNormalBias=.32f;
            sun.shadowStrength=.91f;
            sun.shadowCustomResolution=4096;
            localGlow=Bulb("Night adaptation",Vector3.zero,Tint(0xc2d5f7),8.7f,0);
            torch=Bulb("Pocket light",Vector3.zero,Tint(0xffe1b1),13,0);
            torch.type=LightType.Spot;
            torch.spotAngle=54;
            torch.innerSpotAngle=28;
            torch.shadows=LightShadows.Soft;
            torch.shadowStrength=.95f;torch.shadowBias=.13f;torch.shadowNormalBias=.18f;
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.ExponentialSquared;
            flash=Bulb("Muzzle",Vector3.zero,Tint(0xffb849),4,0);
#if UNITY_IOS && !UNITY_EDITOR
            // A Metal simulator can return a single-sample target for a 2x request.
            // Keep URP's post-process SMAA and match the camera to that target.
            view.allowMSAA=false;
            if(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline)
                pipeline.msaaSampleCount=1;
#endif
            var cameraData=view.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing=true;
            cameraData.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            var volume=view.gameObject.AddComponent<Volume>();
            volume.isGlobal=true;
            grading=ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile=grading;
            var grade=grading.Add<ColorAdjustments>();
            grade.contrast.Override(6);
            grade.saturation.Override(-14);
            grade.postExposure.Override(.22f);
            var vignette=grading.Add<Vignette>();
            vignette.intensity.Override(.32f); vignette.smoothness.Override(.56f);
            var bloom=grading.Add<Bloom>();
            bloom.threshold.Override(.9f); bloom.intensity.Override(.27f);
            grading.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            Landscape(); Shelter(); Clinic(); Stores();
            survivor=new ResidentView(art,0,0);
            economy=smoke?false:PlayerPrefs.GetInt("low",Application.isMobilePlatform?1:0)!=0;
            sounds.Volume=smoke?.52f:PlayerPrefs.GetFloat("volume",.52f);
            Quality();
        }
        bool worldResourcesReleased;
        void OnDestroy()
        {
            Application.wantsToQuit-=AllowMacQuit;
            ReleaseWorldResources();
        }
        void ReleaseWorldResources()
        {
            if(worldResourcesReleased)return;
            worldResourcesReleased=true;
            survivor?.Release();
            foreach(var actor in walkers)actor?.Release();
            foreach(var rig in zooRigs.Values)if(rig.root)Destroy(rig.root.gameObject);
            FreeWildlifeDetail();
            ReleaseCrewPortraitStudio();
            ReleasePortraitStudio();
            if(portraitCamera)Destroy(portraitCamera.gameObject);if(portrait)Destroy(portrait);
            foreach(var m in tileFinish)if(m){Destroy(m.mainTexture);Destroy(m);}
            FreeFittedWheels();FreeWillowPlayground();FreeGasStation();FreeVergeGrowth();FreeRegionalRoadShoulders();FreeStreetIntersections();foreach(var mat in finishes.Values)Destroy(mat);
            FreeGeneratorServices();if(collectorFunnelMesh)Destroy(collectorFunnelMesh);ReleaseMilitaryPerimeter();
            foreach(var fx in plumes)fx?.Release();
            if(embers)Destroy(embers);
            foreach(var rig in rigs.Values)foreach(var mesh in rig.meshes)Destroy(mesh);
            Destroy(fabric);Destroy(disc);Destroy(shade);art?.Release();
            weather?.Release();groundMist?.Release();FreeReedwater();
            FreeBlazeAftermath();FreeApocalypse();FreeAftermath();FreeBloodTraces();FreeCombatImpactVisuals();FreeMudTracks();FreeGutterRunoff();sounds?.Release();
            if(grading) Destroy(grading);
        }
        void Quality()
        {
            torch.shadows=economy?LightShadows.Hard:LightShadows.Soft;
            sun.shadows=economy?LightShadows.None:LightShadows.Soft;
            Application.targetFrameRate=economy?30:60;
            QualitySettings.vSyncCount=prefs.vsync?1:0;
            if(!smoke)PlayerPrefs.SetInt("low",economy?1:0);
        }
        Vector3 Footing(float x,float z)
        {
            float dx=Mathf.Abs(x-8);
            float y=dx<2.44f?0:dx<3.91f?.036f:-.102f;
            if(Mathf.Abs(x-16*Mathf.Round(x/16))<4.1f && Mathf.Abs(z-14*Mathf.Round(z/14))<4.1f)
                y=.054f;
            if(Mathf.Abs(x)<1.75f && Mathf.Abs(z)<1.29f) y=.08f;
            if(Mathf.Abs(x+16)<1.9f && Mathf.Abs(z+14)<1.37f) y=.08f;
            if(Mathf.Abs(x)>26 || Mathf.Abs(z)>25)
            {
                float road=County.StreetDistance(x,z);
                y=road<2.5f?0:road<3.91f?.04f:-.09f;
                foreach(var c in chunks.Values) if(c.parcel.Contains(x,z)) {y=.054f;break;}
            }
            if(game.level==0 && Reedwater.Pier(x,z))y=.068f;
            return new Vector3(x,y+Elevation,z);
        }
        void RenderWorld()
        {
            float dt=Mathf.Min(.05f,Time.deltaTime);
            if(terrainRoot)terrainRoot.gameObject.SetActive(FloorHeight>=0);
            StreamCounty(dt);DrawCommunity(dt);RoadScene(dt);FireScene();DrawZooAnimals(dt);DrawThrownScrap();DrawSignalCharge();DrawBloodTraces();DrawMudTracks();DrawCrows();
            bool roadCenterMoved=(lastRoadCenter-new Vector2(game.X,game.Z)).sqrMagnitude>16;
            if(roadCenterMoved)
            {
                lastRoadCenter=new Vector2(game.X,game.Z);
                foreach(var street in streets)
                {
                    var p=street.position;
                    street.gameObject.SetActive(game.Range(p.x,p.z)<46);
                }
                foreach(var junction in junctions){var p=junction.position;junction.gameObject.SetActive(game.Range(p.x,p.z)<46);}
            }
            if(roadCenterMoved || streetTraceEconomy!=economy)RefreshStreetTraces();
            UpdateVergeGrowth(roadCenterMoved);UpdateRegionalRoadShoulders(roadCenterMoved);
            art.StreetWeather(StreetWeatherAppearance.Condition(game),economy||prefs.quietCamera);
            art.GroundFrostWeather(CountyFrostAppearance.Condition(game));
            float daylight=Mathf.SmoothStep(0,1,Mathf.Min((game.minutes-300)/60,(1140-game.minutes)/60));
            sun.transform.rotation=Quaternion.Euler(Mathf.Lerp(8,54,Mathf.Clamp01(1-Mathf.Abs(game.minutes-750)/500)), -36+game.minutes*.055f,0);
            sun.intensity=Mathf.Lerp(.075f,game.Raining?.77f:1.46f,daylight);
            bool powered=game.inside==null || game.inside.Power;
            roomShade=Mathf.MoveTowards(roomShade,game.Indoors?(powered?.58f:.24f):1,dt*2);
            sun.intensity*=roomShade;
            var actor=Footing(game.X,game.Z);
            if(game.WalkingStairs)actor=new Vector3(game.X,FloorHeight+.054f,game.Z);
            else if(game.climb>0)actor=new Vector3(game.CameraX,FloorHeight+.054f,game.CameraZ);
            localGlow.transform.position=actor+Vector3.up*4.48f;
            localGlow.type=LightType.Spot;
            localGlow.spotAngle=137;localGlow.innerSpotAngle=102;
            localGlow.transform.rotation=Quaternion.Euler(90,0,0);
            localGlow.intensity=Mathf.MoveTowards(localGlow.intensity,(1-daylight)*(game.Indoors?42f:54f)+.64f*(1-roomShade),dt*157);
            localGlow.range=game.Indoors?9f:11f;
            localGlow.enabled=localGlow.intensity>.001f;
            sun.color=Color.Lerp(Tint(0x6d82b0),Tint(game.Raining?0xc3cfe0:0xffdeb2),daylight);
            RenderSettings.ambientSkyColor=Color.Lerp(Tint(0x3b4963),Tint(0xc1cee0),daylight);
            RenderSettings.ambientEquatorColor=Color.Lerp(Tint(0x253147),Tint(0xa6aaa9),daylight);
            RenderSettings.ambientGroundColor=Color.Lerp(Tint(0x0e131d),Tint(0x6a5645),daylight);
            RenderSettings.fogColor=Color.Lerp(Color.Lerp(Tint(0x05070b),Tint(game.Raining?0x8b979c:0xb7c0b4),daylight),Tint(0xadc4c1),game.Mist*.62f);
            RenderSettings.fogDensity=Mathf.Lerp(game.inside!=null&&!powered?.019f:.015f,game.Raining?.009f:.002f,daylight)+.011f*game.Mist;
            view.backgroundColor=Color.Lerp(Tint(0x05070b),Tint(0x283738),daylight);
            foreach(var l in streetLights)
            {
                l.enabled=daylight<.92f && game.Range(l.transform.position.x,l.transform.position.z)<18;
                l.intensity=(1-daylight)*11;
                l.range=9;
            }
            art.LightLamps(1-daylight);ReedwaterScene(daylight);
            weather.SetViewDirection(view.transform.forward);weather.Tick(game,clock,economy);DrawGroundMist();
            bool lit=game.flashlight && game.battery>0;
            torch.enabled=lit || torch.intensity>.03f;
            float flicker=game.battery<18?(.72f+.28f*Mathf.Abs(Mathf.Sin(clock*17))):1;
            torch.intensity=Mathf.MoveTowards(torch.intensity,lit?(game.gear[8]>0?110f:80f)*flicker:0,dt*265);
            var beam=aiming?AimDirection:(attackTime>0 || gunTime>0) && attackDirection.sqrMagnitude>.01f?attackDirection.normalized:new Vector3(game.FaceX,0,game.FaceZ);
            float limit=(game.gear[8]>0?16:13)*(1-.18f*game.Mist);
            if(torch.enabled)
            {
                float free=game.BeamRange(beam.x,beam.z,limit);
                torch.range=Mathf.Min(limit,free+1.35f);
            }
            torch.transform.position=actor+Vector3.up*1.42f+beam*.22f;
            var aim=beam-Vector3.up*.18f;
            if(aim.sqrMagnitude>.01f)torch.transform.rotation=Quaternion.LookRotation(aim.normalized,Vector3.up);

            flash.intensity=reloadTime<=0 && gunTime>.655f?14*prefs.flash:0;
            openness=Mathf.MoveTowards(openness,game.Open?1:0,dt*4.6f);
            hinge.localRotation=Quaternion.Euler(0,Mathf.SmoothStep(0,-102,openness),0);
            // Cut away the foreground doorway when it obscures the survivor.
            float edge=4-game.X;
            bool behind=edge>0 && edge<1.7f && Mathf.Abs(game.Z-edge)<1.17f;
            float lower=Mathf.MoveTowards(jamb.position.y-.04f,behind?-1.66f:0,dt*13);
            jamb.position=new Vector3(4,.04f+lower,0);
            hinge.position=new Vector3(4,lower*(1-openness),.9f);
            plank.position=new Vector3(4.22f,1.11f+lower*.44f,0);
            plank.gameObject.SetActive(game.boards>0);
            bool homeView=game.shelter.Contains(game.X,game.Z) || game.Open && game.Range(4,0)<3;
            homeRoof.gameObject.SetActive(!homeView);
            paraffin.enabled=homeView;
            bool clinicView=Mathf.Abs(game.X-16)<4.45f && Mathf.Abs(game.Z)<4.35f || game.Range(13,0)<3;
            clinicRoof.gameObject.SetActive(!clinicView);
            kit.gameObject.SetActive(!game.Kit && clinicView);
            if(supplies!=null) for(int i=0;i<supplies.Length;i++)
                if(supplies[i]) supplies[i].gameObject.SetActive(false);
            bool seat=game.driver!=0;
            bool transit=game.boarding!=0 && game.doorCar!=null;
            if(transit)
            {
                var car=game.doorCar;
                float f=game.boarding>0?1-game.boarding/.65f:1+game.boarding/.65f;
                var sill=Footing(car.AtX(game.doorSide*(car.Spec.width*.5f+.32f),.36f),car.AtZ(game.doorSide*(car.Spec.width*.5f+.32f),.36f));
                actor=Vector3.Lerp(Footing(game.doorX,game.doorZ),sill,Mathf.SmoothStep(0,1,f*1.9f));
                actor=Vector3.Lerp(actor,Footing(car.x,car.z),Mathf.SmoothStep(0,1,(f-.53f)*2));
                seat=f>.78f;
            }
            survivor.UpdatePlayerCondition(game.wetness,game.mudBootSteps,game.playerGrime);
            if(seat)survivor.Hide();
            else survivor.Tick(actor,dt,transit||controls.Crouch||touchCrouch||(game.ForestBusy&&!game.OrchardGathering),game.health<=0,
                game.damageFlash,Swing,game.FirearmDrawn || gunTime>0,game.Primary==Item.Axe,
                game.searching!=null?new Vector3(game.searching.X-game.X,0,game.searching.Z-game.Z):
                game.ForestBusy?new Vector3(game.ForestTarget().x-game.X,0,game.ForestTarget().z-game.Z):
                attackTime>0||gunTime>0?attackDirection:aiming?AimDirection:Vector3.zero,0,game,reloadTime/.82f,wardrobePreview:characterPreviewOpen&&!inRun);
            DrawFishingVisual();DrawMerchant(dt);flash.transform.position=survivor.Muzzle;
            while(walkers.Count<game.enemies.Count)walkers.Add(null);
            for(int i=0;i<walkers.Count;i++)
            {
                if(i>=game.enemies.Count) { walkers[i]?.Cull(dt); continue; }
                var e=game.enemies[i];
                if(e.zooAnimal!=0 || game.Range(e.x,e.z)>21 || !(game.SeeStairAgent(e.stair) || !e.stair.InFlight && e.level==game.level && game.VisibleAt(e.x,e.z))) { walkers[i]?.Cull(dt);continue; }
                int kind=e.brute?3:e.crawler?4:e.runner?2:1;
                if(walkers[i]!=null && (walkers[i].Identity!=e.id || walkers[i].Armored!=e.armored || walkers[i].Firefighter!=e.firefighter || walkers[i].Variant!=e.variant || walkers[i].Type!=kind && !walkers[i].ChangedGait(e))){walkers[i].Release();walkers[i]=null;}
                walkers[i]??=new ResidentView(art,kind,e.id,e.armored,e.firefighter,e.variant);
                if(e.FieldSearch)e.EnsureGaze();
                var dir=e.feeding!=FeedingPhase.None?new Vector3(e.feedingX-e.x,0,e.feedingZ-e.z):
                    e.intent==Intent.Hunt?new Vector3(e.tx-e.x,0,e.tz-e.z):
                    e.FieldSearch?new Vector3(e.gazeX,0,e.gazeZ):Vector3.zero;
                if(e.stair.Active)
                {
                    var heading=game.StairAgentHeading(e.stair,e.x,e.z);
                    dir=new Vector3(heading.x,0,heading.z);
                }
                float anticipation=e.BiteWind;
                float lunge=e.breachSwing>0?Mathf.Sin(Mathf.Clamp01(e.breachSwing/.48f)*Mathf.PI):e.breachInterest>0?0:e.wind>0?1-e.wind/anticipation:Mathf.Clamp01((e.cooldown-.94f)/.42f);
                Vector3 feet=e.stair.InFlight?new Vector3(e.x,game.AgentStairHeight(e.stair)+.054f,e.z):Footing(e.x,e.z);
                walkers[i].Tick(feet,dt,false,e.hp<=0,Mathf.Max(e.stagger,e.ShadeShield?e.shadeRecoil*.4f:0),0,false,false,dir,
                    lunge,game,0,e.zone,null,e);
                walkers[i].ApplyAftermathDetail(CurrentGore);
            }
            DrawAftermath();
            DrawCombatImpactVisuals(dt);
            foreach(var m in masks)
            {
                var p=m.position;
                bool alongZ=Mathf.Abs(m.right.z)>.5f;
                float x=p.x-game.X,z=p.z-game.Z;
                float distance=alongZ?x:-z;
                bool cut=distance>0 && distance<2.85f && Mathf.Abs(x+z)<4.42f;
                p.y=Mathf.MoveTowards(p.y,cut?-2.35f:.05f,dt*15);m.position=p;
            }
            for(int i=0;i<foliage.Count;i++)
            {
                var plant=foliage[i];var p=plant.position;
                bool visible=game.Range(p.x,p.z)<(economy?12:20) && !(p.x>=-12 && p.x<=-5 && Mathf.Abs(p.z)<8.1f || Mathf.Abs(p.x)<1 && Mathf.Abs(p.z+6)<1);
                if(visible && game.camp.claimed)
                {
                    foreach(var s in game.camp.sites)if(s.Bounds.Overlaps(p.x,p.z)){visible=false;break;}
                    foreach(var b in game.outposts)foreach(var s in b.sites)if(s.Bounds.Overlaps(p.x,p.z)){visible=false;break;}
                }
                if(plant.gameObject.activeSelf!=visible) plant.gameObject.SetActive(visible);
                if(visible && !economy) plant.localRotation=Quaternion.Euler(0,i*117f,Mathf.Sin(clock*1.7f+i)*2.7f);
            }
            if(!prefs.quietCamera && game.shock>0) view.transform.position+=view.transform.right*(Mathf.Sin(clock*54)*game.shock*.13f);
        }
    }
}
