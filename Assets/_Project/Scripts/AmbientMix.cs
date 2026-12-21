namespace Greywood
{
    // Presentation only: changes the ambience a player hears, never the AI noise budget.
    public readonly struct AmbientMix
    {
        public readonly float Wind, Rain, Roof, NightLife, Hum, Breath, DayLife;
        public AmbientMix(float wind,float rain,float roof,float nightLife,float hum,float breath,float dayLife)
        { Wind=wind; Rain=rain; Roof=roof; NightLife=nightLife; Hum=hum; Breath=breath; DayLife=dayLife; }
        public static AmbientMix At(Expedition run,bool paused)
        {
            if(run==null || paused)return default;
            bool indoor=run.Indoors, vehicle=run.driver!=0, sheltered=run.RainCover;
            float leak=run.VehicleRainIngress;
            float wind=vehicle?.018f+.07f*leak:indoor?.035f:sheltered?.075f:run.Night?.145f:.115f;
            float rain=run.Raining?(sheltered?.025f+.11f*leak:.17f):0;
            float roof=run.Raining&&sheltered?(vehicle?.11f*(1-.20f*leak):indoor?.068f:.09f):0;
            bool woods=run.WoodlandName!=null;
            float seasonal=run.CalendarDate.Season switch {CountySeason.Winter=>.16f,CountySeason.Autumn=>.65f,CountySeason.Spring=>.90f,_=>1f};
            // Actual place, dry daytime, and quieter winter woodland. Neither
            // layer is an AI noise stimulus or implies a spawned bird actor.
            float life=!run.Raining&&(run.Night||run.Dusk)&&!vehicle?(indoor?.012f:sheltered?.026f:.065f)*seasonal*(woods?1f:.58f):0;
            float dayLife=woods&&!run.Raining&&!run.Night&&!run.Dusk&&!vehicle?(indoor?.006f:sheltered?.020f:.052f)*seasonal:0;
            float hum=!vehicle&&run.inside?.Power==true?.037f:0;
            float breath=System.Math.Max(0,System.Math.Min(1,1-run.Energy))*.32f;
            return new AmbientMix(wind,rain,roof,life,hum,breath,dayLife);
        }
    }
    public static class WoodlandAmbienceChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new System.Exception("Woodland ambience: "+why);}
        public static Expedition Forest(int day=1,float minute=740)
        {
            var g=new Expedition{X=-120,Z=68,CameraX=-120,CameraZ=68,day=day,minutes=minute,scares=false,silence=999};
            g.enemies.Clear();g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();return g;
        }
        public static void Run()
        {
            var g=Forest();var mix=AmbientMix.At(g,false);
            Need(g.WoodlandName!=null&&!g.Raining&&mix.DayLife>.04f&&mix.NightLife==0,"real dry daytime forest layer");
            var town=new Expedition{X=8,Z=10,minutes=740};
            Need(AmbientMix.At(town,false).DayLife==0,"actual urban daytime has no fake woodland sound");
            g.day=CountySeasonChecks.FrostDay();Need(AmbientMix.At(g,false).DayLife<mix.DayLife*.2f,"actual winter calmer");
            g.day=1;g.minutes=450;Need(g.Raining&&AmbientMix.At(g,false).DayLife==0,"actual rain silences day wildlife");
            g.minutes=1200;Need(AmbientMix.At(g,false).DayLife==0&&AmbientMix.At(g,false).NightLife>0,"actual night switches to separate insects");
            var pause=AmbientMix.At(g,true);Need(pause.NightLife==0&&pause.DayLife==0,"pause mute");
            System.Console.WriteLine("Woodland ambience: actual woodland, town, winter, rain, night and pause mix passed");
        }
    }
}
