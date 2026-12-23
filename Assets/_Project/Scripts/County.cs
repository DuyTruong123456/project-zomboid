using System;
using System.Collections.Generic;

namespace Greywood
{
    public enum Plan { Cottage, Duplex, Family, Flat, Shop, Diner, Depot, Cabin, Ward, Office, Garage }
    public enum Fixture { Door,Window,Fridge,Freezer,Cupboard,Drawer,Oven,Microwave,Sink,Table,Chair,Bin,
        Sofa,TV,Bookcase,Curtain,Lamp,Radio,Phone,Clock,Wardrobe,Bed,Desk,Computer,Case,Mirror,Medicine,
        Bath,Shower,Toilet,Laundry,Tools,Workbench,Fuel,Generator,Panel,Washer,Box,Note,Drop,FoodTin,InnerDoor,Stairs }
    public interface IInteractable { string Title {get;} IEnumerable<string> Actions(Expedition g); }
    [Serializable]
    public sealed class Change
    {
        public int level,id,stock,condition=100,fuel=1,barricadeIntegrity=100;
        public bool open,on,searched,broken,locked,boarded,removed,spent,padded,glassCleared;
        public float x,z;
        public int item,rawWaterRecovered;public float expires,mealDeadline;
    }
    public enum MapNoteKind { Plain, Supplies, Risk, Rest }
    [Serializable] public sealed class Mark
    {
        public float x,z;public string text;
        // 0 is a pre-label-kind save; built-in marks were these three exact titles.
        // A player may intentionally reuse a built-in word or even a full title.
        public int labelKind,category;
        public MapNoteKind Category=>UserNamed&&category>=0&&category<4?(MapNoteKind)category:MapNoteKind.Plain;
        public bool UserNamed=>labelKind==2||labelKind!=1&&text is not (
            "Memorial list • fire crew trajectory" or "Dispatch • last fire crew call" or "Evacuation flight • Search the grounded cabin");
    }
    public sealed partial class Parcel
    {
        public int id,zone;
        public string name,clue;
        public Plan plan;
        public float x,z,w,d;
        public readonly List<Block> walls=new List<Block>();
        public readonly List<Fitting> items=new List<Fitting>();
        public bool Contains(float a,float b)=>Math.Abs(a-x)<w && Math.Abs(b-z)<d;
        public Fitting Find(Fixture f)=>items.Find(o=>o.kind==f);
        public bool Parking=>id is not (AirportCabin or ZooAnnex or 17 or 48 or 160 or 180) && !MilitarySite && !Institution && zone!=0 && zone!=4 && (plan==Plan.Garage || plan==Plan.Office || plan==Plan.Shop || plan==Plan.Ward && id%2==0);
        [NonSerialized] internal Func<bool> mainsAvailable;
        public bool MainsAvailable=>mainsAvailable?.Invoke()??true;
        public bool Power=>(MainsAvailable && Find(Fixture.Panel)?.state.on==true) || (Find(Fixture.Generator)?.state.on==true && Find(Fixture.Generator).state.fuel>0);
        public bool Safe=>Find(Fixture.Door)?.state.boarded==true && (Find(Fixture.Window)?.state.boarded??true);
        public void Populate()
        {
            float l=x-w,r=x+w,b=z-d,t=z+d;
            void Wall(float a,float c,float sx,float sz)=>walls.Add(new Block(a,c,sx,sz));
            Wall(l,z,.2f,d*2); Wall(r,z,.2f,d*2);
            foreach(int side in new[]{-1,1})
            {
                Wall(x+side*(w+1)*.5f,b,w-1,.2f);
                Wall(x+side*(w+.78f)*.5f,t,w-.78f,.2f);
            }
            Fitting Add(Fixture f,float a,float c,int yaw=0,Item loot=Item.Food,int qty=0,float h=0)
            {
                var o=new Fitting{id=id*100+items.Count+1,house=this,kind=f,x=a,z=c,yaw=yaw,loot=loot,height=h};
                o.state=new Change{id=o.id,stock=qty,item=f==Fixture.Table?(int)loot:0,on=f==Fixture.Panel && zone!=8 && zone!=6,broken=f==Fixture.Generator && id%2==0};
                items.Add(o);return o;
            }
            Add(Fixture.Door,x,b);Add(Fixture.Window,x,t);
            Add(Fixture.Curtain,x,t-.16f,0,Item.Cloth,0,1);
            Add(Fixture.Panel,r-.24f,b+1.4f,-90,Item.Parts,0,1);
            Add(Fixture.Note,l+.21f,b+1,90,Item.Journal,0,.86f);
            bool home=plan<=Plan.Flat || plan==Plan.Cabin;
            bool service=plan==Plan.Diner || plan==Plan.Shop;
            bool garage=plan==Plan.Garage || plan==Plan.Depot;
            var main=County.Supply[zone];
            float mid=z+(id%3-1)*.53f;
            if(home || plan==Plan.Ward || plan==Plan.Office)
            {
                float part=w-(plan==Plan.Flat?2.8f:1.3f);
                Wall(l+part/2,mid,part,.16f);
                if(plan!=Plan.Flat) Wall(r-part/2,mid,part,.16f);
                if(w>5) Wall(x,t-1.34f,.16f,2.68f);
            }
            if(home || service)
            {
                Add(Fixture.Fridge,l+.56f,b+1.35f,90,Item.Food,3);
                Add(Fixture.Sink,l+.56f,b+2.65f,90,Item.Water,4);
                Add(Fixture.Oven,l+.56f,b+3.85f,90);
                Add(Fixture.Cupboard,l+1.93f,b+.6f,0,main,3);
                Add(Fixture.Microwave,l+1.93f,b+.6f,0,Item.Food,0,1.02f);
                Add(Fixture.Table,x-1.92f,mid-1.63f);
                Add(Fixture.Chair,x-1.92f,mid-2.61f,180);
                Add(Fixture.FoodTin,x-1.92f,mid-1.63f,0,Item.Ration,1,.81f);
                Add(Fixture.Bin,r-1.23f,b+.78f,90,Item.Parts,1+id%2);
            }
            if(home)
            {
                Add(Fixture.Sofa,r-.82f,mid-1.94f,-90);
                Add(Fixture.TV,r-2.41f,b+.48f,0);
                Add(Fixture.Drawer,r-2.41f,b+.48f,0,Item.Cell,3);
                items[items.Count-2].height=.84f;
                Add(Fixture.Lamp,r-.42f,mid-.51f);
                Add(Fixture.Bed,r-.86f,t-1.81f,-90);
                Add(Fixture.Drawer,r-2.05f,t-.58f,180,Item.Bandage,2);
                Add(Fixture.Clock,r-2.05f,t-.58f,180,Item.Food,0,.86f);
                Add(Fixture.Wardrobe,r-1.43f,mid+.67f,0,(Item)((int)Item.Coat+id%2),1);
                Add(Fixture.Case,r-2.94f,mid+.65f,0,id%2==0?Item.Boots:Item.Jeans,1);
                Add(Fixture.Medicine,l+.61f,t-1.03f,90,Item.Antiseptic,2);
                Add(Fixture.Mirror,l+.22f,t-1.04f,90,Item.Food,0,1.22f);
                Add(Fixture.Toilet,l+.55f,t-2.27f,90);
                Add(id%2==0?Fixture.Shower:Fixture.Bath,l+2.32f,t-.69f);
                Add(Fixture.Laundry,l+1.02f,mid+.71f,0,Item.Cloth,3);
                if(w>5)
                {
                    Add(Fixture.Washer,l+2.24f,mid+.72f,0);
                    Add(Fixture.Desk,x+1.71f,t-.66f,180,Item.Journal,1);
                    Add(Fixture.Computer,x+1.71f,t-.66f,180,Item.Food,0,.85f);
                    Add(Fixture.Bookcase,r-3.49f,mid- .54f,180,Item.Journal,3);
                }
                else
                {
                    Add(Fixture.Drawer,r-2.14f,mid-.59f,180,Item.Torch,1);
                    Add(Fixture.Radio,r-2.14f,mid-.59f,180,Item.Radio,0,.83f);
                }
                if(plan==Plan.Family)
                {
                    Add(Fixture.Freezer,l+.56f,b+5,90,Item.Ration,3);
                    Add(Fixture.Workbench,l+.68f,mid+2.09f,90);
                }
                Add(Fixture.Case,l+2.86f,t-1.85f,90,id%2==0?Item.Water:Item.Food,2);
            }
            else if(garage)
            {
                Add(Fixture.Workbench,l+.66f,b+2,90);
                Add(Fixture.Tools,l+.66f,b+2,90,id%2==0?Item.Hammer:Item.Axe,1,1);
                Add(Fixture.Generator,l+.82f,t-1.56f,90);
                Add(Fixture.Fuel,l+2.12f,t-.71f,0,Item.Fuel,3);
                Add(Fixture.Box,r-1.34f,t-1.12f,0,main,4);
                for(int i=-1;i<=1;i++) Add(Fixture.Box,x+i*2.38f,mid,0,i==0?Item.Parts:i<0?Item.Spear:Item.Wood,3);
                Add(Fixture.Case,r-.88f,b+2.69f,-90,Item.Rucksack,1);
                for(int i=0;i<3;i++)Add(Fixture.Box,l+.72f+i*1.08f,b+.69f,180,County.Stock(i+id),1);
                Add(Fixture.Bookcase,r-.59f,mid+2.34f,-90,Item.Parts,3);
                Add(Fixture.Drawer,l+.63f,mid+1,90,Item.Cell,3);
                Add(Fixture.Bin,r-1.18f,b+.82f,90,Item.Cloth,2);
                Add(Fixture.Cupboard,r-2.46f,b+.62f,0,Item.Fuel,2);
            }
            else if(service)
            {
                Add(Fixture.Freezer,l+.63f,t-1.28f,90,Item.Ration,4);
                Add(Fixture.Drawer,r-.54f,t-1.37f,-90,Item.Knife,1);
                if(name=="Tailor")Add(Fixture.Wardrobe,r-.62f,mid-1.5f,-90,Item.Coat,1);
                if(name=="Hardware store")Add(Fixture.Workbench,r-.66f,mid-1.6f,-90);
                for(int j=0;j<2;j++)
                {
                    float a=x+(j==0?-2.23f:2.23f);
                    Add(plan==Plan.Shop?Fixture.Cupboard:Fixture.Table,a,mid+1.73f,0,main,4);
                    Add(plan==Plan.Shop?Fixture.Box:Fixture.Chair,a,mid+.64f,180,County.Stock(id+j),1);
                }
                Add(Fixture.Radio,r-.55f,t-1.37f,0,Item.Radio,0,.81f);
                Add(Fixture.Bin,l+1.18f,t-.78f,0,Item.Parts,2);
                Add(Fixture.Case,r-1.72f,b+1.05f,-90,Item.Water,2);
            }
            else
            {
                Add(Fixture.Desk,l+.72f,b+2,90,main,3);
                Add(Fixture.Phone,l+.72f,b+2,90,Item.Food,0,.85f);
                Add(Fixture.Chair,l+1.67f,b+2,-90);
                Add(Fixture.Bookcase,r-.58f,mid-1.21f,-90,Item.Journal,3);
                Add(Fixture.Box,r-1.23f,b+.68f,0,County.Stock(id),3);
                if(zone==1)
                {
                    Add(Fixture.Table,x-1.82f,mid-1.59f);
                    Add(Fixture.Chair,x-1.82f,mid-2.6f,180);
                    Add(Fixture.Bookcase,l+.59f,t-2.25f,90,name=="Police station"?Item.Ammo:Item.Journal,4);
                }
                if(zone==2) Add(Fixture.Tools,l+.63f,mid-1.02f,90,Item.Hammer,1);
                Add(Fixture.Drawer,r-.91f,t-.62f,180,Item.Cell,3);
                Add(Fixture.Radio,r-.91f,t-.62f,180,Item.Radio,0,.83f);
                Add(Fixture.Drawer,l+1.06f,t-.62f,180,main,3);
                if(plan==Plan.Ward)
                {
                    Add(Fixture.Medicine,r-2.4f,t-.67f,0,Item.Kit,2);
                    Add(Fixture.Bed,l+1.54f,mid+1.56f);
                    Add(Fixture.Sink,r-.58f,mid+1.14f,-90,Item.Water,4);
                }
                else
                {
                    Add(Fixture.Computer,l+1.06f,t-.62f,180,Item.Food,0,.84f);
                    Add(Fixture.Case,r-1.54f,mid+1,0,zone==8?Item.Spear:Item.Belt,1);
                }
                Add(Fixture.Cupboard,l+2.18f,b+.62f,0,main,2);
                Add(Fixture.Bin,r-2.28f,b+.74f,90,Item.Cloth,2);
            }
        }
    }

    public static class County
    {
        public const int Edge=240;
        public static readonly int[] RoadsX={-210,-150,-96,-60,8,60,96,150,210};
        public static readonly int[] RoadsZ={-210,-186,-150,-95,-30,30,95,150,186,210};
        public static float StreetDistance(float x,float z)
        {
            float r=400;
            foreach(int lane in RoadsX)r=Math.Min(r,Math.Abs(x-lane));
            foreach(int lane in RoadsZ)r=Math.Min(r,Math.Abs(z-lane));
            return r;
        }
        public static Parcel Shelter()
        {
            var h=new Parcel{id=80,x=0,z=0,w=4,d=4,zone=4,name="Shelter",clue="The last tenant circled Mercy Hospital, northeast of here."};
            void Place(Fixture f,float x,float z,int yaw=0,Item loot=Item.Food,int qty=0,float y=0)
            {
                int id=8001+h.items.Count;
                h.items.Add(new Fitting{id=id,x=x,z=z,yaw=yaw,loot=loot,height=y,house=h,kind=f,state=new Change{id=id,stock=qty,on=f==Fixture.Panel}});
            }
            Place(Fixture.Fridge,-1.84f,-3.42f,0,Item.Food,3);
            Place(Fixture.Sink,-.63f,-3.42f,0,Item.Water,4);
            Place(Fixture.Cupboard,.61f,-3.42f,0,Item.Knife,1);
            Place(Fixture.Microwave,.61f,-3.42f,0,Item.Food,0,1.02f);
            Place(Fixture.Note,-1.41f,3.76f,0,Item.Journal,0,1.12f);
            Place(Fixture.Drawer,-1.36f,3.25f,180,Item.Cell,3);
            Place(Fixture.Table,1.73f,2.47f);
            Place(Fixture.Chair,2.79f,2.47f,-90);
            Place(Fixture.Lamp,3.48f,3.44f);
            Place(Fixture.Panel,-3.81f,-.35f,90,Item.Parts,0,.82f);
            Place(Fixture.Medicine,-3.52f,-1.18f,90,Item.Bandage,2);
            Place(Fixture.Wardrobe,-3.28f,-2.72f,90,Item.Coat,1);
            Place(Fixture.Box,1.15f,-3.38f,0,Item.Wood,2);
            Place(Fixture.Laundry,-3.32f,.62f,90,Item.Cloth,2);
            Place(Fixture.Case,2.95f,3.22f,180,Item.Boots,1);
            return h;
        }
        public static Parcel Clinic()
        {
            var h=new Parcel{id=88,x=16,z=0,w=3.55f,d=3.55f,zone=4,name="Clinic",plan=Plan.Ward,clue="The cabinets were emptied in a hurry. A red kit is still on the counter."};
            void Place(Fixture f,float x,float z,int yaw=0,Item loot=Item.Food,int qty=0,float y=0)
            {
                int id=8801+h.items.Count;
                h.items.Add(new Fitting{id=id,x=x,z=z,yaw=yaw,loot=loot,height=y,house=h,kind=f,state=new Change{id=id,stock=qty,on=f==Fixture.Panel}});
            }
            Place(Fixture.Panel,19.42f,-3.18f,0,Item.Parts,0,.82f);
            Place(Fixture.Medicine,18.72f,2.55f,-90,Item.Bandage,2);
            Place(Fixture.Cupboard,18.68f,-2.48f,-90,Item.Antiseptic,2);
            Place(Fixture.Drawer,12.55f,3.12f,180,Item.Cloth,2);
            Place(Fixture.Fridge,18.7f,-.85f,-90,Item.Water,2);
            Place(Fixture.Sink,18.68f,.72f,-90,Item.Water,3);
            Place(Fixture.Case,12.62f,-2.85f,90,Item.Kit,1);
            Place(Fixture.Bin,12.58f,1.55f,90,Item.Cloth,1);
            Place(Fixture.Note,15.15f,3.72f,0,Item.Journal,0,1.05f);
            return h;
        }
        static Parcel Downtown(int site)
        {
            var spot=Site.All[site];
            Plan plan=site==0||site==2||site==6?Plan.Garage:site==1?Plan.Shop:site==4?Plan.Office:Plan.Cabin;
            var h=new Parcel{id=81+site,x=spot.x,z=spot.z,w=3.62f,d=3.62f,zone=4,name=spot.name,plan=plan,clue=spot.note};
            float l=h.x-h.w,r=h.x+h.w,b=h.z-h.d,t=h.z+h.d;
            void Wall(float a,float c,float sx,float sz)=>h.walls.Add(new Block(a,c,sx,sz));
            Wall(l,h.z,.2f,h.d*2); Wall(r,h.z,.2f,h.d*2);
            foreach(int side in new[]{-1,1})
            {
                Wall(h.x+side*(h.w+1)*.5f,b,h.w-1,.2f);
                Wall(h.x+side*(h.w+.78f)*.5f,t,h.w-.78f,.2f);
            }
            void Add(Fixture f,float a,float c,int yaw=0,Item loot=Item.Food,int qty=0,float y=0)
            {
                var o=new Fitting{id=h.id*100+h.items.Count+1,house=h,kind=f,x=a,z=c,yaw=yaw,loot=loot,height=y};
                o.state=new Change{id=o.id,stock=qty,on=f==Fixture.Panel};
                h.items.Add(o);
            }
            Add(Fixture.Door,h.x,b);Add(Fixture.Window,h.x,t);
            Add(Fixture.Curtain,h.x,t-.16f,0,Item.Cloth,0,1);
            Add(Fixture.Panel,r-.24f,b+1.35f,-90,Item.Parts,0,1);
            Add(Fixture.Note,l+.21f,b+1,90,Item.Journal,0,.86f);
            switch(site)
            {
                case 0:
                    Add(Fixture.Box,l+.72f,b+1.15f,90,Item.Wood,2);
                    Add(Fixture.Box,l+.72f,b+2.45f,90,Item.Wood,2);
                    Add(Fixture.Box,r-.78f,b+1.2f,-90,Item.Parts,2);
                    Add(Fixture.Tools,r-.7f,t-1.35f,-90,Item.Axe,1,1);
                    Add(Fixture.Workbench,l+.7f,t-1.55f,90);
                    Add(Fixture.Cupboard,r-2.15f,t-.62f,180,Item.Wood,2);
                    Add(Fixture.Drawer,l+2.05f,t-.62f,180,Item.Cloth,2);
                    Add(Fixture.Bin,r-1.15f,b+.78f,90,Item.Parts,1);
                    Add(Fixture.Case,h.x+.15f,h.z+.35f,0,Item.Hammer,1);
                    break;
                case 1:
                    Add(Fixture.Fridge,l+.58f,b+1.35f,90,Item.Food,3);
                    Add(Fixture.Cupboard,l+.58f,b+2.7f,90,Item.Food,2);
                    Add(Fixture.Freezer,l+.58f,t-1.2f,90,Item.Ration,2);
                    Add(Fixture.Box,r-.78f,b+1.2f,-90,Item.Water,3);
                    Add(Fixture.Drawer,r-2.05f,t-.62f,180,Item.Cloth,2);
                    Add(Fixture.Cupboard,h.x+.2f,t-.62f,180,Item.Water,2);
                    Add(Fixture.Bin,r-1.15f,b+.78f,90,Item.Parts,1);
                    Add(Fixture.Table,h.x-1.55f,h.z-.35f);
                    Add(Fixture.FoodTin,h.x-1.55f,h.z-.35f,0,Item.Ration,1,.81f);
                    Add(Fixture.Case,r-.82f,t-1.55f,-90,Item.Torch,1);
                    break;
                case 2:
                    Add(Fixture.Box,r-.78f,b+1.25f,-90,Item.Cloth,2);
                    Add(Fixture.Cupboard,r-2.1f,t-.62f,180,Item.Parts,3);
                    Add(Fixture.Bin,r-1.15f,b+.78f,90,Item.Parts,1);
                    Add(Fixture.Tools,r-.7f,t-1.4f,-90,Item.Hammer,1,1);
                    Add(Fixture.Box,l+.72f,b+1.2f,90,Item.Ammo,5);
                    Add(Fixture.Drawer,l+.7f,b+2.55f,90,Item.Ammo,5);
                    Add(Fixture.Case,h.x+.1f,h.z+.2f,0,Item.Fuel,1);
                    Add(Fixture.Workbench,l+.7f,t-1.55f,90);
                    break;
                case 3:
                    Add(Fixture.Box,l+.72f,b+1.2f,90,Item.Herbs,3);
                    Add(Fixture.Laundry,l+.78f,b+2.55f,90,Item.Cloth,2);
                    Add(Fixture.Cupboard,r-2.1f,t-.62f,180,Item.Herbs,2);
                    Add(Fixture.Box,r-.78f,b+1.25f,-90,Item.Water,2);
                    Add(Fixture.Drawer,l+2.05f,t-.62f,180,Item.Food,2);
                    Add(Fixture.Case,h.x+.1f,h.z+.15f,0,Item.Cloth,1);
                    Add(Fixture.Bin,r-1.15f,b+.78f,90,Item.Cloth,1);
                    Add(Fixture.Sink,r-.62f,t-1.55f,-90,Item.Water,3);
                    break;
                case 4:
                    Add(Fixture.Desk,l+.74f,b+1.85f,90,Item.Radio,1);
                    Add(Fixture.Drawer,l+.72f,b+3.15f,90,Item.Parts,2);
                    Add(Fixture.Box,r-.78f,b+1.25f,-90,Item.Ammo,5);
                    Add(Fixture.Case,r-.82f,t-1.5f,-90,Item.Wood,1);
                    Add(Fixture.Bookcase,r-.58f,h.z+.15f,-90,Item.Journal,1);
                    Add(Fixture.Cupboard,l+2.15f,t-.62f,180,Item.Cell,1);
                    Add(Fixture.Radio,r-2.05f,t-.62f,180,Item.Radio,0,.83f);
                    Add(Fixture.Bin,r-1.15f,b+.78f,90,Item.Parts,1);
                    break;
                case 5:
                    Add(Fixture.Fridge,l+.58f,b+1.35f,90,Item.Food,2);
                    Add(Fixture.Sink,l+.58f,b+2.7f,90,Item.Water,3);
                    Add(Fixture.Tools,r-.7f,t-1.4f,-90,Item.Axe,1,1);
                    Add(Fixture.Drawer,r-2.05f,t-.62f,180,Item.Bandage,2);
                    Add(Fixture.Box,r-.78f,b+1.2f,-90,Item.Wood,3);
                    Add(Fixture.Wardrobe,l+2.15f,t-.7f,180,Item.Coat,1);
                    Add(Fixture.Cupboard,h.x+.15f,t-.62f,180,Item.Water,2);
                    Add(Fixture.Medicine,l+.58f,t-1.2f,90,Item.Antiseptic,1);
                    Add(Fixture.Bin,r-1.15f,b+.78f,90,Item.Cloth,1);
                    break;
                default:
                    Add(Fixture.Box,l+.72f,b+1.2f,90,Item.Parts,3);
                    Add(Fixture.Sink,l+.58f,t-1.35f,90,Item.Water,4);
                    Add(Fixture.Tools,r-.7f,t-1.4f,-90,Item.Hammer,1,1);
                    Add(Fixture.Cupboard,r-2.1f,t-.62f,180,Item.Water,2);
                    Add(Fixture.Drawer,l+2.05f,t-.62f,180,Item.Cell,2);
                    Add(Fixture.Fuel,r-.82f,b+1.25f,-90,Item.Fuel,2);
                    Add(Fixture.Bin,r-1.15f,b+.78f,90,Item.Parts,1);
                    Add(Fixture.Generator,l+.82f,h.z+.2f,90);
                    break;
            }
            return h;
        }
        public static readonly string[] Names={"Briar farms","Civic square","Red cordon","Ash terraces","Greywood","Market row","Sawtooth works","Willow park","Mercy heights"};
        public static readonly Item[] Supply={Item.Herbs,Item.Journal,Item.Ammo,Item.Cloth,Item.Wood,Item.Food,Item.Parts,Item.Knife,Item.Bandage};
        public static readonly int[] Density={2,5,10,3,0,6,7,4,6};
        public static int Zone(float x,float z)=> (x< -30?0:x>30?2:1)+3*(z< -30?0:z>30?2:1);
        public static Item Stock(int i)=>new[]{Item.Helmet,Item.Torch,Item.Cell,Item.Fuel,Item.Hammer,Item.Radio,Item.Rucksack,Item.Belt}[i%8];
        static readonly string[] Places={
            "Ash barn|Logger cabin|Ranger camp|Orchard house|Windmill tools|Hidden still",
            "Police station|St Mark's church|Town hall|Pine school|Library|Community hall",
            "Checkpoint C|East quarantine|Field laboratory|Evacuation hall|Guard post|Signal depot",
            "Dale apartment|Linden flat|Oak townhouse|Grey garage|Fern terrace|Larch house",
            "",
            "Supermarket|Gas station|Hardware store|Corner deli|Lake diner|Tailor",
            "Foundry|Cold storage|Tool workshop|Dispatch office|Freight depot|Machine shop",
            "Garden bungalow|Mill cottage|Ivy house|Walnut villa|Hillside home|Coach garage",
            "Mercy hospital|Dispensary|West clinic|Pharmacy|Emergency ward|Medical stores"};
        static readonly string[] Plans={"GHHCGH","JJJJJJ","GIIJJG","DDBKAC","","EHGEEE","HHGJHG","AABCAK","IJEIII"};
        // Street.fbx spans 2.50 m of asphalt and 1.40 m of curb and sidewalk per side.
        public const float StreetHalfWidth=3.9f;
        // Hand-placed setbacks from the original save coordinates. Keep the same
        // IDs and room-local geometry, including upper floors and courtyards.
        internal static (float x,float z) Setback(int id)=>id switch
        {
            5=>(-2.0f,0.0f),
            8=>(5.0f,-7.0f),
            10=>(2.6f,6.0f),
            12=>(1.0f,1.0f),
            41=>(-2.0f,0.0f),
            44=>(5.0f,0.0f),
            46=>(5.0f,0.0f),
            48=>(1.0f,0.0f),
            64=>(0.0f,3.0f),
            65=>(0.0f,4.0f),
            69=>(0.0f,2.0f),
            70=>(0.0f,-5.0f),
            71=>(-14.0f,0.0f),
            72=>(0.0f,-11.0f),
            74=>(0.45f,0.0f),
            96=>(0.0f,2.0f),
            97=>(0.0f,2.0f),
            102=>(0.0f,-8.0f),
            103=>(0.0f,-8.0f),
            104=>(0.0f,8.0f),
            105=>(0.0f,8.0f),
            106=>(0.0f,-8.0f),
            107=>(0.0f,-8.0f),
            108=>(0.0f,8.0f),
            109=>(0.0f,8.0f),
            131=>(5.5f,0.0f),
            132=>(3.0f,0.0f),
            153=>(-1.3f,0.0f),
            154=>(-1.25f,0.0f),
            193=>(0.0f,2.0f),
            195=>(0.0f,-2.0f),
            300=>(0.0f,-6.0f),
            305=>(0.0f,5.0f),
            306=>(0.0f,-6.0f),
            311=>(0.0f,6.0f),
            320=>(0.0f,-6.0f),
            325=>(0.0f,5.0f),
            326=>(0.0f,-6.0f),
            331=>(0.0f,6.0f),
            _=>(0,0)
        };
        static void SetBack(Parcel lot)
        {
            var (dx,dz)=Setback(lot.id);
            // Foxglove also uses its center for authored wilderness encounters.
            if(lot.id==Foxglove.Hut || (dx==0 && dz==0))return;
            void Shift(List<Block> blocks)
            {
                for(int i=0;i<blocks.Count;i++)
                {
                    var b=blocks[i];
                    blocks[i]=new Block(b.x+dx,b.z+dz,b.w,b.d,b.movementOnly);
                }
            }
            for(var h=lot;h!=null;h=h.above)
            {
                h.x+=dx;h.z+=dz;
                Shift(h.walls);Shift(h.grounds);
                foreach(var f in h.items){f.x+=dx;f.z+=dz;}
            }
        }
        public static List<Parcel> Generate()
        {
            var all=new List<Parcel>();
            string[] stories={"A meal for two. Only one coat is missing.","A child marked the quiet route behind the sheds.","A list of names. One has been crossed out twice.","Packed in a hurry. The truck never came.","A calendar stops on the day of the sirens.","A note says to keep the lights off after dark."};
            for(int n=0;n<9;n++) if(n!=4)
            {
                string[] names=Places[n].Split('|');
                for(int j=0;j<6;j++)
                {
                    Plan plan=(Plan)(Plans[n][j]-'A');
                    if(n==0 && j>0 && j!=4) plan=j==3?Plan.Family:Plan.Cabin;
                    if(n==5) plan=j==4?Plan.Diner:j==1?Plan.Garage:Plan.Shop;
                    if(n==6) plan=j==3?Plan.Office:j==2?Plan.Garage:Plan.Depot;
                    if(n==8) plan=j==5?Plan.Depot:Plan.Ward;
                    var p=new Parcel{id=n*6+j+1,name=names[j],zone=n,plan=plan,clue=stories[(j+n)%6],
                        x=(n%3-1)*60+(j%2==0?-12:15)+(j/2-1)*2,z=(n/3-1)*60+(j/2-1)*18,
                        w=plan==Plan.Family||plan==Plan.Depot?6.6f:plan==Plan.Flat?4.16f:plan==Plan.Duplex?5.65f:4.94f,
                        d=plan==Plan.Family?6.6f:plan==Plan.Depot?5.72f:5.18f};
                    p.Populate();all.Add(p);
                }
            }
            for(int i=0;i<Site.All.Length;i++) all.Add(Downtown(i));
            all.Add(Clinic());
            all.AddRange(OuterRing());
            all.Add(Parcel.Residence(130,"Hazel cottage",29,42,Plan.Cottage));
            all.Add(Parcel.Residence(131,"Bell house",29,60,Plan.Family));
            all.Add(Parcel.Residence(132,"Hawthorn flats",29,78,Plan.Flat));
            NewStreets.Connect(all);
            all.Add(Parcel.CampusSite(Parcel.School,"Willow Academy",-27,-59,7.6f,7));
            all.Add(Parcel.CampusSite(Parcel.Prison,"Blackridge Prison",30.5f,-72,7.6f,7));
            all.Add(Parcel.CampusSite(Parcel.Mall,"Galleria Mall",31,3,9.6f,8));
            Parcel.AddLocalExpansion(all);Parcel.AddAirport(all);Parcel.AddZoo(all);Parcel.AddZooAnnex(all);
            Reedwater.AddCabin(all);Foxglove.Install(all);RailYard.Install(all);
            Parcel.AddMilitaryZone(all);
            Rainbreak.Install(all);
            DuskWatch.Install(all);
            foreach(var h in all){h.FitLandmark();SetBack(h);}
            return all;
        }
        static List<Parcel> OuterRing()
        {
            var all=new List<Parcel>();
            string[] names={
                "North pine cabin|Ridge water tower|Briar smokehouse|West logging spur",
                "North allotments|Chapel annex|Market warehouse|East school annex",
                "North checkpoint|Burned barracks|Radio bunker|East quarantine gate",
                "North terrace|West row houses|Ash playground|South terrace shops",
                "",
                "North cannery|West freight office|River warehouse|South truck stop",
                "North foundry yard|West scrap dock|Rail workshop|South tank farm",
                "North orchard|West fishing hut|Willow boathouse|South ranger cache",
                "North isolation|West ambulance bay|Mercy annex|South oxygen store"};
            string[] clues={"Boot prints stop at the tree line.","A ledger lists deliveries that never arrived.","Someone waited here after the sirens.","The road continues past the old county line."};
            for(int n=0;n<9;n++) if(n!=4)
            {
                string[] titles=names[n].Split('|');
                for(int j=0;j<4;j++)
                {
                    Plan plan=n==0||n==7?Plan.Cabin:n==5||n==6?Plan.Depot:n==8?Plan.Ward:n==2?Plan.Garage:n==1||n==3?Plan.Family:Plan.Cabin;
                    float cx=(n%3-1)*150, cz=(n/3-1)*150;
                    float x=cx+(j%2==0?-24:24), z=cz+(j<2?26:-26);
                    var p=new Parcel{id=90+all.Count,name=titles[j],zone=n,plan=plan,clue=clues[(j+n)%4],
                        x=x,z=z,w=plan==Plan.Family||plan==Plan.Depot?6.6f:4.94f,d=plan==Plan.Family?6.6f:plan==Plan.Depot?5.72f:5.18f};
                    p.Populate();all.Add(p);
                }
            }
            return all;
        }
    }
}
