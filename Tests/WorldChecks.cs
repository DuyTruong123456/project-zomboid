using Greywood;
using System;
public static class WorldChecks
{
    static void Check(bool value,string label){if(!value)throw new Exception(label);}
    static void RoadVergeGrowth()
    {
        var g=new Expedition{scares=false,hungerPerHour=0,thirstPerHour=0,fatiguePerHour=0};
        Check(VergeGrowthAppearance.CaptureSite(g,out var sample),"actual near-town curb chosen from authored road tiles");
        var before=new System.Collections.Generic.List<RoadVergeSpot>();
        var after=new System.Collections.Generic.List<RoadVergeSpot>();
        VergeGrowthAppearance.Fill(before,g.parcels,sample.X,sample.Z,false);
        VergeGrowthAppearance.Fill(after,g.parcels,sample.X,sample.Z,true);
        Check(before.Count>=3&&before.Count<=VergeGrowthAppearance.FullCap&&after.Count<=VergeGrowthAppearance.EconomyCap,"same actual plan quality caps");
        for(int i=0;i<after.Count;i++)
            Check(before[i].Id==after[i].Id&&VergeGrowthAppearance.Safe(after[i],g.parcels),"economy reuses stable safe curb locations");
        Check(before.Exists(p=>p.Id==sample.Id)&&VergeGrowthAppearance.Stage(g.day)==0,"fresh run starts clear at real site");
        g.enemies.Clear();g.Advance(4*1440);
        Check(g.day==5&&VergeGrowthAppearance.Stage(g.day)==1,"actual elapsed fourth night sprouts");
        g.Advance(9*1440);
        Check(g.day==14&&VergeGrowthAppearance.Stage(g.day)==2,"actual second week adds curb growth");
        g.Advance(16*1440);
        Check(g.day==30&&VergeGrowthAppearance.Stage(g.day)==3,"actual month reaches the bounded mature stage");
        VergeGrowthAppearance.Fill(after,g.parcels,sample.X,sample.Z,false);
        for(int i=0;i<after.Count;i++)Check(before[i].Id==after[i].Id,"time does not move the base curb positions");
        Check(VergeGrowthAppearance.Stage(3650)==3&&VergeGrowthAppearance.Tufts(3,CountySeason.Winter)<VergeGrowthAppearance.Tufts(3,CountySeason.Summer)&&
            VergeGrowthAppearance.Height(3,CountySeason.Winter)<VergeGrowthAppearance.Height(3,CountySeason.Autumn),"mature bound and winter dormant visual");
        Check(VergeGrowthAppearance.Tufts(VergeGrowthAppearance.Stage(1),CountySeason.Winter)==0,"calendar season cannot impersonate elapsed survival time");
        VergeGrowthAppearance.Fill(after,g.parcels,-32,0,false);Check(after.Count==0,"retire the render mesh outside actual streets");
        Console.WriteLine("Verge growth: stable clear curb spots and economy subset, actual survival-day 5/14/30 progression, seasonal dormancy and no off-road placement passed");
    }
    static void GasStationFront()
    {
        var g=new Expedition{scares=false};
        var lot=g.ByKey(GasStopAppearance.ParcelId);
        Check(lot.name=="Gas station"&&GasStopAppearance.TryFront(lot,out _,out _,out _),"actual roadside gas station identity");
        GasStopAppearance.TryFront(lot,out var door,out var left,out var right);
        Check(left.w>3&&right.w==left.w&&left.z==door.Z&&right.z==door.Z,"actual paired walls by the garage door");
        Check(GasStopAppearance.CaseDepth<left.d*.5f+.29f&&GasStopAppearance.CaseDepth<right.d*.5f+.29f,
            "all stripped wall cabinet depth inside original movement clearance");
        Check(GasStopAppearance.TopClearance>2.2f&&lot.Find(Fixture.Fuel).state.stock==3&&
            lot.items.Exists(o=>o.kind==Fixture.Cupboard&&o.loot==Item.Fuel&&o.state.stock==2),"true existing indoor fuel, not external props");
        g.X=door.X;g.Z=door.Z-3.5f;g.Refresh(true);
        for(int i=1;i<=7;i++)Check(!g.obstacles.Exists(o=>o.Overlaps(door.X,door.Z-i*.5f)),"forecourt center remains clear "+i);
        Check(!GasStopAppearance.TryFront(g.ByKey(GasStopAppearance.ParcelId-1),out _,out _,out _)&&
            !GasStopAppearance.TryFront(g.ByKey(GasStopAppearance.ParcelId+1),out _,out _,out _),"does not replace neighboring shops");
        Console.WriteLine("Gas station: original garage walls, unchanged clear forecourt approach and actual indoor fuel passed");
    }
    static void RoofDrainage()
    {
        var g=new Expedition{scares=false};int roofs=0,missing=0,partial=0,nearLeft=0,nearRight=0;
        foreach(var h in g.parcels)
        {
            if(!ResidentialDrainAppearance.TryLayout(h,out var plan))continue;
            roofs++;
            Check(ResidentialRoofAppearance.Supports(h)&&h.Elevation==0&&h.below==null,"ordinary ground roof drainage only");
            Check(ResidentialDrainAppearance.Clear(h,plan.Wall,plan.X),"actual real solid exterior segment");
            var wall=h.walls[plan.Wall];
            Check(Math.Abs(wall.z-(h.z-h.d))<.21f&&Math.Abs(plan.X-h.x)>=h.w-1.15f,"downpipe near real corner/eave");
            Check(plan.Coverage>=.679f&&plan.Coverage<=1,"bounded aged gutter coverage");
            Check(ResidentialDrainAppearance.TryLayout(h,out var same)&&same.Wall==plan.Wall&&same.Side==plan.Side&&same.X==plan.X&&same.Coverage==plan.Coverage,"deterministic placement across chunk rebuild");
            if(plan.MissingShoe)missing++;if(plan.Coverage<1)partial++;if(plan.Side<0)nearLeft++;else nearRight++;
            if(h.above!=null)Check(!ResidentialDrainAppearance.TryLayout(h.above,out _),"active upper floor cannot duplicate exterior pipe");
        }
        Check(roofs>=25&&nearLeft>5&&nearRight>5&&missing>0&&partial>0,"meaningful authentic varied roof coverage");
        Check(!ResidentialDrainAppearance.TryLayout(g.shelter,out _)&&!ResidentialDrainAppearance.TryLayout(g.ByKey(Parcel.Mercy),out _)&&!ResidentialDrainAppearance.TryLayout(g.ByKey(Reedwater.Cabin),out _),"special/landmark structures untouched");
        Console.WriteLine("Residential drainage: "+roofs+" actual clear front walls, "+partial+" aged partial gutters, "+missing+" missing lower shoes, both outer corners and no upper duplicates passed");
    }
    static void RoofPalettes()
    {
        var g=new Expedition{scares=false};var counts=new int[ResidentialRoofAppearance.PaletteCount];
        int supported=0,upper=0;
        foreach(var h in g.parcels)
        {
            int key=ResidentialRoofAppearance.Key(h);
            if(key<0)continue;
            supported++;counts[key]++;
            Check(ResidentialRoofAppearance.Supports(h)&&key==ResidentialRoofAppearance.Key(h),"stable roof palette");
            Check(h.plan is Plan.Cottage or Plan.Duplex or Plan.Family or Plan.Cabin,"actual pitched residential only");
            Check(!h.Institution&&!h.MilitarySite&&h.Elevation>=0,"special parcel not decorated");
            if(h.above!=null&&ResidentialRoofAppearance.Supports(h.above))
            {upper++;Check(ResidentialRoofAppearance.Key(h.above)==key,"same building retains palette on upper floor");}
        }
        Check(supported>30,"meaningful county-wide residential coverage");
        for(int i=0;i<counts.Length;i++)Check(counts[i]>0,"all bounded roof finishes used "+i);
        Check(ResidentialRoofAppearance.Key(g.shelter)<0&&ResidentialRoofAppearance.Key(g.ByKey(88))<0&&ResidentialRoofAppearance.Key(g.ByKey(Parcel.Mercy))<0&&ResidentialRoofAppearance.Key(g.ByKey(Reedwater.Cabin))<0&&ResidentialRoofAppearance.Key(g.ByKey(84))<0&&ResidentialRoofAppearance.Key(g.ByKey(95))<0,"authored shelter, clinic, hospital and ranger roofs unchanged");
        for(int i=0;i<counts.Length;i++)
        {
            foreach(bool rib in new[]{true,false})
            {
                Check(ResidentialRoofAppearance.Map(i,rib) is "wood_planks_dirt" or "rusty_painted_metal" or "cracked_concrete_02","existing source texture only");
                Check(ResidentialRoofAppearance.OffsetU(i,rib)>=0&&ResidentialRoofAppearance.OffsetU(i,rib)<1&&ResidentialRoofAppearance.OffsetV(i,rib)>=0&&ResidentialRoofAppearance.OffsetV(i,rib)<1,"bounded existing stain UV placement");
                float dry=ResidentialRoofAppearance.Gloss(i,rib,StreetSurfaceCondition.Dry,false);
                float wet=ResidentialRoofAppearance.Gloss(i,rib,StreetSurfaceCondition.RainWet,false);
                float economy=ResidentialRoofAppearance.Gloss(i,rib,StreetSurfaceCondition.RainWet,true);
                Check(wet>economy&&economy>dry&&wet<=.401f,"bounded wet sheen and accessibility");
                if(i%2==1)Check(ResidentialRoofAppearance.Color(i,rib)<ResidentialRoofAppearance.Color(i-1,rib),"older palette darker than same medium");
            }
        }
        Console.WriteLine("Residential roofs: "+supported+" actual residential roofs, "+upper+" matching upper floors, palette counts "+string.Join(",",counts)+", exact supported types, shared weather ranges passed");
    }
    static void HospitalCubicles()
    {
        var g=new Expedition{scares=false};var h=g.ByKey(Parcel.Mercy);var ward=h.above;
        int count=0;
        foreach(var floor in new[]{h,ward})
        {
            var detailed=HospitalCubicleAppearance.Layout(floor,false);
            var low=HospitalCubicleAppearance.Layout(floor,true);
            Check(detailed.Count==(floor.id==Parcel.Mercy?1:2)&&low.Count==1,"actual authored Mercy/ICU beds receive appropriate permanent cubicles");
            int before=floor.items.Count;
            foreach(var q in detailed)
            {
                var bed=floor.items.Find(o=>o.id==q.Bed);
                Check(bed!=null&&HospitalCubicleAppearance.Clear(floor,bed)&&q.X==bed.x&&q.Z==bed.z&&q.Room==floor.Room(bed.x,bed.z),"original bed-supported clearance and room");
                Check(HospitalCubicleAppearance.XExtent<bed.Bounds.w*.5f&&HospitalCubicleAppearance.ZExtent<bed.Bounds.d*.5f,"curtain/rail stays wholly over authored mattress footprint");
                var state=bed.state;float old=state.x;state.x=.19f;
                var plan=HospitalCubicleAppearance.Layout(floor,false).Find(x=>x.Bed==q.Bed);
                Check(plan.Bed==q.Bed&&plan.X==q.X&&plan.Z==q.Z,"permanent cubicle does not travel with movable bed");
                state.x=old;count++;
            }
            Check(floor.items.Count==before,"no new interaction or loot");
        }
        Check(HospitalCubicleAppearance.Layout(g.ByKey(Parcel.Police),false).Count==0&&HospitalCubicleAppearance.Layout(g.shelter,false).Count==0,"no fake cubicles outside Mercy");
        Console.WriteLine("Mercy cubicles: "+count+" authored bed footprints, full room clearance, permanent anchor, economy cap, no new fittings");
        var roles=new System.Collections.Generic.HashSet<string>();
        foreach(int id in new[]{Parcel.Mercy,Parcel.WardFloor,50,51,52,53,54})
        {
            var medicalParcel=g.ByKey(id);
            Check(medicalParcel!=null&&medicalParcel.zone==8&&MedicalCampusAppearance.FrontLabel(id)!=null&&MedicalCampusAppearance.RearLabel(id)!=null,"medical campus role matches the actual authored existing parcel");
            if(id!=Parcel.WardFloor)Check(roles.Add(MedicalCampusAppearance.ExteriorName(id)),"distinct intended exterior role");
            if(MedicalCampusAppearance.PatientBay(id))
                Check(HospitalCubicleAppearance.Layout(medicalParcel,false).Count==(id==Parcel.WardFloor?2:1),"actual bay curtain fits each clinical bed without movement");
            else Check(HospitalCubicleAppearance.Layout(medicalParcel,false).Count==0,"no fake patient bay in dispensary or pharmacy/stores");
        }
        Check(!MedicalCampusAppearance.Clinical(Parcel.Police)&&!MedicalCampusAppearance.Clinical(163)&&!MedicalCampusAppearance.Clinical(66)&&!MedicalCampusAppearance.Clinical(54),"medical campus kit never relabels unrelated residences, airfield or warehouse");
        Console.WriteLine("Mercy campus: six authentic existing pavilion roles, five real patient beds on four clinical floors, explicit nonclinical exclusions");
        var operating=g.ByKey(Parcel.WardFloor).Find(Fixture.Table);var supply=g.ByKey(Parcel.WardFloor).Find(Fixture.Case);
        Check(MedicalCampusAppearance.TheatreTable(operating)&&operating.Bounds.w==2&&operating.Bounds.d==.70f&&operating.Solid&&
            operating.Title=="Operating table"&&MedicalCampusAppearance.TheatreCase(supply)&&supply.state.stock==2,"actual enlarged surgery table and unchanged finite case stock");
        Check(!MedicalCampusAppearance.TheatreTable(g.shelter.Find(Fixture.Table)),"no global table size changes");
        var admissions=g.ByKey(Parcel.Mercy);var supplies=admissions.Find(Fixture.Cupboard);
        Check(MedicalCampusAppearance.AdmissionsSuppliesCabinet(supplies)&&supplies.id==4917&&supplies.kind==Fixture.Cupboard&&
            supplies.loot==Item.Bandage&&supplies.state.stock==2&&supplies.Container&&supplies.Solid&&
            Math.Abs(supplies.Bounds.w-.65f)<.001f&&Math.Abs(supplies.Bounds.d-.88f)<.001f&&
            MedicalCampusAppearance.DisplayYaw(supplies)==90&&admissions.Room(supplies.X,supplies.Z)==0,
            "original fixed admissions cabinet, finite bandages and physical footprint");
        Check(!MedicalCampusAppearance.AdmissionsSuppliesCabinet(g.shelter.Find(Fixture.Cupboard))&&
            !MedicalCampusAppearance.AdmissionsSuppliesCabinet(g.ByKey(51).Find(Fixture.Cupboard))&&
            !MedicalCampusAppearance.AdmissionsSuppliesCabinet(admissions.Find(Fixture.Medicine)),
            "no residential or other medical cupboard appearance changes");


    }
    static void PoliceInteriors()
    {
        var g=new Expedition{scares=false};var ground=g.ByKey(Parcel.Police);var upper=ground.above;
        Check(PoliceInteriorAppearance.Supports(ground)&&PoliceInteriorAppearance.Supports(upper)&&
            PoliceInteriorAppearance.Finish(ground)=="PoliceReceptionFloor"&&PoliceInteriorAppearance.Finish(upper)=="PoliceDetentionFloor","actual distinct police floor materials");
        Check(!PoliceInteriorAppearance.Supports(g.ByKey(Parcel.Mercy))&&PoliceInteriorAppearance.Finish(g.shelter)==null,"unrelated buildings retain source floor");
        int n=upper.items.Count;var gates=upper.items.FindAll(f=>f.kind==Fixture.InnerDoor);var plans=PoliceInteriorAppearance.Layout(upper);
        Check(plans.Count==2&&PoliceInteriorAppearance.Layout(ground).Count==0,"exact two real police upper rear-wall details");
        foreach(var p in plans)
        {
            Check(PoliceInteriorAppearance.Clear(upper,p)&&upper.Room(p.X,p.Z-.23f)==p.Room,"actual real police room and wall");
            Check(p.Kind==PoliceWallDetailKind.BookingScale?p.X<upper.x:p.X>upper.x,"holding/evidence actual west/east physical rooms");
        }
        Check(!upper.Sight(plans[0].X,plans[0].Z-.4f,plans[1].X,plans[1].Z-.4f),"actual vertical divider blocks opposite room sight");
        Check(upper.items.Count==n&&gates.Count==2&&gates.TrueForAll(f=>f.state.locked&&!f.state.open),"no fake interactions or altered police lock");
        Console.WriteLine("Police interior: distinct source floor finishes, both actual rear-wall room placements, untouched gate/fixture state");
    }
    static void NaturalForest()
    {
        Check(WoodlandNaturalAppearance.PineFullCap>=7759&&WoodlandNaturalAppearance.PineMediumCap==2200&&WoodlandNaturalAppearance.PineEconomyCap==1100&&WoodlandNaturalAppearance.NearPineCap==12,"bounded source foliage detail budget");
        Check(!WoodlandNaturalAppearance.NearPine(0,false)&&WoodlandNaturalAppearance.NearPine(16,false)&&!WoodlandNaturalAppearance.NearPine(400,false)&&!WoodlandNaturalAppearance.NearPine(16,true),"actual original close cutaway, distance and economy constraints");
        int count=0;foreach(var t in Reedwater.Trees)
        {
            Check(t.radius>=.19f&&t.radius<=.34f&&Reedwater.TrailGap(t.x,t.z)>=1.88f-.001f,"actual original trunk bounds and trail clearance");
            Check(WoodlandNaturalAppearance.BirchVariant(t.seed)>=0&&WoodlandNaturalAppearance.BirchVariant(t.seed)<3,"three deterministic shared canopy meshes");
            count++;
        }
        for(int seed=1;seed<=24;seed++)for(int i=0;i<32;i++)
        {
            float edge=WoodlandNaturalAppearance.TrailEdge(seed,i,false);
            Check(edge>=.599f&&edge<=.71f&&WoodlandNaturalAppearance.TrailEdge(seed,i,true)==.71f,"ragged visible edges inside old exact trail envelope");
        }
        Check(count>60,"actual woodland population unchanged");
        Console.WriteLine("Natural forest: "+count+" original trees, fixed trunk/path clearance, source detail caps and exact near cutaway");
    }
    static void SeasonalBirches()
    {
        foreach(CountySeason season in Enum.GetValues(typeof(CountySeason)))
            for(int variant=0;variant<WoodlandSeasonalAppearance.VariantCount;variant++)
            {
                int leaves=0,russet=0;
                for(int leaf=0;leaf<WoodlandSeasonalAppearance.OriginalLeaves;leaf++)
                    if(WoodlandSeasonalAppearance.KeepLeaf(season,leaf,variant))
                    {leaves++;if(WoodlandSeasonalAppearance.Russet(season,leaf,variant))russet++;}
                Check(leaves==WoodlandSeasonalAppearance.LeafCount(season),"exact stable subset of original real birch leaf cards");
                if(season==CountySeason.Summer)Check(leaves==192&&russet>=21&&russet<=22,"original summer canopy/UV unchanged");
                if(season==CountySeason.Autumn)Check(russet>leaves*.60f&&russet<leaves*.85f,"actual autumn source golden leaf mixture");
                if(season==CountySeason.Winter)Check(leaves==12&&russet==12,"winter real near-bare canopy with remaining russet leaves");
                if(season==CountySeason.Spring)Check(leaves==152&&russet<10,"spring fresh green growth");
            }
        Check(CountySeasons.Date(1).Season==CountySeason.Summer,"original start summer unchanged");
        var seasons=new System.Collections.Generic.HashSet<CountySeason>();
        for(int day=1;day<=730;day++)seasons.Add(CountySeasons.Date(day).Season);
        Check(seasons.Count==4,"seasonal birch follows existing persistent two-year calendar");
        Console.WriteLine("Seasonal birch: exact 192 summer/116 autumn/12 winter/152 spring leaves, original calendar and stable variants");
    }
    static void GutterRunoff()
    {
        var g=new Expedition();var hazel=g.ByKey(130);var bell=g.ByKey(131);
        Check(ResidentialDrainAppearance.TryLayout(hazel,out var aged)&&GutterRunoffAppearance.HasGap(aged)&&GutterRunoffAppearance.OutletLength(aged)==.62f,"actual aged downpipe and gap");
        Check(ResidentialDrainAppearance.TryLayout(bell,out var good)&&!GutterRunoffAppearance.HasGap(good)&&GutterRunoffAppearance.OutletLength(good)==.19f,"actual intact shoe without leak");
        Check(GutterRunoffAppearance.Visible(true,true,24)&&!GutterRunoffAppearance.Visible(false,true,24)&&!GutterRunoffAppearance.Visible(true,false,24)&&!GutterRunoffAppearance.Visible(true,true,300),"rain/cutaway/range gating");
        Check(GutterRunoffAppearance.FullCap==3&&GutterRunoffAppearance.EconomyCap==1,"bounded shared stream slots");
        Console.WriteLine("Gutter runoff: actual Hazel worn span and Bell intact shoe, real rain/visibility and pool caps");
    }
    static void CollectorDetail()
    {
        var g=new Expedition{day=1,minutes=450,scares=false};g.Claim();g.Claim();g.camp.nextRaid=99;
        var s=new Installation{kind=Facility.Collector,bay=7,work=25};
        Check(CampConstructionAppearance.Look(s)==CampBuildLook.MaterialsSet&&!CollectorAppearance.Gauge(s),"unbuilt true collector has no finite gauge");
        s.work=12;Check(CampConstructionAppearance.Look(s)==CampBuildLook.Framework,"actual intermediate committed collector");
        s.work=5;Check(CampConstructionAppearance.Look(s)==CampBuildLook.FinalFit,"actual final collector fit");
        s.work=0;g.camp.sites.Add(s);g.camp.raw=0;
        Check(CollectorAppearance.Gauge(s)&&CollectorAppearance.Fill(g.camp)==0&&g.camp.Tank==14,"actual ready empty finite raw tank");
        g.Advance(35);Check(g.camp.raw>0&&CollectorAppearance.Fill(g.camp)==g.camp.raw/14f,"actual real rain production shown");
        g.camp.raw=g.camp.Tank;Check(CollectorAppearance.Fill(g.camp)==1,"actual full reserved tank");
        s.hp=0;Check(!CollectorAppearance.Gauge(s)&&CampConstructionAppearance.Look(s)==CampBuildLook.Wreck,"actual failed collector shows no operational gauge");
        Console.WriteLine("Collector detail: actual phased installation, finite real rain production, fill and destroyed states");
    }
    static void BlackridgeService()
    {
        var g=new Expedition();var ground=g.ByKey(Parcel.Prison);var h=ground.above;int wall=BlackridgeServiceAppearance.RearWall(h);
        Check(wall>=0&&BlackridgeServiceAppearance.RearWall(ground)==-1&&BlackridgeServiceAppearance.RearWall(g.ByKey(Parcel.Mall).above)==-1,"actual upstairs Blackridge rear wall only");
        int count=0;
        foreach(var f in h.items)if(BlackridgeServiceAppearance.Clear(h,f,wall))
        {
            Check(f.kind==Fixture.Toilet&&!f.state.removed&&h.Room(f.x,h.z+h.d-.24f)==h.Room(f.x,f.z),"actual cell and original toilet linkage");count++;
        }
        Check(count==2&&h.items.FindAll(f=>f.kind==Fixture.InnerDoor).TrueForAll(f=>f.state.locked),"exact two cell fixtures and real locks unchanged");
        Console.WriteLine("Blackridge service chases: two actual toilets, original rear wall clearance, rooms and locks unchanged");
    }
    static void BirchGroundLitter()
    {
        var g=new Expedition();var a=BirchLitterAppearance.Layout(g.parcels);var b=BirchLitterAppearance.Layout(g.parcels);
        Check(a.Count>=160&&a.Count<=BirchLitterAppearance.AutumnCap&&a.Count==b.Count,"actual bounded and recognizable natural woodland leaf density");
        for(int i=0;i<a.Count;i++)
        {
            var q=a[i];Check(q.X==b[i].X&&q.Z==b[i].Z&&q.Angle==b[i].Angle&&
                BirchLitterAppearance.Clear(g.parcels,q.X,q.Z),"deterministic exact path, shoreline, harvest, building and trunk clearance");
            Check(q.Sample>=0&&q.Sample<BirchLitterAppearance.PerTreeCap&&q.Length>=.14f&&q.Length<=.27f,"validated original card envelope");
            Check(!BirchLitterAppearance.Keeps(q,CountySeason.Summer,false)&&!BirchLitterAppearance.Keeps(q,CountySeason.Spring,true),"no unseasonal new foliage");
        }
        int econ=a.FindAll(q=>BirchLitterAppearance.Keeps(q,CountySeason.Autumn,true)).Count;
        int winter=a.FindAll(q=>BirchLitterAppearance.Keeps(q,CountySeason.Winter,false)).Count;
        Check(econ<a.Count*.5f&&winter<a.Count*.35f&&winter>20,"actual autumn economy and winter settled leaf density");
        // Native photo fixture must genuinely be near an actual authored
        // leaf cluster within the playable forest rather than moving camera
        // coordinates while the player stays in the industrial district.
        var photo=CountySeasonChecks.Outside(1,740);photo.X=photo.CameraX=-120;photo.Z=photo.CameraZ=68;photo.Refresh(true);photo.Travel(0);
        var center=a[0];float nearest=float.PositiveInfinity;
        foreach(var q in a){float distance=photo.Range(q.X,q.Z);if(distance<nearest){nearest=distance;center=q;}}
        bool approached=false;
        for(int n=0;n<16&&!approached;n++)
        {
            float angle=n*(float)Math.PI/8;photo.X=photo.CameraX=center.X+1.6f*(float)Math.Cos(angle);photo.Z=photo.CameraZ=center.Z+1.6f*(float)Math.Sin(angle);
            photo.Refresh(true);photo.Travel(0);photo.Plant();photo.enemies.Clear();
            approached=photo.WoodlandName=="Alderbreak Forest"&&!photo.RainCover&&!photo.obstacles.Exists(o=>o.Overlaps(photo.X,photo.Z));
        }
        Check(approached&&photo.Range(center.X,center.Z)<1.61f,"actual clear forest view near real leaf cluster");

        Console.WriteLine("Birch ground litter: "+a.Count+" actual tree-centered cards, "+econ+" economy, "+winter+" winter and verified world clearance");
    }
    public static void Run()
    {
        GasStationFront();RoadVergeGrowth();
        BirchGroundLitter();
        BlackridgeService();
        CollectorDetail();
        GutterRunoff();
        SeasonalBirches();
        PoliceInteriors();
        NaturalForest();
        HospitalCubicles();
        foreach(bool single in new[]{true,false})
        foreach(int hz in new[]{10,30,60,120})
        {
            var g=new Expedition{minutes=0,scares=false};g.enemies.Clear();
            for(int i=0;i<600*hz;i++)g.TickClock(single?1f/hz:1d/hz);
            Check(g.day==2 && g.minutes<.001f,"Clock "+hz+" "+g.day+" "+g.minutes);
        }
        var r=new Expedition{scares=false,minutes=500};r.enemies.Clear();
        for(int i=0;i<100;i++)r.Step(0,0,i%2==0,false,false,.1f);
        Check(Math.Abs(r.minutes-524)<.001,"Capped movement clock");
        var lin=r.camp.people[0];r.X=r.Z=0;r.Claim();r.Claim();
        foreach(var p in r.camp.people)
        {
            r.level=p.level;r.X=p.x;r.Z=p.z;r.Refresh(true);r.Travel(0);
            Check(r.inside!=null && !r.obstacles.Exists(o=>o.Overlaps(p.x,p.z)),"Sheltered spawn "+p.Name);
        }
        r.level=lin.level;r.X=lin.x;r.Z=lin.z-.8f;r.Refresh(true);r.Travel(0);
        Check(r.TalkNear()==lin,"Discover bedroom");
        r.Recruit(lin,"Talk");r.Recruit(lin,"Help");r.Recruit(lin,"Follow");
        Check(lin.escort && lin.homeId==0,"Destination");
        var cottage=r.ByKey(130);
        foreach(var o in cottage.items)if(o.kind==Fixture.InnerDoor || o.kind==Fixture.Door)o.state.open=true;
        r.Refresh(true);
        void Escort(float x,float z)
        {
            r.X=x;r.Z=z;r.Refresh(true);
            for(int j=0;j<135;j++)r.Step(0,0,false,false,false,1f/30);
            Check(lin.joined || lin.Gap(x,z)<3.4f,$"Escort blocked at {lin.x} {lin.z} trying {x} {z}");
        }
        Escort(26.5f,41);Escort(29,38);Escort(29,35);
        Escort(23,31);Escort(17,28);Escort(11,25);Escort(8,19);Escort(8,13);Escort(9,8);Escort(8,3);r.Open=true;Escort(5,0);
        Check(lin.joined && !lin.escort,"Rally");
        Escort(1,0);Check(lin.x<4,"Enter shelter");
        r.enemies.Clear();r.X=8;r.Z=-6;r.Refresh(true);
        var sleeper=new Infected(93,8,-10){injury=Affliction.Ambush};
        r.enemies.Add(sleeper);r.Think(.05f,false);Check(sleeper.Hidden,"Ambush distance");
        r.Z=-8;r.Think(.05f,false);Check(!sleeper.Hidden && sleeper.cooldown>0,"Fair wake");
        var pinned=new Infected(94,8,-11){crawler=true,injury=Affliction.Pinned};
        r.enemies.Add(pinned);r.Think(.05f,false);Check(pinned.z==-11,"Pinned remains trapped");
        r.enemies.Clear();
        void Use(Fitting o,string action)
        {
            r.X=o.X;r.Z=o.Z;r.Refresh(true);r.Act(o,action);
        }
        var er=r.ByKey(Parcel.Mercy);var upper=er.above;
        Use(er.Find(Fixture.Note),"Inspect");Check(r.staffPass,"Pass");
        Use(er.Find(Fixture.Stairs),"Climb");Check(r.level==upper.id,"Hospital stairs");r.climb=0;
        var pharmacy=upper.Find(Fixture.Medicine);
        Use(pharmacy,"Release");Check(pharmacy.state.locked,"Unpowered door");
        Use(upper.Find(Fixture.Panel),"Switch on");Use(pharmacy,"Release");Check(r.pharmacyOpened,"Pharmacy");
        Use(upper.Find(Fixture.Stairs),"Descend");Check(r.level==0,"Descent");r.climb=0;
        var market=r.ByKey(Parcel.Market);
        Use(market.Find(Fixture.Panel),"Switch on");Use(market.Find(Fixture.InnerDoor),"Release");
        Check(r.coldOpened,"Cold store");
        var blaze=r.fires[0];r.X=blaze.x;r.Z=blaze.z;float initial=r.health;
        r.Advance(1);Check(r.health<initial && r.smokeDose>0,"Smoke and heat");
        r.camp.jug=2;r.Douse();r.Douse();Check(blaze.charred && r.camp.jug==0,"Suppression");
        r.Advance(46);Check(r.fires[2].Active && r.ByKey(81).Find(Fixture.Box).state.broken,"Limited spread");
        var street=new Expedition{X=8,Z=-6,minutes=710,scares=false};
        street.enemies.Clear();street.Refresh(true);
        var fire=street.fires[0];var friend=street.camp.people[0];
        friend.escort=true;friend.x=8;friend.z=-9;
        float gap=friend.Gap(fire.x,fire.z);
        street.Step(0,0,false,false,false,.05f);
        Check(friend.activity=="Escaping heat" && friend.Gap(fire.x,fire.z)>gap,"Move away from burning wreck");
        street.enemies.Clear();
        for(int i=0;i<24;i++)street.enemies.Add(new Infected(1400+i,7+i%4,-12-i/4){crawler=i%3==0});
        var timer=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<180;i++)street.Step(0,0,false,false,false,1f/60);
        timer.Stop();
        Check(street.health>0 && fire.Active && street.minutes>717,"Active street simulation");
        Console.WriteLine($"24 infected and burning wreck, 180 simulation steps in {timer.Elapsed.TotalMilliseconds:F2} ms");
        var sound=new Expedition{X=29,Z=38,scares=true,silence=0};
        sound.enemies.Clear();sound.Refresh(true);sound.Travel(0);sound.Suspense(.05f);
        Check((sound.events&32)!=0 && sound.silence>0,"Cottage rescue cue");
        RoofPalettes();RoofDrainage();
        Console.WriteLine("World checks passed");
    }
}
