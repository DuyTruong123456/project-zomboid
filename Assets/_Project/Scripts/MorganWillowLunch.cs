using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int MorganLunchTracking=35,MorganLunchOpen=1,MorganLunchFiled=2;
        public int morganLunchStatus,morganLunchBay=-1,morganLunchDiner=-1;
        public float morganLunchStartedAt,morganLunchQueuedAt,morganLunchCookedAt,morganLunchExpiry,morganLunchDinedAt,morganLunchFiledAt;
        bool MorganLunchEligible=>Origin==SurvivorOrigin.Morgan&&PersonalStoryCompleted&&morganRefugeStatus is MorganRefugePrepared or MorganRefugeOccupied;
        public bool MorganLunchDiscovered=>MorganLunchEligible&&morganLunchStatus>0;
        public bool MorganLunchActive=>MorganLunchDiscovered&&morganLunchStatus==MorganLunchOpen;
        public int MorganLunchRow=>MaraFollowRow+(MaraFollowDiscovered?1:0);
        public string MorganLunchDinerName=>morganLunchDiner>=0&&morganLunchDiner<camp.people.Count?camp.people[morganLunchDiner].Name:"";
        bool MorganLunchSafe=>MorganOnFoot&&MorganRefugeBase?.claimed==true&&!MorganRefugeBase.physicalRaid&&MorganRefugeBase.warning<=0&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&(e.level==0||e.level==MorganSchool.above?.Level)&&MorganSchool.Contains(e.x,e.z));
        Installation MorganLunchHearth=>morganLunchBay>=0?MorganRefugeBase?.At(morganLunchBay):null;
        bool MorganLunchNearHearth(Installation s)
        {
            if(s?.kind!=Facility.Hearth||!s.Ready||Range(s.X,s.Z)>3.3f)return false;
            var b=s.Bounds;float dx=X-b.x,dz=Z-b.z;
            float k=Math.Max(Math.Abs(dx)/(b.w*.5f+.12f),Math.Abs(dz)/(b.d*.5f+.12f));
            return k>=1&&Clear(X,Z,b.x+dx/k,b.z+dz/k);
        }
        public bool MorganLunchCanFile=>MorganLunchActive&&morganLunchDinedAt>0&&MorganSchoolSafe&&MorganNearPrincipal;
        public string MorganLunchLabel=>morganLunchStatus==MorganLunchFiled?"Willow lunch recorded":morganLunchDinedAt>0?"RETURN":"Active";
        public string MorganLunchObjective=>!MorganLunchActive?MorganLunchLabel:
            morganLunchDinedAt>0?"File the lunch record at the principal's file":
            morganLunchQueuedAt<=0?"Queue a paid meal at the Willow hearth":
            morganLunchCookedAt<=0?"Wait for the actual Willow meal batch":
            "Witness a resident eat a fresh Willow serving";
        public string MorganLunchInstruction=>morganLunchStatus switch{
            MorganLunchFiled=>"A resident actually ate a fresh meal from the paid Willow batch during a local break. Morgan filed one meal, not a promise of permanent food.",
            MorganLunchOpen when morganLunchDinedAt>0=>"A settled resident finished a fresh serving in person. Secure the ground floor and return to the principal's original file to record Willow's lunch.",
            MorganLunchOpen when morganLunchCookedAt>0=>"On a dry day, stay near a hungry settled worker during their visible food break at an accessible locker or store. Witness a fresh serving from this batch; remote meals and meals from other batches do not count.",
            MorganLunchOpen when morganLunchQueuedAt>0=>"The genuine hearth is cooking with paid food, water and wood. Let it finish; the two normal servings go into the school locker.",
            MorganLunchOpen=>"Build or use a real Willow hearth. Clear both floors. Stand near the hearth and queue the ordinary meal with pantry beans, a plank and clean water.",
            _=>"After Morgan's classroom refuge report, reinspect the principal's original key file."};
        void ObserveMorganLunchNote(Fitting o)
        {
            if(!MorganLunchEligible||morganLunchStatus!=0||o!=MorganPrincipal||!MorganNearPrincipal)return;
            morganLunchStatus=MorganLunchOpen;morganLunchStartedAt=MealNow;LogEntry("Morgan opened the Willow lunch record");
        }
        void CheckMorganLunch()
        {
            if(!MorganLunchActive||morganLunchQueuedAt<=0||morganLunchDinedAt>0)return;
            if(morganLunchCookedAt<=0)
            {
                var s=MorganLunchHearth;
                if(s?.kind==Facility.Hearth&&s.recipe==2&&s.processing>0)return;
            }
            else if(morganLunchExpiry>MealNow&&MorganRefugeBase?.stores.HasMealDeadline(morganLunchExpiry)==true)return;
            morganLunchBay=-1;morganLunchQueuedAt=morganLunchCookedAt=morganLunchExpiry=0;
            LogEntry("No witnessed fresh serving remains • prepare another Willow meal");
        }
        void ObserveMorganLunchQueue(Settlement b,Installation s)
        {
            if(!MorganLunchActive||b!=MorganRefugeBase||!MorganLunchSafe||!MorganLunchNearHearth(s)||morganLunchDinedAt>0)return;
            CheckMorganLunch();
            if(morganLunchQueuedAt>0)return;
            morganLunchBay=s.bay;morganLunchQueuedAt=MealNow;
            LogEntry("Morgan paid for a real Willow meal batch");
        }
        void ObserveMorganLunchCooked(Settlement b,Installation s,float deadline)
        {
            if(!MorganLunchActive||b!=MorganRefugeBase||s!=MorganLunchHearth||morganLunchQueuedAt<=0||morganLunchCookedAt>0)return;
            morganLunchCookedAt=MealNow;morganLunchExpiry=deadline;LogEntry("Willow meal batch reached the real locker");
        }
        void ObserveMorganLunchDiner(Resident p,float deadline,float hunger)
        {
            if(!MorganLunchActive||morganLunchCookedAt<=0||morganLunchDinedAt>0||Current!=MorganRefugeBase||
                !(deadline>MealNow&&Math.Abs(deadline-morganLunchExpiry)<.01f)||!(p.hunger<hunger)||!MedicalSettled(p,Current)||
                !MorganLunchSafe||Range(p.x,p.z)>6||!Clear(X,Z,p.x,p.z))return;
            morganLunchDiner=p.id;morganLunchDinedAt=MealNow;LogEntry("Morgan witnessed a fresh Willow lunch");
        }
        public string FileMorganLunch()
        {
            if(morganLunchStatus==MorganLunchFiled)return "Willow lunch already recorded";
            if(!MorganLunchCanFile)return "Return to the secure Willow principal's file after the meal";
            morganLunchStatus=MorganLunchFiled;morganLunchFiledAt=MealNow;
            if(tracking==MorganLunchTracking)tracking=0;LogEntry(MorganLunchLabel);return MorganLunchLabel;
        }
        public bool TrackMorganLunch()
        {
            if(!MorganLunchActive)return false;tracking=MorganLunchTracking;pin=-1;ClearGuide();return true;
        }
        public bool MorganLunchDestination(out float x,out float z)
        {
            x=z=0;if(!MorganLunchActive)return false;
            if(level==0&&morganLunchDinedAt<=0)
            {
                var s=MorganLunchHearth??MorganRefugeBase?.sites.Find(o=>o.kind==Facility.Hearth&&o.Ready);
                if(s!=null){x=s.X;z=s.Z;return true;}
            }
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                morganLunchDinedAt>0?MorganPrincipal:MorganSchool.Find(Fixture.Door);
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public void RestoreMorganLunch()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!MorganLunchEligible||morganLunchStatus<0||morganLunchStatus>MorganLunchFiled||
                morganLunchStatus>0&&!At(morganLunchStartedAt))morganLunchStatus=0;
            if(morganLunchStatus==0)morganLunchStartedAt=0;
            if(morganLunchStatus==0||!At(morganLunchQueuedAt)||morganLunchQueuedAt<morganLunchStartedAt||morganLunchBay is <0 or >=18)
            {morganLunchQueuedAt=0;morganLunchBay=-1;}
            if(morganLunchQueuedAt<=0||!At(morganLunchCookedAt)||morganLunchCookedAt<morganLunchQueuedAt||
                !(Math.Abs(morganLunchExpiry-(morganLunchCookedAt+720))<.1f))morganLunchCookedAt=morganLunchExpiry=0;
            if(morganLunchCookedAt<=0||!At(morganLunchDinedAt)||morganLunchDinedAt<morganLunchCookedAt||morganLunchDinedAt>=morganLunchExpiry||
                morganLunchDiner<0||morganLunchDiner>=camp.people.Count){morganLunchDiner=-1;morganLunchDinedAt=0;}
            if(morganLunchStatus==MorganLunchFiled&&(morganLunchDinedAt<=0||!At(morganLunchFiledAt)||morganLunchFiledAt<morganLunchDinedAt))morganLunchStatus=MorganLunchOpen;
            if(morganLunchStatus!=MorganLunchFiled)morganLunchFiledAt=0;
            if(!MorganLunchActive&&tracking==MorganLunchTracking)tracking=0;
        }

        // The fourth original school memory uses the surviving library book
        // and the real rescued Maya. It is not another inventory reward.
        public const int MorganReadingTracking=41;
        public int morganReadingBase;
        public float morganReadingAt,morganReadingFiledAt;
        bool MorganReadingEligible=>MorganLunchEligible&&morganLunchStatus==MorganLunchFiled;
        public bool MorganReadingDiscovered=>MorganReadingEligible&&morganReadingAt>0;
        public bool MorganReadingActive=>MorganReadingDiscovered&&morganReadingFiledAt<=0;
        public bool MorganReadingCanFile=>MorganReadingActive&&MorganSchoolSafe&&MorganNearPrincipal;
        public int MorganReadingRow=>CalderWeatherRow+(CalderWeatherDiscovered?1:0);
        public string MorganReadingLabel=>morganReadingFiledAt>0?"Library memory filed":"RETURN";
        public string MorganReadingObjective=>MorganReadingActive?"File Maya's shared reading memory at the Willow principal's file":MorganReadingLabel;
        public string MorganReadingInstruction=>morganReadingFiledAt>0?
            "Morgan recorded a real reading break with Maya and the book recovered from Willow. The school is remembered through the people and stories that survived.":
            "Maya still has a real book recovered from Willow library. Morgan spent a quiet reading break with her at the shelter, then remembered the abandoned classroom. Return safely to the principal's original file to keep that memory.";
        void ObserveMorganReading()
        {
            if(!MorganReadingEligible||MorganReadingDiscovered||!SharedMoodBook||!MoodComfortSafe()||readingCornerStatus!=ReadingGifted||ReadingRecoveredBooks<=0)return;
            morganReadingBase=readingCornerBase;morganReadingAt=MealNow;LogEntry("Morgan shared a real Willow library book with Maya");
        }
        public bool TrackMorganReading()
        {
            if(!MorganReadingActive)return false;tracking=MorganReadingTracking;pin=-1;ClearGuide();return true;
        }
        public bool MorganReadingDestination(out float x,out float z)
        {
            x=z=0;if(!MorganReadingActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):MorganPrincipal;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileMorganReading()
        {
            if(morganReadingFiledAt>0)return "Library memory already filed";
            if(!MorganReadingCanFile)return "Return safely to the Willow principal's file";
            morganReadingFiledAt=MealNow;if(tracking==MorganReadingTracking)tracking=0;LogEntry(MorganReadingLabel);return MorganReadingLabel;
        }
        public void RestoreMorganReading()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            if(!MorganReadingEligible||!Stamp(morganReadingAt)||morganReadingAt<morganLunchFiledAt||morganReadingBase<0||
                morganReadingBase>0&&ByKey(morganReadingBase)==null||readingCornerStatus!=ReadingGifted||ReadingRecoveredBooks<=0)
            {morganReadingAt=0;morganReadingBase=0;}
            if(morganReadingAt<=0||!Stamp(morganReadingFiledAt)||morganReadingFiledAt<morganReadingAt)morganReadingFiledAt=0;
            if(!MorganReadingActive&&tracking==MorganReadingTracking)tracking=0;
        }

        // Fifth chapter is a genuine timely school garden harvest. The
        // existing school community receives the ordinary finite crop only.
        public const int MorganGardenTracking=46;
        public int morganGardenCrop=-1,morganGardenYield;
        public float morganGardenAt,morganGardenFiledAt;
        bool MorganGardenEligible=>MorganReadingEligible&&morganReadingFiledAt>0;
        public bool MorganGardenDiscovered=>MorganGardenEligible&&morganGardenAt>0;
        public bool MorganGardenActive=>MorganGardenDiscovered&&morganGardenFiledAt<=0;
        public bool MorganGardenCanFile=>MorganGardenActive&&MorganSchoolSafe&&MorganNearPrincipal;
        public int MorganGardenRow=>NoaTraceRow+(NoaTraceDiscovered?1:0);
        public string MorganGardenCropName=>(uint)morganGardenCrop<Seed.All.Length?Seed.All[morganGardenCrop].name:"";
        public string MorganGardenLabel=>morganGardenFiledAt>0?"School garden filed":"RETURN";
        public string MorganGardenObjective=>MorganGardenActive?"File the school garden record at the Willow principal's file":MorganGardenLabel;
        public string MorganGardenInstruction=>morganGardenFiledAt>0?
            "Morgan recorded real food harvested in time and placed in Willow's stores. The school garden will need new seeds, water and attention for another crop.":
            "The old school is becoming a place to live again. Morgan harvested a real mature crop from Willow's garden before it went overripe. The ordinary food went into the shelter stores. Return to the principal's file and preserve this new lesson.";
        void ObserveMorganGardenHarvest(Settlement owner,int crop,int amount,int loss,bool manual)
        {
            if(!MorganGardenEligible||MorganGardenDiscovered||!manual||loss!=0||crop<0||crop==3||owner.id!=Parcel.School||
                !owner.claimed||!MorganSchoolSafe||!ReadingMaya.joined||ReadingMaya.hp<=0||ReadingMaya.homeId!=Parcel.School)return;
            morganGardenCrop=crop;morganGardenYield=amount;morganGardenAt=MealNow;LogEntry("Morgan brought a real timely garden harvest to Willow's stores");
        }
        public bool TrackMorganGarden()
        {
            if(!MorganGardenActive)return false;tracking=MorganGardenTracking;pin=-1;ClearGuide();return true;
        }
        public bool MorganGardenDestination(out float x,out float z)
        {
            x=z=0;if(!MorganGardenActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):MorganPrincipal;if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileMorganGarden()
        {
            if(morganGardenFiledAt>0)return "School garden already filed";
            if(!MorganGardenCanFile)return "Return safely to the Willow principal's file";
            morganGardenFiledAt=MealNow;if(tracking==MorganGardenTracking)tracking=0;LogEntry(MorganGardenLabel);return MorganGardenLabel;
        }
        public void RestoreMorganGarden()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            if(!MorganGardenEligible||!Stamp(morganGardenAt)||morganGardenAt<morganReadingFiledAt||
                (uint)morganGardenCrop>=Seed.All.Length||morganGardenCrop==3||morganGardenYield<Seed.All[morganGardenCrop].yield||morganGardenYield>Seed.All[morganGardenCrop].yield+2)
            {morganGardenAt=0;morganGardenCrop=-1;morganGardenYield=0;}
            if(morganGardenAt<=0||!Stamp(morganGardenFiledAt)||morganGardenFiledAt<morganGardenAt)morganGardenFiledAt=0;
            if(!MorganGardenActive&&tracking==MorganGardenTracking)tracking=0;
        }
    }
    public static class MorganReadingChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Morgan reading: "+why);}
        static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
        public static void ObserveGarden(Expedition g)
        {
            Need(g.morganReadingFiledAt>0&&!g.MorganGardenDiscovered,"fifth stays hidden before actual school crop");
            var h=g.ByKey(Parcel.School);var b=g.MorganRefugeBase;g.scares=false;g.health=100;
            g.hunger=g.thirst=g.fatigue=0;g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.Energy=1;
            g.selectedCamp=h.id;At(g,h.x,h.z);Need(b.claimed&&b.stores.Add(Item.Wood,2),"actual finite fixture building material");
            // Real buildable outdoor bed in the original school footprint.
            Installation plot=null;
            for(float dx=-11.5f;dx<=11.5f&&plot==null;dx+=.5f)for(float dz=-11;dz<=11;dz+=1)
            {
                var trial=new Installation{kind=Facility.Garden,bay=3,placed=true,worldX=h.x+dx,worldZ=h.z+dz};
                if(g.CheckSite(trial)!="")continue;
                Need(g.PlaceSite(trial).StartsWith("Materials committed"),"actual paid school raised bed");plot=trial;break;
            }
            Need(plot!=null,"actual school yard placement");
            for(int i=0;i<14&&!plot.Ready;i++)g.Construct(plot,"Work");
            Need(plot.Ready,"actual completed garden");
            bool near=false;for(int n=0;n<16;n++)
            {
                double a=n*Math.PI/8;At(g,plot.X+1.8f*(float)Math.Cos(a),plot.Z+1.8f*(float)Math.Sin(a));
                if(g.AtCamp&&g.Current==b&&!g.obstacles.Exists(o=>o.Overlaps(g.X,g.Z))){near=true;break;}
            }
            Need(near,"actual school garden interaction point");
            g.camp.seeds++;b.raw+=5;int seeds=g.camp.seeds;Need(g.Tend(plot,1,"Plant")=="Planted Carrots"&&g.camp.seeds==seeds-1&&!g.MorganGardenDiscovered,"actual paid seed but no receipt");
            for(int i=0;i<18&&plot.Stage!=5;i++)
            {
                if(plot.wet<40)Need(g.Tend(plot,1,"Water")=="Watered • 1 L","actual finite soil water");g.Advance(120);
            }
            Need(plot.Stage==5&&plot.HarvestLoss==0&&!g.MorganGardenDiscovered,"actual timely ripe crop but no receipt until harvest");
            int food=b.stores.Count(Item.Food),points=g.MissionSkillPoints;
            Need(g.Tend(plot,1,"Harvest").StartsWith("Stored")&&b.stores.Count(Item.Food)==food+Seed.All[1].yield&&g.MorganGardenActive&&g.morganGardenYield==Seed.All[1].yield&&g.MissionSkillPoints==points,"actual timely harvest in ordinary school stores, no reward");
            Need(g.TrackMorganGarden()&&ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.MorganGarden&&row.Tracked&&row.Selection==g.MorganGardenRow)&&g.FileMorganGarden()=="Return safely to the Willow principal's file","actual local tracking but no remote filing");
        }
        public static void Observe(Expedition g)
        {
            Need(g.morganLunchStatus==Expedition.MorganLunchFiled&&!g.MorganReadingDiscovered,"fourth chapter hidden until actual shared read");
            var school=g.ByKey(Parcel.School);var maya=g.ReadingMaya;var note=school.items.Find(o=>o.label=="Principal's key file");
            g.scares=false;g.health=100;g.hunger=g.thirst=g.fatigue=0;g.Energy=1;
            g.selectedCamp=school.id;At(g,note.X,note.Z-.65f);
            Need(maya.joined&&maya.homeId==school.id&&g.MorganRefugeBase.claimed,"real prior rescued and settled Maya");
            Need(g.Assign(maya,Duty.Rest)=="Maya • Rest","actual local rest assignment");
            // Disposable test placement only: use the actual settled resident
            // in the clear, closed original principal's room.
            maya.x=g.X+.35f;maya.z=g.Z;maya.level=0;maya.hp=100;maya.team=maya.escort=false;
            g.Progress();
            Need(g.ReadingCornerActive||g.readingCornerStatus==Expedition.ReadingGifted,"real local library request");
            if(g.readingCornerStatus!=Expedition.ReadingGifted)
            {
                var shelf=school.items.Find(o=>o.label=="Library"&&o.state.stock>0);
                Need(shelf!=null,"actual finite school library shelf");
                At(g,shelf.X,shelf.Z-.65f);g.Act(shelf,"Open");g.Act(shelf,"Search");
                for(int n=0;n<180&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
                int stock=shelf.state.stock;g.Act(shelf,"Take");
                Need(shelf.state.stock==stock-1&&g.ReadingRecoveredBooks>0&&g.ReadingCornerReady,"actual finite library book recovered");
                At(g,note.X,note.Z-.65f);maya.x=g.X+.35f;maya.z=g.Z;maya.level=0;g.Progress();
                int books=g.bag.Count(Item.Journal);
                Need(g.GiveReadingCornerBook()=="Book shared with Maya"&&g.bag.Count(Item.Journal)==books-1,"actual book gifted to rescued Maya");
            }
            while(g.bag.Take(Item.Journal)){} // isolate actual access to the shared book
            At(g,note.X,note.Z-.65f);maya.x=g.X+.35f;maya.z=g.Z;maya.level=0;g.Progress();
            Need(g.MoodBookInReach&&!g.MorganReadingDiscovered,"shared book alone does not complete story");
            g.playerBoredom=70;g.moodReadDay=0;float before=g.MealNow;
            Need(g.ReadForComfort()=="Reading eased your boredom"&&g.MealNow==before+15&&g.bag.Count(Item.Journal)==0&&g.readingCornerStatus==Expedition.ReadingGifted,"actual 15-minute shared reading retains Maya's book");
            Need(g.MorganReadingActive&&g.TrackMorganReading()&&ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.MorganReading&&row.Tracked),"actual fourth story from genuine quiet shared reading");
        }
    }
}
