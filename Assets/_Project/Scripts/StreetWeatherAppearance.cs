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
            bool previousRain=WeatherCalendar.RainBlock(day,preceding);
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
}
