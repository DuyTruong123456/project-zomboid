using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int ColdChainTracking=37;
        const int ColdChainWatch=1,ColdChainUsed=2,ColdChainPower=3,ColdChainSpoiled=4,ColdChainUnverified=5;
        public int coldChainResult;
        public float coldChainCut,coldChainDeadline;
        public bool coldChainSeen,coldChainFiled,coldChainTook;
        Fitting ColdChainFridge=>shelter?.Find(Fixture.Fridge);
        bool ColdChainLocal
        {
            get
            {
                var f=ColdChainFridge;
                return f!=null&&health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat&&
                    Home&&shelter.Contains(X,Z)&&Range(f.X,f.Z)<=2.8f&&!CourierThreat(f.X,f.Z,3);
            }
        }
        public bool ColdChainDiscovered=>coldChainSeen&&coldChainResult>0;
        public bool ColdChainActive=>ColdChainDiscovered&&!coldChainFiled;
        public bool ColdChainUrgent=>ColdChainActive&&coldChainResult==ColdChainWatch;
        public bool ColdChainCanFile=>ColdChainActive&&coldChainResult>ColdChainWatch&&ColdChainLocal;
        public int ColdChainRow=>GardenDroughtRow+(GardenDroughtDiscovered?1:0);
        public string ColdChainMinutes=>ColdChainUrgent?Math.Max(0,(int)Math.Ceiling(coldChainDeadline-MealNow)).ToString():"";
        public string ColdChainLabel=>coldChainFiled?coldChainResult switch
        {
            ColdChainUsed=>"Meal used before spoilage",ColdChainPower=>"Meal kept cold after power returned",
            ColdChainSpoiled=>"Spoiled meal recorded",_=>"Meal outcome not verified"
        }:coldChainResult>ColdChainWatch?"RETURN":"Active";
        public string ColdChainObjective=>coldChainFiled?ColdChainLabel:coldChainResult>ColdChainWatch?
            "File the cold-chain record at the refrigerator":coldChainTook?
            "Eat the recovered meal while it is fresh":"Check the fresh meal in the unpowered refrigerator";
        public string ColdChainInstruction=>coldChainResult switch
        {
            ColdChainUsed=>"You used the original chilled meal while it was still fresh. No food was added or made fresh by the report.",
            ColdChainPower=>"The original meal was still fresh in the closed refrigerator when it began cooling again. This records that moment, not a promise it will stay fresh.",
            ColdChainSpoiled=>"The original meal spoiled inside the refrigerator before it could be used or cooling resumed. It remains spoiled.",
            ColdChainUnverified=>"The original meal left the refrigerator, but its fresh use was not confirmed. The record makes no claim that it was eaten or lost.",
            ColdChainWatch when coldChainTook=>"Use the recovered meal from your pack before it goes stale, or put it back and let the closed fridge restart when power returns.",
            _=>"A real outage interrupted a fresh serving's cooling. Open the starter refrigerator, take the oldest fresh meal and use it, or leave the door closed if its time left exceeds the remaining outage."
        };

        static bool ColdChainContains(Pack p,float deadline)
        {
            for(int i=0;i<12;i++)
                if(p.ids[i]==(int)Item.Ration)
                    for(int j=0;j<p.counts[i];j++)
                        if(p.mealDeadlines[i*4+j]==deadline)return true;
            return false;
        }
        void StartColdChainAtCut(double cutoff)
        {
            if(coldChainResult!=0)return;
            // Called only after real powered cooling reached its feeder edge.
            // A short margin after the planned return allows a genuine closed
            // fridge recovery, without flagging healthy long-lived stock.
            float candidate=float.PositiveInfinity;
            double window=ResidentialMains.NextChange(cutoff)+45;
            for(int i=0;i<12;i++)
                if(coldStorage.ids[i]==(int)Item.Ration)
                    for(int j=0;j<coldStorage.counts[i];j++)
                    {
                        float f=coldStorage.mealDeadlines[i*4+j];
                        if(f>cutoff&&f<=window&&f<candidate)candidate=f;
                    }
            if(float.IsPositiveInfinity(candidate))return;
            coldChainResult=ColdChainWatch;coldChainCut=(float)cutoff;coldChainDeadline=candidate;
        }
        void ResolveColdChain(double now,bool cooling)
        {
            if(coldChainResult!=ColdChainWatch||now<=coldChainCut||!cooling&&now<coldChainDeadline)return;
            bool stored=ColdChainContains(coldStorage,coldChainDeadline);
            if(now>=coldChainDeadline)coldChainResult=stored?ColdChainSpoiled:ColdChainUnverified;
            else if(cooling&&stored)coldChainResult=ColdChainPower;
            if(coldChainResult!=ColdChainWatch&&coldChainSeen)LogEntry(ColdChainObjective);
        }
        void CheckColdChain()
        {
            if(coldChainResult==0||coldChainSeen||!ColdChainLocal)return;
            coldChainSeen=true;string notice="A power cut interrupted a stored meal";
            LogEntry(notice);if(noticeTime<=.1f)Tell(notice);
        }
        static int ColdChainCount(Pack pack,float deadline)
        {
            int count=0;
            for(int i=0;i<12;i++)if(pack.ids[i]==(int)Item.Ration)
                for(int j=0;j<pack.counts[i];j++)if(pack.mealDeadlines[i*4+j]==deadline)count++;
            return count;
        }
        int ColdChainCarriedBeforeMove()=>coldChainResult==ColdChainWatch&&coldChainTook?ColdChainCount(bag,coldChainDeadline):0;
        void ColdChainAfterInventoryMove(int before)
        {
            if(coldChainResult!=ColdChainWatch||!coldChainTook)return;
            int after=ColdChainCount(bag,coldChainDeadline);
            // A dropped, transferred, or newly ambiguous matching serving is
            // no longer an authenticated direct physical fridge receipt.
            if(before>after||after!=1)coldChainTook=false;
        }
        void ObserveColdChainTransfer(bool take,float deadline)
        {
            if(coldChainResult!=ColdChainWatch||deadline!=coldChainDeadline||deadline<=MealNow||!ColdChainLocal)return;
            if(take)CheckColdChain();
            // If the candidate is put back, clear the pack receipt. A
            // same-deadline serving already carried is not proof of rescue.
            coldChainTook=take&&ColdChainCount(bag,coldChainDeadline)==1;
        }
        void RecordColdChainMealUse(float deadline)
        {
            if(coldChainResult!=ColdChainWatch||!coldChainTook||deadline!=coldChainDeadline||
                deadline<=MealNow||MealNow<coldChainCut)return;
            // Record only the unique carried serving just consumed. A second
            // indistinguishable serving in the bag cannot certify use.
            if(ColdChainCount(bag,coldChainDeadline)!=0){coldChainTook=false;return;}
            coldChainResult=ColdChainUsed;LogEntry("Meal used before spoilage");
        }
        public bool TrackColdChain()
        {
            if(!ColdChainActive)return false;
            tracking=ColdChainTracking;pin=-1;ClearGuide();return true;
        }
        public bool ColdChainDestination(out float x,out float z)
        {
            x=z=0;if(!ColdChainActive||ColdChainFridge==null)return false;
            if(level!=0)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            x=ColdChainFridge.X;z=ColdChainFridge.Z;return true;
        }
        public string FileColdChain()
        {
            if(coldChainFiled)return "Cold-chain record already filed";
            if(!ColdChainCanFile)return "Verify what happened and return to the safe refrigerator";
            coldChainFiled=true;if(tracking==ColdChainTracking)tracking=0;
            LogEntry(ColdChainLabel);return ColdChainLabel;
        }
        public void RestoreColdChain()
        {
            bool valid=coldChainResult is >=ColdChainWatch and <=ColdChainUnverified&&
                coldChainCut>=ResidentialMains.FirstOutageDay*1440&&coldChainCut<=MealNow&&
                ResidentialMains.Available(coldChainCut-1)&&!ResidentialMains.Available(coldChainCut)&&
                coldChainDeadline>coldChainCut&&coldChainDeadline<=ResidentialMains.NextChange(coldChainCut)+45;
            if(!valid)
            {coldChainResult=0;coldChainCut=coldChainDeadline=0;coldChainSeen=coldChainFiled=coldChainTook=false;}
            else
            {
                if(coldChainResult==ColdChainUsed&&(!coldChainTook||!coldChainSeen))coldChainResult=ColdChainUnverified;
                if(!coldChainSeen||coldChainResult==ColdChainWatch)coldChainFiled=false;
                if(coldChainResult==ColdChainWatch&&coldChainTook&&ColdChainCount(bag,coldChainDeadline)!=1)coldChainTook=false;
            }
            if(!ColdChainActive&&tracking==ColdChainTracking)tracking=0;
        }
    }
}
