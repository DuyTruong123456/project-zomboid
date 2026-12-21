using System;
namespace Greywood
{
    public static class ExposureStrainChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Exposure strain: "+why);}
        public static Expedition Outside()
        {
            var g=CountySeasonChecks.Outside(CountySeasonChecks.FrostDay(),325);
            g.wetness=90;g.chill=90;g.hunger=g.thirst=15;g.camp.nextRaid=999;return g;
        }
        public static void Run()
        {
            var g=Outside();int coughs=0;float x=0,z=0;
            g.Sound=(cue,a,b)=>{if(cue=="coldCough"){coughs++;x=a;z=b;}};
            g.Advance(120);Need(g.exposureStrain>10&&g.health==100&&coughs==0,"actual prolonged wet winter exposure, no added damage or time-skip sound");
            g.exposureStrain=70;g.exposureCoughAt=0;
            Need(g.ExposureRecovery<.98f&&g.ExposureRecovery>=.92f,"bounded real stamina recovery penalty");
            g.Step(0,0,false,false,false,.05f);
            Need(coughs==1&&Expedition.Distance(g.X,g.Z,x,z)<.001f&&g.exposureCoughAt>=g.MealNow+89,"actual physical cough once at player position");
            for(int i=0;i<20;i++)g.Step(0,0,false,false,false,.05f);
            Need(coughs==1,"no repeated rapid coughs");
            float prior=g.exposureStrain;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Open=false;g.wetness=g.chill=0;g.Refresh(true);g.Travel(0);
            g.Advance(120);Need(g.exposureStrain<prior-15&&g.ExposureRecovery>.96f&&coughs==1,"actual safe dry recovery and silent skip");
            var summer=new Expedition{day=1,minutes=325,X=-90,Z=49,wetness=90,chill=90};summer.enemies.Clear();summer.Advance(60);
            Need(summer.exposureStrain==0&&summer.ExposureRecovery==1,"original early run does not gain new exposure strain");
            var old=new Expedition{day=137,minutes=740,exposureStrain=200,exposureCoughAt=float.PositiveInfinity};old.RestoreWeather();
            Need(old.exposureStrain==100&&old.exposureCoughAt<=old.MealNow+90&&old.ExposureRecovery>=.92f,"malformed saved bounds");
            Console.WriteLine("Exposure strain: real sustained wet winter fatigue, bounded stamina, positional cough cooldown, warm recovery, no added damage or early change passed");
        }
    }
}
