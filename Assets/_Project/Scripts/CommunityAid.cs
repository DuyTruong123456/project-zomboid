using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        // One county-wide community request at a time. Goods are consumed by
        // existing residents, never granted as a mission payout or duplicated.
        public const int CommunityAidTracking=7,CommunityShortageWindow=120,
            CommunityAidWindow=18*60,CommunityBaseCooldown=48*60,CommunityQuietWindow=4*60;
        public const int AidOpen=1,AidFulfilled=2,AidExpired=3,AidIndependent=4,AidCancelled=5;
        public int communityStatus,communityTarget=-1,communityItem,communityRequested,communityServed,communityDeadline,communityQuietUntil;
        public bool communityPledged,communityAidEverFulfilled;
        int CommunityNow=>(int)(day*1440f+minutes);
        public bool CommunityAidActive=>communityStatus==AidOpen;
        public Settlement CommunityAidBase=>communityTarget>0?Base(communityTarget):null;
        public Item CommunityAidItem=>communityItem==(int)Item.Water?Item.Water:Item.Food;
        public int CommunityAidRemaining=>Math.Max(0,communityRequested-communityServed);
        public int CommunityAidHours=>CommunityAidActive?Math.Max(0,(int)Math.Ceiling((communityDeadline-CommunityNow)/60.0)):0;
        public string CommunityTrustLabel(Settlement b)=>b?.communityTrust switch
        {
            1=>"Grateful",2=>"Reliable partners",3=>"Trusted allies",_=>"Unproven"
        };
        public string CommunityAidLabel=>communityStatus switch
        {
            AidOpen=>communityPledged?"Relief pledged":"Awaiting relief",
            AidFulfilled=>"Community helped",AidExpired=>"Appeal expired",AidIndependent=>"Locals recovered",AidCancelled=>"Appeal cancelled",_=>"Unheard"
        };
        public string CommunityAidObjective=>CommunityAidItem==Item.Water?"Deliver clean water relief":"Deliver food relief";
        public string CommunityAidInstruction=>communityStatus switch
        {
            AidOpen=>CommunityAidItem==Item.Water?
                "Bring clean water to the marked outpost gate, or dispatch a supply courier. Each serving is actually used by a thirsty resident.":
                "Bring food to the marked outpost gate, or dispatch a supply courier. Each serving is actually used by a hungry resident.",
            AidFulfilled=>"The residents received genuine relief. Their relationship with the network improved.",
            AidExpired=>"The deadline passed. A pledged, still-unmet request can strain trust.",
            AidIndependent=>"The residents recovered through their own supplies. No aid reward was issued.",
            AidCancelled=>"No staffed recipient remains. The request was cancelled.",
            _=>"A staffed outpost with a severe, sustained shortage can send a request. Repair the radio to hear distant appeals."
        };
        bool CommunityResident(Settlement b,Resident p)=>b!=null&&b!=camp&&b.claimed&&p.joined&&p.hp>0&&p.homeId==b.id&&
            !p.team&&!p.escort&&!p.ride.Active&&!p.courier.Active&&p.level==0&&p.Gap(b.X,b.Z)<17;
        static float CommunityNeed(Resident p,Item item)=>item==Item.Water?p.thirst:p.hunger;
        bool CommunityEmpty(Settlement b,Item item)
        {
            var stock=CourierStore(b);
            return item==Item.Water?b.water<=0&&stock.Count(Item.Water)==0:
                stock.Count(Item.Food)+stock.Count(Item.Ration)+stock.FreshAppleCount(MealNow)==0;
        }
        int CommunityNeeds(Settlement b,Item item,out float severity)
        {
            int count=0;severity=0;
            foreach(var p in camp.people)
            {
                if(!CommunityResident(b,p))continue;
                float need=CommunityNeed(p,item);
                if(need<70)continue;
                count++;severity+=need;
            }
            return count;
        }
        bool CommunityStaffed(Settlement b)=>b!=null&&camp.people.Exists(p=>CommunityResident(b,p));
        bool CommunityVisible(Settlement b)=>transmitted||level==0&&driver==0&&boarding==0&&Range(b.X,b.Z)<=13;

        // Called after ordinary five-minute production and resident consumption.
        // A low stock count alone cannot trigger or fulfill this appeal.
        void CommunityShortageTick(Settlement b,int elapsed)
        {
            if(b==camp)return;
            if(!b.claimed||!CommunityStaffed(b)){b.communityFoodShort=b.communityWaterShort=0;return;}
            b.communityFoodShort=CommunityEmpty(b,Item.Food)&&CommunityNeeds(b,Item.Food,out _)>0?
                Math.Min(CommunityShortageWindow,b.communityFoodShort+elapsed):0;
            b.communityWaterShort=CommunityEmpty(b,Item.Water)&&CommunityNeeds(b,Item.Water,out _)>0?
                Math.Min(CommunityShortageWindow,b.communityWaterShort+elapsed):0;
        }
        void FinishCommunityAid(int terminal,bool notify=true)
        {
            if(!CommunityAidActive)return;
            var b=CommunityAidBase;
            communityStatus=terminal;communityQuietUntil=CommunityNow+CommunityQuietWindow;
            if(tracking==CommunityAidTracking)tracking=0;
            if(b!=null)
            {
                b.communityCooldownUntil=CommunityNow+CommunityBaseCooldown;
                b.communityFoodShort=b.communityWaterShort=0;
                if(terminal==AidFulfilled&&communityServed>0)
                {
                    b.communityTrust=Math.Min(3,b.communityTrust+1);
                    b.communityLastAidDay=day;communityAidEverFulfilled=true;
                    if(notify)Milestone("Community relief delivered • "+b.Name);
                }
                else if(terminal==AidExpired)
                {
                    if(communityPledged&&CommunityEmpty(b,CommunityAidItem)&&CommunityNeeds(b,CommunityAidItem,out _)>0)
                    {
                        b.communityTrust=Math.Max(0,b.communityTrust-1);
                        foreach(var p in camp.people)if(CommunityResident(b,p)&&CommunityNeed(p,CommunityAidItem)>=70)
                            p.morale=Math.Max(0,p.morale-4);
                        if(notify)Milestone("Relief pledge missed • "+b.Name);
                    }
                    else if(notify)LogEntry("Community appeal expired • "+b.Name);
                }
                else if(terminal==AidIndependent&&notify)LogEntry("Locals recovered independently • "+b.Name);
            }
            if(terminal==AidCancelled&&notify)LogEntry("Community appeal cancelled");
        }
        void CommunityRequestCheck(bool allowNew=true,bool notify=true)
        {
            if(CommunityAidActive)
            {
                var b=CommunityAidBase;
                if(!CommunityStaffed(b)){FinishCommunityAid(AidCancelled,notify);return;}
                if(communityServed>=communityRequested){FinishCommunityAid(AidFulfilled,notify);return;}
                if(CommunityNeeds(b,CommunityAidItem,out _)==0)
                {
                    FinishCommunityAid(communityServed>0?AidFulfilled:AidIndependent,notify);return;
                }
                if(CommunityNow>=communityDeadline){FinishCommunityAid(AidExpired,notify);return;}
                return;
            }
            if(!allowNew||health<=0||!camp.claimed||outposts.Count==0||CommunityNow<communityQuietUntil)return;
            Settlement best=null;Item selected=Item.Food;float score=-1;int wanted=0;
            foreach(var b in outposts)
            {
                if(!b.claimed||!CommunityVisible(b)||CommunityNow<b.communityCooldownUntil)continue;
                for(int i=0;i<2;i++)
                {
                    Item item=i==0?Item.Food:Item.Water;
                    if((item==Item.Water?b.communityWaterShort:b.communityFoodShort)<CommunityShortageWindow||!CommunityEmpty(b,item))continue;
                    int count=CommunityNeeds(b,item,out float severity);if(count<=0)continue;
                    float rank=severity+(item==Item.Water?3:0);
                    if(rank<=score)continue;
                    best=b;score=rank;selected=item;wanted=Math.Min(2,count);
                }
            }
            if(best==null)return;
            communityTarget=best.id;communityItem=(int)selected;communityRequested=wanted;communityServed=0;
            communityDeadline=CommunityNow+CommunityAidWindow;communityPledged=false;communityStatus=AidOpen;
            if(notify)
            {
                Milestone("Community aid request • "+best.Name);
                LogEntry(selected==Item.Water?"A staffed outpost has run out of clean water.":"A staffed outpost has run out of food.");
            }
        }
        public bool TrackCommunityAid()
        {
            if(!CommunityAidActive||CommunityAidBase==null)return false;
            tracking=CommunityAidTracking;pin=-1;ClearGuide();return true;
        }
        public bool CommunityAidDestination(out float x,out float z)
        {
            x=z=0;var b=CommunityAidBase;
            if(!CommunityAidActive||b==null)return false;
            if(level!=0)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            x=b.GateX;z=b.GateZ;return true;
        }
        public bool PledgeCommunityAid()
        {
            CommunityRequestCheck(false);
            if(!CommunityAidActive||communityPledged)return false;
            communityPledged=true;LogEntry("Relief promised • "+CommunityAidBase.Name);return true;
        }
        // Need is evaluated per serving, and the finite source is debited first.
        // The same hunger/thirst reductions used by the normal settlement clock
        // apply to each real, present survivor.
        int ServeCommunityAid(Settlement b,Item item,Pack source,int limit)
        {
            if(!CommunityAidActive||b!=CommunityAidBase||item!=CommunityAidItem||limit<=0)return 0;
            int served=0;
            while(served<limit&&communityServed<communityRequested&&source.Count(item)>0)
            {
                Resident recipient=null;float greatest=69.999f;
                foreach(var p in camp.people)
                {
                    if(!CommunityResident(b,p)||CommunityNeed(p,item)<=greatest)continue;
                    recipient=p;greatest=CommunityNeed(p,item);
                }
                if(recipient==null||!source.Take(item))break;
                if(item==Item.Water)recipient.thirst=Math.Max(0,recipient.thirst-48);
                else recipient.hunger=Math.Max(0,recipient.hunger-40);
                recipient.morale=Math.Min(100,recipient.morale+4);
                communityServed++;served++;
            }
            if(served>0)
            {
                LogEntry("Relief servings delivered • "+b.Name);
                CommunityRequestCheck(false);
            }
            return served;
        }
        public string DeliverCommunityAid()
        {
            CommunityRequestCheck(false);
            if(!CommunityAidActive)return "No active community appeal";
            var b=CommunityAidBase;
            if(level!=0||driver!=0||boarding!=0||WalkingStairs||climb>0||Range(b.GateX,b.GateZ)>2.6f||
                !Clear(X,Z,b.GateX,b.GateZ))return "Bring supplies to the marked gate";
            if(Combat||CourierThreat(b.GateX,b.GateZ,3))return "Clear threats before handing over relief";
            if(bag.Count(CommunityAidItem)==0)return CommunityAidItem==Item.Water?"Need clean bottled water in pack":"Need food in pack";
            int served=ServeCommunityAid(b,CommunityAidItem,bag,CommunityAidRemaining);
            return served>0?(CommunityAidActive?"Relief partly delivered":"Relief delivered"):"No eligible resident currently needs relief";
        }
        // Called only after an outward courier has really arrived and the
        // destination locker has successfully accepted their original load.
        void CourierCommunityAidDelivered(Settlement b,Item item,int amount)
        {
            CommunityRequestCheck(false);
            if(!CommunityAidActive||b!=CommunityAidBase||item!=CommunityAidItem)return;
            ServeCommunityAid(b,item,CourierStore(b),amount);
        }
        void RestoreCommunityAid()
        {
            foreach(var b in outposts)
            {
                b.communityTrust=Math.Max(0,Math.Min(3,b.communityTrust));
                b.communityFoodShort=Math.Max(0,Math.Min(CommunityShortageWindow,b.communityFoodShort));
                b.communityWaterShort=Math.Max(0,Math.Min(CommunityShortageWindow,b.communityWaterShort));
                if(b.communityCooldownUntil<0||b.communityCooldownUntil>CommunityNow+CommunityBaseCooldown+1)b.communityCooldownUntil=0;
                if(b.communityLastAidDay<0||b.communityLastAidDay>day)b.communityLastAidDay=0;
            }
            if(communityQuietUntil<0||communityQuietUntil>CommunityNow+CommunityQuietWindow+1)communityQuietUntil=0;
            bool valid=communityStatus>=0&&communityStatus<=AidCancelled&&
                (communityItem==(int)Item.Food||communityItem==(int)Item.Water)&&
                communityRequested>=1&&communityRequested<=2&&communityServed>=0&&communityServed<=communityRequested;
            if(valid&&communityStatus==AidFulfilled&&communityServed>0)communityAidEverFulfilled=true;
            if(!valid)
            {
                communityStatus=0;communityTarget=-1;communityRequested=communityServed=communityDeadline=0;communityPledged=false;
            }
            if(CommunityAidActive)
            {
                if(communityDeadline<=0||communityDeadline>CommunityNow+CommunityAidWindow+1)FinishCommunityAid(AidCancelled,false);
                else CommunityRequestCheck(false,false);
            }
            if(tracking==CommunityAidTracking&&!CommunityAidActive)tracking=0;
        }
    }
}
