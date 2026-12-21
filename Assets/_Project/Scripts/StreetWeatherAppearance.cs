namespace Greywood
{
    public enum StreetSurfaceCondition { Dry, Damp, RainWet }
    public static class StreetWeatherAppearance
    {
        public const int ResidualMinutes=50;
        // Existing outdoor calendar uses 150-minute blocks, with a short
        // 90-minute last block before midnight. A bounded drying window derives
        // from that same schedule, survives load/time skip and needs no state.
        public static StreetSurfaceCondition Condition(Expedition game)
        {
            if(game.Raining)return StreetSurfaceCondition.RainWet;
            int day=game.day,block=(int)(game.minutes/150);
            float elapsed=game.minutes-block*150;
            if(elapsed<0||elapsed>=ResidualMinutes)return StreetSurfaceCondition.Dry;
            int preceding=block-1;
            if(preceding<0)
            {
                if(day<=1)return StreetSurfaceCondition.Dry;
                day--;preceding=9;
            }
            bool previousRain=WeatherCalendar.RainBlock(day,preceding,game.CalendarOffset);
            return previousRain?StreetSurfaceCondition.Damp:StreetSurfaceCondition.Dry;
        }
        public static float Shade(StreetSurfaceCondition condition,bool asphalt)=>condition switch {
            StreetSurfaceCondition.RainWet=>asphalt?.79f:.88f,
            StreetSurfaceCondition.Damp=>asphalt?.90f:.95f,_=>1f};
        public static float Gloss(StreetSurfaceCondition condition,bool asphalt,bool subdued)=>condition switch {
            StreetSurfaceCondition.RainWet=>asphalt?(subdued?.43f:.55f):(subdued?.28f:.38f),
            StreetSurfaceCondition.Damp=>asphalt?.37f:.26f,_=>asphalt?.28f:.19f};
        public static float Bump(StreetSurfaceCondition condition)=>condition switch {
            StreetSurfaceCondition.RainWet=>.62f,StreetSurfaceCondition.Damp=>.73f,_=>.8f};
    }

    // Only the genuine existing pitched roof mesh/material slots are changed.
    // Ten bounded shared palettes: five finishes with two levels of age.
    public static class ResidentialRoofAppearance
    {
        public const int ProfileCount=5,PaletteCount=10;
        static Parcel Ground(Parcel h)=>h!=null&&h.Elevation>0&&h.below!=null?h.below:h;
        public static bool Supports(Parcel h)
        {
            if(h==null||h.Elevation<0||h.plan is not (Plan.Cottage or Plan.Duplex or Plan.Family or Plan.Cabin))return false;
            h=Ground(h);
            return h!=null&&h.id is not (80 or 88 or Reedwater.Cabin or Foxglove.Hut or RailYard.Id or OrchardTrade.House or Rainbreak.Lodge or DuskWatch.Cottage)&&
                !h.Institution&&!h.PoliceStation&&!h.LocalExpansion&&!h.MilitarySite&&
                // Generic map generator sometimes reuses a residential
                // shell for named public/industrial landmarks; leave them alone.
                h.id is not (3 or 6 or 84 or 91 or 92 or 93 or 94 or 95 or 96 or 97 or 104 or 105 or 116 or 117 or 232 or 233 or 234 or 260 or 303)&&
                (h.plan is Plan.Cottage or Plan.Duplex or Plan.Family or Plan.Cabin);
        }
        public static int Key(Parcel h)
        {
            if(!Supports(h))return -1;
            h=Ground(h);
            unchecked
            {
                uint x=(uint)h.id*0x9e3779b9u+(uint)h.zone*0x85ebca6bu+0x2e921d40u;
                x^=x>>16;x*=0x7feb352du;x^=x>>15;x*=0x846ca68bu;x^=x>>16;
                int profile=(int)(x%ProfileCount);
                int wear=(int)((x>>8)%10)<(h.zone==3?7:4)?1:0;
                return profile*2+wear;
            }
        }
        public static string Map(int key,bool rib)=>rib?"rusty_painted_metal":(key/2) switch
        {
            1 or 2=>"rusty_painted_metal",3=>"cracked_concrete_02",_=>"wood_planks_dirt"
        };
        public static float OffsetU(int key,bool rib)=>(key*.173f+(rib?.113f:0))%1;
        public static float OffsetV(int key,bool rib)=>(key*.237f+(rib?.271f:.087f))%1;
        public static int Color(int key,bool rib)
        {
            // Cool complementary tints neutralize the existing weathered
            // red-brown source texture for the zinc / felt-style profiles.
            int c=(key/2) switch
            {
                0=>rib?0x867465:0x907b66, // old exposed timber & oxidized seams
                1=>rib?0x9c8171:0xd0a88a, // warm rust sheets
                2=>rib?0x648bb0:0x82c0fb, // muted zinc-gray sheets
                3=>rib?0x6a8795:0x777d7b, // dark weathered granulated felt
                _=>rib?0x718a72:0x8aa58a // lichen-toned timber
            };
            if(key%2==0)return c;
            int r=(int)(((c>>16)&255)*.80f),g=(int)(((c>>8)&255)*.80f),b=(int)((c&255)*.80f);
            return (r<<16)|(g<<8)|b;
        }
        public static float Shade(StreetSurfaceCondition condition)=>condition switch
        {
            StreetSurfaceCondition.RainWet=>.83f,StreetSurfaceCondition.Damp=>.92f,_=>1f
        };
        public static float Gloss(int key,bool rib,StreetSurfaceCondition condition,bool subdued)
        {
            float dry=(rib?.19f:(key/2 is 1 or 2)?.24f:key/2==3?.12f:.15f)*(key%2==1?.82f:1);
            return condition switch
            {
                StreetSurfaceCondition.RainWet=>dry+(subdued?.07f:.16f),
                StreetSurfaceCondition.Damp=>dry+.045f,_=>dry
            };
        }
    }

    public readonly struct ResidentialDrainLayout
    {
        public readonly int Wall,Side;
        public readonly float X,Coverage;
        public readonly bool MissingShoe;
        public ResidentialDrainLayout(int wall,int side,float x,float coverage,bool missingShoe)
        {Wall=wall;Side=side;X=x;Coverage=coverage;MissingShoe=missingShoe;}
    }
    public static class ResidentialDrainAppearance
    {
        // Use an actual ground-floor exterior wall, not a generated interior
        // partition or guessed facade. Exclude the existing door/window openings.
        public static bool Clear(Parcel h,int wall,float x)
        {
            if(h==null||(uint)wall>=h.walls.Count)return false;
            var b=h.walls[wall];
            if(System.Math.Abs(b.z-(h.z-h.d))>.20f||b.w<=b.d||b.w<.9f||
                System.Math.Abs(x-b.x)>(b.w*.5f-.24f))return false;
            foreach(var f in h.items)
                if(f.Passage&&System.Math.Abs(f.Z-(h.z-h.d))<.42f&&
                    System.Math.Abs(f.X-x)<f.Bounds.w*.5f+.32f)return false;
            return true;
        }
        public static bool TryLayout(Parcel h,out ResidentialDrainLayout result)
        {
            result=default;
            if(!ResidentialRoofAppearance.Supports(h)||h.below!=null||h.Elevation!=0)return false;
            int key=ResidentialRoofAppearance.Key(h),preferred=(h.id&1)==0?1:-1;
            for(int pass=0;pass<2;pass++)
            {
                int side=pass==0?preferred:-preferred,chosen=-1;float target=h.x+side*(h.w-.40f),x=0,best=.71f;
                for(int i=0;i<h.walls.Count;i++)
                {
                    var b=h.walls[i];
                    if(b.w<.9f)continue;
                    float test=System.Math.Max(b.x-b.w*.5f+.25f,System.Math.Min(b.x+b.w*.5f-.25f,target));
                    float gap=System.Math.Abs(test-target);
                    if(gap>=best||!Clear(h,i,test))continue;
                    chosen=i;x=test;best=gap;
                }
                if(chosen<0)continue;
                // The older visual palette has a chance of an incomplete
                // far end or missing lower shoe; no actual damage/loot state implied.
                bool worn=(key&1)==1;
                float coverage=worn&&h.id%3!=0?.68f+(h.id%4)*.065f:1f;
                result=new ResidentialDrainLayout(chosen,side,x,coverage,worn&&h.id%3==1);return true;
            }
            return false;
        }
    }
    public static class GutterRunoffAppearance
    {
        public const int FullCap=3,EconomyCap=1;
        public const float Radius=17f;
        public static bool Visible(bool raining,bool roofVisible,float distanceSquared)
            =>raining&&roofVisible&&distanceSquared>=0&&distanceSquared<Radius*Radius;
        public static bool HasGap(ResidentialDrainLayout layout)=>layout.Coverage<.999f;
        public static float OutletLength(ResidentialDrainLayout layout)=>layout.MissingShoe?.62f:.19f;
        public const float GapLength=.82f;
    }
}
