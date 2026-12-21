using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int NoaWinterTracking=30,NoaWinterOpen=1,NoaWinterFiled=2;
        public const string NoaWinterPrepareAction="Prepare winter trail flags";
        public int noaWinterStatus;
        public float noaWinterStartAt,noaWinterPreparedAt,noaWinterSurveyAt,noaWinterFiledAt;
        [NonSerialized] int noaWinterNext;
        [NonSerialized] float noaWinterX,noaWinterZ;
        // Existing eastern approach and ranger spur; neither the pond crossing
        // nor the west junction of the separate Alderbreak paper map.
        public static readonly (float x,float z)[] NoaWinterPosts={
            Reedwater.Trails[0][1],Reedwater.Trails[0][2],Reedwater.Trails[0][3],
            Reedwater.Trails[1][1],Reedwater.Trails[1][2]};
        bool NoaWinterEligible=>Origin==SurvivorOrigin.ForestSurveyor&&PersonalStoryCompleted&&noaWaystationStatus is NoaWaystationWater or NoaWaystationRest;
        public bool NoaWinterDiscovered=>NoaWinterEligible&&noaWinterStatus>0;
        public bool NoaWinterActive=>NoaWinterDiscovered&&noaWinterStatus==NoaWinterOpen;
        public bool NoaWinterSurveyed=>noaWinterSurveyAt>0;
        public int NoaWinterChecks=>NoaWinterSurveyed?NoaWinterPosts.Length:noaWinterNext;
        public int NoaWinterRow=>AlderMapChronicleIndex+(AlderMapDiscovered?1:0);
        public bool NoaWinterFrost=>CountyFrostAppearance.Condition(this)!=GroundFrost.None;
        public bool NoaWinterCanPrepare(Fitting o)=>NoaWinterActive&&noaWinterPreparedAt<=0&&o==NoaRangerNote&&NoaNearNote(o);
        public bool NoaWinterCanFile=>NoaWinterActive&&NoaWinterSurveyed&&NoaNearNote(NoaRangerNote);
        public string NoaWinterLabel=>noaWinterStatus==NoaWinterFiled?"Winter survey filed":NoaWinterSurveyed?"RETURN":"Active";
        public string NoaWinterObjective=>!NoaWinterActive?NoaWinterLabel:
            noaWinterPreparedAt<=0?"Prepare flags at the ranger notebook":NoaWinterSurveyed?"File the winter survey at the ranger notebook":
            !NoaWinterFrost?"Wait for dry winter ground frost":noaWinterNext<=0?"Walk to the eastern trail start":"Follow the next frosted trail bend";
        public string NoaWinterInstruction=>noaWinterStatus switch{
            NoaWinterFiled=>"Noa walked the real eastern ridge in frost and marked the approach to the ranger cabin. The record is historical; changing weather can hide the trail again.",
            NoaWinterOpen when noaWinterPreparedAt<=0=>"Noa returned to the Foxglove log. At the ranger cabin, use its notebook to cut one cloth into trail flags. No supplies are given by the journal.",
            NoaWinterOpen when NoaWinterSurveyed=>"The eastern approach was surveyed under real frost. File the account safely at the ranger notebook.",
            NoaWinterOpen=>"On a dry frosty winter morning, start at the eastern trail marker. Walk the existing trail through its bends toward the ranger cabin. Leaving the trail, thaw or danger resets the walk, not the cloth payment.",
            _=>"After the Foxglove waystation report, reopen the original crew log to start a winter trail survey."};
        void ObserveNoaWinterNote(Fitting o)
        {
            if(!NoaWinterEligible||noaWinterStatus!=0||o!=NoaCrewLog||!NoaNearNote(o)||!NoaCampSecure)return;
            noaWinterStatus=NoaWinterOpen;noaWinterStartAt=MealNow;
            LogEntry("Noa reopened the crew log for the winter trail");
        }
        string PrepareNoaWinter(Fitting o)
        {
            if(!NoaWinterCanPrepare(o))return "Return safely to the ranger notebook";
            if(!bag.Take(Item.Cloth))return "Bring one cloth for winter trail flags";
            noaWinterPreparedAt=MealNow;LogEntry("Noa cut one cloth into winter trail flags");return "Winter trail flags prepared";
        }
        void ResetNoaWinterWalk()
        {
            if(noaWinterNext==0)return;
            noaWinterNext=0;if(!NoaWinterSurveyed)LogEntry("Winter survey interrupted • restart at the east trail");
        }
        void ObserveNoaWinterWalk(float ox,float oz)
        {
            if(!NoaWinterActive||noaWinterPreparedAt<=0||NoaWinterSurveyed)return;
            if(!NoaWinterFrost||!NoaOnFoot||inside!=null||PondWet(X,Z)||Reedwater.TrailGap(X,Z)>1.28f||
                noaWinterNext>0&&Distance(ox,oz,noaWinterX,noaWinterZ)>.08f)
            {ResetNoaWinterWalk();return;}
            float d=Distance(ox,oz,X,Z);
            if(d>.42f){ResetNoaWinterWalk();return;}
            noaWinterX=X;noaWinterZ=Z;if(d<.013f)return;
            var post=NoaWinterPosts[noaWinterNext];
            if(Range(post.x,post.z)>.75f)return;
            noaWinterNext++;
            if(noaWinterNext==NoaWinterPosts.Length)
            {noaWinterSurveyAt=MealNow;LogEntry("Noa completed the actual frosted trail walk");}
        }
        public string FileNoaWinter()
        {
            if(noaWinterStatus==NoaWinterFiled)return "Winter survey already filed";
            if(!NoaWinterCanFile)return "Return safely to the ranger notebook";
            noaWinterStatus=NoaWinterFiled;noaWinterFiledAt=MealNow;
            if(tracking==NoaWinterTracking)tracking=0;LogEntry(NoaWinterLabel);return NoaWinterLabel;
        }
        public bool TrackNoaWinter()
        {
            if(!NoaWinterActive)return false;tracking=NoaWinterTracking;pin=-1;ClearGuide();return true;
        }
        public bool NoaWinterDestination(out float x,out float z)
        {
            x=z=0;if(!NoaWinterActive)return false;
            if(level!=0||noaWinterPreparedAt<=0||NoaWinterSurveyed)
            {
                var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):NoaRangerNote;
                if(o==null)return false;x=o.X;z=o.Z;return true;
            }
            var p=NoaWinterPosts[noaWinterNext];x=p.x;z=p.z;return true;
        }
        public void RestoreNoaWinter()
        {
            noaWinterNext=0;
            bool Stamp(float n)=>n>0&&n<=MealNow+1;
            if(!NoaWinterEligible||noaWinterStatus<0||noaWinterStatus>NoaWinterFiled||noaWinterStatus>0&&!Stamp(noaWinterStartAt))noaWinterStatus=0;
            if(noaWinterStatus==0)noaWinterStartAt=0;
            if(noaWinterStatus==0||!Stamp(noaWinterPreparedAt)||noaWinterPreparedAt<noaWinterStartAt)noaWinterPreparedAt=0;
            if(noaWinterPreparedAt<=0||!Stamp(noaWinterSurveyAt)||noaWinterSurveyAt<noaWinterPreparedAt)noaWinterSurveyAt=0;
            if(noaWinterStatus==NoaWinterFiled&&(noaWinterSurveyAt<=0||!Stamp(noaWinterFiledAt)||noaWinterFiledAt<noaWinterSurveyAt))noaWinterStatus=NoaWinterOpen;
            if(noaWinterStatus!=NoaWinterFiled)noaWinterFiledAt=0;
            if(!NoaWinterActive&&tracking==NoaWinterTracking)tracking=0;
        }
    }
}
