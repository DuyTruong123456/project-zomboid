using System;
namespace Greywood
{
    public static class ResidentRainRestChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Resident rain rest: "+why);}
        public static Expedition ExposedBunk()
        {
            var g=new Expedition{X=1,Z=0,CameraX=1,CameraZ=0,minutes=450,Open=true,scares=false,silence=999};
            g.camp.claimed=true;g.camp.nextRaid=99;g.camp.sites.Add(new Installation{kind=Facility.Bunk,bay=0});
            var p=g.camp.people[0];p.joined=p.seen=true;p.job=Duty.Rest;p.x=-4.55f;p.z=-7;p.level=0;
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(g.Raining&&!g.shelter.Contains(p.x,p.z)&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"real rain and valid exposed outdoor bunk position");
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        static void AdvanceWalk(Expedition g,Resident p,int frames)
        {
            for(int i=0;i<frames;i++)
            {
                float x=p.x,z=p.z;Tick(g);
                Need(p.Gap(x,z)<.25f,"off-duty resident moves physically without teleport");
                Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"off-duty route respects real solid geometry");
            }
        }
        public static Expedition ExposedColdBunk()
        {
            var g=ExposedBunk();g.day=CountySeasonChecks.FrostDay();g.minutes=325;
            Need(!g.Raining&&g.ColdRestWeather,"actual dry cold dawn at original exposed bunk");
            return g;
        }
        public static float DryWarmInterval(Expedition g)
        {
            for(int m=610;m<1080;m+=150)
                if(!WeatherCalendar.Raining(g.day,m,g.CalendarOffset)&&!WeatherCalendar.Raining(g.day,m+70,g.CalendarOffset))return m;
            throw new Exception("Resident cold rest: expected dry daytime interval");
        }
        public static void ColdRestChecks()
        {
            var g=ExposedColdBunk();var p=g.camp.people[0];var bunk=g.camp.sites[0];int food=g.locker.Count(Item.Food);
            AdvanceWalk(g,p,450);
            Need(g.ColdRestWeather&&!g.Raining&&g.shelter.Contains(p.x,p.z)&&p.activity=="Sheltering from cold"&&p.job==Duty.Rest,"actual off-duty neighbor physically retreats from dry winter cold");
            Need(g.locker.Count(Item.Food)==food&&bunk.Ready,"no free heat, resource or job changes");
            Need(ResidentShelterPoseAppearance.Look(g,p,false)==ResidentShelterPose.ColdHuddle&&
                ResidentShelterPoseAppearance.Look(g,p,true)==ResidentShelterPose.Standing,"actual arrived cold resident pose and real-motion suppression");
            p.hurt=.2f;Need(ResidentShelterPoseAppearance.Look(g,p,false)==ResidentShelterPose.Standing,"real injury beats gesture");p.hurt=0;
            p.activity="Seeking shelter from cold";Need(ResidentShelterPoseAppearance.Look(g,p,false)==ResidentShelterPose.Standing,"seeking route never takes rest gesture");
            p.activity="Sheltering from cold";
            g.minutes=DryWarmInterval(g);AdvanceWalk(g,p,450);
            Need(!g.ColdRestWeather&&!g.Raining&&!g.shelter.Contains(p.x,p.z)&&p.Gap(bunk.X,bunk.Z)<1.51f,"actual daytime return to original safe bunk");
            g=ExposedColdBunk();p=g.camp.people[0];g.Open=false;g.Refresh(true);AdvanceWalk(g,p,180);
            Need(!p.rainRestGoal&&!g.shelter.Contains(p.x,p.z),"closed real door prevents cold shelter route");
            g=ExposedColdBunk();p=g.camp.people[0];p.team=true;p.order=Order.Stay;float x=p.x,z=p.z;AdvanceWalk(g,p,80);
            Need(p.order==Order.Stay&&p.Gap(x,z)<.01f&&!p.rainRestGoal,"explicit companion order unchanged");
            g=ExposedColdBunk();p=g.camp.people[0];p.job=Duty.Guard;AdvanceWalk(g,p,60);
            Need(p.job==Duty.Guard&&p.activity=="Front patrol"&&!p.rainRestGoal,"guard retains physical duty under cold");
            Console.WriteLine("Resident cold rest: actual dry winter roof seeking, daytime return, closed entrance and guarded duties passed");
        }
        public static void Run()
        {
            ColdRestChecks();
            var g=ExposedBunk();var p=g.camp.people[0];var bunk=g.camp.sites[0];
            int food=g.locker.Count(Item.Food);float oldX=p.x,oldZ=p.z;
            AdvanceWalk(g,p,450);
            Need(g.Raining&&g.shelter.Contains(p.x,p.z)&&p.activity=="Sheltering from rain"&&p.job==Duty.Rest,"idle resident physically chooses actual roof instead of exposed daybed");
            Need(p.Gap(oldX,oldZ)>5&&g.locker.Count(Item.Food)==food&&bunk.Ready,"no invented cover, job changes, or resource consumption");
            Need(ResidentShelterPoseAppearance.Look(g,p,false)==ResidentShelterPose.RainRest,"real arrived rain gesture");
            p.task=1;Need(ResidentShelterPoseAppearance.Look(g,p,false)==ResidentShelterPose.Standing,"actual work beats weather gesture");p.task=0;
            float x=p.x,z=p.z;AdvanceWalk(g,p,40);Need(p.Gap(x,z)<.001f,"settled under cover without oscillation");
            g.minutes=600;Need(!g.Raining,"dry weather resumes");
            AdvanceWalk(g,p,450);
            Need(!g.shelter.Contains(p.x,p.z)&&p.Gap(bunk.X,bunk.Z)<1.51f&&p.job==Duty.Rest,"ordinary dry-time bunk behavior returns");

            g=ExposedBunk();p=g.camp.people[0];p.fatigue=88;AdvanceWalk(g,p,450);
            Need(g.shelter.Contains(p.x,p.z)&&p.resting&&p.job==Duty.Rest,"off-duty fatigue recovery can rest under a real roof");
            g=ExposedBunk();p=g.camp.people[0];var second=g.camp.people[1];second.joined=second.seen=true;second.job=Duty.Rest;second.x=-4.55f;second.z=-5.95f;
            Need(!g.obstacles.Exists(b=>b.Overlaps(second.x,second.z)),"second idle member has actual free exterior start");
            for(int i=0;i<500;i++)
            {
                float ax=p.x,az=p.z,bx=second.x,bz=second.z;Tick(g);
                Need(p.Gap(ax,az)<.35f&&second.Gap(bx,bz)<.35f,"two residents walk, never teleport");
                Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(second.x,second.z)),"two roof routes respect geometry");
            }
            Need(g.shelter.Contains(p.x,p.z)&&g.shelter.Contains(second.x,second.z)&&p.Gap(second.x,second.z)>.7f,"idle group chooses distinct actual shelter positions");
            g=ExposedBunk();p=g.camp.people[0];g.Open=false;g.Refresh(true);
            AdvanceWalk(g,p,180);
            Need(!g.shelter.Contains(p.x,p.z)&&p.Gap(g.camp.sites[0].X,g.camp.sites[0].Z)<1.6f&&!p.rainRestGoal,"closed door is not ignored");
            g.Open=true;g.Refresh(true);AdvanceWalk(g,p,450);
            Need(g.shelter.Contains(p.x,p.z)&&p.activity=="Sheltering from rain","opening real entrance allows the pending shelter choice");

            g=ExposedBunk();p=g.camp.people[0];p.team=true;p.order=Order.Stay;x=p.x;z=p.z;
            AdvanceWalk(g,p,80);Need(p.order==Order.Stay&&p.Gap(x,z)<.01f&&!p.rainRestGoal,"explicit team Stay remains unchanged");
            g=ExposedBunk();p=g.camp.people[0];p.job=Duty.Farmer;
            AdvanceWalk(g,p,60);Need(p.job==Duty.Farmer&&!p.rainRestGoal&&p.activity!="Seeking shelter from rain","actively assigned worker not overridden");
            g=ExposedBunk();p=g.camp.people[0];p.job=Duty.Guard;x=p.x;z=p.z;
            AdvanceWalk(g,p,60);Need(p.job==Duty.Guard&&!p.rainRestGoal&&p.activity=="Front patrol"&&p.Gap(x,z)>.1f,"guard continues real patrol");
            g=ExposedBunk();p=g.camp.people[0];p.hp=45;p.bleedRate=.3f;p.woundSeverity=55;
            g.camp.sites.Add(new Installation{kind=Facility.Infirmary,bay=1});
            g.camp.water=2;g.locker.Add(Item.Bandage,2);
            var medic=g.camp.people[1];medic.joined=medic.seen=true;medic.job=Duty.Medic;medic.x=-8.5f;medic.z=-5.5f;
            g.Refresh(true);Tick(g);Need(p.activity is "Seeking aid station" or "Waiting for medic","actual medical triage remains ahead of weather preference");
            Need(!p.rainRestGoal,"urgent care not replaced by weather behavior");

            // Real second settlement with an actual accessible doorway and exposed bunk.
            g=new Expedition{X=0,Z=12,CameraX=0,CameraZ=12,minutes=450,Open=true,scares=false,silence=999};
            g.camp.claimed=true;g.camp.nextRaid=99;g.fires[1].charred=true;g.Refresh(true);g.Travel(0);g.enemies.Clear();
            var house=g.Candidate;Need(house!=null&&house.id==81,"actual wood lot property fixture");
            var gate=house.Find(Fixture.Door);gate.state.open=false;
            g.Establish();g.Establish();Need(g.outposts.Count==1,"ordinary settlement claim");
            var post=g.outposts[0];post.nextRaid=99;
            post.sites.Add(new Installation{kind=Facility.Bunk,bay=0,placed=true,worldX=-6.37f,worldZ=13.26f});
            gate.state.open=true;p=g.camp.people[0];p.joined=p.seen=true;p.homeId=post.id;p.job=Duty.Rest;p.x=-7.74f;p.z=13.26f;
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z))&&!house.Contains(p.x,p.z),"actual free outpost exterior near exposed bunk");
            AdvanceWalk(g,p,450);Need(house.Contains(p.x,p.z)&&p.homeId==post.id&&p.activity=="Sheltering from rain","outpost resident reaches its own real roof through its entrance");
            Console.WriteLine("Resident rain rest: actual outdoor bunk vs open/closed shelter and outpost, dry return, no resources, explicit orders and medical priority passed");
        }
    }
}
