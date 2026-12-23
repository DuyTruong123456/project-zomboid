using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Parcel
    {
        public Parcel above,below;
        public int Level=>below==null?0:id;
        public bool Suite=>id>=130 && (plan==Plan.Family || plan==Plan.Cottage || plan==Plan.Flat);
        public float Divider=>id==AirportCabin?z+4.65f:id==Market?z+2.71f:Suite?z+.35f:z+(id%3-1)*.53f;
        public bool Split=>!MilitarySite&&(LocalExpansion || id is AirportTerminal or AirportCabin or Zoo or ZooAnnex || id==FireTower || PoliceStation || Institution || id==Market || Suite || (zone!=4 && (plan<=Plan.Flat || plan is Plan.Cabin or Plan.Ward or Plan.Office)));
        public int Room(float a,float b)=>!Split || b<Divider?0:(Suite || w>5) && a>x?2:1;
        public string RoomName(int i)=>MilitarySite?MilitaryRoomName:id==Cinema?(i==0?"Concessions":"Auditorium"):id==Crypt?(i==0?"Stone passage":"Memorial vault"):
            id==AirportCargo?(i==0?"Cargo hall":i==1?"Cold store":"Repair bay"):id==AirportCabin?(i==0?"Passenger cabin":"Cockpit"):id==Zoo?(i==0?"Keeper office":i==1?"Wolf quarantine":"Water habitat"):
            id==FireTower?(i==0?"Training landing":"Dormitory and equipment"):id==PoliceFloor?(i==0?"Detention control":i==1?"Holding":"Evidence and armory"):id==Police?(i==0?"Reception":i==1?"Detective records":"Dispatch records"):Institution?Wing(i):id==Mercy?(i==0?"Admissions":"Emergency ward"):id==WardFloor?(i==0?"Surgery":"ICU • Pharmacy"):id==Market?(i==0?"Market":"Cold store"):i==0?(below!=null?"Landing":Suite?"Front room":"Entry"):plan==Plan.Flat?(i==1?"Unit A":"Unit B"):i==1?"West room":"East room";
        public bool Sight(float a,float b,float u,float v)
        {
            bool Hit(Block o)
            {
                float dx=u-a,dz=v-b;
                if(o.w>o.d)
                {
                    if(Math.Abs(dz)<.0001f)return false;
                    float t=(o.z-b)/dz;
                    return t>0 && t<1 && Math.Abs(a+t*dx-o.x)<o.w*.5f;
                }
                if(Math.Abs(dx)<.0001f)return false;
                float k=(o.x-a)/dx;
                return k>0 && k<1 && Math.Abs(b+k*dz-o.z)<o.d*.5f;
            }
            foreach(var wall in walls)if(Hit(wall))return false;
            foreach(var o in items)if(o.Passage && o.Solid && Hit(o.Bounds))return false;
            return true;
        }
        public static Parcel Residence(int key,string title,float x,float z,Plan plan,bool upper=false)
        {
            bool flat=plan==Plan.Flat;
            var h=new Parcel{id=key,name=title,x=x,z=z,zone=County.Zone(x,z),plan=plan,
                w=flat?6.45f:plan==Plan.Cottage?4.85f:5.86f,d=flat?6.6f:5.65f,
                clue=upper?"A trail of muddy prints ends beside the bed.":flat?"The caretaker left two keys. Both are marked B.":"The lights went out while dinner was on."};
            float l=x-h.w,r=x+h.w,b=z-h.d,t=z+h.d,m=h.Divider;
            void Wall(float a,float c,float w,float d)=>h.walls.Add(new Block(a,c,w,d));
            void Add(Fixture f,float a,float c,int yaw=0,Item loot=Item.Food,int amount=0,float y=0)
            {
                int id=key*100+h.items.Count+1;
                h.items.Add(new Fitting{id=id,x=a,z=c,height=y,yaw=yaw,kind=f,house=h,loot=loot,
                    state=new Change{id=id,stock=amount,on=f==Fixture.Panel && key%4!=0}});
            }
            Wall(l,z,.2f,h.d*2);Wall(r,z,.2f,h.d*2);
            if(!upper){Add(Fixture.Door,x,b);Add(Fixture.Window,x,t);Add(Fixture.Curtain,x,t-.18f,0,Item.Cloth,0,1);}
            else {Wall(x,b,h.w*2,.2f);Wall(x,t,h.w*2,.2f);}
            foreach(int side in new[]{-1,1})
            {
                if(!upper){Wall(x+side*(h.w+1)/2,b,h.w-1,.2f);Wall(x+side*(h.w+.78f)/2,t,h.w-.78f,.2f);}
                float offset=h.w*.5f+((key%3)-1)*.36f;
                Wall(x+side*(offset-1)*.5f,m,offset-1,.18f);
                Wall(x+side*(h.w+offset+1)*.5f,m,h.w-offset-1,.18f);
                Add(Fixture.InnerDoor,x+side*offset,m);
            }
            // Leave the rear window accessible from the west room.
            Wall(x,m+(t-m-1.45f)*.5f,.18f,t-m-1.45f);
            Wall(x+.6f,t-.725f,.18f,1.45f);
            Wall(x+.3f,t-1.45f,.6f,.18f);
            Add(Fixture.Panel,l+.18f,b+.82f,90,Item.Parts,0,1.17f);
            Add(Fixture.Lamp,l+1.38f,m-.63f);
            Add(Fixture.Note,l+.2f,b+1.8f,90,Item.Journal,0,1.22f);
            if(upper)
            {
                Add(Fixture.Bookcase,l+.55f,b+2.3f,90,Item.Journal,2);
                Add(Fixture.Desk,x-1.66f,b+.67f,0,Item.Cell,2);
                Add(Fixture.Radio,x-1.66f,b+.67f,0,Item.Radio,0,.86f);
                Add(Fixture.Chair,x-1.66f,b+1.62f,180);
            }
            else
            {
                Add(Fixture.Fridge,l+.62f,b+1.43f,90,Item.Food,2);
                Add(Fixture.Sink,l+.62f,b+2.76f,90,Item.Water,3);
                Add(Fixture.Oven,l+.62f,b+3.95f,90);
                Add(Fixture.Cupboard,l+1.96f,b+.61f,0,Item.Knife,1);
                Add(Fixture.Table,x-1.89f,m-1.89f);
                Add(Fixture.Chair,x-1.89f,m-2.86f,180);
                Add(Fixture.FoodTin,x-1.89f,m-1.89f,0,Item.Ration,1,.81f);
            }
            Add(Fixture.Sofa,x+1.28f,m-1.84f,-90);
            Add(Fixture.Bed,l+.86f,t-1.6f,-90);
            Add(Fixture.Drawer,l+2.14f,t-.59f,180,Item.Bandage,2);
            Add(Fixture.Wardrobe,x-.78f,m+1.16f,-90,Item.Coat,1);
            Add(Fixture.Lamp,l+.5f,m+.75f);
            if(flat || upper && key%2==0)
            {
                Add(Fixture.Bed,r-.89f,t-1.76f,-90);
                Add(Fixture.Desk,r-2.39f,t-.62f,180,Item.Journal,1);
                Add(Fixture.Case,x+1.1f,m+1.2f,0,Item.Rucksack,1);
                if(flat)Add(Fixture.Fridge,r-.54f,m+1.15f,-90,Item.Water,2);
            }
            else
            {
                Add(Fixture.Shower,r-.85f,t-.9f);
                Add(Fixture.Medicine,r-.54f,m+1.34f,-90,Item.Antiseptic,2);
                Add(Fixture.Toilet,x+1.45f,t-.83f,180);
                Add(Fixture.Sink,r-2.31f,t-.62f,180,Item.Water,2);
            }
            if(plan!=Plan.Cottage)
            {
                Add(Fixture.Stairs,r-1,upper?m-1.13f:b+1.06f);
                if(!upper)
                {
                    h.above=Residence(key+400,title+" • upstairs",x,z,plan,true);
                    h.above.below=h;
                }
            }
            else {Add(Fixture.TV,r-.63f,b+2,-90,Item.Food,0,.84f);Add(Fixture.Drawer,r-.63f,b+2,-90,Item.Cell,2);}
            if(key%400>=150 && key%2==0)
            {
                // Alternating handedness keeps both floors and their stairs aligned.
                for(int i=0;i<h.walls.Count;i++)
                {
                    Block q=h.walls[i];h.walls[i]=new Block(2*x-q.x,q.z,q.w,q.d);
                }
                foreach(var o in h.items){o.x=2*x-o.x;o.yaw=-o.yaw;}
            }
            return h;
        }
    }
    public sealed partial class Expedition
    {
        public int level;
        public List<int> rooms=new List<int>();
        public Parcel Active(Parcel h)=>level!=0 && h.above?.id==level?h.above:h;
        public Parcel ByKey(int key)
        {
            if(key==80)return shelter;
            foreach(var h in parcels){if(h.id==key)return h;if(h.above?.id==key)return h.above;}
            return null;
        }
        public bool Revealed(Parcel h,float a,float b)
        {
            if(h.Level!=level||CurtainScreened(X,Z,a,b))return false;
            if(h.Contains(X,Z))return h.Sight(X,Z,a,b);
            if(h.id==80 || h.id==88)return false;
            return Range(a,b)<5.6f && h.Sight(X,Z,a,b);
        }
        public bool VisibleAt(float x,float z)
        {
            if(CurtainScreened(X,Z,x,z)||inside!=null && !inside.Sight(X,Z,x,z))return false;
            foreach(var h in nearby)if(h.Contains(x,z))return Revealed(Active(h),x,z);
            if(shelter.Contains(x,z) && !Home && !Open)return false;
            return level==0;
        }
        public float BeamRange(float dx,float dz,float limit)
        {
            float lo=0,hi=limit;
            if(VisualClear(X,Z,X+dx*hi,Z+dz*hi))return hi;
            for(int i=0;i<7;i++)
            {
                float m=(lo+hi)*.5f;
                if(VisualClear(X,Z,X+dx*m,Z+dz*m))lo=m;else hi=m;
            }
            return lo;
        }
        public float climb;
        public float fromX,fromZ;
        [NonSerialized] public int fromLevel;
        bool EscortBehind(Resident p)=>p.Active && p.escort && p.level==level &&
            (p.Gap(X,Z)>=3.5f || !Clear(p.x,p.z,X,Z));
        internal Resident WaitingEscort()=>camp.people.Find(EscortBehind);
        // Physical stair traversal is saved independently of the legacy assisted interaction.
        // The active floor changes only when the player reaches the opposite landing.
        public int stairSource;
        public float stairProgress;
        public bool WalkingStairs=>stairSource!=0;
        public float StairHeight
        {
            get
            {
                var source=ByKey(stairSource);
                var dest=source?.above??source?.below;
                return source==null || dest==null?0:source.Elevation+(dest.Elevation-source.Elevation)*stairProgress;
            }
        }
        bool StairReady(Fitting stairs,bool leaveBehind)
        {
            var destination=stairs.house.above??stairs.house.below;
            var landing=destination?.Find(Fixture.Stairs);
            if(destination!=null&&OpposingStairFlight(stairs.house.id,destination.id))
            {if(noticeTime<=.1f)Tell("Wait for the stair flight to clear • step back");return false;}
            if(landing==null || grab>0 || enemies.Exists(e=>e.hp>0 && e.level==destination.Level && Distance(e.x,e.z,landing.X,landing.Z)<1.45f))
            {Tell("The landing is blocked");return false;}
            if(stairs.house.below!=null && WaitingEscort() is Resident waiting)
            {
                if(!leaveBehind)
                {Tell("Wait for "+waiting.Name+" • keep the route to the stairs open");return false;}
                foreach(var p in camp.people)if(EscortBehind(p))
                {
                    p.escort=false;p.delayed=0;
                    LogEntry(p.Name+" is waiting upstairs.");
                }
            }
            return true;
        }
        bool TryWalkStairs(float dx,float dz)
        {
            if(inside==null || searching!=null || ForestBusy || grab>0 || pushTime>.2f)return false;
            var a=inside.Find(Fixture.Stairs);
            var b=(inside.above??inside.below)?.Find(Fixture.Stairs);
            if(a==null || b==null || Range(a.X,a.Z)>.48f)return false;
            float length=Distance(a.X,a.Z,b.X,b.Z);
            if(length<.3f || (dx*(b.X-a.X)+dz*(b.Z-a.Z))/length<.3f)return false;
            if(!StairReady(a,false))return false;
            stairSource=inside.id;stairProgress=0;climb=1;
            X=a.X;Z=a.Z;Plant();QueueStairFollowers(a);
            return true;
        }
        void WalkStairs(float right,float up,bool crouch,float dt)
        {
            var source=ByKey(stairSource);
            var a=source?.Find(Fixture.Stairs);
            var b=(source?.above??source?.below)?.Find(Fixture.Stairs);
            if(a==null || b==null){stairSource=0;stairProgress=climb=0;return;}
            float dx=b.X-a.X,dz=b.Z-a.Z,length=Distance(a.X,a.Z,b.X,b.Z);
            if(length<.3f){stairSource=0;stairProgress=climb=0;return;}
            float magnitude=(float)Math.Sqrt(right*right+up*up);
            float direction=((right-up)*.707107f*dx+(right+up)*.707107f*dz)/(length*Math.Max(1,magnitude));
            float rise=b.house.Elevation-a.house.Elevation;
            float run=(float)Math.Sqrt(length*length+rise*rise);
            float progress=Math.Max(0,Math.Min(1,stairProgress+direction*(crouch?1.05f:1.85f)*LegMobility*dt/run));
            if(Math.Abs(direction)>.05f){FaceX=dx/length*Math.Sign(direction);FaceZ=dz/length*Math.Sign(direction);}
            if(progress>=1 && enemies.Exists(e=>e.hp>0 && e.level==b.house.Level && Distance(e.x,e.z,b.X,b.Z)<1.45f))
            {progress=.99f;Tell("The landing is blocked");}
            float oldX=X,oldZ=Z;
            stairProgress=progress;X=a.X+dx*progress;Z=a.Z+dz*progress;
            float follow=1-(float)Math.Exp(-10*dt);
            CameraX+=(X-CameraX)*follow;CameraZ+=(Z-CameraZ)*follow;
            Metabolism(dt,Math.Abs(direction),false,crouch);
            Footstep(oldX,oldZ,dt,Math.Abs(direction),false,crouch);
            if(progress>=1)
            {
                stairSource=0;stairProgress=climb=0;
                FinishStairs(a,b,false);
            }
            else if(progress<=0 && direction<0)
            {
                CancelStairFollowers(stairSource);stairSource=0;stairProgress=climb=0;Plant();Travel(0);
            }
            else climb=Math.Max(.001f,1-progress);
        }
        bool RestoreStairWalk()
        {
            if(stairSource==0){climb=0;return true;}
            var a=ByKey(stairSource)?.Find(Fixture.Stairs);
            var b=(a?.house.above??a?.house.below)?.Find(Fixture.Stairs);
            if(a==null || b==null || a.house.Level!=level || !(stairProgress>=0 && stairProgress<1))return false;
            X=a.X+(b.X-a.X)*stairProgress;Z=a.Z+(b.Z-a.Z)*stairProgress;
            climb=Math.Max(.001f,1-stairProgress);
            return true;
        }
        void Climb(Fitting stairs,bool leaveBehind=false)
        {
            if(climb>0 || !StairReady(stairs,leaveBehind))return;
            var destination=stairs.house.above??stairs.house.below;
            FinishStairs(stairs,destination.Find(Fixture.Stairs),true);
        }
        void FinishStairs(Fitting stairs,Fitting landing,bool assisted)
        {
            var destination=landing.house;
            fromX=assisted?X:stairs.X;fromZ=assisted?Z:stairs.Z;fromLevel=level;
            level=destination.Level;X=landing.X;Z=landing.Z;inside=destination;
            climb=assisted?1:0;Plant();revision++;Refresh(true);
            foreach(var p in camp.people)if(assisted && p.Active && p.Following && p.level==stairs.house.Level && p.Gap(fromX,fromZ)<3.5f)
            {
                for(int k=0;k<8;k++)
                {
                    float a=X+(float)Math.Cos(k*.7854f),b=Z+(float)Math.Sin(k*.7854f);
                    if(!Free(a,b) || !destination.Contains(a,b) || camp.people.Exists(q=>q.level==level && q.Gap(a,b)<.7f))continue;
                    p.x=a;p.z=b;p.level=level;p.waitRoute=0;break;
                }
            }
            Noise(X,Z,assisted?11:5,"step");Tell(destination.name);
            if(!assisted)Travel(0);
        }
    }
}

namespace Greywood
{
    public sealed partial class Expedition
    {
        public List<int> surveyed=new List<int>(),cleared=new List<int>();
        public int fate=Guid.NewGuid().GetHashCode(),lastCue=-1;
        public float tension,decision=5;
        public float[] repeat=new float[6];
        public int Roll(int max)
        {
            fate=unchecked(fate*1664525+1013904223);
            return (int)((uint)fate>>8)%max;
        }
        void CheckHouse(Parcel h)
        {
            if(h.MilitarySite)return; // finite compound actors are placed on approach
            if(h.LocalExpansion){LocalExpansionOccupants(h);return;}
            if(h.id==Parcel.AirportCabin){AirportOccupants(h);return;}
            if(h.id==Parcel.Zoo){ZooOccupants(h);return;}
            if(h.id==Parcel.ZooAnnex){ZooAnnexOccupants(h);return;}
            if(h.PoliceStation){PoliceOccupants(h);return;}
            if(h.id==Parcel.FireTower){FireOccupants(h);return;}
            if(h.Institution)
            {
                if(surveyed.Contains(h.id))return;
                surveyed.Add(h.id);
                int total=h.Campus==Parcel.Mall?6:h.Campus==Parcel.Prison?3:1;
                for(int i=0;i<total;i++)
                {
                    // Put one encounter on the rescue route, not all behind the opposite door.
                    bool schoolClassroom=h.Campus==Parcel.School && h.below!=null;
                    bool mallRetail=h.Campus==Parcel.Mall && h.below==null;
                    int side=schoolClassroom || mallRetail && i!=0?-1:1;
                    float preferredX=h.x+side*(i==0?h.w*.5f:2+i%3*1.8f);
                    float preferredZ=h.Divider+1.65f+i/3*2;
                    // Furniture can occupy a nominal point. Try nearby positions in the
                    // same wing, but never spawn in view or directly next to a survivor.
                    for(int j=0;j<25;j++)
                    {
                        int u=(j+12)%5-2,v=(j+12)/5%5-2;
                        float a=preferredX+u*.45f,b=preferredZ+v*.45f;
                        if((a-h.x)*side<.75f || b<h.Divider+.8f || !h.Contains(a,b) ||
                           !Free(a,b) || Revealed(h,a,b) || Range(a,b)<3 ||
                           camp.people.Exists(p=>p.level==level && p.hp>0 && p.Gap(a,b)<1.5f) ||
                           enemies.Exists(e=>e.level==level && e.hp>0 && Distance(a,b,e.x,e.z)<1.05f))continue;
                        enemies.Add(new Infected(9000+h.id*10+i,a,b,i==1){level=level,cooldown=1.4f,
                            injury=i==0?Affliction.Ambush:i==2?Affliction.Limping:Affliction.Normal});
                        break;
                    }
                }
                return;
            }
            if(cleared.Contains(h.id))return;
            if(surveyed.Contains(h.id))
            {
                if(!cleared.Contains(h.id) && !enemies.Exists(e=>e.id==3000+h.id && e.hp>0))
                    cleared.Add(h.id);
                return;
            }
            // Resolve occupancy once, behind a closed wall. Never add an actor to a visible room.
            surveyed.Add(h.id);
            bool home=ResidentialIdentity.ArtEligible(h);
            if(Roll(100)>=(h.id==Parcel.AirportCargo?95:home?(h.below!=null?74:62):h.id==Parcel.WardFloor?100:h.zone==2?80:h.below!=null?59:43))return;
            for(int i=0;i<26;i++)
            {
                float a=h.x+(Roll(2)==0?-1:1)*(1.35f+Roll(21)*.1f),b=h.Divider+1.45f+Roll(20)*.1f;
                if(!h.Contains(a,b) || h.Find(Fixture.Stairs) is Fitting stair && Distance(stair.X,stair.Z,a,b)<2 || Revealed(h,a,b) || Range(a,b)<3.6f || !Free(a,b))continue;
                if(enemies.Exists(e=>e.level==level && Distance(e.x,e.z,a,b)<1))continue;
                var type=h.zone==2 && h.plan==Plan.Ward?InfectedVariant.Listener:
                    h.id==Parcel.WardFloor || h.id==Parcel.Mercy || h.plan==Plan.Ward?InfectedVariant.WardDrifter:InfectedVariant.Classic;
                if(home||h.id==Parcel.AirportCargo)
                {
                    if(camp.people.Exists(p=>p.level==level&&p.hp>0&&p.Gap(a,b)<1.6f))continue;
                    type=ResidentialIdentity.Occupant(Roll(100));
                }
                var occupant=Infected.Wild(3000+h.id,a,b,type,level);occupant.cooldown=1.8f;
                enemies.Add(occupant);return;
            }
        }
        public void Direct(float dt)
        {
            if(!scares || Combat || health<32 || grab>0 || silence>0 || inside==null || climb>0)return;
            tension=Math.Min(1,tension+dt*(Night?.043f:.022f));
            decision-=dt;if(decision>0)return;
            decision=4+Roll(6);
            if(Roll(100)>12+tension*57+(Night?12:0))return;
            var h=inside;
            var candidates=new List<Fitting>();
            var types=new List<int>();
            void Offer(int type,Fitting o,int weight)
            {
                if(o==null || o.state.removed || o.state.spent || o.state.broken || o.state.boarded ||
                    lastCue==type || repeat[type]>0 || Range(o.X,o.Z)<1.25f)return;
                for(int i=0;i<weight;i++){types.Add(type);candidates.Add(o);}
            }
            foreach(var o in h.items)
            {
                if(o.kind==Fixture.InnerDoor && !o.state.open)Offer(0,o,3);
                if(o.kind==Fixture.Window && !o.state.open)Offer(1,o,2);
                if(o.kind==Fixture.Stairs)Offer(2,o,4);
                if(o.kind==Fixture.Curtain)Offer(3,o,2);
                if(h.Power && o.kind==Fixture.Radio)Offer(4,o,2);
                if(h.Power && o.kind==Fixture.Panel && tension>.68f && battery>10)Offer(5,o,3);
            }
            if(types.Count==0)return;
            int index=Roll(types.Count),kind=types[index];
            scare=candidates[index];scareTime=kind==3?2:1.3f;scare.state.spent=true;
            if(kind==5)scare.state.on=false;
            Changed(scare);lastCue=kind;repeat[kind]=110;silence=25+Roll(30);tension=0;
            string cue=kind switch {0=>"scratch",1=>"knock",2=>"floorboards",3=>"rustle",4=>"interference",_=>"door"};
            Noise(scare.X,scare.Z,kind==1?14:6,cue);
            if(kind==5)Tell("The breaker snapped off");
        }
    }
}

namespace Greywood
{
    public static class NewStreets
    {
        // IDs are save keys. Extend streets with a new key range instead of renumbering lots.
        public static void Connect(List<Parcel> all)
        {
            void Lot(int id,int x,int z,string title,Plan plan)
            {
                Parcel h;
                if(plan is Plan.Family or Plan.Cottage or Plan.Flat)
                    h=Parcel.Residence(id,title,x,z,plan);
                else
                {
                    h=new Parcel{id=id,x=x,z=z,name=title,plan=plan,zone=County.Zone(x,z),
                        w=plan==Plan.Depot?6.6f:5.04f,d=plan==Plan.Depot?5.72f:5.18f};
                    h.Populate();
                }
                h.clue=plan switch {
                    Plan.Ward=>"The admission register at "+title+" ends with an entire family.",
                    Plan.Diner=>"Six cups of cold coffee. Someone left the radio on.",
                    Plan.Depot or Plan.Garage=>"The delivery sheet lists fuel and a missing driver at "+title+".",
                    Plan.Shop=>"The till at "+title+" is full. The last receipt was for drinking water.",
                    Plan.Office=>"The evacuation roster has two addresses circled in red.",
                    _=>id%2==0?"Mail for "+title+" has piled up since the first siren.":"Someone wrote ‘Don't open the back room’ on the windowsill."};
                all.Add(h);
            }
            var block=new[]{-162,-139,-116,-85,-70,-48,-26,-5,20,42,73,85,116,138,162,182};
            string[] north="Iron freight|Foundry gate|Switch house|Welders' hall|Copper yard|Union canteen|Orchard rooms|Redwood house|Juniper|Crossroads market|Ambulance depot|Triage|Recovery ward|Nurses' flats|County hospice|Isolation stores".Split('|');
            string[] south="Cider shed|Linden farm|Woodcutters|Briar kitchen|Millers' rest|Farm supply|Station flats|School office|Registrar|Old court|Cordon motor pool|Border patrol|Screening tent|Relief store|Field station|Last checkpoint".Split('|');
            string types="GGKJGFDCAEKIIDIG",other="KCHFAEDJJJKJIGIK";
            for(int i=0;i<block.Length;i++)
            {
                Lot(150+i,block[i],106,north[i],(Plan)(types[i]-'A'));
                Lot(170+i,block[i],-106,south[i],(Plan)(other[i]-'A'));
            }
            string[] west="Fallow cottage|Elm house|New ash|Lyric apartments|Cedar court|Aster terrace|Owl house|Bramble lodge|Tree line".Split('|');
            string[] east="Lookout|East relay|Parcel office|Signal mart|Daisy's diner|East groceries|Garden centre|Maple flats|Physiotherapy".Split('|');
            for(int i=0;i<9;i++)
            {
                Lot(190+i,-108,20*i-80,west[i],(Plan)("ACCDDDCAH"[i]-'A'));
                Lot(210+i,108,20*i-80,east[i],(Plan)("KJJEFEEDI"[i]-'A'));
            }
            int[] ends={-107,-76,-48,-8,46,73,107};
            // Long stretches of forest separate four groups of properties on the boundary road.
            int[] rim={-191,-168,-132,-115,-43,-23,24,44,121,139,171,191};
            string[] pines="Logging camp|Fuel shed|Weigh station|Freight house|Spruce lodge|Caretaker's|North ridge|Birch court|Sanatorium|Oxygen lab|Rescue bay|Helipad stores".Split('|');
            string[] refuge="Harvest barn|Oak refuge|Mill lodge|Farmstead|Flood office|Schoolhouse|Refuge flats|Last stop|Barracks|Testing unit|East barricade|Lockdown".Split('|');
            string[] coast="Briar stop|Garden shed|Apple house|The mill|Birch apartments|Quarry cottage|Ash lodge|Viewpoint flats|Timber depot|West forge|Ironworks|Old kiln".Split('|');
            string[] ridge="South watch|Isolation block|Gate office|East armory|Hill store|Roadside cafe|Parts trader|Orchard shop|Field surgery|Ward seven|Shift housing|North rescue".Split('|');
            for(int i=0;i<rim.Length;i++)
            {
                Lot(260+i,rim[i],222+(i%3)*2,pines[i],(Plan)("HKGGACHDIIKG"[i]-'A'));
                Lot(280+i,rim[i],-221-(i%2)*3,refuge[i],(Plan)("GAHCJJDFGIKG"[i]-'A'));
                Lot(300+i,-221-(i%3)*2,rim[i],coast[i],(Plan)("EKCHDACDGKGG"[i]-'A'));
                Lot(320+i,221+(i%3)*2,rim[i],ridge[i],(Plan)("KIJGEFEEIIDK"[i]-'A'));
            }
            for(int i=0;i<ends.Length;i++)
            {
                Lot(230+i,ends[i],175,"Reservoir "+(i+1),(Plan)("KGCHADI"[i]-'A'));
                Lot(240+i,ends[i],-175,"South road "+(i+1),(Plan)("AHKJCKG"[i]-'A'));
            }
        }
    }
}
