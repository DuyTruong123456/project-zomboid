using UnityEngine;
using System.Text;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        string craftQuery="";
        int craftPage,craftSelected;
        bool craftSearchFocused;
        void ResetCraftLedger(){craftQuery="";craftPage=craftSelected=0;craftSearchFocused=false;}
        void CraftLedgerPanel(float x)
        {
            Text(x,132,355,"CRAFTING LEDGER",19,Gold);
            Text(x,163,355,"Search recipe, output or ingredient",14,Green,22);
            GUI.SetNextControlName("CraftRecipeSearch");
            string query=GUI.TextField(new Rect(x,186,275,32),craftQuery,42,entry);
            craftSearchFocused=GUI.GetNameOfFocusedControl()=="CraftRecipeSearch";
            if(query!=craftQuery){craftQuery=query;craftPage=craftSelected=0;}
            if(Button(x+282,186,73,"Clear search",false,32,14)){craftQuery="";craftPage=craftSelected=0;craftSearchFocused=false;GUI.FocusControl(null);}
            var rows=CraftingLedger.Search(craftQuery,Tr);
            if(rows.Count==0){Text(x,248,355,"No matching recipes",18,Gold);return;}
            int pages=CraftingLedger.Pages(rows.Count);
            craftPage=Mathf.Clamp(craftPage,0,pages-1);
            int first=craftPage*CraftingLedger.PageSize,end=Mathf.Min(rows.Count,first+CraftingLedger.PageSize);
            if(craftSelected<first||craftSelected>=end)craftSelected=first;
            for(int i=first;i<end;i++)
            {
                if(Button(x,225+(i-first)*42,355,rows[i].Title,i==craftSelected,37,16))
                {craftSelected=i;craftSearchFocused=false;GUI.FocusControl(null);}
            }
            if(craftPage>0&&Button(x,355,78,"Prev",false,29,13)){craftPage--;craftSelected=craftPage*CraftingLedger.PageSize;}
            if(craftPage<pages-1&&Button(x+277,355,78,"Next",false,29,13)){craftPage++;craftSelected=craftPage*CraftingLedger.PageSize;}
            Text(x+84,355,186,(craftPage+1)+" / "+pages+"  •  "+rows.Count+" "+Tr("Recipes"),15,Green,29,TextAnchor.MiddleCenter,false);
            var r=rows[craftSelected];var preview=game.PreviewCraft(r.Id);
            Text(x,392,355,Tr(r.Title)+"  /  "+Tr(r.Category),17,Gold,26,localize:false);
            Text(x,419,355,Tr("Produces")+"  "+Tr(r.Output),15,Ivory,23,localize:false);
            var ingredients=new StringBuilder();
            void Line(string name,int needed,int available)
            {
                if(ingredients.Length>0)ingredients.Append("  •  ");
                ingredients.Append(Tr(name)).Append(" ").Append(available).Append("/").Append(needed);
            }
            foreach(var i in r.Ingredients)
                Line(Pack.Labels[(int)i.Item],i.Count,r.Preservation&&Pack.Perishable(i.Item)?game.bag.FreshPerishableCount(i.Item,game.MealNow+preview.Minutes):game.bag.Count(i.Item));
            if(r.RawWater>0)Line("Raw jug water",r.RawWater,game.camp.jug);
            Text(x,444,355,Tr("Pack & jug / required")+"  •  "+ingredients,15,Ivory,51,localize:false);
            Text(x,497,355,Tr("Craft location")+"  "+Tr(r.Location),15,Green,30,localize:false);
            Text(x,528,355,Tr("Tool")+"  "+Tr(r.Tool),15,Green,28,localize:false);
            Text(x,558,355,Tr("Time")+"  "+preview.Minutes+" "+Tr("min"),15,Gold,25,localize:false);
            Text(x,586,355,preview.Ready?"Ready to craft":preview.Reason,15,preview.Ready?Green:Gold,43);
            if(preview.Ready)
            {
                if(Button(x,640,355,"Craft recipe",true,48))
                {craftSearchFocused=false;GUI.FocusControl(null);game.Tell(game.ExecuteCraft(r.Id));}
            }
            else
            {
                Panel(new Rect(x,640,355,48),Tint(0x333b33));Text(x+5,640,345,"Recipe unavailable",16,Gold,48,TextAnchor.MiddleCenter);
            }
        }
    }
}
