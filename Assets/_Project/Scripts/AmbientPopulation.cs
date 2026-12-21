namespace Greywood
{
    public enum AmbientPopulation { Standard, Sparse, Crowded }
    public static class AmbientPopulationRules
    {
        public const int Count=3;
        public static AmbientPopulation Normalize(AmbientPopulation value)=>(uint)value<Count?value:AmbientPopulation.Standard;
        static bool Ordinary(int index)=>index%4!=1&&index!=3&&index!=5;
        public static bool OrdinarySlot(int district,int index)=>district>=0&&district<County.Density.Length&&index>=0&&
            (index>=County.Density[district]||Ordinary(index));
        // Permute all 54 existing safe road search candidates, not enemy
        // identities, budgets or special encounters. Code zero is exact old order.
        public static int RoadCandidate(int code,int district,int actor,int step)
        {
            if(code<=0||!OrdinarySlot(district,actor))return step;
            unchecked
            {
                uint x=(uint)code*0x9e3779b9u^(uint)district*0x85ebca6bu^(uint)actor*0xc2b2ae35u;
                x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;x^=x>>16;
                return ((int)(x%54)+step*5)%54;
            }
        }

        public static int MaxSlots(int district)
        {
            if(district<0||district>=County.Density.Length)return 0;
            int baseline=County.Density[district];
            return baseline+(baseline==0?0:baseline<4?1:2);
        }
        public static bool Includes(int district,int index,AmbientPopulation population)
        {
            if(district<0||district>=County.Density.Length||index<0)return false;
            int baseline=County.Density[district];population=Normalize(population);
            if(index>=baseline)return population==AmbientPopulation.Crowded&&index<MaxSlots(district);
            if(population!=AmbientPopulation.Sparse||!Ordinary(index))return true;
            int ordinary=0;for(int i=0;i<index;i++)if(Ordinary(i))ordinary++;
            // Keep the first ordinary walker and alternate later ordinary
            // walkers only. Existing runners, crawlers and brutes remain.
            return ordinary%2==0;
        }
        public static int Budget(int district,AmbientPopulation population)
        {
            int n=0;for(int i=0;i<MaxSlots(district);i++)if(Includes(district,i,population))n++;
            return n;
        }
        public static string Name(AmbientPopulation population)=>Normalize(population) switch {
            AmbientPopulation.Sparse=>"Sparse",AmbientPopulation.Crowded=>"Crowded",_=>"Standard"};
        public static string Description(AmbientPopulation population)=>Normalize(population) switch {
            AmbientPopulation.Sparse=>"Fewer ordinary roaming walkers outside the starting district. Story encounters unchanged.",
            AmbientPopulation.Crowded=>"One or two extra ordinary walkers per outlying district. Story encounters unchanged.",
            _=>"Original roaming population. Story and special encounters are unchanged."};
    }
    public sealed partial class Expedition
    {
        // Set only during New Game; default zero matches every old save.
        public AmbientPopulation ambientPopulation;
        public int roamingLayoutCode;
        public int RoamingLayoutCode=>ChallengeStarts.LayoutCode(roamingLayoutCode);
        public AmbientPopulation PopulationPreset=>AmbientPopulationRules.Normalize(ambientPopulation);
        public int ConfiguredReserveCount(int district)=>AmbientPopulationRules.Budget(district,PopulationPreset);
        bool ReserveIncludes(int district,int index)=>AmbientPopulationRules.Includes(district,index,PopulationPreset);
    }
}
