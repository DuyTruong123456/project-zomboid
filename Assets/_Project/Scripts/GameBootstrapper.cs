using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;

namespace Greywood
{
    public sealed partial class GameBootstrapper : MonoBehaviour
    {
        public Material surface;
        readonly SurvivorInput controls=new SurvivorInput();
        Expedition game=new Expedition();
        public Expedition Current=>game;
        Camera view;
        enum ScreenMode { Menu, Play, Pause, Pack, Map, Death, Replace, Delete, New, Load, Settings, Controls, Credits, Record, Journal, Loot, Camp, Vehicle, Trade, FieldFire, Character }
        ScreenMode mode=ScreenMode.Menu;
        Soundscape sounds;
        int slot=1,selected=-1;
        bool hard,split,storage,touchSprint,touchCrouch,useNext;
        float autoSave;
        string status="";
        string smokeSlotRoot;
        string SlotPath(int index)
        {
            if(!smoke)return SaveSlots.PathFor(index);
            // Do not even read the player's slot list during a disposable
            // native QA process, and never point its UI at a real save.
            smokeSlotRoot??=System.IO.Path.Combine(Application.temporaryCachePath,"FieldSmokeSlots",System.Guid.NewGuid().ToString("N"));
            return System.IO.Path.Combine(smokeSlotRoot,"slot-"+index+".json");
        }
        string SaveFile=>SlotPath(slot);
        float zoom=5.65f;
        static Color32 Tint(int hex) => new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);

        void Awake()
        {
            // Start is too late: Awake prepares graphics, settings and save
            // summaries. Detect the existing disposable native flags first.
            smoke=!Application.isEditor&&System.Array.Exists(System.Environment.GetCommandLineArgs(),arg=>arg.StartsWith("-")&&(arg.EndsWith("Smoke",System.StringComparison.Ordinal)||arg=="-wheelReplay"));
            Application.targetFrameRate=60;
            view=new GameObject("Isometric").AddComponent<Camera>();
            view.orthographic=true;
            view.clearFlags=CameraClearFlags.SolidColor;
            view.backgroundColor=Tint(0x283738);
            view.transform.rotation=Quaternion.Euler(38,-45,0);
            PrepareWorld();
            InitUI();
            if(!Application.isEditor)game.minutes=1100;
            Present();
            if(Application.platform==RuntimePlatform.OSXPlayer)Application.wantsToQuit+=AllowMacQuit;
        }

        void Present()
        {
            view.orthographicSize=!inRun && !Application.isEditor?4.35f+(prefs.quietCamera?0:.18f*Mathf.Sin(clock*.21f)):zoom;
            roadZoom=Mathf.Lerp(roadZoom,game.Car is Vehicle v?1.55f+.129f*Mathf.Abs(v.speed):0,1-Mathf.Exp(-4*Time.deltaTime));
            view.orthographicSize+=roadZoom;
            // Conservative ground-plane radius encloses even a wide/zoomed
            // isometric camera and camera-follow lag before new actors appear.
            float halfWidth=view.orthographicSize*view.aspect,halfGround=view.orthographicSize/Mathf.Sin(38*Mathf.Deg2Rad);
            game.SetPopulationSightDistance(Mathf.Sqrt(halfWidth*halfWidth+halfGround*halfGround)+game.Range(game.CameraX,game.CameraZ)+3);
            view.transform.position=new Vector3(game.CameraX,.78f+FloorHeight,game.CameraZ)-view.transform.forward*32;
            RenderWorld();
        }

        void Enter(Expedition run)
        {
            CloseCharacterPreview();ClearCrewPortraits();
            ClearCounty();marker=-1;pan=Vector2.zero;placePin=false;selected=drag=-1;
            inRun=true;ResetInput();game=run;game.Progress();if(game.entries.Count==0)game.LogEntry(game.District+"   /   "+game.Goal); sounds.Attach(run);
            survivor.Reset();survivor.ApplyOriginLook(game.Origin);merchantView?.Reset(); foreach(var walker in walkers) walker?.Reset();
            openness=game.Open?1:0;attackTime=gunTime=reloadTime=0;swingPending=false;
            mode=ScreenMode.Play;
            selected=-1; storage=split=touchSprint=touchCrouch=useNext=false;
            autoSave=0; status="";
            game.Step(0,0,false,false,false,0);
            Present();
        }
        void Begin()
        {
            var run=new Expedition{hardcore=hard,callsign=string.IsNullOrWhiteSpace(nameField)?SurvivorBackground.Name(selectedOrigin):nameField.Trim(),difficulty=levelIndex,pressure=Pressure,scares=scareMode,ambientPopulation=selectedPopulation,roamingLayoutCode=SelectedRoamingCode,populationRenewalPolicy=selectedRenewalPolicy,finiteResidentialTaps=selectedFiniteTaps};
            run.EnableResidentialIdentity();run.ChooseOrigin(selectedOrigin);run.ChooseStartChallenge(selectedStartChallenge,SelectedScavengedCode,(int)selectedStartChallenge<ChallengeStarts.SupplyCount?selectedClimate:ArrivalClimate.Original);run.EnablePopulationRenewal();run.EnableAftermath();Enter(run);
            Save();
        }
        void Save()
        {
            if(smoke)return;
            if(!SaveSlots.Write(SaveFile,game)) { status="Save failed"; game.Tell(status); return; }
            autoSave=0; status="Saved to slot "+slot;
        }
        void Continue()
        {
            var loaded=SaveSlots.Read(SaveFile);
            if(loaded==null) status="No living survivor in slot "+slot;
            else {loaded.EnablePopulationRenewal();loaded.EnableAftermath();Enter(loaded);}
        }
        bool inRun,smoke=false;
        bool Running=>inRun && mode!=ScreenMode.Death;
        float opened;
        void Show(ScreenMode next)
        {
            if(mode==ScreenMode.Character&&next!=ScreenMode.Character)CloseCharacterPreview();
            bool leaving=mode==ScreenMode.Camp;
            if(next==ScreenMode.Camp)
            {
                game.SelectLocal();NewPlan();
                var near=game.TalkNear();section=near==null?(game.camp.claimed && game.Candidate is Parcel h && game.Base(h.id)==null?5:0):3;SelectMember(near?.id??0);response="";
            }
            if(mode==ScreenMode.Settings)ApplyPreferences();
            if(next==ScreenMode.Menu){
                if(inRun){ClearCounty();game=new Expedition{minutes=1100};sounds.Attach(game);survivor.Reset();survivor.ApplyOriginLook(SurvivorOrigin.Morgan);foreach(var e in walkers)e?.Reset();attackTime=gunTime=reloadTime=0;swingPending=false;}
                inRun=false;RefreshFiles();
            }
            if(next==ScreenMode.Map)mapRouteDirty=true;
            if(next==ScreenMode.Map && game.Range(0,0)>25)pan=new Vector2(-game.X,game.Z)*chartScale;
            if(next==ScreenMode.Record)StartCoroutine(Portrait());
            if(next==ScreenMode.Journal){leaf=0;taskIndex=Mathf.Min(4,game.Stage);SyncNotebookSelection();}
            mode=next;if(leaving)PlanCamera();opened=Time.unscaledTime;
            ResetInput();context=editingNote=placePin=split=storage=work=false;placeSlot=selected=-1;
            ResetCraftLedger();
            touchSprint=touchCrouch=false;
        }
        void Back()
        {
            if(mode==ScreenMode.Character&&characterPreviewOpen){CloseCharacterPreview();return;}
            Show(mode switch {
                ScreenMode.Replace or ScreenMode.Character=>ScreenMode.New,ScreenMode.Delete=>ScreenMode.Load,
                ScreenMode.Settings or ScreenMode.Controls or ScreenMode.Credits=>inRun?ScreenMode.Pause:ScreenMode.Menu,
                ScreenMode.New or ScreenMode.Load or ScreenMode.Death=>ScreenMode.Menu,
                ScreenMode.Play=>ScreenMode.Pause,_=>ScreenMode.Play});
        }
        bool quitInProgress,finalQuitAllowed,quitPersisted,graphicsDrained;
        int requestedExitCode;
        void PersistExitState()
        {
            if(quitPersisted)return;
            if(mode==ScreenMode.Settings)ApplyPreferences();
            if(Running)Save();
            quitPersisted=true;
        }
        void OnApplicationPause(bool paused) { if(paused&&!quitInProgress){ResetInput();if(mode==ScreenMode.Settings)ApplyPreferences();if(Running)Save();} }
        void OnApplicationQuit()=>PersistExitState();
        bool AllowMacQuit()
        {
            if(finalQuitAllowed)return true;
            RequestOrderlyExit();return false;
        }
        void RequestOrderlyExit(int exitCode=0)
        {
            if(Application.platform!=RuntimePlatform.OSXPlayer){Application.Quit(exitCode);return;}
            if(quitInProgress){if(exitCode!=0)requestedExitCode=exitCode;return;}
            quitInProgress=true;requestedExitCode=exitCode;
            // A final screenshot may have just queued destruction of its
            // texture. Stop inputs, new renders and portrait coroutines;
            // let actual queued GPU work finish before releasing world assets.
            StopAllCoroutines();
            StartCoroutine(OrderlyMacExit());
        }
        IEnumerator DrainGraphics(string phase)
        {
            graphicsDrained=false;
            yield return null;
            yield return new WaitForEndOfFrame();
            if(SystemInfo.supportsGraphicsFence)
            {
                GraphicsFence fence=default;bool created=false;
                try
                {
                    fence=Graphics.CreateGraphicsFence(GraphicsFenceType.CPUSynchronisation,SynchronisationStageFlags.AllGPUOperations);
                    created=true;
                }
                catch(System.Exception e){Debug.LogWarning("Greywood graphics fence "+phase+": "+e.Message);}
                if(created)
                {
                    float deadline=Time.realtimeSinceStartup+1.25f;
                    while(Time.realtimeSinceStartup<deadline)
                    {
                        try{graphicsDrained=fence.passed;}
                        catch(System.Exception e){Debug.LogWarning("Greywood graphics fence read "+phase+": "+e.Message);break;}
                        if(graphicsDrained)break;
                        yield return null;
                    }
                }
            }
            if(!graphicsDrained)Debug.LogWarning("Greywood render drain not confirmed: "+phase);
            // Always leave a few actual frames for deferred Unity destruction.
            yield return null;yield return null;
        }
        IEnumerator OrderlyMacExit()
        {
            // The ordinary save/settings behavior remains exactly once and
            // happens while world and UI resources are still available.
            PersistExitState();
            // Do not render another camera or IMGUI frame once quitting.
            foreach(var camera in Camera.allCameras)if(camera)camera.enabled=false;
            // A macOS graphics-driver callback may still be scheduled after
            // the camera stops. Switch this process to software frame pacing
            // before releasing its render resources, then leave a bounded
            // quiet interval. The persisted vsync preference is not changed.
            int previousVsync=QualitySettings.vSyncCount;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=30;
            Debug.Log("Greywood exit presentation pacing: vSync "+previousVsync+" -> "+QualitySettings.vSyncCount+", target "+Application.targetFrameRate);
            yield return new WaitForSecondsRealtime(.35f);
            yield return DrainGraphics("before resource release");
            bool releasedEarly=graphicsDrained;
            if(releasedEarly)
            {
                ReleaseWorldResources();
                yield return DrainGraphics("after resource release");
            }
            // Avoid forcing or suppressing crash reporting; the normal Unity
            // process shutdown still runs and its real exit code is checked.
            yield return new WaitForSecondsRealtime(.45f);
            Debug.Log("Greywood orderly exit code="+requestedExitCode+" earlyRelease="+releasedEarly+" finalGpuDrain="+graphicsDrained);
            finalQuitAllowed=true;Application.Quit(requestedExitCode);
        }
        bool swingPending;
        float cycleLength=.38f;
        float Swing=>attackTime/Mathf.Max(.001f,cycleLength);
        void AdvanceCombat(float dt)
        {
            game.Hands(dt);reloadTime=game.reloading;
            gunTime=Mathf.Max(0,gunTime-dt);
            attackTime=Mathf.Max(0,attackTime-dt);
            if(!swingPending)return;
            if(game.damageFlash>.24f || game.grab>0 || game.pushTime>0)
            {swingPending=false;attackTime=0;game.Tell("Strike interrupted");return;}
            if(attackTime>cycleLength-game.Melee.wind)return;
            swingPending=false;
            game.Attack(false,attackDirection.x,attackDirection.z,swingRegion,swingSide,swingTarget);
            swingTarget=null;
            // The cooldown includes anticipation.
            game.weaponDelay=Mathf.Max(0,game.weaponDelay-game.Melee.wind);
        }
        void ReloadWeapon()
        {
            if(swingPending || attackTime>0)return;
            if(game.StartReload())reloadTime=game.reloading;
        }
        ZoneHit swingRegion;
        int swingSide=-1;
        Infected swingTarget;
        void Strike(bool gun,bool aim=false)
        {
            if(game.ForestBusy)game.CancelForestWork();
            if(game.grab>0){game.Push();return;}
            if(game.switching>0 || game.reloading>0 || game.climb>0 || swingPending || game.pushTime>0 || game.searching!=null)return;
            if((gun?game.FirearmWear:game.Wear)>=100){game.Tell("Broken • repair at a workbench");return;}
            if(gun && game.Magazine==0) { ReloadWeapon(); return; }
            float x=aiming?AimDirection.x:0,z=aiming?AimDirection.z:0;
            if(aim && Mouse.current!=null)
            {
                var ray=view.ScreenPointToRay(Mouse.current.position.ReadValue());
                var p=ray.GetPoint((FloorHeight+.85f-ray.origin.y)/ray.direction.y);
                var dir=new Vector2(p.x-game.X,p.z-game.Z).normalized;
                x=dir.x; z=dir.y;
            }
            if(game.weaponDelay>0 || (!gun && game.Energy<game.Melee.cost)) return;
            attackDirection=new Vector3(x,0,z);
            if(!aim && !aiming)
            {
                float near=gun?game.FireReach:game.Melee.reach;
                foreach(var e in game.enemies)
                {
                    float r=game.Range(e.x,e.z);
                    if(e.level!=game.level || e.hp<=0 || e.wildDeer || r>near || !game.VisualClear(game.X,game.Z,e.x,e.z)) continue;
                    near=r; attackDirection=new Vector3(e.x-game.X,0,e.z-game.Z);
                }
            }
            if(!aim && !aiming && attackDirection.sqrMagnitude>.001f)
            {x=attackDirection.x;z=attackDirection.z;}
            ZoneHit region=ZoneHit.Torso;
            int side=-1;
            Infected target=null;
            if(aim && Mouse.current!=null)
            {
                var pointer=Mouse.current.position.ReadValue();
                float best=1;
                for(int i=0;i<game.enemies.Count && i<walkers.Count;i++)
                {
                    var e=game.enemies[i];
                    if(walkers[i]==null || e.level!=game.level || e.hp<=0 || e.stair.InFlight ||
                        e.zooAnimal!=0 || e.wildDeer || game.Range(e.x,e.z)>(gun?game.FireReach:game.Melee.reach))continue;
                    if(!walkers[i].PickRegion(e,view,pointer,out var part,out var limb,out var score) ||
                        score>=best || !game.VisualClear(game.X,game.Z,e.x,e.z))continue;
                    best=score;target=e;region=part;side=limb;
                    attackDirection=new Vector3(e.x-game.X,0,e.z-game.Z).normalized;
                    x=attackDirection.x;z=attackDirection.z;
                }
            }
            if(gun)game.Attack(true,x,z,region,side,target);
            else {swingPending=true;swingTarget=target;swingRegion=region;swingSide=side;}
            cycleLength=gun?game.FireCycle:game.Melee.wind/.475f;attackTime=cycleLength;gunTime=gun?.72f:0;
        }
        void Update()
        {
            if(quitInProgress)return;
            Measure();var keys=smokeKeyboard??Keyboard.current;controls.Read(keys);
            sounds.Tick(inRun && mode!=ScreenMode.Play,inRun);
            if(!Running){clock+=Time.deltaTime;Present();}
            if(controls.Pause)
            {
                if(wheel || holding)ResetInput();
                else if(context)context=false;
                else if(mode==ScreenMode.Play && game.searching!=null){game.searching=null;game.Tell("Search cancelled");}
                else if(mode!=ScreenMode.Menu)Back();
                return;
            }
            if(mode==ScreenMode.Vehicle)
            {
                if(controls.Use && game.Board(inspecting))Show(ScreenMode.Play);
                return;
            }
            if(mode==ScreenMode.Play && (game.driver!=0 || game.boarding!=0)){MotorInput(keys);return;}
            if(mode==ScreenMode.Play && !context && controls.Use && game.ReachFire()!=null){game.Douse();return;}
            if(mode==ScreenMode.Play && !context && controls.Use && game.NearCar() is Vehicle near && game.searching==null)
            {
                if(!game.Board(near))InspectCar(near);
                return;
            }
            if(mode==ScreenMode.Camp)
            {
                if(game.health<=0){if(game.hardcore)Save();Show(ScreenMode.Death);return;}
                if(section==1 && game.AtCamp && game.Current.claimed && game.Current.At(bay)==null && keys!=null)
                {
                    float x=(keys.rightArrowKey.isPressed?1:0)-(keys.leftArrowKey.isPressed?1:0);
                    float z=(keys.upArrowKey.isPressed?1:0)-(keys.downArrowKey.isPressed?1:0);
                    if(keys.rKey.wasPressedThisFrame)turn=(turn+1)%4;
                    if(x!=0 || z!=0)MovePlan(cursorX+x*Time.unscaledDeltaTime*5,cursorZ+z*Time.unscaledDeltaTime*5,true);
                }
                if(section==1 && game.AtCamp && game.Current.claimed || planning)PlanCamera();
            }
            if(!Running || mode is ScreenMode.Pause or ScreenMode.Settings or ScreenMode.Controls)return;
            if(mode==ScreenMode.Pack&&work&&craftSearchFocused)return;
            if(keys!=null && !editingNote)
            {
                ScreenMode next=keys.nKey.wasPressedThisFrame?ScreenMode.Camp:keys.tabKey.wasPressedThisFrame?ScreenMode.Pack:keys.mKey.wasPressedThisFrame?ScreenMode.Map:
                  keys.jKey.wasPressedThisFrame?ScreenMode.Journal:keys.hKey.wasPressedThisFrame?ScreenMode.Record:ScreenMode.Menu;
                if(next!=ScreenMode.Menu){Show(next==mode?ScreenMode.Play:next);return;}
            }
            if(mode==ScreenMode.Pack && keys!=null && selected>=0 && !storage && game.bag.counts[selected]>0)
            {
                if(keys.enterKey.wasPressedThisFrame)UseItem(selected);
                else if(keys.deleteKey.wasPressedThisFrame || keys.backspaceKey.wasPressedThisFrame)dropConfirm=selected;
                return;
            }
            if(mode!=ScreenMode.Play)return;
            CombatInput(keys);
            if(wheel)return;
            if(keys!=null && keys.qKey.wasPressedThisFrame && choices.Count>0){choice=(choice+1)%choices.Count;context=true;placeSlot=-1;}
            bool interact=controls.Use||useNext;
            if(interact && (game.switching>0 || game.reloading>0 || swingPending))interact=false;
            if(interact && !context && game.CanUseFieldFire && game.ForestPrompt.Length==0){fireResponse="";Show(ScreenMode.FieldFire);return;}
            if(interact && !context && (game.CanTrade||game.CanAidMerchant)){tradeResponse="";Show(ScreenMode.Trade);return;}
            if(interact && !context && game.TalkNear() is Resident contact)
            {
                Show(ScreenMode.Camp);response=game.Recruit(contact,"Talk");return;
            }
            if(interact && focus!=null && (context || game.Prompt.Length==0))
            {
                // Clear previous context first. QuickUse may deliberately
                // open the local admissions response menu after real reading.
                context=false;QuickUse(focus);
                interact=false;
            }
            if(mode!=ScreenMode.Play)return;
            var face=AimDirection;
            var search=game.searching;
            float dt=Time.deltaTime;
            AdvanceCombat(dt);
            clock+=dt;
            int day=game.day;
            bool planted=attackTime>0 && gunTime<=0;
            if(planted)game.Plant();
            game.Step(planted?0:controls.Move.x,planted?0:controls.Move.y,controls.Sprint || touchSprint,
                controls.Crouch || touchCrouch,interact,dt);
            if(aiming){game.FaceX=face.x;game.FaceZ=face.z;}
            game.elapsed+=dt;game.Progress();
            if(game.searching!=null)context=false;
            if(search!=null && search.state.searched && search.state.stock>0 && game.searching==null && !game.Combat)
            {lootSource=search;Show(ScreenMode.Loot);}
            useNext=false;
            Present();
            autoSave+=dt;
            if(game.health<=0)
            {
                if(game.hardcore) Save();
                Show(ScreenMode.Death);
            }
            else if(game.day!=day || (autoSave>35 && !game.Combat)) Save();
        }
    }
}
