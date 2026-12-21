using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int IrisAuditTracking=18,IrisAuditOpen=1,IrisAuditReserved=2,IrisAuditRecovered=3,IrisAuditLost=4;
        public int irisAuditStatus,irisAuditCacheId,irisAuditStartStock,irisAuditTaken,irisAuditFiledRemaining=-1;
        public bool irisAuditObserved;
        public Resident AuditIris=>camp.people[6];
        Parcel AuditMall=>ByKey(Parcel.Mall);
        Parcel AuditMallUpper=>AuditMall?.above;
        Fitting AuditShutter=>AuditMall?.items.Find(o=>o.label=="Outfitters shutter");
        Fitting AuditConsole=>AuditMallUpper?.items.Find(o=>o.label==Parcel.Shutter);
        public Fitting IrisAuditCache=>AuditMallUpper?.items.Find(o=>o.id==irisAuditCacheId&&IrisAuditSource(o));
        bool IrisAuditSource(Fitting o)=>o!=null&&o.house==AuditMallUpper&&
            (o.label=="Service cage"&&o.loot==Item.Parts||o.label=="Receiving"&&o.loot==Item.Cloth);
        Fitting IrisAvailableCache()
        {
            var upper=AuditMallUpper;if(upper==null)return null;
            return upper.items.Find(o=>IrisAuditSource(o)&&o.loot==Item.Parts&&!o.state.removed&&o.state.stock>0)??
                upper.items.Find(o=>IrisAuditSource(o)&&o.loot==Item.Cloth&&!o.state.removed&&o.state.stock>0);
        }
        bool IrisAuditRescued=>shutterOverride&&AuditShutter?.state.locked==false&&AuditIris.joined&&AuditIris.aided;
        bool IrisAuditOnFoot=>health>0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat;
        bool IrisAuditMeet
        {
            get
            {
                var p=AuditIris;var b=Base(p.homeId);
                return IrisAuditOnFoot&&level==0&&p.hp>0&&p.level==0&&!p.team&&!p.escort&&!p.courier.Active&&!p.courier.HasCargo&&
                    !p.ride.Active&&!p.stair.Active&&b?.claimed==true&&!b.physicalRaid&&b.warning<=0&&p.Gap(b.X,b.Z)<18&&
                    Range(p.x,p.z)<=2.6f&&Clear(X,Z,p.x,p.z)&&!CourierThreat(p.x,p.z,3);
            }
        }
        bool IrisAuditNear(Fitting o)=>o!=null&&IrisAuditOnFoot&&level==o.house.Level&&o.house.Contains(X,Z)&&
            o.house.Room(X,Z)==o.house.Room(o.X,o.Z)&&Range(o.X,o.Z)<=2&&o.house.Sight(X,Z,o.X,o.Z)&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==level&&Range(e.x,e.z)<3.5f);
        public bool IrisAuditActive=>irisAuditStatus==IrisAuditOpen&&AuditIris.hp>0&&IrisAuditCache!=null;
        public int IrisAuditRemaining=>irisAuditStatus==IrisAuditReserved||irisAuditStatus==IrisAuditRecovered?
            irisAuditFiledRemaining:IrisAuditCache?.state.stock??0;
        public bool IrisAuditCanFile(bool reserve)
        {
            var source=IrisAuditCache;
            if(!IrisAuditActive||!irisAuditObserved||source==null||!AuditMallUpper.Power||!IrisAuditNear(AuditConsole))return false;
            // Sealing means using the existing Close action, never an artificial
            // lock or permanent stock reservation. Empty means actual depletion,
            // with recorded personal pickups separate from other inventory history.
            return reserve?!source.state.removed&&!source.state.open&&source.state.stock>0:source.state.stock==0;
        }
        public string IrisAuditLabel=>irisAuditStatus switch
        {IrisAuditOpen=>"Active",IrisAuditReserved=>"Reserve left in place",IrisAuditRecovered=>"Empty cache recorded",IrisAuditLost=>"Salvage audit lost",_=>"Unheard"};
        public string IrisAuditObjective=>!irisAuditObserved?"Search the selected mall cache":
            IrisAuditRemaining>0&&IrisAuditCache?.state.open==true?"Recover supplies or close the reserve":"File at the powered security console";
        public string IrisAuditInstruction=>irisAuditStatus switch
        {
            IrisAuditOpen when !irisAuditObserved=>"Iris remembers the mall stockroom. Search the marked original container in the upstairs gallery. If it was already searched, inspect it locally to record its actual remaining inventory.",
            IrisAuditOpen=>"Take the remaining supplies normally if you need them, or close the container with some stock left for future survivors. Return to the powered security console to file the real condition. No stock is added or permanently locked.",
            IrisAuditReserved=>"Iris's audit records the actual remaining stock in a closed container when you filed. It is still ordinary accessible world inventory, not a permanent promise that nobody will take it.",
            IrisAuditRecovered=>"Iris's audit records an actual empty cache. Any personal pickups came from the original finite container, and no replacement stock or bonus was granted.",
            IrisAuditLost=>"Iris was lost before the audit was filed.",
            _=>"After rescuing Iris from the original mall shutter, meet her safely at her settlement. An actual nonempty upstairs service or receiving cache must remain."
        };
        void CheckIrisAudit(bool reveal=true,bool notify=true)
        {
            if(irisAuditStatus==IrisAuditOpen&&AuditIris.hp<=0)
            {
                irisAuditStatus=IrisAuditLost;if(tracking==IrisAuditTracking)tracking=0;
                if(notify)LogEntry("Iris's mall audit lost");return;
            }
            if(!reveal||irisAuditStatus!=0||!IrisAuditRescued||!IrisAuditMeet)return;
            var o=IrisAvailableCache();if(o==null)return;
            irisAuditStatus=IrisAuditOpen;irisAuditCacheId=o.id;irisAuditStartStock=o.state.stock;
            irisAuditTaken=0;irisAuditObserved=false;irisAuditFiledRemaining=-1;
            LogEntry("Iris asks you to audit a remaining mall cache");
            if(noticeTime<=.1f)Tell("Iris asks you to audit a remaining mall cache");
        }
        void IrisAuditObserve(Fitting o)
        {
            if(!IrisAuditActive||o!=IrisAuditCache||!o.state.searched||!IrisAuditNear(o))return;
            if(!irisAuditObserved){irisAuditObserved=true;LogEntry("Mall cache inventory observed");}
        }
        bool InspectIrisAudit(Fitting o)
        {
            if(!IrisAuditActive||o!=IrisAuditCache)return false;
            IrisAuditObserve(o);
            Tell(irisAuditObserved?"Mall cache inventory observed":"Search this cache first");return true;
        }
        void IrisAuditTake(Fitting o)
        {
            if(!IrisAuditActive||o!=IrisAuditCache||!IrisAuditNear(o))return;
            IrisAuditObserve(o);
            if(irisAuditObserved)irisAuditTaken=Math.Min(irisAuditStartStock,irisAuditTaken+1);
        }
        public bool TrackIrisAudit()
        {
            if(!IrisAuditActive)return false;tracking=IrisAuditTracking;pin=-1;ClearGuide();return true;
        }
        public bool IrisAuditDestination(out float x,out float z)
        {
            x=z=0;if(!IrisAuditActive)return false;
            Fitting target;
            if(level!=AuditMallUpper.Level)target=level==0?AuditMall.Find(Fixture.Stairs):ByKey(level)?.Find(Fixture.Stairs);
            else if(!irisAuditObserved||IrisAuditRemaining>0&&IrisAuditCache.state.open)target=IrisAuditCache;
            else target=!AuditMallUpper.Power?AuditMallUpper.Find(Fixture.Panel):AuditConsole;
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public string FileIrisAudit(bool reserve)
        {
            CheckIrisAudit(false);
            if(irisAuditStatus==IrisAuditReserved||irisAuditStatus==IrisAuditRecovered)return "Mall audit already filed";
            if(!IrisAuditCanFile(reserve))return "Match the actual cache condition and return to the powered console";
            irisAuditFiledRemaining=IrisAuditCache.state.stock;irisAuditStatus=reserve?IrisAuditReserved:IrisAuditRecovered;
            if(tracking==IrisAuditTracking)tracking=0;
            LogEntry(reserve?"Iris audit filed: reserve left in place":"Iris audit filed: empty cache recorded");
            return "Mall audit filed";
        }
        void RestoreIrisAudit()
        {
            if(irisAuditStatus<0||irisAuditStatus>IrisAuditLost||irisAuditStatus==IrisAuditOpen&&!IrisAuditRescued)irisAuditStatus=0;
            var o=IrisAuditCache;int max=o?.loot==Item.Parts?4:2;
            if(irisAuditStatus!=0&&(o==null||irisAuditStartStock<1||irisAuditStartStock>max||
                irisAuditTaken<0||irisAuditTaken>irisAuditStartStock))irisAuditStatus=0;
            if(irisAuditStatus==IrisAuditReserved&&(!irisAuditObserved||irisAuditFiledRemaining<1||irisAuditFiledRemaining>irisAuditStartStock)||
                irisAuditStatus==IrisAuditRecovered&&(!irisAuditObserved||irisAuditFiledRemaining!=0))irisAuditStatus=0;
            if(irisAuditStatus==0)
            {irisAuditCacheId=irisAuditStartStock=irisAuditTaken=0;irisAuditObserved=false;irisAuditFiledRemaining=-1;}
            CheckIrisAudit(false,false);
            if(!IrisAuditActive&&tracking==IrisAuditTracking)tracking=0;
        }
    }
}
