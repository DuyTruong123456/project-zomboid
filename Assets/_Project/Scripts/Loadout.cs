using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Weapon keys are inventory item IDs plus one. The default bat and sidearm are permanent.
        public const int Sidearm=-1,FieldRifle=-2;
        public const int RifleCapacity=4;
        public bool rifleOwned,rifleDrawn;
        public int rifleRounds,rifleWear;
        public bool RifleDrawn=>rifleOwned && rifleDrawn;
        public bool FirearmDrawn=>pistolDrawn || RifleDrawn;
        public int Magazine=>RifleDrawn?rifleRounds:rounds;
        public int MagazineCapacity=>RifleDrawn?RifleCapacity:6;
        public Item SelectedAmmo=>RifleDrawn?Item.RifleAmmo:Item.Ammo;
        public int FirearmWear=>RifleDrawn?rifleWear:pistolWear;
        public float FireReach=>RifleDrawn?20:14;
        public float FireCycle=>RifleDrawn?.75f:.38f;
        public float ReloadCycle=>RifleDrawn?1.24f:.82f;
        public bool ValidFieldArsenal()=>rifleWear>=0 && rifleWear<=100 && rifleRounds>=0 && rifleRounds<=RifleCapacity && (rifleOwned || !rifleDrawn && rifleWear==0 && rifleRounds==0) && !(pistolDrawn && rifleDrawn);
        public bool RecoverRifle()
        {
            if(rifleOwned){Tell("Rifle already recovered");return false;}
            if(!bag.Take(Item.Rifle))return false;
            rifleOwned=true;rifleRounds=rifleWear=0;Tell("Field rifle recovered");LogEntry(notice);return true;
        }
        public bool pistolDrawn;
        public int previousWeapon=Sidearm,pistolWear;
        [NonSerialized] public float switching,reloading;
        [NonSerialized] int targetWeapon,pendingSlot=-1;
        public int Drawn=>RifleDrawn?FieldRifle:pistolDrawn?Sidearm:gear[5];
        public string InHand=>WeaponName(Drawn);
        public int Armor=>(gear[0]>0?2:0)+GarmentArmor(1,3)+GarmentArmor(2,1);
        public bool HandsBusy=>ForestBusy || health<=0 || damageFlash>0 || grab>0 || climb>0 || pushTime>0 || searching!=null;
        public static string WeaponName(int key)=>key==FieldRifle?"Rifle":key==Sidearm?"Pistol":key==0?"Bat":Pack.Labels[key-1];
        public int PackedWeapon(int key)
        {
            for(int i=0;i<bag.counts.Length;i++)if(bag.counts[i]>0 && bag.ids[i]+1==key && Pack.Gear((Item)bag.ids[i])==5)return i;
            return -1;
        }
        public int Condition(int key)
        {
            if(key==FieldRifle)return rifleOwned?100-rifleWear:0;
            if(key==Sidearm)return 100-pistolWear;
            if(key==0)return 100-clubWear;
            if(key==gear[5])return 100-Wear;
            int slot=PackedWeapon(key);
            return slot<0?0:100-bag.wear[slot];
        }
        public void Choices(List<int> list)
        {
            list.Clear();list.Add(gear[5]);list.Add(Sidearm);if(rifleOwned)list.Add(FieldRifle);
            if(gear[5]!=0)list.Add(0);
            for(int i=0;i<bag.counts.Length;i++)
            {
                int key=bag.ids[i]+1;
                if(bag.counts[i]>0 && Pack.Gear((Item)bag.ids[i])==5 && !list.Contains(key))list.Add(key);
            }
        }
        public int QuickWeapon=>previousWeapon!=Drawn && (previousWeapon==Sidearm || previousWeapon==FieldRifle && rifleOwned || previousWeapon==0 || previousWeapon==gear[5] || PackedWeapon(previousWeapon)>=0)?previousWeapon:FirearmDrawn?gear[5]:Sidearm;
        public bool Draw(int key,int slot=-1)
        {
            if(HandsBusy || switching>0 || weaponDelay>0 || (key==Drawn && slot<0))return false;
            if(key<FieldRifle || key==FieldRifle && !rifleOwned || key>Pack.Labels.Length)return false;
            if(slot>=0 && (slot>=12 || bag.counts[slot]==0 || bag.ids[slot]+1!=key || Pack.Gear((Item)bag.ids[slot])!=5))return false;
            if(key>0 && key!=gear[5] && (slot=slot>=0?slot:PackedWeapon(key))<0)return false;
            if(key==0 && gear[5]!=0 && (bag.Load+Pack.Weight[gear[5]-1]>bag.limit || Array.IndexOf(bag.counts,0)<0)){Tell("Make room first");return false;}
            if(slot>=0 && gear[5]!=0 && bag.Load-Pack.Weight[key-1]+Pack.Weight[gear[5]-1]>bag.limit){Tell("Too heavy");return false;}
            reloading=0;targetWeapon=key;pendingSlot=slot;switching=.34f;
            Sound?.Invoke("draw",X,Z);return true;
        }
        public bool StartReload()
        {
            if(!FirearmDrawn || HandsBusy || switching>0 || reloading>0 || weaponDelay>0)return false;
            if(Magazine>=MagazineCapacity || bag.Count(SelectedAmmo)==0){Tell(Magazine>=MagazineCapacity?"Magazine full":"Out of spare rounds");return false;}
            reloading=ReloadCycle;Sound?.Invoke("draw",X,Z);return true;
        }
        public void Hands(float dt)
        {
            if(HandsBusy){switching=reloading=0;return;}
            if(switching>0)
            {
                float before=switching;switching=Math.Max(0,switching-dt);
                if(before>.17f && switching<=.17f)
                {
                    int old=Drawn;
                    if(pendingSlot>=0)
                    {
                        if(bag.counts[pendingSlot]==0 || bag.ids[pendingSlot]+1!=targetWeapon){switching=0;return;}
                        Equip(pendingSlot);
                    }
                    else if(targetWeapon==0 && gear[5]!=0)Unequip(5);
                    if(targetWeapon>=0 && gear[5]!=targetWeapon){switching=0;return;}
                    pistolDrawn=targetWeapon==Sidearm;rifleDrawn=targetWeapon==FieldRifle;previousWeapon=old;
                    Tell(InHand+"   /   "+Condition(Drawn)+"%");
                    Sound?.Invoke("click",X,Z);
                }
            }
            if(reloading>0)
            {
                reloading=Math.Max(0,reloading-dt);
                if(reloading==0 && FirearmDrawn){Reload();weaponDelay=.08f;Sound?.Invoke("click",X,Z);}
            }
        }
    }
}
