using System;
using System.Collections.Generic;
using Greywood;

// A driver for the real movement and fixture APIs; only the initial spawn is placed.
static class CampusRoute
{
    const float Cell=.25f, Step=1f/60;
    const int Half=County.Edge*4, Size=Half*2+1;
    static int Index(float x,float z)=>(Math.Clamp((int)Math.Round(x*4)+Half,0,Size-1))*Size+
        Math.Clamp((int)Math.Round(z*4)+Half,0,Size-1);
    static (float x,float z) Point(int i)=>((i/Size-Half)*Cell,(i%Size-Half)*Cell);
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    sealed class Grid
    {
        readonly bool[] walls=new bool[Size*Size];
        public Grid(IEnumerable<Block> blocks=null){if(blocks!=null)Add(blocks);}
        public void Add(IEnumerable<Block> blocks)
        {
            foreach(var b in blocks)
            {
                float dx=b.w*.5f+.35f,dz=b.d*.5f+.35f;
                int loX=Math.Max(0,(int)Math.Ceiling((b.x-dx)*4)+Half),hiX=Math.Min(Size-1,(int)Math.Floor((b.x+dx)*4)+Half);
                int loZ=Math.Max(0,(int)Math.Ceiling((b.z-dz)*4)+Half),hiZ=Math.Min(Size-1,(int)Math.Floor((b.z+dz)*4)+Half);
                for(int x=loX;x<=hiX;x++)for(int z=loZ;z<=hiZ;z++)walls[x*Size+z]=true;
            }
        }
        public List<int> Find(float x,float z,Func<float,float,bool> goal,string stage)
        {
            int start=Index(x,z);
            var from=new byte[walls.Length];
            var queue=new Queue<int>();queue.Enqueue(start);from[start]=5;
            int[] delta={Size,-Size,1,-1};
            void Add(int i,int dir){if(!walls[i] && from[i]==0){from[i]=(byte)(dir+1);queue.Enqueue(i);}}
            while(queue.Count!=0)
            {
                int i=queue.Dequeue();var p=Point(i);
                if(goal(p.x,p.z))
                {
                    var steps=new List<int>();
                    for(;i!=start;i-=delta[from[i]-1])steps.Add(i);
                    steps.Reverse();
                    return steps;
                }
                if(i/Size<Size-1)Add(i+Size,0);
                if(i/Size>0)Add(i-Size,1);
                if(i%Size<Size-1)Add(i+1,2);
                if(i%Size>0)Add(i-1,3);
            }
            throw new Exception("No walking route to "+stage+" from "+x+", "+z);
        }
    }
    static Grid Exterior()
    {
        var model=new Expedition{Open=true,scares=false};
        var grid=new Grid();
        foreach(var h in model.parcels){model.X=h.x;model.Z=h.z;model.Refresh(true);grid.Add(model.obstacles);}
        return grid;
    }
    static void Walk(Expedition g,List<int> route,string label,Resident escort=null,Action afterStep=null)
    {
        float maxGap=0;
        for(int i=0;i<route.Count;i++)
        {
            // Combine collinear points, stopping before corners.
            while(i>0 && i+1<route.Count && route[i+1]-route[i]==route[i]-route[i-1])i++;
            var p=Point(route[i]);
            int frames=0, budget=180+(int)(g.Range(p.x,p.z)*35);
            while(g.Range(p.x,p.z)>.085f && frames++<budget)
            {
                float dx=p.x-g.X,dz=p.z-g.Z;
                float scale=Math.Min(4.6f,1/g.Range(p.x,p.z))*.707107f;
                g.Step((dx+dz)*scale,(dz-dx)*scale,false,false,false,Step);
                afterStep?.Invoke();
                if(escort!=null)maxGap=Math.Max(maxGap,escort.Gap(g.X,g.Z));
            }
            Check(g.Range(p.x,p.z)<.13f,$"{label}: player stuck at {g.X:F2},{g.Z:F2} aiming at {p.x},{p.z}");
        }
        if(escort!=null)Check(maxGap<17,$"{label}: lost {escort.Name}, gap {maxGap:F2}");
    }
    public static void Run(bool activeInfected=false)
    {
        var outside=Exterior();
        foreach(int id in new[]{Parcel.School,Parcel.Prison,Parcel.Mall,Parcel.Police,Parcel.FireStation})
        {
            var g=new Expedition{scares=activeInfected,silence=1000,minutes=710,fate=61426};
            bool morgan=id==Parcel.School&&!activeInfected;
            if(morgan){Check(g.ChooseOrigin(SurvivorOrigin.Morgan),"Morgan original start");Check(g.TrackPersonalStory(),"Morgan tracks personal story");}
            g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);
            g.Claim();g.Claim();g.Open=true;
            Check(g.camp.claimed,"Claimed shelter");
            var campus=g.ByKey(id);var upper=campus.above;
            var door=campus.Find(Fixture.Door);
            g.X=door.X;g.Z=door.Z-1.5f;g.Refresh(true);g.Travel(0);
            string label=campus.name;
            Resident rescue=null;
            int shots=0;
            var pursuers=new HashSet<int>();
            if(activeInfected){g.bag.Add(Item.Ammo,18);g.Draw(Expedition.Sidearm);}
            void CombatStep()
            {
                if(!activeInfected)return;
                g.Hands(Step);
                Infected target=null;float best=8;
                foreach(var e in g.enemies)
                {
                    if(e.level!=g.level || e.hp<=0 || e.Hidden || e.intent!=Intent.Hunt)continue;
                    pursuers.Add(e.id);
                    float range=g.Range(e.x,e.z);
                    if(range<best && g.Clear(g.X,g.Z,e.x,e.z)){target=e;best=range;}
                }
                if(target==null)return;
                if(g.rounds==0){g.StartReload();return;}
                if(!g.pistolDrawn)return;
                int before=g.rounds;
                g.Attack(true,target.x-g.X,target.z-g.Z,ZoneHit.Torso);
                shots+=before-g.rounds;
            }
            void Idle(int frames){for(int i=0;i<frames;i++){g.Step(0,0,false,false,false,Step);CombatStep();}}
            bool ClearWalls(Parcel h,float x,float z,float a,float b)
            {
                foreach(var wall in h.walls)
                    for(int k=1;k<9;k++)
                        if(Math.Abs(x+(a-x)*k*.1f-wall.x)<wall.w*.5f && Math.Abs(z+(b-z)*k*.1f-wall.z)<wall.d*.5f)return false;
                return true;
            }
            void To(float x,float z,Func<float,float,bool> eligible,float reach=1.22f,string stepName=null)
            {
                g.Refresh(true);
                var grid=new Grid(g.obstacles);
                Walk(g,grid.Find(g.X,g.Z,(a,b)=>Expedition.Distance(x,z,a,b)<reach && eligible(a,b),stepName??label),stepName??label,rescue,CombatStep);
            }
            void Use(Fitting o,string action,bool enter=true)
            {
                To(o.X,o.Z,(x,z)=>(!enter || o.house.Contains(x,z) && o.house.Sight(x,z,o.X,o.Z)) &&
                    (o.Passage || ClearWalls(o.house,x,z,o.X,o.Z)),stepName:label+" "+action+" "+o.Title);
                g.Act(o,action);
            }
            void Stairs(Parcel floor,string action)
            {
                var o=floor.Find(Fixture.Stairs);
                Use(o,action);
                if(rescue!=null && g.climb==0){Idle(180);g.Act(o,action);}
                Check(g.climb>0,label+" "+action+": "+g.notice);
                Idle(90);
                if(rescue!=null)Check(rescue.level==g.level,label+" "+rescue.Name+" missed stairs");
            }
            Use(door,"Open",false);Check(!door.Solid,label+" entrance");
            if(id==Parcel.FireStation)
            {
                Use(campus.Find(Fixture.Note),"Inspect");
                Check(g.fireCrewCall && g.fires.Exists(f=>f.building==Parcel.FireStation && f.Active),label+" smoke incident");
                var bay=campus.items.Find(o=>o.label==Parcel.BayShutter);
                Use(bay,"Open");Check(!bay.Solid,label+" bay opens");
                Use(campus.Find(Fixture.Panel),"Switch on");
                Use(campus.items.Find(o=>o.label==Parcel.WaterManifold),"Charge water main");
                Check(g.fireWaterOnline && !g.fires.Exists(f=>f.building==Parcel.FireStation && f.Active),label+" suppression");
            }
            else if(id==Parcel.Police)
            {
                Use(campus.Find(Fixture.Note),"Inspect");Check(g.dispatchAccess,label+" credential");
            }
            else if(id!=Parcel.Mall)
            {
                var note=campus.items.Find(o=>o.kind==Fixture.Note && o.Z>campus.Divider);
                var room=campus.items.Find(o=>o.kind==Fixture.InnerDoor && Math.Sign(o.X-campus.x)==Math.Sign(note.X-campus.x));
                Use(room,"Open");Use(note,"Inspect");
                Check(id==Parcel.School?g.classKey:g.guardPass,label+" credential");
            }
            if(id==Parcel.Prison)
            {
                Use(campus.Find(Fixture.Panel),"Switch on");Use(campus.Find(Fixture.InnerDoor),"Open");
                Use(campus.Find(Fixture.Computer),"Inspect");Check(g.lockdownOverride,label+" authorization");
            }
            Stairs(campus,"Climb");
            if(id==Parcel.Police)
            {
                Use(upper.Find(Fixture.Panel),"Switch on");Use(upper.Find(Fixture.Computer),"Inspect");
                Check(g.detentionOverride,label+" authorized");
                Use(upper.Find(Fixture.Radio),"Broadcast");Check(g.dispatchBroadcast && g.marks.Count==1,label+" broadcast");
            }
            if(id==Parcel.Mall)
            {
                Use(upper.Find(Fixture.Panel),"Switch on");Use(upper.Find(Fixture.InnerDoor),"Open");
                Use(upper.Find(Fixture.Computer),"Inspect");Check(g.shutterOverride,label+" reset");
                Stairs(upper,"Descend");
            }
            var wing=id==Parcel.Mall?campus:upper;
            var gate=wing.items.Find(o=>o.kind==Fixture.InnerDoor && o.state.locked);
            if(activeInfected && id!=Parcel.Prison && id!=Parcel.Police && id!=Parcel.FireStation)
            {
                var sleeper=g.enemies.Find(e=>e.id==9000+wing.id*10);
                Check(sleeper!=null && sleeper.Hidden && wing.Room(sleeper.x,sleeper.z)==(id==Parcel.School?1:2),
                    label+" ambush belongs in the rescue wing");
                Check(!g.Revealed(wing,sleeper.x,sleeper.z),label+" ambush visible before release");
            }
            Use(gate,"Release");Check(!gate.Solid,label+" gated room");
            if(morgan)
            {
                g.Progress();Check(g.PersonalStoryStage==2,"Morgan has reached the actual key and released the classroom");
                var desk=upper.items.Find(o=>o.label=="Student desk");
                To(desk.X,desk.Z,(x,z)=>upper.Room(x,z)==1&&upper.Contains(x,z),1.5f);
                if(!desk.state.open&&System.Linq.Enumerable.Contains(desk.Actions(g),"Open"))Use(desk,"Open");
                Use(desk,"Search");Idle(220);g.Progress();
                Check(desk.state.searched&&g.PersonalStoryStage==3,"Morgan walked to and searched the physical student desk");
            }
            var p=g.camp.people[id==Parcel.FireStation?8:id==Parcel.Police?7:id-57];
            To(p.x,p.z,(x,z)=>wing.Contains(x,z)&&wing.Sight(x,z,p.x,p.z)&&ClearWalls(wing,x,z,p.x,p.z)&&(!morgan||g.Clear(x,z,p.x,p.z)),1.9f);
            Check(g.TalkNear()==p,label+" converse");
            Check(g.bag.Add(Resident.Gifts[p.id]),label+" pack");
            g.Recruit(p,"Talk");g.Recruit(p,"Help");
            for(int i=0;i<8 && g.Combat;i++)Idle(30);
            g.Recruit(p,"Follow");
            Check(p.escort,label+" recruit");rescue=p;
            if(id!=Parcel.Mall)Stairs(upper,"Descend");
            float exitZ=door.Z-1.65f;
            To(door.X,exitZ,(x,z)=>z<door.Z-.7f,.2f);
            Idle(130);
            Check(!campus.Contains(p.x,p.z),label+" escort through main door");
            var home=g.Base(p.homeId);
            Walk(g,outside.Find(g.X,g.Z,(x,z)=>Expedition.Distance(x,z,home.GateX,home.GateZ)<.35f,label+" to shelter"),label+" to shelter",p,CombatStep);
            Idle(140);
            Check(p.joined && !p.escort,label+" rescue arrived");
            if(id==Parcel.School&&!activeInfected)
            {
                if(!g.ReadingCornerActive)
                {
                    To(p.x,p.z,(x,z)=>true,1.4f,"Maya's actual safehouse meeting");
                    Idle(25);g.Progress();
                }
                Check(g.ReadingCornerActive,"Maya's request revealed only after the full physical school rescue and safe meeting");
            }
            if(id==Parcel.Mall&&!activeInfected)
            {
                for(int attempt=0;attempt<5&&!g.IrisAuditActive;attempt++)
                {
                    To(p.x,p.z,(x,z)=>true,1.0f,"Iris's actual safehouse meeting");
                    g.Progress();if(!g.IrisAuditActive)Idle(12);
                }
                Check(g.IrisAuditActive,"Iris's finite cache request opens only after full physical mall rescue and safe meeting");
            }
            if(id==Parcel.Prison&&!activeInfected)
            {
                if(!g.PrisonReviewActive)
                {
                    To(p.x,p.z,(x,z)=>true,1.4f,"Owen's actual safehouse meeting");
                    Idle(25);g.Progress();
                }
                Check(g.PrisonReviewActive,"Owen's prison review opens only after full physical prison rescue and safe meeting");
            }
            if(id==Parcel.FireStation&&!activeInfected)
            {
                if(!g.ResponseEngineActive)
                {
                    To(p.x,p.z,(x,z)=>true,1.4f,"Mateo's actual safehouse meeting");
                    Idle(25);g.Progress();
                }
                Check(g.ResponseEngineActive,"Mateo's fire-engine request revealed only after the full physical station rescue and safe meeting");
            }
            if(morgan)
            {
                To(0,0,(x,z)=>true,.3f,"Morgan returns inside the shelter");
                int points=g.MissionSkillPoints;
                Check(g.FilePersonalStory()&&g.PersonalStoryCompleted&&g.MissionSkillPoints==points+3&&!g.FilePersonalStory(),"Morgan walked back and filed the actual school report once");
                Console.WriteLine("Morgan personal story: full physical campus route, real search and home report passed");
            }
            if(activeInfected)
            {
                int authored=g.enemies.FindAll(e=>id==Parcel.FireStation?e.id==Parcel.BurnedFirefighter:id==Parcel.Police?e.id is Parcel.PoliceOfficer or Parcel.PolicePrisoner:e.id/10==900+id || e.id/10==1300+id).Count;
                Console.WriteLine($"{label}: {authored} campus infected, pursuers: {pursuers.Count}, {shots} shots, {p.Name} rescued ({p.hp:F0} health)");
                Check(authored>0 && pursuers.Count>0 && shots>0,label+" lacked an active campus encounter");
            }
            else Console.WriteLine($"{label}: full walk from entrance to safehouse with {p.Name}, no waypoint relocation");
        }
    }
}
