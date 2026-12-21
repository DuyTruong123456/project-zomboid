using System;

namespace Greywood
{
    // Likewise used by the model runner and the compiled NUnit suite.
    public static class GardenDroughtChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Garden drought: "+why);}
        public static void At(Expedition g,float x,float z)
        {
            g.level=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
            g.Plant();g.Refresh(true);g.Travel(0);g.Progress();
        }
        public static Expedition Prepare()
        {
            var g=new Expedition{minutes=100,scares=false,silence=999};g.enemies.Clear();
            At(g,0,0);g.Claim();g.Claim();Need(g.camp.claimed,"claim actual house");
            g.camp.nextRaid=99;
            At(g,-2,-6);g.Salvage();
            var plot=new Installation{kind=Facility.Garden,bay=0};
            Need(g.PlaceSite(plot).StartsWith("Materials"),"pay for actual raised bed");
            while(plot.work>0)g.Construct(plot,"Work");
            // Beginning of an actual dry 450-minute interval on day 1.
            g.minutes=0;
            At(g,0,-6);g.DrawWater();Need(g.WaterAction("Pour")=="Poured 4 L","finite actual standpipe water");
            At(g,plot.X+1.25f,plot.Z);
            int seeds=g.camp.seeds;Need(g.Tend(plot,2,"Plant")=="Planted Tomatoes"&&g.camp.seeds==seeds-1,"paid seed");
            Need(!g.GardenDroughtDiscovered,"not a newly planted or healthy crop");
            // First rain really moistens the dry bed, then the following dry
            // period drains it. Never pre-seed the crop growth or soil moisture.
            return g;
        }
        public static void NaturallyAlert(Expedition g,bool radio=false)
        {
            var plot=g.camp.At(0);g.transmitted=radio;
            if(radio)At(g,0,0);
            if(!radio)At(g,plot.X+1.25f,plot.Z);
            for(int i=0;i<215&&!g.GardenDroughtDiscovered;i++)
            {
                g.Advance(5);
                if(g.thirst>=70&&g.bag.Count(Item.Water)>0)g.Consume(Item.Water);
                if(g.health<=0)throw new Exception("QA player expired before garden check");
            }
            Need(g.GardenDroughtDiscovered&&!g.Raining&&plot.growth>=.15f&&plot.wet<=15,"real rain followed by real drying "+plot.wet+"/"+plot.growth+" at "+g.minutes);
        }
        public static void Run()
        {
            var old=new Expedition();old.tracking=Expedition.GardenDroughtTracking;old.RestoreGardenDrought();
            Need(!old.GardenDroughtDiscovered&&old.tracking==0,"legacy defaults");
            var g=Prepare();NaturallyAlert(g,true);var plot=g.camp.At(0);
            Need(g.TrackGardenDrought()&&g.Destination(out float x,out float z)&&x==plot.X&&z==plot.Z,"real live tracking marker");
            Need(ObjectiveInbox.Build(g).Exists(e=>e.Kind==ObjectiveInboxKind.GardenDrought&&e.Tracked&&e.Selection==g.GardenDroughtRow),"real call inbox");
            Need(!g.GardenDroughtCanFile&&!g.gardenDroughtIrrigated,"cannot file by radio");
            At(g,plot.X+1.25f,plot.Z);int raw=g.camp.raw,food=g.locker.Count(Item.Food),seed=g.camp.seeds,points=g.MissionSkillPoints;
            g.camp.raw=0;Need(g.Tend(plot,2,"Water")!="Watered • 1 L"&&!g.gardenDroughtIrrigated,"empty tank doesn't count");
            g.camp.raw=raw;Need(g.Tend(plot,2,"Water")=="Watered • 1 L"&&g.gardenDroughtIrrigated&&g.camp.raw==raw-1,"ordinary nearby paid water");
            g.RestoreGardenDrought();Need(g.gardenDroughtIrrigated&&!g.GardenDroughtCanFile,"reload before regrowth preserves action but no completion");
            for(int i=0;i<50&&!g.GardenDroughtCanFile;i++)g.Advance(5);
            Need(g.GardenDroughtCanFile,"later real crop growth");
            At(g,0,0);Need(g.FileGardenDrought()=="Check the outcome at the safe garden first","no remote filing");
            At(g,plot.X+1.25f,plot.Z);
            Need(g.FileGardenDrought()=="Irrigation recorded"&&g.tracking==0,"authentic local positive filing");
            g.RestoreGardenDrought();Need(g.gardenDroughtFiled&&g.FileGardenDrought()=="Drought report already filed"&&
                g.camp.raw==raw-1&&g.locker.Count(Item.Food)==food&&g.camp.seeds==seed&&g.MissionSkillPoints==points,"no bonus/crop output/new costs");
            g=Prepare();NaturallyAlert(g);plot=g.camp.At(0);raw=g.camp.raw;
            for(int i=0;i<50&&!g.GardenDroughtCanFile;i++)g.Advance(5);
            Need(g.FileGardenDrought()=="Regrowth recorded"&&g.camp.raw==raw,"actual rain, no personal credit or charge");
            // There are normally regular rain windows. Load a test crop already
            // at the existing 24 h terminal boundary to verify the loss path,
            // without introducing a drought or editing the real weather system.
            g=Prepare();NaturallyAlert(g);plot=g.camp.At(0);plot.wet=0;plot.dry=24;
            g.Advance(5);Need(plot.crop==-1&&g.FileGardenDrought()=="Crop loss recorded","actual existing terminal crop loss does not produce loot or resurrection");
            Console.WriteLine("Garden drought: finite paid garden and seed, real rain and soil drying, physically paid irrigation and regrowth, natural rain alternative, terminal loss, map and inbox, legacy/no rewards passed");
        }
    }
}
