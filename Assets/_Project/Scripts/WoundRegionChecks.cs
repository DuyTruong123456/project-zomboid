using System;
namespace Greywood
{
    public static class WoundRegionChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Wound regions: "+why);}
        public static Expedition Hit(bool low,SurvivorOrigin origin=SurvivorOrigin.Morgan)
        {
            var g=new Expedition{X=0,Z=0,minutes=750,Open=true,scares=false,silence=999};
            if(origin!=SurvivorOrigin.Morgan)Need(g.ChooseOrigin(origin),"actual initial background");
            g.enemies.Clear();g.obstacles.Clear();
            var e=new Infected(991,.7f,0){crawler=low,injury=low?Affliction.Dragging:Affliction.Normal};
            g.enemies.Add(e);
            for(int i=0;i<100&&g.bleeding==0;i++)g.Think(.02f,false);
            Need(g.bleeding==1&&g.woundLoad>0,"confirmed real contact");
            g.enemies.Clear();return g;
        }
        public static float Walk(Expedition g)
        {
            g.X=g.CameraX=8;g.Z=g.CameraZ=10;g.level=0;g.grab=g.pushTime=0;
            g.Plant();g.Refresh(true);g.Travel(0);
            float x=g.X,z=g.Z;
            for(int i=0;i<30;i++)g.Step(1,1,false,false,false,.02f);
            return Expedition.Distance(x,z,g.X,g.Z);
        }
        static float StairTravel(Expedition g)
        {
            var house=g.ByKey(Parcel.Mercy);var a=house.Find(Fixture.Stairs);var b=house.above.Find(Fixture.Stairs);
            float dx=b.X-a.X,dz=b.Z-a.Z,len=Expedition.Distance(a.X,a.Z,b.X,b.Z);
            float r=(dx+dz)*.707107f/len,u=(dz-dx)*.707107f/len;
            g.level=0;g.stairSource=house.id;g.stairProgress=.25f;g.climb=.75f;
            g.X=g.CameraX=a.X+dx*.25f;g.Z=g.CameraZ=a.Z+dz*.25f;g.Refresh(true);g.Travel(0);g.Plant();
            for(int i=0;i<20&&g.WalkingStairs;i++)g.Step(r,u,false,false,false,.02f);
            Need(g.WalkingStairs&&g.stairProgress>.25f,"actual continuous staircase movement");
            return g.stairProgress-.25f;
        }
        public static void Run()
        {
            var low=Hit(true);var upright=Hit(false);
            Need(low.legWound>0&&low.upperWound==0&&Math.Abs(low.woundLoad-low.legWound)<.01f,"actual ankle contact records lower region");
            Need(upright.upperWound>0&&upright.legWound==0&&upright.LegMobility==1,"standing contact no leg penalty");
            Need(low.LegMobility>=.88f&&low.LegMobility<.97f,"bounded lower-body locomotion penalty");
            Need(PlayerInjuryGaitAppearance.Weight(low.legWound,true)>.3f&&PlayerInjuryGaitAppearance.Weight(low.legWound,false)==0&&PlayerInjuryGaitAppearance.Weight(upright.legWound,true)==0,"actual leg contact enables walking-only visual gait");
            Need(PlayerInjuryGaitAppearance.Flex(1.57f)>PlayerInjuryGaitAppearance.Flex(-1.57f)&&PlayerInjuryGaitAppearance.Roll(1.57f)>PlayerInjuryGaitAppearance.Roll(-1.57f),"bounded asymmetric walking cycle");

            float a=Walk(low),b=Walk(upright);Need(a>0&&b>a*1.035f,"actual walking slower with leg wound "+a+"/"+b);
            float lowerStair=StairTravel(Hit(true)),uprightStair=StairTravel(Hit(false));
            Need(uprightStair>lowerStair*1.035f,"actual continuous stair climbing slower with leg wound");
            Need(PlayerDressingAppearance.Regions(low)==DressingRegion.None&&PlayerDressingAppearance.Regions(upright)==DressingRegion.None,"real untreated contact never renders cloth");
            upright.Consume(Item.Bandage);
            Need(PlayerDressingAppearance.Regions(upright)==DressingRegion.Upper,"actual upper-only treatment never marks lower body");
            float before=low.legWound,rate=low.LegMobility;
            low.Consume(Item.Bandage);Need(low.bleeding==0&&low.legWound<before&&low.LegMobility>rate&&
                PlayerDressingAppearance.Regions(low)==DressingRegion.Lower,"actual paid dressing reduces and marks only leg wound");
            before=low.legWound;low.X=low.Z=0;low.Refresh(true);low.Advance(60);
            Need(low.legWound<before&&low.LegMobility>rate,"actual dressed recovery improves mobility");
            low.bag.Add(Item.Kit);low.Consume(Item.Kit);Need(low.legWound==0&&low.upperWound==0&&low.LegMobility==1,"actual kit clears wound regions");
            var legacy=new Expedition{woundLoad=40,dressing=100};legacy.RestoreWounds();
            Need(legacy.UnlocalizedWound==40&&legacy.LegMobility==1&&PlayerDressingAppearance.Regions(legacy)==DressingRegion.None,"active but legacy unlocalized dressing does not invent a location");
            var clock=new Expedition{woundLoad=68,upperWound=40,legWound=28,dressing=3};
            Need(PlayerDressingAppearance.Regions(clock)==(DressingRegion.Upper|DressingRegion.Lower),"both actual regions can show");
            clock.Advance(4);
            Need(clock.woundLoad>0&&clock.dressing==0&&PlayerDressingAppearance.Regions(clock)==DressingRegion.None,"expired dressing hides remaining old wound");
            var malformed=new Expedition{woundLoad=40,legWound=70,upperWound=50};malformed.RestoreWounds();Need(Math.Abs(malformed.legWound+malformed.upperWound-40)<.001f,"malformed regional sum capped to actual wound");
            Console.WriteLine("Wound regions: real crawling and standing hits, actual walking and finite treatment, legacy wound and normalization passed");
        }
    }
}
