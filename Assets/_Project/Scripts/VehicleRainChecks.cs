using System;
namespace Greywood
{
    public static class VehicleRainChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Cabin rain: "+why);}
        public static Expedition Cabin(int glass,bool coat=false,int day=1,float minute=450)
        {
            var g=new Expedition{X=5.1f,Z=6,CameraX=5.1f,CameraZ=6,day=day,minutes=minute,scares=false,silence=999};
            g.enemies.Clear();g.Refresh(true);g.Travel(0);g.Plant();var v=g.fleet[0];
            v.parts[(int)CarPart.Windows]=glass;Need(g.Board(v)&&g.Car==v,"real boarding");g.boarding=0;
            if(coat)g.gear[1]=(int)Item.Coat+1;
            return g;
        }
        public static Expedition WinterGlass()
        {
            var g=Cabin(100,false,CountySeasonChecks.FrostDay(),320);var v=g.Car;
            v.x=g.X=g.CameraX=-90;v.z=g.Z=g.CameraZ=49;g.Refresh(true);g.Travel(0);
            Need(!g.Raining&&g.CalendarDate.Season==CountySeason.Winter&&!v.running,"actual dry winter parked car");
            g.Advance(40);
            Need(v.windshieldFrost>.45f&&g.VehicleGlassFrostLabel=="Frost on glazing","actual elapsed dawn frost forms on outdoor glass");
            return g;
        }
        public static void GlassFrostChecks()
        {
            var a=WinterGlass();var b=Cabin(100,false,CountySeasonChecks.FrostDay(),320);
            b.Car.x=b.X=b.CameraX=-90;b.Car.z=b.Z=b.CameraZ=49;b.Refresh(true);b.Travel(0);
            for(int i=0;i<40;i++)b.Advance(1);
            Need(Math.Abs(a.Car.windshieldFrost-b.Car.windshieldFrost)<.002f,"exact frost-clock boundary under small versus skipped slices");
            var v=a.Car;float initial=v.windshieldFrost;a.Ignition();Need(v.running,"actual engine starts");a.Advance(18);
            Need(initial>.45f&&v.windshieldFrost==0&&a.VehicleGlassFrostLabel==null,"actual running engine clears frost over elapsed time");
            var broken=Cabin(0,false,CountySeasonChecks.FrostDay(),320);broken.Advance(40);Need(broken.Car.windshieldFrost==0,"no glass no frost visual");
            var summer=Cabin(100,false,1,320);summer.Advance(40);Need(summer.Car.windshieldFrost==0,"ordinary summer parked car unchanged");
            Console.WriteLine("Windshield frost: actual outdoor winter accumulation, exact elapsed boundaries, actual ignition clearing and intact-glass/summer guards passed");
        }
        public static void Run()
        {
            GlassFrostChecks();
            var wipers=Cabin(100);var windshield=wipers.Car;wipers.Ignition();
            Need(windshield.running&&WindshieldWiperAppearance.Sweep(windshield,wipers.Raining,true,false),"actual occupied rainy running vehicle can sweep");
            Need(!WindshieldWiperAppearance.Sweep(windshield,false,true,false)&&!WindshieldWiperAppearance.Sweep(windshield,true,false,false)&&!WindshieldWiperAppearance.Sweep(windshield,true,true,true),"dry/empty/reduced-motion stays parked");
            float min=0,max=-100;
            for(int i=0;i<140;i++)
            {
                float a=WindshieldWiperAppearance.Angle(i*.01f);min=Math.Min(min,a);max=Math.Max(max,a);
                Need(a>=WindshieldWiperAppearance.Park-.001f&&a<=WindshieldWiperAppearance.SweepEnd+.001f,"bounded genuine wiper sweep");
            }
            Need(min==WindshieldWiperAppearance.Park&&max>-15,"actual full range and park");
            windshield.parts[(int)CarPart.Windows]=0;Need(!WindshieldWiperAppearance.Visible(windshield),"missing glazing hides wipers");
            Need(!WindshieldWiperAppearance.Supports(wipers.fleet[2])&&!WindshieldWiperAppearance.Supports(Expedition.StationEngine()),"wrecks and apparatus unchanged");
            Console.WriteLine("Windshield wipers: current occupied ignition/rain, bounded sweep, dry/reduced park, missing and wreck gating");
            Need(FittedWheelAppearance.Supports(wipers.fleet[0])&&FittedWheelAppearance.Supports(wipers.fleet[1])&&
                !FittedWheelAppearance.Supports(wipers.fleet[2])&&!FittedWheelAppearance.Supports(Expedition.StationEngine()),"fitted wheel sedan/SUV only, authored wreck and fire apparatus retained");
            for(int type=0;type<2;type++)
            {
                Need(FittedWheelAppearance.Segments(type,false)%FittedWheelAppearance.Spokes(type)==0&&
                    FittedWheelAppearance.Segments(type,true)%FittedWheelAppearance.Spokes(type)==0,"spoke detail lands evenly on full/economy rims");
                Need(22*FittedWheelAppearance.Segments(type,false)+6*FittedWheelAppearance.Spokes(type)<=FittedWheelAppearance.MaxVertices,
                    "wheel profile remains within shared geometry cap");
            }
            Console.WriteLine("Fitted wheels: original sedan/SUV gate, authored wreck and apparatus retained, distinct profiles and bounded economy");
            var intact=Cabin(100);var cracked=Cabin(20);var missing=Cabin(0);var coat=Cabin(0,true);
            Need(intact.Raining&&intact.RainCover&&intact.VehicleRainIngress==0&&intact.VehicleRainLabel==null,"intact roof and windows cover");
            Need(cracked.VehicleRainIngress>0&&cracked.VehicleRainIngress<missing.VehicleRainIngress&&missing.VehicleRainLabel=="Rain enters broken glazing","actual glass condition");
            missing.Car.speed=12;Need(missing.VehicleRainIngress>.67f,"moving air ingress increases");missing.Car.speed=0;
            var soundIntact=AmbientMix.At(intact,false);var soundMissing=AmbientMix.At(missing,false);
            Need(soundMissing.Rain>soundIntact.Rain&&soundMissing.Wind>soundIntact.Wind,"actual cabin acoustics");
            intact.Advance(85);cracked.Advance(85);missing.Advance(85);coat.Advance(85);
            Need(intact.wetness==0&&cracked.wetness>1&&missing.wetness>cracked.wetness+20&&missing.wetness>25&&coat.wetness<missing.wetness*.65f,"partial rate and coat tradeoff "+intact.wetness+" "+cracked.wetness+" "+missing.wetness+" "+coat.wetness);
            Need(missing.health==100&&coat.damage[1]>0&&coat.bootExposureCarry==0&&missing.RainCover,"real cloth wear, no fake direct damage or foot soaking");
            var car=missing.Car;
            Need(missing.Disembark(),"actual exit to repair");missing.boarding=0;missing.bag.Add(Item.Hammer);missing.bag.Add(Item.Parts);int parts=missing.bag.Count(Item.Parts);
            Need(missing.Service(car,"Fix",(int)CarPart.Windows)=="Windows serviced"&&car.parts[7]==40&&missing.bag.Count(Item.Parts)==parts-1,"paid real repair closes ingress");
            Need(missing.Board(car),"actual reboard");missing.boarding=0;float wet=missing.wetness;missing.Advance(20);
            Need(missing.VehicleRainIngress==0&&missing.VehicleRainLabel==null&&missing.wetness<wet,"fixed cabin dries rather than continuing leak");
            var dry=Cabin(0,false,2,760);Need(!dry.Raining&&dry.VehicleRainLabel==null,"dry weather no warning");dry.Advance(20);Need(dry.wetness==0,"dry broken glass does not invent water");
            Console.WriteLine("Cabin rain: real boarding, actual glass state, partial rain ingress, coat, acoustic mix, finite paid repair and dry weather passed");
        }
    }
}
