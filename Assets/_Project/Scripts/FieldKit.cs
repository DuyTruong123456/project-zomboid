using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        int drag=-1,dropConfirm=-1;
        Fitting lootSource;
        float pressTime;
        void UseItem(int i)
        {
            Item item=(Item)game.bag.ids[i];
            int slot=Pack.Gear(item);
            if(slot==5){if(Switch((int)item+1,i))Show(ScreenMode.Play);else game.Tell("Hands busy");}
            else if(slot>=0)game.Equip(i);
            else if(item==Item.Ammo || item==Item.RifleAmmo){if(!game.FirearmDrawn || game.SelectedAmmo!=item)game.Tell(item==Item.Ammo?"Draw the pistol first":"Draw the rifle first");else{ReloadWeapon();if(game.reloading>0)Show(ScreenMode.Play);}}
            else if(item==Item.Rifle){if(game.RecoverRifle()){Switch(Expedition.FieldRifle);Show(ScreenMode.Play);}}
            else if(item==Item.SignalCharge){if(game.TossSignalCharge(game.X+5*game.FaceX,game.Z+5*game.FaceZ))Show(ScreenMode.Play);}
            else if(item==Item.Journal){game.Tell("Mercy hospital lies northeast. Supplies at the freight depot.");game.LogEntry(game.notice);}
            else if(item==Item.Cell)game.RechargeFlashlight();
            else game.Consume(item,i);
            selected=drag=dropConfirm=-1;split=false;
        }
        void QuickUse(Fitting o)
        {
            if(o==null || game.searching!=null)return;
            if(game.LastShiftNote(o)&&(!game.LastShiftDiscovered||game.LastShiftActive))
            {
                if(!game.LastShiftDiscovered)game.Act(o,Expedition.LastShiftRead);
                // Only show the existing legal local actions after actual
                // discovery. Never choose the player's response for them.
                if(game.LastShiftActive&&choices.Contains(o)){context=true;placeSlot=-1;}
                return;
            }
            if(o.kind==Fixture.Stairs){game.Tell("Walk onto the steps to change floors");return;}
            // A real local breach with a living patient behind the divider
            // changes the quick-use prompt to an explicit choice. The normal
            // Open action remains legal on the context menu, never locked.
            if(game.MercyRearExitChoice(o)&&choices.Contains(o))
            {context=true;placeSlot=-1;game.Tell(game.MercyRearExitStatus);return;}
            if(game.MercyDividerBreachWarning(o)&&choices.Contains(o))
            {context=true;placeSlot=-1;game.Tell(Expedition.MercyBreachCue);return;}
            if(o.Container && !o.state.locked && !o.state.broken && !o.state.open)game.Act(o,"Open");
            if(o.kind==Fixture.Drop){game.Act(o,"Pick up");return;}
            if(game.Secured(o)){game.Act(o,"Release");return;}
            if(o.Passage && o.state.locked){game.Act(o,"Unlock");return;}
            foreach(var action in o.Actions(game)){ActOn(o,action);return;}
        }
        void ActOn(Fitting source,string action)
        {
            if(action=="Take" || action=="Pick up"){lootSource=source;Show(ScreenMode.Loot);}
            else if(action=="Place")placeSlot=0;
            else if(action=="Store chilled food")placeSlot=1;
            else if(action=="Take chilled food")placeSlot=2;
            else {game.Act(source,action);if(game.searching!=null)context=false;}
        }
        void LootPanel()
        {
            var o=lootSource;var s=o.state;bool floor=o.kind==Fixture.Drop;
            var item=floor || o.kind==Fixture.Table?(Item)s.item:o.loot;
            int id=(int)item,qty=s.removed?0:floor?1:s.stock;
            float x=w/2-480;
            Panel(new Rect(x-32,42,1024,716),ink);
            Text(x,73,448,o.Title,27,Gold);
            Text(x+493,73,465,Tr("Pack")+"    /    "+game.bag.Load+" / "+game.bag.limit+" kg",24,Gold);
            for(int i=0;i<12;i++)
            {
                float a=x+493+i%4*117,b=148+i/4*122;
                Panel(new Rect(a,b,111,116),Tint(0x293129));
                if(game.bag.counts[i]==0)continue;
                Icon(game.bag.ids[i],a+14,b+3,82);
                Text(a+6,b+82,99,Tr(Pack.Labels[game.bag.ids[i]])+" ×"+game.bag.counts[i],15);
            }
            if(qty<=0){Text(x,180,420,"Empty",24);return;}
            Icon(id,x+110,118,206);
            Text(x,327,446,Tr(Pack.Labels[id])+"   × "+qty+"    /    "+Pack.Weight[id]+" kg",24);
            Text(x,378,446,ItemCatalog.Notes[id],17,Ivory,62);
            bool weapon=Pack.Gear(item)==5;
            if(weapon)Text(x,450,460,$"Melee   {s.condition}%    /    {Weapon.For(item).power} hit   vs   {game.Melee.name} {game.Melee.power}",18,Green);
            // Multi-item gear caches need both distinct actions; keep the
            // original wide row for a lone action.
            bool splitActions=weapon && qty>2;
            bool equip=weapon && Button(x,589,splitActions?207:431,"Take and equip",false,58);
            bool all=qty>1 && Button(x+220,516,211,"Take all",false,58);
            bool half=qty>2 && Button(splitActions?x+220:x,589,splitActions?211:431,"Take half",false,58);
            if(Button(x,516,qty>1?207:431,"Take one",true,58) || equip || all || half)
                TakeLootSelection(o,item,floor,qty,equip,all,half);
            Text(x,680,950,game.noticeTime>0?Message(game.notice):"",18,Gold);
        }
        void TakeLootSelection(Fitting o,Item item,bool floor,int qty,bool equip,bool all,bool half)
        {
            int id=(int)item;
            int dest=System.Array.IndexOf(game.bag.counts,0);
            int before=game.bag.Count(item);
            for(int i=0;i<(all?qty:half?qty/2:1);i++)
            {
                game.Act(o,floor?"Pick up":"Take");
                if(game.bag.Count(item)==before+i)break;
            }
            int taken=game.bag.Count(item)-before;
            if(taken>0)
            {
                game.Tell(Tr(Pack.Labels[id])+"   +"+taken+(all && taken<qty?"   /   "+Tr("Pack full"):""));
                if(equip && !Switch(id+1,dest))game.Tell("Stored in pack • hands busy");
                if(equip || taken==qty)Show(ScreenMode.Play);
            }
        }
        bool work;
        static readonly string[] labels={"Head","Body","Legs","Feet","Backpack","Primary","Secondary","Belt","Light"};
        static readonly string[] starter={"—","Jacket","Jeans","Boots","Daypack","Bat","Pistol","—","Pocket light"};
        void Icon(int id,float x,float y,float size)
        {
            GUI.DrawTexture(new Rect(x,y,size,size),catalog.icons[id],ScaleMode.ScaleToFit,true);
        }
        void SortVisibleInventory(PackSortMode order)
        {
            string result=game.SortInventory(storage,order);
            // A sorting operation invalidates displayed slot selection. Never
            // let a prior drop confirmation, split or drag act on a new item.
            selected=drag=dropConfirm=-1;split=false;game.Tell(result);
        }
        void Inventory()
        {
            float x=w/2-490;
            Panel(new Rect(x-32,42,1044,716),ink);
            Panel(new Rect(x-32,42,1044,4),Tint(Gold));
            bool depot=game.Depot;
            if(!depot)storage=false;
            var pack=storage?game.Stores:game.bag;
            Text(x,72,348,(storage?Tr("Locker").ToUpper():Tr("Field pack").ToUpper())+"   /   "+pack.Load+" / "+pack.limit+" kg",25,Gold);
            if(Button(x+354,70,124,"Sort category",false,38,14)){SortVisibleInventory(PackSortMode.Category);return;}
            if(Button(x+486,70,126,"Oldest food first",false,38,14)){SortVisibleInventory(PackSortMode.OldestFood);return;}
            Text(x+862,70,116,pack.Load*100/pack.limit+"%",20,pack.Load>=pack.limit?Red:Green);
            Panel(new Rect(x,113,570f*pack.Load/pack.limit,4),Tint(Gold));
            if(Button(x+620,64,225,work?"Equipment":"Crafting ledger"))
            {
                work=!work;if(!work){craftSearchFocused=false;GUI.FocusControl(null);}
            }
            int hover=-1;
            var ev=Event.current;
            for(int i=0;i<12;i++)
            {
                float a=x+i%4*145,b=131+i/4*112;
                var rect=new Rect(a,b,136,103);
                bool over=rect.Contains(ev.mousePosition);
                int n=pack.counts[i],id=pack.ids[i];
                Panel(rect,Tint(i==selected?0x545c48:over?0x434a39:0x292e26));
                if(i==selected)Panel(new Rect(a,b,4,103),Tint(Gold));
                if(n>0)
                {
                    Icon(id,a+30,b+3,75);
                    Text(a+9,b+70,120,Pack.Labels[id],15);
                    Text(a+92,b+4,36,"×"+n,15,Gold,25,TextAnchor.MiddleRight);
                    if(Pack.Gear((Item)id)>=0) Panel(new Rect(a+9,b+97,115*(1-pack.wear[i]/100f),3),Tint(Green));
                }
                if(!over)continue;
                if(n>0) hover=i;
                if(ev.type==EventType.MouseDown)
                {
                    dropConfirm=-1;
                    if(ev.button==1){selected=n>0?i:-1;drag=-1;}
                    else if(!storage && n>0 && ev.clickCount==2 && !Mobile)UseItem(i);
                    else {drag=i;pressTime=Time.unscaledTime;}
                    ev.Use();
                }
                if(ev.type==EventType.MouseUp && drag>=0)
                {
                    int from=drag!=i?drag:selected;
                    if(drag==i && Time.unscaledTime-pressTime>.38f)selected=n>0?i:-1;
                    else if(from>=0 && from!=i && pack.counts[from]>0 && (drag!=i || n==0 || split)){pack.Move(from,i,split);selected=-1;split=false;}
                    else {selected=i==selected?-1:n>0?i:-1;split=false;}
                    drag=-1;ev.Use();
                }
            }
            if(ev.type==EventType.MouseUp)drag=-1;
            if(drag>=0 && pack.counts[drag]>0 && ev.type==EventType.Repaint)Icon(pack.ids[drag],ev.mousePosition.x-26,ev.mousePosition.y-26,52);
            if(selected>=0 && pack.counts[selected]>1 && Button(x,478,depot?88:112,"Split",split,48,14))split=!split;
            if(depot)
            {
                if(Button(x+96,478,113,storage?"Backpack":"Locker",false,48,14)){storage=!storage;split=false;selected=drag=dropConfirm=-1;return;}
                if(selected>=0&&pack.counts[selected]>0)
                {
                    bool one=Button(x+218,478,108,storage?"Take one":"Store one",false,48,14);
                    bool whole=pack.counts[selected]>1&&Button(x+334,478,113,storage?"Take stack":"Store stack",false,48,14);
                    if(one||whole)
                    {
                        int id=pack.ids[selected],qty=whole?pack.counts[selected]:1,moved=game.MoveLockerItems(storage,selected,whole);
                        if(moved>0)game.Tell(Tr(storage?"Pack":"Locker")+"   +"+moved+"/"+qty+"   "+Tr(Pack.Labels[id]));
                        else game.Tell(moved<0&&game.switching>0?"Finish equipping first":moved<0?"No access":"No room");
                        selected=drag=dropConfirm=-1;split=false;return;
                    }
                }
            }
            if(selected>=0 && !storage && Button(x+(depot?455:420),478,depot?117:150,dropConfirm==selected?"Confirm drop":"Drop one",dropConfirm==selected,48,14)){if(dropConfirm!=selected)dropConfirm=selected;else{game.Drop(selected);selected=dropConfirm=-1;}}
            int detail=selected>=0?selected:hover;
            if(detail>=0 && pack.counts[detail]>0)
            {
                int id=pack.ids[detail];var item=(Item)id;int slot=Pack.Gear(item);
                Icon(id,x,544,83);
                Text(x+97,542,471,Tr(Pack.Labels[id])+"   × "+pack.counts[detail]+"    /    "+Pack.Weight[id]+" "+Tr("kg each    /    1 slot"),18,Gold);
                Text(x+97,572,488,Tr(ItemCatalog.Notes[id])+(slot==5?"   /   "+Weapon.For(item).power+" hit   •   "+Weapon.For(item).reach+" m":""),15);
                string detailState=Pack.Perishable(item)?Tr(game.MealStatus(pack,detail))+"   •   "+Tr(item==Item.Fish?"Fresh fish":item==Item.Venison?"Fresh venison":item==Item.Apple?"Fresh apples":item==Item.Berries?"Fresh berries":"Fresh servings")+" "+pack.FreshPerishables(detail,game.MealNow)+"/"+pack.counts[detail]:Tr("Condition")+" "+(100-pack.wear[detail])+"%   •   "+Tr("Stack limit")+" "+Pack.Stack(item);
                if(item==Item.Ration&&pack.LatestPerishableDeadline(detail)>game.MealNow)
                    detailState+="  •  "+Tr("Longest freshness left")+" "+Mathf.CeilToInt(pack.LatestPerishableDeadline(detail)-game.MealNow)+" "+Tr("min");
                if(game.MealUpsetRisk(pack,detail))detailState+=" • "+Tr("Stomach upset risk");
                Text(x+97,599,482,detailState,15,game.MealUpsetRisk(pack,detail)?Gold:Green,38,localize:false);
                if(selected>=0 && !storage)
                {
                    bool usable=item is Item.Food or Item.Water or Item.Kit or Item.Bandage or Item.Antiseptic or Item.Ammo or Item.RifleAmmo or Item.Rifle or Item.SignalCharge or Item.Ration or Item.Journal or Item.Cell or Item.Apple or Item.Berries;
                    if((slot>=0||usable) && Button(x,638,145,slot>=0 || item==Item.Rifle?"Equip":item==Item.Journal?"Read":item is Item.Ammo or Item.RifleAmmo?"Reload":item==Item.SignalCharge?"Throw":"Use",true))
                    {
                        UseItem(selected);
                    }
                    if(slot>=0&&pack.wear[detail]>0)
                    {
                        if(Expedition.FabricGearSlot(slot))
                        {
                            if(Button(x+165,638,215,game.ExpertMendingUnlocked?"Expert mend • 1 cloth":"Mend • 1 cloth"))
                                game.Tell(game.ExpertMendingUnlocked?game.ExpertMendPackedGarment(detail):game.MendPackedGarment(detail));
                        }
                        else if(Button(x+165,638,215,"Repair • 1 scrap"))
                        {if(pack.Take(Item.Parts))pack.wear[detail]=0;else game.Tell("Need scrap");}
                    }
                }
            }
            else Text(x,562,590,"Drag or tap twice to move stacks. Select an item for actions.",16,Green);
            if(work)CraftLedgerPanel(x+620);
            else
            {
                Text(x+620,132,355,"WORN & CARRIED",18,Gold);
                for(int j=0;j<9;j++)
                {
                    int id=game.gear[j]-1;float y=177+j*54;
                    Panel(new Rect(x+613,y,368,50),Tint(0x252b24));
                    Text(x+622,y+9,111,labels[j],15,Green);
                    if(id>=0)Icon(id,x+715,y+2,47);
                    if(id>=0&&Expedition.FabricGearSlot(j))
                    {
                        Text(x+769,y+4,149,Pack.Labels[id],15);
                        Text(x+769,y+27,45,(100-game.damage[j])+"%",13,game.damage[j]>=70?Red:Green);
                        if(game.damage[j]>0&&Button(x+816,y+25,99,game.ExpertMendingUnlocked?"Expert mend":"Mend • 1 cloth",true,23,11))
                            game.Tell(game.ExpertMendingUnlocked?game.ExpertMendWornGarment(j):game.MendWornGarment(j));
                    }
                    else Text(x+769,y+9,149,id<0?starter[j]:Pack.Labels[id],16);
                    if(id>=0 && Button(x+916,y+3,62,"Off",false,43,15)){if(j!=5)game.Unequip(j);else if(Switch(0))Show(ScreenMode.Play);else game.Tell("Hands busy");}
                }
                Text(x+616,668,374,Tr("Melee")+" "+(100-game.Wear)+"%     "+Tr("High beam")+" "+(int)game.battery+"%",16,Gold);
            }
            Text(x,702,982,game.noticeTime>0?Message(game.notice):"Time paused",17,Green);
        }
        void ObjectPanel()
        {
            if(wheel || game.switching>0 || game.reloading>0)return;
            if(game.grab>0){if(Button(w*.5f-116,493,232,Mobile?"Break free":"Space • Break free",true))game.Push();return;}
            if(game.ReachFire()!=null && !context)return;
            if(!context && game.TalkNear() is Resident nearby)
            {
                if(Button(w/2-131,615,262,Mobile?"Talk • "+nearby.Name:"E    /    Talk to "+nearby.Name,true)){Show(ScreenMode.Camp);response=game.Recruit(nearby,"Talk");}
                // Emily can stand beside the live triage threshold. Offer
                // the existing object menu rather than hiding door actions.
                if(choices.Exists(f=>f.id==Parcel.MercyTriageDoor||game.MercyRearExitChoice(f))&&Button(w/2+139,615,82,Mobile?"More":"Q  +"))context=true;
                return;
            }
            if(focus==null || game.climb>0)return;
            var o=focus;
            if(game.searching!=null)
            {
                Panel(new Rect(w/2-171,490,342,58),ink);
                Text(w/2-148,497,300,game.LastShiftManualWorking?Tr("Working on the manual pharmacy release"):Tr("Searching")+" "+Tr(game.searching.Title),17);
                Panel(new Rect(w/2-150,535,300*(1-game.remaining/game.period),5),Tint(Gold));return;
            }
            if(!context)
            {
                if(o.kind==Fixture.Stairs)
                {
                    Panel(new Rect(w/2-180,Mobile?567:620,360,45),ink);
                    Text(w/2-174,Mobile?567:620,348,Tr("Walk onto the steps to change floors"),17,Gold,45,TextAnchor.MiddleCenter);
                    if(Button(w/2+184,Mobile?563:620,82,Mobile?"More":"Q  +"))context=true;
                    return;
                }
                string verb="Inspect";foreach(var action in o.Actions(game)){verb=action;break;}
                if(o.Container && !o.state.searched && !o.state.locked)verb="Search";
                if(game.Secured(o))verb="Release";else if(o.Passage && o.state.locked)verb="Unlock";
                string prompt=game.LastShiftNote(o)&&(!game.LastShiftDiscovered||game.LastShiftActive)?
                    Tr(game.LastShiftDiscovered?"Choose response":"Read admissions ledger"):Tr(verb)+" "+Tr(o.Title);
                if(game.MercyDividerBreachWarning(o))prompt=Tr("Check divider risk");
                if(game.MercyRearExitChoice(o))prompt=Tr("Check rear exit risk");
                // Keyboard E uses the existing world prompt when it is present.
                // Keep the mouse action and Q/More, but do not display another
                // contradictory E label for a nearby fixture.
                bool legacyPrompt=game.Prompt.Length>0;
                string objectButton=legacyPrompt?Tr("Nearby object")+" / "+prompt:"E    /    "+prompt;
                if(!Mobile && Button(w/2-156,620,312,objectButton,!legacyPrompt,48,legacyPrompt?15:17))QuickUse(o);
                if(Button(w/2+160,Mobile?563:620,82,Mobile?"More":"Q  +"))context=true;
                if(Mobile && game.Prompt.Length==0){
                    Panel(new Rect(w/2-141,567,282,45),ink);
                    Text(w/2-137,567,274,prompt,17,Gold,45,TextAnchor.MiddleCenter);}
                return;
            }
            float x=w-390,y=281;
            if(Application.isMobilePlatform)x=w*.5f-177;
            Panel(new Rect(x,y,360,377),ink);
            Text(x+17,y+12,252,o.Title,22,Gold);
            if(Button(x+298,y+8,50,"×",false,40))context=false;
            if(choices.Count>1 && Button(x+14,y+56,330,Tr("Next nearby")+"    "+(choice%choices.Count+1)+" / "+choices.Count+"    ›",false,41))
            { choice=(choice+1)%choices.Count;placeSlot=-1;return; }
            var s=o.state;
            string state=s.boarded?"Barricaded":s.broken?"Broken":s.locked?"Locked":s.open?"Open":s.on?"On":o.Container||o.Passage?"Closed":"Ready";
            if(game.RadioLureActive(o))state=Tr("Battery lure active");
            else if(o.kind==Fixture.Curtain)state=Tr(s.open?"Curtain open":"Curtain closed");
            else if(o.Passage)state=Tr(state)+"    •    "+(s.boarded?s.barricadeIntegrity:s.condition)+"% integrity";
            else if(game.LastShiftNote(o)&&game.LastShiftDiscovered)state=Tr(game.LastShiftActive&&game.lastShiftPlan==0?"Choose response":game.LastShiftLabel);
            else if(o.house!=null)state=Tr(state)+"    •    "+Tr(o.house.Power?"Powered":"No mains");
            if(o.Container && s.open && s.searched || o.kind==Fixture.Table && s.stock>0)
            {
                int id=o.kind==Fixture.Table?s.item:(int)o.loot;
                if(s.stock>0)Icon(id,x+18,y+99,49);
                state=s.stock==0?"Empty":Tr(Pack.Labels[id])+"   × "+s.stock;
            }
            Text(x+72,y+109,280,state,15,Green);
            if(game.HomeFridge(o))
                Text(x+16,y+130,335,Tr(game.ColdStorageStatus)+"   "+game.coldStorage.Load+"/"+Expedition.ColdStorageCapacity+" kg",13,game.ColdStorageCooling?Green:Gold,20);
            else if(BathWater.Eligible(o))
                Text(x+16,y+130,335,game.BathWaterInspect(o),13,BathWater.Remaining(o)>0?Green:Gold,20);
            else if(game.MercyDividerBreachWarning(o))
                Text(x+16,y+130,335,Tr("Front breach heard • Emily behind divider"),13,Gold,20);
            else if(game.MercyRearExitChoice(o))
                Text(x+16,y+130,335,Tr(game.MercyRearExitStatus),13,Gold,20);
            else if(game.LastShiftActive&&game.lastShiftPlan==2&&o.house?.id==Parcel.Mercy&&o.kind==Fixture.Chair&&!o.state.removed)
                Text(x+16,y+130,335,Tr("Dismantle: one plank • seat lost"),13,Gold,20);
            else if(game.MercyLampSalvageOffered(o))
                Text(x+16,y+130,335,Tr(o.state.on?"Switch the lamp off first":"One scrap • lamp and light lost"),13,Gold,20);
            else if(game.ScheduledUtility(o)&&o.kind==Fixture.Panel)
                Text(x+16,y+130,335,Tr(game.LocalMainsStatus(o))+" "+Tr("Day")+" "+game.LocalMainsNextDay(o)+" "+game.LocalMainsNextTime(o),13,o.house.MainsAvailable?Green:Gold,20);
            // Two equal, explicitly described responses, not an arbitrary
            // gold generic Inspect button. The original inspect remains
            // available separately and neither plan is selected for the player.
            if(game.LastShiftNote(o)&&game.LastShiftActive)
            {
                if(Button(x+14,y+151,330,Tr(Expedition.LastShiftEvacuate),false,44,16))ActOn(o,Expedition.LastShiftEvacuate);
                Text(x+20,y+197,320,Tr("Help Emily and leave by a real exit."),14,Ivory,38);
                if(Button(x+14,y+242,330,Tr(Expedition.LastShiftWard),false,44,16))ActOn(o,Expedition.LastShiftWard);
                Text(x+20,y+288,320,Tr("Restore the pharmacy and staff the ward."),14,Ivory,38);
                if(Button(x+14,y+330,330,Tr("Inspect"),false,34,15))ActOn(o,"Inspect");
                return;
            }
            int j=0;
            if(placeSlot>=0)
            {
                bool chilled=placeSlot>0,take=placeSlot==2;
                if(chilled&&(!game.HomeFridge(o)||!s.open)){placeSlot=-1;return;}
                var source=take?game.coldStorage:game.bag;
                string action=take?"Take chilled food":chilled?"Store chilled food":"Place";
                for(int i=0;i<12;i++)if(source.counts[i]>0&&(!chilled||Pack.Perishable((Item)source.ids[i])))
                {
                    string label=Tr(Pack.Labels[source.ids[i]]);
                    if(chilled){string freshness=game.MealStatus(source,i);label+=" ×"+source.counts[i]+"\n"+Tr(freshness=="Mixed freshness"?"Mixed ages":freshness);}
                    if(Button(x+14+j%3*113,y+152+j/3*52,107,label,false,46,14))
                    {game.Act(o,action,i);placeSlot=-1;break;}
                    j++;
                }
                if(j==0){game.Tell(chilled?"Select perishable food":"Pack empty");placeSlot=-1;}
                return;
            }
            foreach(var action in o.Actions(game))
            {
                float a=x+14+j%2*169,b=y+151+j/2*52;
                string icon=action switch {"Search"=>"?","Open"=>"›","Close"=>"‹","Take" or "Pick up"=>"+","Inspect"=>"i","Break"=>"!","Board"=>"=",_=>"·"};
                bool breachChoice=action=="Open"&&game.MercyDividerBreachWarning(o);
                bool rearChoice=game.MercyRearExitChoice(o)&&(action is "Open" or "Unboard" or "Break");
                string label=breachChoice||rearChoice?Tr(action+" anyway"):icon+"   "+Tr(action);
                if(Button(a,b,161,label,j==0&&!breachChoice&&!rearChoice,46,16))
                {
                    ActOn(o,action);
                    break;
                }
                j++;
            }
        }
    }
}
