using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        int section,bay,turn,blueprint,seedIndex,member,trade,area=-1;
        int courierMember=-1,courierReceiver=-1,courierMaterial,courierAmount=2;
        // UI-only preview; no save change or remote reservation.
        int escortDestinationPreview=-1;
        string response="";
        readonly RenderTexture[] faces=new RenderTexture[Resident.Names.Length];
        static readonly string[] campPages={"Overview","Build","Food & water","Residents","Expedition","Settlements"};
        static readonly string[] stages={"Prepared","Sown","Sprouting","Early growth","Developing","Mature"};
        float cursorX,cursorZ,focusX,focusZ;
        Installation Proposed=>new Installation{bay=bay,kind=(Facility)blueprint,turn=turn,placed=true,worldX=cursorX,worldZ=cursorZ};
        void MovePlan(float a,float b,bool focus)
        {
            var c=game.Current;
            cursorX=Mathf.Clamp(a,c.X-12,c.X+12);cursorZ=Mathf.Clamp(b,c.Z-12,c.Z+12);
            if(focus){focusX=cursorX;focusZ=cursorZ;}
            response="";
        }
        void NewPlan()
        {
            var c=game.Current;
            bay=0;while(bay<18 && c.At(bay)!=null)bay++;
            if(bay==18)bay=c.sites[0].bay;
            MovePlan(c.X-8.5f,c.Z-1.4f,true);
            if(game.AtCamp && c.claimed && c.At(bay)==null)
            {
                // Start with a clear preview, even after building on the previous default.
                for(int i=0;i<16;i++)
                {
                    string result=game.CheckSite(Proposed);
                    if(result=="" || result.StartsWith("Need materials"))break;
                    MovePlan(c.X+(i%2==0?-1:1)*(6.3f+i%4*.85f),c.Z-6+i/4*3.8f,true);
                }
            }
        }
        void Settlements(float x)
        {
            Text(x,119,577,"SETTLEMENTS    /    "+(game.outposts.Count+(game.camp.claimed?1:0))+" of 5",24,Gold,43);
            var h=game.Candidate;
            bool available=h!=null && game.Base(h.id)==null && game.camp.claimed;
            Text(x,172,639,available?h.name+"   •   Clear threats and close the door.":"Enter a ground-floor property to claim it after Greywood.",17,Green,49);
            if(available && Button(x+657,164,304,"Claim "+h.name,true,56,16)){var result=game.Establish();NewPlan();response=result;return;}
            for(int i=0;i<=game.outposts.Count;i++)
            {
                var b=i==0?game.camp:game.outposts[i-1];float y=235+i*85;
                Panel(new Rect(x,y,961,1),Tint(0x636854));
                Text(x,y+10,306,b.Name,19,Gold);
                Text(x,y+40,309,$"{game.Range(b.X,b.Z):0} m    E {b.X:0}   N {b.Z:0}",15);
                Text(x+310,y+10,339,$"{game.BedsUsed(b)}/{b.Capacity} beds    {b.sites.Count} facilities    {b.water} L safe",16);
                Text(x+310,y+40,345,b.warning>0?$"Raid in {b.warning:0} min":game.WatchRecent(b)&&b.watchCount>0?game.GuardWatchLabel(b):b.claimed?$"Noise {b.heat:0}   /   {(b==game.camp?game.locker:b.stores).Count(Item.Food)} food":"Unclaimed",16,b.warning>0||game.WatchRecent(b)&&b.watchCount>0?Red:Green);
                if(Button(x+664,y+14,159,b==game.Current?"Overview":"Select",b==game.Current,52,16))
                {game.selectedCamp=b.id;NewPlan();section=0;return;}
                if(Button(x+835,y+14,126,"Map",false,52,16))
                {Show(ScreenMode.Map);chartScale=8;pan=new Vector2(-b.X,b.Z)*chartScale;return;}
            }
            if(Button(x,659,476,"Supply courier routes",true,34,15)){section=6;response="";}
            if(Button(x+485,659,476,"Community aid",false,34,15)){section=7;response="";}
        }
        void CommunityAidPanel(float x)
        {
            Text(x,119,960,"MUTUAL AID NETWORK",25,Gold,43);
            Text(x,169,463,"One real courier per appeal; keep two servings per resident, plus one at home. Turning off stops new dispatches, not journeys.",16,Ivory,72);
            int line=0;
            foreach(var b in game.outposts)
            {
                float y=243+line++*80;
                Panel(new Rect(x,y,461,1),Tint(0x636854));
                Text(x,y+8,456,b.Name+"   /   "+Tr(game.CommunityTrustLabel(b)),18,Gold,28);
                Text(x,y+39,456,Tr("Trust")+"   "+b.communityTrust+" / 3   •   "+Tr("People")+" "+game.BedsUsed(b),15,Green,26);
            }
            if(line==0)Text(x,263,463,"Settle residents at another claimed property to establish a network.",17,Green,93);
            float a=x+488;var target=game.CommunityAidBase;
            Text(a,168,470,(target?.Name??Tr("Settlements"))+"   /   "+Tr(game.CommunityAidLabel),20,Gold,59);
            Text(a,230,470,game.CommunityAidInstruction,18,Ivory,128);
            if(game.CommunityAidActive)
            {
                Text(a,368,469,Tr(Pack.Labels[(int)game.CommunityAidItem])+"   "+game.CommunityAidRemaining+" / "+game.communityRequested+"   •   "+Tr("Hours remaining")+" "+game.CommunityAidHours,17,Green,54);
                Text(a,424,469,game.communityPledged?"A missed pledge strains trust if the shortage remains.":"Pledge only if you intend to deliver before the deadline.",16,Gold,62);
                if(Button(a,493,227,"Track",game.tracking==Expedition.CommunityAidTracking,49,16))game.TrackCommunityAid();
                if(!game.communityPledged&&Button(a+240,493,229,"Pledge relief",false,49,16))game.PledgeCommunityAid();
                if(Button(a,550,469,"Deliver relief",true,49,17))response=game.DeliverCommunityAid();
            }
            if(!game.communityAidEverFulfilled)Text(a,606,469,"First successful relief • 2 skill points",16,Green,32);
            else Text(a,606,469,"First relief reward earned • 2 skill points",16,Green,32);
            var origin=game.Current;
            Text(x,566,465,origin.Name+"   /   "+Tr("Automatic relief policy"),16,Gold,25);
            Text(x,592,465,game.AutoReliefStatus(origin),14,Green,40);
            if(Button(x,632,465,origin.autoRelief?Expedition.ReliefPolicyOn:Expedition.ReliefPolicyOff,origin.autoRelief,25,14))
                response=game.ToggleAutoRelief();
            if(Button(x,659,476,"Supply courier routes",false,34,15)){section=6;response="";}
            if(Button(a,659,469,"Settlements",false,34,15)){section=5;response="";}
        }
        void CourierPanel(float x)
        {
            var origin=game.Current;
            Text(x,120,942,"SUPPLY COURIERS   /   "+origin.Name,25,Gold,38);
            Text(x,170,460,"Select a healthy resident stationed outside the origin gate.",17,Green,54);
            var available=game.camp.people.FindAll(p=>p.joined&&p.hp>0&&p.homeId==origin.id&&!p.team);
            if(available.Count==0){Text(x,250,460,"No resident stationed here.",19,Gold);return;}
            if(!available.Exists(p=>p.id==courierMember))courierMember=available[0].id;
            for(int i=0;i<available.Count;i++)
            {
                var p=available[i];float y=232+i*40;
                if(Button(x,y,438,p.Name+"  •  "+(p.courier.Active?"Courier":p.job.ToString())+"  •  "+(int)p.hp+" HP",p.id==courierMember,36,16))courierMember=p.id;
            }
            var selected=game.camp.people[courierMember];
            x+=486;
            if(selected.courier.Active)
            {
                Text(x,188,466,game.CourierLabel(selected),22,Gold,72);
                Text(x,280,455,selected.activity??"On route",18,Green,71);
                Text(x,369,456,$"E {selected.x:0}   N {selected.z:0} • waypoint {selected.courier.index+1}/{selected.courier.route.Length/2}",16);
                if(Button(x,454,466,"Recall courier (keep remaining cargo)",true,56,16))response=game.RecallCourier(selected);
                return;
            }
            var destinations=new System.Collections.Generic.List<Settlement>();
            if(game.camp.claimed&&origin!=game.camp)destinations.Add(game.camp);
            foreach(var b in game.outposts)if(b!=origin)destinations.Add(b);
            if(destinations.Count==0){Text(x,230,450,"Claim another settlement to establish a supply route.",19,Gold,82);return;}
            if(!destinations.Exists(b=>b.id==courierReceiver))courierReceiver=destinations[0].id;
            Text(x,176,460,"DESTINATION",18,Gold);
            for(int i=0;i<destinations.Count;i++)
            {var b=destinations[i];if(Button(x,211+i*42,460,b.Name+"   •   "+Expedition.Distance(origin.X,origin.Z,b.X,b.Z).ToString("0")+" m",b.id==courierReceiver,38,16))courierReceiver=b.id;}
            Text(x,394,460,"CARGO FROM ORIGIN LOCKER",17,Gold);
            for(int i=0;i<Expedition.CourierItems.Length;i++)
                if(Button(x+i%3*154,424+i/3*45,148,Pack.Labels[(int)Expedition.CourierItems[i]],courierMaterial==i,41,15))courierMaterial=i;
            var item=Expedition.CourierItems[courierMaterial];
            if(Button(x,520,140,"One unit",courierAmount==1,43,15))courierAmount=1;
            if(Button(x+148,520,140,"Two units",courierAmount==2,43,15))courierAmount=2;
            Text(x+302,530,154,"In locker: "+game.Stores.Count(item),15,Green);
            if(Button(x,582,460,"Dispatch courier • actual road journey",true,56,16))response=game.DispatchCourier(selected,courierReceiver,item,courierAmount);
            Text(x,647,460,"A full receiving locker holds the courier at its gate.",15,Green,36);
        }
        void CampHud(float y)
        {
            if(context || game.searching!=null)return;
            Resident near=game.TalkNear();
            int cache=game.CacheNear();var lost=game.LostCargoNear();
            string title=lost!=null?"Recover cargo":near!=null?"Talk • "+near.Name:cache>=0?Expedition.caches[cache].label:game.AtSpout?"Standpipe":Mobile?"Camp":"Camp    /    N";
            if(Button(19,y,197,title,lost!=null || near!=null || cache>=0 || game.AtSpout,53)){Show(ScreenMode.Camp);if(lost!=null)section=0;}
            int n=0;
            foreach(var p in game.camp.people)
            {
                if(p.hp<=0)continue;
                if(p.level==game.level && !p.ride.Seated && game.Range(p.x,p.z)<7 && game.VisibleAt(p.x,p.z))
                {
                    var pt=ScreenPoint(view.WorldToScreenPoint(Footing(p.x,p.z)+Vector3.up*2.03f));
                    if(pt.y>180 && pt.y<510)Text(pt.x-67,pt.y,134,p.Name,16,Gold,28,TextAnchor.MiddleCenter);
                }
                if(!p.team && !p.escort)continue;
                float a=w/2-184+n++*187;
                Panel(new Rect(a,713,182,72),ink);
                if(faces[p.id])GUI.DrawTexture(new Rect(a+4,717,46,63),faces[p.id]);
                Text(a+53,716,126,p.Name+"   "+(int)p.hp+" HP",15,p.hp<35?Red:Green);
                Text(a+53,738,125,(p.ride.Active?game.RideLabel(p):p.EscortScouting?"Scout hold":p.escort?"Escort":p.order.ToString())+"  "+(int)game.Range(p.x,p.z)+" m"+(p.pistol?"  "+p.ammo+"/"+p.spare:""),14,Green,21);
                string need=game.FieldNeedLabel(p);
                if(need.Length>0)Text(a+53,759,125,Tr(need),13,need=="Resting under cover"?Green:Gold,21);
            }
            var alert=game.camp;
            foreach(var b in game.outposts)if(b.warning>0 && (alert.warning==0 || b.warning<alert.warning))alert=b;
            if(alert.warning>0)Text(w/2-216,242,432,"RAID    /    "+alert.Name+"   "+Mathf.CeilToInt(alert.warning)+" min",18,Red,34,TextAnchor.MiddleCenter);
            else
            {
                Settlement raid=game.PhysicalRaidActive(game.camp)?game.camp:null;
                foreach(var b in game.outposts)if(game.PhysicalRaidActive(b))raid=b;
                if(raid!=null)Text(w/2-245,241,490,"RAID AT GATE / "+raid.Name,18,Red,34,TextAnchor.MiddleCenter);
                Settlement watch=game.WatchRecent(game.camp)&&game.camp.watchCount>=2?game.camp:null;
                foreach(var b in game.outposts)if(game.WatchRecent(b)&&b.watchCount>=2&&(watch==null||b.watchCount>watch.watchCount))watch=b;
                if(watch!=null&&raid==null)Text(w/2-245,241,490,"WATCH / "+watch.Name+" • "+game.GuardWatchLabel(watch),16,Gold,34,TextAnchor.MiddleCenter);
            }
        }
        void CampPanel()
        {
            var c=game.Current;float x=w/2-514;
            if(game.health<=0)return;
            bool build=section==1 && game.AtCamp && c.claimed;
            for(int i=0;i<6;i++)if(Button(x+151*i,28,145,campPages[i],i==section,55,18))
            {section=i;response="";return;}
            if(Button(x+905,28,123,"Close",false,55)){Show(ScreenMode.Play);return;}
            if(!build)Panel(new Rect(x,96,1028,601),ink);
            else Panel(new Rect(x+510,96,518,601),ink);
            Panel(new Rect(x,709,1028,59),ink);
            if(section==7)CommunityAidPanel(x+28);
            else if(section==6)CourierPanel(x+28);
            else if(section==5)Settlements(x+28);
            else if(section==0)Overview(x+28);
            else if(section==3 || section==4)Roster(x+28);
            else if(!c.claimed || !game.AtCamp)Text(x+44,275,922,c.claimed?"Return to "+c.Name+" to manage facilities":"Inspect and claim the house first",27,Gold);
            else if(section==1)Blueprint(x);
            else Pantry(x+28);
            Text(x+20,721,984,response.Length>0?response:TimeStamp(game)+"     /     "+(game.Raining?"Rain":"Dry")+"     /     "+game.Stock(Item.Wood)+" planks     "+game.Stock(Item.Parts)+" scrap     "+game.camp.seeds+" seeds     "+game.camp.jug+" / 4 L in jug",17,Gold);
        }
        void Overview(float x)
        {
            var c=game.Current;
            Text(x,126,655,c.Name.ToUpper()+"   /   "+(c.claimed?"SAFEHOUSE":"VACANT HOUSE"),27,Gold,44);
            Text(x+688,130,280,TimeStamp(game),20,Green);
            Panel(new Rect(x,191,969,1),Tint(0x636854));
            Text(x,212,444,"PEOPLE     "+game.BedsUsed(c)+" / "+c.Capacity+" beds",20);
            int meals=game.Stores.Count(Item.Food)+game.Stores.Count(Item.Ration),water=c.water+game.Stores.Count(Item.Water);
            Text(x,263,444,$"Locker    {meals} food    /    {water} L safe water",19,meals<game.BedsUsed(c) || water<game.BedsUsed(c)?Red:Green);
            Text(x,305,444,$"Daily needs    ~{game.BedsUsed(c)*1.8f:0.#} food    /    ~{game.BedsUsed(c)*2} L",17);
            Text(x,345,444,$"Today    +{c.foodToday} food    /    +{c.waterToday} L treated",17);
            if(c!=game.camp)Text(x,389,454,$"Door    {(c.house.Find(Fixture.Door).state.open?"Open":"Closed")}   •   {c.Levels(Facility.Fence)} defense",17);
            else Text(x,389,454,$"Door    {(game.Open?"Open":"Closed")}   •   {game.boards} boards   •   {c.Levels(Facility.Fence)} defense",17);
            Text(x,431,452,c.warning>0?$"Raid in {c.warning:0} minutes":$"Noise risk    {c.heat:0}    /    {c.sites.FindAll(s=>s.work>0).Count} builds active",17,c.warning>0?Red:Gold);
            if(c.claimed)Text(x,462,452,game.GuardWatchLabel(c),15,game.WatchRecent(c)&&c.watchCount>0?Red:Green,29);
            if(!c.claimed){
                if(Button(x,507,441,c.inspected?"Claim safehouse":"Inspect property",true,58))response=game.Claim();
                Text(x,581,435,c.inspected?"West yard • two beds • one entrance. Close the door and clear threats to claim.":"Enter the starting house to inspect it.",17,Ivory,79);
            }else{
                if(game.Depot && Button(x,500,game.AtBed?137:209,"Locker",true,56)){Show(ScreenMode.Pack);storage=true;}
                if(game.AtBed && Button(x+147,500,137,"Sleep",false,56)){game.Sleep();response=game.notice;}
                if(game.AtBed && Button(x+294,500,137,"Nap • 1 hr",false,56,16))response=game.TakeNap();
                if(Button(x,578,431,"Open county map")){Show(ScreenMode.Map);pan=new Vector2(-c.X,c.Z)*chartScale;}
            }
            x+=497;
            if(game.LastShiftShowWardSupplyOverview)
            {
                var need=game.LastShiftPreparation;
                Text(x,211,463,"MERCY WARD SUPPLIES",19,Gold);
                Text(x,246,454,"Remaining after pack and Mercy locker stock",16,Green,30);
                string build=Tr("Missing build")+": "+Tr("Plank")+" "+need.plank+" • "+Tr("Scrap")+" "+need.scrap+" • "+Tr("Fuel")+" "+need.fuel;
                string batch=Tr("Missing batch")+": "+Tr("Cloth")+" "+need.cloth+" • "+Tr("Herbs")+" "+need.herbs+" • "+Tr("Water")+" "+need.water+" L";
                Text(x,281,454,build,16,need.plank+need.scrap+need.fuel>0?Gold:Green,30,localize:false);
                Text(x,315,454,batch,16,need.cloth+need.herbs+need.water>0?Gold:Green,30,localize:false);
                int missing=game.LastShiftMissingSupplyWeight,free=game.LastShiftFreePackWeight;
                Text(x,352,454,Tr("Missing weight")+" "+missing+" kg   /   "+Tr("Free pack weight")+" "+free+" kg",16,missing>free?Gold:Green,43,localize:false);
                Text(x,397,454,missing>free?"Stage several loads in the Mercy locker.":"Weight alone does not guarantee free pack slots.",16,Ivory,48);
            }
            else {
            Text(x,211,463,"FIELD SUPPLIES",19,Gold);
            if(c!=game.camp)Text(x,257,454,"Bring supplies in your pack. Store them indoors or build a chest for yard access. Collect rain or dig a well for water.",18,Ivory,97);
            else Text(x,257,454,"Leave by the east door. Follow the south wall to the pump and timber box. Walk west around the house to reach the yard.",18,Ivory,97);
            if(c==game.camp)Text(x,371,448,"Mill • timber north     /     Greenhouse • seeds south\nFire station • parts southeast     /     Relay • west",16,Green,68);
            }
            int index=game.CacheNear();
            var lost=game.LostCargoNear();
            if(lost!=null && Button(x,459,465,"Recover "+lost.Name+"'s cargo",true,54))response=game.RecoverCrewCargo();
            if(lost==null && index>=0 && Button(x,459,465,"Salvage   /   "+Expedition.caches[index].label,true,54))response=game.Salvage();
            if(game.AtSpout && Button(x,527,465,"Fill jug    /    untreated water",true,54))response=game.DrawWater();
            if(Button(x,604,465,"Find survivors"))section=3;
        }
        void Blueprint(float x)
        {
            var c=game.Current;var placed=c.At(bay);var s=placed??Proposed;
            Panel(new Rect(x,96,496,55),ink);
            Text(x+17,107,462,c.Name+"   /   "+s.Plan.name,19,Gold);
            Panel(new Rect(x,624,496,73),ink);
            Text(x+18,644,462,$"E {s.X:0.0}    N {s.Z:0.0}      /      {s.turn*90}°     •     North up",17);
            if(placed==null && planning)
            {
                var ev=Event.current;
                if(ev.button==0 && (ev.type==EventType.MouseDown || ev.type==EventType.MouseDrag || ev.type==EventType.MouseUp) &&
                   new Rect(x,151,496,473).Contains(ev.mousePosition))
                {
                    var pt=ev.mousePosition;
                    var ray=view.ScreenPointToRay(new Vector3(inset+pt.x*scale,Screen.height-topInset-pt.y*scale,0));
                    if(new Plane(Vector3.up,.095f).Raycast(ray,out float t))
                    {
                        var hit=ray.GetPoint(t);MovePlan(hit.x,hit.z,ev.type==EventType.MouseUp);
                    }
                    ev.Use();
                }
            }
            x+=529;
            Text(x,120,478,$"FACILITIES     /     {c.sites.Count} of 18",19,Gold);
            if(c.sites.Count<18 && Button(x,171,218,"New building",placed==null,53)){NewPlan();return;}
            if(c.sites.Count>0){
                int index=c.sites.IndexOf(placed);
                if(Button(x+228,171,117,"‹  Prev",false,53)){bay=c.sites[(index<0?c.sites.Count-1:(index+c.sites.Count-1)%c.sites.Count)].bay;response="";return;}
                if(Button(x+355,171,119,"Next  ›",false,53)){bay=c.sites[(index+1)%c.sites.Count].bay;response="";return;}
            }
            Text(x,244,463,placed==null?"Click or drag on the land. Release to recenter. Use arrow keys to move and R to rotate.":"Site "+(s.bay+1)+"    /    "+s.Plan.name,18,Ivory,74);
            Text(x,329,471,placed==null?"Stay within 12 m on each axis of the property center.":"Use Prev and Next to inspect your facilities.",16,Green,52);
            Panel(new Rect(x,390,474,1),Tint(0x636854));
            if(placed==null)
            {
                if(Button(x,409,60,"‹"))blueprint=(blueprint+PlanCost.All.Length-1)%PlanCost.All.Length;
                Text(x+65,414,339,s.Plan.name,21,Gold,35,TextAnchor.MiddleCenter);
                if(Button(x+414,409,60,"›"))blueprint=(blueprint+1)%PlanCost.All.Length;
                Text(x,468,476,s.Plan.use,16,Green);
                Text(x,506,476,$"{s.Plan.wood} planks    {s.Plan.scrap} scrap    /    {s.Plan.time} min",18);
                string check=game.CheckSite(s);
                if(planning)
                {
                    var b=s.Bounds;
                    var top=ScreenPoint(view.WorldToScreenPoint(new Vector3(b.x-b.w/2,.03f,b.z+b.d/2)));
                    var end=ScreenPoint(view.WorldToScreenPoint(new Vector3(b.x+b.w/2,.03f,b.z-b.d/2)));
                    Color hue=Tint(check==""?Green:Red);
                    Panel(new Rect(top.x,top.y,end.x-top.x,3),hue);
                    Panel(new Rect(top.x,end.y,end.x-top.x,3),hue);
                    Panel(new Rect(top.x,top.y,3,end.y-top.y),hue);
                    Panel(new Rect(end.x,top.y,3,end.y-top.y+3),hue);
                }
                Text(x,550,471,check==""?"Clear to build":check,16,check==""?Green:Red);
                if(Button(x,608,158,"Rotate "+turn*90+"°",false,57))turn=(turn+1)%4;
                if(Button(x+166,608,308,"Start construction",check=="",57))response=game.PlaceSite(s);
                return;
            }
            int workers=0;
            foreach(var v in game.camp.people)if(v.homeId==c.id && v.joined && !v.team && v.hp>0 && (v.bay==bay || v.target==s))workers++;
            Text(x+321,409,156,"Assigned   "+workers,16,Green);
            Text(x,409,311,$"Level {s.rank}    /    {s.hp:0} of {s.MaxHealth:0} HP",20,Gold);
            Text(x,452,466,s.Plan.use,16);
            if(s.kind==Facility.Fence&&s.weatherDamage>0)Text(x,479,466,Tr("Rain wear")+" "+s.weatherDamage.ToString("0.0")+" HP",13,Gold,21,localize:false);
            if(s.work>0){
                Text(x,496,466,$"{s.work:0} work min left   /   Cancel recovers up to half the wood",16,Green);
                if(Button(x,566,269,"Work 15 min",true,56))response=game.Construct(s,"Work");
                if(Button(x+283,566,191,"Cancel build",false,56))response=game.Construct(s,"Cancel");
            }else{
                if(s.hp<s.MaxHealth && Button(x,503,221,"Repair • 1 scrap"))response=game.Construct(s,"Repair");
                if(s.rank<3 && Button(x+230,503,245,$"Upgrade • {s.rank} wood + 1 scrap"))response=game.Construct(s,"Upgrade");
                if(s.kind==Facility.Fence)
                {
                    if(s.braced)Text(x,560,475,"Cross-bracing installed • +40 structural HP",16,Green,32);
                    else
                    {
                        string block=game.CheckBrace(s);
                        Text(x,555,475,block==""?"Cross-bracing • +40 structural HP":block,16,block==""?Green:Gold,31);
                        if(Button(x,596,475,"Brace • 2 planks + 1 scrap • 20 min",block=="",48,16))response=game.Construct(s,Expedition.BraceAction);
                    }
                    string reclaim=game.CheckReclaim(s);
                    if(Button(x,650,275,game.ReclaimPlanks(s)>0?"Reclaim • 1 plank • 10 min":"Clear wreck • 10 min",reclaim=="",38,14))response=game.Construct(s,Expedition.ReclaimAction);
                    if(Button(x+284,650,191,"Manage production",true,38,14))section=2;
                }
                else
                {
                    if(Button(x,586,475,"Manage production",true,54))section=2;
                    if(s.kind==Facility.Garden&&Button(x,650,475,game.ReclaimPlanks(s)>0?"Reclaim • 1 plank • 10 min":"Clear wreck • 10 min",game.CheckReclaim(s)=="",38,16))response=game.Construct(s,Expedition.ReclaimAction);
                }
            }
        }
        void Pantry(float x)
        {
            var c=game.Current;
            Text(x,128,471,"WATER    /    "+c.raw+" L raw    "+c.water+" L safe",21,Gold);
            Text(x,176,462,$"{c.Tank} L per tank   •   {2*c.Levels(Facility.Collector)} L/h in rain   •   Jug {game.camp.jug}/4",16,Green);
            string[] labels={"Pour jug","Drink clean","Pack 1 L","Store bottle","Draw well","Fuel generator","Drink unsafe • −12 HP"};
            string[] actions={"Pour","Drink","Bottle","Deposit","Well","Fuel","Risk"};
            for(int i=0;i<labels.Length;i++)if(Button(x+i%2*226,228+59*(i/2),217,labels[i]))response=game.WaterAction(actions[i]);
            Text(x,478,458,$"Generator    {c.diesel:0} min    /    {c.Levels(Facility.Pump)*4} L/h rated",16);
            Text(x,526,442,"Collect raw water, then boil or filter it. Crops use raw water first.",17,Green,61);
            if(game.WaterGridVisible)
            {
                string blocker=game.WaterGridBlocker;
                if(blocker.Length==0 && c.id!=Expedition.PumpGridSource && game.WaterGridConnected(c) && c.Levels(Facility.Collector)==0)blocker="Repair the receiving tank";
                if(blocker.Length==0 && game.WaterGridConnected(c) && c.raw>=c.Tank)blocker="Tank full • other linked tanks may receive supply";
                Text(x,583,463,"MUNICIPAL WATER • "+(game.WaterGridConnected(c)?"Connected":"Unlinked"),17,Gold);
                Text(x,608,460,blocker.Length==0?$"Online • {game.WaterGridRate} L/h shared • {game.waterGridDelivered} L today":blocker,15,blocker.Length==0?Green:Red,35);
                if(c.id!=Expedition.PumpGridSource && !game.WaterGridConnected(c))
                    if(Button(x,650,457,"Install link • 2 scrap + 1 plank",true,42,16))response=game.WaterGridConnect();
                if(game.WaterGridConnected(c))Text(x,654,461,"Raw water fills connected tanks. Keep the source staffed and fueled.",15,Green,40);
            }
            x+=492;
            if(c.sites.Count==0){Text(x,230,438,"Build a garden, rain barrel or stove first.",18,Gold,70);return;}
            var s=c.At(bay)??c.sites[0];int index=c.sites.IndexOf(s);
            if(Button(x,130,58,"‹"))bay=c.sites[(index+c.sites.Count-1)%c.sites.Count].bay;
            Text(x+63,135,348,s.Plan.name+"   /   "+(s.bay+1),21,Gold,38,TextAnchor.MiddleCenter);
            if(Button(x+417,130,58,"›"))bay=c.sites[(index+1)%c.sites.Count].bay;
            Text(x,209,474,s.Ready?s.Plan.use:s.work>0?"Finish construction in Build":"Repair in Build",17);
            if(!s.Ready)return;
            if(s.kind==Facility.Garden){
                int crop=s.crop<0?seedIndex:s.crop;var def=Seed.All[crop];
                Text(x,261,461,Tr(def.name)+"    /    "+Tr(stages[s.Stage]),22,Green,localize:false);
                Meter(x,311,"Water",s.wet/100,0x98c8d9);Meter(x,349,"Soil",s.soil/100,Gold);Meter(x,387,"Growth",s.growth,Green);
                float rate=CountySeasons.GardenGrowthRate(game.CalendarDay(game.day),crop);
                Text(x,422,466,Tr(game.CalendarSeason)+" • "+Tr(CountySeasons.GardenCropProfile(crop))+"   "+Tr("Growth rate")+" "+(rate*100).ToString("0")+"%",16,rate<.70f?Gold:Green,32,localize:false);
                Text(x,450,466,Tr("Watered estimate")+" "+game.GardenForecastHours(s,crop).ToString("0.#")+" "+Tr("hours")+"   /   "+Tr("Soil")+" "+def.soil+"+   /   "+Tr("Yield")+" "+s.ProjectedYield(crop)+"   /   "+game.camp.seeds+" "+Tr("seeds"),15,Gold,32,localize:false);
                if(s.crop<0 && Button(x,496,224,"Change seed"))seedIndex=(seedIndex+1)%Seed.All.Length;
                if(s.crop<0 && Button(x+236,496,230,"Plant",true))response=game.Tend(s,seedIndex,"Plant");
                if(s.Stage==5 && Button(x,496,466,"Harvest",true))response=game.Tend(s,0,"Harvest");
                if(s.Stage==5&&s.crop!=3)Text(x,545,466,
                    s.HarvestLoss>0?Tr("Overripe • harvest yield reduced"):Tr("Best harvest within 48 hours")+" • "+Mathf.Max(0,(Installation.HarvestGrace-s.ripeMinutes)/60).ToString("0.#")+" "+Tr("hours"),
                    13,s.HarvestLoss>0?Gold:Green,17,localize:false);
                if(Button(x,564,224,"Water • 1 L"))response=game.Tend(s,0,"Water");
                if(Button(x+236,564,230,"Fertilize • 1 herb"))response=game.Tend(s,0,"Feed");
                if(Button(x,623,224,"Compost • 2 stale apples",game.CheckAppleCompost(s)=="",48,15))response=game.Tend(s,0,Expedition.CompostAppleAction);
                if(Button(x+236,623,230,"Mulch • 2 herbs",game.CheckGardenMulch(s)=="",48,15))response=game.Tend(s,0,Expedition.GardenMulchAction);
                if(s.Mulched)Text(x,680,466,Tr("Mulch • moisture protected")+" • "+(s.mulchMinutes/60).ToString("0.#")+" "+Tr("hours"),14,Green,24,localize:false);

            }else if(s.kind==Facility.Hearth || s.kind==Facility.Filter){
                if(s.processing>0)Text(x,291,465,s.processing<.02f?"Free output space":$"Processing    {s.processing:0.#} minutes left",19,Gold);
                else{
                    if(Button(x,296,468,s.kind==Facility.Hearth?"Boil 2 L • 1 plank":"Filter 2 L • 8 condition",true))response=game.Process(s);
                    if(s.kind==Facility.Hearth && Button(x,361,468,"Cook • food + plank + 1 L"))response=game.Process(s,true);
                }
                if(s.kind==Facility.Hearth && s.processing<=0)
                {
                    if(game.Stores.Count(Item.Venison)>0)
                    {
                        if(Button(x,495,228,Tr("Cook fish"),game.Stores.FreshFishCount(game.MealNow+15f/s.rank)>0,48,16))response=Message(game.ProcessFish(s));
                        if(Button(x+240,495,228,Tr("Cook venison"),game.Stores.FreshVenisonCount(game.MealNow+20f/s.rank)>0,48,16))response=Message(game.ProcessVenison(s));
                        Text(x,550,468,"Each uses a plank and 1 L clean water",15,Green);
                    }
                    else if(Button(x,495,468,Tr("Cook fish • plank + 1 L")))response=Message(game.ProcessFish(s));
                }
                if(s.kind==Facility.Hearth && (game.wetness>=15 || game.chill>=35))
                    if(Button(x,430,468,Tr(s.processing>.02f?"Dry clothes • hot stove":"Dry clothes • 1 plank"),true))response=Message(game.DryAtHearth(s));
            }
            if(s.kind==Facility.Infirmary)
            {
                Text(x,263,468,Tr("Wound condition")+"   /   "+Tr(game.WoundState)+$"   ({game.woundLoad:0}%)",19,game.woundLoad>=55?Red:Gold);
                Text(x,315,460,Tr("Treat your survivor with a bandage and clean water. Residents can continue their normal infirmary duties."),17,Green,78);
                if(Button(x,430,468,Tr("Treat wound • bandage + 1 L"),true))response=Message(game.InfirmaryCare(s));
                if(c.id==Parcel.Mercy)
                {
                    string blocker=game.MercyClinicAwaitingDelivery?game.MercyClinicDeliveryBlocker:game.MercyClinicBlocker;
                    string status=game.mercyClinicPending?game.MercyClinicAwaitingDelivery?"Medical batch ready for delivery":$"Batch {game.mercyClinicWork:0}/60 powered min"+(blocker.Length>0?" • paused":""):blocker.Length>0?blocker:"Ready • "+game.mercyClinicBatches+(game.mercyClinicBatches==1?" batch completed":" batches completed");
                    Text(x,490,468,"MERCY MEDICAL WORKBENCH",17,Gold,24);
                    Text(x,515,467,status,15,blocker.Length>0?Red:Green,37);
                    if(!game.mercyClinicInstalled)
                    {if(Button(x,558,468,"Install • 2 scrap + 1 plank",true,52,16))response=game.InstallMercyClinic(s);}
                    else if(s==game.MercyClinicStation&&!game.mercyClinicPending)
                    {if(Button(x,558,468,"Craft • 2 cloth + herb + 1 L",true,52,16))response=game.QueueMercyClinic(s);}
                    else if(game.mercyClinicPending&&blocker.Length>0)Text(x,557,466,blocker,15,Red,44);
                }
            }
            if(Button(x,630,468,"Inspect facility")){bay=s.bay;section=1;}
        }
        void SelectMember(int i)
        {
            member=i;var p=game.camp.people[i];trade=(int)p.job;area=p.bay;seedIndex=p.seed;
            escortDestinationPreview=p.escort?p.homeId:-1;
        }
        void Roster(float x)
        {
            var c=game.Current;
            for(int i=0;i<game.camp.people.Count;i++)
            {
                var v=game.camp.people[i];float y=113+i*36;
                if(Button(x,y,252,v.seen?v.Name+"   /   "+(v.hp<=0?"Lost":v.team?"Team":v.courier.Active?"Courier":v.joined?v.job.ToString():v.escort?"Escort":"Talk"):new[]{"Hazel cottage","Corner shop","Mercy hospital","West relay","Willow Academy","Blackridge Prison","Galleria Mall","Police station","Fire station","Foxglove distress"}[i],member==i,34,16))
                {SelectMember(i);response="";return;}
            }
            Text(x,497,245,"COMPANIONS",16,Gold);
            if(Button(x,532,249,"Limit    /    "+game.camp.teamLimit)){
                if(game.camp.teamLimit==2 && game.camp.people.FindAll(v=>v.team).Count>1)response="Recall one companion first";
                else game.camp.teamLimit=3-game.camp.teamLimit;}
            Text(x,594,242,"Select a survivor. Active companions leave their jobs until they return.",16,Green,88);
            var p=game.camp.people[member];x+=283;
            if(!p.seen)
            {
                Text(x,155,660,"SEARCH AREA",23,Gold);
                Text(x,236,637,new[]{"Hazel cottage • E 29 N 42. Check the west bedroom. Bring water.","Corner shop • E 16 N 14. Someone is hiding near the shelves.","Mercy hospital • E 46 N 42. Bring a bandage to the west ward.","West relay • E −16 N 0. Clear the building before extraction.","Willow Academy • E −27 N −59. Bring water to Class 2B upstairs.","Blackridge Prison • E 30.5 N −72. Bring a bandage to Cell A.","Galleria Mall • E 31 N 3. Bring food to Outfitters.","Police station • E −14 N −78. Bring a bandage to holding upstairs.","Fire station • E 16 N −14. Bring water to the training tower.","Foxglove campsite • E −143 N 85. An injured hiker is sheltering in the hut. Bring a bandage or first-aid kit."}[member],21,Ivory,102);
                if(member==HikerRescue.Index && game.HikerUrgent)Text(x,354,637,game.HikerTimeLabel,19,Red);
                if(c.Levels(Facility.Beacon)>0)Text(x,408,635,$"Radio fix    E {p.x:0}   N {p.z:0}",19,Green);
                return;
            }
            if(faces[member])GUI.DrawTexture(new Rect(x,124,101,139),faces[member]);
            Text(x+122,128,545,p.Name+"    /    "+Resident.Traits[p.id]+"    /    "+Resident.Trades[p.id],22,Gold);
            Text(x+122,171,556,$"HP {p.hp:0}    Hunger {p.hunger:0}    Thirst {p.thirst:0}    Fatigue {p.fatigue:0}    Morale {p.morale:0}",16,Ivory,22);
            Text(x+122,194,552,Tr("Personal bond")+" "+p.RelationshipLevel+"/5   •   "+Tr(p.RelationshipLabel)+(p.RelationshipLevel>=2?"   •   "+Tr("Rest comfort"):""),14,Gold,20,localize:false);
            Text(x+122,213,543,$"E {p.x:0}   N {p.z:0}   •   "+(p.team?p.order.ToString():p.activity??p.job.ToString()),17,Green,25);
            if(p.hp<=0){Text(x,333,620,"Lost in Greywood",21,Red);if(p.salvageLoad>0||p.courier.HasCargo)Text(x,389,620,"Recover cargo at this location • "+game.CrewCargo(p),17,Gold);return;}
            if(p.woundSeverity>0||p.bleedRate>0||p.woundDressing>0)Text(x+122,239,552,p.TraumaLabel+$"  •  wound {p.woundSeverity:0}%"+(p.bleedRate>0?"  •  needs bandage":""),15,p.bleedRate>0?Red:Gold,24);
            else if(p.salvageLoad>0||p.courier.HasCargo)Text(x+122,243,552,"Cargo: "+game.CrewCargo(p),15,Gold,25);
            else if(p.RelationshipLevel>0)Text(x+122,239,552,p.RelationshipEvidenceText,13,Gold,26);
            if(!p.joined){
                Text(x,286,646,p.EscortScouting?(game.HeldMercyWardBedAvailable(p)?"Local ward bed available. Choose Mercy below before scouting outside.":game.MercyRearHoldScoutAdvice(p)?Expedition.MercyRearScoutAdvice:game.MercyLocalRearShelter(p)?"Mercy bed reserved. Resume together toward the rear treatment bay when safe. Emily can still be injured.":"Emily will wait here; her bed is reserved"):p.escort?(game.MercyLocalAdmissions(p)?(game.MercyRearIntakeReady(p)?"Rear ward check-in available • stay inside":game.MercyRearIntakeApproach(p)?"Move together to the rear treatment bay; stay inside.":"Escort to Mercy admissions • stay inside"):"Escort to "+game.Base(p.homeId).Name+" • stay close through doors and stairs"):p.talked?Resident.Stories[p.id]:"Approach and ask what happened.",19,Ivory,83);
                if(p.id==HikerRescue.Index && game.HikerUrgent)Text(x,376,645,game.HikerTimeLabel,17,Red);
                if(p.aided&&(p.hp<100||p.bleedRate>0||p.woundSeverity>0))
                {
                    if(Button(x,405,318,"Bandage survivor"))response=game.Supply(p,Item.Bandage);
                    if(Button(x+335,405,326,"Medical kit"))response=game.Supply(p,Item.Kit);
                }
                else
                {
                    if(Button(x,405,318,"Talk",!p.talked))response=game.Recruit(p,"Talk");
                    if(!p.aided && Button(x+335,405,326,p.id==3?"Area clear":p.id==HikerRescue.Index?"Offer bandage or kit":"Offer "+Pack.Labels[(int)Resident.Gifts[p.id]],p.talked))response=game.Recruit(p,"Help");
                }
                var destination=game.Base(escortDestinationPreview)??c;
                if(!p.escort && Button(x,477,318,"Follow me",p.aided&&game.EscortVacancies(p,destination)>0))
                    response=game.RecruitTo(p,destination.id);
                if(p.escort && Button(x,477,318,p.id==2&&game.LastShiftActive?"Cancel escort":"Wait here"))
                {escortDestinationPreview=p.homeId;response=game.Recruit(p,"Wait");}
                if(Button(x+335,477,326,"Leave"))Show(ScreenMode.Play);
                if(!p.aided||p.escort)
                {
                    var home=p.escort?game.Base(p.homeId):destination;
                    if(p.escort&&p.id==2&&game.LastShiftActive)
                    {
                        if(p.EscortScouting)
                        {
                            if(Button(x,540,318,"Resume escort",false,42,16))response=game.RecruitTo(p,p.homeId);
                            var reserved=game.Base(p.homeId);
                            int shelterCount=game.outposts.Count+1;
                            if(shelterCount>1)
                            {
                                var preview=game.Base(escortDestinationPreview)??reserved??game.camp;
                                int shelterIndex=preview==game.camp?0:game.outposts.IndexOf(preview)+1;
                                int free=game.EscortVacancies(p,preview);
                                // Button's primary flag is styling, not a disabled state.
                                // A full candidate is not actionable; keep the current bed reserved.
                                string blocked=game.HeldMercyDestinationBlocker(p,preview.id);
                                if(preview.id==p.homeId&&game.MercyHeldReviewAvailable(p))
                                {
                                    if(Button(x+335,540,326,"Recheck rear intake",game.MercyHeldReviewBlocker(p).Length==0,42,15))
                                        response=game.Recruit(p,"Recheck rear intake");
                                }
                                else if(blocked.Length>0)
                                    Text(x+335,540,326,blocked,15,preview.id==p.homeId&&blocked=="Reserved shelter unchanged"?Green:Red,42,TextAnchor.MiddleCenter);
                                else if(Button(x+335,540,326,"Reserve selected shelter",true,42,15))
                                    response=game.ChangeHeldMercyDestination(p,preview.id);
                                if(Button(x,588,110,"<",false,34,17))
                                {
                                    int i=(shelterIndex+shelterCount-1)%shelterCount;
                                    escortDestinationPreview=i==0?game.camp.id:game.outposts[i-1].id;
                                }
                                // EscortVacancies deliberately includes her own reservation:
                                // that is availability to Emily, not a free bed for others.
                                bool ownReservation=preview.id==p.homeId;
                                string bedStatus=ownReservation?Tr("Emily's bed reserved"):Tr("Spare beds")+": "+free;
                                Text(x+120,588,408,Tr(preview.Name)+" • "+bedStatus,15,ownReservation||free>0?Green:Red,34,TextAnchor.MiddleCenter,localize:false);
                                if(Button(x+538,588,110,">",false,34,17))
                                {
                                    int i=(shelterIndex+1)%shelterCount;
                                    escortDestinationPreview=i==0?game.camp.id:game.outposts[i-1].id;
                                }
                                Text(x,626,648,Tr("Reserved shelter")+": "+Tr(game.Base(p.homeId)?.Name??"Unavailable"),15,Green,22,localize:false);
                                Text(x,651,648,preview.id==p.homeId&&game.MercyHeldReviewAvailable(p)?
                                    "Recheck keeps Emily waiting if unsafe.": "Changing shelter does not make the route safe.",14,Gold,33);
                            }
                            else Text(x,589,648,game.MercyLocalAdmissions(p)?"Return when admissions is clear. Emily can still be injured.":"Return when the exit is clear. Emily can still be injured.",16,Gold,58);
                        }
                        else
                        {
                            if(Button(x,540,318,"Scout ahead",game.CanScoutMercyEscort(p),42,16))response=game.Recruit(p,"Scout ahead");
                            if(game.MercyLocalAdmissions(p)&&Button(x+335,540,326,"Rear ward check-in",game.MercyRearIntakeReady(p),42,16))
                                response=game.Recruit(p,"Rear ward check-in");
                            Text(x,589,648,game.MercyIntakeAdvice(p),16,Gold,58);
                        }
                    }
                    else Text(x,561,648,"Escort to "+home.Name+" entrance. A spare bed is required.",17,Green,63);
                    return;
                }
                int count=game.outposts.Count+1;
                int at=destination==game.camp?0:game.outposts.IndexOf(destination)+1;
                int vacancies=game.EscortVacancies(p,destination);
                Text(x,540,648,Tr("Choose evacuation shelter"),16,Gold,23,localize:false);
                if(count>1&&Button(x,569,110,"<",false,40,18))
                {int i=(at+count-1)%count;escortDestinationPreview=i==0?game.camp.id:game.outposts[i-1].id;}
                Text(x+120,569,408,Tr(destination.Name)+" • "+Tr("Spare beds")+": "+vacancies,16,vacancies>0?Green:Red,40,TextAnchor.MiddleCenter,localize:false);
                if(count>1&&Button(x+538,569,110,">",false,40,18))
                {int i=(at+1)%count;escortDestinationPreview=i==0?game.camp.id:game.outposts[i-1].id;}
                if(vacancies==0)Text(x,614,648,"Claim the house or add a bunk",15,Red,29);
                return;
            }
            Text(x,272,660,(p.pistol?"Pistol   "+p.ammo+" / "+p.spare:"Bat")+"     •     "+(100-p.wear)+"%    /    "+(game.Base(p.homeId).Name+"   /   "+(p.team?"On expedition":p.job.ToString())),17);
            if(section==4 || p.team)
            {
                if(!p.team)
                {
                    if(Button(x,332,652,"Leave "+p.job+" and join expedition",true,55))response=game.Command(p,Order.Follow);
                }
                else for(int j=0;j<8;j++)if(Button(x+j%4*166,327+j/4*61,158,j==3?"Move ahead":((Order)j).ToString(),p.order==(Order)j,53))response=game.Command(p,(Order)j);
                if(p.team && p.homeId!=c.id && game.AtCamp){if(Button(x,459,652,"Settle at "+c.Name,true))response=game.Relocate(p);}
                else Text(x,469,652,"Supply from the pack or camp stores. Each action uses one item.",16,Green);
                Item[] goods={Item.Food,Item.Water,Item.Bandage,Item.Parts,Item.Ammo};
                for(int j=0;j<5;j++)if(Button(x+j%3*220,524+j/3*62,212,new[]{"Feed","Water","Bandage","Repair • scrap","Give round"}[j]))response=game.Supply(p,goods[j]);
                if((p.pistol || p.ammo+p.spare>0) && Button(x+440,586,211,p.pistol?"Draw bat":"Draw pistol"))p.pistol=!p.pistol;
                if(Button(x,646,212,"Apply salve",false,43))response=game.Supply(p,Item.Antiseptic);
                if(Button(x+220,646,212,"Medical kit",false,43))response=game.Supply(p,Item.Kit);
                if(Button(x+440,646,211,game.moodChatDay==game.day?"Chatted today":"Chat for comfort (10m)",game.moodChatDay!=game.day&&game.playerBoredom>=10&&game.MoodChatAvailable(p),43,14))
                    response=game.ChatForComfort(p);
                return;
            }
            var selectedDuty=(Duty)trade;int targetPractice=p.PracticeTarget(selectedDuty);
            string practice=selectedDuty==Duty.Rest?Tr("Rest restores fatigue"):
                targetPractice==0?Tr("Mastered duty"):
                Tr("Practice")+"   "+p.Practice(selectedDuty)+" / "+targetPractice+"    •    "+Tr("Today")+" "+p.PracticeToday(selectedDuty,game.day)+" / 3";
            Text(x,299,651,practice,15,Green,24);
            for(int j=0;j<9;j++)if(Button(x+j%3*219,326+j/3*57,211,FieldLocalization.RosterDutyCaption((Duty)j,p.Skill((Duty)j),prefs.vi),trade==j))trade=j;
            if(Button(x,508,311,area<0?"Area • automatic":"Site "+(area+1)+" • "+(c.At(area)?.Plan.name??"Empty")))
            {
                int idx=c.sites.FindIndex(q=>q.bay==area)+1;area=idx<c.sites.Count?c.sites[idx].bay:-1;
            }
            if(trade==(int)Duty.Farmer && Button(x+324,508,329,"Seed   /   "+Seed.All[seedIndex].name))seedIndex=(seedIndex+1)%Seed.All.Length;
            if(Button(x,583,312,"Confirm duty",true,59))response=game.Assign(p,(Duty)trade,area,seedIndex);
            if(Button(x+325,583,329,"Supplies & expedition",false,59))section=4;
            Text(x,652,650,Tr("Water habit")+" • "+Tr(p.HydrationHabitLabel)+" ("+Tr("Thirst")+" "+p.HydrationHabit+"/100)"+
                (p.RoutineHydration?"":" • "+Tr("Regular timing outside routine work")),14,Green,40,localize:false);
        }
    }
}
