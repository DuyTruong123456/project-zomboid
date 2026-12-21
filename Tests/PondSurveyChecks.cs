using System;
using Greywood;
public static class PondSurveyChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Pond survey: "+why);}
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    public static void Walk(Expedition g,float x,float z)
    {
        for(int k=0;k<1800;k++)
        {
            float dx=x-g.X,dz=z-g.Z,mag=g.Range(x,z);
            if(mag<.09f){g.Plant();return;}
            g.Step((dx+dz)*.7071f/mag,(dz-dx)*.7071f/mag,false,false,false,1f/60);
        }
        throw new Exception($"Pond survey path stalled at {g.X},{g.Z} toward {x},{z}");
    }
    public static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,Reedwater.PierEnd-.2f,Reedwater.Z);
        Need(!g.PondSurveyActive,"initial non-swollen pond no event");
        At(g,0,0);float p=g.pondLevel;
        g.Advance(180);
        Need(g.pondLevel>=Expedition.PondSurveyThreshold&&g.pondLevel>p,"actual normal rain raises pond "+g.pondLevel);
        Need(!g.PondSurveyActive,"no remote revelation");
        At(g,Reedwater.PierEnd-.2f,Reedwater.Z);
        Need(g.PondSurveyActive&&g.TrackPondSurvey()&&g.Destination(out float x,out float z)&&x==Expedition.PondSurveyOuter&&z==Reedwater.Z,"local trigger and true outer marker");
        Need(ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.PondSurvey&&row.Selection==14&&row.Tracked),"real inbox row");
        return g;
    }
    public static void Survey(Expedition g)
    {
        // Merely standing at the tip cannot grant outbound credit.
        At(g,Expedition.PondSurveyInner-.15f,Reedwater.Z);
        g.Step(0,0,false,false,false,1f/60);
        Need(g.pondSurveyStatus==Expedition.PondSurveyOut&&g.pondSurveyReading==0,"no teleport-only completion");
        Walk(g,Reedwater.PierEnd-.2f,Reedwater.Z);
        Walk(g,Expedition.PondSurveyInner-.15f,Reedwater.Z);
        Need(g.pondSurveyStatus==Expedition.PondSurveyBack&&g.pondSurveyReading>=Expedition.PondSurveyThreshold,"real outward leg and sampled waterline");
        float reading=g.pondSurveyReading;
        Walk(g,Reedwater.PierEnd-.2f,Reedwater.Z);
        Need(g.pondSurveyStatus==Expedition.PondSurveyReport&&g.pondSurveyReading==reading,"real reverse leg preserve measured value");
        Need(!g.PondSurveyReady&&g.FilePondSurvey()!="Survey filed","no remote report");
        Walk(g,-124.9f,63);Walk(g,-120.8f,66);
        foreach(var p in Reedwater.Trails[1])Walk(g,p.x,p.z);
        Need(g.PondSurveyReady,"real trail to existing cabin");
    }
    public static void Run()
    {
        var g=Start();Survey(g);int skill=g.MissionSkillPoints,stock=g.ByKey(Reedwater.Cabin).items.Find(o=>o.label=="Ranger emergency cache").state.stock;
        var quantities=(int[])g.bag.counts.Clone();
        Need(g.FilePondSurvey()=="Survey filed"&&g.pondSurveyStatus==Expedition.PondSurveyDone&&g.tracking==0,"one-time filed report");
        Need(g.FilePondSurvey()=="Survey already filed"&&skill==g.MissionSkillPoints&&stock==g.ByKey(Reedwater.Cabin).items.Find(o=>o.label=="Ranger emergency cache").state.stock,"no reward or stock change");
        for(int i=0;i<quantities.Length;i++)Need(quantities[i]==g.bag.counts[i],"no gifted items");
        Console.WriteLine("Reedwater survey actual calendar rain, local trigger, physical two-leg boardwalk, cabin trail, no reward passed");
    }
}
