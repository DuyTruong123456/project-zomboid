using System;
namespace Greywood
{
    public static class InteriorLampAppearance
    {
        public static bool Supported(Fitting f)
        {
            if(f==null||f.kind!=Fixture.Lamp||f.house==null||f.label!=null)return false;
            var h=f.house;
            // Ordinary room furniture only; don't replace authored set-piece,
            // secured landmark, porch, shelter or mission-control lights.
            return h.id!=80&&h.id!=88&&!h.Institution&&!h.PoliceStation&&!h.LocalExpansion&&
                h.id!=Rainbreak.Lodge&&h.id!=DuskWatch.Cottage&&h.id!=Foxglove.Hut&&
                (h.plan<=Plan.Flat||h.plan==Plan.Cabin);
        }
        public static bool WarmShade(int id)=>((uint)id*2654435761u>>29)%3==0;
        public static bool Live(bool powered,bool on,bool broken,bool removed)=>powered&&on&&!broken&&!removed;
        public static bool Damaged(int condition)=>condition<75;
        public static float Strength(int id,int condition,bool live,float seconds,float flash,bool still)
        {
            if(!live)return 0;
            if(!Damaged(condition))return 1f;
            float integrity=Math.Max(0,Math.Min(100,condition))*.01f;
            float steady=.56f+.37f*integrity;
            float amplitude=still?0:Math.Max(0,Math.Min(1,flash))*.075f;
            // A smooth non-flashing drift below 0.34Hz: never fully extinguishes
            // a working lamp. No random or reactive extra light sources.
            float phase=(id%101)*.197f;
            float drift=(float)(.65*Math.Sin(seconds*1.35+phase)+.35*Math.Sin(seconds*.73+phase*.37));
            return steady+amplitude*drift;
        }
    }
}
