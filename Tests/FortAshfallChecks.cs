using System;
using System.Linq;
using Greywood;
public static class FortAshfallChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Fort Ashfall: "+why);}
    static Expedition Fresh(bool scares=false)
    {
        var g=new Expedition{scares=scares,silence=999,minutes=740};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.nextRaid=99;return g;
    }
    public static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    public static void Walk(Expedition g,float x,float z)
    {
        for(int i=0;i<1800;i++)
        {
            float dx=x-g.X,dz=z-g.Z,d=g.Range(x,z);
            if(d<.10f){g.Plant();return;}
            g.Step((dx+dz)*.7071f/d,(dz-dx)*.7071f/d,false,false,false,1f/60);
        }
        throw new Exception($"Fort Ashfall real walk stalled {g.X:F2},{g.Z:F2} -> {x},{z}");
    }
    static void Use(Expedition g,Fitting o,string action)
    {Need(g.Range(o.X,o.Z)<2,"physical local approach "+o.Title);g.Act(o,action);g.Progress();}
    static Fitting Note(Parcel h,string label)=>h.items.Find(o=>o.label==label);
    public static Expedition Records()
    {
        var g=Fresh();
        Need(!CountyMapIndex.Build(g).Exists(o=>o.Kind==MapFocusKind.Landmark&&o.Title.Contains("Fort Ashfall")),"undiscovered map names not exposed");
        var checkpoint=g.ByKey(Parcel.MilitaryCheckpoint);var barracks=g.ByKey(Parcel.MilitaryBarracks);var aid=g.ByKey(Parcel.MilitaryAidStore);
        At(g,-180,-95);Walk(g,-180,-87);Use(g,checkpoint.Find(Fixture.Door),"Open");
        Walk(g,-180,-82);Walk(g,-182.9f,-84.15f);Use(g,Note(checkpoint,Parcel.MilitaryLedger),"Inspect");
        Need(g.FortMissionActive&&g.fortMissionEvidence==1&&g.TrackFortMission(),"actual local checkpoint record");
        Need(g.Destination(out float x,out float z)&&x==Note(barracks,Parcel.MilitaryRollCall).X&&z==Note(barracks,Parcel.MilitaryRollCall).Z,"actual barracks target");
        Need(ObjectiveInbox.Build(g).Exists(o=>o.Kind==ObjectiveInboxKind.FortMission&&o.Selection==20&&o.Tracked),"actual inbox");
        Walk(g,-180,-82);Walk(g,-180,-87);g.Travel(0);
        Need(g.PlanKnownRoute().Ready,"actual known-map route through perimeter to barracks exterior");
        Walk(g,-187,-87);Walk(g,-187,-70.5f);Walk(g,-191,-69.2f);
        Use(g,barracks.Find(Fixture.Door),"Open");Walk(g,-191,-66.7f);Walk(g,-196.55f,-66.7f);
        Use(g,Note(barracks,Parcel.MilitaryRollCall),"Inspect");Need(g.fortMissionEvidence==3,"actual barracks record");
        Walk(g,-191,-66.7f);Walk(g,-191,-70.5f);Walk(g,-169,-70.5f);Walk(g,-169,-69.2f);
        Use(g,aid.Find(Fixture.Door),"Open");Walk(g,-169,-66.65f);Walk(g,-174.1f,-66.65f);
        Use(g,Note(aid,Parcel.MilitaryAidLog),"Inspect");Need(g.fortMissionEvidence==7,"actual aid record");
        var supply=aid.items.Find(o=>o.label=="Aid reserve");int bandages=g.bag.Count(Item.Bandage);
        Walk(g,-173.4f,-62.9f);Use(g,supply,"Open");Use(g,supply,"Search");g.Travel(4);
        Use(g,supply,"Take");Need(supply.state.stock==3&&g.bag.Count(Item.Bandage)==bandages+1,"actual original finite aid supplies");
        Walk(g,-174.1f,-66.65f);

        Need(CountyMapIndex.Build(g).Count(o=>o.Kind==MapFocusKind.Landmark&&o.Title.Contains("Fort Ashfall"))==3,"three actual visited map properties");
        Walk(g,-169,-66.65f);Walk(g,-169,-71.5f);Walk(g,-173,-71.5f);Walk(g,-173,-87);Walk(g,-180,-87);
        Walk(g,-180,-82);Walk(g,-176.8f,-84.45f);Use(g,checkpoint.Find(Fixture.Panel),"Switch on");
        Walk(g,-180,-82);Walk(g,-181.85f,-79.45f);
        Need(g.FortMissionReady,"actual powered checkpoint terminal reached after physical trip");
        return g;
    }
    public static void Geometry()
    {
        var g=Fresh();Need(g.parcels.Count(h=>h.MilitarySite)==3&&g.parcels.Select(h=>h.id).Distinct().Count()==g.parcels.Count,"three unique new stable IDs");
        foreach(var h in g.parcels.Where(h=>!h.MilitarySite))
            Need(h.x+h.w<FortAshfall.Left||h.x-h.w>FortAshfall.Right||h.z+h.d<FortAshfall.South||h.z-h.d>FortAshfall.North,"compound overlaps existing parcel "+h.name);
        foreach(var h in g.parcels.Where(h=>h.MilitarySite))
        {
            Need(FortAshfall.Contains(h.x-h.w,h.z-h.d)&&FortAshfall.Contains(h.x+h.w,h.z+h.d),"building inside compound");
            Need(h.items.Find(o=>o.kind==Fixture.Door)!=null&&h.items.Find(o=>o.kind==Fixture.Window)!=null,"real enterable doors and windows");
        }
        foreach(var b in FortAshfall.Fence)
            Need(County.StreetDistance(b.x,b.z)>=5,"perimeter not on road lane center");
        At(g,-180,-95);Need(g.obstacles.Exists(b=>b.Overlaps(-192,-90))&&!g.obstacles.Exists(b=>b.Overlaps(-180,-90)),"actual fence collision and real gate gap");
        At(g,-192,-90);Need(g.RestoreCounty()&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)),"legacy stored position on new fence safely moved");
        g=Fresh();var v=g.fleet[0];g.driver=v.id;v.x=g.X=-191;v.z=g.Z=-62;v.speed=1;g.Refresh(true);
        Need(g.RestoreCounty()&&g.Car==v&&g.Range(v.x,v.z)<.01f&&v.speed==0&&
            !g.parcels.Exists(h=>h.MilitarySite&&h.Contains(g.X,g.Z)),"old driven vehicle moved out of new building safely");
        g=Fresh(true);At(g,-180,-120);
        var actors=g.enemies.FindAll(e=>e.id>=FortAshfall.FirstInfected&&e.id<FortAshfall.FirstInfected+FortAshfall.InfectedCount);
        Need(actors.Count==6&&g.surveyed.Contains(FortAshfall.Encounter),"actual one-time finite authored group "+actors.Count);
        foreach(var e in actors)
        {
            var spot=FortAshfall.Occupants[e.id-FortAshfall.FirstInfected];
            Need(e.variant==spot.kind&&e.runner==spot.runner&&FortAshfall.Contains(e.x,e.z),"authored variant and actual bounds");
            g.X=e.x;g.Z=e.z;g.Refresh(true);Need(!g.obstacles.Exists(b=>b.Overlaps(e.x,e.z)),"actual actor position collision clear");
        }
        At(g,-180,-120);g.Travel(0);Need(g.enemies.FindAll(e=>e.id>=FortAshfall.FirstInfected&&e.id<FortAshfall.FirstInfected+6).Count==6,"no repeat encounter");
    }
    public static void Run()
    {
        Geometry();var g=Records();int points=g.MissionSkillPoints,food=g.bag.Count(Item.Food);
        Need(g.FortCanFile(true)&&!g.FortCanFile(false)&&g.FileFortMission(true)=="Compound report filed"&&g.fortMissionStatus==Expedition.FortMissionCleared&&g.fortMissionThreats==0,"actual clear-at-time branch");
        Need(g.FileFortMission(false)=="Compound report already filed"&&g.MissionSkillPoints==points&&g.bag.Count(Item.Food)==food,"one-time no reward");
        g=Records();var spot=FortAshfall.Occupants[4];g.enemies.Add(Infected.Wild(16554,spot.x,spot.z,spot.kind));
        Need(!g.FortCanFile(true)&&g.FortCanFile(false)&&g.FileFortMission(false)=="Compound report filed"&&g.fortMissionThreats==1&&g.fortMissionStatus==Expedition.FortMissionCaution,"real remaining threat caution branch");
        Console.WriteLine("Fort Ashfall: no overlaps, real fence/openings, finite fixed group, legacy collision migration, three physical building routes, real records and both historical outcomes passed");
    }
}
