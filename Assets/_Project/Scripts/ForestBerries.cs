using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class ForestBerries
    {
        // Fictional edible plant; positions are beside real Alderbreak trails.
        public const int Task=130;
        public static readonly (float x,float z)[] Nodes={(-119.8f,71.8f),(-140.5f,74.5f)};
        public static bool IsTask(int task)=>task>=Task&&task<Task+Nodes.Length;
        public static bool InSeason(CountySeason season)=>season is CountySeason.Summer or CountySeason.Autumn;
        public static int Yield(CountySeason season)=>season==CountySeason.Summer?2:season==CountySeason.Autumn?1:0;
        public static int Regrowth(CountySeason season)=>season==CountySeason.Autumn?3:2;
        public static bool ClearSite(List<Parcel> county,float x,float z)
        {
            if(!Reedwater.InForest(x,z)||Reedwater.Shore(x,z)<1.25f||Reedwater.TrailGap(x,z)<1.1f||Reedwater.TrailGap(x,z)>3.3f||
                County.StreetDistance(x,z)<4.5f||Foxglove.Clearing(x,z)||!SceneryClearance.BuildingFree(county,x,z,.60f))return false;
            foreach(var tree in Reedwater.Trees)if(Expedition.Distance(x,z,tree.x,tree.z)<tree.radius+.45f)return false;
            foreach(var n in ForestGoods.All)if(Expedition.Distance(x,z,n.x,n.z)<2.15f)return false;
            if(Expedition.Distance(x,z,AlderbreakPaperMap.CacheX,AlderbreakPaperMap.CacheZ)<2f||
                Expedition.Distance(x,z,ShorelineStation.X,ShorelineStation.Z)<2f)return false;
            return true;
        }
    }
    public sealed partial class Expedition
    {
        public const int BerryLifetime=1440;
        public int[] berryReady=new int[ForestBerries.Nodes.Length];
        public bool[] berryKnown=new bool[ForestBerries.Nodes.Length];
        public bool BerryPatchKnown(int i)=>berryKnown!=null&&i>=0&&i<berryKnown.Length&&berryKnown[i];
        public string BerryMapLabel(int i)=>!BerryPatchKnown(i)?"":!ForestBerries.InSeason(CalendarDate.Season)?"Berry patch • dormant":BerriesReady(i)?"Berry patch • ripe":"Berry patch • picked";
        public int BerryMapColor(int i)=>!ForestBerries.InSeason(CalendarDate.Season)?0x77816b:BerriesReady(i)?0x953e52:0x927b67;
        void ObserveBerryPatches()
        {
            if(!ForestArea||health<=0)return;
            for(int i=0;i<ForestBerries.Nodes.Length;i++)
            {
                if(BerryPatchKnown(i))continue;
                var n=ForestBerries.Nodes[i];
                if(Range(n.x,n.z)<=4.25f&&Clear(X,Z,n.x,n.z))berryKnown[i]=true;
            }
        }
        public bool BerryGathering=>ForestBusy&&ForestBerries.IsTask(forestTask);
        public bool BerriesReady(int i)=>i>=0&&i<ForestBerries.Nodes.Length&&berryReady!=null&&i<berryReady.Length&&day>=berryReady[i]&&ForestBerries.InSeason(CalendarDate.Season);
        void RestoreBerryPatches()
        {
            if(berryKnown==null)berryKnown=new bool[ForestBerries.Nodes.Length];
            if(berryKnown.Length!=ForestBerries.Nodes.Length)Array.Resize(ref berryKnown,ForestBerries.Nodes.Length);
            if(berryReady==null)berryReady=new int[ForestBerries.Nodes.Length];
            if(berryReady.Length!=ForestBerries.Nodes.Length)Array.Resize(ref berryReady,ForestBerries.Nodes.Length);
            for(int i=0;i<berryReady.Length;i++)berryReady[i]=Math.Clamp(berryReady[i],0,day+3);
        }
        int BerryNear()
        {
            if(!ForestArea)return 0;
            for(int i=0;i<ForestBerries.Nodes.Length;i++)
            {
                var n=ForestBerries.Nodes[i];
                if(Range(n.x,n.z)<1.55f&&Clear(X,Z,n.x,n.z))return ForestBerries.Task+i;
            }
            return 0;
        }
        string BerryPrompt(int i)=>!ForestBerries.InSeason(CalendarDate.Season)?"Berries out of season":BerriesReady(i)?"E   Gather wild berries":"Picked clean • check later";
        void StartBerryGather(int i)
        {
            if(!BerriesReady(i)){Tell(BerryPrompt(i));return;}
            forestTask=ForestBerries.Task+i;forestLeft=forestTotal=3.4f*GatherMultiplier;Plant();Noise(X,Z,3,"rustle");
        }
        void CompleteBerryGather(int i)
        {
            var season=CalendarDate.Season;int n=ForestBerries.Yield(season);
            if(!BerriesReady(i)){Tell(BerryPrompt(i));return;}
            if(!bag.AddPerishable(Item.Berries,MealNow+BerryLifetime,n)){Tell("Pack full • nothing taken");return;}
            berryReady[i]=day+ForestBerries.Regrowth(season);GainSkill(PlayerSkill.Trailcraft,1);Noise(X,Z,5,"rustle");Tell("Gathered wild berries");
        }
    }
}
