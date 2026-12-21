using System;
namespace Greywood
{
    public sealed class Site
    {
        public readonly string name,note;
        public readonly int x,z,tint;
        public readonly Item[] loot;
        public Site(string title,int x,int z,int tint,string note,params Item[] loot)
        {
            name=title; this.x=x; this.z=z; this.tint=tint; this.note=note; this.loot=loot;
        }
        public static readonly Site[] All={
            new Site("Timber yard",0,14,0x547167,"Dad left boards by the saw.",Item.Wood,Item.Wood,Item.Wood,Item.Wood,Item.Parts,Item.Axe),
            new Site("Corner shop",16,14,0x99583e,"Last delivery. No driver.",Item.Food,Item.Food,Item.Water,Item.Water,Item.Cloth),
            new Site("Fire station",16,-14,0x9e493a,"Tower out. Try the western relay.",Item.Ammo,Item.Ammo,Item.Parts,Item.Parts,Item.Cloth),
            new Site("Greenhouse",0,-14,0x466b55,"Yarrow for cuts. Wrap it tight.",Item.Herbs,Item.Herbs,Item.Water,Item.Food,Item.Cloth),
            new Site("West relay",-16,0,0x526579,"Channel nine. Anyone still listening?",Item.Radio,Item.Parts,Item.Ammo,Item.Wood),
            new Site("Ranger lodge",-16,-14,0x735944,"Meet at the relay at dawn.",Item.Axe,Item.Bandage,Item.Food,Item.Water,Item.Wood,Item.Wood),
            new Site("Pump house",-16,14,0x426b78,"Pressure restored. Return here for clean water.",Item.Parts,Item.Water)
        };
    }

    public sealed partial class Expedition
    {
        public int[] collected=new int[Site.All.Length];
        public int boards,reinforcement,crafts;
        public bool rested,transmitted,pump;
        public int lastRefill;
        public bool Raining=>WeatherCalendar.Raining(day,minutes);
        public bool Night=>minutes<300 || minutes>=1140;
        public bool Dusk=>minutes>=1080 && minutes<1140 || minutes>=300 && minutes<360;
        public string Phase=>Night?"NIGHT":Dusk?(minutes<720?"DAWN":"DUSK"):minutes<720?"MORNING":minutes<1080?"AFTERNOON":"EVENING";
        public string Locality=>inside?.name??(level==0&&Foxglove.Clearing(X,Z)?"Foxglove campsite":level==0&&Range(RailYard.X,RailYard.Z)<22?"Sawtooth freight yard":level==0&&Range(-45,-60)<13.5f?"Orchard house":WoodlandName??District);
        public string District=>County.Zone(X,Z)!=4?County.Names[County.Zone(X,Z)]:X< -9?"West ridge":Z>8?"North mills":Z< -8?"Southbank":"Greywood";
        public bool Indoors
        {
            get
            {
                if(inside!=null || Home || (Math.Abs(X-16)<4 && Math.Abs(Z)<4)) return true;
                foreach(var site in Site.All) if(Math.Abs(X-site.x)<4 && Math.Abs(Z-site.z)<4) return true;
                return false;
            }
        }
        public bool AtBed=>Range(-2.9f,1.8f)<2.1f && Home;
        public int NearSite
        {
            get
            {
                for(int i=0;i<Site.All.Length;i++)
                {
                    Site s=Site.All[i];
                    if(Range(s.x,s.z)<2.1f) return i;
                }
                return -1;
            }
        }
        public string Prompt
        {
            get
            {
                string forest=ForestPrompt;if(forest.Length>0)return forest;
                string fire=FieldFirePrompt;if(fire.Length>0)return fire;
                string trade=TradePrompt;if(trade.Length>0)return trade;
                if(AtDoor) return boards>0?"B   Remove boards":!Open?"E   Open door":door.Overlaps(X,Z)?"Clear the doorway":"E   Close door";
                if(AtKit && !Kit) return "E   Take medical kit";
                if(AtBed) return "E   Sleep until dawn";
                int i=NearSite;
                if(i==6 && transmitted) return !pump?"E   Restore pump":lastRefill==day?"Refills tomorrow":"E   Fill water bottles";
                return "";
            }
        }
        public string Goal=>!Kit?"Recover the clinic kit":!Done?"Return and close the door":
            !rested?(boards==0?"Barricade inside · B":"Sleep at the bed · E"):
            !transmitted?"Repair the radio at home":!pump?"Restore the pump house":"Water restored · Survive";
        public void Populate()
        {
            enemies.Add(new Infected(1,9,6));
            enemies.Add(new Infected(2,13,-7){injury=Affliction.Limping});
            enemies.Add(new Infected(3,-6,9));
            enemies.Add(new Infected(4,18,9,true));
            enemies.Add(new Infected(5,-13,-6,true));
            enemies.Add(new Infected(6,-4,-9));
            enemies.Add(new Infected(7,7,-14){injury=Affliction.Ambush,axisX=1});
            enemies.Add(new Infected(8,-18,-12));
            enemies.Add(new Infected(9,1,16));
            enemies.Add(new Infected(10,17,-16));
            enemies.Add(new Infected(11,-13,12){brute=true,hp=145});
            enemies.Add(new Infected(12,-16,16){crawler=true,hp=38,missing=12,injury=Affliction.Dragging});
            enemies.Add(new Infected(13,7.55f,26.35f){crawler=true,hp=36,injury=Affliction.Pinned});
        }
        public void Loot(int i)
        {
            if(i==6 && transmitted)
            {
                if(!pump)
                {
                    pump=true; Advance(15); Noise(X,Z,30,"knock");
                    Tell("Pump online · Fill two bottles here daily"); return;
                }
                if(lastRefill!=day && bag.Add(Item.Water,2)) { lastRefill=day; Tell("Filled two bottles"); }
                else Tell(lastRefill==day?"Tank refills tomorrow":"Free space for two bottles");
                return;
            }
            var site=Site.All[i];
            var house=parcels.Find(h=>h.id==81+i);
            int before=collected[i],left=0;
            if(house!=null)
            {
                foreach(var o in house.items)
                {
                    if(!o.Container || o.state.stock<=0) continue;
                    o.state.open=true;o.state.searched=true;
                    while(o.state.stock>0)
                    {
                        if(!bag.Add(o.loot)) { left+=o.state.stock; break; }
                        o.state.stock--;
                    }
                    if(!changes.Contains(o.state)) changes.Add(o.state);
                }
                collected[i]=left==0?site.loot.Length:Math.Min(site.loot.Length-1,before+1);
            }
            else while(collected[i]<site.loot.Length)
            {
                var item=site.loot[collected[i]];
                if(!bag.Add(item,item==Item.Ammo?5:1)) break;
                collected[i]++;
            }
            if(collected[i]!=before || left==0 && house!=null) Noise(X,Z,7,"door");
            Tell(left>0?"Pack full · some loot remains":before==collected[i] && house==null?"Already searched":site.note);if(before!=collected[i])LogEntry(site.note);
        }
        public void Barricade()
        {
            if(!Home || !AtDoor || Open) { Tell("Stand inside the closed front door"); return; }
            if(boards>0)
            {
                if(!bag.Add(Item.Wood)) { Tell("Free space for a plank"); return; }
                boards=0; Tell("Entrance cleared");
            }
            else
            {
                if(!bag.Take(Item.Wood)) { Tell("Find planks at the timber yard"); return; }
                boards=2+reinforcement;camp.raidGateDamage=0;Tell("Entrance secured");
            }
            Advance(8); Noise(4,0,13,"knock");
        }
        public void Sleep()
        {
            if(!AtBed || Open || boards==0 || bleeding>0 || Combat || enemies.Exists(e=>e.hp>0 && Math.Abs(e.x)<4 && Math.Abs(e.z)<4))
            { Tell("Close and board the door. Treat wounds and lose pursuers."); return; }
            float hours=(minutes<360?360:1800)-minutes;
            if(hours<=0 || hunger+pressure*hours*hungerPerHour/60>=100 || thirst+pressure*hours*thirstPerHour/60>=100)
            { Tell("Eat and drink before sleeping"); return; }
            AdvanceStressRest(hours); fatigue=0; Energy=1; health=Math.Min(100,health+22);
            boards--; rested=true; Sound?.Invoke("knock",4,0);
            if(enemies.Count<35) enemies.Add(new Infected(300+day,8,-6));
            Tell("Dawn · Fresh claw marks on the barricade");
        }
        public void Craft(int recipe)
        {
            if(!Home) { Tell("Craft at the shelter"); return; }
            if(recipe==0 && bag.Count(Item.Cloth)>0 && bag.Count(Item.Herbs)>0)
            {
                if(!bag.Add(Item.Antiseptic)) { Tell("Free a slot first"); return; }
                bag.Take(Item.Cloth); bag.Take(Item.Herbs); Tell("Healing salve ready");
            }
            else if(recipe==1 && reinforcement<2 && bag.Count(Item.Wood)>=2 && bag.Take(Item.Parts))
            {
                bag.Take(Item.Wood,2); reinforcement++; if(boards>0) boards++;
                Tell("Door frame reinforced");
            }
            else if(recipe==2 && rested && !transmitted && bag.Count(Item.Radio)>0 && bag.Take(Item.Parts,2))
            {
                bag.Take(Item.Radio); transmitted=true; Tell("A voice answers. Hold out until dawn.");
            }
            else if(recipe==3){if(!MakeFishingRig())return;}
            else { Tell("Missing materials or milestone"); return; }
            crafts++; Advance(Math.Max(4,14-crafts)); Noise(X,Z,9,"knock");
        }
        void Interact()
        {
            if(TryForestUse())return;
            if(AtDoor)
            {
                if(boards>0) { Tell("Remove boards first"); return; }
                if(Open && door.Overlaps(X,Z)) return;
                foreach(var e in enemies) if(e.hp>0 && door.Overlaps(e.x,e.z)) { Tell("Door blocked"); return; }
                Open=!Open; Array.Clear(passable,0,Cells); Noise(4,0,6,"door");
            }
            else if(AtKit && !Kit)
            {
                if(!bag.Add(Item.Kit)) { Tell("Pack full"); return; }
                Kit=true; Tell(bag.Add(Item.Wood)?"Kit + plank recovered · Return home":"Kit recovered · Find a plank at the mill");
            }
            else if(AtBed) Sleep();
            else if(NearSite==6 && transmitted) Loot(6);
        }
    }
}
