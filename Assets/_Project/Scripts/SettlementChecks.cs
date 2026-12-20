#if UNITY_EDITOR || !UNITY_5_3_OR_NEWER
using System;
namespace Greywood
{
    public static class SettlementChecks
    {
        static void Check(bool value,string message){if(!value)throw new Exception(message);}
        public static Expedition Outposts()
        {
            var g=new Expedition{scares=false,minutes=450};g.enemies.Clear();g.Claim();g.Claim();
            var p=g.camp.people[0];p.joined=true;p.team=true;g.locker.Add(Item.Wood,7);
            g.X=0;g.Z=12;g.Refresh(true);g.fires[1].charred=true;
            var gate=g.Candidate.Find(Fixture.Door);gate.state.open=true;g.Establish();
            Check(g.outposts.Count==0,"Open property");
            gate.state.open=false;g.Establish();g.Establish();
            var c=g.Current;
            Check(c.id==81 && g.outposts.Count==1 && g.Depot && g.Stock(Item.Wood)==0,"Separate property stores");
            g.Relocate(p);Check(p.team,"Remote transfer");
            g.Z=9;p.x=.2f;p.z=9;g.Relocate(p);
            Check(!p.team && p.homeId==81 && g.BedsUsed(c)==1 && g.BedsUsed(g.camp)==0,"Settle team");
            c.stores.Add(Item.Wood,4);
            Installation At(float x,float z)=>new Installation{worldX=x,worldZ=z,placed=true,turn=1};
            foreach(var bad in new[]{At(0,14),At(0,9),At(8,14),At(-15,14)})
            {
                g.PlaceSite(bad);Check(c.sites.Count==0 && g.Stock(Item.Wood)==4,"Unsafe placement charged");
            }
            var site=At(-6.37f,13.26f);
            string result=g.PlaceSite(site);
            Check(c.sites.Count==1 && g.Stock(Item.Wood)==2 && g.locker.Count(Item.Wood)==7,result);
            var other=At(-6.76f,13.6f);other.bay=1;
            Check(g.CheckSite(other)!="","Adjacent overlap");
            g.Assign(p,Duty.Builder);
            for(int i=0;i<1650;i++)g.Step(0,0,false,false,false,1f/30);
            Check(site.Ready && p.Gap(site.X,site.Z)<1.51f,$"Off-grid approach {p.x}, {p.z} work {site.work}");
            g.Assign(p,Duty.Farmer);g.camp.seeds=4;c.raw=4;
            g.X=80;g.Z=60;g.selectedCamp=0;g.Refresh(true);g.Advance(60);
            Check(site.growth>0 && c.raw<4 && g.camp.raw==0,"Remote growth");
            c.warning=5;g.Advance(6);
            Check(!g.Open && gate.state.open && site.hp<100,"Isolated raid");
            g.selectedCamp=81;return g;
        }
        public static void Workers()
        {
            var g=new Expedition{scares=false,minutes=430};g.enemies.Clear();g.Step(0,0,false,false,false,0);
            g.Claim();g.Claim();var c=g.camp;
            var p=c.people[0];p.joined=true;p.x=3;p.z=-6;
            g.Assign(p,Duty.Water);var filter=new Installation{kind=Facility.Filter,bay=0};
            c.sites.Add(filter);g.Refresh(true);
            void Sim(int n){for(int i=0;i<n;i++)g.Step(0,0,false,false,false,1f/30);}
            Sim(12);Check(c.raw==0 && p.x<3,"Collector must walk first");
            Sim(920);Check(c.water>=2 && filter.hp<100,"Fetch and treat "+p.x+" "+p.z+" "+c.water);
            g.Assign(p,Duty.Guard);p.x=5;p.z=0;g.X=3;g.Z=0;g.Open=true;
            g.Command(p,Order.Follow);g.X=0;Sim(120);
            Check(p.x<3 && p.Gap(g.X,g.Z)<2,"Follow through open entrance");
            g.Command(p,Order.Stay);float at=p.x;Sim(60);Check(Math.Abs(at-p.x)<.01f,"Stay");
            g.Open=false;p.x=2;g.X=6;Sim(15);g.Command(p,Order.Follow);Sim(100);
            Check(p.x<4,"Closed door");
            g.bag.Add(Item.Ammo,2);g.Open=true;g.X=2;
            g.Supply(p,Item.Ammo);g.Supply(p,Item.Ammo);
            var foe=new Infected(776,5,0);g.enemies.Add(foe);Sim(45);
            Check(p.spare==0 && p.ammo==1 && foe.hp<65,"Companion ammo");
            var fence=new Installation{kind=Facility.Fence,bay=12,rank=3};c.sites.Add(fence);
            c.warning=5;g.Advance(6);Check(fence.hp<100,"Palisade damage");
            var dry=new Installation{kind=Facility.Garden,bay=10,crop=1};
            c.sites.Add(dry);g.minutes=620;g.Advance(30);Check(dry.growth==0,"Dry growth");
            g.minutes=1050;g.Advance(20);Check(dry.growth>0,"Rain growth");
        }
        public static Expedition Run()
        {
            var g=new Expedition{scares=false};g.enemies.Clear();g.Step(0,0,false,false,false,0);
            var c=g.camp;g.Claim();Check(c.inspected && !c.claimed,"Inspection");g.Claim();Check(c.claimed,"Claim");
            g.X=-2;g.Z=-6;g.Salvage();g.Salvage();Check(g.bag.Count(Item.Wood)==5 && c.seeds==5,"Unique timber");
            var stove=new Installation{bay=1,kind=Facility.Hearth};
            g.PlaceSite(stove);Check(stove.work>0 && g.Stock(Item.Wood)==4 && g.Stock(Item.Parts)==0,"Charge");
            Check(g.CheckSite(new Installation{bay=1})!="","Overlap");
            g.Construct(stove,"Work");g.Construct(stove,"Work");
            g.X=0;g.DrawWater();g.WaterAction("Pour");Check(c.raw==4 && c.jug==0,"Jug");
            g.Process(stove);g.Advance(10);Check(c.water==0 && c.raw==2,"Boil pending");g.Advance(5);Check(c.water==2,"Boil done");
            var plot=new Installation{bay=0};g.PlaceSite(plot);
            var a=c.people[0];a.x=2;a.z=-8;g.X=2;g.Z=-7;g.Recruit(a,"Talk");g.Recruit(a,"Help");g.Recruit(a,"Follow");
            Check(a.escort,"Escort accepted");g.X=5;g.Z=0;
            void Walk(int n){for(int i=0;i<n;i++)g.Step(0,0,false,false,false,1f/30);}
            Walk(180);Check(a.joined,"Escort arrival "+a.x+","+a.z);
            g.Assign(a,Duty.Builder);Walk(15);Check(plot.work==25,"No remote hammer");Walk(1350);
            Check(plot.Ready,"Builder at "+a.x+","+a.z+" work "+plot.work);
            g.Assign(a,Duty.Farmer);Walk(510);Check(plot.crop==0 && plot.wet>0,"Plant and water");
            g.locker.Add(Item.Food,2);a.hunger=a.thirst=60;g.Advance(5);
            Check(a.hunger<30 && a.thirst<25 && c.water==1 && g.locker.Count(Item.Food)==1,"Needs");
            g.Advance(1090);Check(plot.crop<0 || plot.growth<.3f,"Harvest");
            Check(g.locker.Count(Item.Food)>=3,"Harvest deposit");
            g.X=a.x;g.Z=a.z;g.health=100;g.hunger=g.thirst=0;
            g.Command(a,Order.Follow);Check(a.team,"Party");
            var e=new Infected(777,a.x+.2f,a.z+.25f);g.enemies.Add(e);Walk(8);
            Check(e.hp<65 && a.wear>0,"Companion strike");
            g.enemies.Clear();g.Command(a,Order.Return);Walk(420);Check(!a.team,"Return "+a.x+","+a.z);
            g.Assign(a,Duty.Guard);Walk(55);Check(a.job==Duty.Guard,"Guard");
            c.warning=5;g.X=70;g.Z=70;g.Advance(10);Check(a.hp<100 && c.nextRaid>g.day,"Away defense");
            return g;
        }
    }
}
#endif
