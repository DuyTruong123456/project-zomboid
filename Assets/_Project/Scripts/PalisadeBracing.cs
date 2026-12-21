using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int BraceWood=2,BraceScrap=1,BraceMinutes=20,BraceIntegrity=40;
        public const string BraceAction="Brace palisade";
        public string CheckBrace(Installation s)
        {
            if(s==null||s.kind!=Facility.Fence||!Current.claimed||!Current.sites.Contains(s))return "Choose a completed palisade";
            if(s.braced)return "Already cross-braced";
            if(!s.Ready||s.hp<s.MaxHealth)return "Repair the palisade fully first";
            if(!AtCamp||Combat||driver!=0||boarding!=0||WalkingStairs||HandsBusy||PhysicalRaidActive(Current)||
                enemies.Exists(e=>e.hp>0&&e.level==0&&!e.zooHealthy&&Range(e.x,e.z)<5))
                return "Return to a safe camp";
            var b=s.Bounds;
            if(Range(s.X,s.Z)>2.6f||b.Overlaps(X,Z))return "Stand beside the actual palisade";
            // The existing fully reserved construction footprint must not be
            // treated as a new opening. Check a point just outside its nearest
            // face, rejecting work through other structures or solid walls.
            float a=Math.Clamp(X,b.x-b.w*.5f-.12f,b.x+b.w*.5f+.12f);
            float z=Math.Clamp(Z,b.z-b.d*.5f-.12f,b.z+b.d*.5f+.12f);
            if(!Clear(X,Z,a,z,movement:true))return "Clear the approach to the palisade";
            if(Stock(Item.Wood)<BraceWood||Stock(Item.Parts)<BraceScrap)return "Need 2 planks and 1 scrap";
            return "";
        }
        public const string ReclaimAction="Reclaim structure";
        public const int ReclaimMinutes=10;
        public int ReclaimPlanks(Installation s)=>s!=null&&s.hp>=s.MaxHealth*.5f?1:0;
        public string CheckReclaim(Installation s)
        {
            // First allow only the two low-risk, individually replaceable
            // garden/palisade types. Never remove storage, water, mission
            // buildings or a real growing crop through this action.
            if(s==null||!Current.claimed||!Current.sites.Contains(s)||s.kind is not (Facility.Garden or Facility.Fence)||s.work>0)
                return "Choose a built raised bed or palisade";
            if(s.kind==Facility.Garden&&s.crop>=0)return "Harvest or clear the crop first";
            if(s.raidRecoveryPending)return "Finish the raid recovery first";
            if(!AtCamp||Combat||driver!=0||boarding!=0||WalkingStairs||HandsBusy||PhysicalRaidActive(Current)||
                enemies.Exists(e=>e.hp>0&&e.level==0&&!e.zooHealthy&&Range(e.x,e.z)<5))return "Return to a safe camp";
            if(camp.people.Exists(p=>p.joined&&p.hp>0&&p.homeId==Current.id&&(p.bay==s.bay||p.target==s)))
                return "Reassign the structure's workers first";
            var b=s.Bounds;
            if(Range(s.X,s.Z)>2.6f||b.Overlaps(X,Z))return "Stand beside the actual structure";
            if(camp.people.Exists(p=>p.hp>0&&p.level==0&&b.Overlaps(p.x,p.z))||drops.Exists(p=>b.Overlaps(p.X,p.Z)))
                return "Clear this area first";
            float a=Math.Clamp(X,b.x-b.w*.5f-.12f,b.x+b.w*.5f+.12f);
            float z=Math.Clamp(Z,b.z-b.d*.5f-.12f,b.z+b.d*.5f+.12f);
            if(!Clear(X,Z,a,z,movement:true))return "Clear the approach to the structure";
            if(ReclaimPlanks(s)>0)
            {
                if(Stores.Load+Pack.Weight[(int)Item.Wood]>Stores.limit)return "Free locker space";
                bool room=false;
                for(int i=0;i<Stores.counts.Length;i++)
                    if(Stores.counts[i]==0||Stores.ids[i]==(int)Item.Wood&&Stores.counts[i]<Pack.Stack(Item.Wood)){room=true;break;}
                if(!room)return "Free locker space";
            }
            return "";
        }
        public string ReclaimStructure(Installation s)
        {
            string problem=CheckReclaim(s);if(problem!="")return problem;
            int planks=ReclaimPlanks(s);
            if(planks>0&&!Stores.Add(Item.Wood,planks))return "Free locker space";
            Current.sites.Remove(s);Refresh(true);
            Noise(s.X,s.Z,11,"knock");Advance(ReclaimMinutes);
            return planks>0?"Structure reclaimed • 1 plank":"Wreck cleared • no reusable wood";
        }
        public string BracePalisade(Installation s)
        {
            string reason=CheckBrace(s);if(reason!="")return reason;
            Pay(Item.Wood,BraceWood);Pay(Item.Parts,BraceScrap);
            s.braced=true;s.hp+=BraceIntegrity;
            Noise(s.X,s.Z,12,"knock");Advance(BraceMinutes);
            // No separate XP or mission reward: this is a real optional
            // structural investment, not completion of the raid-repair appeal.
            return "Cross-bracing installed";
        }
    }
}
