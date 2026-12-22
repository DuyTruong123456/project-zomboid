using System;
using System.Collections.Generic;

namespace Greywood
{
    public static class ForestGoods
    {
        public readonly struct Node
        {
            public readonly float x,z;
            public readonly Item item;
            public readonly int count,regrowth;
            public Node(float x,float z,Item item,int count,int regrowth)
            {this.x=x;this.z=z;this.item=item;this.count=count;this.regrowth=regrowth;}
            public bool Herb=>item==Item.Herbs;
        }
        public static readonly Node[] All={
            new(-119.9f,68.0f,Item.Herbs,2,2),
            new(-124.1f,71.15f,Item.Herbs,2,2),
            new(-134.1f,73.8f,Item.Herbs,2,2),
            new(-141.8f,78.4f,Item.Wood,2,0),
            new(-128.4f,73.65f,Item.Wood,2,0)
        };
        public static int Yield(Node node,CountySeason season)=>node.Herb&&season is (CountySeason.Autumn or CountySeason.Winter)?1:node.count;
        public static int Regrowth(Node node,CountySeason season)=>node.Herb&&season==CountySeason.Winter?node.regrowth+1:node.regrowth;
        public static int HerbSprigs(CountySeason season)=>season switch {CountySeason.Winter=>3,CountySeason.Autumn=>6,CountySeason.Spring=>7,_=>9};
        public static int HerbLeaves(CountySeason season)=>season==CountySeason.Winter?2:season==CountySeason.Autumn?4:5;
        public const float WaterX=Reedwater.PierStart+4.3f,WaterZ=Reedwater.Z+.28f;
        public const float FishX=Reedwater.PierStart+.72f,FishZ=Reedwater.Z-.35f;
        public static int WaterTask=>All.Length+1;
        public static int FishTask=>All.Length+2;
        public static int RestTask=>All.Length+3;
    }

    public readonly struct FallenBirchLeaf
    {
        public readonly float X,Z,Length,Angle;
        public readonly int Sample,Tree;
        public FallenBirchLeaf(float x,float z,float length,float angle,int sample,int tree)
        {X=x;Z=z;Length=length;Angle=angle;Sample=sample;Tree=tree;}
    }
    public static class BirchLitterAppearance
    {
        public const int AutumnCap=432,PerTreeCap=18;
        // Each actual photographic card fits inside this validated disk.
        public const float Envelope=.18f,PathClear=.94f,HarvestClear=1.85f;
        public static bool Shows(CountySeason season)=>season is CountySeason.Autumn or CountySeason.Winter;
        public static bool Keeps(FallenBirchLeaf leaf,CountySeason season,bool economy)
        {
            if(season==CountySeason.Autumn)return !economy||leaf.Sample%3==0;
            if(season==CountySeason.Winter)return leaf.Sample%(economy?9:5)==0;
            return false;
        }
        static bool Near(float x,float z,float a,float b,float r)
        {float dx=x-a,dz=z-b;return dx*dx+dz*dz<r*r;}
        public static bool Clear(List<Parcel> parcels,float x,float z)
        {
            if(!Reedwater.InForest(x,z)||Reedwater.TrailGap(x,z)<PathClear||County.StreetDistance(x,z)<4.25f||
                Reedwater.Shore(x,z)<1.25f||Foxglove.Clearing(x,z)||
                !SceneryClearance.BuildingFree(parcels,x,z,Envelope+.15f)||
                Near(x,z,AlderbreakPaperMap.CacheX,AlderbreakPaperMap.CacheZ,HarvestClear)||
                Near(x,z,ShorelineStation.X,ShorelineStation.Z,HarvestClear))return false;
            foreach(var node in ForestGoods.All)if(Near(x,z,node.x,node.z,HarvestClear))return false;
            foreach(var t in Reedwater.Trees)if(Near(x,z,t.x,t.z,t.radius+Envelope))return false;
            return true;
        }
        public static List<FallenBirchLeaf> Layout(List<Parcel> parcels)
        {
            var found=new List<FallenBirchLeaf>(AutumnCap);
            foreach(var tree in Reedwater.Trees)
            {
                if(tree.type!=1)continue;
                var rng=new Random(4319+tree.seed*157);
                float Pull(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
                int accepted=0;
                for(int i=0;i<32&&accepted<PerTreeCap;i++)
                {
                    float angle=Pull(0,(float)(Math.PI*2)),distance=Pull(.53f,1.68f);
                    float x=tree.x+(float)Math.Cos(angle)*distance,z=tree.z+(float)Math.Sin(angle)*distance;
                    float length=Pull(.14f,.27f),turn=Pull(0,360);
                    if(!Clear(parcels,x,z)||found.Exists(v=>Near(x,z,v.X,v.Z,.052f)))continue;
                    if(found.Count==AutumnCap)return found;
                    found.Add(new FallenBirchLeaf(x,z,length,turn,accepted++,tree.seed));
                }
            }
            return found;
        }
    }

    public sealed partial class Expedition
    {
        public int[] forestReady=new int[ForestGoods.All.Length];
        [NonSerialized] int forestTask;
        [NonSerialized] float forestLeft,forestTotal;
        public bool ForestBusy=>forestTask>0 && forestLeft>0;
        public float ForestProgress=>ForestBusy?1-forestLeft/forestTotal:0;
        public bool ForestWaterWork=>forestTask==ForestGoods.WaterTask;
        public bool ForestNodeReady(int i)=>i>=0&&i<ForestGoods.All.Length&&forestReady!=null&&i<forestReady.Length&&day>=forestReady[i];
        public (float x,float z) ForestTarget()
        {
            if(AlderCacheWorking)return (AlderbreakPaperMap.CacheX,AlderbreakPaperMap.CacheZ);
            if(ShorelineStationWork)return (ShorelineStation.X,ShorelineStation.Z);
            if(ForestBerries.IsTask(forestTask))return ForestBerries.Nodes[forestTask-ForestBerries.Task];
            if(HenActionBusy)return OrchardHen.Station(forestTask);
            if(WildlifeHarvesting)return WildHarvestTarget();
            if(OrchardGathering)return (OrchardFruit.TreeX,OrchardFruit.TreeZ(forestTask-OrchardFruit.Task));
            if(ForestRestWork)return forestTask==ForestGoods.RestTask?(Foxglove.TentX,Foxglove.TentZ):(Foxglove.Tent2X,Foxglove.Tent2Z);
            if(ForestFishingWork)return (ForestGoods.FishX,ForestGoods.FishZ);
            if(ForestWaterWork)return (ForestGoods.WaterX,ForestGoods.WaterZ);
            if(forestTask>0&&forestTask<=ForestGoods.All.Length){var f=ForestGoods.All[forestTask-1];return (f.x,f.z);}
            return (X,Z);
        }
        internal void RestoreForestGoods()
        {
            if(forestReady==null)forestReady=new int[ForestGoods.All.Length];
            if(forestReady.Length!=ForestGoods.All.Length)Array.Resize(ref forestReady,ForestGoods.All.Length);
            for(int i=0;i<forestReady.Length;i++)if(forestReady[i]<0)forestReady[i]=0;
            forestTask=0;forestLeft=forestTotal=0;RestoreFishing();RestoreOrchardFruit();RestoreHen();RestoreShorelineStation();RestoreBerryPatches();
        }
        bool ForestArea=>level==0 && driver==0 && inside==null && Reedwater.InForest(X,Z);
        int ForestNear()
        {
            int hen=HenNear();if(hen!=0)return hen;
            int orchard=OrchardNear();if(orchard>=0)return OrchardFruit.Task+orchard;
            if(!ForestArea)return 0;
            if(AlderCacheNear())return AlderbreakPaperMap.Task;
            if(WildCarcassNear()!=null)return WildHarvestTask;
            if(ShorelineStationNear())return ShorelineStation.Task;
            int rest=TentRestNear();if(rest!=0)return rest;
            if(Reedwater.Pier(X,Z)&&Range(ForestGoods.FishX,ForestGoods.FishZ)<1.42f)return ForestGoods.FishTask;
            if(Reedwater.Pier(X,Z)&&Range(ForestGoods.WaterX,ForestGoods.WaterZ)<1.6f)
                return ForestGoods.WaterTask;
            int berry=BerryNear();if(berry!=0)return berry;
            int best=0;float gap=1.65f;
            for(int i=0;i<ForestGoods.All.Length;i++)
            {
                var f=ForestGoods.All[i];float d=Range(f.x,f.z);
                if(d<gap && Clear(X,Z,f.x,f.z)){gap=d;best=i+1;}
            }
            return best;
        }
        public string ForestPrompt
        {
            get
            {
                if(ForestBusy)return ShorelineStationWork?"E   Cancel station work":HenActionBusy?"E   Cancel hen care":WildlifeHarvesting?"E   Cancel harvesting":ForestRestWork?"E   Cancel rest":ForestFishingWork?"E   Cancel fishing":ForestWaterWork?"E   Cancel filling":"E   Cancel gathering";
                int i=ForestNear();if(i==0)return "";
                if(i==AlderbreakPaperMap.Task)return AlderCachePrompt;
                if(i==ShorelineStation.Task)return ShorelineStationPrompt;
                if(OrchardHen.Task(i))return HenPrompt(i);
                if(i==WildHarvestTask)return WildHarvestPrompt;
                if(ForestBerries.IsTask(i))return BerryPrompt(i-ForestBerries.Task);
                if(AppleTask(i))return AppleAvailable(i-OrchardFruit.Task)?"E   Gather ripe apples":"Picked clean • check later";
                if(i==ForestGoods.RestTask||i==ForestGoods.RestTask+1)return TentRestPrompt;
                if(i==ForestGoods.FishTask)return !fishingRig?"Fishing rig needed":FishRemaining<=0?"Fish scarce • try tomorrow":pondLevel>=75?"E   Cast line • high water":CalendarDate.Season==CountySeason.Winter?"E   Cast line • cold water":"E   Cast line";
                if(i==ForestGoods.WaterTask)return camp.jug<4?"E   Fill jug (raw water)":"Jug full";
                var f=ForestGoods.All[i-1];
                if(!ForestNodeReady(i-1))return f.regrowth>0?"Picked clean • check later":"Boards recovered";
                return f.Herb?(ForestGoods.Yield(f,CalendarDate.Season)==1?"E   Gather sparse forest herbs":"E   Gather forest herbs"):"E   Recover trail boards";
            }
        }
        void StartForestUse(int i,bool bait=false)
        {
            if(Combat || grab>0 || searching!=null){Tell("Lose pursuers first");return;}
            if(i==AlderbreakPaperMap.Task){StartAlderCache();return;}
            if(i==ShorelineStation.Task){StartShorelineStation();return;}
            if(OrchardHen.Task(i)){StartHenAction(i);return;}
            if(i==WildHarvestTask){StartWildHarvest();return;}
            if(ForestBerries.IsTask(i)){StartBerryGather(i-ForestBerries.Task);return;}
            if(AppleTask(i))
            {
                if(!AppleAvailable(i-OrchardFruit.Task)){Tell("Picked clean • try another day");return;}
                forestTotal=forestLeft=2.8f*GatherMultiplier;forestTask=i;Plant();Noise(X,Z,4,"rustle");return;
            }
            if(i>=ForestGoods.RestTask)
            {
                if(!TentRestSafe || !RestSupplies || fatigue<20){Tell(TentRestPrompt);return;}
                forestTotal=forestLeft=8.2f;forestTask=i;Plant();return;
            }
            if(i==ForestGoods.FishTask)
            {
                if(!fishingRig){Tell("Craft a fishing rig at the shelter");return;}
                if(FishRemaining<=0){Tell("Fish scarce • try tomorrow");return;}
                forestTotal=(Dusk?4.8f:Raining?5.5f:6.2f)*PondFishingMultiplier*SeasonalFishingTime*(bait?.78f:1);
            }
            else if(i==ForestGoods.WaterTask)
            {
                if(camp.jug>=4){Tell("Jug full");return;}
                forestTotal=2.8f;
            }
            else
            {
                if(!ForestNodeReady(i-1)){Tell("Nothing to gather here");return;}
                forestTotal=3.1f;
            }
            forestTotal*=GatherMultiplier;forestTask=i;forestLeft=forestTotal;Plant();Noise(X,Z,5,"rustle");
        }
        bool TryForestUse()
        {
            if(ForestBusy){CancelForestWork();return true;}
            int i=ForestNear();if(i==0)return false;
            StartForestUse(i);return true;
        }
        public void CancelForestWork()
        {
            if(!ForestBusy)return;
            bool station=ShorelineStationWork,fishing=ForestFishingWork,rest=ForestRestWork;forestTask=0;forestLeft=forestTotal=0;Tell(station?"Station work cancelled":rest?"Rest cancelled":fishing?"Fishing cancelled":"Gathering cancelled");
        }
        void ForestTick(float dt,float magnitude)
        {
            ObserveBerryPatches();
            if(!ForestBusy)return;
            if(magnitude>.28f || Combat || damageFlash>.12f || grab>0 || ForestNear()!=forestTask || ForestRestWork && (!TentRestSafe||!RestSupplies) || HenActionBusy&&!HenSafe || ShorelineStationWork&&!ShorelineStationSafe || AlderCacheWorking&&!AlderCacheSafe)
            {CancelForestWork();return;}
            forestLeft-=dt;
            if(forestLeft>0)return;
            int i=forestTask;forestTask=0;forestLeft=forestTotal=0;
            if(i==AlderbreakPaperMap.Task){CompleteAlderCache();return;}
            if(i==ShorelineStation.Task){CompleteShorelineStation();return;}
            if(OrchardHen.Task(i)){CompleteHenAction(i);return;}
            if(i==WildHarvestTask){CompleteWildHarvest();return;}
            if(ForestBerries.IsTask(i)){CompleteBerryGather(i-ForestBerries.Task);return;}
            if(AppleTask(i)){LandApples(i-OrchardFruit.Task);return;}
            if(i>=ForestGoods.RestTask){CompleteTentRest();return;}
            if(i==ForestGoods.FishTask){LandFish();return;}
            if(i==ForestGoods.WaterTask)
            {
                camp.jug=4;Noise(X,Z,5,"splash");Tell("Pond water collected • untreated");return;
            }
            var f=ForestGoods.All[i-1];
            int count=ForestGoods.Yield(f,CalendarDate.Season),regrow=ForestGoods.Regrowth(f,CalendarDate.Season);
            if(!ForestNodeReady(i-1) || !bag.Add(f.item,count)){Tell("Pack full • nothing taken");return;}
            forestReady[i-1]=regrow>0?day+regrow:int.MaxValue;PersonalStoryGather(f.item);
            GainSkill(PlayerSkill.Trailcraft,1);Noise(X,Z,7,"rustle");Tell(f.Herb?(count==1?"Gathered 1 herb":"Gathered 2 herbs"):"Recovered 2 trail boards");
        }
    }
}
