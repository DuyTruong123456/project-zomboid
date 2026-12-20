using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        bool guideOpen;
        int guideSelected=1;
        void TrailGuidePanel(float a)
        {
            guideSelected=Mathf.Clamp(guideSelected,1,TrailGuide.Count);
            for(int i=1;i<=TrailGuide.Count;i++)
            {
                string state=game.HasGuide&&!game.HasPin&&game.guideTracking==i?"Tracking":game.GuideKnown(i)?"Mapped":"Rumor";
                if(Button(a+27,184+(i-1)*31,477,Tr(state)+"   /   "+Tr(TrailGuide.Name(i)),i==guideSelected,28,15))guideSelected=i;
            }
            bool valid=game.GuideSpot(guideSelected,out float x,out float z);
            Text(a+28,469,472,Tr(TrailGuide.Note(guideSelected)),17,Coal,107);
            Text(a+28,575,472,valid?$"{Tr("East")} {x:0}   /   {Tr("North")} {z:0}   •   {game.Range(x,z):0} m":"",16,0x4c5840,30);
            if(game.HasGuide&&!game.HasPin&&game.guideTracking==guideSelected)
            {
                if(Button(a+28,617,228,"Stop tracking guide",true,49,16))game.ClearGuide();
            }
            else if(Button(a+28,617,228,"Track outing",true,49,17) && valid)game.TrackGuide(guideSelected);
            if(Button(a+268,617,234,"Track on map",false,49,17) && valid)
            {
                game.TrackGuide(guideSelected);Show(ScreenMode.Map);pan=new Vector2(-x,z)*chartScale;
            }
            Text(a+28,678,472,Tr("Guide tracking never changes story or lead progress."),15,Coal,30);
        }
    }
}

