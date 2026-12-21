using System;
namespace Greywood
{
    public static class AlderbreakPaperMap
    {
        public const int Paper=7398,Task=124;
        // Real westbound fork from Reedwater.Trails[2], then a dry shoulder
        // beside the next bend; never a new road or impassable obstacle.
        public const float ForkX=-132.6f,ForkZ=71.5f,CacheX=-136.4f,CacheZ=74.65f;
        public const int Bandages=2;
        public static void InstallPaper(Parcel cabin)
        {
            cabin.items.Add(new Fitting{id=Paper,house=cabin,kind=Fixture.Note,label="Annotated trail map",
                x=cabin.x+1.65f,z=cabin.z-cabin.d+.2f,yaw=0,height=1.18f,
                state=new Change{id=Paper},loot=Item.Journal});
        }
    }
    public sealed partial class Expedition
    {
        public const int AlderMapTracking=29,AlderMapRead=1,AlderMapFork=2,AlderMapRecovered=3;
        public int alderMapStatus;
        public float alderMapReadAt,alderMapForkAt,alderMapRecoveredAt;
        public bool AlderMapDiscovered=>alderMapStatus>0;
        public bool AlderMapActive=>alderMapStatus is AlderMapRead or AlderMapFork;
        public bool AlderMapCollected=>alderMapStatus==AlderMapRecovered;
        public int AlderMapChronicleIndex=>henReportStatus!=0?22:21;
        public bool AlderCacheWorking=>ForestBusy&&forestTask==AlderbreakPaperMap.Task;
        bool AlderMapOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&!Combat;
        bool AlderMapLight=>!Night&&!Dusk||flashlight&&battery>0;
        bool AlderCacheSafe=>AlderMapOnFoot&&!LocalCampDanger(4)&&AlderMapLight;
        bool ReadAlderPaper(Fitting o)
        {
            if(o.id!=AlderbreakPaperMap.Paper||o.house?.id!=Reedwater.Cabin)return false;
            if(!AlderMapOnFoot||HandsBusy||LocalCampDanger(3)||!o.house.Contains(X,Z)||Range(o.X,o.Z)>2||
                !o.house.Sight(X,Z,o.X,o.Z))return true;
            if(!AlderMapDiscovered)
            {alderMapStatus=AlderMapRead;alderMapReadAt=MealNow;LogEntry("Annotated Alderbreak map copied");}
            Tell(AlderMapCollected?"The trail tin has already been recovered":"Pencil map • West fork and a tin beneath the marker");return true;
        }
        void ObserveAlderTrailWalk(float oldX,float oldZ)
        {
            if(alderMapStatus!=AlderMapRead||!AlderMapOnFoot||inside!=null||
                !Reedwater.InForest(X,Z)||PondWet(X,Z)||Reedwater.TrailGap(X,Z)>1.6f||
                Distance(oldX,oldZ,X,Z)<.015f||Distance(oldX,oldZ,X,Z)>.42f||
                Range(AlderbreakPaperMap.ForkX,AlderbreakPaperMap.ForkZ)>1.45f)return;
            alderMapStatus=AlderMapFork;alderMapForkAt=MealNow;
            Tell("West fork found • Follow the bend northwest");LogEntry(notice);
        }
        bool AlderCacheNear()=>alderMapStatus==AlderMapFork&&level==0&&driver==0&&boarding==0&&inside==null&&
            !PondWet(X,Z)&&Range(AlderbreakPaperMap.CacheX,AlderbreakPaperMap.CacheZ)<=1.45f&&
            Clear(X,Z,AlderbreakPaperMap.CacheX,AlderbreakPaperMap.CacheZ);
        string AlderCachePrompt=>!AlderMapLight?"Wait for daylight or use a charged flashlight":
            !AlderCacheSafe?"Clear nearby infected before searching":"E   Recover the trail medicine tin";
        void StartAlderCache()
        {
            if(!AlderCacheNear()||!AlderCacheSafe||HandsBusy){Tell(AlderCachePrompt);return;}
            forestTask=AlderbreakPaperMap.Task;forestTotal=forestLeft=(Raining?5.4f:3.2f)*GatherMultiplier;Plant();Noise(X,Z,4,"rustle");
        }
        void CompleteAlderCache()
        {
            if(!AlderCacheNear()||!AlderCacheSafe)return;
            // The only contents are the two authored finite bandages.
            // Atomic existing Pack.Add; full pack leaves the tin untouched.
            if(!bag.Add(Item.Bandage,AlderbreakPaperMap.Bandages)){Tell("Pack full • nothing taken");return;}
            alderMapStatus=AlderMapRecovered;alderMapRecoveredAt=MealNow;
            if(tracking==AlderMapTracking)tracking=0;Noise(X,Z,6,"rustle");
            Tell("Trail medicine tin recovered • 2 bandages");LogEntry(notice);
        }
        public string AlderMapLabel=>alderMapStatus switch{AlderMapRead=>"Map copied",AlderMapFork=>"Fork located",AlderMapRecovered=>"Tin recovered",_=>"Unheard"};
        public string AlderMapObjective=>alderMapStatus switch{
            AlderMapRead=>"Follow the north trail to the west fork",
            AlderMapFork=>!AlderMapLight?"Use daylight or a charged flashlight":"Look for the tin beneath the trail marker",
            AlderMapRecovered=>"Tin recovered",_=>"Unheard"};
        public string AlderMapInstruction=>alderMapStatus switch{
            AlderMapRead=>"The handwritten map marks the west fork beyond the cabin. Follow the dry trail south, then west along the north bank; approach the marked fork on foot.",
            AlderMapFork=>"A pencil arrow points northwest along the bend, beneath a weathered board. Search the small medicine tin. Darkness needs a charged flashlight; rain lengthens the search. Clear infected first.",
            AlderMapRecovered=>"The two original bandages have been recovered from the medicine tin. Nothing restocks here. The copied map remains in your notebook.",
            _=>"Read the separate annotated trail map inside the ranger cabin."};
        public bool TrackAlderMap()
        {
            if(!AlderMapActive)return false;tracking=AlderMapTracking;pin=-1;ClearGuide();return true;
        }
        public bool AlderMapDestination(out float x,out float z)
        {
            // The paper marks the fork, not a magically precise cache coordinate.
            x=AlderbreakPaperMap.ForkX;z=AlderbreakPaperMap.ForkZ;
            if(!AlderMapActive)return false;
            if(level!=0){var stair=ByKey(level)?.Find(Fixture.Stairs);if(stair==null)return false;x=stair.X;z=stair.Z;}
            return true;
        }
        public void RestoreAlderMap()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            // Never reopen an explicitly collected tin because of damaged date metadata.
            if(alderMapStatus==AlderMapRecovered)
            {
                if(!Stamp(alderMapReadAt))alderMapReadAt=0;
                if(!Stamp(alderMapForkAt)||alderMapForkAt<alderMapReadAt)alderMapForkAt=0;
                if(!Stamp(alderMapRecoveredAt)||alderMapRecoveredAt<alderMapForkAt)alderMapRecoveredAt=0;
                if(tracking==AlderMapTracking)tracking=0;return;
            }
            if(alderMapStatus<0||alderMapStatus>AlderMapRecovered||
                alderMapStatus>0&&!Stamp(alderMapReadAt))alderMapStatus=0;
            if(alderMapStatus>=AlderMapFork&&(!Stamp(alderMapForkAt)||alderMapForkAt<alderMapReadAt))alderMapStatus=AlderMapRead;
            if(alderMapStatus==0)alderMapReadAt=0;
            if(alderMapStatus<AlderMapFork)alderMapForkAt=0;
            if(alderMapStatus<AlderMapRecovered)alderMapRecoveredAt=0;
            if(!AlderMapActive&&tracking==AlderMapTracking)tracking=0;
        }
    }
}
