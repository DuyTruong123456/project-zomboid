using UnityEngine;
using UnityEngine.InputSystem;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        float chartScale=9;
        Vector2 pan;
        string note="Rally";
        MapNoteKind noteKind;
        bool placePin,editingNote;
        int marker=-1,mapIndexPage;
        bool knownPlacesOpen;
        bool mapRouteShown,mapRouteDirty=true;
        MapRoadPlan mapRoute;
        float routeTargetX,routeTargetZ;
        bool routeHadTarget;
        Expedition mapIndexRun;
        static bool MinimapContains(float x,float y,float r)=>r>0&&x*x+y*y<=r*r;
        static float MinimapChord(float offset,float r)=>MinimapContains(offset,0,r)?Mathf.Sqrt(Mathf.Max(0,r*r-offset*offset)):0;
        void Minimap()
        {
            const float size=148,diameter=132,radius=63;
            float left=w-size-20,top=164,cx=left+size/2,cy=top+diameter/2;
            Circle(new Rect(cx-diameter/2,top,diameter,diameter),Tint(0x807954));
            Circle(new Rect(cx-radius,cy-radius,2*radius,2*radius),Tint(0x152123));
            void Label(string text)
            {
                Panel(new Rect(left+3,top+diameter+2,size-6,24),ink);
                Text(left+7,top+diameter+2,size-14,text,12,Gold,24,TextAnchor.MiddleCenter);
            }
            if(game.inside is Parcel site && site.Split)
            {
                float s=40/Mathf.Max(site.w,site.d),cz=cy;
                int current=site.Room(game.X,game.Z);
                void Tile(int id,float l,float r,float b,float t)
                {
                    if(id!=current && !game.rooms.Contains(site.id*4+id))return;
                    Panel(new Rect(cx+l*s,cz-t*s,(r-l)*s-2,(t-b)*s-2),Tint(id==current?0x6d9386:0x354349));
                }
                float split=site.Divider-site.z;
                Tile(0,-site.w,site.w,-site.d,split);
                if(site.Suite || site.w>5){Tile(1,-site.w,0,split,site.d);Tile(2,0,site.w,split,site.d);}
                else Tile(1,-site.w,site.w,split,site.d);
                if(game.CurrentAlarm is Fitting alarm && alarm.state.on && !alarm.state.spent)
                    Circle(new Rect(cx+(alarm.X-site.x)*s-3,cz-(alarm.Z-site.z)*s-3,7,7),Tint(0xef5150));
                Circle(new Rect(cx+(game.X-site.x)*s-4,cz-(game.Z-site.z)*s-4,8,8),Tint(Gold));
                Label(game.level==0?"Ground floor":Elevation<0?"Underground":"Upper floor");
                return;
            }
            const float scale=1.8f;
            Vector2 Point(float a,float b)=>new Vector2(cx+(a-game.X)*scale,cy-(b-game.Z)*scale);
            void Dot(float a,float b,int color,float s=5)
            {
                var p=Point(a,b);
                if(!MinimapContains(p.x-cx,p.y-cy,radius-s/2-1))return;
                Circle(new Rect(p.x-s/2,p.y-s/2,s,s),Tint(color));
            }
            // Draw each road as a clipped chord inside the circular face.
            foreach(int lane in County.RoadsX)
            {
                float dx=(lane-game.X)*scale,half=MinimapChord(dx,radius-4);
                if(half>0)Panel(new Rect(cx+dx-1.5f,cy-half,3,half*2),Tint(0x54594c));
            }
            foreach(int lane in County.RoadsZ)
            {
                float dz=-(lane-game.Z)*scale,half=MinimapChord(dz,radius-4);
                if(half>0)Panel(new Rect(cx-half,cy+dz-1.5f,half*2,3),Tint(0x54594c));
            }
            if(game.visited.Contains(Reedwater.PondVisit))Dot(Reedwater.X,Reedwater.Z,0x65a798,11);
            if(game.visited.Contains(Reedwater.ForestVisit))Dot(-135,80,0x829a60,6);
            if(game.RainbreakSupplies)Dot(Rainbreak.X,Rainbreak.Z,0xe3af58,8);
            if(game.traderKnown)Dot(OrchardTrade.X,OrchardTrade.Z,game.traderDead?0x69655f:0xd7b4e5,8);
            if(game.visited.Contains(OrchardTrade.House))for(int i=0;i<OrchardFruit.Count;i++)Dot(OrchardFruit.TreeX,OrchardFruit.TreeZ(i),game.AppleAvailable(i)?0xb88e48:0x6c6657,5);
            if(game.DuskWatchSupplies)Dot(DuskWatch.X,DuskWatch.Z,0xe3af58,8);
            if(game.camp.claimed)for(int i=0;i<Expedition.caches.Length;i++)
                if(game.CacheAvailable(i)){var c=Expedition.caches[i];Dot(c.x,c.z,0xbd985c,6);}
            foreach(var crew in game.camp.people)
                if(crew.hp<=0 && crew.salvageLoad>0 && crew.level==0)Dot(crew.x,crew.z,0xe17543,8);
            Dot(0,0,Green,12);if(game.Destination(out float x,out float z))Dot(x,z,Gold,8);
            foreach(var h in game.parcels) if(game.visited.Contains(h.id)) Dot(h.x,h.z,h.Safe?Green:Ivory,4);
            if(game.FieldLeadDestination(out float fx,out float fz))Dot(fx,fz,0x8fe2d6,8);
            foreach(var mark in game.marks)if(mark.Category!=MapNoteKind.Plain)Dot(mark.x,mark.z,MapNoteCategory.Accent(mark.Category),5);
                        Circle(new Rect(cx-5,cy-5,10,10),Tint(0xd9d2bb));
            Circle(new Rect(cx-3,cy-3,6,6),Tint(Red));
            Text(cx-12,top+5,24,"N",12,Gold,19,TextAnchor.MiddleCenter,false);
            Label(game.Locality);
        }
        void ZoomChart(float next)
        {
            next=Mathf.Clamp(next,1.24f,18);
            pan*=next/chartScale;chartScale=next;
        }
        void Map()
        {
            if(mapIndexRun!=game){mapIndexRun=game;knownPlacesOpen=false;mapIndexPage=0;marker=-1;noteKind=MapNoteKind.Plain;mapRouteShown=false;mapRouteDirty=true;mapRoute=null;}
            if(mapRouteShown)
            {
                bool target=game.Destination(out float routeX,out float routeZ);
                if(mapRouteDirty||target!=routeHadTarget||routeTargetX!=routeX||routeTargetZ!=routeZ)
                {mapRoute=game.PlanKnownRoute();mapRouteDirty=false;routeHadTarget=target;routeTargetX=routeX;routeTargetZ=routeZ;}
            }
            float left=w/2-529;
            Panel(new Rect(left,24,1058,748),ink);
            Text(left+32,48,700,"GREYWOOD   /   COUNTY SURVEY",24,Gold);
            Text(left+741,49,300,(game.HasCustomPin?game.Objective:Message(game.Objective))+Bearing(),17,Green,localize:!game.HasCustomPin);
            var bounds=new Rect(left+24,106,682,637);
            GUI.BeginGroup(bounds);
            Panel(new Rect(0,0,682,637),Tint(0x111f23));
            var ev=Event.current;
            bool over=new Rect(0,0,682,637).Contains(ev.mousePosition);
            Vector2 center=new Vector2(341,318)+pan;
            Vector2 Point(float a,float b)=>center+new Vector2(a,-b)*chartScale;
            if(over && ev.type==EventType.MouseDrag && !placePin){pan+=ev.delta;ev.Use();}
            if(over && ev.type==EventType.ScrollWheel){ZoomChart(chartScale-ev.delta.y*.28f);ev.Use();}
            if(over && placePin && ev.type==EventType.MouseDown)
            {
                var p=(ev.mousePosition-center)/chartScale;
                int added=game.AddMapNote(p.x,-p.y,note,noteKind);if(added>=0)marker=added;
                placePin=false;ev.Use();
            }
            void Dot(float a,float b,string title,int color,bool localize=true)
            {
                var p=Point(a,b);
                Panel(new Rect(p.x-4,p.y-4,9,9),Tint(color));
                Text(p.x-69,p.y+(localize&&title=="YOU"?-26:3),138,title,13,color,22,TextAnchor.MiddleCenter,localize);
            }
            const int pencil=0x433a29,moss=0x315438,rust=0x983824;
            for(int n=0;n<9;n++)
            {
                int col=n%3,row=n/3;
                float l=col==0?-County.Edge:col==1?-30:30,r=col==2?County.Edge:col==1?30:-30;
                float b=row==0?-County.Edge:row==1?-30:30,t=row==2?County.Edge:row==1?30:-30;
                var p=Point(l,t);
                float width=(r-l)*chartScale,height=(t-b)*chartScale;
                bool seen=game.explored.Contains(n);
                int paper=game.districtNoise[n]>=45?0xc99475:game.districtNoise[n]>=18?0xd2b28b:n==2?0xc7a480:0xe7d6af;
                Panel(new Rect(p.x,p.y,width-1,height-1),Tint(!seen?0x464639:paper));
                if(!seen)continue;
                foreach(int lane in County.RoadsX)if(lane>=l && lane<=r)Panel(new Rect(Point(lane,0).x-1,p.y,3,height),Tint(0x9c896c));
                foreach(int lane in County.RoadsZ)if(lane>=b && lane<=t)Panel(new Rect(p.x,Point(0,lane).y-1,width,3),Tint(0x9c896c));

            }
            if(game.visited.Contains(Reedwater.ForestVisit))
            {
                Dot(-137,82,"Alderbreak Forest",moss);
                if(chartScale>=3)for(int i=0;i<ForestGoods.All.Length;i++)
                {
                    var f=ForestGoods.All[i];
                    Dot(f.x,f.z,chartScale>8?(f.Herb?"Herbs":"Trail boards"):"",game.ForestNodeReady(i)?0x4e7641:0x8a755d);
                }
                if(chartScale>=3)for(int i=0;i<ForestBerries.Nodes.Length;i++)
                {
                    if(!game.BerryPatchKnown(i))continue;
                    var patch=ForestBerries.Nodes[i];
                    Dot(patch.x,patch.z,chartScale>8?game.BerryMapLabel(i):"",game.BerryMapColor(i));
                }
                if(chartScale>=3 && game.visited.Contains(Reedwater.PondVisit))
                {
                    Dot(ForestGoods.WaterX,ForestGoods.WaterZ,chartScale>8?"Raw water":"",0x255777);
                    Dot(ForestGoods.FishX,ForestGoods.FishZ,chartScale>10?"Fishing":"",0x2e696c);
                }
            }
            if(game.visited.Contains(Reedwater.PondVisit))
            {
                for(int i=-5;i<=5;i++)
                {
                    float normalized=i/5.7f,scale=game.PondWaterline/.993f;
                    float dz=normalized*Reedwater.RZ*scale;
                    float half=Reedwater.RX*Mathf.Sqrt(1-normalized*normalized)*.94f*scale;
                    var q=Point(Reedwater.X-half,Reedwater.Z+dz);
                    Panel(new Rect(q.x,q.y,2*half*chartScale,Reedwater.RZ/5.7f*chartScale*scale+1),Tint(0x71978b));
                }
                Dot(Reedwater.X,Reedwater.Z,chartScale>5?"Reedwater • "+game.PondLevelLabel:"Reedwater Pond",0x2e6054);
            }
            if(game.visited.Contains(Parcel.MilitaryCheckpoint)||game.visited.Contains(Parcel.MilitaryBarracks)||game.visited.Contains(Parcel.MilitaryAidStore))
            {
                // Exact authored fence geometry, not an invented map route.
                foreach(var b in FortAshfall.Fence)
                {
                    var at=Point(b.x-b.w*.5f,b.z+b.d*.5f);
                    Panel(new Rect(at.x,at.y,Mathf.Max(1,b.w*chartScale),Mathf.Max(1,b.d*chartScale)),Tint(0x796d51));
                }
                if(chartScale>=3)
                {
                    var label=Point((FortAshfall.Left+FortAshfall.Right)*.5f,FortAshfall.North-3);
                    Text(label.x-100,label.y-13,200,"Fort Ashfall",15,moss,26,TextAnchor.MiddleCenter);
                }
            }
            foreach(var h in game.parcels) if(game.explored.Contains(h.zone))
            {
                var p=Point(h.x-h.w,h.z+h.d);
                if(p.x>700 || p.y>654 || p.x+2*h.w*chartScale< -14 || p.y+2*h.d*chartScale< -14)continue;
                Panel(new Rect(p.x,p.y,2*h.w*chartScale,2*h.d*chartScale),Tint(h.Safe?0x8e9f74:0xbfad88));
                if(game.visited.Contains(h.id) || h.id==88 && game.visited.Contains(-1) || h.id>=81 && h.id<88 && game.visited.Contains(79-h.id))
                    Dot(h.x,h.z,chartScale>7?(h.MilitarySite?h.id switch {Parcel.MilitaryCheckpoint=>"Checkpoint",Parcel.MilitaryBarracks=>"Barracks",Parcel.MilitaryAidStore=>"Aid store",_=>h.name}:h.name):"",h.Safe?moss:pencil);
            }
            if(mapRouteShown&&mapRoute!=null&&mapRoute.Ready)
            {
                var points=mapRoute.Points;int dots=0;
                for(int k=2;k<points.Length&&dots<360;k+=2)
                {
                    Vector2 from=Point(points[k-2],points[k-1]),to=Point(points[k],points[k+1]);
                    int count=Mathf.Clamp(Mathf.CeilToInt(Vector2.Distance(from,to)/9),1,80);
                    for(int j=0;j<=count&&dots<360;j++)
                    {
                        var at=Vector2.Lerp(from,to,j/(float)count);
                        if(at.x>=0&&at.y>=0&&at.x<=682&&at.y<=637){Panel(new Rect(at.x-2,at.y-2,4,4),Tint(0x1d5261));dots++;}
                    }
                }
                var end=Point(points[points.Length-2],points[points.Length-1]);
                if(end.x>=0&&end.y>=0&&end.x<=682&&end.y<=637)Circle(new Rect(end.x-5,end.y-5,10,10),Tint(0x1d5261));
            }
            // Readable sector labels after footprint rendering, clipped to the
            // visible portion of each district rather than hidden under lots.
            for(int n=0;n<9;n++)
            {
                if(!game.explored.Contains(n))continue;
                int col=n%3,row=n/3;
                float l=col==0?-County.Edge:col==1?-30:30,r=col==2?County.Edge:col==1?30:-30;
                float b=row==0?-County.Edge:row==1?-30:30,t=row==2?County.Edge:row==1?30:-30;
                Vector2 from=Point(l,t),to=Point(r,b);
                float x0=Mathf.Max(0,from.x),y0=Mathf.Max(0,from.y);
                float width=Mathf.Min(682,to.x)-x0,height=Mathf.Min(637,to.y)-y0;
                if(width<67 || height<25)continue;
                bool alert=game.districtNoise[n]>=7 && height>45;
                float label=Mathf.Min(width-8,192),size=alert?38:21;
                Panel(new Rect(x0+3,y0+3,label,size),Tint(alert?0xddc293:0xe6d5b1));
                Text(x0+7,y0+5,label-8,County.Names[n].ToUpper(),width<108?11:13,pencil);
                if(alert)Text(x0+7,y0+22,label-8,width<110?Tr(game.DistrictNoiseLabel(n)):Tr("Noise:")+" "+Tr(game.DistrictNoiseLabel(n)),12,rust);
            }
            Infected recentDeer=null;
            if(chartScale>6)foreach(var deer in game.enemies)
                if(deer.wildDeer&&deer.wildSeen&&deer.hp>0&&game.WildlifeNow-deer.wildTrackTime<180&&(recentDeer==null||deer.wildTrackTime>recentDeer.wildTrackTime))recentDeer=deer;
            if(recentDeer!=null)Dot(recentDeer.wildTrackX,recentDeer.wildTrackZ,"Deer tracks",0x775b43);
            foreach(var courier in game.camp.people)if(CountyMapIndex.CourierVisible(game,courier))
            {
                var run=courier.courier;Vector2 previous=Point(courier.x,courier.z);int dots=0;
                for(int k=run.index;k>=0&&k<run.route.Length/2&&dots<160;k+=run.returning?-1:1)
                {
                    Vector2 next=Point(run.route[k*2],run.route[k*2+1]);int count=Mathf.Min(60,Mathf.CeilToInt(Vector2.Distance(previous,next)/9));
                    for(int j=1;j<=count&&dots<160;j++)
                    {
                        Vector2 at=Vector2.Lerp(previous,next,j/(float)Mathf.Max(1,count));
                        if(at.x>=0&&at.y>=0&&at.x<=682&&at.y<=637)Panel(new Rect(at.x-1.5f,at.y-1.5f,3,3),Tint(0x315d79));
                        dots++;
                    }
                    previous=next;
                }
                Dot(courier.x,courier.z,chartScale>5?courier.Name+" • courier":"",0x315d79);
            }
            if(game.HikerUrgent)Dot(Foxglove.X,Foxglove.Z,chartScale>3.4f?"Distress • hiker":"!",rust);
            if(game.WaterGridSource is Settlement pumpSite && game.WaterGridReady)Dot(pumpSite.GateX,pumpSite.GateZ,chartScale>5?"Water network":"",0x315d79);
            if(game.MercyClinicStation is Installation clinic)Dot(clinic.X,clinic.Z,chartScale>5?(game.MercyClinicBlocker.Length==0?"Clinic":"Clinic offline"):"",game.MercyClinicBlocker.Length==0?0x315d79:rust);
            if(game.RainbreakSupplies)Dot(Rainbreak.X,Rainbreak.Z,chartScale>4?"Rainbreak turnout":"",0x88602e);
            if(game.DuskWatchSupplies)Dot(DuskWatch.X,DuskWatch.Z,chartScale>4?"Last Light":"",0x88602e);
            if(game.visited.Contains(OrchardTrade.House) && chartScale>=3)for(int i=0;i<OrchardFruit.Count;i++)Dot(OrchardFruit.TreeX,OrchardFruit.TreeZ(i),i==1&&chartScale>8?"Apples":"",game.AppleAvailable(i)?0x8c5134:0x8a755d);
            if(game.traderKnown)Dot(OrchardTrade.X,OrchardTrade.Z,chartScale>5?game.traderDead?"Abandoned swap":"Orchard swap":"",game.traderDead?0x70675d:0x714c85);
            var home=Point(-4,4);
            Panel(new Rect(home.x,home.y,8*chartScale,8*chartScale),Tint(0x8e9f74));
            Dot(0,-4,game.WatchRecent(game.camp)&&game.camp.watchCount>0?"Home • watch "+game.camp.watchCount:"Home",game.WatchRecent(game.camp)&&game.camp.watchCount>0?rust:moss);
            
            if(game.Destination(out float tx,out float tz)){
                var p=Point(tx,tz);if(game.ShowClinicTargetLabel)Text(p.x-39,p.y+12,80,"Clinic",15,rust,26,TextAnchor.MiddleCenter);Circle(new Rect(p.x-10,p.y-10,20,20),Tint(rust));Circle(new Rect(p.x-6,p.y-6,12,12),Tint(Gold));}
            if(game.FieldLeadDestination(out float sx,out float sz))
            {
                var p=Point(sx,sz);
                Circle(new Rect(p.x-8,p.y-8,16,16),Tint(0x173e46));
                Circle(new Rect(p.x-4,p.y-4,8,8),Tint(0x8fe2d6));
                Text(p.x-104,p.y-32,208,game.FieldLeadReady?"FIELD REPORT / SHELTER":"FIELD LEAD",13,0x215359,22,TextAnchor.MiddleCenter);
            }
            for(int i=0;i<game.marks.Count;i++)
            {
                var m=game.marks[i];var p=Point(m.x,m.z);var kind=m.Category;
                bool surveyed=game.explored.Contains(County.Zone(m.x,m.z));
                int color=kind==MapNoteKind.Plain?(surveyed?rust:Gold):surveyed?MapNoteCategory.Ink(kind):MapNoteCategory.Accent(kind);
                if(kind==MapNoteKind.Plain)Dot(m.x,m.z,m.text,color,!m.UserNamed);
                else
                {
                    // Different silhouettes, not just color: a crate, warning exclamation, or roof.
                    if(kind==MapNoteKind.Supplies){Panel(new Rect(p.x-7,p.y-6,14,12),Tint(color));Panel(new Rect(p.x-5,p.y-2,10,2),Tint(0xe7d6af));}
                    else if(kind==MapNoteKind.Risk){Panel(new Rect(p.x-2,p.y-8,4,10),Tint(color));Panel(new Rect(p.x-2,p.y+5,4,4),Tint(color));}
                    else {Panel(new Rect(p.x-7,p.y-1,14,8),Tint(color));Panel(new Rect(p.x-5,p.y-4,10,3),Tint(color));Panel(new Rect(p.x-3,p.y-7,6,3),Tint(color));}
                    Text(p.x-69,p.y+6,138,m.text,13,color,22,TextAnchor.MiddleCenter,false);
                }
                if(GUI.Button(new Rect(p.x-14,p.y-14,28,28),GUIContent.none,GUIStyle.none)){marker=i;note=m.text;noteKind=kind;knownPlacesOpen=false;}
            }
            foreach(var b in game.outposts)
            {
                Dot(b.GateX,b.GateZ,game.WatchRecent(b)&&b.watchCount>0?b.Name+" • watch "+b.watchCount:"Camp • "+b.Name,game.WatchRecent(b)&&b.watchCount>0?rust:Gold);
                foreach(var s in b.sites){var q=Point(s.X,s.Z);Panel(new Rect(q.x-3,q.y-3,6,6),Tint(s.Ready?moss:rust));}
            }
            if(game.camp.claimed)foreach(var s in game.camp.sites){
                var q=Point(s.X,s.Z);Panel(new Rect(q.x-3,q.y-3,6,6),Tint(s.Ready?moss:rust));}
            if(chartScale>6)
            {
                foreach(var v in game.camp.people)if(v.seen && v.hp>0 && v.level==0&&!v.courier.Active)Dot(v.x,v.z,v.Name,moss);
                if(game.camp.inspected)Dot(0,-6,"Pump",0x255777);
                if(game.camp.claimed)for(int i=0;i<Expedition.caches.Length;i++)
                    if(game.CacheAvailable(i))
                    {
                        var cache=Expedition.caches[i];Dot(cache.x,cache.z,chartScale>9?cache.label:"",0x795428);
                    }
                foreach(var v in game.camp.people)
                    if((v.salvageLoad>0||v.courier.HasCargo) && v.hp<=0 && v.level==0)Dot(v.x,v.z,"Lost cargo",0x9a4731);
            }
            foreach(var v in game.fleet)if(v.owned || game.Range(v.x,v.z)<14)
                Dot(v.x,v.z,v.Ruined?"Wreck":v.type==1?"SUV":"Sedan",v.owned?Gold:pencil);
            var you=Point(game.X,game.Z);
            Circle(new Rect(you.x-9,you.y-9,18,18),Tint(Ivory));
            Dot(game.X,game.Z,"YOU",rust);
            for(int i=8;i<22;i+=2)Panel(new Rect(you.x+i*game.FaceX-2,you.y-i*game.FaceZ-2,4,4),Tint(rust));
            GUI.EndGroup();
            float a=left+732;
            Text(a,115,300,Tr("SECTORS")+"    "+game.explored.Count+" / 9",20,Green);
            Text(a,153,298,game.Locality,19);
            Text(a,187,300,$"{Tr("East")} {game.X:0}    {Tr("North")} {game.Z:0}",16);
            if(Button(a,222,70,"−",false,42))ZoomChart(chartScale-2);
            if(Button(a+80,222,70,"+",false,42))ZoomChart(chartScale+2);
            if(Button(a+160,222,138,"Center",false,42))pan=new Vector2(-game.X,game.Z)*chartScale;
            if(Button(a,272,298,mapRouteShown?"Hide estimated route":"Plan known route",mapRouteShown,27,15))
            {mapRouteShown=!mapRouteShown;mapRouteDirty=true;if(!mapRouteShown)mapRoute=null;}
            if(mapRouteShown&&mapRoute!=null)
            {
                if(mapRoute.Ready)Text(a,302,302,Tr(mapRoute.Status)+" • "+Mathf.RoundToInt(mapRoute.Length)+" m",14,Green,22,localize:false);
                else Text(a,302,302,mapRoute.Status,14,Gold,22);
            }
            else Text(a,302,302,"Drag to pan. North is up.",16);
            Text(a,326,302,Tr("District noise:")+" "+Tr(game.DistrictNoiseLabel(County.Zone(game.X,game.Z))),15,game.districtNoise[County.Zone(game.X,game.Z)]>=18?Gold:Green);
            Text(a,344,300,"Recovery: "+game.RecoveryLabel(County.Zone(game.X,game.Z)),15,Green,25);
            if(Button(a,371,145,"FIELD NOTE",!knownPlacesOpen,31,15))knownPlacesOpen=false;
            if(Button(a+153,371,145,"Known places",knownPlacesOpen,31,15))
            {
                knownPlacesOpen=true;placePin=editingNote=false;GUI.FocusControl(null);
            }
            if(knownPlacesOpen)KnownPlaces(a);
            else
            {
                GUI.SetNextControlName("pinNote");
                note=GUI.TextField(new Rect(a,409,298,42),note,26,entry);
                editingNote=GUI.GetNameOfFocusedControl()=="pinNote";
                for(int i=0;i<4;i++)
                {
                    var kind=(MapNoteKind)i;float bx=a+i*75;
                    if(Button(bx,454,72,MapNoteCategory.Short(kind),noteKind==kind,30,12))noteKind=kind;
                    Panel(new Rect(bx+4,480,64,3),Tint(MapNoteCategory.Accent(kind)));
                }
                if(Button(a,489,298,placePin?"Tap map to pin • cancel":"Pin note on map",placePin,36,15))placePin=!placePin;
                if(marker>=0 && marker<game.marks.Count)
                {
                    if(Button(a,531,137,"Update",false,36))game.UpdateMapNote(marker,note,noteKind);
                    if(Button(a+152,531,146,"Remove",false,36)&&game.RemoveMapNote(marker))marker=-1;
                }
                if(marker>=0 && marker<game.marks.Count && Button(a,573,298,game.pin==marker?"Stop tracking":"Track pin",game.pin==marker,37))game.ToggleMapNote(marker);
            }
            if(game.Destination(out float gx,out float gz) && Button(a,653,298,"Find target",false,42))CenterMap(gx,gz);
            Text(a,knownPlacesOpen?717:699,304,mapRouteShown?"Route estimate, not a safety guarantee":"Red ring / target     Green / shelter",15,Green,24);

        }
        void CenterMap(float x,float z)
        {chartScale=Mathf.Max(chartScale,8);pan=new Vector2(-x,z)*chartScale;}
        void KnownPlaces(float a)
        {
            var rows=CountyMapIndex.Build(game);
            mapIndexPage=CountyMapIndex.ClampPage(mapIndexPage,rows.Count);
            int first=CountyMapIndex.First(mapIndexPage,rows.Count);
            for(int i=first;i<CountyMapIndex.End(mapIndexPage,rows.Count);i++)
            {
                var row=rows[i];float y=408+(i-first)*52;
                if(Button(a,y,298,"",false,49))CenterMap(row.X,row.Z);
                int tint=row.Kind==MapFocusKind.Note&&row.NoteKind!=MapNoteKind.Plain?MapNoteCategory.Accent(row.NoteKind):row.Kind==MapFocusKind.Objective?Gold:row.Kind is MapFocusKind.FieldLead or MapFocusKind.Courier?0x8fe2d6:Green;
                Text(a+12,y,274,Tr(row.Category)+"   •   "+Mathf.RoundToInt(game.Range(row.X,row.Z))+" m",12,tint,13,localize:false);
                Text(a+12,y+13,274,row.Title,14,Ivory,36,localize:row.Localize);
            }
            int pages=CountyMapIndex.PageCount(rows.Count);
            if(mapIndexPage>0&&Button(a,619,51,"‹",false,30,20))mapIndexPage--;
            Text(a+59,619,180,(mapIndexPage+1)+" / "+pages,15,Gold,30,TextAnchor.MiddleCenter);
            if(mapIndexPage+1<pages&&Button(a+247,619,51,"›",false,30,20))mapIndexPage++;
            // The compact helper is kept above the legend and never occupies the map itself.
            Text(a,699,298,"Choose a place to center the map.",12,Green,15);
        }
    }
}
