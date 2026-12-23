using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // A separate fictional boredom state, not a diagnosis or threat
        // detector. It never inflicts injury, changes attacks or awards XP.
        public float playerBoredom,boredomIdleMinutes;
        public int moodReadDay,moodChatDay,lastSleepQuality;
        [NonSerialized] bool observingSleep;
        [NonSerialized] float sleepBurden,sleepObserved;
        public string LastSleepQuality=>lastSleepQuality switch {1=>"Restful sleep",2=>"Restless sleep",3=>"Uncomfortable sleep",_=>""};
        void ObserveSleep(float amount,float initialWet,float initialChill)
        {
            if(!observingSleep||amount<=0)return;
            float Burden(float wet,float cold)=>.58f*Math.Max(0,cold-35)/65+.42f*Math.Max(0,wet-30)/70;
            sleepBurden+=amount*(Burden(initialWet,initialChill)+Burden(wetness,chill))*.5f;sleepObserved+=amount;
        }
        // The real existing clock and exposure slices are measured, never a
        // second simulation or an invented penalty for cold rooms alone.
        void FullSleep(float amount,bool sofa,Fitting bedding=null)
        {
            sleepBurden=sleepObserved=0;observingSleep=true;
            try{AdvanceStressRest(amount);}finally{observingSleep=false;}
            float discomfort=sleepObserved>0?sleepBurden/sleepObserved:0;
            if(sofa)discomfort*=1.12f;
            discomfort+=BeddingPenalty(bedding);
            lastSleepQuality=discomfort<.16f?1:discomfort<.43f?2:3;
            fatigue=lastSleepQuality==1?0:Math.Min(fatigue,Math.Min(28,8+discomfort*20));
            Energy=1; // preserve existing stamina, tutorial and healing behavior
        }
        const float BoredomGrace=60,ReadRelief=35,ReadMinutes=15;
        public string BoredomState=>playerBoredom<20?"Engaged":playerBoredom<50?"Restless":playerBoredom<75?"Bored":"Deeply bored";
        public float BoredomRecovery=>1-.08f*Math.Max(0,Math.Min(50,playerBoredom-50))/50;
        bool MoodShelter()
        {
            if(level!=0)return false;
            if(Home&&!Open)return true;
            return inside!=null&&Base(inside.id)?.claimed==true&&inside.Find(Fixture.Door)?.Solid==true;
        }
        bool MoodComfortSafe()
        {
            return health>0&&driver==0&&boarding==0&&climb<=0&&!WalkingStairs&&grab<=0&&searching==null&&
                !ForestBusy&&MoodShelter()&&PerceivedThreatRate(out _)<=0;
        }
        // Only called by actual unpaused Step, never by time skips, construction,
        // sleep, or menu clocks. Brief input cannot instantly erase boredom.
        void MoodIdleTick(float seconds,float magnitude,bool interaction)
        {
            if(seconds<=0||float.IsNaN(seconds))return;
            float amount=seconds*(float)(1440/DaySeconds);
            if(magnitude>.10f||interaction||weaponDelay>0||pushTime>0||!MoodComfortSafe())
            {boredomIdleMinutes=Math.Max(0,boredomIdleMinutes-amount*.5f);return;}
            float waiting=Math.Max(0,BoredomGrace-boredomIdleMinutes);
            boredomIdleMinutes=Math.Min(BoredomGrace,boredomIdleMinutes+amount);
            playerBoredom=ValidPercent(playerBoredom+.18f*Math.Max(0,amount-waiting));
        }
        // Genuine outdoor walk distance provides modest long-term relief for
        // people without a book. There is no benefit for movement input against
        // a wall, menu clicks, coordinate changes, or a stationary safe room.
        void MoodWalk(float oldX,float oldZ)
        {
            if(Indoors||playerBoredom<=0)return;
            playerBoredom=ValidPercent(playerBoredom-.045f*Distance(oldX,oldZ,X,Z));
        }
        bool SharedMoodBook=>readingCornerStatus==ReadingGifted&&readingCornerBase>=0&&
            Base(readingCornerBase)?.claimed==true&&ReadingMaya.homeId==readingCornerBase&&
            ReadingMaya.joined&&ReadingMaya.hp>0&&!ReadingMaya.team&&!ReadingMaya.escort&&!ReadingMaya.ride.Active&&
            !ReadingMaya.stair.Active&&!ReadingMaya.courier.Active&&ReadingMaya.level==level&&
            Range(ReadingMaya.x,ReadingMaya.z)<=2.6f&&Clear(X,Z,ReadingMaya.x,ReadingMaya.z);
        public bool MoodBookInReach=>bag.Count(Item.Journal)>0||SharedMoodBook;
        public string ReadForComfort()
        {
            if(!MoodBookInReach)return readingCornerStatus==ReadingGifted?"Visit Maya with her shared book or carry a book":"Carry a real book to read";
            if(!MoodComfortSafe())return "Read in a closed safe shelter";
            if(moodReadDay==day)return "Already read for comfort today";
            if(playerBoredom<10)return "Not bored enough to need a reading break";
            // Existing finite book stays in the pack and remains available for
            // Maya's optional gift; original journal Read and missions unchanged.
            bool sharing=SharedMoodBook;
            Advance(ReadMinutes);moodReadDay=day;
            if(!MoodComfortSafe()||!MoodBookInReach)return "Reading break interrupted";
            playerBoredom=ValidPercent(playerBoredom-ReadRelief);boredomIdleMinutes=0;
            if(sharing&&SharedMoodBook)ObserveMorganReading();
            return "Reading eased your boredom";
        }
        // A real person, within the same safe room, available for a short
        // conversation. No passive crew bonus, work interruption or gifts.
        public bool MoodChatAvailable(Resident p)=>p!=null&&camp.people.Contains(p)&&p.joined&&p.hp>=60&&
            !p.escort&&!p.team&&!p.ride.Active&&!p.stair.Active&&!p.courier.Active&&!p.courier.HasCargo&&
            p.salvageLoad==0&&p.job==Duty.Rest&&p.socialBuddy==0&&p.bleedRate<=0&&p.thirst<80&&p.hunger<80&&
            p.fatigue<85&&p.level==level&&p.homeId==Current.id&&Range(p.x,p.z)<=2.6f&&
            Clear(X,Z,p.x,p.z)&&MoodComfortSafe();
        public string ChatForComfort(Resident p)
        {
            if(moodChatDay==day)return "Already chatted for comfort today";
            if(playerBoredom<10)return "Not bored enough to need a chat";
            if(!MoodChatAvailable(p))return "Find a nearby resting survivor in a safe shelter";
            moodChatDay=day;
            Advance(10);
            moodChatDay=day;
            if(!MoodChatAvailable(p))return "Conversation interrupted";
            playerBoredom=ValidPercent(playerBoredom-24);boredomIdleMinutes=0;
            return "Conversation eased your boredom";
        }
        public const string NapAction="Take a one-hour nap";
        bool NapPlace(Fitting f)
        {
            if(health<=0||driver!=0||boarding!=0||WalkingStairs||climb>0||grab>0||searching!=null||ForestBusy||Combat||bleeding>0)return false;
            if(f==null)return AtBed&&!Open&&boards>0&&!enemies.Exists(e=>e.hp>0&&!BabyPassive(e)&&e.level==0&&!e.zooHealthy&&!e.wildDeer&&HomeDistance(e)<4);
            var h=f.house;
            if(h==null||ByKey(h.id)!=h||!h.items.Contains(f)||f.state.removed||f.kind is not (Fixture.Bed or Fixture.Sofa)||
               level!=h.Level||inside!=h||Range(f.X,f.Z)>1.95f||!h.Sight(X,Z,f.X,f.Z)||!(h.below??h).Safe)return false;
            return !enemies.Exists(e=>e.hp>0&&!BabyPassive(e)&&e.level==level&&!e.zooHealthy&&!e.wildDeer&&h.Contains(e.x,e.z));
        }
        static float HomeDistance(Infected e)=>Math.Max(Math.Abs(e.x),Math.Abs(e.z));
        public const string PadReliefCotAction="Pad relief cot (cloth)";
        static bool ReliefCot(Fitting f)=>MilitaryCompoundAppearance.BarracksBunk(f)||MilitaryCompoundAppearance.AidCot(f);
        public static bool CanPadReliefCot(Fitting f)=>ReliefCot(f)&&!f.state.padded&&!f.state.removed;
        static float BeddingPenalty(Fitting f)=>!ReliefCot(f)||f.state.padded?0:MilitaryCompoundAppearance.AidCot(f)?.10f:.06f;
        public static float NapBaseRelief(Fitting f)=>f?.kind==Fixture.Sofa?24:!ReliefCot(f)||f.state.padded?32:MilitaryCompoundAppearance.AidCot(f)?26:28;
        public string PadReliefCot(Fitting f)
        {
            if(!ReliefCot(f)||f.state.padded||f.state.removed)return "Cot already padded or unavailable";
            if(!NapPlace(f))return "Secure the cot and clear threats first";
            if(bag.Count(Item.Cloth)<1)return "Need one cloth for padding";
            Advance(8);
            if(!NapPlace(f))return "Padding interrupted by danger";
            if(!bag.Take(Item.Cloth))return "Need one cloth for padding";
            f.state.padded=true;Changed(f);Refresh(true);return "Relief cot padded";
        }
        public string TakeNap(Fitting f=null)
        {
            if(!NapPlace(f))return "Secure a reachable bed and clear threats before napping";
            if(fatigue<20)return "Not tired enough to nap";
            if(!BabyMode&&(hunger+pressure*hungerPerHour>=95||thirst+pressure*thirstPerHour>=95))return "Eat and drink before napping";
            float relief=NapBaseRelief(f);
            if(wetness>=50||chill>=50)relief*=.65f;
            AdvanceStressRest(60);
            if(!NapPlace(f))return "Nap interrupted by danger";
            fatigue=Math.Max(0,fatigue-relief);Energy=Math.Max(Energy,.75f);
            // No dawn/tutorial flag, health bonus, new actor or free supplies.
            return "One-hour nap complete";
        }
        public void RestorePlayerMood()
        {
            lastSleepQuality=Math.Max(0,Math.Min(3,lastSleepQuality));observingSleep=false;sleepBurden=sleepObserved=0;
            playerBoredom=ValidPercent(playerBoredom);
            boredomIdleMinutes=float.IsNaN(boredomIdleMinutes)?0:Math.Max(0,Math.Min(BoredomGrace,boredomIdleMinutes));
            moodReadDay=Math.Max(0,Math.Min(day,moodReadDay));
            moodChatDay=Math.Max(0,Math.Min(day,moodChatDay));
        }
    }
}
