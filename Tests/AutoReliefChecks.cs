using System;
using Greywood;
public static class AutoReliefChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Automatic relief: "+why);}
    public static Expedition Setup(out Settlement target,out Resident courier,int stock=7)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var house=g.ByKey(87);g.X=house.x;g.Z=house.z;g.Refresh(true);g.Establish();target=g.Current;target.nextRaid=99;
        Need(target.id==87&&target.claimed,"actual claimed target");
        for(int i=0;i<2;i++)
        {
            var p=g.camp.people[i];p.joined=p.seen=p.armed=true;p.homeId=target.id;p.level=0;p.x=target.GateX+i*.7f;p.z=target.GateZ;p.hunger=70;p.thirst=0;
        }
        g.selectedCamp=0;g.X=g.CameraX=6;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        courier=g.camp.people[3];courier.joined=courier.seen=courier.armed=true;courier.homeId=0;courier.level=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
        var guard=g.camp.people[4];guard.joined=guard.seen=guard.armed=true;guard.homeId=0;guard.level=0;guard.x=6;guard.z=2;guard.hunger=guard.thirst=5;guard.job=Duty.Guard;
        if(stock>0)Need(g.locker.Add(Item.Food,stock),"finite origin food fixture");
        return g;
    }
    static void Request(Expedition g)
    {g.Advance(120);g.Progress();Need(g.CommunityAidActive&&g.CommunityAidItem==Item.Food&&g.communityRequested==2,"actual sustained request");}
    static void Enable(Expedition g)
    {Need(g.ToggleAutoRelief()==Expedition.ReliefPolicyOn,"explicit safe local policy toggle");}
    public static void Run()
    {
        var g=Setup(out var target,out var courier);int bag=g.bag.Count(Item.Food);Request(g);
        Need(!g.camp.autoRelief&&!courier.courier.Active&&g.locker.Count(Item.Food)==7,"default off even with surplus");
        Enable(g);Need(g.AutoReliefReserve(g.camp)==5,"two assigned residents plus player reserve");
        g.Advance(5);Need(courier.courier.Active&&courier.courier.amount==2&&g.locker.Count(Item.Food)==5&&g.bag.Count(Item.Food)==bag,"exact existing courier dispatched from locker, not pack");
        Need(g.communityServed==0&&target.communityTrust==0&&g.autoReliefSentDeadline==g.communityDeadline,"no reward at dispatch");
        target.stores.limit=0;g.Advance(90);
        Need(courier.courier.Active&&courier.courier.amount==2&&g.locker.Count(Item.Food)==5&&g.communityServed==0,"full destination cannot duplicate cargo");
        target.stores.limit=90;g.Advance(15);g.Progress();
        Need(g.communityStatus==Expedition.AidFulfilled&&g.communityServed==2&&target.stores.Count(Item.Food)==0&&target.communityTrust==1,"actual arrival consumes exact servings");
        Need(g.entries.FindAll(e=>e.EndsWith("Automatic relief dispatched • Greywood")).Count==1,"one dispatch per appeal");

        g=Setup(out target,out courier,5);Enable(g);Request(g);Need(!courier.courier.Active&&g.locker.Count(Item.Food)==5,"reserve not debited");
        g.locker.Add(Item.Food,1);g.Advance(5);Need(!courier.courier.Active,"bounded cooldown");
        g.Advance(25);Need(courier.courier.Active&&courier.courier.amount==1&&g.locker.Count(Item.Food)==5,"one surplus serving only");

        g=Setup(out target,out courier);Enable(g);target.warning=200;Request(g);
        Need(!courier.courier.Active&&g.locker.Count(Item.Food)==7,"raid warning blocks unsafe dispatch");
        target.warning=0;g.Advance(30);Need(courier.courier.Active,"later safe opportunity");

        g=Setup(out target,out courier);Enable(g);g.camp.people[4].team=true;Request(g);
        Need(!courier.courier.Active,"must leave physical local resident at home");
        g.camp.people[4].team=false;courier.hp=55;g.Advance(30);Need(!courier.courier.Active,"wounded helper refused");
        courier.hp=100;g.transmitted=false;g.Advance(30);Need(!courier.courier.Active,"radio required");
        g.transmitted=true;g.Advance(30);Need(courier.courier.Active,"healthy radio-enabled helper");
        Need(g.RecallCourier(courier)=="Courier recalled","manual recall existing run");
        g.Advance(90);Need(!courier.courier.Active&&g.locker.Count(Item.Food)==7&&g.CommunityAidActive,"actual return preserves goods, no auto repeat");

        g=Setup(out target,out courier,9);Request(g);
        Need(g.DispatchCourier(courier,target.id,Item.Food,1)=="Courier dispatched","manual delivery");
        var second=g.camp.people[4];second.job=Duty.Rest;
        var third=g.camp.people[5];third.joined=third.seen=true;third.homeId=0;third.level=0;third.x=6;third.z=-1;third.hp=100;third.hunger=third.thirst=5;
        Enable(g);target.stores.limit=0;g.Advance(90);
        Need(!second.courier.Active&&!third.courier.Active&&courier.courier.amount==1&&g.locker.Count(Item.Food)==8,"matching manual cargo suppresses auto shipment");
        Need(g.ToggleAutoRelief()==Expedition.ReliefPolicyOff&&courier.courier.Active,"turning policy off does not cancel actual journey");
        g=Setup(out target,out courier,0);
        g.camp.people[0].hunger=g.camp.people[1].hunger=0;g.camp.people[0].thirst=g.camp.people[1].thirst=75;
        var h=g.ByKey(86);
        Need(h!=null&&h.Find(Fixture.Door)!=null,"additional real settlement site");
        g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();var donor=g.Current;
        Need(donor.id==86&&donor.claimed,"second outpost origin");donor.nextRaid=99;
        courier.homeId=donor.id;courier.x=donor.GateX;courier.z=donor.GateZ-.8f;
        var other=g.camp.people[4];other.homeId=donor.id;other.x=donor.GateX+.8f;other.z=donor.GateZ;
        Need(donor.stores.Add(Item.Water,6),"bottled water surplus at donor");
        g.X=donor.GateX;g.Z=donor.GateZ-1;g.Refresh(true);g.Travel(0);Enable(g);
        g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);
        g.Advance(120);g.Progress();
        Need(g.CommunityAidActive&&g.CommunityAidBase==target&&g.CommunityAidItem==Item.Water,"actual water appeal");
        Need(courier.courier.Active&&courier.courier.origin==donor.id&&courier.courier.amount==2&&donor.stores.Count(Item.Water)==4&&!g.camp.autoRelief,"remote opted-in donor with its own reserve and real water cargo");
        g.Advance(120);g.Progress();Need(g.communityStatus==Expedition.AidFulfilled&&target.stores.Count(Item.Water)==0,"remote origin water relief actually delivered");
        Console.WriteLine("Automatic relief: opt-in, reserve/healthy local, cooldown/danger/radio, exact real cargo arrival, manual suppression and recall passed");
    }
}
