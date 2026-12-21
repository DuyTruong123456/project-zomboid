using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        SurvivorOrigin selectedOrigin=SurvivorOrigin.Morgan;
        bool personalPage,maraSecondPage;
        int characterPage;
        bool characterPreviewOpen,characterPreviewReady,characterPreviewClose;
        SurvivorOrigin previewOrigin;
        int characterPreviewAngle;
        int characterPreviewGeneration;
        void CharacterSelect(float x)
        {
            if(characterPreviewOpen){CharacterPreviewPanel(x);return;}
            Text(x,159,914,"Choose a survivor background. Each begins at the same shelter, with a different past, supplies and optional life story.",17,Green,50);
            int pages=CharacterSelectionRules.PageCount;
            characterPage=CharacterSelectionRules.ClampPage(characterPage);
            int first=CharacterSelectionRules.First(characterPage);
            for(int i=first;i<CharacterSelectionRules.End(characterPage);i++)
            {
                var id=(SurvivorOrigin)i;float y=CharacterSelectionRules.CardY(i-first);
                bool chosen=selectedOrigin==id;int accent=SurvivorBackground.Accent(id);
                Panel(new Rect(x,y,914,140),Tint(chosen?0x4a5140:0x303a32));
                Panel(new Rect(x,y,6,140),Tint(accent));
                Text(x+18,y+13,240,SurvivorBackground.Name(id),24,Ivory,34);
                Text(x+18,y+49,240,SurvivorBackground.Role(id),16,accent,27);
                Text(x+18,y+82,240,OriginAppearance.Caption(id),14,Green,28);
                Text(x+271,y+6,470,SurvivorBackground.Context(id),16,Ivory,75);
                Text(x+271,y+85,470,SurvivorBackground.StartKit(id),16,Green,46);
                if(Button(x+752,y+17,146,chosen?"Selected":"Choose",chosen,45,17)){ChooseCharacter(id);return;}
                if(Button(x+752,y+76,146,"Preview appearance",false,45,15)){OpenCharacterPreview(id);return;}
            }
            if(characterPage>0&&Button(x,674,210,"Previous page",false,44,16))characterPage--;
            Text(x+290,674,334,(characterPage+1)+" / "+pages,18,Gold,44,TextAnchor.MiddleCenter);
            if(characterPage+1<pages&&Button(x+704,674,210,"Next page",false,44,16))characterPage++;
        }
        void ChooseCharacter(SurvivorOrigin id)
        {
            if(!CharacterSelectionRules.Valid(id))return;
            nameField=CharacterSelectionRules.NameForChoice(nameField,selectedOrigin,id);
            selectedOrigin=id;Show(ScreenMode.New);
        }
        void OpenCharacterPreview(SurvivorOrigin id)
        {
            if(inRun||!CharacterSelectionRules.Valid(id))return;
            characterPreviewOpen=true;characterPreviewReady=characterPreviewClose=false;characterPreviewAngle=0;previewOrigin=id;
            survivor.ApplyOriginLook(id);
            StartCoroutine(CaptureCharacterPreview(++characterPreviewGeneration));
        }
        System.Collections.IEnumerator CaptureCharacterPreview(int generation)
        {
            if(!characterPreviewOpen||generation!=characterPreviewGeneration||mode!=ScreenMode.Character)yield break;
            // Let the ordinary world renderer sample the dedicated relaxed idle
            // pose before capturing the same actual rig.
            yield return null;
            if(!characterPreviewOpen||generation!=characterPreviewGeneration||mode!=ScreenMode.Character)yield break;
            yield return Portrait(!characterPreviewClose,generation);
            if(characterPreviewOpen&&generation==characterPreviewGeneration&&mode==ScreenMode.Character)
                characterPreviewReady=true;
        }
        void ToggleCharacterPreviewDetail()
        {
            if(!characterPreviewOpen)return;
            characterPreviewClose=!characterPreviewClose;characterPreviewAngle=0;characterPreviewReady=false;
            StartCoroutine(CaptureCharacterPreview(++characterPreviewGeneration));
        }
        void TurnCharacterFace()
        {
            if(!characterPreviewOpen||!characterPreviewClose)return;
            characterPreviewAngle=characterPreviewAngle==0?-32:characterPreviewAngle<0?32:0;
            characterPreviewReady=false;StartCoroutine(CaptureCharacterPreview(++characterPreviewGeneration));
        }
        void CloseCharacterPreview()
        {
            if(!characterPreviewOpen)return;
            characterPreviewOpen=characterPreviewReady=characterPreviewClose=false;characterPreviewAngle=0;characterPreviewGeneration++;
            StopPortraitCapture();
            survivor.ApplyOriginLook(inRun?game.Origin:SurvivorOrigin.Morgan);
        }
        void CharacterPreviewPanel(float x)
        {
            var id=previewOrigin;int accent=SurvivorBackground.Accent(id);
            Panel(new Rect(x,166,326,471),Tint(0x303a32));
            if(characterPreviewClose){if(Button(x+10,173,147,"Turn face",false,35,15))TurnCharacterFace();}
            else Text(x+13,173,148,"Actual survivor",16,accent,36,TextAnchor.MiddleCenter);
            if(Button(x+169,173,145,characterPreviewClose?"Full outfit":"Face detail",false,35,15))ToggleCharacterPreviewDetail();
            if(characterPreviewReady&&portrait)GUI.DrawTexture(new Rect(x+9,216,308,409),portrait,ScaleMode.ScaleToFit);
            else Text(x+16,356,294,"Preparing preview…",17,Green,48,TextAnchor.MiddleCenter);
            float a=x+350;
            Text(a,177,564,SurvivorBackground.Name(id),35,Ivory,52,localize:false);
            Text(a,230,564,SurvivorBackground.Role(id),22,accent,35);
            Text(a,274,564,SurvivorBackground.Context(id),18,Ivory,128);
            Panel(new Rect(a,409,564,1),Tint(0x535c4b));
            Text(a,417,564,"Starting kit",19,Gold,32);
            Text(a,452,564,SurvivorBackground.StartKit(id),18,Ivory,80);
            Text(a,538,564,OriginAppearance.Caption(id),18,accent,45);
            Text(a,589,564,"Appearance preview only. Starting equipment is listed separately.",16,Green,43);
            if(Button(x,655,326,"Back to survivors",false,54,18)){CloseCharacterPreview();return;}
            if(Button(a,655,564,id==selectedOrigin?"Selected":"Choose",true,54,19)){ChooseCharacter(id);return;}
        }
        void PersonalNotebook(float x)
        {
            if(maraSecondPage&&game.MaraWardDiscovered){MaraWardNotebook(x);return;}
            if(maraSecondPage&&game.EliShiftDiscovered){EliShiftNotebook(x);return;}
            if(maraSecondPage&&game.MorganRefugeDiscovered){MorganRefugeNotebook(x);return;}
            if(maraSecondPage&&game.InezRouteDiscovered){InezRouteNotebook(x);return;}
            if(maraSecondPage&&game.CalderStationDiscovered){CalderStationNotebook(x);return;}
            if(maraSecondPage&&game.NoaWaystationDiscovered){NoaWaystationNotebook(x);return;}
            Text(x,125,417,game.PersonalStoryTitle,25,Gold,43);
            Text(x,168,417,SurvivorBackground.Context(game.Origin),17,Ivory,108);
            for(int i=0;i<Expedition.PersonalStoryEnd;i++)
            {
                int step=i;float y=289+i*72;bool done=game.PersonalStoryStage>step,active=game.PersonalStoryStage==step;
                string state=done?"Done":active?"Active":"Locked";
                Panel(new Rect(x,y,418,64),Tint(done?0x344739:active?0x544a32:0x2c3229));
                Panel(new Rect(x,y,4,64),Tint(done?Green:active?Gold:0x5a5e54));
                Text(x+14,y+2,390,state+"   /   "+(step+1),15,done?Green:active?Gold:Ivory,25);
                Text(x+14,y+25,390,game.PersonalStepLabel(step),17,done?Green:Ivory,37);
            }
            if(game.PersonalStoryCompleted)
            {
                Text(x,586,417,game.Origin==SurvivorOrigin.ClinicAide&&!game.MaraWardDiscovered?"First report filed. Return to Mercy admissions for a second chapter.":game.Origin==SurvivorOrigin.RailTechnician&&!game.EliShiftDiscovered?"First report filed. Return to the freight manifest for a second chapter.":game.Origin==SurvivorOrigin.Morgan&&!game.MorganRefugeDiscovered?"First report filed. Return to the Willow principal file for a second chapter.":game.Origin==SurvivorOrigin.ForestSurveyor&&!game.NoaWaystationDiscovered?"First report filed. Return to the ranger cabin notebook for a second chapter.":game.Origin==SurvivorOrigin.FireResponder&&!game.CalderStationDiscovered?"First report filed. Return to the fire crew dispatch log for a second chapter.":game.Origin==SurvivorOrigin.Projectionist&&!game.InezRouteDiscovered?"First report filed. Return to the showtime register for a second chapter.":"Personal story completed",17,Green,51);
                if((game.MaraWardDiscovered||game.EliShiftDiscovered||game.MorganRefugeDiscovered||game.NoaWaystationDiscovered||game.CalderStationDiscovered||game.InezRouteDiscovered)&&Button(x,653,198,"Second chapter",true,48,15))maraSecondPage=true;
            }
            else if(game.PersonalStoryStage==3)
            {
                Text(x,586,417,game.FieldLeadHome?"The story is ready to record.":"Return home safely to record your story.",17,Gold,51);
                if(game.FieldLeadHome && Button(x,653,198,"File personal report",true,48,15)){game.FilePersonalStory();return;}
                if(!game.FieldLeadHome && Button(x,653,198,"Track",true))game.TrackPersonalStory();
            }
            else
            {
                Text(x,586,417,"This is an optional journey alongside the main county story.",17,Green,51);
                if(Button(x,653,198,game.tracking==Expedition.PersonalStoryTracking?"Tracked":"Track",true,48,17))game.TrackPersonalStory();
            }
        }
        void InezRouteNotebook(float x)
        {
            Text(x,125,265,"The way out in darkness",25,Gold,43);
            if(Button(x+281,130,136,"First chapter",false,35,14)){maraSecondPage=false;return;}
            Text(x,168,417,game.InezRouteInstruction,17,Ivory,132);
            Text(x,307,417,game.InezRouteLabel,16,Green,28);
            Text(x,337,417,game.InezRouteObjective,20,Gold,65);
            if(game.inezRouteBatteryAt>0)Text(x,409,417,"Real battery used",16,Green,35);
            if(game.InezRouteEvidence)Text(x,447,417,Tr("Actual walked distance")+"   "+game.inezRouteMeters.ToString("0.0")+" m",16,Green,38,localize:false);
            if(game.InezCanFile&&Button(x,575,405,"File dark route report",true,47,15))game.Tell(game.FileInezRoute());
            if(game.InezRouteActive&&Button(x,653,198,"Track",game.tracking==Expedition.InezRouteTracking,48,16))game.TrackInezRoute();
        }
        void CalderStationNotebook(float x)
        {
            Text(x,125,265,"The station after the fire",25,Gold,43);
            if(Button(x+281,130,136,"First chapter",false,35,14)){maraSecondPage=false;return;}
            Text(x,168,417,game.CalderStationInstruction,17,Ivory,132);
            Text(x,307,417,game.CalderStationLabel,16,Green,28);
            Text(x,337,417,game.CalderStationObjective,20,Gold,65);
            if(game.CalderBoardEvidence)Text(x,409,417,"Rear window secured with real timber",16,Green,35);
            if(game.CalderBayEvidence)Text(x,447,417,"Bay shutter tested in both positions",16,Green,38);
            if(game.CalderCanFileShelter&&Button(x,521,405,"File secured station report",true,47,15))game.Tell(game.FileCalderStation(false));
            if(game.CalderCanFileAccess&&Button(x,575,405,"File accessible station report",true,47,15))game.Tell(game.FileCalderStation(true));
            if(game.CalderStationActive&&Button(x,653,198,"Track",game.tracking==Expedition.CalderStationTracking,48,16))game.TrackCalderStation();
        }
        void NoaWaystationNotebook(float x)
        {
            Text(x,125,265,"The trail waystation",25,Gold,43);
            if(Button(x+281,130,136,"First chapter",false,35,14)){maraSecondPage=false;return;}
            Text(x,168,417,game.NoaWaystationInstruction,17,Ivory,132);
            Text(x,307,417,game.NoaWaystationLabel,16,Green,28);
            Text(x,337,417,game.NoaWaystationObjective,20,Gold,50);
            if(game.NoaWaterEvidence)Text(x,398,417,"Real travel water boiled",16,Green,35);
            if(game.NoaRestEvidence)Text(x,439,417,Tr("Actual fatigue relief")+"   "+game.noaWaystationRestGain.ToString("0.0"),16,Green,35,localize:false);
            if(game.NoaCanFileWater&&Button(x,521,405,"File water waystation report",true,47,15))game.Tell(game.FileNoaWaystation(true));
            if(game.NoaCanFileRest&&Button(x,575,405,"File rest waystation report",true,47,15))game.Tell(game.FileNoaWaystation(false));
            if(game.NoaWaystationActive&&Button(x,653,198,"Track",game.tracking==Expedition.NoaWaystationTracking,48,16))game.TrackNoaWaystation();
        }
        void MorganRefugeNotebook(float x)
        {
            Text(x,125,265,"A classroom refuge",25,Gold,43);
            if(Button(x+281,130,136,"First chapter",false,35,14)){maraSecondPage=false;return;}
            Text(x,168,417,game.MorganRefugeInstruction,17,Ivory,132);
            Text(x,307,417,game.MorganRefugeLabel,16,Green,28);
            Text(x,337,417,game.MorganRefugeObjective,20,Gold,50);
            if(game.MorganRefugeBunk!=null)
                Text(x,398,417,Tr("Paid Willow bunk")+"   /   "+Tr("Level")+" "+game.MorganRefugeBunk.rank,16,Green,35,localize:false);
            if(game.morganRefugeResident>=0)
                Text(x,439,417,Tr("Recorded Willow resident")+"   /   "+Resident.Names[game.morganRefugeResident],16,Green,35,localize:false);
            else if(game.MorganRefugeOccupant!=null)
                Text(x,439,417,Tr("Willow resident present")+"   /   "+game.MorganRefugeOccupant.Name,16,Green,35,localize:false);
            if(game.MorganCanFilePrepared&&Button(x,521,405,"File prepared refuge report",true,47,15))game.Tell(game.FileMorganRefuge(false));
            if(game.MorganCanFileOccupied&&Button(x,575,405,"File occupied refuge report",true,47,15))game.Tell(game.FileMorganRefuge(true));
            if(game.MorganRefugeActive&&Button(x,653,198,"Track",game.tracking==Expedition.MorganRefugeTracking,48,16))game.TrackMorganRefuge();
        }
        void EliShiftNotebook(float x)
        {
            Text(x,125,265,"The backup shift",25,Gold,43);
            if(Button(x+281,130,136,"First chapter",false,35,14)){maraSecondPage=false;return;}
            Text(x,168,417,game.EliShiftInstruction,17,Ivory,132);
            Text(x,307,417,game.EliShiftLabel,16,Green,28);
            Text(x,337,417,game.EliShiftObjective,20,Gold,50);
            if(game.eliShiftFuelAt>0)Text(x,398,417,"Actual backup fuel deposited",16,Green,35);
            if(game.eliShiftTrialAt>0)Text(x,439,417,"15-minute powered backup trial recorded",16,Green,35);
            if(game.EliCanFileBackup&&Button(x,521,405,"File working backup report",true,47,15))game.Tell(game.FileEliShift(true));
            if(game.EliCanFileMains&&Button(x,575,405,"File fuel conservation report",true,47,15))game.Tell(game.FileEliShift(false));
            if(game.EliShiftActive&&Button(x,653,198,"Track",game.tracking==Expedition.EliShiftTracking,48,16))game.TrackEliShift();
        }
        void MaraWardNotebook(float x)
        {
            Text(x,125,265,"The living ward",25,Gold,43);
            if(Button(x+281,130,136,"First chapter",false,35,14)){maraSecondPage=false;return;}
            Text(x,168,417,game.MaraWardInstruction,17,Ivory,132);
            Text(x,307,417,game.MaraWardLabel,16,Green,28);
            Text(x,337,417,game.MaraWardObjective,20,Gold,50);
            if(game.maraWardBatchAt>0)
            {
                int at=(int)game.maraWardBatchAt;
                Text(x,394,417,Tr("Recorded Mercy batch")+" #"+game.maraWardBatchNumber+"   "+Tr("Day")+" "+at/1440+" "+(at%1440/60).ToString("00")+":"+(at%60).ToString("00"),16,Green,42,localize:false);
            }
            if(game.MaraWardNearStation&&game.maraWardStatus==Expedition.MaraWardBatch)
                Text(x,445,417,Tr("Mercy locker")+"   "+Tr("Bandage")+" ×"+game.MercyClinicSource.stores.Count(Item.Bandage)+"   "+Tr("Antiseptic")+" ×"+game.MercyClinicSource.stores.Count(Item.Antiseptic),15,Green,40,localize:false);
            if(game.maraWardPatient>=0)
                Text(x,484,417,Tr("Recorded patient treatment")+"   /   "+Resident.Names[game.maraWardPatient],16,Gold,38,localize:false);
            if(game.MaraWardCanFileStocked&&Button(x,531,405,"File supplies kept at Mercy",true,47,15))game.Tell(game.FileMaraWard(false));
            if(game.MaraWardCanFileTreated&&Button(x,582,405,"File paid patient treatment",true,47,15))game.Tell(game.FileMaraWard(true));
            if(game.MaraWardActive&&Button(x,653,198,"Track",game.tracking==Expedition.MaraWardTracking,48,16))game.TrackMaraWard();
        }
    }
}
