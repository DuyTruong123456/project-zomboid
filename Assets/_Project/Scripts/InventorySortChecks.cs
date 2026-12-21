using System;
using System.Globalization;
using System.Linq;
namespace Greywood
{
    public static class InventorySortChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Inventory sort: "+why);}
        public static Pack Mixed(float now,int limit)
        {
            var pack=new Pack{limit=limit};
            Need(pack.Insert(Item.Hammer,17)&&pack.AddMeal(now+250)&&pack.AddMeal(now-10)&&
                pack.AddFish(now+30)&&pack.AddFish(now+5)&&pack.Insert(Item.Hammer,83)&&
                pack.Add(Item.Wood)&&pack.AddApple(now+80)&&pack.Add(Item.Food)&&
                pack.Add(Item.Ration),"real mixed inventory");
            pack.Move(1,8,true); // intentionally separate identical servings
            Need(pack.Valid(),"valid mixed inventory");
            return pack;
        }
        public static string Slot(Pack p,int i)=>p.ids[i]+":"+p.counts[i]+":"+p.wear[i]+":"+
            string.Join(",",p.mealDeadlines.Skip(i*4).Take(4).Select(x=>x.ToString("R",CultureInfo.InvariantCulture)));
        public static string Multiset(Pack p)=>string.Join("|",Enumerable.Range(0,12).Select(i=>Slot(p,i)).OrderBy(x=>x,StringComparer.Ordinal));
        public static string Sequence(Pack p)=>string.Join("|",Enumerable.Range(0,12).Select(i=>Slot(p,i)));
        public static Expedition Home()
        {
            var g=new Expedition{scares=false,silence=999,minutes=750,X=1,Z=0,CameraX=1,CameraZ=0};
            g.camp.claimed=true;g.Open=true;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            g.bag=Mixed(g.MealNow,24);g.locker=Mixed(g.MealNow,90);
            Need(g.Depot,"actual home locker access");
            return g;
        }
        public static Vehicle AtCar(Expedition g)
        {
            var v=g.fleet[0];g.X=g.CameraX=5.1f;g.Z=g.CameraZ=6;
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(g.NearCar()==v&&!v.locked,"actual reachable vehicle side");
            return v;
        }
        public static void Run()
        {
            var g=Home();var p=g.bag;string multiset=Multiset(p),order=Sequence(p),locker=Sequence(g.locker);
            int weight=p.Load,capacity=p.limit;float time=g.MealNow;
            var tools=Enumerable.Range(0,12).Where(i=>p.counts[i]>0&&p.ids[i]==(int)Item.Hammer).Select(i=>p.wear[i]).ToArray();
            Need(g.SortInventory(false,PackSortMode.Category)=="Inventory sorted"&&Sequence(p)!=order&&Multiset(p)==multiset&&p.Load==weight&&p.limit==capacity&&g.MealNow==time&&Sequence(g.locker)==locker,"category reorder only actual pack slots");
            Need(Enumerable.Range(0,12).Where(i=>p.counts[i]>0&&p.ids[i]==(int)Item.Hammer).Select(i=>p.wear[i]).SequenceEqual(tools),"stable identical worn tool order");
            Need(g.SortInventory(false,PackSortMode.OldestFood)=="Inventory sorted"&&Multiset(p)==multiset,"freshness reorder preserves all serving deadline records");
            float previous=float.NegativeInfinity;bool afterPerishables=false,empty=false;
            for(int i=0;i<12;i++)
            {
                if(p.counts[i]==0){empty=true;continue;}
                Need(!empty,"no interior gaps after sorting");
                if(Pack.Perishable((Item)p.ids[i]))
                {Need(!afterPerishables&&p.PerishableDeadline(i)>=previous,"oldest perishable slots first across kinds");previous=p.PerishableDeadline(i);}
                else afterPerishables=true;
            }
            order=Sequence(p);
            Need(g.SortInventory(false,PackSortMode.OldestFood)=="Inventory already sorted"&&Sequence(p)==order,"stable idempotent ordering");
            int before=p.Count(Item.Ration);int slot=p.OldestMealSlot();Need(slot==0&&p.MealDeadline(slot)==0,"legacy unknown deadline stays oldest, not refreshed");
            Need(p.RemoveAt(slot)&&p.Count(Item.Ration)==before-1,"actual existing consumption removes correct oldest serving after sort");
            string packBefore=Sequence(p);Need(g.SortInventory(true,PackSortMode.Category)=="Inventory sorted"&&Sequence(p)==packBefore&&Multiset(g.locker)==Multiset(Mixed(time,90)),"actual locker independent sort");
            g.switching=.2f;Need(g.SortInventory(false,PackSortMode.Category)=="Finish equipping first"&&Sequence(p)==packBefore,"pending equip slot protected");
            g.switching=0;var v=g.fleet[0];v.trunk=Mixed(time,v.Spec.storage);string trunk=Sequence(v.trunk),contents=Multiset(v.trunk);
            Need(g.SortVehicleInventory(v,true,PackSortMode.Category)=="No access"&&Sequence(v.trunk)==trunk,"remote vehicle not accessible");
            AtCar(g);v.locked=true;Need(g.SortVehicleInventory(v,true,PackSortMode.Category)=="No access"&&Sequence(v.trunk)==trunk,"locked cargo denied");
            v.locked=false;Need(g.SortVehicleInventory(v,true,PackSortMode.OldestFood)=="Inventory sorted"&&Multiset(v.trunk)==contents&&Sequence(p)==packBefore,"actual unlocked cargo sorts only its own slots");
            Need(g.SortVehicleInventory(v,false,PackSortMode.Category)=="Inventory sorted"&&Multiset(v.trunk)==contents,"actual vehicle pack view independently sorts pack");
            g.X=80;g.Z=60;g.Refresh(true);g.Travel(0);locker=Sequence(g.locker);
            Need(g.SortInventory(true,PackSortMode.OldestFood)=="No access"&&Sequence(g.locker)==locker,"remote locker unavailable");
            var emptyPack=new Pack();Need(!emptyPack.SortSlots(PackSortMode.Category)&&emptyPack.Load==0,"empty stable");
            Console.WriteLine("Inventory sort: actual home pack/locker, reachable unlocked cargo, item counts and wear/deadline records, stable order, pending equip protection, access restrictions and legacy stale serving passed");
        }
    }
}
