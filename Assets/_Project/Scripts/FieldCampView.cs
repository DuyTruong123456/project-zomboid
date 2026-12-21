using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        string fireResponse="";
        void FieldFirePanel()
        {
            Panel(new Rect(-inset/scale,-topInset/scale,Screen.width/scale,Screen.height/scale),new Color(.02f,.025f,.02f,.50f));
            float x=w/2-360;
            Panel(new Rect(x,154,720,479),ink);
            Text(x+28,177,660,"FOXGLOVE  /  CAMPFIRE",27,Gold);
            Text(x+28,225,660,Tr("Fire fuel")+"  "+Mathf.CeilToInt(game.fieldFireFuel)+" / 240",20,game.FieldFireLit?Green:Gold);
            Panel(new Rect(x+28,258,662,9),Tint(0x454b3b));Panel(new Rect(x+28,258,662*Mathf.Clamp01(game.fieldFireFuel/240),9),Tint(Gold));
            Text(x+28,278,662,Tr("One plank adds fuel; rain uses it three times faster."),17,Ivory,43);
            Text(x+28,318,662,Tr("Rain burns fuel faster. Smoke and noise can attract infected."),16,Gold,42);
            if(Button(x+28,366,324,Tr("Add fuel")+"  •  "+Tr("Plank")+" ×1",game.bag.Count(Item.Wood)>0 && game.fieldFireFuel<=120,53,18))fireResponse=game.TendFieldFire("Add fuel");
            if(Button(x+368,366,322,Tr("Warm up"),game.fieldFireFuel>=45,53,18))fireResponse=game.TendFieldFire("Warm up");
            int fishMinutes=game.CookingMinutes(12),gameMinutes=game.CookingMinutes(15);
            bool venison=game.bag.Count(Item.Venison)>0;
            if(Button(x+28,432,324,Tr("Cook fish")+"  •  ×"+game.bag.FreshFishCount(game.MealNow+fishMinutes),game.fieldFireFuel>=fishMinutes*3&&game.bag.FreshFishCount(game.MealNow+fishMinutes)>0,53,18))fireResponse=game.TendFieldFire("Cook fish");
            if(venison)
            {
                if(Button(x+368,432,322,Tr("Cook venison")+"  •  ×"+game.bag.FreshVenisonCount(game.MealNow+gameMinutes),game.fieldFireFuel>=gameMinutes*3&&game.bag.FreshVenisonCount(game.MealNow+gameMinutes)>0,53,18))fireResponse=game.TendFieldFire("Cook game");
                if(Button(x+28,498,208,Tr("Extinguish"),game.FieldFireLit,48,16))fireResponse=game.TendFieldFire("Extinguish");
                Text(x+248,500,442,Tr(fireResponse),17,Green,45);
            }
            else
            {
                if(Button(x+368,432,322,Tr("Extinguish"),game.FieldFireLit,53,18))fireResponse=game.TendFieldFire("Extinguish");
                Text(x+28,500,662,Tr(fireResponse),19,Green,45);
            }
            if(Button(x+28,561,662,"Leave",false,47))Show(ScreenMode.Play);
        }
    }
}
