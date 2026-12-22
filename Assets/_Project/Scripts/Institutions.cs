using System;
namespace Greywood
{
    public static class WillowPlaygroundAppearance
    {
        public const float BeamHeight=2.25f;
        public const int MaxSwingVertices=650,MaxPaintVertices=200;
        public static float PaintX(int i)=>i%2==0?0:.38f;
        public static float PaintZ(int i)=>2+i*.65f;
        // The exact pre-existing obstruction owns the fit. No change to
        // buildings, authored collision, route or interaction data.
        public static bool TrySwing(Parcel lot,out Block swing)
        {
            swing=default;
            if(lot==null||lot.id!=Parcel.School)return false;
            foreach(var b in lot.grounds)
                if(Math.Abs(b.x-lot.x+4)<.01f&&Math.Abs(b.z-lot.z-lot.d-4)<.01f&&b.w>3&&b.d>.9f)
                {swing=b;return true;}
            return false;
        }
    }
    public static class SchoolAppearance
    {
        public static bool Supports(Parcel h)=>h!=null&&h.Campus==Parcel.School;
        public static bool StudentDesk(Fitting f)=>f?.house!=null&&Supports(f.house)&&f.kind==Fixture.Desk&&f.label=="Student desk";
        public static bool StudentChair(Fitting f)=>f?.house!=null&&Supports(f.house)&&f.house.below!=null&&f.kind==Fixture.Chair&&
            f.house.items.Exists(d=>StudentDesk(d)&&Math.Abs(d.x-f.x)<.025f&&Math.Abs(d.z-f.z-.76f)<.025f);
        public static bool Library(Fitting f)=>f?.house?.id==Parcel.School&&f.kind==Fixture.Bookcase&&f.label=="Library";
        public static float DisplayYaw(Fitting f)=>StudentDesk(f)?180:StudentChair(f)?0:MedicalCampusAppearance.DisplayYaw(f);
    }
    public static class MallAppearance
    {
        public static bool Supports(Parcel h)=>h!=null&&h.Campus==Parcel.Mall;
        public static bool Electronics(Fitting f)=>f?.house?.id==Parcel.Mall&&f.kind==Fixture.Drawer&&f.label=="Electronics";
        public static bool Outfitters(Fitting f)=>f?.house?.id==Parcel.Mall&&f.kind==Fixture.Wardrobe&&f.label=="Outfitters";
        public static bool Housewares(Fitting f)=>f?.house?.id==Parcel.Mall+400&&f.kind==Fixture.Cupboard&&f.label=="Housewares";
        public static bool Receiving(Fitting f)=>f?.house?.id==Parcel.Mall+400&&f.kind==Fixture.Box&&f.label=="Receiving";
        public static float DisplayYaw(Fitting f)=>Electronics(f)||Outfitters(f)||Housewares(f)?180:SchoolAppearance.DisplayYaw(f);
    }
    public static class BlackridgeAppearance
    {
        public static bool Supports(Parcel h)=>h!=null&&h.Campus==Parcel.Prison;
        public static bool RestBed(Fitting f)=>f?.house!=null&&Supports(f.house)&&f.house.below!=null&&f.kind==Fixture.Bed;
        public static bool InfirmaryBed(Fitting f)=>f?.house?.id==Parcel.Prison&&f.kind==Fixture.Bed;
        public static bool IntakeDesk(Fitting f)=>f?.house?.id==Parcel.Prison&&f.kind==Fixture.Desk&&f.label=="Intake";
        public static bool InfirmaryCabinet(Fitting f)=>f?.house?.id==Parcel.Prison&&f.kind==Fixture.Medicine&&f.label=="Trauma kits";
    }
    public sealed partial class Parcel
    {
        public const int School=61,Prison=62,Mall=63;
        internal const string ClassFile="Principal's key file", GuardCard="Medic's access card", Lockdown="Lockdown console", Shutter="Shutter controls";
        public int Campus=>(below??this).id;
        public bool Institution=>Campus is School or Prison or Mall;
        public static Parcel CampusSite(int key,string title,float a,float b,float width,float depth)
        {
            var h=new Parcel{id=key,x=a,z=b,w=width,d=depth,zone=County.Zone(a,b),name=title,plan=Plan.Office};
            h.above=new Parcel{id=key+400,x=a,z=b,w=width,d=depth,zone=h.zone,plan=Plan.Office,below=h,
                name=title+(key==School?" • Classrooms":key==Prison?" • Detention":" • Gallery")};
            h.BuildWing();h.above.BuildWing();h.Courtyard();return h;
        }
        public string Wing(int room)
        {
            int i=room+(below==null?0:3);
            return Campus switch {
                School=>new[]{"Assembly hall • Library","Principal's office","Cafeteria","Science • Computer lab","Class 2B","Gym"}[i],
                Prison=>new[]{"Reception • Checkpoint","Surveillance","Infirmary","Guard station","Cell A","Cell B"}[i],
                _=>new[]{"Atrium • Food court","Electronics","Outfitters","Food gallery","Security office","Department store"}[i]};
        }
        // North of each entrance, outside the interior visibility mask.
        public readonly System.Collections.Generic.List<Block> grounds=new();
        void Courtyard()
        {
            void Barrier(float a,float b,float width,float depth)=>grounds.Add(new Block(x+a,z+d+b,width,depth));
            if(id==Mall)
            {
                foreach(int side in new[]{-1,1})
                {
                    Barrier(5*side,4,2,4.2f);
                    Barrier(7*side,1,.37f,.37f);
                    Barrier(7*side,7,.37f,.37f);
                }
                return;
            }
            foreach(int s in new[]{-1,1})
            {
                Barrier(s*4.5f,8,6,.14f);
                Barrier(s*7.5f,4,.14f,8);
            }
            if(id==School)
            {
                Barrier(-4,4,3.4f,1.5f);
                Barrier(4,4,1.8f,.65f);
            }
            else foreach(int side in new[]{-1,1})Barrier(side*5,4,.26f,.26f);
        }
        void BuildWing()
        {
            bool upper=below!=null;
            float split=Divider-z, rear=(split+d)/2;
            void Wall(float a,float b,float width,float depth)=>walls.Add(new Block(x+a,z+b,width,depth));
            Fitting Put(Fixture k,float a,float b,string label=null,Item loot=Item.Food,int qty=0,float height=0,int yaw=0)
            {var o=Install(k,a,b,yaw,loot,qty,height);o.label=label;return o;}
            void Station(float a,float b,string label)
            {
                Put(Fixture.Desk,a,b,null,Item.Journal,1);
                Put(Fixture.Computer,a,b,label,height:.86f);
                Put(Fixture.Chair,a,b-1,null,yaw:180);
            }
            Wall(0,d,w*2,.2f);Wall(0,rear,.2f,d-split);
            if(upper)Wall(0,-d,w*2,.2f);else Put(Fixture.Door,0,-d);
            foreach(int s in new[]{-1,1})
            {
                Wall(s*w,0,.2f,2*d);
                if(!upper)Wall(s*(w+1)/2,-d,w-1,.2f);
                float span=w/2-1;
                Wall(s*span/2,split,span,.2f);Wall(s*(w-span/2),split,span,.2f);
                var door=Put(Fixture.InnerDoor,s*w/2,split,Wing(s<0?1:2));
                door.state.locked=upper && (Campus==School?s<0:Campus==Prison) || !upper && Campus==Mall && s>0;
                if(door.state.locked)door.label=Campus==School?"Class 2B barricade":Campus==Mall?"Outfitters shutter":door.label+" gate";
                Put(Fixture.Lamp,s*(w-.52f),split-.66f);
            }
            Put(Fixture.Stairs,w-1.6f,upper?split-1.13f:1.06f-d,Campus==Mall?(upper?"Down escalator":"Up escalator"):null);
            Put(Fixture.Note,-w+.19f,-d+1.3f,upper?(Campus==Mall?Expedition.MaintenanceTrainingNote:Campus==School?Expedition.SchoolTrainingNote:"Shift log"):"Entry register",height:1.2f,yaw:90);
            Put(Fixture.Panel,w-.19f,-d+1.5f,"East breaker",height:1.25f,yaw:-90).state.on=Campus==School;
            clue=Campus switch{
                School=>"Final roll call • Class 2B is barricaded. The key is in the principal's file downstairs.",
                Prison=>"Lockdown • Read the infirmary pass. Restore east power and use surveillance downstairs.",
                _=>"Staff trapped at Outfitters • Switch on the upstairs breaker and reset security in the west office."};
            if(Campus==School)
            {
                if(!upper)
                {
                    Station(-4,d-1.15f,"Attendance records");
                    Put(Fixture.Note,-w+.2f,rear,ClassFile,height:1,yaw:90);
                    Put(Fixture.Case,-1.2f,d-1,"Lost property",Item.Rucksack,1);
                    for(int i=0;i<3;i++)Put(Fixture.Bookcase,-w+.6f,-d+3+i*1.4f,"Library",Item.Journal,2,0,90);
                    Put(Fixture.Toilet,-w+.58f,d-1);
                    Put(Fixture.Fridge,w-.62f,rear,"Lunch kitchen",Item.Food,4,0,-90);
                    Put(Fixture.Oven,w-.62f,d-1);
                    Put(Fixture.Sink,1.2f,d-.7f,null,Item.Water,3);
                    for(int i=0;i<3;i++)Put(Fixture.Table,2+i*1.65f,rear,null,Item.Ration,1);
                }
                else
                {
                    for(int i=0;i<3;i++)Station(-w+1.1f+i*2,-2,"Lab terminal");
                    Put(Fixture.Sink,-w+.7f,-d+1.9f,"Lab sink",Item.Water,2);
                    Put(Fixture.Medicine,2,-d+.7f,"First aid",Item.Bandage,2);
                    for(int i=0;i<3;i++)for(int j=0;j<2;j++)
                    {
                        float a=-w+1.5f+i*2,b=split+2.3f+j*2.12f;
                        Put(Fixture.Desk,a,b,"Student desk",i==1?Item.Cloth:Item.Journal,1);
                        Put(Fixture.Chair,a,b-.76f,null,yaw:180);
                    }
                    Put(Fixture.Wardrobe,w-.7f,d-1,"Gym locker",Item.Boots,1);
                    Put(Fixture.Box,1.2f,d-1,"Equipment",Item.Hammer,1);
                }
            }
            else if(Campus==Prison)
            {
                if(!upper)
                {
                    Station(-w/2,d-1.1f,Lockdown);
                    Put(Fixture.Tools,-w+.6f,rear,"Guard locker",Item.Hammer,1);
                    Put(Fixture.Note,w-.22f,rear,GuardCard,height:1.12f,yaw:-90);
                    Put(Fixture.Bed,2,d-1);
                    Put(Fixture.Medicine,w-1,d-1,"Trauma kits",Item.Kit,2);
                    Put(Fixture.Desk,-2,-3,"Intake",Item.Cell,2);
                    Put(Fixture.Fridge,-w+.62f,-2,"Mess hall",Item.Food,2);
                    Put(Fixture.Table,-w+2.5f,-2);
                }
                else
                {
                    Station(-3,-2,"Camera feed");
                    Put(Fixture.Case,-w+.8f,-3,"Armory",Item.Ammo,5);
                    foreach(int s in new[]{-1,1})
                    {
                        Put(Fixture.Bed,s*(w-1.65f),d-.86f);
                        Put(Fixture.Toilet,s*1.05f,d-.8f);
                        Put(Fixture.Box,s*(w-.8f),split+1.16f,"Contraband",s<0?Item.Knife:Item.Ammo,2);
                    }
                }
            }
            else if(upper)
            {
                Station(-w/2,d-1.12f,Shutter);
                Put(Fixture.Radio,-w+.83f,rear,"Security radio",Item.Radio,1);
                Put(Fixture.Tools,-1.2f,d-1,"Service cage",Item.Parts,4);
                for(int i=0;i<4;i++)Put(Fixture.Cupboard,1.4f+2*i,d-1,"Housewares",County.Stock(i+3),1);
                for(int i=0;i<3;i++)Put(Fixture.Box,1.4f+3*i,rear,"Receiving",Item.Cloth,2);
                Put(Fixture.Oven,-w+.64f,-2);
                Put(Fixture.Freezer,-w+.64f,-4,"Restaurant",Item.Ration,3);
                Put(Fixture.Sink,-w+.64f,-6,null,Item.Water,4);
                for(int i=0;i<3;i++)Put(Fixture.Table,-6+i*3,-4,null,Item.Food,1);
            }
            else
            {
                for(int i=0;i<4;i++)
                {
                    Put(Fixture.Wardrobe,1.6f+2*i,d-.78f,"Outfitters",i==1?Item.Belt:Item.Coat,1);
                    Put(Fixture.Drawer,-1.6f-2*i,d-.78f,"Electronics",i==1?Item.Torch:Item.Cell,2);
                }
                Put(Fixture.Case,1.3f,rear,"Travel goods",Item.Rucksack,1);
                Put(Fixture.Box,-w+.8f,rear,"Returns",Item.Parts,3);
                for(int i=0;i<3;i++)
                {
                    Put(Fixture.Table,-w+2+2*i,-4,null,Item.Food,1);
                    Put(Fixture.Chair,-w+2+2*i,-5);
                }
                Put(Fixture.Fridge,-w+.65f,-2,"Juice bar",Item.Water,4);
                Put(Fixture.Desk,3,-3,"Information",Item.Journal,1);
            }
            // Append only: preserve fitting IDs in old saves.
            if(Campus==Prison && upper)
            {
                Put(Fixture.Case,-w+.8f,-5.05f,"Rifle ammunition",Item.RifleAmmo,8);
                Put(Fixture.Box,-w+2.15f,-4.7f,"Emergency signal charges",Item.SignalCharge,2);
            }
        }
    }
    public sealed partial class Expedition
    {
        public bool classKey,guardPass,lockdownOverride,shutterOverride;
        bool ReadCampus(Fitting o)
        {
            var h=o.house;
            if(h==null || !h.Institution || o.kind is not (Fixture.Note or Fixture.Computer))return false;
            string text=h.clue;
            if(o.kind==Fixture.Note && h.id==Parcel.School && o.label==Parcel.ClassFile)
            {
                classKey=true;text="Class 2B key • Bring water upstairs. Someone is still inside.";
            }
            if(o.kind==Fixture.Note && h.id==Parcel.Prison && o.label==Parcel.GuardCard)
            {
                guardPass=true;text="Access card acquired • Use the west surveillance console.";
            }
            bool lockdown=h.id==Parcel.Prison && o.label==Parcel.Lockdown;
            bool shutter=h.id==Parcel.Mall+400 && o.label==Parcel.Shutter;
            if(o.kind==Fixture.Computer && (lockdown || shutter))
            {
                if(!h.Power)text="No power • Switch on the east breaker on this floor";
                else if(lockdown && !guardPass)text="Access denied • Check the infirmary for a staff card";
                else
                {
                    if(!(lockdown?lockdownOverride:shutterOverride))Noise(o.X,o.Z,16,"interference");
                    if(lockdown)lockdownOverride=true;else shutterOverride=true;
                    text=lockdown?"Override active • Release cells upstairs. Movement in B.":"Shutter reset • Open Outfitters downstairs";
                }
            }
            Tell(text);LogEntry(text);return true;
        }
        void CampusGate(Fitting o)
        {
            int key=o.house.Campus;
            string blocked=key switch
            {
                Parcel.School when !classKey=>"Find the principal's key file downstairs.",
                Parcel.Prison when !o.house.below.Power=>"Power is off • Use the east breaker downstairs.",
                Parcel.Prison when !lockdownOverride=>"Authorize release at the surveillance console downstairs.",
                Parcel.Mall when !o.house.above.Power=>"Power is off • Use the east breaker upstairs.",
                Parcel.Mall when !shutterOverride=>"Reset the shutter controls in the upstairs security office.",
                _=>null
            };
            if(blocked!=null){Tell(blocked);return;}
            o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
            string msg=key==Parcel.School?"Classroom open • Check behind the desks":key==Parcel.Prison?"Cell released • Alarm active":"Shutter raised • Check on the staff";
            Noise(o.X,o.Z,key==Parcel.School?8:30,key==Parcel.School?"door":"alarm");Tell(msg);LogEntry(msg);
        }
    }
}
