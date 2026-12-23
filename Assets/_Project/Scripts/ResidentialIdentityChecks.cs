using System;
using System.Collections.Generic;

namespace Greywood
{
    public static class ResidentialIdentityChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Residential identity: "+why);}
        static bool Close(float a,float b)=>Math.Abs(a-b)<.0002f;
        static bool Same(Fitting a,Fitting b)=>a.id==b.id&&a.kind==b.kind&&a.loot==b.loot&&a.state.stock==b.state.stock&&a.state.item==b.state.item&&
            a.state.on==b.state.on&&a.state.locked==b.state.locked&&a.state.broken==b.state.broken&&a.label==b.label&&Close(a.height,b.height);
        public static string Run()
        {
            var legacy=new Expedition{scares=false};var fresh=new Expedition{scares=false};var repeated=new Expedition{scares=false};
            Need(fresh.EnableResidentialIdentity()&&repeated.EnableResidentialIdentity(),"new games opt into current version");
            Need(!fresh.EnableResidentialIdentity(),"do not apply twice");
            var variants=new HashSet<int>();var plans=new HashSet<Plan>();var finishes=new HashSet<ResidenceFinish>();
            int updated=0,mirrored=0,rearranged=0,art=0,protectedCount=0,changedGroups=0,cookers=0,chillers=0,sinks=0,toilets=0,baths=0,showers=0,wardrobes=0;
            int clocks=0,hampers=0,beds=0;
            Need(Close(ResidentialIdentity.ClockMinuteAngle(375),90)&&Close(ResidentialIdentity.ClockHourAngle(375),187.5f)&&
                Close(ResidentialIdentity.ClockMinuteAngle(0),0)&&Close(ResidentialIdentity.ClockHourAngle(720),0)&&
                Close(ResidentialIdentity.ClockMinuteAngle(1439),354)&&Close(ResidentialIdentity.ClockHourAngle(1439),359.5f),"clock hands track actual minute and hour including midnight/noon");
            foreach(var root in legacy.parcels)foreach(var old in new[]{root,root.above})
            {
                if(old==null)continue;var a=fresh.ByKey(old.id);var b=repeated.ByKey(old.id);
                Need(a!=null&&b!=null&&a.items.Count==old.items.Count&&a.walls.Count==old.walls.Count,"complete same parcel/fixture identity "+old.id);
                bool changed=false;
                for(int i=0;i<a.items.Count;i++)
                {
                    var f=a.items[i];var prev=old.items[i];var same=b.items[i];
                    Need(Same(f,prev)&&Same(f,same)&&Close(f.x,same.x)&&Close(f.z,same.z)&&f.yaw==same.yaw,"stable items, stock and deterministic transforms "+f.id);
                    if(f.kind==Fixture.Bed)
                    {
                        bool expected=f.label==null&&a.residentialLayout==ResidentialIdentity.Version;
                        Need(ResidentialIdentity.DetailedBed(f)==expected,"only ordinary unnamed residential beds");
                        if(expected)
                        {
                            beds++;
                            Need(f.Solid&&ResidentialIdentity.FurnitureModel(f,"vintage_day_bed")=="ResidenceSingleBed"&&
                                ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a)&&
                                string.Join("|",f.Actions(fresh))==string.Join("|",prev.Actions(legacy)),"fitted bed preserves real sleep, nap and collision");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"vintage_day_bed")=="vintage_day_bed","protected bed retained");
                    }
                    if(f.kind==Fixture.Laundry)
                    {
                        if(ResidentialIdentity.DetailedHamper(f))
                        {
                            hampers++;Need(f.Container&&f.Solid&&ResidentialIdentity.FurnitureModel(f,"wooden_crate_01")=="ResidenceHamper"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a),"actual ordinary hamper keeps its original solid container and stock");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"wooden_crate_01")=="wooden_crate_01","protected laundry unchanged");
                    }
                    if(f.kind==Fixture.Clock)
                    {
                        if(ResidentialIdentity.DetailedClock(f))
                        {
                            clocks++;Need(!f.Solid&&ResidentialIdentity.FurnitureModel(f,"Timepiece")=="ResidenceClock"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a),"actual ordinary clock preserves its raised collision-free fixture");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Timepiece")=="Timepiece","protected clock retained");
                    }
                    if(f.kind==Fixture.Oven)
                    {
                        if(ResidentialIdentity.DetailedRange(f))
                        {
                            cookers++;
                            Need(f.label==null&&ResidentialIdentity.LayoutEligible(a)&&ResidentialIdentity.FurnitureModel(f,"Range")=="ResidenceRange"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a),"actual ordinary cooker uses unique finish and same fixture "+f.id);
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Range")=="Range","protected cooker art unchanged");
                    }
                    if(f.kind==Fixture.Fridge)
                    {
                        if(ResidentialIdentity.DetailedChiller(f))
                        {
                            chillers++;
                            Need(f.label==null&&ResidentialIdentity.LayoutEligible(a)&&ResidentialIdentity.FurnitureModel(f,"Chiller")=="ResidenceChiller"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a),"actual ordinary fridge uses palette and same stock "+f.id);
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Chiller")=="Chiller","protected refrigerator retained");
                    }
                    if(f.kind==Fixture.Sink)
                    {
                        if(ResidentialIdentity.DetailedSink(f))
                        {
                            sinks++;Need(f.label==null&&ResidentialIdentity.FurnitureModel(f,"Basin")=="ResidenceKitchenSink"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a),"real ordinary basin finish");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Basin")=="Basin","protected basin art unchanged");
                    }
                    if(f.kind==Fixture.Toilet)
                    {
                        if(ResidentialIdentity.DetailedToilet(f))
                        {
                            toilets++;Need(f.label==null&&ResidentialIdentity.FurnitureModel(f,"Porcelain")=="ResidencePorcelainToilet"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a),"actual ordinary toilet finish retains fixture");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Porcelain")=="Porcelain","protected institutional toilet retained");
                    }
                    if(f.kind==Fixture.Wardrobe)
                    {
                        bool expected=f.label==null&&a.residentialLayout==ResidentialIdentity.Version;
                        Need(ResidentialIdentity.DetailedWardrobe(f)==expected,"actual ordinary wardrobe eligibility");
                        if(expected)
                        {
                            wardrobes++;
                            Need(ResidentialIdentity.FurnitureModel(f,"Armoire")=="ResidenceWardrobe"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a)&&
                                string.Join("|",f.Actions(fresh))==string.Join("|",prev.Actions(legacy)),"same real container and actions for fitted wood");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Armoire")=="Armoire","protected wardrobe unchanged");
                    }
                    if(f.kind==Fixture.Shower)
                    {
                        bool eligible=f.label==null&&a.residentialLayout==ResidentialIdentity.Version;
                        Need(ResidentialIdentity.DetailedShower(f)==eligible,"real eligible ordinary shower only");
                        if(eligible)
                        {
                            showers++;
                            Need(ResidentialIdentity.FurnitureModel(f,"Shower")=="ResidenceShower"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a)&&
                                string.Join("|",f.Actions(fresh))==string.Join("|",prev.Actions(legacy)),"same actual shower actions and palette");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Shower")=="Shower","protected shower unchanged");
                    }
                    if(f.kind==Fixture.Bath)
                    {
                        bool expected=f.label==null&&(a.residentialLayout==ResidentialIdentity.Version||BathWater.Eligible(f)&&ResidentialIdentity.ArtEligible(a));
                        Need(ResidentialIdentity.DetailedBath(f)==expected,"every existing eligible bathtub gets its new art, protected others do not");
                        if(ResidentialIdentity.DetailedBath(f))
                        {
                            baths++;Need(f.label==null&&ResidentialIdentity.FurnitureModel(f,"Bath")=="ResidenceBathtub"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(a)&&
                                BathWater.Capacity(f)==BathWater.Capacity(prev),"actual fitted bath retains finite raw residue and identity");
                        }
                        else Need(ResidentialIdentity.FurnitureModel(f,"Bath")=="Bath","protected bathtub unchanged");
                    }
                    if(!Close(f.x,prev.x)||!Close(f.z,prev.z)||f.yaw!=prev.yaw)changed=true;
                }
                if(a.residentialLayout==0)
                {
                    protectedCount++;Need(!changed,"legacy or protected site unchanged "+a.id);
                    for(int i=0;i<a.walls.Count;i++)
                        Need(Close(a.walls[i].x,old.walls[i].x)&&Close(a.walls[i].z,old.walls[i].z),"protected walls unchanged "+a.id);
                }
                else
                {
                    updated++;if(a.residentialMirrored)mirrored++;
                    changedGroups+=a.residentialArrangements;if(a.residentialArrangements>0)rearranged++;
                    Need(a.residentialLayout==ResidentialIdentity.Version&&ResidentialIdentity.LayoutEligible(a),"only eligible versioned floor "+a.id);
                    plans.Add(a.plan);
                    var before=ResidentialIdentity.Reachable(old);var after=ResidentialIdentity.Reachable(a);
                    Need(before.IsSubsetOf(after),"no lost circulation/interaction approach "+a.id);
                    if(a.above!=null)
                    {
                        var low=a.Find(Fixture.Stairs);var high=a.above.Find(Fixture.Stairs);
                        Need(low!=null&&high!=null&&Close(low.X,high.X),"aligned physical stairs on both floors");
                    }
                    foreach(var f in a.items)
                    {
                        var previous=old.items.Find(o=>o.id==f.id);
                        if(f.kind==Fixture.FoodTin)
                        {
                            var table=a.items.Find(o=>o.kind==Fixture.Table&&Close(o.x,f.x)&&Close(o.z,f.z));
                            Need(table!=null,"real food tin follows table support "+f.id);
                        }
                        if(f.kind==Fixture.Microwave||f.kind==Fixture.Radio||f.kind==Fixture.Computer||f.kind==Fixture.Clock||f.kind==Fixture.TV)
                        {
                            bool supported=false;
                            foreach(var o in old.items)if(o.height==0&&Close(o.x,previous.x)&&Close(o.z,previous.z))supported=true;
                            if(supported)Need(a.items.Exists(o=>o.height==0&&Close(o.x,f.x)&&Close(o.z,f.z)),"preserves elevated item support "+f.id);
                        }
                    }
                }
                if(!ResidentialIdentity.ArtEligible(a))continue;
                art++;variants.Add(ResidentialIdentity.Palette(a));var patches=ResidentialIdentity.FloorPlan(a);
                float area=0;
                foreach(var p in patches)
                {
                    Need(p.Area>0&&a.Contains(p.left,p.back)&&a.Contains(p.right,p.front),"room floor geometry inside actual building "+a.id);
                    area+=p.Area;finishes.Add(p.finish);
                    foreach(var q in patches)
                    {
                        float overlap=Math.Min(p.right,q.right)-Math.Max(p.left,q.left);
                        float depth=Math.Min(p.front,q.front)-Math.Max(p.back,q.back);
                        if(Close(p.left,q.left)&&Close(p.right,q.right)&&Close(p.back,q.back)&&Close(p.front,q.front))continue;
                        Need(overlap<=.0002f||depth<=.0002f,"no overlapping room panels "+a.id);
                    }
                }
                Need(Math.Abs(area-(a.w*2-.2f)*(a.d*2-.2f))<.02f,"full real room area covered "+a.id);
                var fridge=a.Find(Fixture.Fridge);
                if(fridge!=null&&fridge.z<a.Divider)
                    Need(patches.Exists(p=>fridge.x>=p.left&&fridge.x<=p.right&&fridge.z>=p.back&&fridge.z<=p.front&&
                        p.finish is ResidenceFinish.CreamVinyl or ResidenceFinish.SlateVinyl),"kitchen actual wet finish "+a.id);
            }
            Need(updated>=45&&mirrored>=12&&rearranged>=20&&changedGroups>=25&&plans.Count==5,"meaningful diversity across all five residence types");
            Need(art>=70&&variants.Count==6&&finishes.Count==Enum.GetValues(typeof(ResidenceFinish)).Length,"complete county floor/palette variation");
            Need(cookers>=20,"actual ordinary cooker coverage");
            Console.WriteLine("Detailed residence cookers: "+cookers+" existing fixtures, original stock and geometry unchanged");
            Need(chillers>=20,"actual ordinary refrigerator coverage");
            Console.WriteLine("Detailed residence refrigerators: "+chillers+" existing fixtures, original resources and dimensions unchanged");
            Need(sinks>=20,"actual ordinary sink coverage");
            Console.WriteLine("Detailed residence sinks: "+sinks+" existing fixtures, original water and collision unchanged");
            Need(toilets>=20,"actual ordinary bathroom coverage");
            Console.WriteLine("Detailed residence toilets: "+toilets+" original dry fixtures, no resource or collision change");
            Console.WriteLine("Detailed residence baths: "+baths+" original fixtures with unchanged finite residue and collision");
            Need(baths==10,"all ten actual eligible ordinary bathtubs, not an invented extra fixture count: "+baths);
            // Mirror the exact native capture approach selection in pure
            // model checks so all six screenshot cases are navigably valid.
            foreach(int id in new[]{23,21,46,19,172,593})
            {
                var h=fresh.ByKey(id);Need(h!=null&&h.residentialLayout==ResidentialIdentity.Version,"authored capture fixture "+id);
                var distinct=new HashSet<ResidenceFinish>();foreach(var p in ResidentialIdentity.FloorPlan(h))distinct.Add(p.finish);
                Need(distinct.Count>=2,"native capture floor variety "+id);
                var f=h.Find(Fixture.Table)??h.Find(Fixture.Desk)??h.Find(Fixture.Sofa);bool found=false;
                for(int n=0;n<3&&!found;n++)for(int k=0;k<24;k++)
                {
                    float angle=(float)(k*Math.PI/12),r=1.2f+n*.27f;
                    float x=f.X+(float)Math.Cos(angle)*r,z=f.Z+(float)Math.Sin(angle)*r;
                    if(h.Room(x,z)==0&&ResidentialIdentity.Free(h,x,z)&&h.Sight(x,z,f.X,f.Z)){found=true;break;}
                }
                Need(found,"native capture position is physically clear "+id);
            }
            // New-game challenge still operates by the unchanged fixture IDs.
            var scavenged=new Expedition();Need(scavenged.EnableResidentialIdentity()&&scavenged.ChooseOrigin(SurvivorOrigin.Morgan)&&
                scavenged.ChooseStartChallenge(StartChallenge.ScavengedHomes),"new layout and scavenged stock preset coexist");
            var baseline=fresh.ByKey(19).Find(Fixture.Fridge);var less=scavenged.ByKey(19).Find(Fixture.Fridge);
            Need(baseline.id==less.id&&baseline.x==less.x&&baseline.z==less.z&&less.state.stock==baseline.state.stock-1,"actual preset changes stock not layout or IDs");
            // Ordinary moved furniture offsets restore on its NEW authored
            // base coordinates. Legacy saves keep the original version.
            var house=fresh.ByKey(23);var chair=house.Find(Fixture.Chair);
            var loaded=new Expedition{residentialLayoutVersion=ResidentialIdentity.Version,scares=false};
            chair.state.x=.44f;chair.state.z=-.32f;chair.state.condition=62;loaded.changes.Add(chair.state);
            Need(loaded.RestoreCounty(),"current county restore before saved state");var copied=loaded.ByKey(23).Find(Fixture.Chair);
            Need(Close(copied.x,chair.x)&&Close(copied.z,chair.z)&&Close(copied.X,chair.X)&&Close(copied.Z,chair.Z)&&copied.state.condition==62,"new-version base and offset/condition restored");
            Need(loaded.RestoreCounty()&&Close(copied.x,chair.x),"idempotent actual county restore");
            var originalChair=legacy.ByKey(23).Find(Fixture.Chair);
            Need(legacy.RestoreCounty()&&legacy.residentialLayoutVersion==0&&originalChair.x==legacy.ByKey(23).Find(Fixture.Chair).x,"legacy default no relocation");
            var invalid=new Expedition{residentialLayoutVersion=2};Need(!invalid.RestoreCounty(),"unknown future version rejects instead of relocating");
            Need(showers==29,"all 29 actual ordinary showers");
            var washRun=new Expedition{scares=false,silence=999,minutes=600,pump=true};
            Need(washRun.EnableResidentialIdentity(),"fixture wash run has actual ordinary layout");
            var shower=washRun.ByKey(20).Find(Fixture.Shower);
            Need(ResidentialIdentity.DetailedShower(shower),"actual Linden household shower");
            BathWaterChecks.Stand(washRun,shower);washRun.enemies.Clear();
            washRun.playerGrime=80;int water=washRun.bag.Count(Item.Water);float startWash=washRun.MealNow;
            washRun.Act(shower,"Wash");
            Need(washRun.playerGrime<40&&washRun.MealNow-startWash>=5.99f&&washRun.bag.Count(Item.Water)==water,"original wash takes time and removes grime, no drinking water created");
            washRun.finiteResidentialTaps=true;washRun.playerGrime=80;startWash=washRun.MealNow;
            washRun.Act(shower,"Wash");
            Need(washRun.playerGrime==80&&washRun.MealNow==startWash&&washRun.bag.Count(Item.Water)==water,"optional dry house prevents actual wash");
            washRun.finiteResidentialTaps=false;
            washRun.enemies.Add(new Infected(909900,washRun.X+.8f,washRun.Z){level=washRun.level,intent=Intent.Hunt});
            startWash=washRun.MealNow;
            Need(washRun.TakeShower(shower)=="Find a safe reachable wash fixture"&&washRun.playerGrime==80&&washRun.MealNow==startWash,
                "normal dangerous shower rejected before any benefit");
            washRun.difficulty=Expedition.BabyDifficulty;
            Need(washRun.TakeShower(shower)=="Shower finished"&&washRun.playerGrime<40&&washRun.MealNow-startWash>=5.99f,
                "actual same ordinary infected is harmless in Baby mode");
            washRun.enemies.Clear();washRun.difficulty=0;washRun.playerGrime=80;startWash=washRun.MealNow;
            var foreign=new Expedition();
            Need(washRun.TakeShower(foreign.ByKey(20).Find(Fixture.Shower))=="Find a safe reachable wash fixture","foreign same-ID fixture cannot wash");
            washRun.X=shower.house.x+shower.house.w+.1f;washRun.Z=shower.Z;
            Need(washRun.TakeShower(shower)=="Find a safe reachable wash fixture"&&washRun.MealNow==startWash,"outside wall cannot wash through");
            Need(wardrobes==70,"all 70 actual ordinary wardrobes");
            var wardrobe=washRun.ByKey(21).Find(Fixture.Wardrobe);
            Need(ResidentialIdentity.DetailedWardrobe(wardrobe),"actual Oak ordinary wardrobe");
            BathWaterChecks.Stand(washRun,wardrobe);washRun.enemies.Clear();
            int beforeStock=wardrobe.state.stock,beforeClothes=washRun.bag.Count(wardrobe.loot);
            Need(beforeStock==1,"original finite clothes stock");
            washRun.Act(wardrobe,"Open");washRun.Act(wardrobe,"Search");washRun.Travel(4);
            Need(wardrobe.state.open&&wardrobe.state.searched,"actual opened and timed search");
            washRun.Act(wardrobe,"Take");
            Need(wardrobe.state.stock==0&&washRun.bag.Count(wardrobe.loot)==beforeClothes+1,"exact original one garment gained");
            washRun.Act(wardrobe,"Take");
            Need(wardrobe.state.stock==0&&washRun.bag.Count(wardrobe.loot)==beforeClothes+1,"decorative garment meshes never create extra loot");
            // Existing actual ordinary washers have one recoverable garment
            // and an optional two-bottle machine wash, never repeat loot.
            var laundryRun=new Expedition{scares=false,silence=999,minutes=600,finiteResidentialTaps=true};
            Need(laundryRun.EnableResidentialIdentity(),"real household laundry layout");
            Fitting machine=null;int washers=0;
            foreach(var ground in laundryRun.parcels)foreach(var home in new[]{ground,ground.above})
                if(home!=null)foreach(var f in home.items)if(Expedition.HouseholdWasher(f))
                {
                    washers++;
                    Need(ResidentialIdentity.FurnitureModel(f,"Washer")=="ResidenceWasher"&&ResidentialIdentity.FurnitureVariant(f)==ResidentialIdentity.WallVariant(f.house),"actual washer gets fitted cabinet palette");
                    if(machine==null&&home.Level==0&&home.Find(Fixture.Panel)!=null&&home.MainsAvailable)machine=f;
                }
            Need(machine!=null&&washers==9&&machine.id==2129,"all nine existing household machines and actual Oak washer");
            BathWaterChecks.Stand(laundryRun,machine);laundryRun.enemies.Clear();
            laundryRun.playerGrime=90;float startLaundry=laundryRun.MealNow;
            laundryRun.enemies.Add(new Infected(909901,laundryRun.X+.8f,laundryRun.Z){level=laundryRun.level,intent=Intent.Hunt});
            Need(laundryRun.RecoverWasherCloth(machine)=="Find a safe reachable wash fixture"&&!machine.state.spent&&laundryRun.MealNow==startLaundry,
                "real hostile proximity denies recovery");
            laundryRun.enemies.Clear();
            var foreignWasher=new Expedition().ByKey(machine.house.id).items.Find(f=>f.id==machine.id);
            Need(laundryRun.RecoverWasherCloth(foreignWasher)=="Find a safe reachable wash fixture","foreign fixture cannot generate cloth");
            Need(laundryRun.MachineWash(machine)=="Clear the trapped cloth first","real drum blocks wash until cleared");
            int clothBefore=laundryRun.bag.Count(Item.Cloth),oldLimit=laundryRun.bag.limit;
            laundryRun.bag.limit=laundryRun.bag.Load;
            Need(laundryRun.RecoverWasherCloth(machine)=="Pack full"&&!machine.state.spent&&laundryRun.MealNow==startLaundry,
                "full pack retains actual original uniform");
            laundryRun.bag.limit=oldLimit;
            laundryRun.Act(machine,Expedition.SalvageWasherClothAction);
            Need(machine.state.spent&&machine.state.open&&laundryRun.bag.Count(Item.Cloth)==clothBefore+1&&laundryRun.MealNow-startLaundry>=2.99f&&
                laundryRun.WasherInspect(machine)=="The drum is empty.","one actual garment, paid time and persisted spent state");
            Need(laundryRun.RecoverWasherCloth(machine)=="The drum is empty."&&laundryRun.bag.Count(Item.Cloth)==clothBefore+1,"no repeated cloth");
            var panel=machine.house.Find(Fixture.Panel);panel.state.on=false;
            Need(laundryRun.MachineWash(machine)=="Need a powered washer","actual loss of power denies wash");
            panel.state.on=true;Need(machine.house.Power,"actual original household power");
            while(laundryRun.bag.Take(Item.Water)){}
            Need(laundryRun.MachineWash(machine)=="Need two clean water"&&laundryRun.playerGrime==90,"no free machine wash");
            Need(laundryRun.bag.Add(Item.Water,2),"test two actual carried clean bottles");
            startLaundry=laundryRun.MealNow;laundryRun.Act(machine,Expedition.MachineWashAction);
            Need(laundryRun.notice=="Machine wash complete"&&laundryRun.playerGrime==0&&laundryRun.wetness>=20&&
                laundryRun.bag.Count(Item.Water)==0&&laundryRun.MealNow-startLaundry>=13.99f&&!machine.state.open,"actual machine wash spends two bottles and time, leaves damp cloth");
            // Actual Oak is on Ash Terraces feeder; the day-31 outage
            // begins at 07:00. Forecast refusal must occur before any cost.
            laundryRun.day=31;laundryRun.minutes=415;laundryRun.clockResidual=0;laundryRun.playerGrime=90;laundryRun.enemies.Clear();
            Need(machine.house.Power&&laundryRun.bag.Add(Item.Water,2),"actual powered Oak five minutes before rolling outage");
            float forecastAt=laundryRun.MealNow;int forecastWater=laundryRun.bag.Count(Item.Water);
            Need(laundryRun.MachineWash(machine)=="Power will fail before laundry finishes"&&laundryRun.MealNow==forecastAt&&laundryRun.bag.Count(Item.Water)==forecastWater&&laundryRun.playerGrime==90,
                "actual forecast rejects an incomplete washer cycle before time/water is spent");
            laundryRun.minutes=406;laundryRun.clockResidual=0;
            Need(machine.house.Power&&laundryRun.MachineWash(machine)=="Machine wash complete"&&!machine.house.Power&&laundryRun.playerGrime==0&&laundryRun.bag.Count(Item.Water)==forecastWater-2&&laundryRun.minutes==420,
                "actual wash finishing exactly on real mains outage boundary is not lost");
            var saveLaundry=new Expedition{residentialLayoutVersion=ResidentialIdentity.Version,finiteResidentialTaps=true,scares=false};
            saveLaundry.changes.Add(machine.state);Need(saveLaundry.RestoreCounty(),"real existing washer change is save compatible");
            var savedMachine=saveLaundry.ByKey(machine.house.id).items.Find(f=>f.id==machine.id);
            Need(savedMachine.state.spent&&saveLaundry.WasherInspect(savedMachine)=="The drum is empty.","no restored duplicate uniform");
            Console.WriteLine("Household laundry: "+washers+" actual ordinary machines; fixture "+machine.id+" "+machine.house.name+", one recovery, full pack, exact paid machine wash, finite taps and save restore passed");
            Need(beds==102,"102 actual ordinary fitted beds");
            Need(hampers==15,"15 existing ordinary laundry hampers fitted");
            var hamperRun=new Expedition{scares=false,silence=999,minutes=600};Need(hamperRun.EnableResidentialIdentity(),"hamper actual layout");
            var hamper=hamperRun.ByKey(21).Find(Fixture.Laundry);Need(ResidentialIdentity.DetailedHamper(hamper),"actual Oak laundry hamper");
            BathWaterChecks.Stand(hamperRun,hamper);hamperRun.enemies.Clear();int hamperStock=hamper.state.stock,initialCloth=hamperRun.bag.Count(hamper.loot);
            Need(hamperStock>0,"actual original cloth stock remains");
            if(!hamper.state.open)hamperRun.Act(hamper,"Open");Need(hamper.state.open&&hamper.state.stock==hamperStock,"opening lid does not grant stock");
            hamperRun.Act(hamper,"Search");hamperRun.Travel(4);Need(hamper.state.searched,"actual timed search reveals original hamper stock");hamperRun.Act(hamper,"Take");Need(hamper.state.stock==hamperStock-1&&hamperRun.bag.Count(hamper.loot)==initialCloth+1,"taking actual existing cloth consumes finite stock");
            hamperRun.Act(hamper,"Close");Need(!hamper.state.open&&hamper.state.stock==hamperStock-1,"closing lid preserves finite state");
            Console.WriteLine("Residence hampers: "+hampers+" existing hollow containers; actual opening/taking/closing original stock verified");
            Need(clocks==15,"15 actual existing ordinary clocks fitted");
            var clockRun=new Expedition{scares=false,silence=999,minutes=375};Need(clockRun.EnableResidentialIdentity(),"clock actual layout");
            var tableClock=clockRun.ByKey(21).Find(Fixture.Clock);Need(ResidentialIdentity.DetailedClock(tableClock),"Oak actual clock fixture");
            BathWaterChecks.Stand(clockRun,tableClock);clockRun.enemies.Clear();clockRun.Act(tableClock,"Inspect");
            Need(clockRun.notice=="Clock reads 6:15","clock actual physical fixture approach and unchanged time reading");Console.WriteLine("Residence clocks: "+clocks+" existing tabletop clocks with deterministic real-clock hands");
            return beds+" fitted single beds, "+wardrobes+" fitted wardrobes, "+showers+" actual detailed showers, "+updated+" versioned floors, "+mirrored+" mirrored, "+rearranged+" rearranged ("+changedGroups+" accepted real groups), "+protectedCount+
                " protected original floors, "+art+" differentiated art floors, "+finishes.Count+" finishes, "+variants.Count+" palettes";
        }
    }
}
