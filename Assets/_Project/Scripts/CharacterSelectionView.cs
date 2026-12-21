using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        SurvivorOrigin selectedOrigin=SurvivorOrigin.Morgan;
        bool personalPage;
        int characterPage;
        void CharacterSelect(float x)
        {
            Text(x,159,914,"Choose a survivor background. Each begins at the same shelter, with a different past, supplies and optional life story.",17,Green,50);
            const int perPage=3;
            int pages=(SurvivorBackground.Count+perPage-1)/perPage;
            characterPage=Mathf.Clamp(characterPage,0,pages-1);
            int first=characterPage*perPage;
            for(int i=first;i<Mathf.Min(first+perPage,SurvivorBackground.Count);i++)
            {
                var id=(SurvivorOrigin)i;float y=211+(i-first)*153;
                bool chosen=selectedOrigin==id;int accent=SurvivorBackground.Accent(id);
                Panel(new Rect(x,y,914,140),Tint(chosen?0x4a5140:0x303a32));
                Panel(new Rect(x,y,6,140),Tint(accent));
                Text(x+18,y+13,240,SurvivorBackground.Name(id),24,Ivory,34);
                Text(x+18,y+49,240,SurvivorBackground.Role(id),16,accent,27);
                Text(x+18,y+82,240,OriginAppearance.Caption(id),14,Green,28);
                Text(x+271,y+6,470,SurvivorBackground.Context(id),16,Ivory,75);
                Text(x+271,y+85,470,SurvivorBackground.StartKit(id),16,Green,46);
                if(Button(x+752,y+42,146,chosen?"Selected":"Choose",chosen,54,17))
                {
                    if(string.IsNullOrWhiteSpace(nameField)||nameField==SurvivorBackground.Name(selectedOrigin))nameField=SurvivorBackground.Name(id);
                    selectedOrigin=id;Show(ScreenMode.New);return;
                }
            }
            if(characterPage>0&&Button(x,674,210,"Previous page",false,44,16))characterPage--;
            Text(x+290,674,334,(characterPage+1)+" / "+pages,18,Gold,44,TextAnchor.MiddleCenter);
            if(characterPage+1<pages&&Button(x+704,674,210,"Next page",false,44,16))characterPage++;
        }
        void PersonalNotebook(float x)
        {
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
            if(game.PersonalStoryCompleted)Text(x,586,417,"Personal story completed",18,Green,51);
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
    }
}
