using System;
namespace Greywood
{
    public static class NightProcession
    {
        public const int Count=5;
        public readonly struct Route
        {
            public readonly string name;
            public readonly int first;
            public readonly bool horizontal;
            public readonly float lane,start,end;
            public Route(string name,int first,bool horizontal,float lane,float start,float end)
            {this.name=name;this.first=first;this.horizontal=horizontal;this.lane=lane;this.start=start;this.end=end;}
            public (float x,float z) Point(float along,float lateral=0)=>horizontal?(along,lane+lateral):(lane+lateral,along);
            public bool Contains(int id)=>id>=first&&id<first+Count;
        }
        public static readonly Route[] Routes={
            new("Mercy crossing",16450,false,60,30,72),
            new("Police south road",16460,true,-95,-40,10)
        };
        public static int Group(int id){for(int i=0;i<Routes.Length;i++)if(Routes[i].Contains(id))return i;return -1;}
    }
    public sealed partial class Infected
    {
        public bool procession;
        public float processionX,processionZ;
        public void RestoreProcession()
        {
            if(NightProcession.Group(id)<0 || level!=0 || !(Math.Abs(processionX)<=County.Edge&&Math.Abs(processionZ)<=County.Edge)||hp<=0)procession=false;
            if(intent==Intent.Roam&&!procession&&!regional.Active)intent=hp<=0?Intent.Dead:Intent.Idle;
        }
    }
    public sealed partial class Expedition
    {
        public int[] processionDay=new int[2],processionSeenDay=new int[2];
        void RestoreProcessions()
        {
            if(processionDay==null||processionDay.Length!=2)processionDay=new int[2];
            if(processionSeenDay==null||processionSeenDay.Length!=2)processionSeenDay=new int[2];
            for(int i=0;i<2;i++){processionDay[i]=Math.Max(0,Math.Min(day,processionDay[i]));processionSeenDay[i]=Math.Max(0,Math.Min(processionDay[i],processionSeenDay[i]));}
            foreach(var e in enemies)e.RestoreProcession();
        }
        public bool ProcessionHours=>minutes>=1080 || minutes<330;
        public int ProcessionAlive(int route)=>route>=0&&route<NightProcession.Routes.Length?enemies.FindAll(e=>e.hp>0&&NightProcession.Routes[route].Contains(e.id)).Count:0;
        void ProcessionTravel()
        {
            if(BabyMode||level!=0)return;
            for(int i=0;i<NightProcession.Routes.Length;i++)
            {
                var route=NightProcession.Routes[i];
                var visible=processionDay[i]>0&&processionSeenDay[i]!=processionDay[i]?enemies.Find(e=>route.Contains(e.id)&&e.hp>0&&e.level==0&&Range(e.x,e.z)<14&&VisualClear(X,Z,e.x,e.z)):null;
                if(visible!=null)
                {
                    processionSeenDay[i]=processionDay[i];LogEntry("Night procession • "+route.name);Tell("A pack is crossing the road");
                    Sound?.Invoke("growl",visible.x,visible.z);
                }
                if(!scares||!ProcessionHours||inside!=null||processionDay[i]>=day||enemies.Count>502)continue;
                var mid=route.Point((route.start+route.end)*.5f);
                if(Range(mid.x,mid.z)>32 || enemies.Exists(e=>route.Contains(e.id)&&(e.hp>0||Range(e.x,e.z)<30)))continue;
                var a=route.Point(route.start);var b=route.Point(route.end);
                int first=Range(a.x,a.z)>Range(b.x,b.z)?1:-1;
                if(TryProcession(route,i,first)||TryProcession(route,i,-first))processionDay[i]=day;
            }
        }
        bool TryProcession(NightProcession.Route route,int group,int direction)
        {
            float from=direction==1?route.start:route.end,to=direction==1?route.end:route.start;
            var spawn=new (float x,float z)[NightProcession.Count];
            var goals=new (float x,float z)[NightProcession.Count];
            for(int attempt=0;attempt<12;attempt++)
            {
                bool ok=true;
                float shift=attempt==0?0:(attempt%2==0?1:-1)*((attempt+1)/2)*.56f;
                for(int n=0;n<NightProcession.Count;n++)
                {
                    float lane=(n%2==0?-.95f:.95f);
                    var p=route.Point(from+direction*(n/2*1.35f+shift),lane);
                    var goal=route.Point(to-direction*(n/2*1.35f),lane);
                    float range=Range(p.x,p.z);
                    if(range<14 || range>29.5f || !Free(p.x,p.z) || !Free(goal.x,goal.z) ||
                       enemies.Exists(e=>e.hp>0&&e.level==0&&Distance(e.x,e.z,p.x,p.z)<1.1f)){ok=false;break;}
                    spawn[n]=p;goals[n]=goal;
                }
                if(!ok)continue;
                enemies.RemoveAll(e=>route.Contains(e.id));
                for(int n=0;n<NightProcession.Count;n++)
                {
                    var p=spawn[n];var q=goals[n];int id=route.first+n;
                    Infected e=n==1?new Infected(id,p.x,p.z,true):
                        n==2?Infected.Wild(id,p.x,p.z,group==0?InfectedVariant.WardDrifter:InfectedVariant.Listener):
                        n==3?Infected.Wild(id,p.x,p.z,InfectedVariant.Caller):n==4&&group==0?Infected.Wild(id,p.x,p.z,InfectedVariant.Shade):new Infected(id,p.x,p.z);
                    if(group==1&&n==4){e.armored=true;e.hp=115;}
                    e.procession=true;e.processionX=q.x;e.processionZ=q.z;
                    e.intent=Intent.Roam;e.tx=q.x;e.tz=q.z;e.FaceCue(q.x-p.x,q.z-p.z);
                    enemies.Add(e);
                }
                return true;
            }
            return false;
        }
        void KeepProcession(Infected e)
        {
            if(KeepRegional(e))return;
            if(!e.procession){if(e.intent==Intent.Roam)e.intent=Intent.Idle;return;}
            if(Distance(e.x,e.z,e.processionX,e.processionZ)<.65f || e.intent==Intent.Roam&&e.searchStall>2.7f)
            {e.procession=false;e.intent=Intent.Idle;e.memory=0;return;}
            if(e.intent==Intent.Idle){e.intent=Intent.Roam;e.ResetSweep();e.pathDelay=0;e.searchStall=0;}
            e.tx=e.processionX;e.tz=e.processionZ;
        }
    }
}

