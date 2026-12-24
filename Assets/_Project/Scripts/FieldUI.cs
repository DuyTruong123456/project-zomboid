using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        const int Ivory=0xf4efdc,Gold=0xeab965,Green=0xa5c7a2,Red=0xff8874,Coal=0x171b17;
        Color ink=>new Color(.068f,.084f,.073f,prefs.contrast?1:.935f);
        GUIStyle label,entry;
        Font vietnameseFont;
        float w,scale,inset;
        Texture2D fabric,disc,shade;
        static bool Mobile=>Application.isMobilePlatform;
        static readonly ScreenMode[] pages={ScreenMode.Pack,ScreenMode.Record,ScreenMode.Map,ScreenMode.Journal};
        static readonly string[] titles={"Pack","Survivor","Map","Journal"};
        static readonly string[] compass={"N","NE","E","SE","S","SW","W","NW"};
        static readonly string[] compassVi={"B","ĐB","Đ","ĐN","N","TN","T","TB"};
        void InitUI()
        {
            prefs.quality=economy?0:1;prefs.master=sounds.Volume;
            if(!smoke)
            {
                string saved=PlayerPrefs.HasKey("field-ui")?PlayerPrefs.GetString("field-ui"):SaveSlots.LegacyMacPreferences();
                if(!string.IsNullOrEmpty(saved))
                {
                    try{JsonUtility.FromJsonOverwrite(saved,prefs);if(!PlayerPrefs.HasKey("field-ui")){PlayerPrefs.SetString("field-ui",saved);PlayerPrefs.Save();}}
                    catch(System.Exception){/* An unreadable old preference must not block access to saves. */}
                }
            }
            ApplyPreferences();RefreshFiles();
            fabric=new Texture2D(128,128);disc=new Texture2D(128,128);shade=new Texture2D(128,1);
            var rng=new System.Random(21);
            for(int i=0;i<128;i++)
            {
                shade.SetPixel(i,0,new Color(.03f,.04f,.035f,1-Mathf.SmoothStep(0,1,i/127f))); 
                for(int j=0;j<128;j++)
                {
                    float lum=.78f+(float)rng.NextDouble()*.16f+((i+j)%4==0?.06f:0);
                    fabric.SetPixel(i,j,new Color(lum,lum,lum));
                    float d=Vector2.Distance(new Vector2(63.5f,63.5f),new Vector2(i,j));
                    disc.SetPixel(i,j,new Color(1,1,1,Mathf.Clamp01(63-d)));
                }
            }
            fabric.Apply();disc.Apply();shade.Apply();shade.wrapMode=TextureWrapMode.Clamp;
        }
        void Panel(Rect rect,Color color)
        {
            if(Event.current.type!=EventType.Repaint || rect.width<=0 || rect.height<=0)return;
            var old=GUI.color;GUI.color=old*color;
            if(rect.width>90 && rect.height>38 && !prefs.contrast)
                GUI.DrawTextureWithTexCoords(rect,fabric,new Rect(0,0,rect.width/128,rect.height/128));
            else GUI.DrawTexture(rect,Texture2D.whiteTexture);
            GUI.color=old;
        }
        void Circle(Rect rect,Color color)
        {
            var old=GUI.color;GUI.color=old*color;GUI.DrawTexture(rect,disc);GUI.color=old;
        }
        // All text and buttons share the same measured fit. Protect both
        // axes; a wide or multiline translation must not spill into adjacent
        // controls. Cache by actual font, label and allotted geometry.
        readonly struct LabelFit
        {
            public readonly string Value;
            public readonly int Size;
            public readonly bool Wrap,Shortened;
            public LabelFit(string value,int size,bool wrap,bool shortened=false)
            {Value=value;Size=size;Wrap=wrap;Shortened=shortened;}
        }
        readonly System.Collections.Generic.Dictionary<(string,int,float,float,int),LabelFit> labelFitCache=new();
        string overflowHint;
        Vector2 overflowMouseScreen;
        bool FitsLabel(string value,int size,bool wrap,float width,float height)
        {
            if(width<=0||height<=0)return false;
            label.fontSize=size;label.wordWrap=wrap;
            var content=new GUIContent(value);
            if(!wrap)
            {
                var measured=label.CalcSize(content);
                return measured.x<=width+.01f&&measured.y<=height+.01f;
            }
            label.CalcMinMaxWidth(content,out float minWidth,out _);
            return minWidth<=width+.01f&&label.CalcHeight(content,width)<=height+.01f;
        }
        LabelFit FitLabel(string text,int requested,float width,float height)
        {
            requested=Mathf.Max(9,requested);int floor=Mathf.Min(11,requested);
            var key=(text,requested,width,height,label.font?label.font.GetInstanceID():0);
            if(labelFitCache.TryGetValue(key,out var cached))return cached;
            LabelFit fit=default;bool found=false,multiline=text.Contains("\n");
            for(int size=requested;size>=floor;size--)
            {
                if(FitsLabel(text,size,false,width,height)){fit=new LabelFit(text,size,false);found=true;break;}
                label.fontSize=size;label.wordWrap=false;
                float lineHeight=label.CalcSize(new GUIContent("Ắy")).y;
                if((multiline||height>=lineHeight*1.8f)&&FitsLabel(text,size,true,width,height))
                {fit=new LabelFit(text,size,true);found=true;break;}
            }
            if(!found)
            {
                // Ellipsize only as a last resort, at a whole Unicode text
                // element boundary so Vietnamese diacritics and emoji survive.
                label.fontSize=floor;label.wordWrap=false;
                bool wrap=multiline||height>=label.CalcSize(new GUIContent("Ắy")).y*1.8f;
                var starts=System.Globalization.StringInfo.ParseCombiningCharacters(text);
                int low=0,high=starts.Length,best=-1;string bestText="";
                while(low<=high)
                {
                    int n=(low+high)/2,end=n==starts.Length?text.Length:starts[n];
                    string candidate=text.Substring(0,end).TrimEnd()+"…";
                    if(FitsLabel(candidate,floor,wrap,width,height)){best=n;bestText=candidate;low=n+1;}
                    else high=n-1;
                }
                fit=new LabelFit(best<0?"":bestText,floor,wrap,true);
            }
            // Dynamic fonts can rebuild their atlas while a screen switches
            // languages. Never preserve an empty fit for nonempty text.
            // Retry measurement on the next repaint instead.
            if(labelFitCache.Count>=1024)labelFitCache.Clear();
            if(!string.IsNullOrEmpty(fit.Value)||string.IsNullOrEmpty(text))labelFitCache[key]=fit;
            return fit;
        }
        void DrawFittedLabel(Rect rect,LabelFit fit,int color,TextAnchor anchor)
        {
            label.fontSize=fit.Size;label.alignment=anchor;label.wordWrap=fit.Wrap;label.clipping=TextClipping.Clip;
            label.normal.textColor=prefs.contrast&&color==Ivory?Color.white:Tint(color);
            GUI.Label(rect,new GUIContent(fit.Value),label);
        }
        void Text(float x,float y,float width,string text,int size=18,int color=Ivory,float height=32,TextAnchor anchor=TextAnchor.MiddleLeft,bool localize=true)
        {
            if(Event.current.type!=EventType.Repaint||string.IsNullOrEmpty(text)||width<=0||height<=0)return;
            if(localize)text=Tr(text);
            var rect=new Rect(x,y,width,height);
            var fit=FitLabel(text,Mathf.RoundToInt(size*Mathf.Clamp(prefs.type,.9f,1.18f)),width,height);
            DrawFittedLabel(rect,fit,color,anchor);
            if(fit.Shortened&&!Mobile&&rect.Contains(Event.current.mousePosition))
            {
                overflowHint=text;overflowMouseScreen=GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            }
        }
        void DrawOverflowHint(Matrix4x4 baseMatrix)
        {
            if(Event.current.type!=EventType.Repaint||string.IsNullOrEmpty(overflowHint))return;
            GUI.matrix=baseMatrix;GUI.color=Color.white;
            var cursor=GUIUtility.ScreenToGUIPoint(overflowMouseScreen);
            float width=Mathf.Min(650,w-32);
            label.fontSize=16;label.wordWrap=true;
            float height=Mathf.Clamp(label.CalcHeight(new GUIContent(overflowHint),width-24)+20,40,270);
            float x=Mathf.Clamp(cursor.x+13,10,w-width-10),y=Mathf.Clamp(cursor.y+18,10,800-height-10);
            Panel(new Rect(x,y,width,height),ink);
            Panel(new Rect(x,y,width,2),Tint(Gold));
            var fit=FitLabel(overflowHint,16,width-24,height-18);
            DrawFittedLabel(new Rect(x+12,y+8,width-24,height-18),fit,Ivory,TextAnchor.UpperLeft);
        }
        bool Button(float x,float y,float width,string text,bool primary=false,float height=48,int size=17)
        {
            var rect=new Rect(x,y,width,height);
            bool hover=!Mobile && rect.Contains(Event.current.mousePosition);
            bool clicked=GUI.Button(rect,GUIContent.none,GUIStyle.none);
            Panel(rect,Tint(primary?Gold:hover?0x535c4b:0x333b33));
            Panel(new Rect(x,y,width,1),new Color(1,1,.9f,.18f));
            if(primary || hover)Panel(new Rect(x,y,4,height),Tint(primary?0xffdc91:Gold));
            Text(x+5,y,width-10,text,size,primary?Coal:Ivory,height,TextAnchor.MiddleCenter);
            if(clicked)sounds.Click();
            return clicked;
        }
        void OnGUI()
        {
            if(quitInProgress)return;
            label??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,padding=new RectOffset(),richText=false,clipping=TextClipping.Clip};
            entry??=new GUIStyle(GUI.skin.textField){fontSize=21,alignment=TextAnchor.MiddleLeft};
            if(prefs.vi && !vietnameseFont)vietnameseFont=Resources.Load<Font>("Fonts/Inter-Regular");
            label.font=prefs.vi && vietnameseFont?vietnameseFont:GUI.skin.label.font;
            entry.font=prefs.vi && vietnameseFont?vietnameseFont:GUI.skin.textField.font;
            Measure();
            // Warm this small persistent journal control before laying out
            // the longer localized radio and mission text. It is requested
            // at the actual user-scaled bold size, not a separate font.
            if(Event.current.type==EventType.Repaint&&mode==ScreenMode.Journal&&label.font&&label.font.dynamic)
                label.font.RequestCharactersInTexture(Tr("Map"),Mathf.RoundToInt(17*Mathf.Clamp(prefs.type,.9f,1.18f)),FontStyle.Bold);
            GUI.matrix=Matrix4x4.TRS(new Vector3(inset,topInset,0),Quaternion.identity,new Vector3(scale,scale,1));
            var baseMatrix=GUI.matrix;overflowHint=null;
            try { DrawUi(); }
            finally { DrawOverflowHint(baseMatrix); }
        }
        void DrawUi()
        {
            if(mode==ScreenMode.Vehicle){RoadPanel();return;}
            if(mode==ScreenMode.Play)
            {
                if(game.driver!=0 || game.boarding!=0){RoadHud();return;}
                Hud();
                if(game.CordonHot || game.cordonDose>.1f)
                    Text(w/2-186,108,372,$"CINDER EXPOSURE  {game.cordonDose:0}%   •   "+(game.CordonHot?"LEAVE MARKED AREA":"RECOVERING"),16,game.CordonHot?Red:Green,38,TextAnchor.MiddleCenter);
                if(game.ReachFire()!=null && !context)
                {
                    if(Button(w/2-195,482,390,$"Douse • 1 L     /     Smoke {game.smokeDose:0}%",true,57))game.Douse();
                }
                else if(!context && game.searching==null && game.NearCar() is Vehicle car &&
                   Button(w/2-253,601,506,(Mobile || car.Ruined || car.locked?"Inspect":"Inspect   /   E enter")+"   •   "+car.Spec.name+"   •   "+car.Status,true,61,16))InspectCar(car);
                return;
            }
            if(mode==ScreenMode.Camp){CampPanel();return;}
            if(mode==ScreenMode.Trade){TradePanel();return;}
            if(mode==ScreenMode.FieldFire){FieldFirePanel();return;}
            Panel(new Rect(-inset/scale,-topInset/scale,Screen.width/scale,Screen.height/scale),new Color(.02f,.025f,.02f,mode==ScreenMode.Menu?.14f:.56f));
            if(!prefs.quietCamera)GUI.color=new Color(1,1,1,Mathf.SmoothStep(.25f,1,(Time.unscaledTime-opened)*6));
            if(System.Array.IndexOf(pages,mode)>=0 || mode==ScreenMode.Loot)
            {
                float start=w/2-479;
                for(int i=0;i<4;i++)if(Button(start+i*202,19,196,titles[i],mode==pages[i],54,19)){Show(pages[i]);return;}
                if(Button(start+808,19,150,"Close",false,54)){Show(ScreenMode.Play);return;}
                GUI.matrix*=Matrix4x4.TRS(new Vector3(w*.05f,82,0),Quaternion.identity,new Vector3(.9f,.9f,1));
                switch(mode){
                    case ScreenMode.Pack:Inventory();break;
                    case ScreenMode.Map:Map();break;
                    case ScreenMode.Journal:Notebook();break;
                    case ScreenMode.Record:Medical();break;
                    case ScreenMode.Loot:LootPanel();break;}
            }
            else Menu();
        }
        void Meter(float x,float y,string title,float amount,int color)
        {
            Text(x,y,95,title,15);
            Panel(new Rect(x+96,y+12,125,8),Tint(0x454940));
            Panel(new Rect(x+96,y+12,Mathf.Clamp01(amount)*125,8),Tint(color));
            Text(x+224,y,39,Mathf.CeilToInt(amount*100).ToString(),14,Ivory,32,TextAnchor.MiddleRight);
        }
        string Bearing()
        {
            if(!game.Destination(out float x,out float z))return "";
            int index=(Mathf.RoundToInt(Mathf.Atan2(x-game.X,z-game.Z)*4/Mathf.PI)+8)%8;
            float r=game.Range(x,z);
            return r<1.5f?"   •":"    "+(prefs.vi?compassVi:compass)[index]+"  "+Mathf.RoundToInt(r)+" m";
        }
        string TimeStamp(Expedition g)=>$"{Tr("Day")} {g.day:00}    {(int)g.minutes/60:00}:{(int)g.minutes%60:00}";
        void Hud()
        {
            if(game.damageFlash>0)Panel(new Rect(0,0,w,800),new Color(.75f,0,0,game.damageFlash*prefs.flash));
            if(wheel){WheelView();return;}
            bool full=!prefs.compact || game.hunger>=75 || game.thirst>=75 || game.fatigue>=75;
            Panel(new Rect(19,18,297,full?157:75),ink);
            Meter(35,26,"Health",game.health/100,Red);Meter(35,54,"Stamina",game.Energy,Green);
            if(full){Meter(35,82,"Hunger",game.hunger/100,Gold);Meter(35,110,"Thirst",game.thirst/100,0x96cadd);Meter(35,138,"Fatigue",game.fatigue/100,0xcbb5d0);}
            float x=w-412;
            for(int i=0;i<4;i++)if(Button(x+85*i,18,81,titles[i],false,53,16)){Show(pages[i]);return;}
            if(Button(w-72,18,54,"II",false,53)){Show(ScreenMode.Pause);return;}
            float box=Mathf.Min(465,x-340),cx=(316+x-box)/2;
            Panel(new Rect(cx,18,box,81),ink);
            string location=TimeStamp(game)+"   /   "+Tr(game.Locality);
            string conditions=Tr(game.Phase)+(game.Raining?" • "+Tr("Rain"):"")+(game.Mist>.18f?" • "+Tr("Mist"):"")+(!game.Indoors&&CountyFrostAppearance.Condition(game)!=GroundFrost.None?" • "+Tr("Frost"):"");
            // Long translated localities and new weather cues need dedicated
            // readable rows rather than truncating the final condition label.
            Text(cx+12,21,box-24,location,14,Green,19,localize:false);
            Text(cx+12,40,box-24,conditions+(game.BabyMode?" • "+Tr("Baby"):""),13,Green,17,localize:false);
            Text(cx+12,57,box-24,(game.HasCustomPin?game.Objective:Message(game.Objective))+Bearing(),18,Gold,localize:!game.HasCustomPin);
            if(!context && !prefs.compact)Minimap();
            if(Mobile && !context)
            {
                float strip=w-404;
                if(Button(strip,163,110,game.Melee.name,!game.FirearmDrawn,54))Switch(game.gear[5]);
                if(Button(strip+116,163,110,"Pistol",game.pistolDrawn,54))Switch(-1);
                if(game.rifleOwned && Button(strip+232,163,110,"Rifle",game.RifleDrawn,54))Switch(Expedition.FieldRifle);
            }
            int wear=game.Condition(game.Drawn);
            string ammo=game.FirearmDrawn?$"   {game.Magazine} / {game.bag.Count(game.SelectedAmmo)}   "+Tr("Rounds"):"";
            float wx=w-412;
            Panel(new Rect(wx,79,393,74),ink);
            Text(wx+14,84,364,Tr(game.InHand)+ammo+"     •    "+wear+"%",19,wear<20 || game.FirearmDrawn && game.Magazine<2?Red:Ivory);
            string action=game.switching>0?"Drawing":game.reloading>0?"Reloading":game.FirearmDrawn && game.Magazine==0?"Reload":Tr("Light")+"   "+Tr(game.flashlight?"ON":"OFF")+"  "+(int)game.battery+"%";
            Text(wx+14,114,198,action,15,Gold);
            Text(wx+221,114,162,(Mobile?Tr("Swap"):shortcuts[prefs.shortcut].ToString())+"   /   "+Tr(Expedition.WeaponName(game.QuickWeapon)),15,Green);
            Panel(new Rect(wx,150,393*(game.switching>0?1-game.switching/.34f:game.reloading>0?1-game.reloading/game.ReloadCycle:wear*.01f),3),Tint(Gold));
            float warningY=full?180:100;
            if(game.bleeding>0 || game.health<25 || game.hunger>=90 || game.thirst>=90)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,game.bleeding>0?"Bleeding • use a bandage":game.health<25?"Critical injury":game.thirst>=90?"Dehydrated":"Starving",17,Red);
            }
            if(game.bleeding>0 || game.health<25 || game.hunger>=90 || game.thirst>=90)warningY+=42;
            if(game.wetness>=15 || game.chill>=35)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,Tr(game.WetState)+"   /   "+Tr(game.ChillState),17,game.chill>=65?Gold:0x96cadd);
                warningY+=42;
            }
            if(game.PondNearby)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,game.PondLevelLabel+(game.ShoreWading?" • wading":game.ShoreMud?" • slippery mud":""),17,0x96cadd);
                warningY+=42;
            }
            if(game.exposureStrain>=45&&warningY<365)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,Tr(game.ExposureState)+"   "+game.exposureStrain.ToString("0")+"%",17,Gold,localize:false);
                warningY+=42;
            }
            if(game.woundLoad>=35)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,Tr(game.WoundState)+"   /   "+Tr("Treat wounds"),17,game.woundLoad>=80?Red:Gold);
                warningY+=42;
            }
            if(game.playerStress>=40&&warningY<365)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,Tr("Stress")+"   /   "+Tr(game.StressState)+"   "+game.playerStress.ToString("0")+"%",17,game.playerStress>=80?Red:Gold,localize:false);
                warningY+=42;
            }
            int chargeCount=game.bag.Count(Item.SignalCharge);
            if(chargeCount>0 && !context && warningY<365)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,(Mobile?Tr("Pack"):"U")+"   /   "+Tr("Signal charge")+" ×"+chargeCount,17,Green);
                warningY+=42;
            }
            if(game.skillPointNoticeTime>0&&game.skillPointNoticeGain>0&&warningY<365&&!context)
            {
                Panel(new Rect(19,warningY,297,38),ink);
                Text(35,warningY+3,266,Tr("Skill points earned")+"  +"+game.skillPointNoticeGain,17,Green);
                warningY+=42;
            }
            if(game.AlarmStatus is string alarmStatus)
            {
                Panel(new Rect(w/2-176,162,352,39),Tint(game.AlarmLive(game.CurrentAlarm)?0x772d2b:0x564735));
                Text(w/2-169,163,338,Tr(alarmStatus),16,Ivory,37,TextAnchor.MiddleCenter);
            }
            if(game.noticeTime>0)
            {
                var old=GUI.color;GUI.color=new Color(1,1,1,Mathf.Clamp01(game.noticeTime*3));
                float messageY=game.AlarmStatus!=null?204:186;
                Panel(new Rect(w/2-232,messageY,464,47),ink);
                Text(w/2-224,messageY,448,Message(game.notice),17,Gold,47,TextAnchor.MiddleCenter);GUI.color=old;
            }
            if(game.eventTime>0)
            {
                Panel(new Rect(w/2-190,119,380,44),ink);
                Text(w/2-183,119,366,game.eventText,17,Green,44,TextAnchor.MiddleCenter);
            }
            if(aiming)
            {
                var p=ScreenPoint(view.WorldToScreenPoint(new Vector3(game.X,FloorHeight+.85f,game.Z)+AimDirection*2.2f));
                Circle(new Rect(p.x-7,p.y-7,14,14),Tint(Ivory));Circle(new Rect(p.x-4,p.y-4,8,8),Tint(Coal));
            }
            if(!context&&prefs.infectedCaptions&&sounds.InfectedCaption.Length>0)
            {
                Panel(new Rect(w/2-190,518,380,33),ink);
                Text(w/2-185,518,370,"["+Tr(sounds.InfectedCaption)+"]",17,Ivory,33,TextAnchor.MiddleCenter,localize:false);
            }
            if(game.WatchProgress>0)
            {
                Panel(new Rect(w/2-180,560,360,52),ink);
                Text(w/2-170,562,340,Tr("Observing night procession"),17,Gold,30,TextAnchor.MiddleCenter);
                Panel(new Rect(w/2-168,595,336,5),Tint(0x3e463c));
                Panel(new Rect(w/2-168,595,336*game.WatchProgress,5),Tint(Green));
            }
            else if(!context && game.Prompt.Length>0 && game.searching==null)
            {
                string hint=game.Prompt;
                hint=hint.StartsWith("E   ") || hint.StartsWith("B   ")?hint.Substring(0,4)+Tr(hint.Substring(4)):Tr(hint);
                if(Mobile)hint=hint.Replace("E   ",Tr("Use")+"  /  ").Replace("B   ",Tr("Board")+"  /  ");
                Panel(new Rect(w/2-143,560,286,44),ink);
                Text(w/2-140,560,280,hint,18,Gold,44,TextAnchor.MiddleCenter);
                if(game.ForestBusy)Panel(new Rect(w/2-142,601,284*game.ForestProgress,3),Tint(Green));
                else if(game.CanBaitFish&&Button(w/2-143,610,286,"Bait cast • 1 stale apple",false,35,14))game.Tell(game.CastBaitedLine());
            }
            if(Mobile && !context)Pads();
            if(!Mobile && prefs.help && !game.camp.people.Exists(p=>p.team || p.escort))
            {
                Panel(new Rect(w/2-415,742,830,43),ink);
                Text(w/2-405,747,810,prefs.vi?$"E  Dùng    V  Đẩy    Y  Ném phế liệu    F  Đèn    {shortcuts[prefs.shortcut]}  Đổi / giữ    R  Nạp đạn    Tab  Ba lô    M  Bản đồ    J  Nhật ký    H  Nhân vật":$"E  Use      V  Push    Y  Toss scrap    F  Light    {shortcuts[prefs.shortcut]}  Swap / hold wheel      R  Reload      Tab  Pack      M  Map      J  Journal      H  Status",15,Ivory,32,TextAnchor.MiddleCenter);
            }
            CampHud(Mathf.Max(224,warningY));ObjectPanel();
        }
        void Pads()
        {
            var old=GUI.color;GUI.color=new Color(1,1,1,prefs.alpha);
            Vector2 c=controls.Center;float r=controls.Radius;
            Circle(new Rect(c.x-r,c.y-r,2*r,2*r),new Color(1,1,.9f,.5f));
            Circle(new Rect(c.x-r+2,c.y-r+2,2*r-4,2*r-4),new Color(0,0,0,.64f));
            c+=controls.Stick*r*.65f;
            Circle(new Rect(c.x-32,c.y-32,64,64),Tint(Ivory));
            for(Pad id=Pad.Attack;id<=Pad.Board;id++)
            {
                if(!Available(id) || game.searching!=null)continue;
                Rect b=Zone(id);
                bool active=id switch {Pad.Attack=>attackTime>0,Pad.Sprint=>touchSprint,Pad.Crouch=>touchCrouch,Pad.Lamp=>game.flashlight,Pad.Swap=>holding,Pad.Aim=>aiming,Pad.Use=>true,Pad.Reload=>game.reloading>0,_=>false};
                Circle(b,active || id==Pad.Attack?Tint(Gold):new Color(.85f,.85f,.75f,.62f));
                b.xMin+=3;b.xMax-=3;b.yMin+=3;b.yMax-=3;
                Circle(b,active?Tint(Gold):ink);
                string title=id==Pad.Attack?game.grab>0?"Push":game.FirearmDrawn?"Fire":"Strike":id==Pad.Lamp?"Light":id.ToString();
                Text(b.x+7,b.y,b.width-14,title,id==Pad.Attack?23:18,active?Coal:Ivory,b.height,TextAnchor.MiddleCenter);
            }
            GUI.color=old;
        }
        void WheelView()
        {
            Vector2 center=Mobile?new Vector2(Mathf.Clamp(wheelOrigin.x,276,w-276),Mathf.Clamp(wheelOrigin.y,272,528)):wheelOrigin;
            Panel(new Rect(0,0,w,800),new Color(.02f,.02f,.02f,.45f));
            Circle(new Rect(center.x-254,center.y-254,508,508),ink);
            for(int i=0;i<weapons.Count;i++)
            {
                float angle=i*2*Mathf.PI/weapons.Count;
                var p=center+new Vector2(Mathf.Sin(angle),-Mathf.Cos(angle))*171;
                int key=weapons[i];bool on=i==wheelIndex;
                Circle(new Rect(p.x-76,p.y-76,152,152),Tint(on?Gold:key==game.Drawn?0x52604c:0x333b33));
                if(key==Expedition.FieldRifle)Icon((int)Item.Rifle,p.x-29,p.y-60,58);
                else if(key>0)Icon(key-1,p.x-29,p.y-60,58);
                else
                {
                    var m=GUI.matrix;
                    GUIUtility.RotateAroundPivot(0,p);
                    Panel(new Rect(p.x-30,p.y-34,60,11),Tint(on?Coal:Ivory));
                    if(key<0)Panel(new Rect(p.x-24,p.y-26,12,22),Tint(on?Coal:Ivory));
                    else Panel(new Rect(p.x-47,p.y-31,35,5),Tint(on?Coal:Ivory));
                    GUI.matrix=m;
                }
                Text(p.x-60,p.y,120,Expedition.WeaponName(key),19,on?Coal:Ivory,28,TextAnchor.MiddleCenter);
                Text(p.x-58,p.y+25,116,(key==Expedition.FieldRifle?game.rifleRounds+"/"+Expedition.RifleCapacity+"   ":key==Expedition.Sidearm?game.rounds+"/6   ":"")+game.Condition(key)+"%",15,on?Coal:Green,25,TextAnchor.MiddleCenter);
            }
            Text(center.x-90,center.y-22,180,wheelIndex<0?"Cancel":"Release to draw",17,Gold,44,TextAnchor.MiddleCenter);
        }
    }
}
