using System;
using System.Linq;
using Greywood;
public static class IrisDeliveryChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Iris delivery: "+why);}
    static void At(Expedition g,int l,float x,float z)=>IrisAuditChecks.At(g,l,x,z);
    static void Use(Expedition g,Fitting o,string act)=>IrisAuditChecks.Use(g,o,act);
    public static Expedition First(bool relief)
    {
        var g=IrisAuditChecks.Rescue();IrisAuditChecks.Observe(g);var cache=g.IrisAuditCache;
        Use(g,cache,"Take");Need(cache.state.stock==3&&g.bag.Count(Item.Parts)==1,"actual original finite audit scrap");
        Use(g,cache,"Close");Use(g,g.ByKey(Parcel.Mall).above.items.Find(o=>o.label==Parcel.Shutter),"Inspect");
        Need(g.FileIrisAudit(true)=="Mall audit filed"&&g.irisAuditStatus==Expedition.IrisAuditReserved&&!g.IrisDispatchDiscovered,"real first audit complete, no remote second");
        var p=g.AuditIris;
        if(relief)
        {
            var juice=g.ByKey(Parcel.Mall).items.Find(o=>o.label=="Juice bar");
            Use(g,juice,"Open");Use(g,juice,"Search");g.Travel(4);Use(g,juice,"Take");
            Need(juice.state.stock==3&&g.bag.Count(Item.Water)>=1,"actual finite mall water");
        }
        At(g,0,p.x+.7f,p.z);Need(g.IrisDispatchActive&&g.irisDispatchStatus==Expedition.IrisDispatchOpen,"safe actual local followup");
        Need(g.TrackIrisDispatch()&&g.Destination(out float x,out float z)&&x==p.x&&z==p.z&&ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.IrisDispatch&&r.Tracked&&r.Selection==18),"actual subchapter tracking and inbox");
        g.Progress();Need(g.entries.Count(e=>e.EndsWith("Iris asks for a real settlement delivery"))==1,"one local opener");
        return g;
    }
    static void Stock(Expedition g,Item item)
    {
        var mall=g.Current;At(g,0,mall.X,mall.Z);Need(g.Depot,"actual local mall locker");
        int slot=Array.FindIndex(g.bag.ids,id=>id==(int)item);
        Need(slot>=0&&g.bag.counts[slot]>0&&g.bag.TransferOne(mall.stores,slot),"actual pack item deposited");
    }
    static void Gate(Expedition g)
    {
        var p=g.AuditIris;var mall=g.Base(p.homeId);g.selectedCamp=mall.id;
        At(g,0,mall.GateX+.65f,mall.GateZ);Need(p.Gap(mall.GateX,mall.GateZ)<=5,"actual courier outside origin gate");
    }
    static void Remote(Expedition g){At(g,0,100,100);g.enemies.Clear();}
    public static Expedition Deliver(bool relief,bool recall=false,bool full=false)
    {
        var g=First(relief);var p=g.AuditIris;var source=g.Base(p.homeId);var item=relief?Item.Water:Item.Parts;Stock(g,item);Gate(g);
        int from=source.stores.Count(item),to=g.locker.Count(item);
        Need(from==1,"actual single origin cargo");
        Need(g.DispatchCourier(p,0,item,1)=="Courier dispatched"&&source.stores.Count(item)==from-1&&g.locker.Count(item)==to,"real paid route: "+p.activity);
        if(recall)
        {
            Need(g.RecallCourier(p)=="Courier recalled","real recall");
            Remote(g);for(int i=0;i<50&&p.courier.Active;i++)g.Advance(5);
            Need(!p.courier.Active&&source.stores.Count(item)==from&&g.locker.Count(item)==to&&g.irisDispatchStatus==Expedition.IrisDispatchOpen&&g.irisDeliveryAt==0,"actual return with same cargo does not qualify");
            Gate(g);Need(g.DispatchCourier(p,0,item,1)=="Courier dispatched","retry real paid route");
        }
        int limit=g.locker.limit;if(full)g.locker.limit=g.locker.Load;
        Remote(g);
        if(full)
        {
            for(int i=0;i<40&&!(p.activity??"").StartsWith("Receiver locker full");i++)g.Advance(5);
            Need((p.activity??"").StartsWith("Receiver locker full")&&p.courier.HasCargo&&g.irisDispatchStatus==Expedition.IrisDispatchOpen&&g.locker.Count(item)==to,"actual full receiver blocks receipt");
            g.locker.limit=limit;
        }
        for(int i=0;i<40&&g.irisDispatchStatus==Expedition.IrisDispatchOpen;i++)g.Advance(5);
        Need(g.irisDispatchStatus==Expedition.IrisDispatchDelivered&&g.irisDeliveryOrigin==source.id&&g.irisDeliveryDestination==0&&g.irisDeliveryItem==(int)item&&g.irisDeliveryAmount==1&&g.locker.Count(item)==to+1&&source.stores.Count(item)==0,"actual successful destination Add records exact transfer");
        Need(!g.IrisDispatchReady&&g.FileIrisDispatch(relief)=="Meet Iris safely after the matching real delivery","no remote report");
        for(int i=0;i<60&&p.courier.Active;i++)g.Advance(5);
        Need(!p.courier.Active&&p.hp>0,"actual safe courier return");
        At(g,0,p.x+.7f,p.z);Need(g.IrisDispatchCanFile(relief)&&!g.IrisDispatchCanFile(!relief),"actual matching local choice");
        return g;
    }
    public static void Run()
    {
        var g=Deliver(false,true,true);int pts=g.MissionSkillPoints,loads=g.AuditIris.loads;float morale=g.AuditIris.morale;
        Need(g.FileIrisDispatch(true)=="Meet Iris safely after the matching real delivery","cannot fabricate mismatched report");
        Need(g.FileIrisDispatch(false)=="Rebuilding delivery filed"&&g.tracking==0&&!g.IrisDispatchActive&&g.irisDispatchStatus==Expedition.IrisDispatchMaterials,"actual rebuilding report");
        Need(g.MissionSkillPoints==pts&&g.AuditIris.loads==loads&&g.AuditIris.morale==morale&&g.FileIrisDispatch(false)=="Iris delivery report already filed","no extra reward or repeated filing");
        g.RestoreIrisDispatch();Need(g.irisDispatchStatus==Expedition.IrisDispatchMaterials,"historical receipt survives");
        g=Deliver(true);Need(g.FileIrisDispatch(true)=="Relief delivery filed"&&g.irisDispatchStatus==Expedition.IrisDispatchRelief,"actual relief choice");
        g.RestoreIrisDispatch();Need(g.irisDispatchStatus==Expedition.IrisDispatchRelief,"historical relief receipt survives");
        g=First(false);g.AuditIris.hp=0;g.Progress();Need(g.irisDispatchStatus==Expedition.IrisDispatchLost&&!g.IrisDispatchActive&&g.tracking==0,"actual death closes unfinished report");
        Console.WriteLine("Iris delivery ledger: original real audit, genuine local followup, actual finite mall stock/locker transfer, real recall/full recipient/arrival/return, exact relief/material receipt and historical no extra reward passed");
    }
}
