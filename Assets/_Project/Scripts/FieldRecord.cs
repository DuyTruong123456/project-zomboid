using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        int leaf,taskIndex;
        Expedition chronicleRun;
        bool chroniclePage;
        int chronicleChoice,observedCampaign=-1,observedRainMission=-1;
        bool fieldLeadsOpen,skillsOpen,recoveryOpen;
        int recoveryDistrict=4;
        int selectedLead=Expedition.RangerLead;
        Camera portraitCamera;
        RenderTexture portrait;
        System.Collections.IEnumerator Portrait()
        {
            if(!portraitCamera)
            {
                portraitCamera=new GameObject("Record portrait").AddComponent<Camera>();
                portraitCamera.orthographic=true;portraitCamera.orthographicSize=.54f;
                portraitCamera.clearFlags=CameraClearFlags.SolidColor;portraitCamera.backgroundColor=Tint(0x4a5043);
                portrait=new RenderTexture(256,352,24);
                portraitCamera.targetTexture=portrait;
            }
            survivor.FramePortrait(portraitCamera);portraitCamera.enabled=true;
            yield return new WaitForEndOfFrame();
            portraitCamera.enabled=false;
        }
        static readonly string[] chapters={"Clinic supplies","Safe return","Survive the night","Signal for help","Clean water","County survey","Clear five walkers"};
        static readonly string[] steps={
            "Enter the clinic east of home. Collect the medical kit from the counter.",
            "Bring the kit inside your shelter and close the front door.",
            "Board the door from inside using one plank. Treat bleeding, eat and drink, then use the bed.",
            "Find the radio at West relay and two scrap. Craft Signal at the shelter workbench in your pack.",
            "Restore the pump northwest of home. The tank refills each day.",
            "Enter every sector. Each discovery reveals a section of the county survey.",
            "Kill five walkers. Use a shove to make space before striking."};
        void Notebook()
        {
            float x=w/2-490;
            Panel(new Rect(x-32,32,1044,732),ink);
            Text(x,68,267,"FIELD JOURNAL",26,Gold);
            Text(x+488,68,490,TimeStamp(game)+"   /   "+game.callsign,19,Green);
            int chapter=game.CampaignChapter;
            if(chronicleRun!=game || observedCampaign<5&&chapter>=5 || observedRainMission==0&&game.RainMissionActive)
            {
                chronicleRun=game;chroniclePage=chapter>=5||game.RainMissionActive;
                chronicleChoice=game.tracking==Expedition.RainMissionTracking || chapter<5&&game.RainMissionActive?4:Mathf.Clamp(chapter-5,0,3);
            }
            observedCampaign=chapter;observedRainMission=game.rainMission;
            if(Button(x+276,65,142,chroniclePage?"Earlier pages":"Chronicle",false,38,16))chroniclePage=!chroniclePage;
            if(chroniclePage)ChronicleNotebook(x);
            else
            {
            for(int i=0;i<7;i++)
            {
                int t=i<5?0:i-4;
                bool done=i<5?game.Stage>i:i==5?game.explored.Count>=9:game.kills>=5;
                string state=done?"Done":i<5 && i>game.Stage?"Locked":!game.HasPin && !game.HasGuide && game.tracking==t?"Tracked":"Active";
                if(Button(x,127+i*55,418,Tr(state)+"    /    "+Tr(chapters[i]),taskIndex==i,49))taskIndex=i;
            }
            Text(x,531,405,steps[taskIndex],18,Ivory,93);
            if(taskIndex==game.Stage && taskIndex<5 || taskIndex==5 && game.explored.Count<9 || taskIndex==6 && game.kills<5)
            {
                if(Button(x,653,198,"Track",true)){game.tracking=taskIndex<5?0:taskIndex-4;game.pin=-1;game.ClearGuide();}
            }
            }
            if(Button(x+211,653,207,"Map"))Show(ScreenMode.Map);
            float a=x+458;
            Panel(new Rect(a,125,531,592),Tint(0xe2d3b1));
            if(Button(a+25,137,114,"Radio log",!fieldLeadsOpen&&!guideOpen&&!recoveryOpen,39,15)){fieldLeadsOpen=guideOpen=recoveryOpen=false;}
            if(Button(a+146,137,119,"Field leads",fieldLeadsOpen&&!guideOpen&&!recoveryOpen,39,15)){fieldLeadsOpen=true;guideOpen=recoveryOpen=false;}
            if(Button(a+272,137,117,"Trail guide",guideOpen&&!recoveryOpen,39,15)){guideOpen=true;fieldLeadsOpen=recoveryOpen=false;}
            if(Button(a+396,137,109,"Recovery",recoveryOpen,39,15)){recoveryOpen=true;guideOpen=fieldLeadsOpen=false;recoveryDistrict=County.Zone(game.X,game.Z);}
            if(recoveryOpen){RecoveryPanel(a);return;}
            if(guideOpen){TrailGuidePanel(a);return;}
            if(fieldLeadsOpen){FieldLeadsPanel(a);return;}
            leaf=Mathf.Clamp(leaf,0,Mathf.Max(0,(game.entries.Count-1)/7));
            for(int i=0;i<7;i++)
            {
                float y=190+i*62;
                Panel(new Rect(a+28,y+59,472,1),Tint(0xa59a7f));
                if(leaf*7+i<game.entries.Count)Text(a+28,y,470,JournalLine(game.entries[leaf*7+i]),17,Coal,58);
            }
            if(leaf>0 && Button(a+28,646,153,"Newer"))leaf--;
            Text(a+225,656,92,(leaf+1)+" / "+Mathf.Max(1,(game.entries.Count+6)/7),17,Coal);
            if((leaf+1)*7<game.entries.Count && Button(a+345,646,153,"Older"))leaf++;
        }
        void ChronicleNotebook(float x)
        {
            int chapter=game.CampaignChapter;
            for(int i=0;i<4;i++)
            {
                int current=i+5;
                string state=chapter>current?"Done":chapter<current?"Locked":
                    game.tracking==0&&!game.HasPin&&!game.HasGuide?"Tracked":"Active";
                if(Button(x,127+i*55,418,Tr(state)+"    /    "+Tr(Expedition.CampaignTitle(current)),chronicleChoice==i,49,16))chronicleChoice=i;
            }
            string eventState=game.rainMission switch{1=>game.tracking==Expedition.RainMissionTracking&&!game.HasPin&&!game.HasGuide?"Tracked":"Active",2=>"RETURN",3=>"FILED",4=>"Expired",_=>"Unheard"};
            if(Button(x,347,418,Tr(eventState)+"    /    "+Tr("The storm aid call"),chronicleChoice==4,49,16))chronicleChoice=4;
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

        void RecoveryPanel(float a)
        {
            int stabilized=game.StabilizedDistricts;
            Text(a+28,183,477,"REGIONAL RECOVERY   /   "+stabilized+" of "+Expedition.RecoveryGoal+" stabilized",19,Coal,29);
            Text(a+28,214,477,game.recoveryGoalAchieved?"Recovery milestone achieved • maintain the network":"Build three stable districts, then complete the original water mission.",14,0x4c5840,33);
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
        void SkillsPanel(float x)
        {
            Text(x,127,472,Tr("Learn practical skills by doing."),18,Gold);
            for(int i=0;i<3;i++)
            {
                var skill=(PlayerSkill)i;int rank=game.SkillRank(skill),xp=game.SkillXP(skill),y=175+i*153;
                Panel(new Rect(x,y,471,1),Tint(0x454b3b));
                Text(x,y+12,362,Tr(Expedition.SkillName(skill))+"   /   "+Tr("Rank")+" "+rank+" / 3",22,Gold);
                Text(x+365,y+12,104,xp+" / 20",17,Green);
                Panel(new Rect(x,y+49,471,8),Tint(0x333c35));Panel(new Rect(x,y+49,471*xp/20f,8),Tint(Green));
                foreach(int threshold in Expedition.SkillThresholds)Panel(new Rect(x+Mathf.Min(468,471*threshold/20f),y+46,2,14),Tint(Gold));
                string benefit=i==0?Tr("Gather time")+" −"+(rank*6)+"%   /   "+Tr("Quiet footstep noise")+" −"+(rank*7)+"%":
                    i==1?Tr("Wound treatment bonus")+" +"+rank*2+"–"+rank*3:Tr("Manual construction speed")+" +"+rank*8+"%";
                Text(x,y+65,471,benefit,17,Ivory,48);
                Text(x,y+116,471,Tr("Today")+"   "+game.SkillDaily(skill)+" / 5 XP"+(rank==3?"   •   "+Tr("Mastered"):"   •   "+Tr("Next rank")+" "+Expedition.SkillThresholds[rank+1]+" XP"),15,Green);
            }
            Text(x,657,472,Tr("Gather and explore • treat actual wounds • finish or repair construction."),16,Gold,72);
        }
        void Medical()
        {
            float x=w/2-482;
            Panel(new Rect(x-36,32,1036,732),ink);
            Text(x,70,450,game.callsign,36,Ivory,53);
            Text(x,132,453,TimeStamp(game)+"   /   "+Tr(game.Locality)+"    /    "+Tr("Kills")+"  "+game.kills,18,Gold);
            if(portrait)GUI.DrawTexture(new Rect(x+289,203,160,220),portrait);
            Text(x,428,451,$"{(int)game.elapsed/3600}h {(int)game.elapsed/60%60}m    /    {Tr(game.InHand)}    {game.Condition(game.Drawn)}%",16,Gold);
            Meter(x,207,"Health",game.health/100,Red);
            Meter(x,253,"Stamina",game.Energy,Green);
            Meter(x,299,"Hunger",game.hunger/100,Gold);
            Meter(x,345,"Thirst",game.thirst/100,0x96cadd);
            Meter(x,391,"Fatigue",game.fatigue/100,0xcbb5d0);
            Text(x,475,430,game.bleeding>0?Tr("Bleeding")+"   "+game.bleeding+" / 3":game.health<100?"Wounded • no bleeding":"No wounds",23,game.health<100?Red:Green);
            Text(x,518,450,Tr("Armor")+"   −"+game.Armor+"   /   "+Tr("Pack")+"   "+game.bag.Load+" / "+game.bag.limit+" kg");
            Text(x,552,465,Tr("Wound condition")+"   "+Tr(game.WoundState)+$"   /   {game.woundLoad:0}%",17,game.woundLoad>=55?Red:Gold);
            for(int i=0;i<3;i++){
                var item=i==0?Item.Bandage:i==1?Item.Kit:Item.Antiseptic;int n=game.bag.Count(item);
                if(n>0 && Button(x+i*145,596,139,Tr(Pack.Labels[(int)item])+" ×"+n))game.Consume(item);}
            Text(x,643,465,$"{Tr("Wetness")}  {game.wetness:0}%   /   {Tr(game.ChillState)}",17,0x96cadd);
            Text(x,682,456,game.noticeTime>0?Message(game.notice):"",17,Green);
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
