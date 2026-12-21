using System;
using Greywood;
public static class CampusChecks
{
    static void Check(bool ok,string problem){if(!ok)throw new Exception(problem);}
    static void PoliceArmor()
    {
        var g=new Expedition{scares=false,X=8,Z=-10};
        g.Refresh(true);g.enemies.Clear();
        var e=new Infected(Parcel.PoliceOfficer,8,-7.8f){hp=132,armored=true,brute=true};
        g.enemies.Add(e);
        g.Attack(true,0,1,ZoneHit.Torso);int torso=132-e.hp;
        g.weaponDelay=0;
        g.Attack(true,0,1,ZoneHit.Head);
        Check(torso<50 && 132-torso-e.hp>=90,"Armor protects the torso but not exposed hit zones");
        g.Z=10;g.Refresh(true);
        e.hp=100;e.x=8;e.z=10.9f;e.wind=.02f;e.aimZ=-1;e.stagger=0;
        float before=g.Z;
        g.Think(.03f,false);
        Check(g.pushTime>0 && g.Z<before,"Officer shove");
        Console.WriteLine("Police officer armor and shove passed");
    }
    static void Pursuit()
    {
        var g=new Expedition{scares=false,minutes=720};
        g.enemies.Clear();g.Open=true;g.X=3.25f;g.Z=0;g.Refresh(true);
        var walker=new Infected(802,5.8f,0);
        g.enemies.Add(walker);
        g.Think(.05f,false);
        Check(walker.intent==Intent.Hunt && walker.tx==g.X,"Pursuit through an open door");
        float known=walker.tx;
        g.Open=false;g.X=2.45f;g.Refresh(true);g.Think(.05f,false);
        Check(walker.intent==Intent.Search && walker.tx==known,"Closed door preserves last known position");
        g.Open=true;g.Refresh(true);g.Think(.05f,false);
        Check(walker.intent==Intent.Hunt && walker.tx==g.X,"Pursuit reacquired when door opens");

        g.enemies.Clear();g.X=g.Z=0;g.Open=false;g.Claim();g.Claim();
        g.X=8;g.Z=-10;g.Refresh(true);
        var survivor=g.camp.people[0];survivor.escort=true;survivor.x=8;survivor.z=-8;
        walker=new Infected(803,8,-7.1f);
        g.enemies.Add(walker);
        g.Think(.05f,false);
        Check(walker.intent==Intent.Hunt && walker.tz==survivor.z && survivor.hp<100 && g.health==100,
            "Nearby escort can be targeted independently");
        float health=survivor.hp;
        walker.level=461;walker.intent=Intent.Idle;
        g.Think(.05f,false);
        Check(survivor.hp==health && walker.intent==Intent.Idle,"No cross-floor contact");
        Console.WriteLine("Pursuit respects closed doors and floors, and can target the escort");
    }
    public static void Run()
    {
        var terrain=new Expedition{scares=false};var willow=terrain.ByKey(Parcel.School);
        Check(WillowPlaygroundAppearance.TrySwing(willow,out var swing),"Willow visual grounds derive from actual swing restriction");
        Check(swing.w==3.4f&&swing.d==1.5f&&willow.grounds.Count==6&&!WillowPlaygroundAppearance.TrySwing(willow.above,out _)
            &&!WillowPlaygroundAppearance.TrySwing(terrain.ByKey(Parcel.Prison),out _),"original grounds and upstairs/prison isolation");
        terrain.X=willow.x;terrain.Z=willow.z+willow.d+4;terrain.Refresh(true);
        Check(terrain.obstacles.Exists(b=>b.x==swing.x&&b.z==swing.z&&b.w==swing.w&&b.d==swing.d),"actual school swing block still belongs to world collisions");
        for(int i=0;i<7;i++)
        {
            float x=willow.x+WillowPlaygroundAppearance.PaintX(i),z=willow.z+willow.d+WillowPlaygroundAppearance.PaintZ(i);
            Check(!terrain.obstacles.Exists(b=>b.Overlaps(x,z)),"original open middle playground route at chalk square "+i);
        }
        Console.WriteLine("Willow playground: original courtyard, swing block, open central approach and school-only visual gate passed");
        for(int id=61;id<=63;id++)
        {
            var g=new Expedition{scares=false};
            g.enemies.Clear();g.X=g.Z=0;g.Claim();g.Claim();
            var site=g.ByKey(id);var upstairs=site.above;
            var wing=id==63?site:upstairs;
            var gate=wing.items.Find(o=>o.kind==Fixture.InnerDoor && o.state.locked);
            void Use(Fitting o,string action)
            {
                g.level=o.house.Level;g.X=o.X;g.Z=o.Z-.65f;g.Refresh(true);
                g.Act(o,action);
            }
            Use(site.items.Find(o=>o.kind==Fixture.Note && o.Z<site.Divider),"Inspect");
            Check(!g.classKey && !g.guardPass,"Entry register granted access "+id);
            Use(gate,"Release");Check(gate.Solid,"Early unlock "+id);
            Check(!g.Revealed(wing,gate.X,gate.Z+1),"Visibility "+id);
            if(id!=63)
            {
                var note=site.items.Find(o=>o.kind==Fixture.Note && o.Z>site.Divider);
                Use(note,"Inspect");
                Check(id==61?g.classKey:g.guardPass,"Pass "+id);
            }
            if(id!=61)
            {
                var control=id==62?site:upstairs;
                Use(control.Find(Fixture.Computer),"Inspect");Use(gate,"Release");
                Check(gate.Solid,"Unpowered console "+id);
                var panel=control.Find(Fixture.Panel);
                var console=control.Find(Fixture.Computer);
                Use(panel,"Switch on");
                int resets=0;g.Sound=(cue,x,z)=>{if(cue=="interference")resets++;};
                if(id==62)
                {
                    g.guardPass=false;
                    Use(console,"Inspect");Check(!g.lockdownOverride,"Unlocked without access card");
                    Use(site.items.Find(o=>o.kind==Fixture.Note && o.Z>site.Divider),"Inspect");
                }
                Use(console,"Inspect");
                Check(id==62?g.lockdownOverride:g.shutterOverride,"Override "+id);
                Use(console,"Inspect");Check(resets==1,"Repeat console noise "+id);
                Use(panel,"Switch off");Use(gate,"Release");Check(gate.Solid,"Released without live power "+id);
                Use(panel,"Switch on");
            }
            Use(gate,"Release");
            Check(!gate.Solid && g.Revealed(wing,gate.X,gate.Z+1),"Blocked after release "+id);
            if(id==62)
            {
                var other=wing.items.Find(o=>o.kind==Fixture.InnerDoor && o!=gate);
                Check(other.Solid,"Independent cells");Use(other,"Release");Check(!other.Solid,"Second cell");
            }
            var p=g.camp.people[id-57];
            g.level=p.level;g.X=p.x;g.Z=p.z-.35f;g.Refresh(true);g.Travel(0);g.enemies.Clear();
            Check(g.TalkNear()==p,"Talk "+p.Name);
            g.bag.Add(Resident.Gifts[p.id]);g.Recruit(p,"Talk");g.Recruit(p,"Help");g.Recruit(p,"Follow");
            Check(p.escort,"Recruit "+p.Name);
            if(id!=63)
            {
                var stair=wing.Find(Fixture.Stairs);
                g.X=stair.X;g.Z=stair.Z;g.Refresh(true);
                Check(p.Gap(g.X,g.Z)>=3.5f,"Escort starts away from stairs "+id);
                g.Act(stair,"Descend");
                Check(g.level==wing.Level && g.climb==0 && g.notice.Contains(p.Name),"Prevent stranding "+id);
                for(int j=0;j<450;j++)g.Step(0,0,false,false,false,1f/30);
                Check(p.Gap(g.X,g.Z)<3.5f,$"Stairs {id} {p.x} {p.z}");
                g.Act(stair,"Descend");Check(p.level==0 && g.level==0,"Descend "+id);
            }
            // Start the final hand-off at the claimed entrance, not in its interior.
            var home=g.Base(p.homeId);
            g.level=0;g.X=home.GateX;g.Z=home.GateZ;
            p.x=g.X;p.z=g.Z;p.level=0;
            g.Refresh(true);g.Travel(0);
            for(int j=0;j<90;j++)g.Step(0,0,false,false,false,1f/30);
            Check(p.joined && !p.escort,"Registered rescue "+id);
            Console.WriteLine(site.name+" access and rescue passed");
        }
        CampusRoute.Run();
        CampusRoute.Run(true);
        Pursuit();
        PoliceArmor();
        ExpansionChecks.Run();
        var fight=new Expedition{X=8,Z=10};
        fight.Refresh(true);fight.enemies.Clear();
        var e=new Infected(121,8,12);fight.enemies.Add(e);fight.Attack(true,0,1,ZoneHit.Leg);
        Check(e.crawler && e.missing==8 && e.hp>0,"Leg loss");
        fight.weaponDelay=0;fight.Attack(true,0,1,ZoneHit.Arm);
        Check(e.missing==10 && e.hp<=0 && fight.kills==1,"Multiple injuries");
    }
}
