using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int MorganRefugeTracking=24,MorganRefugeOpen=1,MorganRefugePrepared=2,MorganRefugeOccupied=3;
        public int morganRefugeStatus,morganRefugeBay=-1,morganRefugeRank,morganRefugeResident=-1;
        public float morganRefugeStartedAt,morganRefugePaidAt,morganRefugeFiledAt;
        bool MorganRefugeEligible=>Origin==SurvivorOrigin.Morgan&&PersonalStoryCompleted;
        public bool MorganRefugeDiscovered=>MorganRefugeEligible&&morganRefugeStatus>0;
        public bool MorganRefugeActive=>MorganRefugeDiscovered&&morganRefugeStatus==MorganRefugeOpen;
        Parcel MorganSchool=>ByKey(Parcel.School);
        public Settlement MorganRefugeBase=>Base(Parcel.School);
        Fitting MorganPrincipal=>MorganSchool?.items.Find(o=>o.kind==Fixture.Note&&o.label==Parcel.ClassFile);
        public Installation MorganRefugeBunk=>morganRefugeBay>=0?MorganRefugeBase?.At(morganRefugeBay):null;
        bool MorganOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&!LocalCampDanger(3);
        bool MorganNearPrincipal=>MorganOnFoot&&MorganPrincipal!=null&&MorganSchool.Contains(X,Z)&&
            Range(MorganPrincipal.X,MorganPrincipal.Z)<=2&&MorganSchool.Sight(X,Z,MorganPrincipal.X,MorganPrincipal.Z);
        bool MorganSchoolSafe
        {
            get
            {
                var b=MorganRefugeBase;var door=MorganSchool?.Find(Fixture.Door);
                return b?.claimed==true&&door!=null&&!door.state.open&&!door.state.broken&&!door.state.removed&&
                    !b.physicalRaid&&b.warning<=0&&!enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&
                        (e.level==0||e.level==MorganSchool.above?.Level)&&MorganSchool.Contains(e.x,e.z));
            }
        }
        public bool MorganRefugeReady=>MorganRefugeActive&&morganRefugePaidAt>0&&MorganRefugeBase?.claimed==true&&
            MorganRefugeBunk?.kind==Facility.Bunk&&MorganRefugeBunk.Ready&&MorganRefugeBunk.rank>=morganRefugeRank&&MorganRefugeBase.Capacity>=3;
        public Resident MorganRefugeOccupant=>MorganRefugeReady?camp.people.Find(p=>p.joined&&p.hp>0&&p.homeId==Parcel.School&&
            !p.team&&!p.escort&&!p.courier.Active&&!p.ride.Active&&!p.stair.Active&&p.level==0&&p.Gap(MorganRefugeBase.X,MorganRefugeBase.Z)<=13):null;
        public bool MorganCanFilePrepared=>MorganRefugeReady&&MorganSchoolSafe&&MorganNearPrincipal;
        public bool MorganCanFileOccupied=>MorganCanFilePrepared&&MorganRefugeOccupant!=null;
        public string MorganRefugeLabel=>morganRefugeStatus switch {
            MorganRefugeOpen=>MorganRefugeReady?"RETURN":"Active",MorganRefugePrepared=>"Refuge prepared report filed",MorganRefugeOccupied=>"Refuge occupied report filed",_=>"Unheard"};
        public string MorganRefugeObjective=>!MorganRefugeActive?MorganRefugeLabel:
            !camp.claimed?"Claim the starting shelter":
            MorganRefugeBase?.claimed!=true?"Claim Willow Academy as a settlement":
            MorganRefugeBunk==null?"Build or restore a paid bunk at Willow":
            MorganRefugeBunk.work>0?"Finish the paid Willow bunk":
            !MorganRefugeBunk.Ready?"Repair the paid Willow bunk":
            !MorganSchoolSafe?"Secure both floors of Willow refuge":"File the refuge report at the principal's file";
        public string MorganRefugeInstruction=>morganRefugeStatus switch {
            MorganRefugeOpen=>MorganRefugeReady?
                "The actual bunk is ready. Secure the entrance and both floors, then return to the principal's file. Record the prepared capacity, or physically settle a living resident here and record the occupied refuge.":
                "Morgan opened the old roll call again. Claim Willow after Greywood. Use the Build screen to construct a new bunk, upgrade an existing bunk, or repair a destroyed one with real materials after this chapter opens.",
            MorganRefugePrepared=>"Morgan recorded the real prepared refuge at Willow. The beds are available at the time of filing; this does not promise future safety.",
            MorganRefugeOccupied=>"Morgan recorded a real resident living at Willow. The record is historical; it does not guarantee later health or residence.",
            _=>"After filing Morgan's original report, inspect the principal's key file again to begin a second chapter."
        };
        void ObserveMorganRefugeStart(Fitting o)
        {
            if(!MorganRefugeEligible||morganRefugeStatus!=0||o!=MorganPrincipal||!MorganNearPrincipal)return;
            morganRefugeStatus=MorganRefugeOpen;morganRefugeStartedAt=MealNow;
            LogEntry("Morgan reopened the Willow roll call for a refuge");
        }
        // Called only after actual paid build/upgrade/restore actions. Existing
        // free/pre-chapter facilities never acquire a receipt.
        void ObserveMorganRefugeBunk(Settlement b,Installation s)
        {
            if(!MorganRefugeActive||b?.id!=Parcel.School||!b.claimed||s?.kind!=Facility.Bunk||!b.sites.Contains(s)||
                MorganRefugeBunk!=null)return;
            morganRefugeBay=s.bay;morganRefugeRank=s.rank;morganRefugePaidAt=MealNow;
            LogEntry("Morgan committed real materials to a Willow bunk");
        }
        void ObserveMorganRefugeCancelled(Settlement b,Installation s)
        {
            if(!MorganRefugeActive||b?.id!=Parcel.School||s?.bay!=morganRefugeBay)return;
            morganRefugeBay=-1;morganRefugeRank=0;morganRefugePaidAt=0;
        }
        public string FileMorganRefuge(bool occupied)
        {
            if(morganRefugeStatus is MorganRefugePrepared or MorganRefugeOccupied)return "Willow refuge report already filed";
            if(!(occupied?MorganCanFileOccupied:MorganCanFilePrepared))return "Return to the secure principal's file with a completed paid bunk";
            morganRefugeResident=occupied?MorganRefugeOccupant.id:-1;
            morganRefugeStatus=occupied?MorganRefugeOccupied:MorganRefugePrepared;
            morganRefugeFiledAt=MealNow;if(tracking==MorganRefugeTracking)tracking=0;
            LogEntry(occupied?"Morgan filed a real occupied Willow refuge report":"Morgan filed a prepared Willow refuge report");
            return MorganRefugeLabel;
        }
        public bool TrackMorganRefuge()
        {
            if(!MorganRefugeActive)return false;tracking=MorganRefugeTracking;pin=-1;ClearGuide();return true;
        }
        public bool MorganRefugeDestination(out float x,out float z)
        {
            x=z=0;if(!MorganRefugeActive)return false;
            if(level!=0)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            if(!camp.claimed)return true;
            if(MorganRefugeBase?.claimed!=true||MorganRefugeBunk==null)
            {var entrance=MorganSchool?.Find(Fixture.Door);if(entrance==null)return false;x=entrance.X;z=entrance.Z;return true;}
            if(!MorganRefugeReady){x=MorganRefugeBunk.X;z=MorganRefugeBunk.Z;return true;}
            var target=MorganSchoolSafe?MorganPrincipal:MorganSchool?.Find(Fixture.Door);
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public void RestoreMorganRefuge()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool receipt=Stamp(morganRefugePaidAt)&&morganRefugePaidAt>=morganRefugeStartedAt&&
                morganRefugeBay>=0&&morganRefugeBay<18&&morganRefugeRank>=1&&morganRefugeRank<=3&&
                MorganRefugeBase?.claimed==true&&MorganRefugeBunk?.kind==Facility.Bunk&&MorganRefugeBunk.rank>=morganRefugeRank;
            bool filed=receipt&&Stamp(morganRefugeFiledAt)&&morganRefugeFiledAt>=morganRefugePaidAt;
            if(!MorganRefugeEligible||morganRefugeStatus<0||morganRefugeStatus>MorganRefugeOccupied||
                morganRefugeStatus!=0&&!Stamp(morganRefugeStartedAt)||
                morganRefugeStatus>=MorganRefugePrepared&&!filed||
                morganRefugeStatus==MorganRefugeOccupied&&(uint)morganRefugeResident>=(uint)camp.people.Count)morganRefugeStatus=0;
            if(morganRefugeStatus==0){morganRefugeStartedAt=0;receipt=filed=false;}
            if(!receipt){morganRefugeBay=-1;morganRefugeRank=0;morganRefugePaidAt=0;}
            if(!filed||morganRefugeStatus<MorganRefugePrepared)morganRefugeFiledAt=0;
            if(morganRefugeStatus!=MorganRefugeOccupied)morganRefugeResident=-1;
            if(!MorganRefugeActive&&tracking==MorganRefugeTracking)tracking=0;
        }
    }
}
