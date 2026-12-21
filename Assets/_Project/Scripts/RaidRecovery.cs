using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int RaidRecoveryTracking=8;
        public int raidRecoveryBase=-1,raidRecoveryBay=-1,raidRecoveryCompleted;
        public Settlement RaidRecoveryBase=>raidRecoveryBase>=0?Base(raidRecoveryBase):null;
        public Installation RaidRecoveryFence=>RaidRecoveryBase?.At(raidRecoveryBay);
        public bool RaidRecoveryActive=>RaidRecoveryFence?.raidRecoveryPending==true;
        public string RaidRecoveryObjective=>"Restore the damaged palisade";
        public string RaidRecoveryInstruction=>RaidRecoveryActive?
            "Visit the marked settlement after the wave. Repair the damaged palisade from its camp construction panel, or assign a builder or mechanic and put scrap in the local locker.":
            raidRecoveryCompleted>0?"The community repaired its damaged defenses with real materials.":"A physical infected wave can severely damage an existing palisade. Hear the report by radio, or visit the settlement.";
        bool RaidRecoveryVisible(Settlement b)=>transmitted||level==0&&Range(b.X,b.Z)<=13;
        void DamageRaidFence(Installation s,int strength)
        {
            // This hook is used only by arrived living raiders, not weather/wear.
            s.hp=Math.Max(0,s.hp-strength);s.raidRecoveryPaid=false;
            if(s.hp<=s.MaxHealth*.6f)s.raidRecoveryPending=true;
        }
        void RaidRecoveryPaidRepair(Settlement b,Installation s)
        {
            // Called after existing scrap debit and actual repair. Partial repair
            // leaves the appeal open until structural health is fully restored.
            if(!s.raidRecoveryPending||s.kind!=Facility.Fence||s.hp<s.MaxHealth)return;
            s.raidRecoveryPaid=true;
        }
        void ClearRaidRecoveryTarget()
        {
            raidRecoveryBase=raidRecoveryBay=-1;
            if(tracking==RaidRecoveryTracking)tracking=0;
        }
        void CheckRaidRecovery(bool notify=true)
        {
            void Resolve(Settlement b)
            {
                if(!b.claimed||b.physicalRaid)return;
                foreach(var s in b.sites)
                {
                    if(!s.raidRecoveryPending||s.kind!=Facility.Fence||s.hp<s.MaxHealth)continue;
                    bool counted=s.raidRecoveryPaid;
                    s.raidRecoveryPending=s.raidRecoveryPaid=false;
                    if(b.id==raidRecoveryBase&&s.bay==raidRecoveryBay)ClearRaidRecoveryTarget();
                    if(!counted)continue;
                    // A real defensive repair benefits those actually living here.
                    // No item or skill reward, and no duplicate payout per damage.
                    raidRecoveryCompleted=Math.Min(999999,raidRecoveryCompleted+1);
                    foreach(var r in camp.people)
                        if(r.joined&&r.hp>0&&r.homeId==b.id&&!r.team&&!r.escort&&!r.courier.Active&&!r.ride.Active&&r.level==0&&r.Gap(b.X,b.Z)<17)
                            r.morale=Math.Min(100,r.morale+3);
                    if(notify)LogEntry("Palisade restored • "+b.Name);
                }
            }
            Resolve(camp);foreach(var b in outposts)Resolve(b);
            if(RaidRecoveryActive)return;
            ClearRaidRecoveryTarget();
            void Select(Settlement b)
            {
                if(RaidRecoveryActive||!b.claimed||b.physicalRaid||!RaidRecoveryVisible(b))return;
                foreach(var s in b.sites)
                    if(s.kind==Facility.Fence&&s.raidRecoveryPending&&s.hp<s.MaxHealth)
                    {
                        raidRecoveryBase=b.id;raidRecoveryBay=s.bay;
                        if(notify)Milestone("Raid recovery needed • "+b.Name);
                        return;
                    }
            }
            Select(camp);foreach(var b in outposts)Select(b);
        }
        public bool TrackRaidRecovery()
        {
            if(!RaidRecoveryActive)return false;
            tracking=RaidRecoveryTracking;pin=-1;ClearGuide();return true;
        }
        public bool RaidRecoveryDestination(out float x,out float z)
        {
            x=z=0;var s=RaidRecoveryFence;
            if(!RaidRecoveryActive||s==null)return false;
            if(level!=0)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            x=s.X;z=s.Z;return true;
        }
        void RestoreRaidRecovery()
        {
            raidRecoveryCompleted=Math.Max(0,Math.Min(999999,raidRecoveryCompleted));
            void Validate(Settlement b)
            {
                foreach(var s in b.sites)
                {
                    if(s.kind!=Facility.Fence||!b.claimed||s.work>0)s.raidRecoveryPending=false;
                    if(!s.raidRecoveryPending||s.hp<s.MaxHealth)s.raidRecoveryPaid=false;
                }
            }
            Validate(camp);foreach(var b in outposts)Validate(b);
            if(!RaidRecoveryActive)ClearRaidRecoveryTarget();
            // No rewards or new radio events are generated by loading.
        }
    }
}
