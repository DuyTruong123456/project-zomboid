using System;
using Greywood;
public static class ExpansionChecks
{
    static void Check(bool valid,string name){if(!valid)throw new Exception(name);}
    public static void Run()
    {
        var g=new Expedition{scares=false,silence=999,minutes=720};
        g.enemies.Clear();
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        Fitting Get(Parcel h,string label)=>h.items.Find(o=>o.label==label);
        void At(Parcel h,float x,float z)
        {
            g.level=h.Level;g.X=x;g.Z=z;g.climb=0;g.Refresh(true);g.Travel(0);
        }
        void Use(Fitting o,string action)
        {
            Check(o!=null,"Missing "+action+" fixture");
            At(o.house,o.X,o.Z-.65f);g.Act(o,action);
        }
        void Spawn(Parcel h)
        {
            g.scares=true;At(h,h.x,h.z-h.d+2);
            g.scares=false;
        }
        var cinema=g.ByKey(Parcel.Cinema);var screen=Get(cinema,Parcel.ScreenGate);
        var booth=cinema.above;
        Use(screen,"Release");Check(screen.Solid,"Projection shutter opened before the show");
        Use(booth.Find(Fixture.Panel),"Switch on");
        Use(Get(booth,Parcel.CinemaControl),"Inspect");Check(!g.cinemaProjection,"Show started without register");
        Use(Get(cinema,Parcel.CinemaLedger),"Inspect");Use(Get(booth,Parcel.CinemaControl),"Inspect");
        Check(g.cinemaProjection,"Projection activation");
        Spawn(cinema);
        Check(g.enemies.Exists(x=>x.id==Parcel.SilentViewer && x.Hidden),"Hidden cinema viewer");
        Use(screen,"Release");Check(!screen.Solid,"Auditorium release");
        Console.WriteLine("Cinema projection, sealed auditorium and hidden viewer passed");

        var cemetery=g.ByKey(Parcel.Graveyard);var crypt=cemetery.above;
        Check(crypt.Elevation<0,"Crypt below ground");
        Use(Get(crypt,Parcel.CryptGate),"Release");Check(Get(crypt,Parcel.CryptGate).Solid,"Crypt key gate");
        Use(Get(cemetery,Parcel.GraveLedger),"Inspect");
        Use(cemetery.Find(Fixture.Stairs),"Descend");Check(g.level==Parcel.Crypt && g.climb>0,"Crypt descent");
        Spawn(crypt);
        Check(g.enemies.Exists(x=>x.id==Parcel.GraveCrawler && x.crawler),"Crypt crawler");
        Use(Get(crypt,Parcel.CryptGate),"Release");Check(!Get(crypt,Parcel.CryptGate).Solid,"Crypt vault access");
        Use(Get(crypt,Parcel.CryptRecord),"Inspect");Check(g.cryptDocument,"Crypt document");
        Use(crypt.Find(Fixture.Stairs),"Climb");Check(g.level==0 && g.climb>0,"Crypt return to ground");
        Console.WriteLine("Graveyard key, below-ground crypt, crawler and return passed");

        var term=g.ByKey(Parcel.AirportTerminal);var cabin=g.ByKey(Parcel.AirportCabin);
        var cargo=g.ByKey(Parcel.AirportCargo);
        int mounts=0;
        foreach(var h in new[]{term,cargo,cabin})
        foreach(var sign in AirportAppearance.Signs(h))
        {
            mounts++;
            foreach(int side in new[]{-1,1})
            {
                // Actual fastening tabs extend to the model wall/jamb face.
                float offset=side*(sign.width*.5f-.075f);
                float x=h.x+sign.x+(sign.yaw==0?offset:-.095f);
                float z=h.z+sign.z+(sign.yaw==0?.095f:offset);
                Check(h.walls.Exists(b=>Math.Abs(x-b.x)<=b.w*.5f+.001f&&Math.Abs(z-b.z)<=b.d*.5f+.001f),"Wayfinding mount misses physical wall: "+sign.title);
            }
            Check(sign.yaw==-90||sign.y-.15f>2.1f,"Wayfinding sign obstructs original doorway");
        }
        Check(mounts==7&&AirportAppearance.Airfield(term)&&AirportAppearance.Airfield(cabin)&&AirportAppearance.Airfield(cargo)&&!AirportAppearance.Airfield(cinema),"Seven airfield signs and airfield-specific infrastructure");
        Console.WriteLine("Airport wall and portal wayfinding: 14/14 physical mounting tabs, seven signs, other parcels unaffected");
        var radio=Get(term,Parcel.AirportDispatch);
        Use(radio,Parcel.AirportBroadcast);Check(!g.airportBroadcast,"Airport broadcast bypassed power");
        Use(term.Find(Fixture.Panel),"Switch on");int marks=g.marks.Count;
        Use(radio,Parcel.AirportBroadcast);Use(radio,Parcel.AirportBroadcast);
        Check(g.airportBroadcast && g.marks.Count==marks+1,"Airport call and one-time marker");
        Spawn(cabin);Check(g.enemies.Exists(x=>x.id==Parcel.TrappedPilot && x.Hidden),"Aircraft pilot");
        Use(Get(cabin,Parcel.CockpitDoor),"Release");Check(!Get(cabin,Parcel.CockpitDoor).Solid,"Cockpit release");
        Use(Get(cabin,Parcel.CabinManifest),"Inspect");Use(Get(cabin,Parcel.PilotLog),"Inspect");
        Check(g.airportManifestRead && g.airportRecorderRead,"Aircraft story");
        Use(Get(cabin,Parcel.CabinExit),"Release");Check(!Get(cabin,Parcel.CabinExit).Solid,"Emergency return path");
        Console.WriteLine("Airport evacuation radio, boarding, pilot, cockpit and emergency exit passed");

        var zoo=g.ByKey(Parcel.Zoo);
        var wolves=Get(zoo,Parcel.ZooWolfGate);var pool=Get(zoo,Parcel.ZooPoolGate);
        Spawn(zoo);Check(g.enemies.FindAll(x=>x.zooAnimal==1).Count==2 && g.enemies.Exists(x=>x.zooAnimal==2),"Zoo pack and crocodile");
        Use(wolves,"Release");Check(wolves.Solid,"Zoo power bypass");
        Use(Get(zoo,Parcel.ZooLog),"Inspect");Use(zoo.Find(Fixture.Panel),"Switch on");Use(Get(zoo,Parcel.ZooControl),"Inspect");
        Use(Get(zoo,Parcel.ZooFeeder),"Inspect");Check(g.enemies.Exists(x=>x.zooAnimal==1 && x.intent==Intent.Investigate),"Feeding call redirects wolves");
        Use(wolves,"Release");Check(!wolves.Solid && pool.Solid,"Zoo pens independent");
        Use(pool,"Release");Check(!pool.Solid,"Pool release");
        Use(Get(zoo,Parcel.ZooServiceDoor),"Open");Check(!Get(zoo,Parcel.ZooServiceDoor).Solid,"Keeper alternate exit");
        var annexZoo=g.ByKey(Parcel.ZooAnnex);Spawn(annexZoo);
        var kinds=new System.Collections.Generic.HashSet<int>();
        foreach(var a in g.enemies)if(a.zooAnimal!=0)kinds.Add(a.zooAnimal);
        Check(kinds.Count==7 && g.enemies.Exists(a=>a.zooHealthy && a.zooAnimal==3),"Seven zoo species and frightened healthy deer");
        Use(Get(annexZoo,Parcel.AnnexLog),"Inspect");
        Use(annexZoo.Find(Fixture.Panel),"Switch on");Use(Get(annexZoo,Parcel.AnnexControl),"Inspect");
        Use(Get(annexZoo,Parcel.AnnexPredators),"Release");
        Check(!Get(annexZoo,Parcel.AnnexPredators).Solid && Get(annexZoo,Parcel.AnnexWoodland).Solid,"Annex gate choice");
        Console.WriteLine("Zoo power, separate habitats, seven species, healthy deer and service exit passed");

        var cordon=g.ByKey(Parcel.TestZone);var annex=cordon.above;
        At(cordon,cordon.x+7,cordon.z);g.Advance(10);Check(g.CordonHot && g.cordonDose>5,"Visible fictional exposure mechanic");
        At(cordon,cordon.x-2,cordon.z-3);float dose=g.cordonDose;g.Advance(6);Check(g.cordonDose<dose,"Recovery on clear ground");
        Use(Get(annex,Parcel.TestGate),"Release");Check(Get(annex,Parcel.TestGate).Solid,"Research access prerequisite");
        Use(Get(cordon,Parcel.TestLog),"Inspect");Use(annex.Find(Fixture.Panel),"Switch on");Use(Get(annex,Parcel.TestControl),"Inspect");
        Check(g.cordonVent && !g.CordonHot,"Ventilation halts exposure");
        Spawn(annex);Check(g.enemies.Exists(x=>x.id==Parcel.ContainmentDrifter && x.brute),"Hidden containment encounter");
        Use(Get(annex,Parcel.TestGate),"Release");Use(Get(annex,Parcel.TestRecord),"Inspect");
        Check(!Get(annex,Parcel.TestGate).Solid && g.cordonArchive,"Cinder archive reached");
        var shelter=g.ByKey(Parcel.TestBunker);var bunker=shelter.above;
        Use(shelter.Find(Fixture.Stairs),"Descend");Check(g.level==Parcel.CinderBunker && bunker.Elevation<0,"Bunker descent");
        Spawn(bunker);Check(g.enemies.Exists(e=>e.id==Parcel.CinderCrawler && e.crawler),"Bunker crawler");
        Use(Get(bunker,Parcel.BunkerSeal),"Release");Use(Get(bunker,Parcel.BunkerRecord),"Inspect");
        Check(g.bunkerReport,"Bunker story");
        var variants=new System.Collections.Generic.HashSet<int>();
        foreach(var actor in g.enemies)if(actor.id is Parcel.ContainmentDrifter or Parcel.CinderCrawler or Parcel.CinderSoldier or Parcel.CinderStalker or Parcel.CinderSubject)variants.Add(actor.id);
        Spawn(cordon);
        foreach(var actor in g.enemies)if(actor.id is Parcel.ContainmentDrifter or Parcel.CinderCrawler or Parcel.CinderSoldier or Parcel.CinderStalker or Parcel.CinderSubject)variants.Add(actor.id);
        Check(variants.Count==5,"Five fictional Cinder variants");
        Console.WriteLine("Fictional test-zone exposure, ventilation, all variants, archive and underground shelter passed");
    }
}
