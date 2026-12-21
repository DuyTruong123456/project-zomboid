namespace Greywood
{
    public enum AmbientPopulation { Standard, Sparse, Crowded }
    public static class AmbientPopulationRules
    {
        public const int Count=3;
        public static AmbientPopulation Normalize(AmbientPopulation value)=>(uint)value<Count?value:AmbientPopulation.Standard;
        static bool Ordinary(int index)=>index%4!=1&&index!=3&&index!=5;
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
        public AmbientPopulation PopulationPreset=>AmbientPopulationRules.Normalize(ambientPopulation);
        public int ConfiguredReserveCount(int district)=>AmbientPopulationRules.Budget(district,PopulationPreset);
        bool ReserveIncludes(int district,int index)=>AmbientPopulationRules.Includes(district,index,PopulationPreset);
    }
}
