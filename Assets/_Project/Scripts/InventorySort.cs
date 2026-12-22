using System;
namespace Greywood
{
    public enum PackSortMode { Category, OldestFood }
    public sealed partial class Pack
    {
        // Category order is fixed independent of locale, and no stack merging
        // occurs. A full slot record including its four serving deadlines is
        // permuted exactly, preserving distinct condition on identical gear.
        static int SortCategory(Item item)=>item switch
        {
            Item.Food or Item.Water or Item.Ration or Item.Fish or Item.Venison or Item.Apple or Item.Berries=>0,
            Item.Bandage or Item.Kit or Item.Antiseptic or Item.Herbs=>1,
            Item.Coat or Item.Rucksack or Item.Helmet or Item.Jeans or Item.Boots or Item.Belt=>2,
            Item.Axe or Item.Knife or Item.Spear or Item.Hammer or Item.Torch=>3,
            Item.Rifle or Item.SignalCharge or Item.Ammo or Item.RifleAmmo=>4,
            Item.Wood or Item.Cloth or Item.Parts or Item.Fuel or Item.Cell=>5,
            _=>6
        };
        public bool SortSlots(PackSortMode mode)
        {
            if((uint)mode>1||!Valid()||mealDeadlines==null||mealDeadlines.Length!=48)return false;
            var order=new int[12];for(int i=0;i<12;i++)order[i]=i;
            int Compare(int a,int b)
            {
                bool emptyA=counts[a]==0,emptyB=counts[b]==0;
                if(emptyA!=emptyB)return emptyA?1:-1;
                if(emptyA)return a.CompareTo(b);
                if(mode==PackSortMode.OldestFood)
                {
                    bool foodA=Perishable((Item)ids[a]),foodB=Perishable((Item)ids[b]);
                    if(foodA!=foodB)return foodA?-1:1;
                    if(foodA)
                    {
                        int deadline=PerishableDeadline(a).CompareTo(PerishableDeadline(b));
                        if(deadline!=0)return deadline;
                    }
                }
                int category=SortCategory((Item)ids[a]).CompareTo(SortCategory((Item)ids[b]));
                if(category!=0)return category;
                int item=ids[a].CompareTo(ids[b]);
                return item!=0?item:a.CompareTo(b);
            }
            Array.Sort(order,Compare);
            bool changed=false;for(int i=0;i<12;i++)if(order[i]!=i){changed=true;break;}
            if(!changed)return false;
            var before=Copy();
            for(int i=0;i<12;i++)
            {
                int j=order[i];ids[i]=before.ids[j];counts[i]=before.counts[j];wear[i]=before.wear[j];
                Array.Copy(before.mealDeadlines,j*4,mealDeadlines,i*4,4);
            }
            return true;
        }
    }
    public sealed partial class Expedition
    {
        public int MoveLockerItems(bool stored,int slot,bool whole)
        {
            if(!Depot||(uint)slot>=12||switching>0)return -1;
            var source=stored?Stores:bag;var target=stored?bag:Stores;
            int before=ColdChainCarriedBeforeMove();
            int moved=whole?source.TransferStack(target,slot):source.TransferOne(target,slot)?1:0;
            ColdChainAfterInventoryMove(before);return moved;
        }
        public int MoveCargoStack(Vehicle v,bool unload,int slot)
        {
            if(v==null||NearCar()!=v||v.locked||(uint)slot>=12||switching>0)return -1;
            int before=ColdChainCarriedBeforeMove();
            int moved=(unload?v.trunk:bag).TransferStack(unload?bag:v.trunk,slot);
            ColdChainAfterInventoryMove(before);return moved;
        }
        public string SortInventory(bool stored,PackSortMode mode)
        {
            if((uint)mode>1)return "Cannot sort inventory";
            if(stored&&!Depot)return "No access";
            if(!stored&&switching>0)return "Finish equipping first";
            return SortResult(stored?Stores:bag,mode);
        }
        public string SortVehicleInventory(Vehicle v,bool trunk,PackSortMode mode)
        {
            if((uint)mode>1)return "Cannot sort inventory";
            if(v==null||NearCar()!=v||v.locked)return "No access";
            if(!trunk&&switching>0)return "Finish equipping first";
            return SortResult(trunk?v.trunk:bag,mode);
        }
        static string SortResult(Pack pack,PackSortMode mode)
        {
            if(pack==null||!pack.Valid()||pack.mealDeadlines==null||pack.mealDeadlines.Length!=48)return "Cannot sort inventory";
            return pack.SortSlots(mode)?"Inventory sorted":"Inventory already sorted";
        }
    }
}
