using System;
namespace Greywood
{
    public enum ZoneHit { Torso, Head, Arm, Leg }
    public readonly struct Weapon
    {
        public readonly string name,model;
        public readonly float reach,wind,interval,cost,push;
        public readonly int power,wear;
        public Weapon(string n,string mesh,float radius,float start,float cycle,float energy,float force,int hit,int usage)
        {name=n;model=mesh;reach=radius;wind=start;interval=cycle;cost=energy;push=force;power=hit;wear=usage;}
        public static Weapon For(Item i)=>i switch {
            Item.Axe=>new Weapon("Axe","wooden_axe",1.87f,.285f,.82f,.17f,.43f,58,4),
            Item.Knife=>new Weapon("Knife","Knife",1.15f,.115f,.34f,.045f,.04f,23,3),
            Item.Spear=>new Weapon("Spear","Spear",2.47f,.207f,.62f,.106f,.325f,38,5),
            Item.Hammer=>new Weapon("Hammer","Hammer",1.34f,.165f,.52f,.09f,.27f,36,3),
            _=>new Weapon("Bat","Bat",2,.18f,.53f,.08f,.38f,34,2)};
    }
    public sealed partial class Expedition
    {
        public float battery=100,mealExpiry;
        public float grab,pushTime,injuryX,injuryZ;
        public int captor;
        public Item Primary=>gear[5]>0?(Item)(gear[5]-1):Item.Wood;
        public Weapon Melee=>Weapon.For(Primary);
        public int Wear=>gear[5]==0?clubWear:damage[5];
        public string Fresh=>bag.OldestMealSlot()>=0&&bag.MealFresh(bag.OldestMealSlot(),MealNow)?"Fresh":"Stale";
        public void Equip(int slot)
        {
            if(slot<0 || bag.counts[slot]==0)return;
            int id=bag.ids[slot],j=Pack.Gear((Item)id);
            if(j<0)return;
            int old=gear[j],used=damage[j];
            if(old!=0 && bag.Load-Pack.Weight[id]+Pack.Weight[old-1]>bag.limit){Tell("Too heavy");return;}
            gear[j]=id+1;damage[j]=bag.wear[slot];bag.counts[slot]=0;ResetGarmentCarry(j);
            if(old!=0){bag.ids[slot]=old-1;bag.wear[slot]=used;bag.counts[slot]=1;}
            bag.limit=24+(gear[4]>0?12:0)+(gear[7]>0?4:0);
        }
        public void Unequip(int j)
        {
            if(gear[j]==0)return;
            int cap=bag.limit-(j==4?12:j==7?4:0);
            if(bag.Load+Pack.Weight[gear[j]-1]>cap || !bag.Insert((Item)(gear[j]-1),damage[j])){Tell("Make room first");return;}
            bag.limit=cap;gear[j]=damage[j]=0;ResetGarmentCarry(j);
        }
        void Displace(Infected e,float amount)
        {
            float r=Math.Max(.01f,Range(e.x,e.z));
            float dx=(e.x-X)*amount/r/5,dz=(e.z-Z)*amount/r/5;
            for(int i=0;i<5;i++)
            {
                float nx=e.x+dx,nz=e.z+dz;
                if(!Free(nx,nz)||!Clear(e.x,e.z,nx,nz,movement:true,padding:.025f))break;
                // Existing simulated bodies are solid for forced movement too.
                // A contacted living walker absorbs a tiny visual stagger, not
                // invented damage/blood, chain force or a free gameplay hit.
                Infected contact=null;float gap=.60f;
                if(!e.wildDeer&&e.zooAnimal==0)
                    foreach(var other in enemies)
                    {
                        if(other==e||other.hp<=0||other.level!=e.level||other.stair.InFlight||other.wildDeer||other.zooAnimal!=0)continue;
                        float next=Distance(nx,nz,other.x,other.z);
                        if(next>=gap||next>=Distance(e.x,e.z,other.x,other.z)-.001f)continue;
                        contact=other;gap=next;
                    }
                if(contact!=null)
                {
                    if(contact.stagger<.13f)
                    {
                        contact.stagger=.13f;contact.wind=0;
                        float magnitude=Distance(0,0,dx,dz);
                        if(magnitude>.001f){contact.impulseX=dx/magnitude;contact.impulseZ=dz/magnitude;}
                    }
                    break;
                }
                e.x=nx;e.z=nz;
            }
        }
        public void Push()
        {
            CancelForestWork();
            if(pushTime>0 || (Energy<.1f && grab<=0))return;
            pushTime=.42f;Energy=Math.Max(0,Energy-.12f);grab=0;
            Noise(X,Z,5,"swing");
            foreach(var e in enemies) if(e.level==level && e.hp>0 && !e.stair.InFlight && Range(e.x,e.z)<1.58f && Clear(X,Z,e.x,e.z))
            {
                e.stagger=e.brute?.37f:.87f;e.wind=0;e.cooldown=.8f;Displace(e,e.brute?.36f:.91f);
            }
        }
        void Bite(Infected e,float range)
        {
            if(driver!=0)return;
            e.cooldown=1.36f;
            float dx=X-e.x,dz=Z-e.z;
            if(range>e.BiteReach || dx*e.aimX+dz*e.aimZ<range*.58f || !Clear(e.x,e.z,X,Z))return;
            int armor=Armor;
            health=Math.Max(0,health-pressure*((e.brute?22:12)-armor));bleeding=Math.Min(3,bleeding+1);MarkWound(e,armor);GarmentBiteWear(e);
            if(e.variant==InfectedVariant.MireCrawler&&ShoreWading)Energy=Math.Max(0,Energy-.16f);
            damageFlash=.32f;injuryX=dx;injuryZ=dz;
            RecordCombatImpact(-1,level,X,Z,dx,dz,e.crawler?ZoneHit.Leg:ZoneHit.Torso,CombatImpactKind.PlayerBite);
            if((e.missing&3)!=0){Sound?.Invoke("bite",X,Z);return;}
            if(e.armored && !e.crawler)
            {
                float push=.44f/Math.Max(.05f,range);
                if(Free(X+dx*push,Z))X+=dx*push;
                if(Free(X,Z+dz*push))Z+=dz*push;
                pushTime=.36f;Plant();Tell("Armored officer shoved you");
                Sound?.Invoke("knock",X,Z);return;
            }
            if(e.crawler){grab=.76f;captor=e.id;Tell("Ankle caught • Push to escape");}
            else if(e.brute || ++e.contacts%2==0){grab=1.15f;captor=e.id;Tell("Grabbed • Push to escape");}
            Sound?.Invoke("bite",X,Z);
        }
    }
}
