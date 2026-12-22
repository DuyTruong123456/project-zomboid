namespace Greywood
{
    public enum SearchDisposition { Steady, Persistent, Distractible }
    public static class InfectedTemperament
    {
        // Only original ordinary town walkers and generated county
        // inhabitants, not named encounters, campus squads, or raids.
        public static bool OrdinaryIdentity(int id)
        {
            if(id>=1&&id<=10&&id!=7)return true;
            if(id>=1000&&id<1180)
            {
                int n=id-1000;return n/20<County.Density.Length&&n%20<AmbientPopulationRules.MaxSlots(n/20);
            }
            // Generic exterior house arrivals use 2000 + parcel ID
            // (only parcels >=150; current authored IDs remain outside).
            return id>=2150&&id<2400;
        }
        public static SearchDisposition Disposition(int id)
        {
            if(!OrdinaryIdentity(id))return SearchDisposition.Steady;
            unchecked
            {
                uint x=(uint)id^0x6d5c7237u;x=(x^(x>>16))*0x7feb352du;
                x=(x^(x>>15))*0x846ca68bu;x^=x>>16;
                return (SearchDisposition)(x%3);
            }
        }
        // Reserve and house-arrival walkers only; curated encounters keep their
        // exact authored pace. Separate salt avoids correlating pace with search.
        public static float WalkingPace(int id)
        {
            if(id<1000||!OrdinaryIdentity(id))return 1;
            unchecked
            {
                uint x=(uint)id^0x3a85ef17u;x=(x^(x>>16))*0x7feb352du;
                x=(x^(x>>15))*0x846ca68bu;x^=x>>16;
                return (x%3) switch {0=>.92f,1=>1f,_=>1.08f};
            }
        }
        public static float MemoryFactor(SearchDisposition d)=>d switch {
            SearchDisposition.Persistent=>1.10f,SearchDisposition.Distractible=>.90f,_=>1};
        public static float CueThreshold(SearchDisposition d)=>d switch {
            SearchDisposition.Persistent=>.91f,SearchDisposition.Distractible=>.75f,_=>.82f};
    }
    public sealed partial class Infected
    {
        // Derived from persistent ID; status only decides when it is safe to
        // apply, with no random draw or mutable profile/save field.
        public SearchDisposition Disposition=>InfectedTemperament.Disposition(id);
        public SearchDisposition ActiveDisposition=>FieldSearch&&variant==InfectedVariant.Classic&&
            !runner&&!brute&&!crawler&&!armored&&!firefighter&&!Hidden&&injury!=Affliction.Pinned&&
            !procession&&regional?.Active!=true&&stair?.Active!=true?Disposition:SearchDisposition.Steady;
        // Genuine ordinary, local, uninjured walking only. The existing
        // injury/terrain/night and crowd movement budget still applies.
        public float LocalWalkingPace=>FieldSearch&&variant==InfectedVariant.Classic&&
            !runner&&!brute&&!crawler&&!armored&&!firefighter&&!wildDeer&&
            injury==Affliction.Normal&&limp<=0&&!procession&&regional?.Active!=true&&stair?.Active!=true?
            InfectedTemperament.WalkingPace(id):1;
        public float ObservedMemory(float baseline)=>baseline*InfectedTemperament.MemoryFactor(ActiveDisposition);
        public float AcceptedCueThreshold=>InfectedTemperament.CueThreshold(ActiveDisposition);
    }
}
