using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.IO;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        int latest,levelIndex,settingsPage;
        string nameField="Morgan", scavengedCodeField="0",roamingCodeField="0";
        int SelectedRoamingCode=>int.TryParse(roamingCodeField,out int code)?ChallengeStarts.LayoutCode(code):0;
        int SelectedScavengedCode=>int.TryParse(scavengedCodeField,out int code)?ChallengeStarts.LayoutCode(code):0;
        bool scareMode=true;
        StartChallenge selectedStartChallenge=StartChallenge.Standard;
        ArrivalClimate selectedClimate=ArrivalClimate.Original;
        ArrivalClimate MenuClimate=>(int)selectedStartChallenge>=ChallengeStarts.SupplyCount?ArrivalClimates.Legacy(selectedStartChallenge):selectedClimate;
        AmbientPopulation selectedPopulation=AmbientPopulation.Standard;
        int selectedRenewalPolicy;bool selectedFiniteTaps;
        void ToggleFiniteTaps()=>selectedFiniteTaps=!selectedFiniteTaps;
        void CycleRenewalPolicy()=>selectedRenewalPolicy=(selectedRenewalPolicy+1)%Expedition.RenewalPolicyCount;
        float custom=1;
        readonly string[] files=new string[4];
        readonly bool[] living=new bool[4];
        static readonly string[] difficulties={"Normal","Hard","Nightmare","Custom","Baby"};
        static readonly int[] difficultyDisplayOrder={Expedition.BabyDifficulty,0,1,2,3};
        static readonly string[] categories={"Graphics","Audio","Gameplay","Controls","Touch layout","Accessibility"};
        float Pressure=>levelIndex==Expedition.BabyDifficulty?1:levelIndex==3?custom:1+.25f*levelIndex;
        void RefreshFiles()
        {
            latest=0;var last=System.DateTime.MinValue;
            for(int i=1;i<=3;i++)
            {
                string path=SlotPath(i);
                var g=SaveSlots.Read(path);living[i]=g!=null;
                var stamp=File.GetLastWriteTime(path);
                if(g==null){files[i]=File.Exists(path)?Tr("Ended or unavailable"):Tr("Empty");continue;}
                if(stamp>last){last=stamp;latest=i;}
                files[i]=$"{g.callsign}    /    {Tr(g.OriginRole)}    /    {TimeStamp(g)}    /    {Tr(g.inside?.name??g.District)}    /    {g.health:0} HP\n{Tr(difficulties[g.difficulty])}   {(g.PopulationPreset==AmbientPopulation.Standard?"":Tr(AmbientPopulationRules.Name(g.PopulationPreset))+"   ")}{(g.StartPreset==StartChallenge.Standard?"":Tr(ChallengeStarts.Name(g.StartPreset))+(g.StartPreset==StartChallenge.ScavengedHomes&&g.scavengedLayoutCode>0?" #"+g.scavengedLayoutCode:"")+"   ")}{(g.ExplicitClimate!=ArrivalClimate.Original?Tr(ArrivalClimates.Name(g.ExplicitClimate))+"   ":"")}{(g.RoamingLayoutCode>0?Tr("Roaming code")+" #"+g.RoamingLayoutCode+"   ":"")}{(g.hardcore?Tr("One life"):"")}    {(int)g.elapsed/3600}h {(int)g.elapsed/60%60}m    /    {stamp.ToString(prefs.vi?"dd/MM/yyyy  HH:mm":"dd MMM yyyy  HH:mm")}";
            }
        }
        void Menu()
        {
            float x=w/2-457;
            if(mode is ScreenMode.Menu or ScreenMode.Pause or ScreenMode.Death)
            {
                GUI.DrawTexture(new Rect(-inset/scale,-topInset/scale,818+inset/scale,Screen.height/scale),shade);
                x=72;
                Text(x,57,430,"S U R V I V E    T H E    O U T B R E A K",16,Gold);
                Panel(new Rect(x,104,67,4),Tint(Gold));
                Text(x,132,490,"GREYWOOD",62,Ivory,76,localize:false);
                Text(x,199,570,"SILENT COUNTY",49,Ivory,76,localize:false);
                if(Button(x+463,49,230,prefs.vi?"Tiếng Việt   /   English":"English   /   Tiếng Việt",false,43,16))ToggleLanguage();
                if(mode==ScreenMode.Menu)
                {
                    if(latest>0 && Button(x,337,361,"Continue",true,55,21)){slot=latest;Continue();}
                    if(latest==0)Text(x,350,357,"No living survivors",17,Green);
                    if(Button(x,402,361,"New game",latest==0)){selectedStartChallenge=StartChallenge.Standard;selectedClimate=ArrivalClimate.Original;selectedPopulation=AmbientPopulation.Standard;selectedRenewalPolicy=0;selectedFiniteTaps=false;scavengedCodeField="0";roamingCodeField="0";slot=1;while(slot<3 && File.Exists(SaveFile))slot++;Show(ScreenMode.New);}
                    if(Button(x,459,361,"Load game"))Show(ScreenMode.Load);
                    if(Button(x,516,361,"Settings"))Show(ScreenMode.Settings);
                    if(Button(x,573,361,"Controls"))Show(ScreenMode.Controls);
                    if(Button(x,630,361,"Credits"))Show(ScreenMode.Credits);
                    if(!Mobile && Button(x,687,361,"Exit game"))RequestOrderlyExit();
                }
                else if(mode==ScreenMode.Death)
                {
                    Text(x,350,385,"YOU DIED    /    "+TimeStamp(game),25,Red);
                    if(!game.hardcore && Button(x,434,360,"Load checkpoint",true))Continue();
                    if(Button(x,490,360,"Main menu"))Show(ScreenMode.Menu);
                }
                else
                {
                    if(Button(x,351,379,"Resume",true))Show(ScreenMode.Play);
                    if(Button(x,410,379,Tr("Save")+"   /   0"+slot))Save();
                    if(Button(x,469,379,"Settings"))Show(ScreenMode.Settings);
                    if(Button(x,528,379,"Controls"))Show(ScreenMode.Controls);
                    if(Button(x,587,379,"Save and return")){Save();if(status!="Save failed")Show(ScreenMode.Menu);}
                }
                Text(x,746,480,Message(status),16,Gold);return;
            }
            Panel(new Rect(x-38,42,990,715),ink);
            string title=mode switch {ScreenMode.New=>"New game",ScreenMode.Character=>"Choose survivor",ScreenMode.Load=>"Load game",ScreenMode.Delete=>"Delete save",ScreenMode.Replace=>"Replace save",_=>mode.ToString()};
            Text(x,76,679,title,34,Ivory,52);
            if(Button(x+766,76,148,"Back")){Back();return;}
            Panel(new Rect(x,149,914,2),Tint(Gold));
            if(mode==ScreenMode.Load)
            {
                for(int i=1;i<=3;i++){
                    float y=177+(i-1)*160;
                    Text(x,y,584,"0"+i,19,Gold);
                    Text(x,y+32,585,files[i],18,Ivory,79,localize:false);
                    if(living[i] && Button(x+602,y+31,139,"Load",true,59)){slot=i;Continue();return;}
                    if(File.Exists(SlotPath(i)) && Button(x+751,y+31,163,"Delete",false,59)){slot=i;Show(ScreenMode.Delete);return;}
                    Panel(new Rect(x,y+133,914,1),Tint(0x494d42));
                }
            }
            else if(mode==ScreenMode.Character)CharacterSelect(x);
            else if(mode==ScreenMode.New)
            {
                Text(x,179,205,"Survivor",18,Gold);
                if(Button(x+210,171,228,Tr(SurvivorBackground.Role(selectedOrigin))+"   /   "+Tr("Change"),false,42,15)){characterPage=CharacterSelectionRules.PageFor(selectedOrigin);Show(ScreenMode.Character);return;}
                nameField=GUI.TextField(new Rect(x,218,438,51),nameField,22,entry);
                Text(x+491,179,366,"Save slot",18,Gold);
                for(int i=1;i<=3;i++)if(Button(x+491+(i-1)*144,218,135,"0"+i,slot==i,51))slot=i;
                Text(x,278,896,files[slot],15,Green,40,localize:false);
                for(int i=0;i<difficultyDisplayOrder.Length;i++)
                {
                    int choice=difficultyDisplayOrder[i];
                    if(Button(x+i*184,321,176,difficulties[choice],levelIndex==choice,42))levelIndex=choice;
                }
                if(levelIndex==Expedition.BabyDifficulty)Text(x,366,910,"Zombies stand still • no hunger or thirst",17,Green);
                else Text(x,366,540,Tr("Damage, hunger and thirst")+"    × "+Pressure.ToString("0.00"),18,Green);
                if(levelIndex==3)custom=GUI.HorizontalSlider(new Rect(x+572,366,339,33),custom,.6f,1.8f);
                if(Button(x,405,442,hard?"One life":"Checkpoints",hard,40))hard=!hard;
                if(Button(x+469,405,445,scareMode?"Scares on":"Scares off",scareMode,40))scareMode=!scareMode;
                Text(x,448,290,"Ambient infected population",16,Gold,23);
                if(Button(x+300,443,274,selectedFiniteTaps?Expedition.TapsFinite:Expedition.TapsNormal,selectedFiniteTaps,27,14))ToggleFiniteTaps();
                if(Button(x+580,443,334,Expedition.RenewalPolicyLabel(selectedRenewalPolicy),false,27,14))CycleRenewalPolicy();
                for(int i=0;i<AmbientPopulationRules.Count;i++)
                {
                    var preset=(AmbientPopulation)i;
                    if(Button(x+i*307,472,300,AmbientPopulationRules.Name(preset),selectedPopulation==preset,37,16))selectedPopulation=preset;
                }
                Text(x,511,914,AmbientPopulationRules.Description(selectedPopulation),15,Green,30);
                // Independent dimensions: stock hardships can now be
                // combined with any arrival season and any population.
                Text(x,542,440,"Challenge start",16,Gold,23);
                Text(x+472,542,442,"Arrival season",16,Gold,23);
                var supply=(int)selectedStartChallenge<ChallengeStarts.SupplyCount?selectedStartChallenge:StartChallenge.Standard;
                for(int i=0;i<ChallengeStarts.SupplyCount;i++)
                {
                    var preset=(StartChallenge)i;
                    if(Button(x+i*115,566,109,ChallengeStarts.Name(preset),supply==preset,36,12))
                    {selectedClimate=MenuClimate;selectedStartChallenge=preset;}
                }
                for(int i=0;i<ArrivalClimates.Count;i++)
                {
                    var climate=(ArrivalClimate)i;
                    if(Button(x+472+i*113,566,108,ArrivalClimates.Name(climate),MenuClimate==climate,36,13))
                    {selectedClimate=climate;selectedStartChallenge=supply;}
                }
                Text(x,604,450,ChallengeStarts.Description(supply),14,Green,44);
                Text(x+472,604,442,ArrivalClimates.Description(MenuClimate),15,Green,27);
                Text(x+472,629,442,"Season changes climate, not story or survival days.",12,Green,18);
                Text(x+472,650,238,"Roaming code (0 = classic)",14,Gold,22);
                string roaming=GUI.TextField(new Rect(x+713,647,95,28),roamingCodeField,6,entry);
                var roamDigits=new System.Text.StringBuilder(6);foreach(char c in roaming)if(c>='0'&&c<='9')roamDigits.Append(c);
                roamingCodeField=roamDigits.ToString();
                if(Button(x+814,647,100,"Shuffle",false,27,13))roamingCodeField=UnityEngine.Random.Range(1,ChallengeStarts.LayoutCodeMax+1).ToString();
                if(supply==StartChallenge.ScavengedHomes)
                {
                    Text(x,650,260,"Layout code (0 = classic)",14,Gold,22);
                    string raw=GUI.TextField(new Rect(x+260,647,95,28),scavengedCodeField,6,entry);
                    var digits=new System.Text.StringBuilder(6);foreach(char c in raw)if(c>='0'&&c<='9')digits.Append(c);
                    scavengedCodeField=digits.ToString();
                    if(Button(x+360,647,95,"Shuffle",false,27,13))scavengedCodeField=UnityEngine.Random.Range(1,ChallengeStarts.LayoutCodeMax+1).ToString();
                }
                if(Button(x,686,914,"Start game",true,46,21)){if(File.Exists(SaveFile))Show(ScreenMode.Replace);else Begin();}
            }
            else if(mode is ScreenMode.Delete or ScreenMode.Replace)
            {
                Text(x,209,876,Tr("Save slot")+"   0"+slot,23,Gold);
                Text(x,266,856,files[slot],22,Ivory,99,localize:false);
                Text(x,409,820,"This cannot be undone.",21,Red);
                if(Button(x,519,439,"Cancel",true))Back();
                if(Button(x+470,519,444,title))
                {
                    if(mode==ScreenMode.Replace)Begin();
                    else try{File.Delete(SaveFile);RefreshFiles();Show(ScreenMode.Load);}catch(System.Exception ex){status=ex.Message;}
                }
            }
            else if(mode==ScreenMode.Settings)SettingsPanel(x);
            else
            {
                string[] lines=mode==ScreenMode.Credits?new[]{"GREYWOOD: SILENT COUNTY","Character meshes    /    MakeHuman","Scenery, surfaces and supplies    /    Poly Haven","Sound design    /    Greywood procedural audio","Rendering    /    Unity Universal Render Pipeline"}:
                    Mobile?new[]{"Drag the stick to move. Tap Sprint or Crouch.","Strike or fire with the large button. Push breaks a grab.","Hold Aim and drag to face a target. Fire with another finger.","Tap Swap for the previous weapon. Hold and slide to choose.","Use opens nearby actions. Move to cancel a search.","Tap a stack for details. Drag it or select an empty slot.","Adjust hand position and sizes under Touch layout.","Sneak in grass; boards and splashes carry. Noise and light expose you."}:
                    new[]{"WASD    Move        Shift    Run        C    Sneak        V    Push","E    Use        Q    Cycle        B    Board        F    Light        F5    Save","1    Primary    2    Pistol    3    Bat    4    Rifle    U    Signal charge",shortcuts[prefs.shortcut]+Tr("    Tap to swap, hold and point to select, release to draw"),"Space    Auto strike       Left click    Attack       Right hold    Aim       R    Reload","5 – 8    Food, water, bandage, med kit        Alt + scroll    Zoom","Tab    Pack        M    Map        J    Journal        H    Survivor        Esc    Back","Sneak in grass; boards and splashes carry. Noise and light expose you."};
                for(int i=0;i<lines.Length;i++)Text(x,201+i*66,900,lines[i],20,i==0?Gold:Ivory,56);
            }
            Text(x,mode==ScreenMode.New?738:709,910,Message(status),15,Gold);
        }
        void ToggleLanguage()
        {
            prefs.vi=!prefs.vi;
            if(!smoke){PlayerPrefs.SetString("field-ui",JsonUtility.ToJson(prefs));PlayerPrefs.Save();}
            RefreshFiles();
        }
        void ApplyPreferences()
        {
            zoom=prefs.fieldZoom;economy=prefs.quality==0;Quality();
            sounds.Volume=prefs.master;sounds.Effects=prefs.effects;sounds.Ambient=prefs.ambient;sounds.Spatial=prefs.spatial;sounds.InfectedCaptions=prefs.infectedCaptions;
            if(grading.TryGet<ColorAdjustments>(out var grade))grade.postExposure.Override(prefs.brightness);
            view.GetUniversalAdditionalCameraData().antialiasing=prefs.smooth?AntialiasingMode.SubpixelMorphologicalAntiAliasing:AntialiasingMode.None;
            if(!smoke){PlayerPrefs.SetString("field-ui",JsonUtility.ToJson(prefs));PlayerPrefs.Save();}
        }
        void SettingsPanel(float x)
        {
            for(int i=0;i<categories.Length;i++)if(Button(x,182+i*71,228,categories[i],settingsPage==i,61))settingsPage=i;
            x+=274;
            float y=184;
            void Slider(string name,ref float v,float min,float max)
            {
                Text(x,y,236,name,17);
                v=GUI.HorizontalSlider(new Rect(x+250,y+9,301,32),v,min,max);
                Text(x+564,y,75,v.ToString(max>5?"0":"0.00"),16,Gold);y+=56;
            }
            bool Row(string name,bool on=false)
            {
                bool hit=Button(x,y,640,name,on,49);y+=59;return hit;
            }
            switch(settingsPage)
            {
                case 0:
                    if(Row(prefs.quality==0?"Battery saver • 30 fps":"Full shadows • 60 fps"))prefs.quality=1-prefs.quality;
                    if(Row("Anti-aliasing",prefs.smooth))prefs.smooth=!prefs.smooth;
                    if(!Mobile && Row("VSync",prefs.vsync))prefs.vsync=!prefs.vsync;
                    if(!Mobile && Row("Fullscreen",Screen.fullScreen))Screen.fullScreen=!Screen.fullScreen;
                    Slider("Brightness",ref prefs.brightness,-.55f,.9f);break;
                case 1:
                    Slider("Master",ref prefs.master,0,1);Slider("Ambient",ref prefs.ambient,0,1);Slider("Effects",ref prefs.effects,0,1);
                    if(Row("Spatial audio",prefs.spatial))prefs.spatial=!prefs.spatial;
                    if(Row("Infected sound captions",prefs.infectedCaptions))prefs.infectedCaptions=!prefs.infectedCaptions;break;
                case 2:
                    if(Row("Compact HUD",prefs.compact))prefs.compact=!prefs.compact;
                    if(Row("Show hints",prefs.help))prefs.help=!prefs.help;
                    if(inRun && Row("Scares",game.scares))game.scares=!game.scares;
                    Slider("Camera zoom",ref prefs.fieldZoom,2.35f,11);break;
                case 3:
                    if(Row(Tr("Swap")+"    /    "+shortcuts[prefs.shortcut]))prefs.shortcut=(prefs.shortcut+1)%shortcuts.Length;
                    Slider("Aim sensitivity",ref prefs.aimGain,.5f,2);Slider("Dead zone",ref prefs.dead,.02f,.4f);Slider("Stick sensitivity",ref prefs.gain,.6f,1.6f);break;
                case 4:
                    if(Row("Left handed",prefs.leftHand))prefs.leftHand=!prefs.leftHand;
                    Slider("Stick radius",ref prefs.stick,65,110);Slider("Stick X",ref prefs.stickX,118,232);Slider("Stick Y",ref prefs.stickY,605,670);
                    Slider("Button size",ref prefs.buttons,.8f,1.12f);Slider("Inset",ref prefs.offsetX,0,66);Slider("Raise buttons",ref prefs.offsetY,0,36);Slider("Opacity",ref prefs.alpha,.35f,1);
                    if(Row("Reset layout")){prefs.leftHand=false;prefs.stick=90;prefs.stickX=138;prefs.stickY=638;prefs.buttons=1;prefs.offsetX=prefs.offsetY=0;prefs.alpha=.9f;}
                    break;
                case 5:
                    if(Row(Tr("Language")+"   /   "+(prefs.vi?"Tiếng Việt":"English")))ToggleLanguage();
                    if(Row("High contrast",prefs.contrast))prefs.contrast=!prefs.contrast;
                    if(Row("Reduce motion",prefs.quietCamera))prefs.quietCamera=!prefs.quietCamera;
                    var gore=AftermathAppearance.Detail(prefs.gore,prefs.quietCamera);
                    if(Row(Tr("Gore detail")+"  /  "+Tr(gore==GoreDetail.Off?"Gore off":gore==GoreDetail.Full?"Gore full":"Limited")))
                        prefs.gore=((int)gore+1)%(prefs.quietCamera?2:3);
                    Slider("Text size",ref prefs.type,.9f,1.18f);Slider("Interface scale",ref prefs.ui,.85f,1);Slider("Flash intensity",ref prefs.flash,0,1);break;
            }
        }
    }
}
