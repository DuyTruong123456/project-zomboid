using System;
using System.Collections.Generic;

namespace Greywood
{
    public enum Affliction { Normal, Limping, Dragging, Pinned, Ambush }
    public enum Intent { Idle, Investigate, Hunt, Search, Dead, Roam }
    public enum InfectedVariant { Classic, Bramble, Wader, Caller, WardDrifter, Listener, Shade, MireCrawler }
    [Serializable]
    public sealed partial class Infected
    {
        public int id,hp,contacts,level,raidHome;
        // Zero intentionally preserves classic appearance and behavior in older saves.
        public InfectedVariant variant;
        public float callDelay,rushTime,rushDelay;
        public bool Rushing=>variant==InfectedVariant.WardDrifter && !crawler && rushTime>0;
        public bool Calling=>variant==InfectedVariant.Caller && !crawler && callDelay>11.4f;
        public float BiteWind=>runner?.22f:brute?.54f:variant==InfectedVariant.Wader && !crawler?.67f:variant==InfectedVariant.WardDrifter?.49f:variant==InfectedVariant.MireCrawler?.46f:.36f;
        public float BiteTrigger=>variant==InfectedVariant.Wader && !crawler?1.33f:1.08f;
        public float BiteReach=>variant==InfectedVariant.Wader && !crawler?1.49f:1.24f;
        public float WakeReach=>variant==InfectedVariant.Bramble?1.9f:variant==InfectedVariant.MireCrawler?2.15f:2.6f;
        public float WildSpeed=>variant switch {InfectedVariant.Bramble=>2.33f,InfectedVariant.Wader=>.87f,InfectedVariant.Caller=>1.18f,InfectedVariant.WardDrifter=>Rushing?2.85f:.86f,InfectedVariant.Listener=>1.26f,InfectedVariant.Shade=>shadeProwl?2.65f:1.21f,_=>1.43f};
        public static Infected Wild(int id,float x,float z,InfectedVariant kind,int level=0)
        {
            var e=new Infected(id,x,z){level=level,variant=kind};
            switch(kind)
            {
                case InfectedVariant.Bramble: e.hp=50;e.injury=Affliction.Ambush;break;
                case InfectedVariant.Wader: e.hp=88;break;
                case InfectedVariant.Caller: e.hp=58;break;
                case InfectedVariant.WardDrifter: e.hp=63;break;
                case InfectedVariant.Listener: e.hp=60;break;
                case InfectedVariant.Shade: e.hp=68;break;
                case InfectedVariant.MireCrawler:e.hp=52;e.crawler=true;e.injury=Affliction.Ambush;break;
            }
            return e;
        }
        public void NormalizeVariant()
        {
            if((uint)variant>(uint)InfectedVariant.MireCrawler)variant=InfectedVariant.Classic;
            if(!(callDelay>=0 && callDelay<=12))callDelay=0;
            if(variant!=InfectedVariant.WardDrifter || !(rushTime>=0 && rushTime<=1.18f))rushTime=0;
            if(variant!=InfectedVariant.WardDrifter || !(rushDelay>=0 && rushDelay<=6.8f))rushDelay=0;
            RestoreShade();RestoreListenerOrient();
        }
        public float burning,scorch,prone,axisX,axisZ;
        [NonSerialized] public int wheels;
        public float struck,throwX,throwZ;
        // Left and right arm, left and right leg, head. Persist the injury, not physics objects.
        public int missing,zooAnimal;
        [NonSerialized] public float impulseX,impulseZ;
        [NonSerialized] public int fresh;
        public void Sever(int part)
        {
            fresh|=part & ~missing;missing|=part;
            if((part&12)!=0 && hp>0){runner=false;brute=false;crawler=true;injury=Affliction.Dragging;}
        }
        public float wind,aimX,aimZ,limp;
        public ZoneHit zone;
        public bool runner,brute,crawler,armored,firefighter,zooHealthy;
        public Affliction injury;
        public bool Hidden=>injury==Affliction.Ambush && hp>0;
        public float x,z,tx,tz,memory,cooldown,stagger,phase;
        public Intent intent;
        [NonSerialized] public float pathDelay,nx,nz,trackStride;
        [NonSerialized] public bool trackLeft;
        public Infected(int id,float x,float z,bool runner=false)
        {
            this.id=id; this.x=x; this.z=z; this.runner=runner; hp=runner?45:65;
        }
    }

    public sealed partial class Expedition
    {
        public List<Infected> enemies=new List<Infected>();
        public float health=100,bleeding,weaponDelay,damageFlash;
        public int kills,rounds=6;
        [NonSerialized] public Action<string,float,float> Sound;
        [NonSerialized] public readonly List<Block> obstacles=new List<Block>();
        public static float Distance(float x,float z,float a,float b)
            => (float)Math.Sqrt((x-a)*(x-a)+(z-b)*(z-b));
        public float Range(float x,float z)=>Distance(X,Z,x,z);
        public bool Clear(float x,float z,float a,float b,int skip=-5,bool movement=false,float padding=0)
        {
            // Slab intersection on the horizontal plane, including low cutaway walls.
            bool Hits(Block box)
            {
                float lo=0,hi=1;
                bool Axis(float delta,float start,float half)
                {
                    if(Math.Abs(delta)<.0001f) return Math.Abs(start)<=half;
                    float p=(-half-start)/delta,q=(half-start)/delta;
                    lo=Math.Max(lo,Math.Min(p,q)); hi=Math.Min(hi,Math.Max(p,q));
                    return lo<=hi;
                }
                return Axis(a-x,x-box.x,box.w*.5f+padding) && Axis(b-z,z-box.z,box.d*.5f+padding);
            }
            if(!Open && Hits(door)) return false;
            for(int i=0;i<obstacles.Count;i++)if((i<skip || i>=skip+5) && (movement || !obstacles[i].movementOnly) && Hits(obstacles[i]))return false;
            return true;
        }
        public void Noise(float x,float z,float radius,string cue)
        {
            if(camp.claimed && radius>8)
            {
                if(Distance(x,z,0,0)<18)camp.heat+=radius*.3f;
                foreach(var b in outposts)if(Distance(x,z,b.X,b.Z)<18)b.heat+=radius*.3f;
            }
            RegionalNoise(x,z,radius);Sound?.Invoke(cue,x,z);
            CrowNoise(x,z,radius);
            foreach(var e in enemies)HearCue(e,x,z,radius);
        }
        public void Attack(bool gun,float aimX=0,float aimZ=0,ZoneHit zone=ZoneHit.Torso,int aimedSide=-1,Infected aimedAt=null)
        {
            var weapon=Melee;
            if(health<=0 || weaponDelay>0 || grab>0 || pushTime>0 || (gun?Magazine<=0:Energy<weapon.cost))return;
            if(switching>0 || reloading>0)return;
            if((gun?FirearmWear:Wear)>=100){Tell("Broken • repair at a workbench");return;}
            weaponDelay=gun?FireCycle:weapon.interval;
            if(gun){if(RifleDrawn){rifleRounds--;rifleWear=Math.Min(100,rifleWear+2);}else{rounds--;pistolWear=Math.Min(100,pistolWear+1);}}else
            {
                Energy-=weapon.cost;
                if(gear[5]>0)damage[5]=Math.Min(100,damage[5]+weapon.wear);
                else clubWear=Math.Min(100,clubWear+weapon.wear);
            }
            Noise(X,Z,gun?(RifleDrawn?44:32):5,gun?(RifleDrawn?"rifle":"gun"):"swing");
            Infected victim=null;
            float nearest=gun?FireReach:weapon.reach;
            float length=Distance(0,0,aimX,aimZ);
            foreach(var e in enemies)
            {
                float r=Range(e.x,e.z);
                if(e.level!=level || e.hp<=0 || e.stair.InFlight || e.wildDeer&&length<=.001f || r>nearest || !VisualClear(X,Z,e.x,e.z))continue;
                if(length>.001f)
                {
                    float projection=((e.x-X)*aimX+(e.z-Z)*aimZ)/length;
                    float radius=e.brute?.48f:.33f;
                    if(!gun)radius+=Primary is Item.Knife or Item.Spear?.1f:.48f;
                    if(projection<=0 || r*r-projection*projection>radius*radius)continue;
                }
                nearest=r;victim=e;
            }
            if(victim==null)return;
            // A nearer actor may screen the selected limb while a swing is winding up.
            if(aimedAt!=null && aimedAt!=victim){zone=ZoneHit.Torso;aimedSide=-1;}
            if(victim.crawler && !gun && aimedSide<0)zone=ZoneHit.Head;
            else if(!gun && Primary==Item.Axe && zone==ZoneHit.Torso)zone=victim.hp<=58?ZoneHit.Head:ZoneHit.Arm;
            victim.zone=zone;
            bool finish=!gun && nearest<1.37f && victim.stagger>.48f && !victim.brute;
            int hit=gun?(RifleDrawn?104:75):weapon.power+Math.Min(12,kills);
            if(victim.armored && zone is ZoneHit.Torso or ZoneHit.Arm)hit=(int)(hit*.58f);
            victim.hp-=finish?200:zone==ZoneHit.Head?hit*5/4:zone==ZoneHit.Leg?hit*2/3:hit;
            float inv=1/Math.Max(.1f,nearest);
            victim.impulseX=(victim.x-X)*inv;victim.impulseZ=(victim.z-Z)*inv;
            if(victim.zooAnimal==0&&!victim.wildDeer)
                RecordCombatImpact(victim.id,victim.level,victim.x,victim.z,victim.impulseX,victim.impulseZ,zone,gun?CombatImpactKind.Shot:CombatImpactKind.Melee);
            if(victim.zooAnimal==0 && !victim.wildDeer && (gun || Primary==Item.Axe))
            {
                int side=aimedSide is 0 or 1?aimedSide:victim.id&1;
                // Never transfer a precise hit to the opposite limb.
                if(aimedSide>=0 && zone is ZoneHit.Arm or ZoneHit.Leg)
                    victim.Sever((zone==ZoneHit.Arm?1:4)<<side);
                else if(zone==ZoneHit.Leg)victim.Sever((victim.missing&(4<<side))==0?4<<side:8>>side);
                else if(zone==ZoneHit.Arm)victim.Sever((victim.missing&(1<<side))==0?1<<side:2>>side);
                if(!gun && zone==ZoneHit.Head && victim.hp<=0)victim.Sever(16);
            }
            victim.stagger=gun?.45f:.21f+weapon.push*.55f;
            victim.wind=0;
            if(zone==ZoneHit.Leg)victim.limp=4;
            Sound?.Invoke("hit",victim.x,victim.z);
            Displace(victim,(gun?.23f:weapon.push)*(victim.brute?.42f:1));
            if(victim.hp<=0){victim.intent=Intent.Dead;if(victim.wildDeer)WildDeerDied(victim);else kills++;RecordAmbientDeath(victim);}
        }

        // A bounded grid is shared across walkers. Only replan when a direct route is blocked.
        const int Center=County.Edge*2,Width=Center*2+1,Cells=Width*Width;
        [NonSerialized] readonly int[] queue=new int[Cells],parent=new int[Cells];
        [NonSerialized] readonly byte[] passable=new byte[Cells];
        static int Index(float x,float z)=>(int)Math.Round(x*2)+Center+Width*((int)Math.Round(z*2)+Center);
        static float GridX(int i)=>(i%Width-Center)*.5f;
        static float GridZ(int i)=>(i/Width-Center)*.5f;
        static readonly int[] Directions={1,-1,Width,-Width};
        [NonSerialized] int queued;
        bool CrawlSpace(float x,float z)
        {
            if(Math.Abs(x)>County.Edge || Math.Abs(z)>County.Edge || !Open && door.Overlaps(x,z))return false;
            foreach(var o in obstacles)if(Math.Abs(x-o.x)<o.w*.5f+.18f && Math.Abs(z-o.z)<o.d*.5f+.18f)return false;
            return true;
        }
        bool Route(Infected e,Block? proposed=null,bool avoidHeat=false,Vehicle avoidCar=null)
        {
            // Clear just the previous search footprint. A county-sized clear per enemy stalls dense rooms.
            for(int i=0;i<queued;i++)parent[queue[i]]=0;
            int start=Index(e.x,e.z),best=start,head=0,tail=1;
            float min=Distance(e.x,e.z,e.tx,e.tz);
            queue[0]=start; parent[start]=-1;
            while(head<tail && head<(proposed.HasValue?5500:2400))
            {
                int current=queue[head++];
                float r=Distance(GridX(current),GridZ(current),e.tx,e.tz);
                if(r<min) { min=r; best=current; }
                if(r<(proposed.HasValue?1.48f:.39f)) break;
                foreach(int d in Directions)
                {
                    int i=current+d;
                    if(i<0 || i>=Cells || (d==1 && i%Width==0) || (d==-1 && current%Width==0) || parent[i]!=0) continue;
                    if(passable[i]==0) passable[i]=(byte)(Free(GridX(i),GridZ(i))?1:2);
                    if(avoidHeat && (FireNear(GridX(i),GridZ(i),ResidentHeatPlan)||
                       HeatOnRoute(current==start?e.x:GridX(current),current==start?e.z:GridZ(current),GridX(i),GridZ(i),ResidentHeatRadius)))continue;
                    if(avoidCar!=null && avoidCar.Contains(GridX(i),GridZ(i),.44f))continue;
                    if(passable[i]!=1 && !(e.crawler && CrawlSpace(GridX(i),GridZ(i))) || proposed.HasValue && proposed.Value.Overlaps(GridX(i),GridZ(i))) continue;
                    queue[tail++]=i; parent[i]=current;
                }
            }
            queued=tail;
            while(best!=start && parent[best]!=start) best=parent[best];
            e.nx=GridX(best); e.nz=GridZ(best); e.pathDelay=.35f;return min<1.48f;
        }
        [NonSerialized] bool playerCrouching;
        public void Think(float dt,bool crouch)
        {
            playerCrouching=crouch;
            CrowStep(dt);AlarmStep(dt);FieldFireStep(dt);passageImpact=Math.Max(0,passageImpact-dt);
            pushTime=Math.Max(0,pushTime-dt);
            grab=Math.Max(0,grab-dt);
            damageFlash=Math.Max(0,damageFlash-dt);
            weaponDelay=Math.Max(0,weaponDelay-dt);
            foreach(var e in enemies)
            {
                FreezeBabyInfected(e);
                e.feedingRetry=Math.Max(0,e.feedingRetry-dt);
                if(!CanFeed(e))e.EndFeeding();
                if(e.stair.Active)continue;
                if(e.struck>0 && e.level==level)Knockback(e,dt);
                float range=Range(e.x,e.z);
                if(e.level!=level || e.hp<=0 || range>24) continue;
                if(e.burning>0)
                {
                    e.burning=Math.Max(0,e.burning-dt);e.scorch+=dt*9;
                    e.hp-=(int)e.scorch;e.scorch-=(int)e.scorch;
                    if(e.hp<=0){e.intent=Intent.Dead;RecordAmbientDeath(e);continue;}
                }
                if(BabyPassive(e))
                {
                    // Preserve accepted player hit/fire reactions, but no
                    // autonomous roaming, pursuit, calls, biting or sieges.
                    e.stagger=Math.Max(0,e.stagger-dt);e.prone=Math.Max(0,e.prone-dt);
                    e.cooldown=Math.Max(0,e.cooldown-dt);continue;
                }
                e.cooldown-=dt; e.stagger-=dt;e.breachInterest=Math.Max(0,e.breachInterest-dt);e.breachSwing=Math.Max(0,e.breachSwing-dt);if(e.FieldSearch)e.EnsureGaze();
                e.heardWeight=Math.Max(0,e.heardWeight-dt*.77f);
                e.TickListenerOrient(dt);
                if(e.callDelay>0)e.callDelay=Math.Max(0,e.callDelay-dt);
                if(e.rushTime>0)e.rushTime=Math.Max(0,e.rushTime-dt);
                if(e.rushDelay>0)e.rushDelay=Math.Max(0,e.rushDelay-dt);
                e.limp=Math.Max(0,e.limp-dt);
                if(e.zooAnimal!=0 && AnimalBehavior(e,dt,range))continue;
                if(e.Hidden)
                {
                    if(e.stagger<=0 && (range>e.WakeReach || !VisualClear(e.x,e.z,X,Z)))continue;
                    e.injury=Affliction.Normal;e.cooldown=1.4f;e.stagger=.53f;
                    e.intent=Intent.Hunt;e.memory=4;e.tx=X;e.tz=Z;
                    Sound?.Invoke("growl",e.x,e.z);
                }
                if(e.prone>0)
                {
                    if(driver==0 || !Car.Contains(e.x,e.z,.7f))e.prone=Math.Max(0,e.prone-dt);
                    e.wind=0;continue;
                }
                if(ShadeReaction(e,dt,range))continue;
                if(e.stagger>0){e.wind=0;continue;}
                if(driver!=0 && Siege(Car,e))continue;
                if(e.wind>0)
                {
                    e.wind=Math.Max(0,e.wind-dt);
                    if(e.wind==0)Bite(e,range);
                    continue;
                }
                float sight=driver!=0 && Car.lights?16:flashlight?11:crouch?3.5f:Night?4.2f:7.5f;
                if(Night && inside!=null && inside.Power) sight+=1.6f;
                if(e.firefighter || e.zooAnimal is 2 or 7)sight*=.65f;
                if(e.variant==InfectedVariant.Listener)sight*=.53f;
                if(e.variant==InfectedVariant.Shade&&ShadeDark)sight*=1.22f;
                if(e.FieldSearch && Raining && !Indoors && driver==0)sight*=.83f;
                float mistVision=e.FieldSearch&&level==0&&!Indoors&&driver==0?MistSight(e.x,e.z):1;
                sight*=mistVision;
                bool seen=range<sight && VisualClear(e.x,e.z,X,Z);
                if(seen && crouch && !flashlight && driver==0 && !e.SeesQuietApproach(X-e.x,Z-e.z,range))seen=false;
                if(!seen && Night && flashlight && !e.firefighter && e.variant!=InfectedVariant.Listener && range<13*(.6f+.4f*mistVision) && VisualClear(e.x,e.z,X,Z))
                {
                    float beamX=X-e.x,beamZ=Z-e.z,len=(float)Math.Sqrt(beamX*beamX+beamZ*beamZ);
                    if(len>.01f && (beamX*FaceX+beamZ*FaceZ)/len<-.25f) seen=true;
                }
                if((camp.claimed||MerchantCanBeHunted||HikerExposed) && HuntResident(e,range,seen))seen=false;
                else if(seen)
                {
                    e.listenerOrientTime=0;
                    if(e.intent!=Intent.Hunt)
                    {
                        Sound?.Invoke(e.variant==InfectedVariant.Shade?"shade":"growl",e.x,e.z);
                        if(e.variant==InfectedVariant.WardDrifter && !e.crawler && e.rushDelay<=0 && range>1.4f)
                        {e.rushTime=1.18f;e.rushDelay=6.8f;}
                    }
                    if(e.FieldSearch)e.quarry=-1;
                    e.intent=Intent.Hunt; e.tx=X; e.tz=Z; e.memory=e.ObservedMemory(5);e.ResetSweep();e.FaceCue(X-e.x,Z-e.z);
                    CallerRelay(e,range);
                    if(e.zooAnimal==1)
                        foreach(var packMate in enemies)
                        {
                            if(packMate==e || packMate.zooAnimal!=1 || packMate.level!=level || packMate.hp<=0 ||
                                packMate.intent==Intent.Hunt || Distance(e.x,e.z,packMate.x,packMate.z)>6)continue;
                            packMate.tx=X;packMate.tz=Z;packMate.intent=Intent.Investigate;packMate.memory=5;
                        }
                }
                else if(e.intent!=Intent.Idle && e.intent!=Intent.Roam)
                {
                    if(e.FieldSearch)e.quarry=0;
                    e.memory-=dt;
                    if(e.memory<=0){e.intent=Intent.Idle;e.ResetSweep();}
                    else if(e.intent==Intent.Hunt || e.intent==Intent.Investigate && e.listenerOrientTime<=0 &&
                       (Distance(e.x,e.z,e.tx,e.tz)<.45f || e.FieldSearch && e.searchStall>.96f))
                    {
                        if(e.FieldSearch)StartFieldSweep(e);
                        else e.intent=Intent.Search;
                    }
                }
                if(e.intent==Intent.Idle)NoticeBloodTrace(e,dt);
                if(TickAftermathFeeding(e,dt))continue;
                if(e.intent==Intent.Idle || e.intent==Intent.Roam)KeepProcession(e);
                if(e.intent==Intent.Idle)RainbreakShelter(e);
                if(e.intent==Intent.Idle && e.id>=1000 && e.id<2000)
                {
                    e.phase+=dt;
                    if(e.phase>3.8f)
                    {
                        e.phase=0;e.tx=e.x+2*(float)Math.Cos(e.id+minutes);e.tz=e.z+2*(float)Math.Sin(e.id+minutes);
                        e.intent=Intent.Search;e.memory=2;
                    }
                }
                if(PauseListenerForCue(e))continue;
                if(TryPassageSiege(e))continue;
                if(e.intent==Intent.Idle || e.Calling) continue;
                if(e.raidHome!=0 && !seen && e.intent!=Intent.Hunt && Base(e.raidHome) is Settlement post)
                {
                    var entry=post.house.Find(Fixture.Door);
                    if(Distance(e.x,e.z,post.GateX,post.GateZ)<1.4f)
                    {
                        if(!entry.state.open && e.brute && e.cooldown<=0&&e.raidAssignment==0)
                        {
                            e.cooldown=2.6f;
                            if(entry.state.boarded)entry.state.boarded=false;else entry.state.open=true;
                            Changed(entry);Refresh(true);Sound?.Invoke("knock",entry.X,entry.Z);
                        }
                        if(entry.state.open){e.tx=post.X;e.tz=post.Z;e.memory=30;e.intent=Intent.Investigate;}
                    }
                    if(post.house.Contains(e.x,e.z) && e.cooldown<=0)
                    {
                        e.cooldown=8;
                        if(post.stores.Take(Item.Food))Milestone("Raiders stole food at "+post.Name);
                        else if(post.water>0){post.water--;Milestone("Water lost at "+post.Name);}
                    }
                }
                if(!Open && (Home || e.id>=20000 && e.raidHome==0 || e.raidAssignment==1) && e.x>4 && Distance(e.x,e.z,4,0)<1.35f && e.cooldown<=0)
                {
                    e.cooldown=2.6f;
                    if(e.raidAssignment==1)HitShelterBarrier(camp,e.brute?22:9);
                    else if(boards>0 && e.brute) boards--;
                    else if(e.brute) { Open=true; Array.Clear(passable,0,Cells); }
                    Sound?.Invoke("knock",4,0);
                }
                if(seen && range<e.BiteTrigger)
                {
                    if(e.cooldown<=0)
                    {
                        e.wind=e.BiteWind;
                        e.aimX=(X-e.x)/Math.Max(range,.01f);e.aimZ=(Z-e.z)/Math.Max(range,.01f);
                        Sound?.Invoke("growl",e.x,e.z);
                    }
                    continue;
                }
                if((e.id>=20000 && e.raidHome==0||e.raidAssignment==1) && Open && !seen && Distance(e.x,e.z,4.6f,0)<1.25f && e.tx==4.6f)
                {
                    e.tx=0;e.tz=0;e.memory=30;e.intent=Intent.Investigate;
                }
                if((e.id>=20000 && e.raidHome==0||e.raidAssignment==1) && Math.Abs(e.x)<3.5f && Math.Abs(e.z)<3.5f && e.cooldown<=0 && !seen)
                {
                    e.cooldown=8;
                    if(locker.Take(Item.Food))Milestone("Raiders broke into food stores");
                    else if(camp.water>0){camp.water--;Milestone("Water lost in the raid");}
                }
                if(!seen && FollowFieldSweep(e,dt))continue;
                if(Distance(e.x,e.z,e.tx,e.tz)<(e.regional.Active&&e.intent==Intent.Roam?.15f:.35f)) continue;
                e.pathDelay-=dt;
                if(Clear(e.x,e.z,e.tx,e.tz,movement:true)) { e.nx=e.tx; e.nz=e.tz; }
                else if(e.pathDelay<=0) Route(e);
                float dx=e.nx-e.x,dz=e.nz-e.z;
                float step=Math.Min(1,dt*(e.zooAnimal==3?4.18f:e.zooAnimal==4?2.56f:e.zooAnimal==5?3.21f:e.zooAnimal==7?1.63f:e.armored && !e.crawler?.91f:e.runner?3.55f:e.crawler?((e.missing&12)==12?.46f:e.variant==InfectedVariant.MireCrawler?MireWaterSpeed(e):.97f):e.brute?1.14f:e.WildSpeed*e.LocalWalkingPace)/Math.Max(.01f,Distance(dx,dz,0,0)));
                if(e.injury==Affliction.Pinned)continue;
                if(e.level==0&&e.variant!=InfectedVariant.MireCrawler&&e.variant!=InfectedVariant.Wader){if(PondWet(e.x,e.z))step*=.62f;else if(PondMud(e.x,e.z))step*=.86f;else step*=InfectedFrostGrip(e); }
                if(e.injury==Affliction.Dragging)step*=.48f;
                if(e.injury==Affliction.Limping)step*=.48f+.26f*(float)Math.Sin(e.phase);
                if(e.limp>0)step*=.42f;
                if(Night)step*=1.09f;
                dx*=step; dz*=step;
                if(e.zooAnimal==0&&!e.wildDeer)SteerInfectedCrowd(e,dt,ref dx,ref dz);
                else foreach(var other in enemies)
                {
                    if(other==e || other.level!=level || other.hp<=0) continue;
                    float gap=Distance(e.x,e.z,other.x,other.z);
                    if(gap<.67f && gap>.001f)
                    {
                        dx+=(e.x-other.x)*dt*4*(.67f-gap)/gap;
                        dz+=(e.z-other.z)*dt*4*(.67f-gap)/gap;
                    }
                }
                float oldX=e.x,oldZ=e.z;
                if(e.crawler?CrawlSpace(e.x+dx,e.z):Free(e.x+dx,e.z)) e.x+=dx;
                if(e.crawler?CrawlSpace(e.x,e.z+dz):Free(e.x,e.z+dz)) e.z+=dz;
                LeaveInfectedTrack(e,oldX,oldZ);
                RegionalLocalStep(e,e.x-oldX,e.z-oldZ,dt);
                if(e.FieldSearch)e.FaceCue(e.x-oldX,e.z-oldZ);
                if(e.FieldSearch && !seen)
                {
                    float moved=Distance(e.x,e.z,oldX,oldZ);
                    e.searchStall=moved<dt*.14f?e.searchStall+dt:0;
                    if(moved>.0001f){e.attentionX=(e.x-oldX)/moved;e.attentionZ=(e.z-oldZ)/moved;}
                }
                if(e.FieldSearch && seen)e.searchStall=0;
                float prev=e.phase;
                e.phase+=dt*(e.runner?11:6);
                if(MireInWater(e) && range<14 && Distance(oldX,oldZ,e.x,e.z)>.02f && (int)(prev/3.5f)!=(int)(e.phase/3.5f))
                    Sound?.Invoke("splash",e.x,e.z);
                if(e.armored && range<14 && (int)(prev/4)!=(int)(e.phase/4))
                    Sound?.Invoke("thump",e.x,e.z);
            }
        }
    }
}
