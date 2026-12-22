using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class BathWaterChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Bathwater: "+why);}
        public static void Stand(Expedition g,Fitting o)
        {
            for(float radius=.65f;radius<=1.91f;radius+=.2f)for(int i=0;i<32;i++)
            {
                float a=i*(float)Math.PI/16,x=o.X+radius*(float)Math.Cos(a),z=o.Z+radius*(float)Math.Sin(a);
                g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();
                if(g.inside==o.house&&!g.obstacles.Exists(b=>b.Overlaps(x,z))&&o.house.Sight(x,z,o.X,o.Z))return;
            }
            throw new Exception("Bathwater: actual fixture approach missing "+o.id);
        }
        public static Expedition OakBath(out Fitting bath)
        {
            var g=new Expedition{scares=false,silence=999,minutes=600};g.enemies.Clear();
            bath=g.ByKey(21).Find(Fixture.Bath);
            Need(bath!=null&&bath.id==2127&&BathWater.Capacity(bath)==3,"actual Oak townhouse ordinary basin");
            Stand(g,bath);g.enemies.Clear();return g;
        }
        static bool Offers(Fitting o,Expedition g)
        {foreach(string action in o.Actions(g))if(action=="Recover bathwater")return true;return false;}
        public static void LimitedTapChecks()
        {
            var g=new Expedition{scares=false,silence=999,minutes=600,finiteResidentialTaps=true};g.enemies.Clear();
            var home=g.ByKey(21);var tap=home.Find(Fixture.Sink);Need(tap!=null&&g.RestrictedResidentialTap(tap),"actual ordinary eligible tap");
            Stand(g,tap);g.enemies.Clear();g.pump=true;tap.state.on=true;
            int available=tap.state.stock,water=g.bag.Count(Item.Water);
            Need(available>0&&g.WaterTapCanFill(tap),"actual original cistern remains available");
            for(int i=0;i<available;i++)g.Act(tap,"Fill");
            Need(tap.state.stock==0&&g.bag.Count(Item.Water)==water+available&&!g.WaterTapCanFill(tap),"actual finite stock is consumed even after pump restored");
            Need(!BasinFlowAppearance.Flowing(tap,g),"dry optional residential tap has no phantom flow");
            foreach(var action in tap.Actions(g))Need(action!="Fill","dry tap no longer offers collection");
            g.Act(tap,"Fill");Need(g.bag.Count(Item.Water)==water+available&&tap.state.stock==0,"direct repeated action cannot grant free water");
            g.Advance(30);Need(!g.WaterTapCanFill(tap),"time never refills the abandoned tap");
            Need(g.WaterTapCanFill(g.shelter.Find(Fixture.Sink))&&!g.RestrictedResidentialTap(g.shelter.Find(Fixture.Sink)),"actual starting shelter unchanged");
            var protectedTap=g.ByKey(Parcel.Mercy).Find(Fixture.Sink);
            if(protectedTap!=null)Need(!g.RestrictedResidentialTap(protectedTap),"authored medical site unchanged");
            g.finiteResidentialTaps=false;
            Need(g.WaterTapCanFill(tap),"legacy and standard expeditions retain original pump behavior");
            Need(BasinFlowAppearance.Flowing(tap,g),"actual original running-water appearance restored under default policy");
            g.Act(tap,"Fill");Need(g.bag.Count(Item.Water)==water+available+1,"actual ordinary default post-pump fill preserved");
            Console.WriteLine("Finite home taps: actual Oak residence paid finite cistern, direct exhaustion, untouched shelter and default pump restored behavior passed");
        }
        public static void Run()
        {
            LimitedTapChecks();
            var g=OakBath(out var bath);int inventory=g.bag.Count(Item.Water);float time=g.MealNow;int splashes=0;
            g.Sound=(name,x,z)=>{if(name=="splash"){Need(x==bath.X&&z==bath.Z,"actual fixed water source");splashes++;}};
            Need(Offers(bath,g)&&g.camp.jug==0&&BathWater.Remaining(bath)==3,"real available finite dirty water");
            g.Act(bath,"Inspect");Need(g.notice=="Raw bathwater left • 3 L","actual count exposed in inspect");
            g.Act(bath,"Recover bathwater");
            Need(g.camp.jug==2&&BathWater.Remaining(bath)==1&&bath.state.rawWaterRecovered==2&&
                Math.Abs(g.MealNow-time-4)<.01f&&g.bag.Count(Item.Water)==inventory&&splashes==1&&g.changes.Contains(bath.state),"actual two raw litres, 4 minutes, no clean inventory output and saved state");
            g.Act(bath,"Recover bathwater");
            Need(g.camp.jug==3&&BathWater.Remaining(bath)==0&&!Offers(bath,g)&&splashes==2,"last litre depleted exactly once");
            g.Act(bath,"Inspect");Need(g.notice=="Bath is dry","empty fixture tells player");
            g.Act(bath,"Recover bathwater");Need(g.camp.jug==3&&splashes==2,"no repeated output");
            var h=bath.house;var panel=h.Find(Fixture.Panel);var oven=h.Find(Fixture.Oven);
            Stand(g,panel);if(!panel.state.on)g.Act(panel,"Switch on");
            Stand(g,oven);if(oven.state.open)g.Act(oven,"Close");
            Need(g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"actual powered nearby existing travel water recipe");
            Need(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.camp.jug==2&&g.bag.Count(Item.Water)==inventory+1,"only existing finite treatment converts to clean water");
            g=OakBath(out bath);g.camp.jug=3;g.Act(bath,"Recover bathwater");
            Need(g.camp.jug==4&&BathWater.Remaining(bath)==2,"partial jug capacity never wastes more than fits");
            time=g.MealNow;g.Act(bath,"Recover bathwater");
            Need(g.camp.jug==4&&BathWater.Remaining(bath)==2&&Math.Abs(g.MealNow-time)<.001f&&g.notice=="Jug full","full jug transaction unchanged");
            g=OakBath(out bath);g.X=g.CameraX=bath.house.x;g.Z=g.CameraZ=bath.house.z;
            Need(g.RecoverBathWater(bath)=="Approach the bath in its room"&&BathWater.Remaining(bath)==3,"distant/wrong-room direct call does not materialize water");
            g=OakBath(out bath);g.enemies.Add(new Infected(9941,g.X+.7f,g.Z){stagger=99});
            g.Act(bath,"Recover bathwater");Need(g.camp.jug==0&&BathWater.Remaining(bath)==3,"actual nearby infected prevents collection");
            g=OakBath(out bath);g.pump=true;g.Act(bath,"Recover bathwater");g.Act(bath,"Recover bathwater");
            Need(BathWater.Remaining(bath)==0,"restored mains do not duplicate abandoned standing supply");
            g.Advance(150);Need(BathWater.Remaining(bath)==0,"elapsed weather cannot refill abandoned bath");
            var counts=new HashSet<int>();foreach(var house in g.parcels)foreach(var o in house.items)
                if(BathWater.Eligible(o))counts.Add(BathWater.Capacity(o));
            Need(counts.Count==4&&counts.Contains(0)&&counts.Contains(3),"actual residential fixture distribution includes dry, one, two, three litres");
            Need(BathWater.Capacity(g.shelter.Find(Fixture.Sink))==0,"existing safe-camp sink not altered");
            Need(BathWater.ResidueHeight(3,true)>BathWater.ResidueHeight(1,true)&&BathWater.ResidueHeight(1,true)>.14f&&
                BathWater.ResidueHeight(3,true)<.20f&&BathWater.ResidueWidth(3,3,true)<1.22f&&
                BathWater.ResidueWidth(1,3,true)<BathWater.ResidueWidth(3,3,true)&&BathWater.ResidueHeight(3,false)==.528f,
                "actual fitted shallow residue shrinks and lowers within hollow bowl; original protected surface remains");
            Console.WriteLine("Bathwater: actual Oak townhouse finite raw water/reachable action, partial/full jug, danger/distance, no refills, real existing treatment, four deterministic fixture amounts passed");
        }
    }
}
