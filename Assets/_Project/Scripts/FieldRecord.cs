using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        int leaf,taskIndex;
        Vector2 radioScroll;
        Expedition radioRun;
        GUIStyle radioBody;
        bool objectiveInboxOpen,weatherOutlookOpen;
        int objectiveInboxPage;
        bool journalToolsOpen;
        ObjectiveInboxFilter objectiveInboxFilter;
        Expedition objectiveInboxRun;
        Expedition chronicleRun;
        bool chroniclePage,observedCourierOpen,observedBlackoutOpen,observedAidOpen,observedRaidRecoveryOpen,observedMedicalOpen,observedFlightOpen,observedEpilogueOpen,observedReadingOpen,observedResponseOpen,observedPondSurveyOpen,observedPrisonReviewOpen,observedRegentVigilOpen,observedLinhGardenOpen,observedIrisAuditOpen,observedMarcusWatchOpen,observedFortOpen,observedHenReportOpen,observedMaraWardOpen,observedEliShiftOpen,observedMorganRefugeOpen,observedIrisDispatchOpen,irisDispatchPage,observedNoaWaystationOpen,observedCalderStationOpen,observedInezRouteOpen,observedAlderMap,observedNoaWinter,observedEliWeather,observedCalderMill,observedIrisExit,observedMaraFollow,observedMorganLunch,observedGardenDrought,observedColdChain,observedNoaWild,observedEliGrid,observedCalderWeather,observedMorganReading,observedMaraField,observedIrisHandover,observedCalderRoad,observedNoaTrace,observedMorganGarden,observedEliBackup,observedMaraSupply,observedIrisReturn;
        int chronicleChoice,observedCampaign=-1,observedRainMission=-1;
        bool fieldLeadsOpen,skillsOpen,recoveryOpen;
        int recoveryDistrict=4;
        int selectedLead=Expedition.RangerLead;
        Camera portraitCamera;
        RenderTexture portrait;
        int portraitCaptureGeneration;
        System.Collections.Generic.Dictionary<GameObject,int> portraitLayers;
        void StopPortraitCapture()
        {
            portraitCaptureGeneration++;
            if(portraitCamera)portraitCamera.enabled=false;
            SetPortraitStudio(false);
            if(portraitLayers!=null)
            {
                foreach(var layer in portraitLayers)if(layer.Key)layer.Key.layer=layer.Value;
                portraitLayers=null;
            }
        }
        System.Collections.IEnumerator Portrait(bool fullBody=false,int previewGeneration=-1)
        {
            if(previewGeneration>=0&&(!characterPreviewOpen||previewGeneration!=characterPreviewGeneration||mode!=ScreenMode.Character))yield break;
            StopPortraitCapture();
            int generation=portraitCaptureGeneration;
            if(!portraitCamera)
            {
                portraitCamera=new GameObject("Record portrait").AddComponent<Camera>();
                portraitCamera.enabled=false;portraitCamera.orthographic=true;
                PreparePortraitStudio();
            }
            EnsurePortraitTarget();
            bool closeFace=previewGeneration>=0&&characterPreviewClose;
            SetPortraitCloseFill(closeFace);
            if(closeFace&&previewOrigin==SurvivorOrigin.Morgan)SetMorganNeckFill();
            portraitCamera.orthographicSize=closeFace?.30f:fullBody?1.04f:.54f;
            portraitLayers=survivor.FramePortrait(portraitCamera,fullBody:fullBody,captureLayers:true,faceDetail:closeFace,faceAngle:characterPreviewAngle);
            SetPortraitStudio(true);
            portraitCamera.enabled=true;
            yield return new WaitForEndOfFrame();
            if(generation==portraitCaptureGeneration)StopPortraitCapture();
        }
        static readonly string[] chapters={ObjectiveInbox.InitialChapter(0),ObjectiveInbox.InitialChapter(1),ObjectiveInbox.InitialChapter(2),ObjectiveInbox.InitialChapter(3),ObjectiveInbox.InitialChapter(4),"County survey","Clear five walkers"};
        static readonly string[] steps={
            "Enter the clinic east of home. Collect the medical kit from the counter.",
            "Bring the kit inside your shelter and close the front door.",
            "Board the door from inside using one plank. Treat bleeding, eat and drink, then use the bed.",
            "Find the radio at West relay and two scrap. Open the crafting ledger at the shelter and craft Shelter signal.",
            "Restore the pump northwest of home. The tank refills each day.",
            "Enter every sector. Each discovery reveals a section of the county survey.",
            "Kill five walkers. Use a shove to make space before striking."};
        void SyncNotebookSelection()
        {
            if(chronicleRun!=game){observedMaraWardOpen=observedEliShiftOpen=observedMorganRefugeOpen=observedIrisDispatchOpen=observedNoaWaystationOpen=observedCalderStationOpen=observedInezRouteOpen=observedAlderMap=observedNoaWinter=observedEliWeather=observedCalderMill=observedIrisExit=observedMaraFollow=observedMorganLunch=observedGardenDrought=observedColdChain=observedNoaWild=observedEliGrid=observedCalderWeather=observedMorganReading=observedMaraField=observedIrisHandover=observedCalderRoad=observedNoaTrace=observedMorganGarden=observedEliBackup=observedMaraSupply=observedIrisReturn=false;irisDispatchPage=game.tracking==Expedition.IrisDispatchTracking;maraSecondPage=game.tracking is Expedition.MaraWardTracking or Expedition.EliShiftTracking or Expedition.MorganRefugeTracking or Expedition.NoaWaystationTracking or Expedition.CalderStationTracking or Expedition.InezRouteTracking;personalPage=(game.tracking==Expedition.PersonalStoryTracking||maraSecondPage)&&game.HasPersonalStory;}
            int chapter=game.CampaignChapter;bool courierOpen=game.HasOpenCourierIncident,newCourier=courierOpen&&!observedCourierOpen;
            bool blackoutOpen=game.PumpBlackoutActive,newBlackout=blackoutOpen&&!observedBlackoutOpen;
            bool aidOpen=game.CommunityAidActive,newAid=aidOpen&&!observedAidOpen;
            bool recovery=game.RaidRecoveryActive,newRecovery=recovery&&!observedRaidRecoveryOpen;
            bool medical=game.MedicalAppealActive,newMedical=medical&&!observedMedicalOpen;
            bool flight=game.FlightReliefActive,newFlight=flight&&!observedFlightOpen;
            bool epilogue=game.RecoveryEpilogueActive,newEpilogue=epilogue&&!observedEpilogueOpen;
            bool reading=game.ReadingCornerActive,newReading=reading&&!observedReadingOpen;
            bool responseEngine=game.ResponseEngineActive,newResponse=responseEngine&&!observedResponseOpen;
            bool pondSurvey=game.PondSurveyActive,newPond=pondSurvey&&!observedPondSurveyOpen;
            bool prisonReview=game.PrisonReviewActive,newPrison=prisonReview&&!observedPrisonReviewOpen;
            bool regentVigil=game.RegentVigilActive,newRegent=regentVigil&&!observedRegentVigilOpen;
            bool linhGarden=game.LinhGardenActive,newLinh=linhGarden&&!observedLinhGardenOpen;
            bool irisAudit=game.IrisAuditActive,newIris=irisAudit&&!observedIrisAuditOpen;
            bool marcusWatch=game.MarcusWatchActive,newMarcus=marcusWatch&&!observedMarcusWatchOpen;
            bool fortMission=game.FortMissionActive,newFort=fortMission&&!observedFortOpen;
            bool henReport=game.HenReportActive,newHenReport=henReport&&!observedHenReportOpen;
            if(chronicleRun!=game || observedCampaign<5&&chapter>=5 || observedRainMission==0&&game.RainMissionActive || newCourier || newBlackout || newAid || newRecovery || newMedical || newFlight || newEpilogue || newReading || newResponse || newPond || newPrison || newRegent || newLinh || newIris || newMarcus || newFort || newHenReport)
            {
                chronicleRun=game;chroniclePage=chapter>=5||game.RainMissionActive||courierOpen||blackoutOpen||aidOpen||recovery||medical||flight||epilogue||reading||responseEngine||pondSurvey||prisonReview||regentVigil||linhGarden||irisAudit||marcusWatch||fortMission||henReport;
                if(newAid||newRecovery||newMedical||newFlight||newEpilogue||newReading||newResponse||newPond||newPrison||newRegent||newLinh||newIris||newMarcus||newFort||newHenReport)personalPage=false;
                chronicleChoice=game.tracking==Expedition.HenReportTracking||newHenReport?21:game.tracking==Expedition.FortMissionTracking||newFort?20:game.tracking==Expedition.MarcusWatchTracking||newMarcus?19:game.tracking==Expedition.IrisAuditTracking||newIris?18:game.tracking==Expedition.LinhGardenTracking||newLinh?17:game.tracking==Expedition.RegentVigilTracking||newRegent?16:game.tracking==Expedition.PrisonReviewTracking||newPrison?15:game.tracking==Expedition.PondSurveyTracking||newPond?14:game.tracking==Expedition.ResponseEngineTracking?13:game.tracking==Expedition.ReadingCornerTracking?12:game.tracking==Expedition.RecoveryEpilogueTracking?11:game.tracking==Expedition.FlightReliefTracking||newFlight?10:game.tracking==Expedition.MedicalAppealTracking||newMedical?9:game.tracking==Expedition.RaidRecoveryTracking||newRecovery?8:game.tracking==Expedition.CommunityAidTracking||newAid?7:game.tracking==Expedition.BlackoutMissionTracking||newBlackout?6:game.tracking==Expedition.CourierMissionTracking||newCourier?5:
                    game.tracking==Expedition.RainMissionTracking || chapter<5&&game.RainMissionActive?4:newEpilogue?11:newReading?12:newResponse?13:Mathf.Clamp(chapter-5,0,3);
            }
            observedCampaign=chapter;observedRainMission=game.rainMission;observedCourierOpen=courierOpen;observedBlackoutOpen=blackoutOpen;observedAidOpen=aidOpen;observedRaidRecoveryOpen=recovery;observedMedicalOpen=medical;observedFlightOpen=flight;observedEpilogueOpen=epilogue;observedReadingOpen=reading;observedResponseOpen=responseEngine;observedPondSurveyOpen=pondSurvey;observedPrisonReviewOpen=prisonReview;observedRegentVigilOpen=regentVigil;observedLinhGardenOpen=linhGarden;observedIrisAuditOpen=irisAudit;observedMarcusWatchOpen=marcusWatch;observedFortOpen=fortMission;observedHenReportOpen=henReport;
            if(game.MaraWardActive&&!observedMaraWardOpen){personalPage=true;maraSecondPage=true;}
            observedMaraWardOpen=game.MaraWardActive;
            if(game.EliShiftActive&&!observedEliShiftOpen){personalPage=true;maraSecondPage=true;}
            observedEliShiftOpen=game.EliShiftActive;
            if(game.MorganRefugeActive&&!observedMorganRefugeOpen){personalPage=true;maraSecondPage=true;}
            observedMorganRefugeOpen=game.MorganRefugeActive;
            if(game.NoaWaystationActive&&!observedNoaWaystationOpen){personalPage=true;maraSecondPage=true;}
            observedNoaWaystationOpen=game.NoaWaystationActive;
            if(game.CalderStationActive&&!observedCalderStationOpen){personalPage=true;maraSecondPage=true;}
            observedCalderStationOpen=game.CalderStationActive;
            if(game.InezRouteActive&&!observedInezRouteOpen){personalPage=true;maraSecondPage=true;}
            observedInezRouteOpen=game.InezRouteActive;
            if(game.IrisDispatchActive&&!observedIrisDispatchOpen){personalPage=false;chroniclePage=true;chronicleChoice=18;irisDispatchPage=true;}
            observedIrisDispatchOpen=game.IrisDispatchActive;
            if(game.AlderMapDiscovered&&!observedAlderMap){personalPage=false;chroniclePage=true;chronicleChoice=game.AlderMapChronicleIndex;}
            observedAlderMap=game.AlderMapDiscovered;
            if(game.NoaWinterDiscovered&&!observedNoaWinter){personalPage=false;chroniclePage=true;chronicleChoice=game.NoaWinterRow;}
            observedNoaWinter=game.NoaWinterDiscovered;
            if(game.EliWeatherDiscovered&&!observedEliWeather){personalPage=false;chroniclePage=true;chronicleChoice=game.EliWeatherRow;}
            observedEliWeather=game.EliWeatherDiscovered;
            if(game.CalderMillDiscovered&&!observedCalderMill){personalPage=false;chroniclePage=true;chronicleChoice=game.CalderMillRow;}
            observedCalderMill=game.CalderMillDiscovered;
            if(game.IrisExitDiscovered&&!observedIrisExit){personalPage=false;chroniclePage=true;chronicleChoice=game.IrisExitRow;}
            observedIrisExit=game.IrisExitDiscovered;
            if(game.MaraFollowDiscovered&&!observedMaraFollow){personalPage=false;chroniclePage=true;chronicleChoice=game.MaraFollowRow;}
            observedMaraFollow=game.MaraFollowDiscovered;
            if(game.MorganLunchDiscovered&&!observedMorganLunch){personalPage=false;chroniclePage=true;chronicleChoice=game.MorganLunchRow;}
            observedMorganLunch=game.MorganLunchDiscovered;
            if(game.GardenDroughtDiscovered&&!observedGardenDrought){personalPage=false;chroniclePage=true;chronicleChoice=game.GardenDroughtRow;}
            observedGardenDrought=game.GardenDroughtDiscovered;
            if(game.ColdChainDiscovered&&!observedColdChain){personalPage=false;chroniclePage=true;chronicleChoice=game.ColdChainRow;}
            observedColdChain=game.ColdChainDiscovered;
            if(game.NoaWildDiscovered&&!observedNoaWild){personalPage=false;chroniclePage=true;chronicleChoice=game.NoaWildRow;}
            observedNoaWild=game.NoaWildDiscovered;
            if(game.EliGridDiscovered&&!observedEliGrid){personalPage=false;chroniclePage=true;chronicleChoice=game.EliGridRow;}
            observedEliGrid=game.EliGridDiscovered;
            if(game.CalderWeatherDiscovered&&!observedCalderWeather){personalPage=false;chroniclePage=true;chronicleChoice=game.CalderWeatherRow;}
            observedCalderWeather=game.CalderWeatherDiscovered;
            if(game.MorganReadingDiscovered&&!observedMorganReading){personalPage=false;chroniclePage=true;chronicleChoice=game.MorganReadingRow;}
            observedMorganReading=game.MorganReadingDiscovered;
            if(game.MaraFieldDiscovered&&!observedMaraField){personalPage=false;chroniclePage=true;chronicleChoice=game.MaraFieldRow;}
            observedMaraField=game.MaraFieldDiscovered;
            if(game.IrisHandoverDiscovered&&!observedIrisHandover){personalPage=false;chroniclePage=true;chronicleChoice=game.IrisHandoverRow;}
            observedIrisHandover=game.IrisHandoverDiscovered;
            if(game.CalderRoadDiscovered&&!observedCalderRoad){personalPage=false;chroniclePage=true;chronicleChoice=game.CalderRoadRow;}
            observedCalderRoad=game.CalderRoadDiscovered;
            if(game.NoaTraceDiscovered&&!observedNoaTrace){personalPage=false;chroniclePage=true;chronicleChoice=game.NoaTraceRow;}
            observedNoaTrace=game.NoaTraceDiscovered;
            if(game.MorganGardenDiscovered&&!observedMorganGarden){personalPage=false;chroniclePage=true;chronicleChoice=game.MorganGardenRow;}
            observedMorganGarden=game.MorganGardenDiscovered;
            if(game.EliBackupDiscovered&&!observedEliBackup){personalPage=false;chroniclePage=true;chronicleChoice=game.EliBackupRow;}
            observedEliBackup=game.EliBackupDiscovered;
            if(game.MaraSupplyDiscovered&&!observedMaraSupply){personalPage=false;chroniclePage=true;chronicleChoice=game.MaraSupplyRow;}
            observedMaraSupply=game.MaraSupplyDiscovered;
            if(game.IrisReturnDiscovered&&!observedIrisReturn){personalPage=false;chroniclePage=true;chronicleChoice=game.IrisReturnRow;}
            observedIrisReturn=game.IrisReturnDiscovered;
        }
        bool JournalFileButton(float x,string title)=>Button(x,FieldJournalLayout.FullActionTop,405,title,true,FieldJournalLayout.FullActionHeight,15);
        void Notebook()
        {
            float x=w/2-490;
            Panel(new Rect(x-32,32,1044,732),ink);
            Text(x,68,game.HasPersonalStory?220:267,"FIELD JOURNAL",26,Gold);
            Text(x+488,68,490,TimeStamp(game)+"   /   "+game.callsign,19,Green,localize:false);
            SyncNotebookSelection();
            if(game.HasPersonalStory)
            {
                if(Button(x+228,65,112,chroniclePage&&!personalPage?"Earlier pages":"Chronicle",false,38,14)){chroniclePage=personalPage||!chroniclePage;personalPage=false;}
                if(Button(x+347,65,103,"Personal",personalPage,38,14))personalPage=!personalPage;
            }
            else if(Button(x+276,65,142,chroniclePage?"Earlier pages":"Chronicle",false,38,16))chroniclePage=!chroniclePage;
            if(personalPage&&game.HasPersonalStory)PersonalNotebook(x);
            else if(chroniclePage)ChronicleNotebook(x);
            else
            {
            for(int i=0;i<7;i++)
            {
                int t=i<5?0:i-4;
                bool done=i<5?game.Stage>i:i==5?game.explored.Count>=9:game.kills>=5;
                string state=done?"Done":i<5 && i>game.Stage?"Locked":!game.HasPin && !game.HasGuide && game.tracking==t?"Tracked":"Active";
                float rowY=127+i*55;bool selected=taskIndex==i;
                if(Button(x,rowY,418,"",selected,49))taskIndex=i;
                Text(x+14,rowY+3,290,chapters[i],19,selected?Coal:Ivory,43);
                Text(x+308,rowY+3,96,state,14,selected?Coal:done?Green:Gold,43,TextAnchor.MiddleRight);
            }
            Text(x,514,405,"Next step",15,Gold,24);
            Text(x,539,405,steps[taskIndex],19,Ivory,93);
            if(taskIndex==game.Stage && taskIndex<5 || taskIndex==5 && game.explored.Count<9 || taskIndex==6 && game.kills<5)
            {
                if(Button(x,653,198,"Track",true)){game.tracking=taskIndex<5?0:taskIndex-4;game.pin=-1;game.ClearGuide();}
            }
            }
            if(JournalMapButton(x+211,FieldJournalLayout.FooterTop))Show(ScreenMode.Map);
            if(objectiveInboxRun!=game){objectiveInboxRun=game;objectiveInboxOpen=weatherOutlookOpen=journalToolsOpen=false;objectiveInboxPage=0;objectiveInboxFilter=ObjectiveInboxFilter.All;}
            float a=x+458;
            Panel(new Rect(a,125,531,592),Tint(0xe2d3b1));
            bool tools=fieldLeadsOpen||guideOpen||recoveryOpen||weatherOutlookOpen||journalToolsOpen;
            // Two common jobs at the top level; the less frequent tools
            // retain their original pages behind a clearly labelled menu.
            if(Button(a+25,137,170,"Missions",objectiveInboxOpen&&!tools,39,17))SetJournalPane(0);
            if(Button(a+202,137,165,"Radio log",!objectiveInboxOpen&&!tools,39,17))SetJournalPane(1);
            if(Button(a+374,137,131,"More",tools,39,17))SetJournalPane(2);
            if(journalToolsOpen){JournalToolsPanel(a);return;}
            if(recoveryOpen){RecoveryPanel(a);return;}
            if(guideOpen){TrailGuidePanel(a);return;}
            if(fieldLeadsOpen){FieldLeadsPanel(a);return;}
            if(objectiveInboxOpen){ObjectiveInboxPanel(a);return;}
            if(weatherOutlookOpen){WeatherOutlookPanel(a);return;}
            RadioNotebook(a);

        }
        // A small font-independent map symbol is a persistent affordance
        // even during a localized font atlas rebuild. The original hit
        // rectangle and localized label stay intact.
        bool JournalMapButton(float x,float y)
        {
            bool clicked=Button(x,y,207,"");
            Color c=Tint(Ivory);
            const float edge=2;
            float ix=x+16,iy=y+14;
            Panel(new Rect(ix,iy,25,edge),c);
            Panel(new Rect(ix,iy+18,25,edge),c);
            Panel(new Rect(ix,iy,edge,20),c);
            Panel(new Rect(ix+23,iy,edge,20),c);
            Panel(new Rect(ix+8,iy+2,edge,16),c);
            Panel(new Rect(ix+16,iy+2,edge,16),c);
            Text(x+45,y,155,"Map",17,Ivory,48,TextAnchor.MiddleCenter);
            return clicked;
        }
        void SetJournalPane(int pane)
        {
            objectiveInboxOpen=fieldLeadsOpen=guideOpen=recoveryOpen=weatherOutlookOpen=journalToolsOpen=false;
            switch(pane)
            {
                case 0:objectiveInboxOpen=true;objectiveInboxPage=0;break;
                case 2:journalToolsOpen=true;break;
                case 3:fieldLeadsOpen=true;break;
                case 4:guideOpen=true;break;
                case 5:recoveryOpen=true;recoveryDistrict=County.Zone(game.X,game.Z);break;
                case 6:weatherOutlookOpen=true;break;
            }
        }
        void JournalToolsPanel(float a)
        {
            Text(a+28,190,475,"More journal tools",22,Coal,42);
            string[] titles={"Field leads","Trail guide","Recovery","Weather outlook"};
            string[] hints={"Local reports and clues","Places and travel advice","Settlement and district progress","Weather and local conditions"};
            for(int i=0;i<titles.Length;i++)
            {
                float y=240+i*89;
                if(Button(a+28,y,475,"",false,76))SetJournalPane(i+3);
                Text(a+44,y+4,440,titles[i],20,Ivory,34);
                Text(a+44,y+38,440,hints[i],15,Green,30);
            }
            if(Button(a+28,668,475,"Radio log",false,38,16))SetJournalPane(1);
        }
        void RadioNotebook(float a)
        {
            if(radioRun!=game){radioRun=game;leaf=0;radioScroll=Vector2.zero;}
            int pages=FieldJournalLayout.Pages(game.entries.Count);
            int page=FieldJournalLayout.ClampPage(leaf,game.entries.Count);
            if(page!=leaf){leaf=page;radioScroll=Vector2.zero;}
            int start=FieldJournalLayout.First(leaf,game.entries.Count);
            int count=FieldJournalLayout.End(leaf,game.entries.Count)-start;
            var rows=new string[count];var heights=new float[count];
            radioBody??=new GUIStyle(label){alignment=TextAnchor.UpperLeft,wordWrap=true,fontStyle=FontStyle.Normal,clipping=TextClipping.Clip};
            radioBody.font=label.font;radioBody.fontSize=Mathf.RoundToInt(17*prefs.type);
            radioBody.normal.textColor=Tint(Coal);
            const float viewportHeight=425, contentWidth=460, textWidth=444;
            float contentHeight=0;
            for(int i=0;i<count;i++)
            {
                rows[i]=JournalLine(game.entries[start+i]);
                heights[i]=FieldJournalLayout.RadioRowHeight(radioBody.CalcHeight(new GUIContent(rows[i]),textWidth));
                contentHeight+=heights[i];
            }
            radioScroll=GUI.BeginScrollView(new Rect(a+26,190,479,viewportHeight),radioScroll,
                new Rect(0,0,contentWidth,Mathf.Max(viewportHeight,contentHeight)),false,contentHeight>viewportHeight);
            float y=0;
            for(int i=0;i<count;i++)
            {
                if(i%2==1)Panel(new Rect(0,y,contentWidth,heights[i]-1),Tint(0xd5c7a6));
                GUI.Label(new Rect(8,y+9,textWidth,heights[i]-18),rows[i],radioBody);
                Panel(new Rect(0,y+heights[i]-1,contentWidth,1),Tint(0xa59a7f));
                y+=heights[i];
            }
            GUI.EndScrollView();
            if(leaf>0 && Button(a+28,620,153,"Newer",false,38)){leaf--;radioScroll=Vector2.zero;}
            Text(a+225,623,92,(leaf+1)+" / "+pages,17,Coal);
            if(leaf+1<pages && Button(a+345,620,153,"Older",false,38)){leaf++;radioScroll=Vector2.zero;}
            int open=ObjectiveInbox.Build(game).Count;
            if(Button(a+28,668,230,Tr("Open objectives")+"   "+open,true,38,16))SetJournalPane(0);
            if(Button(a+270,668,228,"More",false,38,16))SetJournalPane(2);

        }
        string WeatherTime(int day,int minute)=>Tr("Day")+" "+day.ToString("00")+"  "+(minute/60).ToString("00")+":"+(minute%60).ToString("00");
        void WeatherOutlookPanel(float a)
        {
            var date=game.CalendarDate;
            Text(a+28,184,475,Tr("Weather outlook")+" • "+Tr(game.CalendarSeason)+" "+date.Numeric+
                " ("+Tr("Year")+" "+date.Year+")",19,Coal,39,localize:false);
            if(game.TryWeatherOutlook(out var periods))
            {
                Text(a+28,226,475,game.WeatherRadio==WeatherRadioSource.RepairedTransmitter?"Receiving via repaired transmitter":"Receiving via nearby powered radio",16,0x4c5840,34);
                Text(a+28,266,475,Tr("Current weather")+"   •   "+Tr(game.Raining?"Rain":"Dry")+
                    (game.Mist>.18f?"   •   "+Tr("Mist"):""),20,Coal,36,localize:false);
                if(game.WeatherPondKnown)
                    Text(a+28,305,475,Tr("Reedwater Pond")+"   •   "+Tr(game.PondLevelLabel),17,0x285c54,30,localize:false);
                Text(a+28,344,475,"Next six in-game hours",19,Coal,34);
                for(int i=0;i<periods.Count;i++)
                {
                    var period=periods[i];float y=381+i*48;
                    Panel(new Rect(a+28,y,475,45),Tint(period.Rain?0xb9cbcb:0xd8c899));
                    Text(a+40,y+1,451,WeatherTime(period.StartDay,period.StartMinute)+"   →   "+WeatherTime(period.EndDay,period.EndMinute),14,Coal,21,localize:false);
                    Text(a+40,y+22,451,period.Rain?"Rain expected":"Dry weather expected",16,period.Rain?0x245374:0x5c4f30,22);
                }
                Text(a+28,615,475,"Forecast shows rainfall only. Local mist and water levels may differ.",15,Coal,47);
            }
            else
            {
                Text(a+28,251,475,"No working weather receiver",21,Coal,53);
                Text(a+28,311,475,"Repair the shelter transmitter, or stand beside a switched-on powered radio. Battery lures cannot receive forecasts.",18,Coal,151);
            }
            if(Button(a+28,668,470,"Radio log",false,38,16))SetJournalPane(1);
        }

        void ObjectiveInboxPanel(float a)
        {
            var all=ObjectiveInbox.Build(game);
            Text(a+28,183,475,"Open objectives",17,Coal,24);
            for(int i=0;i<4;i++)
            {
                var filter=(ObjectiveInboxFilter)i;int count=ObjectiveInbox.FilterCount(all,filter);
                if(Button(a+28+i*119,208,115,Tr(ObjectiveInbox.FilterLabel(filter))+" "+count,objectiveInboxFilter==filter,29,12))
                {objectiveInboxFilter=filter;objectiveInboxPage=0;}
            }
            var rows=ObjectiveInbox.Filter(all,objectiveInboxFilter);
            objectiveInboxPage=FieldJournalLayout.ClampPage(objectiveInboxPage,rows.Count);
            int first=FieldJournalLayout.First(objectiveInboxPage,rows.Count);
            for(int i=first;i<FieldJournalLayout.End(objectiveInboxPage,rows.Count);i++)
            {
                var row=rows[i];float y=243+(i-first)*87;
                if(Button(a+28,y,475,"",false,79))OpenObjectiveInboxEntry(row);
                Text(a+42,y+3,447,row.Title,21,Ivory,38);
                string status=Tr(row.Status)+(row.Tracked?"    •    "+Tr("Tracked"):"")+
                    (row.Hours>=0?"    •    "+Tr("Hours remaining")+" "+row.Hours:"")+
                    (row.Count>1?"    •    "+Tr("Open calls")+" "+row.Count:"");
                Text(a+42,y+43,447,status,16,row.Urgent?0xff8874:Green,28,localize:false);
            }
            if(rows.Count==0)Text(a+28,247,475,objectiveInboxFilter==ObjectiveInboxFilter.All?"No open objectives right now.":"No open objectives in this category.",18,Coal,65);
            int pages=FieldJournalLayout.Pages(rows.Count);
            if(objectiveInboxPage>0&&Button(a+28,620,153,"‹",false,38,22))objectiveInboxPage--;
            Text(a+225,623,92,(objectiveInboxPage+1)+" / "+pages,17,Coal);
            if(objectiveInboxPage+1<pages&&Button(a+345,620,153,"›",false,38,22))objectiveInboxPage++;
            if(Button(a+28,668,470,"Radio log",false,38,16))SetJournalPane(1);
        }
        void OpenObjectiveInboxEntry(ObjectiveInboxEntry row)
        {
            // Reading a page never changes the active tracked objective or its pin.
            if(row.Kind==ObjectiveInboxKind.FieldLead)
            {fieldLeadsOpen=true;guideOpen=recoveryOpen=objectiveInboxOpen=weatherOutlookOpen=false;return;}
            if(row.Kind is ObjectiveInboxKind.Personal or ObjectiveInboxKind.MaraWard or ObjectiveInboxKind.EliShift or ObjectiveInboxKind.MorganRefuge or ObjectiveInboxKind.NoaWaystation or ObjectiveInboxKind.CalderStation or ObjectiveInboxKind.InezRoute)
            {personalPage=true;maraSecondPage=row.Kind is ObjectiveInboxKind.MaraWard or ObjectiveInboxKind.EliShift or ObjectiveInboxKind.MorganRefuge or ObjectiveInboxKind.NoaWaystation or ObjectiveInboxKind.CalderStation or ObjectiveInboxKind.InezRoute;return;}
            personalPage=false;chroniclePage=ObjectiveInbox.IsChronicle(row,game.CampaignChapter);
            if(chroniclePage)
            {
                chronicleChoice=row.Selection;
                if(row.Kind is ObjectiveInboxKind.IrisAudit or ObjectiveInboxKind.IrisDispatch)irisDispatchPage=row.Kind==ObjectiveInboxKind.IrisDispatch;
                // A prior closed courier may be selected. Reuse the existing
                // explicit notebook reader navigation only when no courier is tracked.
                if(row.Kind==ObjectiveInboxKind.Courier&&game.tracking!=Expedition.CourierMissionTracking)
                    for(int i=0;i<game.CourierIncidentCount&&!game.CourierIncidentOpen(game.CourierIncidentSelected);i++)game.NextCourierIncident();
            }
            else taskIndex=row.Selection;
        }

        void DrawChronicleRows(float x,System.Collections.Generic.List<(string state,string title)> rows)
        {
            chronicleChoice=FieldJournalLayout.ClampEntry(chronicleChoice,rows.Count);
            int page=FieldJournalLayout.PageForEntry(chronicleChoice),pages=FieldJournalLayout.Pages(rows.Count);
            if(page>0&&Button(x,126,44,"‹",false,40,24))
                chronicleChoice=FieldJournalLayout.First(--page,rows.Count);
            if(page+1<pages&&Button(x+374,126,44,"›",false,40,24))
                chronicleChoice=FieldJournalLayout.First(++page,rows.Count);
            Text(x+50,125,318,Tr(page==0?"AFTER THE DAWN":"WORLD EVENT")+"   "+(page+1)+" / "+pages,
                16,Gold,42,TextAnchor.MiddleCenter,localize:false);
            int first=FieldJournalLayout.First(page,rows.Count);
            for(int i=first;i<FieldJournalLayout.End(page,rows.Count);i++)
            {
                float y=FieldJournalLayout.ChronicleRowY(i-first);bool selected=chronicleChoice==i;
                if(Button(x,y,418,"",selected,49))chronicleChoice=i;
                Text(x+14,y+3,390,rows[i].state,13,selected?Coal:Green,18);
                Text(x+14,y+20,390,rows[i].title,18,selected?Coal:Ivory,27);
            }
        }

        void ChronicleNotebook(float x)
        {
            int chapter=game.CampaignChapter;
            var rows=new System.Collections.Generic.List<(string state,string title)>();
            for(int i=0;i<4;i++)
            {
                int current=i+5;
                string state=chapter>current?"Done":chapter<current?"Locked":
                    game.tracking==0&&!game.HasPin&&!game.HasGuide?"Tracked":"Active";
                rows.Add((state,Expedition.CampaignTitle(current)));
            }
            string eventState=game.rainMission switch{1=>game.tracking==Expedition.RainMissionTracking&&!game.HasPin&&!game.HasGuide?"Tracked":"Active",2=>"RETURN",3=>"FILED",4=>"Expired",_=>"Unheard"};
            rows.Add((eventState,"The storm aid call"));
            var courier=game.CourierIncidentSelected;
            string courierState=game.CourierIncidentOpen(courier)&&game.tracking==Expedition.CourierMissionTracking&&!game.HasPin&&!game.HasGuide?"Tracked":
                courier==null?"Unheard":game.HasOpenCourierIncident?"Active":"Done";
            rows.Add((courierState,"Roadside distress"));
            string blackoutState=game.PumpBlackoutCompleted?"Done":game.PumpBlackoutActive?game.tracking==Expedition.BlackoutMissionTracking&&!game.HasPin&&!game.HasGuide?"Tracked":"Active":"Unheard";
            rows.Add((blackoutState,"Pump blackout relief"));
            string aidState=game.CommunityAidActive?game.tracking==Expedition.CommunityAidTracking&&!game.HasPin&&!game.HasGuide?"Tracked":"Active":
                game.communityStatus==Expedition.AidFulfilled?"Done":game.CommunityAidLabel;
            rows.Add((aidState,"Community aid"));
            string raidState=game.RaidRecoveryActive?game.tracking==Expedition.RaidRecoveryTracking&&!game.HasPin&&!game.HasGuide?"Tracked":"Active":game.raidRecoveryCompleted>0?"Done":"Unheard";
            rows.Add((raidState,"Raid recovery"));
            string medicalState=game.MedicalAppealActive&&game.tracking==Expedition.MedicalAppealTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.MedicalAppealLabel;
            rows.Add((medicalState,"Medical appeal"));
            string flightState=game.flightReliefResolution!=0?"Done":game.FlightReliefActive?
                game.tracking==Expedition.FlightReliefTracking&&!game.HasPin&&!game.HasGuide?"Tracked":"Active":"Unheard";
            rows.Add((flightState,"Grounded flight relief"));
            string epilogueState=game.RecoveryEpilogueFiled?"Done":game.RecoveryEpilogueActive?
                game.tracking==Expedition.RecoveryEpilogueTracking&&!game.HasPin&&!game.HasGuide?"Tracked":"RETURN":"Locked";
            rows.Add((epilogueState,"The county survives"));
            string readingState=game.ReadingCornerActive&&game.tracking==Expedition.ReadingCornerTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.ReadingCornerLabel;
            rows.Add((readingState,"Maya's reading corner"));
            string responseState=game.ResponseEngineActive&&game.tracking==Expedition.ResponseEngineTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.ResponseEngineLabel;
            rows.Add((responseState,"Mateo's response engine"));
            rows.Add((game.PondSurveyActive&&game.tracking==Expedition.PondSurveyTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.PondSurveyLabel,"Reedwater survey"));
            rows.Add((game.PrisonReviewActive&&game.tracking==Expedition.PrisonReviewTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.PrisonReviewLabel,"Owen's prison review"));
            rows.Add((game.RegentVigilActive&&game.tracking==Expedition.RegentVigilTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.RegentVigilLabel,"Regent's last audience"));
            rows.Add((game.LinhGardenActive&&game.tracking==Expedition.LinhGardenTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.LinhGardenLabel,"Linh's first harvest"));
            rows.Add((game.IrisDispatchActive?game.tracking==Expedition.IrisDispatchTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.IrisDispatchLabel:game.IrisAuditActive&&game.tracking==Expedition.IrisAuditTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.IrisAuditLabel,"Iris's mall audit"));
            rows.Add((game.MarcusWatchActive&&game.tracking==Expedition.MarcusWatchTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.MarcusWatchLabel,"Marcus's watch report"));
            rows.Add((game.FortMissionActive&&game.tracking==Expedition.FortMissionTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.FortMissionLabel,"Fort Ashfall evacuation records"));
            if(game.henReportStatus!=0)rows.Add((game.HenReportActive&&game.tracking==Expedition.HenReportTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.HenReportLabel,"Rowan's orchard meal"));
            if(game.AlderMapDiscovered)rows.Add((game.AlderMapActive&&game.tracking==Expedition.AlderMapTracking&&!game.HasPin&&!game.HasGuide?"Tracked":game.AlderMapLabel,"Alderbreak pencil map"));
            if(game.NoaWinterDiscovered)rows.Add((game.NoaWinterActive&&game.tracking==Expedition.NoaWinterTracking?"Tracked":game.NoaWinterLabel,"Before the thaw"));
            if(game.EliWeatherDiscovered)rows.Add((game.EliWeatherActive&&game.tracking==Expedition.EliWeatherTracking?"Tracked":game.EliWeatherLabel,"The weather handover"));
            if(game.CalderMillDiscovered)rows.Add((game.CalderMillActive&&game.tracking==Expedition.CalderMillTracking?"Tracked":game.CalderMillLabel,"The cold mill"));
            if(game.IrisExitDiscovered)rows.Add((game.IrisExitActive&&game.tracking==Expedition.IrisExitTracking?"Tracked":game.IrisExitLabel,"Back through the front doors"));
            if(game.MaraFollowDiscovered)rows.Add((game.MaraFollowActive&&game.tracking==Expedition.MaraFollowTracking?"Tracked":game.MaraFollowLabel,"The follow-up round"));
            if(game.MorganLunchDiscovered)rows.Add((game.MorganLunchActive&&game.tracking==Expedition.MorganLunchTracking?"Tracked":game.MorganLunchLabel,"Lunch at Willow"));
            if(game.GardenDroughtDiscovered)rows.Add((game.GardenDroughtActive&&game.tracking==Expedition.GardenDroughtTracking?"Tracked":game.GardenDroughtLabel,"Before the roots fail"));
            if(game.ColdChainDiscovered)rows.Add((game.ColdChainActive&&game.tracking==Expedition.ColdChainTracking?"Tracked":game.ColdChainLabel,"Use it before dark"));
            if(game.NoaWildDiscovered)rows.Add((game.NoaWildActive&&game.tracking==Expedition.NoaWildTracking?"Tracked":game.NoaWildLabel,"Tracks in the silence"));
            if(game.EliGridDiscovered)rows.Add((game.EliGridActive&&game.tracking==Expedition.EliGridTracking?"Tracked":game.EliGridLabel,"Across the rolling outages"));
            if(game.CalderWeatherDiscovered)rows.Add((game.CalderWeatherActive&&game.tracking==Expedition.CalderWeatherTracking?"Tracked":game.CalderWeatherLabel,"Before the next storm"));
            if(game.MorganReadingDiscovered)rows.Add((game.MorganReadingActive&&game.tracking==Expedition.MorganReadingTracking?"Tracked":game.MorganReadingLabel,"The school lives on"));
            if(game.MaraFieldDiscovered)rows.Add((game.MaraFieldActive&&game.tracking==Expedition.MaraFieldTracking?"Tracked":game.MaraFieldLabel,"Away from the ward"));
            if(game.IrisHandoverDiscovered)rows.Add((game.IrisHandoverActive&&game.tracking==Expedition.IrisHandoverTracking?"Tracked":game.IrisHandoverLabel,"A road for everyone"));
            if(game.CalderRoadDiscovered)rows.Add((game.CalderRoadActive&&game.tracking==Expedition.CalderRoadTracking?"Tracked":game.CalderRoadLabel,"Keep the roads working"));
            if(game.NoaTraceDiscovered)rows.Add((game.NoaTraceActive&&game.tracking==Expedition.NoaTraceTracking?"Tracked":game.NoaTraceLabel,"Not all tracks are wildlife"));
            if(game.MorganGardenDiscovered)rows.Add((game.MorganGardenActive&&game.tracking==Expedition.MorganGardenTracking?"Tracked":game.MorganGardenLabel,"A lesson in growing"));
            if(game.EliBackupDiscovered)rows.Add((game.EliBackupActive&&game.tracking==Expedition.EliBackupTracking?"Tracked":game.EliBackupLabel,"Power when the line is quiet"));
            if(game.MaraSupplyDiscovered)rows.Add((game.MaraSupplyActive&&game.tracking==Expedition.MaraSupplyTracking?"Tracked":game.MaraSupplyLabel,"Medicine across the county"));
            if(game.IrisReturnDiscovered)rows.Add((game.IrisReturnActive&&game.tracking==Expedition.IrisReturnTracking?"Tracked":game.IrisReturnLabel,"Home after the road"));
            if(game.LastShiftDiscovered)rows.Add((game.LastShiftActive&&game.tracking==Expedition.LastShiftTracking?"Tracked":game.LastShiftLabel,"Mercy: Last Shift"));
            DrawChronicleRows(x,rows);
            if(game.LastShiftDiscovered&&chronicleChoice==game.LastShiftRow){LastShiftNotebook(x);return;}
            if(game.IrisReturnDiscovered&&chronicleChoice==game.IrisReturnRow){IrisReturnNotebook(x);return;}
            if(game.MaraSupplyDiscovered&&chronicleChoice==game.MaraSupplyRow){MaraSupplyNotebook(x);return;}
            if(game.EliBackupDiscovered&&chronicleChoice==game.EliBackupRow){EliBackupNotebook(x);return;}
            if(game.MorganGardenDiscovered&&chronicleChoice==game.MorganGardenRow){MorganGardenNotebook(x);return;}
            if(game.NoaTraceDiscovered&&chronicleChoice==game.NoaTraceRow){NoaTraceNotebook(x);return;}
            if(game.CalderRoadDiscovered&&chronicleChoice==game.CalderRoadRow){CalderRoadNotebook(x);return;}
            if(game.IrisHandoverDiscovered&&chronicleChoice==game.IrisHandoverRow){IrisHandoverNotebook(x);return;}
            if(game.MaraFieldDiscovered&&chronicleChoice==game.MaraFieldRow){MaraFieldNotebook(x);return;}
            if(game.MorganReadingDiscovered&&chronicleChoice==game.MorganReadingRow){MorganReadingNotebook(x);return;}
            if(game.CalderWeatherDiscovered&&chronicleChoice==game.CalderWeatherRow){CalderWeatherNotebook(x);return;}
            if(game.EliGridDiscovered&&chronicleChoice==game.EliGridRow){EliGridNotebook(x);return;}
            if(game.NoaWildDiscovered&&chronicleChoice==game.NoaWildRow){NoaWildNotebook(x);return;}
            if(game.ColdChainDiscovered&&chronicleChoice==game.ColdChainRow){ColdChainNotebook(x);return;}
            if(game.GardenDroughtDiscovered&&chronicleChoice==game.GardenDroughtRow){GardenDroughtNotebook(x);return;}
            if(game.MorganLunchDiscovered&&chronicleChoice==game.MorganLunchRow){MorganLunchNotebook(x);return;}
            if(game.MaraFollowDiscovered&&chronicleChoice==game.MaraFollowRow){MaraFollowNotebook(x);return;}
            if(game.IrisExitDiscovered&&chronicleChoice==game.IrisExitRow){IrisExitNotebook(x);return;}
            if(game.CalderMillDiscovered&&chronicleChoice==game.CalderMillRow){CalderMillNotebook(x);return;}
            if(game.EliWeatherDiscovered&&chronicleChoice==game.EliWeatherRow){EliWeatherNotebook(x);return;}
            if(game.NoaWinterDiscovered&&chronicleChoice==game.NoaWinterRow){NoaWinterNotebook(x);return;}
            if(game.AlderMapDiscovered&&chronicleChoice==game.AlderMapChronicleIndex){AlderMapNotebook(x);return;}
            if(chronicleChoice==21){HenReportNotebook(x);return;}
            if(chronicleChoice==20){FortMissionNotebook(x);return;}
            if(chronicleChoice==19){MarcusWatchNotebook(x);return;}
            if(chronicleChoice==18){if(irisDispatchPage&&game.IrisDispatchDiscovered)IrisDispatchNotebook(x);else IrisAuditNotebook(x);return;}
            if(chronicleChoice==17){LinhGardenNotebook(x);return;}
            if(chronicleChoice==16){RegentVigilNotebook(x);return;}
            if(chronicleChoice==15){PrisonReviewNotebook(x);return;}
            if(chronicleChoice==14){PondSurveyNotebook(x);return;}
            if(chronicleChoice==13){ResponseEngineNotebook(x);return;}
            if(chronicleChoice==12){ReadingCornerNotebook(x);return;}
            if(chronicleChoice==11){RecoveryEpilogueNotebook(x);return;}
            if(chronicleChoice==10){FlightReliefNotebook(x);return;}
            if(chronicleChoice==9){MedicalAppealNotebook(x);return;}
            if(chronicleChoice==8){RaidRecoveryNotebook(x);return;}
            if(chronicleChoice==7){CommunityAidNotebook(x);return;}
            if(chronicleChoice==6){PumpBlackoutNotebook(x);return;}
            if(chronicleChoice==5){CourierNotebook(x,courier);return;}
            bool world=chronicleChoice==4;int selection=chronicleChoice+5;
            Text(x,411,410,world?"WORLD EVENT":"AFTER THE DAWN",18,Gold,28);
            string details=world?game.RainMissionInstruction:Expedition.CampaignDescription(selection);
            Text(x,447,405,details,18,Ivory,124);
            if(world)
            {
                Text(x,575,405,game.rainMission==1?Tr("Hours remaining")+"    "+game.RainMissionHours:Tr("Shelter reward: first-aid kit"),16,Gold,30);
                if(game.rainMission==2&&game.FieldLeadHome)
                {
                    if(Button(x,653,198,"File storm report",true,48,16))game.FileRainReport();
                }
                else if(game.RainMissionActive&&Button(x,653,198,"Track",true))
                {game.tracking=Expedition.RainMissionTracking;game.pin=-1;game.ClearGuide();}
            }
            else
            {
                Text(x,575,405,selection==chapter?game.CampaignObjective:chapter>selection?"Chapter completed":"Finish the preceding chapter first",16,Gold,62);
                if(selection==8 && chapter==8 && game.FieldLeadHome)
                {
                    if(Button(x,653,198,"File network report",true,48,16))game.FileNetworkReport();
                }
                else if(selection==chapter&&Button(x,653,198,"Track",true))
                {game.tracking=0;game.pin=-1;game.ClearGuide();}
            }
            if(game.noticeTime>0 && (world&&game.rainMission==2||!world&&chapter==8))
                Text(x,612,405,Message(game.notice),13,Green,34);
        }

        void ColdChainNotebook(float x)
        {
            Text(x,402,410,"Use it before dark",18,Gold,28);
            Text(x,430,410,game.ColdChainObjective,17,Gold,42);
            Text(x,476,405,game.ColdChainInstruction,16,Ivory,112);
            if(game.ColdChainUrgent)
            {
                Text(x,583,405,Tr("Fresh minutes left without cooling")+"   "+game.ColdChainMinutes,15,Gold,28,localize:false);
                if(!game.ShelterMainsAvailable)
                    Text(x,607,405,Tr("Rolling outage • power returns")+"   "+game.ShelterNextMainsTime,15,Ivory,28,localize:false);
            }
            if(game.ColdChainCanFile&&Button(x,604,405,"File cold-chain record",true,37,15))game.Tell(game.FileColdChain());
            if(game.ColdChainActive&&Button(x,653,198,"Track",game.tracking==Expedition.ColdChainTracking,48,16))game.TrackColdChain();
        }

        void GardenDroughtNotebook(float x)
        {
            Text(x,402,410,"Before the roots fail",18,Gold,28);
            Text(x,430,410,game.GardenDroughtObjective,17,Gold,42);
            Text(x,476,405,game.GardenDroughtInstruction,16,Ivory,105);
            Text(x,581,405,Tr(game.GardenDroughtPlace)+"  /  "+Tr(game.GardenDroughtCropName),15,Green,23,localize:false);
            if(game.GardenDroughtMoisture!="")
                Text(x,607,405,Tr("Soil moisture at the marked bed")+"   "+game.GardenDroughtMoisture,15,Gold,23,localize:false);
            if(game.GardenDroughtCanFile&&Button(x,604,405,"File drought report",true,37,15))game.Tell(game.FileGardenDrought());
            if(game.GardenDroughtActive&&Button(x,653,198,"Track",game.tracking==Expedition.GardenDroughtTracking,48,16))game.TrackGardenDrought();
        }

        void MorganLunchNotebook(float x)
        {
            Text(x,402,410,"Lunch at Willow",18,Gold,28);
            Text(x,430,410,game.MorganLunchObjective,17,Gold,42);
            Text(x,476,405,game.MorganLunchInstruction,16,Ivory,105);
            if(game.morganLunchDinedAt>0)Text(x,573,405,Tr("Verified diner")+"   "+game.MorganLunchDinerName,15,Green,23,localize:false);
            if(game.MorganLunchCanFile&&Button(x,598,405,"File Willow lunch record",true,40,15))game.Tell(game.FileMorganLunch());
            if(game.MorganLunchActive&&Button(x,653,198,"Track",game.tracking==Expedition.MorganLunchTracking,48,16))game.TrackMorganLunch();
        }
        void MaraFollowNotebook(float x)
        {
            Text(x,402,410,"The follow-up round",18,Gold,28);
            Text(x,430,410,game.MaraFollowObjective,17,Gold,42);
            Text(x,476,405,game.MaraFollowInstruction,16,Ivory,105);
            if(game.maraFollowTreatedAt>0)
                Text(x,574,405,game.MaraFollowPatientName+(game.MaraFollowRemaining>0?"   •   "+game.MaraFollowRemaining+" "+Tr("minutes"):""),15,Green,22,localize:false);
            if(game.MaraFollowCanRegister&&Button(x,598,405,"Register local infirmary",true,40,15))game.Tell(game.RegisterMaraFollow());
            if(game.MaraFollowCanCheck&&Button(x,598,405,"Check recovering resident",true,40,15))game.Tell(game.CheckMaraPatient());
            if(game.MaraFollowCanFile&&Button(x,598,405,"File follow-up round",true,40,15))game.Tell(game.FileMaraFollow());
            if(game.MaraFollowActive&&Button(x,653,198,"Track",game.tracking==Expedition.MaraFollowTracking,48,16))game.TrackMaraFollow();
        }
        void IrisExitNotebook(float x)
        {
            Text(x,402,410,"Back through the front doors",18,Gold,28);
            Text(x,429,410,game.IrisExitObjective,17,Gold,45);
            Text(x,478,405,game.IrisExitInstruction,16,Ivory,110);
            if(game.IrisExitCanFile&&Button(x,602,405,"File Iris’s exit route",true,43,15))game.Tell(game.FileIrisExit());
            if(game.IrisExitActive&&Button(x,653,198,"Track",game.tracking==Expedition.IrisExitTracking,48,16))game.TrackIrisExit();
        }
        void CalderMillNotebook(float x)
        {
            Text(x,402,410,"The cold mill",18,Gold,28);
            Text(x,429,410,game.CalderMillObjective,17,Gold,40);
            Text(x,470,405,game.CalderMillInstruction,16,Ivory,105);
            if(game.CalderMillCanSurvey&&Button(x,592,405,"Inspect storage bay",true,42,15))game.Tell(game.InspectCalderMillBay());
            if(game.CalderMillCanFile&&Button(x,592,405,"File cold mill report",true,42,15))game.Tell(game.FileCalderMill());
            if(game.CalderMillActive&&Button(x,653,198,"Track",game.tracking==Expedition.CalderMillTracking,48,16))game.TrackCalderMill();
        }
        void EliWeatherNotebook(float x)
        {
            Text(x,402,410,"The weather handover",18,Gold,28);
            Text(x,429,410,game.EliWeatherObjective,17,Gold,40);
            Text(x,470,405,game.EliWeatherInstruction,16,Ivory,95);
            if(game.eliWeatherBoundary>0)
            {
                int t=(int)game.eliWeatherBoundary;
                Text(x,567,405,Tr(game.eliWeatherRainAfter?"Rain expected":"Dry weather expected")+"  "+Tr("Day")+" "+t/1440+"  "+(t%1440/60).ToString("00")+":"+(t%60).ToString("00"),15,Gold,28,localize:false);
            }
            if(game.EliWeatherCanSample&&Button(x,601,405,"Record exposed reading",true,40,15))game.Tell(game.SampleEliWeather());
            if(game.EliWeatherCanFile&&Button(x,601,405,"File weather handover",true,40,15))game.Tell(game.FileEliWeather());
            if(game.EliWeatherActive&&Button(x,653,198,"Track",game.tracking==Expedition.EliWeatherTracking,48,16))game.TrackEliWeather();
        }
        void IrisHandoverNotebook(float x)
        {
            Text(x,402,410,"A road for everyone",18,Gold,28);
            Text(x,432,410,game.IrisHandoverObjective,17,Gold,35);
            Text(x,470,405,game.IrisHandoverInstruction,16,Ivory,110);
            Text(x,580,405,Tr(game.IrisHandoverCourierName)+"  •  "+game.irisHandoverAmount+" × "+Tr(Pack.Labels[game.irisHandoverItem]),15,Green,34,localize:false);
            if(game.IrisHandoverCanFile&&JournalFileButton(x,"File road handover"))game.Tell(game.FileIrisHandover());
            if(game.IrisHandoverActive&&!game.IrisHandoverCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.IrisHandoverTracking,48,16))game.TrackIrisHandover();
        }
        void MaraFieldNotebook(float x)
        {
            Text(x,402,410,"Away from the ward",18,Gold,28);
            Text(x,432,410,game.MaraFieldObjective,17,Gold,35);
            Text(x,470,405,game.MaraFieldInstruction,16,Ivory,110);
            Text(x,580,405,Tr("Companion treated")+" • "+Tr(game.MaraFieldPatientName)+(game.maraFieldBleedingStopped?"  /  "+Tr("Bleeding stopped"):""),15,Green,34,localize:false);
            if(game.MaraFieldCanFile&&JournalFileButton(x,"File field aid"))game.Tell(game.FileMaraField());
            if(game.MaraFieldActive&&!game.MaraFieldCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.MaraFieldTracking,48,16))game.TrackMaraField();
        }
        void MorganReadingNotebook(float x)
        {
            Text(x,402,410,"The school lives on",18,Gold,28);
            Text(x,432,410,game.MorganReadingObjective,17,Gold,35);
            Text(x,470,405,game.MorganReadingInstruction,16,Ivory,110);
            Text(x,580,405,Tr("Shared book • actual reading break"),15,Green,28);
            if(game.MorganReadingCanFile&&JournalFileButton(x,"File library memory"))game.Tell(game.FileMorganReading());
            if(game.MorganReadingActive&&!game.MorganReadingCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.MorganReadingTracking,48,16))game.TrackMorganReading();
        }
        void LastShiftNotebook(float x)
        {
            Text(x,402,410,"Mercy: Last Shift",18,Gold,28);
            Text(x,432,410,game.MercyResupplyActive?game.LastShiftTrackedObjective:game.LastShiftObjective,17,game.LastShiftFailed?Red:Gold,35);
            Text(x,470,405,game.LastShiftInstruction,16,Ivory,110);
            bool inspection=game.MercyInspectionAvailable,scouting=game.MercyInspectionActive;
            if(scouting)
            {
                if(Button(x,584,198,Tr(game.MercyInspectionName)+"  ›",true,35,14))game.CycleMercyInspection();
                if(Button(x+209,584,198,"Record view",game.MercyInspectionCanRecord,35,14))game.Tell(game.RecordMercyInspection());
                Text(x,621,405,"Observation only, not clearance",14,Gold,28);
            }
            else
            {
                Text(x,584,inspection?198:405,inspection?game.LastShiftCompactReleaseLabel:game.LastShiftReleaseLabel,15,Green,24);
                if(inspection&&Button(x+209,582,198,"Scout locations",false,26,14))game.CycleMercyInspection();
                if(game.LastShiftReserveUsed)Text(x,612,405,Tr("Reserve used")+" • "+game.LastShiftReserveResident,15,Green,30,localize:false);
            }
            if(!scouting&&!game.LastShiftReserveUsed&&game.LastShiftShowPreparation)
            {
                var need=game.LastShiftPreparation;
                string Build=Tr("Missing build")+": "+Tr("Plank")+" "+need.plank+" • "+Tr("Scrap")+" "+need.scrap+" • "+Tr("Fuel")+" "+need.fuel;
                string Batch=Tr("Missing batch")+": "+Tr("Cloth")+" "+need.cloth+" • "+Tr("Herbs")+" "+need.herbs+" • "+Tr("Water")+" "+need.water+" L";
                Text(x,610,405,Build,13,need.plank+need.scrap+need.fuel>0?Gold:Green,19,localize:false);
                Text(x,631,405,Batch,13,need.cloth+need.herbs+need.water>0?Gold:Green,19,localize:false);
            }
            if(game.LastShiftCanFile)
            {
                if(Button(x,FieldJournalLayout.LastShiftChoiceTop,FieldJournalLayout.LastShiftChoiceWidth,"Keep supplies",false,FieldJournalLayout.LastShiftChoiceHeight,15))game.Tell(game.FileLastShift(false));
                if(Button(x+FieldJournalLayout.LastShiftChoiceOffset,FieldJournalLayout.LastShiftChoiceTop,FieldJournalLayout.LastShiftChoiceWidth,"Reserve a kit",true,FieldJournalLayout.LastShiftChoiceHeight,15))game.Tell(game.FileLastShift(true));
            }
            else if(game.LastShiftActive)
            {
                bool resupply=game.MercyResupplyActive;
                if(Button(x,653,198,scouting||resupply?"Return to mission":"Track",game.tracking==Expedition.LastShiftTracking,48,16))game.TrackLastShift();
                // The right footer always belongs to Map, drawn later.
                // Use the dedicated action row only when the observation
                // warning is not occupying it. Return to mission exits scouting.
                if(!scouting&&game.MercyResupplyAvailable)
                {
                    if(resupply)Text(x,FieldJournalLayout.FullActionTop,405,"No guarantee of safety",14,Gold,FieldJournalLayout.FullActionHeight,TextAnchor.MiddleCenter);
                    else if(Button(x,FieldJournalLayout.FullActionTop,405,"Resupply at home",false,FieldJournalLayout.FullActionHeight,15))game.TrackMercyResupply();
                }
            }
        }
        void IrisReturnNotebook(float x)
        {
            Text(x,402,410,"Home after the road",18,Gold,28);
            Text(x,432,410,game.IrisReturnObjective,17,Gold,35);
            Text(x,470,405,game.IrisReturnInstruction,16,Ivory,110);
            Text(x,580,405,Tr(game.IrisReturnPlace)+" • "+Tr(game.IrisReturnItemName),15,Green,28,localize:false);
            if(game.IrisReturnCanFile&&JournalFileButton(x,"File round trip"))game.Tell(game.FileIrisReturn());
            if(game.IrisReturnActive&&!game.IrisReturnCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.IrisReturnTracking,48,16))game.TrackIrisReturn();
        }
        void MaraSupplyNotebook(float x)
        {
            Text(x,402,410,"Medicine across the county",18,Gold,28);
            Text(x,432,410,game.MaraSupplyObjective,17,Gold,35);
            Text(x,470,405,game.MaraSupplyInstruction,16,Ivory,110);
            Text(x,580,405,Tr(game.MaraSupplyPlace)+" • "+game.MaraSupplyCourierName+" • "+game.maraSupplyAmount+" "+Tr("Bandage"),15,Green,28,localize:false);
            if(game.MaraSupplyCanFile&&JournalFileButton(x,"File medical delivery"))game.Tell(game.FileMaraSupply());
            if(game.MaraSupplyActive&&!game.MaraSupplyCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.MaraSupplyTracking,48,16))game.TrackMaraSupply();
        }
        void EliBackupNotebook(float x)
        {
            Text(x,402,410,"Power when the line is quiet",18,Gold,28);
            Text(x,432,410,game.EliBackupObjective,17,Gold,35);
            Text(x,470,405,game.EliBackupInstruction,16,Ivory,110);
            Text(x,580,405,Tr(game.EliBackupPlace)+" • "+Tr(game.EliBackupVerified?"Local backup verified":"Paid fuel recorded"),15,Green,28,localize:false);
            if(game.EliBackupCanFile&&JournalFileButton(x,"File backup test"))game.Tell(game.FileEliBackup());
            if(game.EliBackupActive&&!game.EliBackupCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.EliBackupTracking,48,16))game.TrackEliBackup();
        }
        void MorganGardenNotebook(float x)
        {
            Text(x,402,410,"A lesson in growing",18,Gold,28);
            Text(x,432,410,game.MorganGardenObjective,17,Gold,35);
            Text(x,470,405,game.MorganGardenInstruction,16,Ivory,110);
            Text(x,580,405,Tr(game.MorganGardenCropName)+" • "+game.morganGardenYield+" "+Tr("Food"),15,Green,28,localize:false);
            if(game.MorganGardenCanFile&&JournalFileButton(x,"File school garden"))game.Tell(game.FileMorganGarden());
            if(game.MorganGardenActive&&!game.MorganGardenCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.MorganGardenTracking,48,16))game.TrackMorganGarden();
        }
        void NoaTraceNotebook(float x)
        {
            Text(x,402,410,"Not all tracks are wildlife",18,Gold,28);
            Text(x,432,410,game.NoaTraceObjective,17,Gold,35);
            Text(x,470,405,game.NoaTraceInstruction,16,Ivory,110);
            Text(x,580,405,Tr(game.noaTraceFrost?"Frosted shoe impression":"Muddy shoe impression"),15,Green,28,localize:false);
            if(game.NoaTraceCanFile&&JournalFileButton(x,"File infected trace"))game.Tell(game.FileNoaTrace());
            if(game.NoaTraceActive&&!game.NoaTraceCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.NoaTraceTracking,48,16))game.TrackNoaTrace();
        }
        void CalderRoadNotebook(float x)
        {
            Text(x,402,410,"Keep the roads working",18,Gold,28);
            Text(x,432,410,game.CalderRoadObjective,17,Gold,35);
            Text(x,470,405,game.CalderRoadInstruction,16,Ivory,110);
            Text(x,580,405,Tr(game.CalderRoadDistrict)+" • "+Tr("Tank")+" "+game.calderRoadBefore+"% → "+game.calderRoadAfter+"%",15,Green,28,localize:false);
            if(game.CalderRoadCanFile&&JournalFileButton(x,"File road maintenance"))game.Tell(game.FileCalderRoad());
            if(game.CalderRoadActive&&!game.CalderRoadCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.CalderRoadTracking,48,16))game.TrackCalderRoad();
        }
        void CalderWeatherNotebook(float x)
        {
            Text(x,402,410,"Before the next storm",18,Gold,28);
            Text(x,432,410,game.CalderWeatherObjective,17,Gold,35);
            Text(x,470,405,game.CalderWeatherInstruction,16,Ivory,110);
            Text(x,580,405,Tr("Rain damage repaired")+"  "+game.calderWeatherRepairedDamage.ToString("0.0")+" HP",15,Green,28,localize:false);
            if(game.CalderWeatherCanFile&&JournalFileButton(x,"File storm maintenance"))game.Tell(game.FileCalderWeather());
            if(game.CalderWeatherActive&&!game.CalderWeatherCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.CalderWeatherTracking,48,16))game.TrackCalderWeather();
        }
        void EliGridNotebook(float x)
        {
            Text(x,402,410,"Across the rolling outages",18,Gold,28);
            Text(x,432,410,game.EliGridObjective,17,Gold,35);
            Text(x,470,405,game.EliGridInstruction,16,Ivory,110);
            Text(x,580,405,Tr("Outage recorded")+" • "+Tr(game.EliGridNeighborhood(game.eliGridOutagePanel))+(game.EliGridReady?"  /  "+Tr("Live reading")+" • "+Tr(game.EliGridNeighborhood(game.eliGridLivePanel)):""),14,Green,34,localize:false);
            if(game.EliGridCanFile&&JournalFileButton(x,"File feeder comparison"))game.Tell(game.FileEliGrid());
            if(game.EliGridActive&&!game.EliGridCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.EliGridTracking,48,16))game.TrackEliGrid();
        }
        void NoaWildNotebook(float x)
        {
            Text(x,402,410,"Tracks in the silence",18,Gold,28);
            Text(x,432,410,game.NoaWildObjective,17,Gold,35);
            Text(x,470,405,game.NoaWildInstruction,16,Ivory,110);
            Text(x,580,405,Tr("Distinct physical observations")+"  "+game.NoaWildObservations+" / 2",15,Green,28,localize:false);
            if(game.NoaWildCanFile&&JournalFileButton(x,"File wildlife record"))game.Tell(game.FileNoaWild());
            if(game.NoaWildActive&&!game.NoaWildCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.NoaWildTracking,48,16))game.TrackNoaWild();
        }
        void NoaWinterNotebook(float x)
        {
            Text(x,402,410,"Before the thaw",18,Gold,28);
            Text(x,432,410,game.NoaWinterObjective,17,Gold,35);
            Text(x,470,405,game.NoaWinterInstruction,16,Ivory,110);
            if(game.noaWinterPreparedAt>0)Text(x,580,405,Tr("Frost trail checks")+"  "+game.NoaWinterChecks+" / "+Expedition.NoaWinterPosts.Length,15,Green,28,localize:false);
            if(game.NoaWinterCanFile&&JournalFileButton(x,"File winter survey"))game.Tell(game.FileNoaWinter());
            if(game.NoaWinterActive&&!game.NoaWinterCanFile&&Button(x,653,198,"Track",game.tracking==Expedition.NoaWinterTracking,48,16))game.TrackNoaWinter();
        }
        void HenReportNotebook(float x)
        {
            Text(x,402,410,"ROWAN'S ORCHARD MEAL",18,Gold,28);
            Text(x,432,410,game.HenReportActive?game.HenReportObjective:game.HenReportLabel,17,Gold,35);
            Text(x,470,405,game.HenReportInstruction,16,Ivory,116);
            if(game.henReportMealAt>0)
            {
                int at=(int)game.henReportMealAt;
                Text(x,587,405,Tr("Recorded meal")+"   "+Tr("Day")+" "+at/1440+"   "+(at%1440/60).ToString("00")+":"+(at%60).ToString("00"),15,Green,30,localize:false);
            }
            else if(game.HenReportActive)
                Text(x,587,405,Tr("Eggs in nest")+"   "+game.henEggs+"/2",15,Green,30,localize:false);
            if(game.HenReportActive)
            {
                if(game.HenReportReady&&Button(x,618,405,"File orchard meal report",true,33,15))game.Tell(game.FileHenReport());
                if(Button(x,653,198,"Track",game.tracking==Expedition.HenReportTracking,48,16))game.TrackHenReport();
            }
        }

        void FortMissionNotebook(float x)
        {
            Text(x,402,410,"FORT ASHFALL EVACUATION",18,Gold,28);
            Text(x,432,410,game.FortMissionActive?game.FortMissionObjective:game.FortMissionLabel,17,Gold,35);
            Text(x,470,405,game.FortMissionInstruction,16,Ivory,126);
            if(game.FortMissionActive)
            {
                if(game.FortCanFile(true)&&Button(x,618,405,"File clear-at-the-time report",true,33,15))game.Tell(game.FileFortMission(true));
                else if(game.FortCanFile(false)&&Button(x,618,405,"File compound caution",true,33,15))game.Tell(game.FileFortMission(false));
                if(Button(x,653,198,"Track",game.tracking==Expedition.FortMissionTracking,48,16))game.TrackFortMission();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
        }
        void MarcusWatchNotebook(float x)
        {
            Text(x,402,410,"MARCUS'S WATCH REPORT",18,Gold,28);
            Text(x,432,410,game.MarcusWatchActive?game.MarcusWatchObjective:game.MarcusWatchLabel,17,Gold,35);
            Text(x,470,405,game.MarcusWatchInstruction,16,Ivory,114);
            if(game.marcusWatchCount>0)
                Text(x,585,405,Tr("Initial sightings")+" "+game.marcusWatchCount+
                    (game.marcusWatchSurveyCount>=0?" • "+Tr("Last survey")+" "+game.marcusWatchSurveyCount:""),15,Green,29,localize:false);
            if(game.MarcusWatchActive)
            {
                if(game.MarcusSurveyReady&&Button(x,FieldJournalLayout.FullActionTop,131,"Survey the sighting",true,FieldJournalLayout.FullActionHeight,14))game.Tell(game.SurveyMarcusWatch());
                if(game.MarcusWatchReady&&Button(x+137,FieldJournalLayout.FullActionTop,131,game.marcusWatchSurveyCount>0?"File caution report":"File none seen report",true,FieldJournalLayout.FullActionHeight,14))game.Tell(game.FileMarcusWatch(game.marcusWatchSurveyCount>0));
                if(Button(x,FieldJournalLayout.FooterTop,198,"Track",game.tracking==Expedition.MarcusWatchTracking,48,16))game.TrackMarcusWatch();
                if(game.marcusWatchSurveyCount>=0&&Button(x+274,FieldJournalLayout.FullActionTop,131,"Track sighting",false,FieldJournalLayout.FullActionHeight,14))game.TrackMarcusSighting();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
        }
        void IrisDispatchNotebook(float x)
        {
            Text(x,402,277,"IRIS'S DELIVERY LEDGER",18,Gold,28);
            if(Button(x+280,398,125,"First report",false,30,14)){irisDispatchPage=false;return;}
            Text(x,432,410,game.IrisDispatchActive?game.IrisDispatchObjective:game.IrisDispatchLabel,17,Gold,35);
            Text(x,470,405,game.IrisDispatchInstruction,16,Ivory,126);
            if(game.IrisDispatchHasReceipt)
                Text(x,588,405,Tr(Pack.Labels[game.irisDeliveryItem])+" × "+game.irisDeliveryAmount+"   /   "+Tr(game.Base(game.irisDeliveryDestination).Name),15,Green,30,localize:false);
            if(game.IrisDispatchActive)
            {
                if(game.IrisDispatchCanFile(true)&&Button(x,618,405,"File relief delivery",true,33,15))game.Tell(game.FileIrisDispatch(true));
                else if(game.IrisDispatchCanFile(false)&&Button(x,618,405,"File rebuilding delivery",true,33,15))game.Tell(game.FileIrisDispatch(false));
                if(Button(x,653,198,"Track",game.tracking==Expedition.IrisDispatchTracking,48,16))game.TrackIrisDispatch();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
        }
        void IrisAuditNotebook(float x)
        {
            Text(x,402,410,"IRIS'S MALL AUDIT",18,Gold,28);
            Text(x,432,410,game.IrisAuditActive?game.IrisAuditObjective:game.IrisAuditLabel,17,Gold,35);
            Text(x,470,405,game.IrisAuditInstruction,16,Ivory,126);
            if(game.IrisAuditCache is Fitting cache)
                Text(x,588,405,Tr(Pack.Labels[(int)cache.loot])+" • "+Tr("Remaining stock")+" "+game.IrisAuditRemaining+
                    " • "+Tr("Personally recovered")+" "+game.irisAuditTaken,15,Green,30,localize:false);
            if(game.IrisDispatchDiscovered&&Button(x,653,198,"Second chapter",true,48,16))irisDispatchPage=true;
            if(game.IrisAuditActive)
            {
                if(game.IrisAuditCanFile(true)&&Button(x,618,405,"File reserve left",true,33,15))game.Tell(game.FileIrisAudit(true));
                else if(game.IrisAuditCanFile(false)&&Button(x,618,405,"File empty cache",true,33,15))game.Tell(game.FileIrisAudit(false));
                if(Button(x,653,198,"Track",game.tracking==Expedition.IrisAuditTracking,48,16))game.TrackIrisAudit();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
        }
        void LinhGardenNotebook(float x)
        {
            Text(x,402,410,"LINH'S FIRST HARVEST",18,Gold,28);
            Text(x,432,410,game.LinhGardenActive?game.LinhGardenObjective:game.LinhGardenLabel,17,Gold,35);
            Text(x,470,405,game.LinhGardenInstruction,16,Ivory,126);
            if(game.linhGardenCrop>=0&&game.linhGardenCrop<Seed.All.Length)
                Text(x,588,405,Tr(Seed.All[game.linhGardenCrop].name)+" × "+game.linhGardenYield+
                    (game.linhGardenNextCrop>=0?" • "+Tr("Next sowing")+": "+Tr(Seed.All[game.linhGardenNextCrop].name):""),15,Green,30,localize:false);
            if(game.LinhGardenActive)
            {
                if(game.LinhGardenReady&&Button(x,618,405,"File harvest report",true,33,15))game.Tell(game.FileLinhGarden());
                if(Button(x,653,198,"Track",game.tracking==Expedition.LinhGardenTracking,48,16))game.TrackLinhGarden();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
        }
        void RegentVigilNotebook(float x)
        {
            Text(x,402,410,"REGENT'S LAST AUDIENCE",18,Gold,28);
            Text(x,432,410,game.RegentVigilActive?game.RegentVigilObjective:game.RegentVigilLabel,17,Gold,35);
            Text(x,470,405,game.RegentVigilInstruction,16,Ivory,126);
            if(game.RegentVigilActive)
            {
                if(game.RegentStandingVigilReady&&Button(x,612,405,"Stand vigil for 10 minutes",true,33,15))game.Tell(game.StandRegentVigil());
                else if(game.RegentVigilCanFile(true)&&Button(x,612,405,"File the screen lit",true,33,15))game.Tell(game.FileRegentVigil(true));
                else if(game.RegentVigilCanFile(false)&&Button(x,612,405,"File the cinema dark",true,33,15))game.Tell(game.FileRegentVigil(false));
                if(Button(x,653,198,"Track",game.tracking==Expedition.RegentVigilTracking,48,16))game.TrackRegentVigil();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
        }
        void PrisonReviewNotebook(float x)
        {
            Text(x,402,410,"OWEN'S PRISON REVIEW",18,Gold,28);
            Text(x,432,410,game.PrisonReviewActive?game.PrisonReviewObjective:game.PrisonReviewLabel,17,Gold,35);
            Text(x,470,405,game.PrisonReviewInstruction,16,Ivory,126);
            if(game.PrisonReviewActive)
            {
                if(game.PrisonReviewCanFile(true)&&Button(x,612,405,"File open escape routes",true,33,15))game.Tell(game.FilePrisonReview(true));
                else if(game.PrisonReviewCanFile(false)&&Button(x,612,405,"File closed empty gates",true,33,15))game.Tell(game.FilePrisonReview(false));
                if(Button(x,653,198,"Track",game.tracking==Expedition.PrisonReviewTracking,48,16))game.TrackPrisonReview();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
        }
        void PondSurveyNotebook(float x)
        {
            Text(x,402,410,"REEDWATER SURVEY",18,Gold,28);
            Text(x,432,410,game.PondSurveyActive?game.PondSurveyObjective:game.PondSurveyLabel,17,Gold,35);
            Text(x,470,405,game.PondSurveyInstruction,16,Ivory,118);
            Text(x,588,405,Tr("Current water level")+" "+game.pondLevel.ToString("0.0")+(game.pondSurveyReading>0?"  •  "+Tr("Recorded water level")+" "+game.pondSurveyReading.ToString("0.0"):""),15,Green,30,localize:false);
            if(game.PondSurveyReady&&Button(x,618,198,"File survey",true,33,15))game.Tell(game.FilePondSurvey());
            if(game.PondSurveyActive&&Button(x,653,198,"Track",game.tracking==Expedition.PondSurveyTracking,48,16))game.TrackPondSurvey();
            if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
        }
        void ResponseEngineNotebook(float x)
        {
            Text(x,402,410,"MATEO'S RESPONSE ENGINE",18,Gold,28);
            Text(x,432,410,game.ResponseEngineActive?game.ResponseEngineObjective:game.ResponseEngineLabel,17,Gold,35);
            Text(x,470,405,game.ResponseEngineInstruction,16,Ivory,118);
            if(game.ResponseEngineActive&&game.ResponseEngine is Vehicle engine)
            {
                Text(x,588,405,Tr("Engine")+" "+engine.parts[0]+"%   •   "+Tr("Road test")+" "+game.responseEngineDriven.ToString("0.0")+"/"+Expedition.ResponseTestMeters+" m",15,Green,30,localize:false);
                if(game.ResponseEngineReady&&Button(x,618,198,"File engine report",true,33,15))game.Tell(game.FileResponseEngine());
                if(Button(x,653,198,"Track",game.tracking==Expedition.ResponseEngineTracking,48,16))game.TrackResponseEngine();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
            else if(game.responseEngineStatus==Expedition.ResponseFiled&&game.Base(game.responseEngineBase) is Settlement b)
                Text(x,600,405,b.Name,17,Green,30,localize:false);
        }
        void ReadingCornerNotebook(float x)
        {
            Text(x,402,410,"MAYA'S READING CORNER",18,Gold,28);
            Text(x,432,410,game.ReadingCornerActive?game.ReadingCornerObjective:game.ReadingCornerLabel,17,Gold,35);
            Text(x,470,405,game.ReadingCornerInstruction,17,Ivory,119);
            if(game.ReadingCornerActive)
            {
                Text(x,588,405,Tr("Library books recovered")+"   "+game.ReadingRecoveredBooks+"/6   •   "+Tr("Book in pack")+" "+game.bag.Count(Item.Journal),15,Green,30,localize:false);
                if(game.ReadingCornerReady&&Button(x,618,198,"Give Maya a book",true,33,15))game.Tell(game.GiveReadingCornerBook());
                if(Button(x,653,198,"Track",game.tracking==Expedition.ReadingCornerTracking,48,16))game.TrackReadingCorner();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,20);
            }
            else if(game.readingCornerStatus==Expedition.ReadingGifted&&game.Base(game.readingCornerBase) is Settlement b)
                Text(x,600,405,b.Name,17,Green,30,localize:false);
        }
        void RecoveryEpilogueNotebook(float x)
        {
            Text(x,402,410,game.RecoveryEpilogueFiled?game.RecoveryEpilogueLabel:"THE COUNTY SURVIVES",18,Gold,28);
            if(!game.recoveryGoalAchieved)
            {Text(x,445,405,game.RecoveryEpilogueInstruction,17,Ivory,100);return;}
            Text(x,430,405,game.RecoveryEpilogueReflection,16,Gold,60);
            Text(x,490,405,game.RecoveryEpilogueInstruction,15,Ivory,83);
            var summary=game.RecoveryEpilogueFiled?game.RecoveryEpilogueRecorded:game.RecoveryEpilogueLive();
            string when=game.RecoveryEpilogueFiled?Tr("At filing")+"   "+Tr("Day")+" "+game.recoveryEpilogueDay:Tr("Current recovery");
            Text(x,572,405,when+"   •   "+Tr("Stabilized districts")+" "+summary.stable+"/9",14,Green,23,localize:false);
            Text(x,594,405,Tr("Claims")+" "+summary.claims+"   •   "+Tr("Residents")+" "+summary.residents+"   •   "+Tr("Trusted partners")+" "+summary.trusted+"   •   "+Tr("Services")+" "+summary.ServiceCount+"/7",12,Green,23,localize:false);
            if(game.RecoveryEpilogueActive)
            {
                if(Button(x,617,198,"Mutual-aid charter",true,34,14))game.Tell(game.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter));
                if(Button(x+211,617,207,"Local refuge charter",true,34,14))game.Tell(game.FileRecoveryEpilogue(Expedition.RecoveryRefugeCharter));
                if(Button(x,653,198,"Track",game.tracking==Expedition.RecoveryEpilogueTracking,48,16))game.TrackRecoveryEpilogue();
                if(game.noticeTime>0)Text(x,702,405,Message(game.notice),13,Green,21);
            }
            else
            {
                Text(x,617,405,game.RecoveryServiceText(summary.services),14,Green,35);
                Text(x,652,198,game.RecoveryEpiloguePersonalLabel,14,Gold,35);
            }
        }
        void FlightReliefNotebook(float x)
        {
            Text(x,402,410,"GROUNDED FLIGHT RELIEF",18,Gold,28);
            Text(x,432,410,game.FlightReliefObjective,17,Gold,34);
            Text(x,470,405,game.FlightReliefInstruction,16,Ivory,94);
            if(game.flightReliefResolution!=0&&game.Base(game.flightReliefReportBase) is Settlement baseFiled)
                Text(x,570,405,baseFiled.Name,16,Green,28,localize:false);
            if(game.FlightReliefActive)
            {
                Text(x,565,405,Tr("Bandage")+" "+game.FlightRecoveredBandages+"/2  •  "+Tr("Med kit")+" "+game.FlightRecoveredKits+"/2",15,Green,29);
                if(game.FlightReliefReady)
                {
                    if(Button(x,598,198,"File without donation",true,42,15))game.Tell(game.FileFlightRelief(false));
                    if(Button(x+211,598,207,"Donate one bandage",true,42,15))game.Tell(game.FileFlightRelief(true));
                    if(Button(x,653,198,"Track",game.tracking==Expedition.FlightReliefTracking))game.TrackFlightRelief();
                }
                else if(Button(x,653,198,"Track",game.tracking==Expedition.FlightReliefTracking))game.TrackFlightRelief();
                if(game.noticeTime>0)Text(x,641,405,Message(game.notice),13,Green,15);
            }
        }
        void MedicalAppealNotebook(float x)
        {
            Text(x,402,410,"MEDICAL APPEAL",18,Gold,28);
            var patient=game.MedicalPatient;
            if(patient!=null)Text(x,432,410,patient.Name+"   /   "+(game.MedicalAppealBase?.Name??Tr("Settlements")),17,Gold,28,localize:false);
            Text(x,462,405,game.LastShiftReserveAvailable?"A kit remains from the Last Shift. Reach the patient to decide whether to use it.":game.MedicalAppealInstruction,16,Ivory,game.LastShiftReserveAvailable?58:103);
            if(game.MedicalAppealActive&&patient!=null)
            {
                Text(x,565,405,Tr("Health")+" "+Mathf.CeilToInt(patient.hp)+"%   •   "+Tr(patient.TraumaLabel),16,Red,30);
                if(Button(x,599,128,"Track",game.tracking==Expedition.MedicalAppealTracking,42,16))game.TrackMedicalAppeal();
                if(Button(x+137,599,130,"Bandage",true,42,15))game.Tell(game.TreatMedicalAppeal(Item.Bandage));
                if(game.LastShiftReserveAvailable&&Button(x,524,200,"Use reserve kit",true,35,15))game.Tell(game.UseLastShiftReserve());
                if(Button(x+276,599,142,"Med kit",true,42,15))game.Tell(game.TreatMedicalAppeal(Item.Kit));
                if(game.noticeTime>0)Text(x,641,405,Message(game.notice),13,Green,15);
            }
        }
        void RaidRecoveryNotebook(float x)
        {
            Text(x,427,410,"RAID RECOVERY",18,Gold,28);
            var b=game.RaidRecoveryBase;var s=game.RaidRecoveryFence;
            Text(x,456,410,b?.Name??Tr("Settlements"),17,Gold,28);
            Text(x,488,405,game.RaidRecoveryInstruction,16,Ivory,106);
            if(game.RaidRecoveryActive&&s!=null)
            {
                Text(x,596,405,Tr("Palisade")+"   "+Mathf.CeilToInt(s.hp)+" / "+Mathf.CeilToInt(s.MaxHealth),16,Green,30);
                if(Button(x,653,198,"Track",game.tracking==Expedition.RaidRecoveryTracking))game.TrackRaidRecovery();
            }
        }
        void CommunityAidNotebook(float x)
        {
            var b=game.CommunityAidBase;
            Text(x,402,410,"COMMUNITY AID",18,Gold,28);
            Text(x,432,410,(b?.Name??Tr("Settlements"))+"   /   "+Tr(game.CommunityAidLabel),17,Gold,28);
            Text(x,462,405,game.CommunityAidInstruction,17,Ivory,106);
            if(game.CommunityAidActive)
            {
                string goods=Tr(Pack.Labels[(int)game.CommunityAidItem]);
                Text(x,568,405,goods+"   "+game.CommunityAidRemaining+" / "+game.communityRequested+"   •   "+Tr("Hours remaining")+" "+game.CommunityAidHours,14,Green,27);
                if(Button(x,598,128,"Track",game.tracking==Expedition.CommunityAidTracking,40,15))game.TrackCommunityAid();
                if(!game.communityPledged&&Button(x+137,598,130,"Pledge relief",false,40,15))game.PledgeCommunityAid();
                if(Button(x+276,598,142,"Deliver relief",true,40,15))game.Tell(game.DeliverCommunityAid());
                if(game.noticeTime>0)Text(x,638,405,Message(game.notice),13,Green,15);
            }
            else if(game.communityAidEverFulfilled)Text(x,577,405,"First relief reward earned • 2 skill points",16,Green,54);
            if(Button(x,653,198,"Aid network",false,48,16)){Show(ScreenMode.Camp);section=7;response="";}
        }

        void PumpBlackoutNotebook(float x)
        {
            Text(x,402,410,"PUMP BLACKOUT RELIEF",18,Gold,28);
            Text(x,432,410,Tr("Municipal pump house")+"   /   "+Tr(game.PumpBlackoutLabel),17,Gold,28);
            Text(x,464,405,game.PumpBlackoutInstruction,17,Ivory,113);
            if(game.PumpBlackoutActive)
            {
                Text(x,579,405,game.PumpBlackoutObjective,17,Green,52);
                if(Button(x,653,198,"Track",game.tracking==Expedition.BlackoutMissionTracking,48,16))game.TrackPumpBlackout();
            }
            else if(game.PumpBlackoutCompleted)Text(x,586,405,"Restored once • 2 skill points",17,Green,52);
        }

        void CourierNotebook(float x,Resident p)
        {
            Text(x,402,410,"COURIER DISTRESS",18,Gold,28);
            if(p!=null&&p.courierIncidentKnown)
            {
                Text(x,432,410,p.Name+"   /   "+Tr(game.CourierIncidentLabel(p)),17,Gold,26);
                Text(x,461,405,game.CourierIncidentInstruction(p),17,Ivory,97);
                string cargo=p.courier.HasCargo?game.CourierCargo(p):"No cargo";
                Text(x,559,405,Tr("Cargo")+": "+Message(cargo)+"   /   HP "+Mathf.CeilToInt(p.hp),15,Green,27);
                if(game.CourierIncidentOpen(p))
                {
                    if(Button(x,595,198,"Track",game.tracking==Expedition.CourierMissionTracking,43,16))game.TrackCourierIncident();
                    if(p.courierIncident==Expedition.CourierNeedsAid&&Button(x+211,595,207,"Treat courier",true,43,16))
                        game.Tell(game.TreatCourierMission());
                    if(p.courierIncident==Expedition.CourierFallen&&Button(x+211,595,207,"Recover cargo",true,43,16))
                        game.Tell(game.RecoverCourierMissionCargo());
                }
                if(game.noticeTime>0)Text(x,638,405,Message(game.notice),13,Green,15);
                if(game.CourierIncidentCount>1&&Button(x,653,198,"Next courier call",false,48,16))game.NextCourierIncident();
            }
            else Text(x,447,405,game.CourierIncidentInstruction(null),18,Ivory,124);
        }

        void RecoveryPanel(float a)
        {
            int stabilized=game.StabilizedDistricts;
            Text(a+28,183,477,"REGIONAL RECOVERY   /   "+stabilized+" of "+Expedition.RecoveryGoal+" stabilized",19,Coal,29);
            if(game.recoveryGoalAchieved)
            {
                if(Button(a+28,214,477,"Recovery milestone achieved • Read epilogue",false,28,14))
                {chroniclePage=true;personalPage=false;chronicleChoice=11;}
            }
            else Text(a+28,214,477,"Build three stable districts, then complete the original water mission.",14,0x4c5840,33);
            for(int i=0;i<9;i++)
            {
                float y=246+i*30;
                if(Button(a+28,y,477,County.Names[i]+"   •   "+game.RecoveryLabel(i),i==recoveryDistrict,28,15))recoveryDistrict=i;
            }
            var status=game.RecoveryDistrict(recoveryDistrict);
            if(status.tier>0)
            {
                Text(a+28,518,477,$"{status.bases} claims  •  {status.residents} present  •  {status.threats} ground-level infected",15,Coal,25);
                Text(a+28,549,477,game.RecoveryServiceText(status.services),15,0x4c5840,32);
            }
            Text(a+28,586,477,game.RecoveryNext(recoveryDistrict),16,Coal,58);
            if(Button(a+28,652,477,"Show sector on map",true,46,16))
            {
                Show(ScreenMode.Map);chartScale=3.2f;
                pan=new Vector2(-(recoveryDistrict%3-1)*60,(recoveryDistrict/3-1)*60)*chartScale;
            }
        }
        void FieldLeadsPanel(float a)
        {
            int active=game.ActiveFieldLead;
            if(active!=0)selectedLead=active;
            for(int id=Expedition.RangerLead;id<=Expedition.ReconLead;id++)
            {
                string state=id==active?(game.FieldLeadReady?"RETURN":"ACTIVE"):
                    game.FieldLeadPaidDay(id)>=game.day?"FILED":"LEAD";
                if(Button(a+27,184+(id-1)*31,477,state+"   /   "+Expedition.FieldLeadName(id),
                    id==selectedLead,28,15) && active==0)selectedLead=id;
            }
            Text(a+28,376,472,active==0?Expedition.FieldLeadDescription(selectedLead):game.FieldLeadInstruction,17,Coal,96);
            Text(a+28,476,472,"Shelter locker reward   /   "+Expedition.FieldLeadReward(selectedLead),17,0x4c5840,40);
            if(active==0)
            {
                if(!game.Done)Text(a+28,526,472,"Complete the clinic supply run to uncover these leads.",17,Coal,64);
                else if(game.FieldLeadPaidDay(selectedLead)>=game.day)Text(a+28,526,472,"Already filed today. A fresh report can be filed on a later in-game day.",17,Coal,64);
                else if(!game.FieldLeadHome)Text(a+28,526,472,"Read this here, then accept the lead at the shelter when it is safe.",17,Coal,64);
                else if(Button(a+29,607,471,"Accept field lead",true,57,19))game.StartFieldLead(selectedLead);
            }
            else
            {
                if(game.FieldLeadReady && game.FieldLeadHome)
                {
                    if(Button(a+29,531,471,"File report at shelter",true,52,18))game.TurnInFieldLead();
                    if(game.noticeTime>0)Text(a+28,588,472,Message(game.notice),15,Coal,40);
                }
                if(Button(a+29,638,224,"Show lead on map",true,48,17) && game.FieldLeadDestination(out float tx,out float tz))
                {
                    Show(ScreenMode.Map);pan=new Vector2(-tx,tz)*chartScale;
                }
                if(game.FieldLeadHome && Button(a+268,638,232,"Set lead aside",false,48,17))game.LeaveFieldLead();
            }
        }
        bool specializationsOpen,pointLedgerOpen,ledgerSpentOpen,practiceGuideOpen;
        PlayerSkill practiceGuideSkill;
        int skillLedgerPage,specializationPage;
        Expedition skillLedgerRun;
        void SkillsPanel(float x)
        {
            Text(x,116,472,Tr("Skill points available")+"    "+game.SkillPointsAvailable,23,Gold,34);
            Text(x,148,472,Tr("Exploration")+" "+game.ExplorationSkillPoints+"  •  "+Tr("Missions")+" "+game.MissionSkillPoints+"  •  "+Tr("Training")+" "+game.TrainingSkillPoints+"  •  "+Tr("Spent")+" "+game.SkillPointsSpent,15,Green,30);
            if(skillLedgerRun!=game){skillLedgerRun=game;pointLedgerOpen=ledgerSpentOpen=practiceGuideOpen=false;skillLedgerPage=specializationPage=0;}
            if(Button(x,179,151,"Skill practice",!specializationsOpen&&!pointLedgerOpen,34,15)){specializationsOpen=pointLedgerOpen=practiceGuideOpen=false;}
            if(Button(x+160,179,151,"Specializations",specializationsOpen&&!pointLedgerOpen,34,15)){specializationsOpen=true;pointLedgerOpen=practiceGuideOpen=false;}
            if(Button(x+320,179,152,"Point ledger",pointLedgerOpen,34,15)){pointLedgerOpen=true;practiceGuideOpen=false;}
            if(pointLedgerOpen){SkillLedgerPanel(x);return;}
            if(practiceGuideOpen){PracticeGuidePanel(x);return;}
            if(specializationsOpen)SpecializationPanel(x);
            else for(int i=0;i<3;i++)
            {
                var skill=(PlayerSkill)i;var progress=SkillPracticeGuide.Progress(game,skill);int rank=progress.Rank,xp=progress.XP,talent=game.TalentRank(skill),cost=game.SkillPointCost(skill),y=219+i*137;
                Panel(new Rect(x,y,471,1),Tint(0x454b3b));
                Text(x,y+2,342,Tr(Expedition.SkillName(skill))+"   /   "+Tr("Rank")+" "+rank+" / 3",20,Gold,29);
                Text(x+365,y+2,104,xp+" / "+Expedition.SkillExperienceLimit+" XP",15,Green,29);
                Panel(new Rect(x,y+34,471,6),Tint(0x333c35));Panel(new Rect(x,y+34,471f*xp/Expedition.SkillExperienceLimit,6),Tint(Green));
                foreach(int threshold in Expedition.SkillThresholds)Panel(new Rect(x+Mathf.Min(468,471f*threshold/Expedition.SkillExperienceLimit),y+31,2,12),Tint(Gold));
                string benefit=i==0?Tr("Gather time")+" −"+Mathf.RoundToInt((1-game.GatherMultiplier)*100)+"%   /   "+Tr("Quiet footstep noise")+" −"+Mathf.RoundToInt((1-game.QuietFootMultiplier)*100)+"%":
                    i==1?Tr("Wound treatment bonus")+" +"+game.CareBonus*2+"–"+game.CareBonus*3:Tr("Manual construction speed")+" +"+Mathf.RoundToInt((game.WorkshopMultiplier-1)*100)+"%";
                Text(x,y+43,471,benefit,15,Ivory,29);
                TalentPurchaseRow(x,y+73,(TalentPath)i,talent,cost);
                Text(x,y+113,471,Tr("Today")+"   "+progress.Today+" / "+Expedition.SkillDailyLimit+" XP"+(progress.Mastered?"   •   "+Tr("Mastered"):
                    "   •   "+progress.XPToNext+" "+Tr("XP to next rank")+(progress.CanEarnToday==0?"   •   "+Tr("Daily cap reached"):"")),14,Green,21,localize:false);
            }
            if(specializationsOpen)Text(x,645,472,"Point-only talents use the same earned skill points. No additional XP category.",16,Gold,52);
            else
            {
                if(Button(x,645,76,"Skill guide",false,38,11))practiceGuideOpen=true;
                for(int i=3;i<8;i++)
                {
                    var skill=(PlayerSkill)i;
                    if(Button(x+79*(i-2),645,76,Tr(Expedition.SkillName(skill))+" "+game.SkillRank(skill)+"/3",false,38,10))
                    {practiceGuideSkill=skill;practiceGuideOpen=true;}
                }
                Text(x,684,472,"Practice XP and permanent talent points are separate.",14,Green,21);
            }
            if(game.noticeTime>0 && (game.notice.StartsWith("Talent developed",System.StringComparison.Ordinal)||game.notice=="Not enough skill points"))
                Text(x,706,472,Message(game.notice),15,Green,28);
        }
        void PracticeGuidePanel(float x)
        {
            for(int i=0;i<8;i++)
            {
                var skill=(PlayerSkill)i;
                if(Button(x+i*59f,222,57,Expedition.SkillName(skill),practiceGuideSkill==skill,34,10))practiceGuideSkill=skill;
            }
            var p=SkillPracticeGuide.Progress(game,practiceGuideSkill);
            Text(x,262,472,Tr("Rank")+" "+p.Rank+" / 3   •   "+p.XP+" / "+Expedition.SkillExperienceLimit+" XP",20,Gold,34,localize:false);
            Text(x,296,472,Tr("Today")+" "+p.Today+" / "+Expedition.SkillDailyLimit+" XP   •   "+Tr("XP still earnable today")+" "+p.CanEarnToday,16,Green,30,localize:false);
            string next=p.Mastered?Tr("Mastered"):p.XPToNext+" "+Tr("XP to next rank")+"   •   "+Tr(p.CanRankToday?"Reachable today":p.CanEarnToday==0?"Daily cap reached":"More than today's allowance");
            Text(x,327,472,next,16,p.Mastered||p.CanRankToday?Green:Gold,30,localize:false);
            Text(x,356,472,SkillPracticeGuide.RankEffect(practiceGuideSkill),16,Ivory,51);
            Text(x,411,472,"Actions that earn practice XP",17,Gold,28);
            if(practiceGuideSkill==PlayerSkill.Fitness)
                Text(x,488,472,Tr("Sprint progress")+"   "+game.FitnessPracticeDistance.ToString("0.0")+" / "+Expedition.FitnessMetersPerXP+" m",16,Green,28,localize:false);
            var actions=SkillPracticeGuide.Actions(practiceGuideSkill);
            for(int i=0;i<actions.Count;i++)
            {
                float y=SkillPracticeGuide.ActionRowY(i);var action=actions[i];
                Panel(new Rect(x,y,471,1),Tint(0x454b3b));
                Text(x,y+1,380,action.Description,14,Ivory,SkillPracticeGuide.ActionRowHeight);
                Text(x+387,y+1,84,"+"+action.NominalXP+" XP",16,Green,SkillPracticeGuide.ActionRowHeight,TextAnchor.MiddleRight);
            }
            if(practiceGuideSkill==PlayerSkill.Workshop)
            {
                string title=Tr(game.ExpertMendingUnlocked?"Mastery unlocked":"Rank 3 mastery unlock");
                Text(x,SkillPracticeGuide.RequirementY,472,title+"   •   "+Tr(SkillPracticeGuide.MasteryUnlock(practiceGuideSkill)),15,game.ExpertMendingUnlocked?Green:Gold,45,localize:false);
            }
            else Text(x,SkillPracticeGuide.RequirementY,472,SkillPracticeGuide.Requirement(practiceGuideSkill),15,Green,45);
            Text(x,680,472,"Listed XP is before daily and mastery limits.",14,Gold,22);
            if(Button(x,704,472,"Back to skills",false,37,16))practiceGuideOpen=false;
        }
        void SkillLedgerPanel(float x)
        {
            if(Button(x,222,230,"Earned points",!ledgerSpentOpen,35,16)){ledgerSpentOpen=false;skillLedgerPage=0;}
            if(Button(x+241,222,231,"Spent points",ledgerSpentOpen,35,16))ledgerSpentOpen=true;
            if(ledgerSpentOpen)
            {
                Text(x,261,472,Tr("Spent points")+"   "+game.SkillPointsSpent,20,Gold,35);
                var rows=game.SpentSkillLedger();
                for(int i=0;i<rows.Count;i++)
                {
                    var row=rows[i];float y=TalentScreenLayout.SpentY(i);
                    Panel(new Rect(x,y,471,1),Tint(0x454b3b));
                    Text(x,y+2,340,row.Title,18,Ivory,23);
                    Text(x,y+24,340,Tr("Talent rank")+"   "+row.Rank+" / "+Expedition.MaximumTalentRank,13,Green,19,localize:false);
                    Text(x+350,y+4,121,(row.Points>0?"−":"")+row.Points+" "+Tr("pts"),18,Gold,34,TextAnchor.MiddleRight,localize:false);
                }
                Text(x,640,472,"Each talent costs 3, 5, then 7 points. Practice XP is separate.",16,Green,70);
                return;
            }
            var claims=game.EarnedSkillLedger();
            const int pageSize=8;
            int pages=Mathf.Max(1,(claims.Count+pageSize-1)/pageSize);
            skillLedgerPage=Mathf.Clamp(skillLedgerPage,0,pages-1);
            Text(x,261,472,Tr("Earned points")+"   "+game.SkillPointsEarned+" / "+Expedition.MaximumSkillPoints+"    •    "+Tr("Reward claims")+" "+claims.Count,19,Gold,35,localize:false);
            int first=skillLedgerPage*pageSize;
            for(int i=first;i<Mathf.Min(first+pageSize,claims.Count);i++)
            {
                var row=claims[i];float y=299+(i-first)*39;
                Panel(new Rect(x,y,471,1),Tint(0x454b3b));
                Text(x,y+1,353,row.Title,16,Ivory,22);
                Text(x,y+21,353,row.Category,12,Green,17);
                Text(x+354,y+3,117,"+"+row.Points+" "+Tr("pts"),18,Gold,32,TextAnchor.MiddleRight,localize:false);
            }
            if(claims.Count==0)Text(x,308,472,"No reward claims yet.",18,Green,53);
            if(skillLedgerPage>0&&Button(x,620,136,"‹",false,38,22))skillLedgerPage--;
            Text(x+151,620,170,(skillLedgerPage+1)+" / "+pages,17,Gold,38,TextAnchor.MiddleCenter);
            if(skillLedgerPage+1<pages&&Button(x+336,620,136,"›",false,38,22))skillLedgerPage++;
            Text(x,664,472,"Only earned claims appear. Revisits and repeated reports do not pay again.",14,Green,32);
            Text(x,699,472,"Unique training notes earn one point each.",15,Gold,28);
        }
        void TalentPurchaseRow(float x,float y,TalentPath path,int rank,int cost)
        {
            Text(x,y,226,Tr("Talent rank")+" "+rank+" / "+Expedition.MaximumTalentRank,18,Gold,37);
            if(cost==0)Text(x+242,y,229,"Talent mastered",15,Green,37,TextAnchor.MiddleCenter);
            else if(game.SkillPointsAvailable>=cost)
            {
                if(Button(x+242,y,229,Tr("Develop")+" • "+cost+" "+Tr("pts"),true,37,16))game.TrainTalent(path);
            }
            else Text(x+242,y,229,Tr("Requires")+" "+cost+" "+Tr("pts"),16,Green,37,TextAnchor.MiddleCenter);
        }
        void SpecializationPanel(float x)
        {
            int pages=TalentScreenLayout.SpecializationPageCount;
            specializationPage=Mathf.Clamp(specializationPage,0,pages-1);
            if(specializationPage>0&&Button(x,218,65,"‹",false,30,22))specializationPage--;
            Text(x+72,218,328,(specializationPage+1)+" / "+pages,16,Gold,30,TextAnchor.MiddleCenter);
            if(specializationPage+1<pages&&Button(x+407,218,65,"›",false,30,22))specializationPage++;
            for(int i=TalentScreenLayout.SpecializationFirst(specializationPage);i<TalentScreenLayout.SpecializationEnd(specializationPage);i++)
            {
                var path=(TalentPath)i;bool weather=path==TalentPath.Weatherwise,nutrition=path==TalentPath.Nutrition,endurance=path==TalentPath.Endurance;
                int rank=game.TalentRank(path),cost=game.SkillPointCost(path),percent=endurance?5:7;
                float y=TalentScreenLayout.SpecializationY(i);
                Panel(new Rect(x,y,471,TalentScreenLayout.SpecializationCardHeight),Tint(0x303a32));
                Text(x+12,y+2,447,Expedition.TalentName(path),20,Gold,25);
                string description=weather?"Dry clothes at a stove or warm by a lit campfire in less time. Fixed recovery and plank cost stay the same.":
                    nutrition?"Fresh prepared meals satisfy more hunger. Stale meals and other foods are unchanged.":
                    endurance?"Run longer before stamina runs out. Does not reduce combat or other stamina costs.":"Search furniture and supply containers faster. Loot, noise and interruption rules stay the same.";
                Text(x+12,y+28,447,description,15,Ivory,40);
                string metric=Tr(weather?"Drying and warming time":nutrition?"Fresh meal hunger relief":endurance?"Sprint stamina cost":"Search duration");
                string amount=weather?game.WeatherCareMinutes+" "+Tr("min"):nutrition?game.FreshMealHungerRelief.ToString():"−"+rank*percent+"%";
                string next=weather?(game.WeatherCareMinutes-Expedition.WeatherCareMinutesPerRank)+" "+Tr("min"):
                    nutrition?(game.FreshMealHungerRelief+Expedition.NutritionReliefPerRank).ToString():"−"+(rank+1)*percent+"%";
                Text(x+12,y+69,447,metric+" "+amount+(cost>0?"   •   "+Tr("Next rank")+" "+next:""),15,Green,22,localize:false);
                TalentPurchaseRow(x,y+91,path,rank,cost);
            }
        }
        void Medical()
        {
            float x=w/2-482;
            Panel(new Rect(x-36,32,1036,732),ink);
            Text(x,70,450,game.callsign,36,Ivory,53,localize:false);
            Text(x,132,453,TimeStamp(game)+"   /   "+Tr(game.Locality)+"    /    "+Tr("Kills")+"  "+game.kills,18,Gold);
            Text(x,171,450,Tr(game.OriginRole)+"   /   "+Tr(OriginAppearance.Caption(game.Origin)),15,SurvivorBackground.Accent(game.Origin),30);
            if(portrait)GUI.DrawTexture(new Rect(x+289,203,160,220),portrait);
            Text(x,428,451,$"{(int)game.elapsed/3600}h {(int)game.elapsed/60%60}m    /    {Tr(game.InHand)}    {game.Condition(game.Drawn)}%",16,Gold,22);
            Meter(x,207,"Health",game.health/100,Red);
            Meter(x,253,"Stamina",game.Energy,Green);
            Meter(x,299,"Hunger",game.hunger/100,Gold);
            Meter(x,345,"Thirst",game.thirst/100,0x96cadd);
            Meter(x,391,"Fatigue",game.fatigue/100,0xcbb5d0);
            Text(x,451,465,Tr("Stress")+"   "+Tr(game.StressState)+"   "+game.playerStress.ToString("0")+"%"+
                (game.StressRecovery<.999f?"   /   "+Tr("Stamina recovery")+" −"+((1-game.StressRecovery)*100).ToString("0")+"%":""),15,game.playerStress>=60?Gold:Green,22,localize:false);
            Text(x,474,277,Tr("Boredom")+"  "+Tr(game.BoredomState)+"  "+game.playerBoredom.ToString("0")+"%"+
                (game.BoredomRecovery<.999f?"\n"+Tr("Stamina recovery")+" −"+((1-game.BoredomRecovery)*100).ToString("0")+"%":""),12,game.playerBoredom>=50?Gold:Green,28,localize:false);
            if(Button(x+283,474,181,game.moodReadDay==game.day?"Read today":"Read for comfort (15m)",game.playerBoredom>=10&&game.MoodBookInReach&&game.moodReadDay!=game.day,27,14))game.Tell(game.ReadForComfort());
            Text(x,502,430,game.bleeding>0?Tr("Bleeding")+"   "+game.bleeding+" / 3":game.health<100?"Wounded • no bleeding":"No wounds",23,game.health<100?Red:Green,30);
            Text(x,532,450,Tr("Armor")+"   −"+game.Armor+"   /   "+Tr("Pack")+"   "+game.bag.Load+" / "+game.bag.limit+" kg",18,Ivory,28);
            Text(x,557,465,Tr("Wound condition")+"   "+Tr(game.WoundState)+$"   /   {game.woundLoad:0}%",16,game.woundLoad>=55?Red:Gold,21);
            if(game.woundLoad>=1)
            {
                string regions=Tr("Leg wound")+" "+game.legWound.ToString("0")+"%  /  "+Tr("Upper-body wound")+" "+game.upperWound.ToString("0")+"%";
                if(game.LegMobility<.999f)regions+="  •  "+Tr("Movement")+" −"+((1-game.LegMobility)*100).ToString("0")+"%";
                else if(game.UnlocalizedWound>=1)regions+="  •  "+Tr("Unlocalized wound")+" "+game.UnlocalizedWound.ToString("0")+"%";
                Text(x,579,465,regions,12,game.legWound>=1?Gold:Green,17,localize:false);
            }
            for(int i=0;i<3;i++){
                var item=i==0?Item.Bandage:i==1?Item.Kit:Item.Antiseptic;int n=game.bag.Count(item);
                if(n>0 && Button(x+i*145,596,139,Tr(Pack.Labels[(int)item])+" ×"+n))game.Consume(item);}
            string coldRoom=game.ColdRoomStatus;
            Text(x,643,465,$"{Tr("Wetness")}  {game.wetness:0}%   /   {Tr(game.ChillState)}"+(coldRoom.Length>0?" • "+Tr(coldRoom):"")+(game.playerGrime>=20?" • "+Tr(game.GrimeState)+" "+game.playerGrime.ToString("0")+"%":""),coldRoom.Length>0||game.playerGrime>=20?12:17,0x96cadd);

            if(game.exposureStrain>=1)Text(x,666,465,Tr(game.ExposureState)+" "+game.exposureStrain.ToString("0")+"%"+(game.ExposureRecovery<.999f?" • "+Tr("Stamina recovery")+" −"+((1-game.ExposureRecovery)*100).ToString("0")+"%":""),13,Gold,17,localize:false);
            if(game.LastSleepQuality.Length>0)Text(x,684,465,Tr("Last sleep")+" • "+Tr(game.LastSleepQuality),14,game.lastSleepQuality==1?Green:Gold,20,localize:false);
            if(game.mealUpset>=.1f)Text(x,704,465,Tr("Stomach upset")+" "+game.mealUpset.ToString("0")+"% • "+Tr("Extra thirst and fatigue, temporary"),13,Gold,20,localize:false);
            Text(x,game.mealUpset>=.1f?725:706,456,game.noticeTime>0?Message(game.notice):"",15,Green,27);
            x+=488;
            if(Button(x,70,224,Tr("Equipment"),!skillsOpen,45,19))skillsOpen=false;
            if(Button(x+237,70,234,Tr("Skills"),skillsOpen,45,19))skillsOpen=true;
            if(skillsOpen){SkillsPanel(x);return;}
            for(int i=0;i<9;i++){
                float y=140+54*i;int id=game.gear[i]-1;
                Panel(new Rect(x,y,475,1),Tint(0x454b3b));
                Text(x,y+10,136,labels[i],17,Green);
                if(id>=0)Icon(id,x+132,y,51);
                Text(x+202,y+10,170,id<0?starter[i]:Pack.Labels[id]);
                if(id>=0 || i==5 || i==6 || i==8)Text(x+383,y+10,82,(i==5?100-game.Wear:i==6?100-game.pistolWear:i==8?(int)game.battery:100-game.damage[i])+"%",16,Gold);
            }
            if(Button(x,655,472,"Manage equipment"))Show(ScreenMode.Pack);
        }
    }
}
