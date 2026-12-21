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
