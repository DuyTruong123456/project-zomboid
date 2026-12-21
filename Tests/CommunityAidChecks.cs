using System;
using Greywood;
public static class CommunityAidChecks
{
    static void Need(bool ok,string reason){if(!ok)throw new Exception("Community aid: "+reason);}
    static Expedition Setup(out Settlement b,out Resident p,bool radio=true,bool staffed=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=radio};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var house=g.ByKey(87);g.X=house.x;g.Z=house.z;g.Refresh(true);g.Establish();b=g.Current;
        Need(b.id==87&&b.claimed,"a real outpost");b.nextRaid=99;
        g.selectedCamp=0;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        p=g.camp.people[0];if(staffed){p.joined=p.seen=p.armed=true;p.homeId=b.id;p.level=0;p.x=b.GateX;p.z=b.GateZ;p.hunger=70;p.thirst=0;}
        g.Progress();return g;
    }
    static Resident Local(Expedition g,Settlement b,int id,float hunger,float thirst)
    {
        var p=g.camp.people[id];p.joined=p.seen=p.armed=true;p.homeId=b.id;p.level=0;p.x=b.GateX+.6f;p.z=b.GateZ;
        p.hunger=hunger;p.thirst=thirst;return p;
    }
    static void Gate(Expedition g,Settlement b)
    {
        g.X=g.CameraX=b.GateX;g.Z=g.CameraZ=b.GateZ-.7f;g.Refresh(true);g.Travel(0);g.Progress();
    }
    static void TriggerFood(Expedition g)
    {
        g.Advance(115);Need(!g.CommunityAidActive,"shortage not yet sustained");
        g.Advance(5);g.Progress();Need(g.CommunityAidActive&&g.CommunityAidItem==Item.Food,"actual persistent food shortage");
    }
    static Resident Courier(Expedition g,int id=3)
    {
        g.selectedCamp=0;g.X=g.CameraX=6;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        var p=g.camp.people[id];p.joined=p.seen=p.armed=true;p.homeId=0;p.level=0;p.x=5.65f;p.z=0;p.hunger=p.thirst=5;return p;
    }
    public static void Run()
    {
        var g=Setup(out var b,out var p);TriggerFood(g);
        Need(g.communityRequested==1&&g.CommunityAidRemaining==1&&b.communityTrust==0,"one actual hungry resident");
        g.Progress();g.Progress();Need(g.entries.FindAll(e=>e.EndsWith("Community aid request • "+b.Name)).Count==1,"one alert");
        Need(g.TrackCommunityAid()&&g.tracking==Expedition.CommunityAidTracking&&g.Destination(out float x,out float z)&&x==b.GateX&&z==b.GateZ,"real gate bearing");
        int food=g.bag.Count(Item.Food);Need(g.DeliverCommunityAid()=="Bring supplies to the marked gate"&&g.bag.Count(Item.Food)==food,"remote delivery rejected");
        Gate(g,b);g.bag.Take(Item.Food,food);Need(g.DeliverCommunityAid()=="Need food in pack","no ghost supplies");
        Need(g.bag.Add(Item.Food),"actual serving");g.enemies.Add(new Infected(8390,g.X+.5f,g.Z){intent=Intent.Hunt});
        Need(g.DeliverCommunityAid()=="Clear threats before handing over relief"&&g.bag.Count(Item.Food)==1,"unsafe handover refused");
        g.enemies.Clear();float hunger=p.hunger,morale=p.morale;
        Need(g.DeliverCommunityAid()=="Relief delivered"&&g.communityStatus==Expedition.AidFulfilled&&g.communityServed==1,"real relief");
        Need(g.bag.Count(Item.Food)==0&&b.stores.Count(Item.Food)==0&&Math.Abs(p.hunger-(hunger-40))<.01f&&Math.Abs(p.morale-Math.Min(100,morale+4))<.01f&&b.communityTrust==1,"actual serving consumed and local morale improved");
        g.Progress();Need(g.communityAidEverFulfilled&&(g.skillPointMissions&(1<<19))!=0&&g.tracking==0,"finite reward and tracking clear");
        int earned=g.skillPointMissions;
        Need(g.DeliverCommunityAid()=="No active community appeal","no repeated donation");
        p.hunger=75;g.Advance(120);g.Progress();Need(!g.CommunityAidActive&&b.communityTrust==1&&g.skillPointMissions==earned,"settlement cooldown and no repeat reward");

        // A new appeal after a real cooldown may improve trust, never grant the finite mission points again.
        int missionPoints=g.MissionSkillPoints;g.day+=2;p.hunger=75;p.thirst=0;
        g.Advance(120);g.Progress();Need(g.CommunityAidActive&&g.CommunityAidBase==b,"new legitimate shortage after cooldown");
        Need(g.bag.Add(Item.Food),"second actual serving");Gate(g,b);
        Need(g.DeliverCommunityAid()=="Relief delivered"&&b.communityTrust==2,"real later aid improves the relationship");
        g.Progress();Need(g.MissionSkillPoints==missionPoints,"first aid points cannot farm");

        var partial=Setup(out var pairBase,out var pairA);var pairB=Local(partial,pairBase,1,70,0);
        TriggerFood(partial);Need(partial.communityRequested==2&&partial.PledgeCommunityAid(),"two servings requested and pledged");
        Gate(partial,pairBase);int initialFood=partial.bag.Count(Item.Food);
        Need(initialFood==1&&partial.DeliverCommunityAid()=="Relief partly delivered"&&partial.communityServed==1&&partial.CommunityAidActive&&!partial.communityAidEverFulfilled,"one real serving leaves partial target open");
        Need(partial.bag.Add(Item.Food)&&partial.DeliverCommunityAid()=="Relief delivered"&&partial.communityServed==2&&pairBase.communityTrust==1,"second real serving completes one response");
        Need(pairA.hunger<40&&pairB.hunger<40,"both actual needy residents served");

        var noRadio=Setup(out var hidden,out var hiddenResident,false);
        noRadio.Advance(120);noRadio.Progress();Need(!noRadio.CommunityAidActive&&hidden.communityFoodShort==120,"no magical radio call");
        Gate(noRadio,hidden);Need(noRadio.CommunityAidActive&&noRadio.CommunityAidBase==hidden,"actual local presence reveals request");
        var empty=Setup(out var vacant,out _,true,false);empty.Advance(180);empty.Progress();
        Need(!empty.CommunityAidActive&&vacant.communityFoodShort==0&&vacant.communityWaterShort==0,"vacant outpost cannot issue appeal");
        var interrupted=Setup(out var interruptedBase,out var away);
        interrupted.Advance(60);Need(interruptedBase.communityFoodShort==60,"actual shortage age");
        away.team=true;interrupted.Advance(5);Need(interruptedBase.communityFoodShort==0,"absent residents reset shortage duration");
        away.team=false;TriggerFood(interrupted);

        var network=Setup(out var first,out _);var h2=network.ByKey(Parcel.Mercy);network.X=h2.x;network.Z=h2.z;network.Refresh(true);
        network.Establish();var other=network.Current;Need(other.id==Parcel.Mercy,"second staffed outpost");other.nextRaid=99;
        Local(network,other,1,80,0);network.selectedCamp=0;network.X=0;network.Z=0;network.Refresh(true);
        network.Advance(120);network.Progress();Need(network.CommunityAidActive&&network.CommunityAidBase==other&&first.communityFoodShort==120,"one actual request selected by greater need");
        Gate(network,other);Need(network.DeliverCommunityAid()=="Relief delivered","most urgent first");
        network.Advance(235);network.Progress();Need(!network.CommunityAidActive,"global quiet window suppresses repeated alerts");
        network.Advance(5);network.Progress();Need(network.CommunityAidActive&&network.CommunityAidBase==first,"different genuine shortage revealed after quiet period");

        var independent=Setup(out var self,out var local);TriggerFood(independent);
        Need(self.stores.Add(Item.Food),"local food fixture");independent.Advance(5);independent.Progress();
        Need(independent.communityStatus==Expedition.AidIndependent&&self.stores.Count(Item.Food)==0&&self.communityTrust==0&&!independent.communityAidEverFulfilled,"ordinary resident consumption closes independently");

        // Real water courier uses finite origin stock; a full receiving locker holds the load.
        var logistics=Setup(out b,out p);p.hunger=5;p.thirst=75;var second=Local(logistics,b,1,5,75);
        logistics.Advance(120);logistics.Progress();Need(logistics.CommunityAidActive&&logistics.CommunityAidItem==Item.Water&&logistics.communityRequested==2,"two thirsty actual recipients");
        var runner=Courier(logistics);Need(logistics.locker.Add(Item.Water,2),"two real origin bottles");
        b.stores.limit=0;Need(logistics.DispatchCourier(runner,b.id,Item.Water,2)=="Courier dispatched","actual paid route");
        logistics.Advance(90);logistics.Progress();
        Need(logistics.communityServed==0&&runner.courier.Active&&runner.courier.HasCargo&&logistics.locker.Count(Item.Water)==0,"full locker waits, dispatch is not relief");
        float thirstA=p.thirst,thirstB=second.thirst;b.stores.limit=90;
        logistics.Advance(8);logistics.Progress();
        Need(logistics.communityStatus==Expedition.AidFulfilled&&logistics.communityServed==2&&b.communityTrust==1&&runner.courier.amount==0,"courier arrived and actually fed both needy residents");
        Need(b.stores.Count(Item.Water)==0&&logistics.locker.Count(Item.Water)==0&&p.thirst<thirstA-40&&second.thirst<thirstB-40,"all two real bottles consumed, no created stock");
        logistics.Advance(90);logistics.Progress();Need(!runner.courier.Active&&b.communityTrust==1,"courier return cannot credit again");

        var recalled=Setup(out b,out p);p.hunger=5;p.thirst=75;recalled.Advance(120);recalled.Progress();
        runner=Courier(recalled);Need(recalled.locker.Add(Item.Water),"real recall cargo");Need(recalled.DispatchCourier(runner,b.id,Item.Water,1)=="Courier dispatched","dispatch recall fixture");
        Need(recalled.RecallCourier(runner)=="Courier recalled","real route recall");
        recalled.Advance(100);recalled.Progress();
        Need(recalled.communityServed==0&&b.communityTrust==0&&recalled.locker.Count(Item.Water)==1&&b.stores.Count(Item.Water)==0,"recalled route cannot fulfill appeal");
        var lost=Setup(out b,out p);p.hunger=5;p.thirst=75;lost.Advance(120);lost.Progress();
        runner=Courier(lost);Need(lost.locker.Add(Item.Water),"real lost cargo");Need(lost.DispatchCourier(runner,b.id,Item.Water,1)=="Courier dispatched","dispatch fatal fixture");
        runner.hp=5;lost.X=9;lost.Z=0;lost.Refresh(true);lost.enemies.Add(new Infected(9912,runner.x-.5f,runner.z));lost.Think(.05f,false);lost.Progress();
        Need(runner.hp==0&&runner.courier.HasCargo&&lost.communityServed==0&&b.communityTrust==0,"fallen route cannot credit aid");

        var promised=Setup(out b,out p);b.communityTrust=1;TriggerFood(promised);
        Need(promised.PledgeCommunityAid()&&!promised.PledgeCommunityAid(),"one voluntary pledge");
        promised.Advance(Expedition.CommunityAidWindow);promised.Progress();
        Need(p.hp>0&&promised.communityStatus==Expedition.AidExpired&&b.communityTrust==0&&!promised.communityAidEverFulfilled,"genuine promised shortage loses trust exactly once");
        promised.Progress();Need(b.communityTrust==0,"no repeated pledge penalty");
        var unpledged=Setup(out b,out p);b.communityTrust=1;TriggerFood(unpledged);
        unpledged.Advance(Expedition.CommunityAidWindow);unpledged.Progress();
        Need(unpledged.communityStatus==Expedition.AidExpired&&b.communityTrust==1,"unpromised appeal alone does not penalize trust");
        Console.WriteLine("Mutual aid passed: sustained actual shortage, radio/local reveal, real food/clean water servings, finite skill reward, independent recovery, courier capacity/recall/death guards and promised expiry.");
    }
}
