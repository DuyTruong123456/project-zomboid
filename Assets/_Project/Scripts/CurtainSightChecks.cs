using System;
namespace Greywood
{
    public static class CurtainSightChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Curtains: "+why);}
        public static Expedition WindowScene(out Fitting window,out Fitting curtain,out Infected observer,bool ordinary=false)
        {
            var g=new Expedition{scares=false,silence=999,minutes=780,Open=true};
            if(ordinary)Need(g.EnableResidentialIdentity(),"actual ordinary versioned curtain scene");
            foreach(var h in g.parcels)
            {
                var w=h.Find(Fixture.Window);var c=h.Find(Fixture.Curtain);
                if(ordinary&&!Expedition.SalvageableCurtain(c))continue;
                if(w==null||c==null||Expedition.Distance(w.X,w.Z,c.X,c.Z)>=.31f)continue;
                g.X=w.X;g.Z=w.Z-1.25f;g.CameraX=g.X;g.CameraZ=g.Z;
                w.state.open=true;g.Refresh(true);
                float ex=w.X,ez=w.Z+1.45f;
                bool fit=h.Contains(g.X,g.Z)&&!h.Contains(ex,ez)&&
                    !g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)||b.Overlaps(ex,ez))&&g.Clear(g.X,g.Z,ex,ez);
                w.state.open=false;
                if(!fit)continue;
                g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                g.Act(w,"Open");
                Need(w.state.open&&!c.state.open,"open actual window through ordinary gameplay, default curtain shut");
                window=w;curtain=c;observer=new Infected(9947,ex,ez){gazeZ=-1};
                g.enemies.Add(observer);
                return g;
            }
            throw new Exception("No reachable authored paired curtain/window fixture");
        }
        static void BrokenGlassChecks()
        {
            var g=new Expedition{scares=false,silence=999,minutes=800,Open=true};
            Need(g.EnableResidentialIdentity(),"actual ordinary glass layout");
            Fitting window=null;
            foreach(var home in g.parcels)
            {
                var w=home.Find(Fixture.Window);
                if(w==null||w.Bounds.w<=w.Bounds.d||!ResidentialIdentity.LayoutEligible(home)||
                    !FacadeConditionPlanner.Passage(w)||home.Level!=0)continue;
                w.state.broken=true;g.X=g.CameraX=w.X;g.Z=g.CameraZ=w.Z-1.12f;g.Refresh(true);
                bool pass=Expedition.SharpWindow(w)&&home.Contains(g.X,g.Z)&&!g.obstacles.Exists(b=>b.Overlaps(w.X,w.Z-1.12f)||b.Overlaps(w.X,w.Z+1.12f))&&
                    g.Clear(w.X,w.Z-1.12f,w.X,w.Z+1.12f,movement:true,padding:.29f);
                w.state.broken=false;
                if(!pass)continue;
                window=w;break;
            }
            Need(window!=null,"real reachable ground-floor ordinary window");
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            g.Act(window,"Break");Need(Expedition.SharpWindow(window)&&!window.Solid,"actual broken sharp window remains passable");
            float before=g.health;for(int f=0;f<35&&g.Z<window.Z+.42f;f++)g.Step(.707107f,.707107f,false,true,false,.05f);
            Need(g.Z>window.Z+.35f&&g.health==before&&g.bleeding==0,"actual cautious physical crossing avoids glass injury");
            g.X=g.CameraX=window.X;g.Z=g.CameraZ=window.Z-1.12f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Energy=1;
            for(int f=0;f<30&&g.Z<window.Z+.42f;f++)g.Step(.707107f,.707107f,true,false,false,.05f);
            Need(g.Z>window.Z+.35f&&g.health<before&&g.bleeding>0&&g.legWound>0,"actual accepted sprint crossing causes minor nonbite leg wound");
            var coast=new Expedition{scares=false,silence=999,minutes=800,Open=true};Need(coast.EnableResidentialIdentity(),"actual independent coasting layout");
            var drift=coast.ByKey(window.house.id).items.Find(f=>f.id==window.id);
            coast.X=coast.CameraX=drift.X;coast.Z=coast.CameraZ=drift.Z-.97f;coast.Refresh(true);coast.Travel(0);coast.Plant();coast.enemies.Clear();coast.Act(drift,"Break");
            for(int n=0;n<4;n++){coast.Step(.707107f,.707107f,true,false,false,.05f);coast.enemies.Clear();}
            Need(coast.Z<drift.Z&&coast.health==100,"actually accelerated immediately before window, before contact");
            float last=coast.Z;coast.Step(0,0,false,false,false,.0167f);
            Need(coast.Z>drift.Z&&(coast.Z-last)/.0167f>3.35f&&coast.health<100&&coast.legWound>0&&coast.bleeding>0,"released sprint input still crosses at actual running momentum and gets one genuine cut");
            var walk=new Expedition{scares=false,silence=999,minutes=800,Open=true};Need(walk.EnableResidentialIdentity(),"actual separate normal walking layout");
            var walkWindow=walk.ByKey(window.house.id).items.Find(f=>f.id==window.id);
            walk.X=walk.CameraX=walkWindow.X;walk.Z=walk.CameraZ=walkWindow.Z-1.12f;walk.Refresh(true);walk.Travel(0);walk.Plant();walk.enemies.Clear();walk.Act(walkWindow,"Break");
            for(int n=0;n<45&&walk.Z<walkWindow.Z+.42f;n++){walk.Step(.707107f,.707107f,false,false,false,.05f);walk.enemies.Clear();}
            Need(walk.Z>walkWindow.Z+.35f&&walk.health==100&&walk.legWound==0&&walk.bleeding==0,"normal actual walking crossing stays under running momentum threshold and safe");
            float wounded=g.legWound,pausedAt=g.MealNow;float bleedAfterCut=g.bleeding;
            for(int n=0;n<30;n++){g.enemies.Clear();g.Step(0,0,false,false,false,.05f);}
            // The existing wound clock correctly increases untreated bleeding
            // wounds as game minutes pass; no *new* glass cut may occur.
            float existingWoundGrowth=(g.MealNow-pausedAt)*(.115f+.02f*Math.Min(3,bleedAfterCut)+(g.wetness>=60?.075f:0));
            Need(g.bleeding==bleedAfterCut&&g.legWound<=wounded+existingWoundGrowth+.025f,
                "stationary time permits original wound progression but never repeats crossing cuts");
            while(g.bag.Take(Item.Cloth)){}
            Need(g.ClearWindowGlass(window)=="Need one cloth"&&!window.state.glassCleared,"no cost-free clear");
            Need(g.bag.Add(Item.Cloth),"actual one cloth supply");float clearStart=g.MealNow;
            g.Act(window,Expedition.ClearWindowGlassAction);
            Need(window.state.glassCleared&&!window.Solid&&g.bag.Count(Item.Cloth)==0&&g.MealNow-clearStart>=2.99f,"actual paid safe clearing preserves passage");
            Need(!Expedition.SharpWindow(window)&&g.ClearWindowGlass(window)=="No sharp glass left","no repeated clear");
            // Reset only the disposable test's injury after verifying it,
            // then perform the same actual crossing at full sprint.
            g.health=100;g.bleeding=0;g.woundLoad=g.legWound=g.upperWound=0;
            g.X=g.CameraX=window.X;g.Z=g.CameraZ=window.Z-1.12f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Energy=1;
            for(int f=0;f<30&&g.Z<window.Z+.42f;f++)g.Step(.707107f,.707107f,true,false,false,.05f);
            Need(g.Z>window.Z+.35f&&g.health==100&&g.bleeding==0,"same physical cleared window permits safe fast crossing");
            var restored=new Expedition{residentialLayoutVersion=ResidentialIdentity.Version,scares=false};restored.changes.Add(window.state);
            Need(restored.RestoreCounty(),"actual existing saved window state compatible");
            var saved=restored.ByKey(window.house.id).items.Find(f=>f.id==window.id);
            Need(saved.state.glassCleared&&saved.state.broken&&!Expedition.SharpWindow(saved),"actual persisted clear flag");
            // Step away from the broken aperture before repair.
            g.X=g.CameraX=window.X;g.Z=g.CameraZ=window.Z+1.05f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(g.bag.Add(Item.Parts),"actual repair scrap");g.Act(window,"Repair");
            Need(!window.state.broken&&!window.state.glassCleared,"original repair resets cleared damage state");
            g.Act(window,"Break");Need(Expedition.SharpWindow(window),"actual later fresh break has new sharp glass");
            Console.WriteLine("Broken window contact: actual ordinary "+window.house.name+" fixture "+window.id+", slow and fast crossings, paid clearing, no repeated injury, save and repair/rebreak passed");
        }
        static void SalvageChecks()
        {
            var g=WindowScene(out var w,out var c,out var e,true);float t=g.MealNow;int cloth=g.bag.Count(Item.Cloth),limit=g.bag.limit;
            Need(g.CurtainScreened(g.X,g.Z,e.x,e.z)&&g.SalvageCurtain(c)=="Approach the curtain safely"&&!c.state.removed&&g.MealNow==t,"actual hostile proximity denies loss and payout");
            float ex=e.x,ez=e.z;g.enemies.Clear();g.bag.limit=g.bag.Load;
            Need(g.SalvageCurtain(c)=="Pack full"&&!c.state.removed&&g.MealNow==t,"full pack retains actual cover");g.bag.limit=limit;
            var foreign=new Expedition().ByKey(c.house.id).items.Find(f=>f.id==c.id);
            Need(g.SalvageCurtain(foreign)=="Approach the curtain safely","foreign fixture cannot produce cloth");
            g.Act(c,Expedition.SalvageCurtainAction);
            Need(c.state.removed&&c.state.spent&&g.bag.Count(Item.Cloth)==cloth+1&&g.MealNow-t>=3.99f&&w.state.open&&
                !g.CurtainScreened(g.X,g.Z,ex,ez)&&g.VisualClear(g.X,g.Z,ex,ez),"actual salvage pays time and removes actual reciprocal cover, not aperture");
            Need(g.SalvageCurtain(c)=="No salvageable curtain"&&g.bag.Count(Item.Cloth)==cloth+1,"no repeated salvage");
            var save=new Expedition{scares=false,residentialLayoutVersion=ResidentialIdentity.Version};save.changes.Add(c.state);save.changes.Add(w.state);
            Need(save.RestoreCounty(),"actual saved curtain removal and window state");
            var saved=save.ByKey(c.house.id).items.Find(f=>f.id==c.id);
            Need(saved.state.removed&&saved.state.spent&&!Expedition.SalvageableCurtain(saved),"saved curtain stays absent and cannot be reclaimed again");
            Need(!Expedition.SalvageableCurtain(g.shelter.Find(Fixture.Curtain)),"starter and protected sites untouched");
            Console.WriteLine("Curtain salvage: actual ordinary "+c.house.name+" fixture "+c.id+", paid 4 min and one cloth, lost true visual cover, full pack/unsafe/foreign/repeated denied, saved finite state passed");
        }
        public static void Run()
        {
            BrokenGlassChecks();SalvageChecks();
            var g=WindowScene(out var w,out var c,out var e);
            Need(g.Clear(g.X,g.Z,e.x,e.z)&&g.Clear(g.X,g.Z,e.x,e.z,movement:true),"closed curtain is neither physical nor acoustic obstacle");
            Need(g.CurtainScreened(g.X,g.Z,e.x,e.z)&&!g.VisualClear(g.X,g.Z,e.x,e.z)&&!g.VisualClear(e.x,e.z,g.X,g.Z),"reciprocal visual screen intersects actual aperture");
            Need(!g.VisibleAt(e.x,e.z),"player cannot reveal exterior observer through closed curtain");
            Need(!g.CurtainScreened(w.X,w.Z-1.2f,w.X+.4f,w.Z-.65f),"same-side ray is not screened");
            Need(!g.CurtainScreened(w.X+1.0f,w.Z-1.2f,w.X+1.0f,w.Z+1.2f),"ray outside actual window aperture is not assigned a curtain");
            Need(g.BeamRange(0,1,4)<1.3f,"flashlight visually stops at actual covered aperture");
            g.Think(.05f,false);Need(e.intent==Intent.Idle,"standing interior player not visually acquired through curtain");
            g.Noise(g.X,g.Z,4,"step");
            Need(e.intent==Intent.Investigate&&e.tx==g.X&&e.tz==g.Z,"actual ordinary hearing still passes open window and curtain");
            g.Act(c,"Open");Need(c.state.open&&g.VisualClear(e.x,e.z,g.X,g.Z)&&g.VisibleAt(e.x,e.z),"normal open curtain restores reciprocal visual access");
            Need(g.BeamRange(0,1,4)>2.3f,"flashlight again travels across open aperture");
            e.intent=Intent.Idle;g.Think(.05f,false);Need(e.intent==Intent.Hunt,"ordinary infected actually acquires player once opened");
            g.Act(c,"Close");Need(!c.state.open&&!g.VisualClear(e.x,e.z,g.X,g.Z),"normal close restores screen");
            float lastX=e.tx,lastZ=e.tz;g.X+=.15f;g.Think(.05f,false);
            Need(e.intent==Intent.Search&&e.sweepX==lastX&&e.sweepZ==lastZ,"already aware hunter retains last sight but cannot update concealed location");

            g=WindowScene(out w,out c,out e);g.X=e.x;g.Z=e.z;e.x=w.X;e.z=w.Z-1.25f;e.gazeZ=1;g.Refresh(true);g.Travel(0);g.Plant();
            Need(!g.VisibleAt(e.x,e.z)&&!g.VisualClear(e.x,e.z,g.X,g.Z),"outside player and inside infected mutually obscured");
            g.Think(.05f,false);Need(e.intent==Intent.Idle,"inside infected cannot visually acquire outside player");
            c.state.open=true;g.Refresh(true);g.Think(.05f,false);Need(e.intent==Intent.Hunt,"inside infected sees outside once curtain opened");

            g=WindowScene(out w,out c,out e);
            g.camp.claimed=true;var p=g.camp.people[0];p.joined=p.seen=p.team=true;p.x=g.X;p.z=g.Z;p.level=g.level;p.order=Order.Follow;
            g.X=w.X;g.Z=w.Z-4.5f;g.Refresh(true);g.Travel(0);g.Plant();
            g.Think(.05f,false);Need(e.intent==Intent.Idle,"closed curtain also hides actual resident from infected");
            c.state.open=true;g.Refresh(true);g.Think(.05f,false);
            Need(e.intent==Intent.Hunt&&e.quarry==p.id+1,"opened curtain restores real resident acquisition");
            g=WindowScene(out w,out c,out e);g.camp.claimed=true;p=g.camp.people[0];p.joined=p.seen=p.team=true;p.x=g.X;p.z=g.Z;p.level=g.level;p.order=Order.Follow;
            g.X=w.X;g.Z=w.Z-4.5f;g.Refresh(true);g.Travel(0);g.Plant();
            g.Step(0,0,false,true,false,.05f);Need(p.activity!="Intercepting"&&p.activity!="Defending","companion cannot detect concealed threat through fabric");
            c.state.open=true;g.Refresh(true);g.Step(0,0,false,true,false,.05f);
            Need(p.activity=="Intercepting"||p.activity=="Defending","companion perceives actual threat once curtain opens");

            g=WindowScene(out w,out c,out e);g.minutes=1260;g.flashlight=true;g.FaceX=0;g.FaceZ=1;
            g.Think(.05f,false);Need(e.intent==Intent.Idle,"night flashlight cannot reveal player through closed curtain");
            g.Act(c,"Open");e.intent=Intent.Idle;g.Think(.05f,false);Need(e.intent==Intent.Hunt,"night flashlight and direct sight restored when curtain opened");
            g=WindowScene(out w,out c,out e);w.state.open=false;w.state.broken=true;g.Refresh(true);
            Need(g.Clear(g.X,g.Z,e.x,e.z)&&g.CurtainScreened(g.X,g.Z,e.x,e.z),"broken glass retains the separate intact curtain");
            c.state.broken=true;g.Refresh(true);Need(g.VisualClear(g.X,g.Z,e.x,e.z),"broken curtain cannot conceal");
            c.state.broken=false;w.state.boarded=true;g.Refresh(true);
            Need(!g.Clear(g.X,g.Z,e.x,e.z)&&!g.VisualClear(g.X,g.Z,e.x,e.z),"boarded window retains original physical obstruction");
            g=WindowScene(out w,out c,out e);w.state.open=false;g.Refresh(true);
            Need(!g.Clear(g.X,g.Z,e.x,e.z)&&!g.VisualClear(g.X,g.Z,e.x,e.z),"intact closed window legacy obstruction unchanged");
            g=WindowScene(out w,out c,out e);g.level=Parcel.WardFloor;g.Refresh(true);
            Need(!g.CurtainScreened(w.X,w.Z-1,w.X,w.Z+1),"curtain cannot screen a different active floor");
            var world=new Expedition();int pairs=0;
            foreach(var h in world.parcels)foreach(var drape in h.items)if(drape.kind==Fixture.Curtain)
            {
                var window=h.items.Find(f=>f.kind==Fixture.Window&&Expedition.Distance(f.X,f.Z,drape.X,drape.Z)<.31f);
                if(window==null)continue;
                bool horizontal=window.Bounds.w>window.Bounds.d;
                float a=window.X+(horizontal?0:1),b=window.Z+(horizontal?1:0);
                world.level=h.Level;world.X=window.X-(horizontal?0:1);world.Z=window.Z-(horizontal?1:0);
                window.state.open=true;drape.state.open=false;world.Refresh(true);
                Need(world.CurtainScreened(world.X,world.Z,a,b),"closed paired screen "+window.id);
                drape.state.open=true;Need(!world.CurtainScreened(world.X,world.Z,a,b),"opened paired screen "+window.id);
                window.state.open=false;drape.state.open=false;pairs++;
            }
            Need(pairs>100,"county authored window linkage breadth");
            Console.WriteLine("Curtains: "+pairs+" linked county windows, authored parcel "+w.house.id+", actual aperture visual-only, reciprocal gaze, hearing/pathing, light, memory, open/close/broken/boarded passed");
        }
    }
}
