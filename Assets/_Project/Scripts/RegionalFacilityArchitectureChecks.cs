using System;
using System.Collections.Generic;
using System.Linq;
namespace Greywood
{
    public static class RegionalFacilityArchitectureChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Regional facility architecture: "+why);}
        public static void Run()
        {
            var g=new Expedition();var tower=g.ByKey(RegionalFacilityArchitecture.RidgeWaterTower);var depot=g.ByKey(RegionalFacilityArchitecture.MarketWarehouse);var school=g.ByKey(RegionalFacilityArchitecture.EastSchoolAnnex);var playground=g.ByKey(RegionalFacilityArchitecture.AshPlayground);var shops=g.ByKey(RegionalFacilityArchitecture.SouthTerraceShops);
            Need(tower?.name=="Ridge water tower"&&tower.plan==Plan.Cabin&&depot?.name=="Market warehouse"&&depot.plan==Plan.Family&&school?.name=="East school annex"&&school.plan==Plan.Family&&playground?.name=="Ash playground"&&playground.plan==Plan.Family&&shops?.name=="South terrace shops"&&shops.plan==Plan.Family,"exact existing IDs and legacy plans");
            Need(g.parcels.Count(p=>RegionalFacilityArchitecture.Supports(p))==5,"only five actual authored parcels");
            foreach(var h in new[]{tower,depot,school,playground,shops})
            {
                float x=h.x,z=h.z,w=h.w,d=h.d;var doors=h.items.Where(f=>f.Passage).Select(f=>(f.id,f.x,f.z,f.state.open,f.state.stock)).ToArray();
                var stock=h.items.Select(f=>(f.id,f.kind,f.state.stock,f.state.condition,f.x,f.z)).ToArray();
                var walls=h.walls.ToArray();int count=h.items.Count;
                var parts=RegionalFacilityArchitecture.Parts(h);var entry=h.Find(Fixture.Door);
                Need(entry!=null&&Math.Abs(entry.X-h.x)<.01f&&Math.Abs(entry.Z-(h.z-h.d))<.01f,"real front entry anchor");
                Need(parts.Count>10&&parts.Count<90,"bounded structure count");
                foreach(var p in parts)
                {
                    Need(!string.IsNullOrEmpty(p.Name)&&p.W>0&&p.MinY>=-.001f&&p.MaxY<8&&p.MinX>=-h.w-.02f&&p.MaxX<=h.w+.02f,
                        "metric structure fits width/height: "+p.Name);
                    Need(p.MinZ>=-h.d-.81f&&p.MaxZ<=h.d+(p.GroundPaint?5.3f:.15f),"bounded frontage/rear projection "+p.Name);
                    if(p.GroundPaint)
                    {
                        Need(p.MinZ>h.d+1&&p.MaxX<-1.4f&&p.H<=.01f,"actual rear lawn paint clear of window approach");
                        g.X=h.x+p.X;g.Z=h.z+p.Z;g.level=0;g.Refresh(true);
                        foreach(float xx in new[]{p.MinX,p.MaxX})foreach(float zz in new[]{p.MinZ,p.MaxZ})
                            Need(!g.obstacles.Exists(b=>b.Overlaps(h.x+xx,h.z+zz)),"paint clear of actual obstacles");
                    }
                    if(p.MinY<2.31f&&p.MinZ<-h.d+.08f&&p.MaxZ>-h.d-.81f)
                        Need(p.MaxX<-1.05f||p.MinX>1.05f,"actual doorway clear: "+p.Name);
                    // Even the raised canopy or pipe must fit within the existing street envelope.
                    float gap=Math.Min(County.RoadsX.Min(lane=>Math.Max(h.x+p.MinX-lane,lane-h.x-p.MaxX)),
                        County.RoadsZ.Min(lane=>Math.Max(h.z+p.MinZ-lane,lane-h.z-p.MaxZ)));
                    Need(gap>=County.StreetHalfWidth-.01f,"no visual street projection: "+p.Name);
                }
                var patches=ResidentialIdentity.FloorPlan(h);
                Need(patches.Count>1&&patches.Any(p=>RegionalFacilityArchitecture.ServiceFloor(h,p))&&
                    patches.Any(p=>!RegionalFacilityArchitecture.ServiceFloor(h,p)),"front concrete, rear caretaker/wet finishes preserved");
                foreach(var p in patches.Where(p=>RegionalFacilityArchitecture.ServiceFloor(h,p)))
                    Need(p.front<=h.Divider+.01f,"actual service room only");
                Need(h.items.Count==count&&h.items.Select(f=>(f.id,f.kind,f.state.stock,f.state.condition,f.x,f.z)).SequenceEqual(stock)&&
                    h.items.Where(f=>f.Passage).Select(f=>(f.id,f.x,f.z,f.state.open,f.state.stock)).SequenceEqual(doors)&&
                    h.walls.SequenceEqual(walls)&&h.x==x&&h.z==z&&h.w==w&&h.d==d,"art is read-only; exact fixtures, walls, door, stock and footprint retained");
                g.X=entry.X;g.Z=entry.Z-1;g.level=0;g.scares=false;
                g.Refresh(true);
                Need(g.local.Exists(f=>f.id==entry.id),"real existing entrance presented");
                g.Act(entry,"Open");Need(entry.state.open&&g.Clear(g.X,g.Z,entry.X,entry.Z),"real entry opens through original action");
                g.Act(entry,"Close");Need(!entry.state.open,"real existing entry closes");
                Console.WriteLine($"{h.id} {h.name}: {parts.Count} bounded render-only structure parts, {count} existing fittings, {doors.Length} preserved passages, actual service/rear finishes + existing entry passed.");
            }
            var warehouse=depot.items.Where(f=>RegionalFacilityArchitecture.WarehouseModel(f)!=null).ToArray();
            Need(warehouse.Length==3&&warehouse.All(f=>f.id/100==depot.id&&f.state.id==f.id&&f.z<depot.Divider),"three unchanged front fixtures with depot-specific original models");
            Need(warehouse.Select(f=>f.kind).ToHashSet().SetEquals(new[]{Fixture.Table,Fixture.Bookcase,Fixture.Sofa}),"packing table, finite rack and real rest bench");
            Need(warehouse.All(f=>RegionalFacilityArchitecture.WarehouseTitle(f)==f.Title),"contextual title follows real fixture");
            var receiving=warehouse.Single(f=>f.kind==Fixture.Bookcase);
            Need(receiving.Container&&receiving.state.stock==3&&receiving.loot==Item.Journal&&receiving.Solid,"original finite record stock, same collision");
            receiving.state.open=true;receiving.state.searched=true;
            Need(receiving.Actions(g).Contains("Take")&&receiving.state.stock==3,"open actual rack exposes original finite goods");
            receiving.state.open=false;receiving.state.searched=false;
            Need(!receiving.Actions(g).Contains("Take")&&receiving.state.stock==3,"closed rack does not fabricate or reveal loot");
            Need(g.ByKey(97).items.All(f=>RegionalFacilityArchitecture.WarehouseModel(f)==null&&RegionalFacilityArchitecture.WarehouseTitle(f)==null),"do not relabel school or other family fixtures");
            var tank=RegionalFacilityArchitecture.Parts(tower);
            Need(tank.Count(p=>p.Name=="Steel bearing pad")==4&&tank.Count(p=>p.Name=="Cistern steel column")==4&&
                tank.Any(p=>p.Name=="Raised municipal storage tank"&&p.Shape==FacilityPartShape.Cylinder&&p.W>3&&p.MinY>5&&p.MaxY>7),"real raised tank with four supports");
            Need(tank.Where(p=>p.Name=="Steel bearing pad").All(p=>Math.Abs(p.MinY-RegionalFacilityArchitecture.FlatRoofHeight)<.015f),"bearing supports seat on roof");
            var depotParts=RegionalFacilityArchitecture.Parts(depot);
            Need(depotParts.Count(p=>p.Name=="Corrugated metal facade panel")==2&&depotParts.Any(p=>p.Name=="Personnel entry canopy")&&
                depotParts.Count(p=>p.Name=="Roof passive vent plinth")==2,"real utilitarian warehouse envelope");
            var schoolParts=RegionalFacilityArchitecture.Parts(school);
            Need(RegionalFacilityArchitecture.SchoolExterior(school)&&schoolParts.Any(p=>p.Name=="School blue canopy")&&
                schoolParts.Any(p=>p.Name=="Classroom worn chalk board"&&p.Indoor),"school exterior and actual wall-mounted classroom board");
            foreach(var part in schoolParts.Where(p=>p.Indoor))
                Need(part.MinY>=.8f&&Math.Abs(part.Z-(school.Divider-school.z))<.25f&&part.MaxX<-1.1f,"board mounted clear of actual front-room divider opening");
            var playParts=RegionalFacilityArchitecture.Parts(playground);
            Need(RegionalFacilityArchitecture.Playground(playground)&&!RegionalFacilityArchitecture.FlatRoof(playground)&&
                playParts.Count(p=>p.GroundPaint)==29,"actual transparent chalk-only rear playground and pitched clubhouse shell");
            var shopParts=RegionalFacilityArchitecture.Parts(shops);
            Need(RegionalFacilityArchitecture.TerraceShop(shops)&&!RegionalFacilityArchitecture.FlatRoof(shops)&&
                shopParts.Count(p=>p.Name=="Old closed display panel")==2&&shopParts.Count(p=>p.Name=="Weathered local-store awning strip")==9&&
                shopParts.Any(p=>p.Name=="Faded paper price board"&&p.Indoor),"real low-rise storefront context and faded price board");
            foreach(var part in shopParts.Where(p=>p.Indoor))
                Need(part.MinY>=.8f&&Math.Abs(part.Z-(shops.Divider-shops.z))<.19f&&part.MaxX<-1.1f,"price board mounted clear of actual divider door");
            Need(RegionalFacilityArchitecture.Parts(g.ByKey(103)).Count==0,"not applied to unrelated family layout");
            var findings=WorldGeographyValidation.Audit(g.parcels);
            Need(findings.Count(f=>f.Code=="NAMED_PLAN_MISMATCH"&&(f.ParcelId==91||f.ParcelId==96||f.ParcelId==97||f.ParcelId==104||f.ParcelId==105)&&f.Severity==GeoSeverity.High)==5,"functional/native gate remains high pending visual review");
            Console.WriteLine("Regional facilities: distinct tower/depot/school/playground/terrace architecture, overhead-only access and original functional layout/stock validated. Native scene not yet approved.");
        }
    }
}
