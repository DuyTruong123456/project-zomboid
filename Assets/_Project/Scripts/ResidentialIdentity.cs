using System;
using System.Collections.Generic;

namespace Greywood
{
    public enum ResidenceFinish { HoneyBoards, DarkBoards, CabinBoards, BlueCarpet, OliveCarpet, RussetCarpet, CreamVinyl, SlateVinyl, Birch, Ash, Redwood, Indigo, Plum, Sand }
    public readonly struct ResidenceFloorPatch
    {
        public readonly float left,right,back,front;
        public readonly ResidenceFinish finish;
        public ResidenceFloorPatch(float left,float right,float back,float front,ResidenceFinish finish)
        {this.left=left;this.right=right;this.back=back;this.front=front;this.finish=finish;}
        public float Area=>(right-left)*(front-back);
    }
    public static class ResidentialIdentity
    {
        public const int Version=1, PaletteBase=100, PaletteCount=6;
        // The ten stock-preset houses are already explicitly confirmed outside
        // origin stories. Selected ordinary street residences (and upstairs
        // counterparts) use the exact same fixtures, no event/cache additions.
        // Never transform named survivor shelters, story sites or landmarks.
        public static bool LayoutEligible(Parcel h)
        {
            if(h==null||!ResidentialFloorWear.Supports(h)||!h.Split||h.grounds.Count!=0)return false;
            int id=h.below?.id??h.id;
            bool ordinary=Expedition.ScavengedHome(id)||id is
                156 or 157 or 158 or 163 or 171 or 172 or 174 or 176 or
                191 or 192 or 193 or 194 or 195 or 196 or 217 or
                232 or 233 or 234 or 235 or 240 or 241 or 244 or
                264 or 265 or 267 or 281 or 282 or 283 or 286 or
                302 or 303 or 304 or 305 or 306 or 307 or 330;
            return ordinary&&!h.items.Exists(f=>f.label!=null);
        }
        public static bool ArtEligible(Parcel h)=>ResidentialFloorWear.Supports(h)&&h.Split&&
            h.id is not (130 or 131 or 132 or 531 or 532 or DuskWatch.Cottage or Rainbreak.Lodge or Reedwater.Cabin);
        public static int Palette(Parcel h)
        {
            int key=h.below?.id??h.id;
            return (key*13+((int)h.plan)*7+h.zone*3)%PaletteCount;
        }
        public static int WallVariant(Parcel h)=>PaletteBase+Palette(h);
        public static bool DetailedBed(Fitting f)=>f?.house!=null&&f.kind==Fixture.Bed&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedHamper(Fitting f)=>f?.house!=null&&f.kind==Fixture.Laundry&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedClock(Fitting f)=>f?.house!=null&&f.kind==Fixture.Clock&&f.label==null&&LayoutEligible(f.house);
        // Same in-game clock as Inspect and the HUD; no wall-clock or timer state.
        public static float ClockMinuteAngle(float minute)=>((minute%60+60)%60)*6;
        public static float ClockHourAngle(float minute)=>((minute%720+720)%720)*.5f;
        public static bool DetailedRange(Fitting f)=>f?.house!=null&&f.kind==Fixture.Oven&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedChiller(Fitting f)=>f?.house!=null&&f.kind==Fixture.Fridge&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedSink(Fitting f)=>f?.house!=null&&f.kind==Fixture.Sink&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedToilet(Fitting f)=>f?.house!=null&&f.kind==Fixture.Toilet&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedWardrobe(Fitting f)=>f?.house!=null&&f.kind==Fixture.Wardrobe&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedShower(Fitting f)=>f?.house!=null&&f.kind==Fixture.Shower&&f.label==null&&LayoutEligible(f.house);
        public static bool DetailedBath(Fitting f)=>f?.house!=null&&f.kind==Fixture.Bath&&f.label==null&&
            (LayoutEligible(f.house)||BathWater.Eligible(f)&&ArtEligible(f.house));
        public static int FurnitureVariant(Fitting f)=>DetailedHamper(f)||DetailedClock(f)||DetailedRange(f)||DetailedChiller(f)||DetailedSink(f)||DetailedToilet(f)||DetailedBath(f)||DetailedShower(f)||DetailedWardrobe(f)||Expedition.HouseholdWasher(f)?WallVariant(f.house):ArtEligible(f.house)&&f.kind is
            Fixture.Bed or Fixture.Sofa or Fixture.Table or Fixture.Chair or Fixture.Desk or Fixture.Drawer or Fixture.Cupboard or Fixture.Microwave or Fixture.Wardrobe or Fixture.Curtain or Fixture.Bookcase
            ? WallVariant(f.house):0;
        public static string FurnitureModel(Fitting f,string original)
        {
            if(original=="vintage_day_bed"&&DetailedBed(f))return "ResidenceSingleBed";
            if(original=="wooden_crate_01"&&DetailedHamper(f))return "ResidenceHamper";
            if(original=="Timepiece"&&DetailedClock(f))return "ResidenceClock";
            if(original=="Range"&&DetailedRange(f))return "ResidenceRange";
            if(original=="Chiller"&&DetailedChiller(f))return "ResidenceChiller";
            if(original=="Basin"&&DetailedSink(f))return "ResidenceKitchenSink";
            if(original=="Porcelain"&&DetailedToilet(f))return "ResidencePorcelainToilet";
            if(original=="Armoire"&&DetailedWardrobe(f))return "ResidenceWardrobe";
            if(original=="Washer"&&Expedition.HouseholdWasher(f))return "ResidenceWasher";
            if(original=="Shower"&&DetailedShower(f))return "ResidenceShower";
            if(original=="Bath"&&DetailedBath(f))return "ResidenceBathtub";
            if(!ArtEligible(f.house))return original;
            // These existing two authored dining-chair variants were validated
            // in the .52m x .65m game chair envelope. Do not use armchairs or
            // other wider meshes that would visibly protrude into walkways.
            int style=Palette(f.house);
            if(f.kind==Fixture.Chair&&original=="Chair")
            {
                if(style is 1 or 4)return "SchoolClassroomChair";
                if(style==3)return "PolicePublicChair";
            }
            return original;
        }
        public static int Trunk(Fitting f)=>f?.kind==Fixture.Case && f.label==null && ArtEligible(f.house)?Mix(f.id,13,5):0;
        public static string TrunkName(Fitting f)=>Trunk(f) switch {
            1=>"Cedar trunk",2=>"Steel footlocker",3=>"Travel trunk",4=>"Insulated chest",_=>"Suitcase"};
        public static InfectedVariant Occupant(int roll)=>roll switch {
            <28=>InfectedVariant.Classic,<44=>InfectedVariant.Listener,<59=>InfectedVariant.Bramble,
            <72=>InfectedVariant.MireCrawler,<84=>InfectedVariant.WardDrifter,<94=>InfectedVariant.Wader,_=>InfectedVariant.Caller};
        // Separate streams keep upholstery, wall coverings and floors independent.
        public static int Mix(int key,int stream,int count)
        {
            unchecked {
                uint n=(uint)key*0x9e3779b9u+(uint)stream*0x85ebca6bu;
                n^=n>>16;n*=0x7feb352du;n^=n>>15;n*=0x846ca68bu;n^=n>>16;
                return (int)(n%(uint)count);
            }
        }
        public static ResidenceFinish Wood(Parcel h)=>h.plan==Plan.Cabin?ResidenceFinish.CabinBoards:
            Mix(h.id,3,5) switch {0=>ResidenceFinish.Birch,1=>ResidenceFinish.Ash,2=>ResidenceFinish.Redwood,
                3=>ResidenceFinish.HoneyBoards,_=>ResidenceFinish.DarkBoards};
        public static ResidenceFinish Carpet(Parcel h)=>Mix(h.id,7,6) switch
        {0=>ResidenceFinish.BlueCarpet,1=>ResidenceFinish.OliveCarpet,2=>ResidenceFinish.Indigo,
            3=>ResidenceFinish.Plum,4=>ResidenceFinish.Sand,_=>ResidenceFinish.RussetCarpet};
        static ResidenceFinish Wet(Parcel h)=>Palette(h)%2==0?ResidenceFinish.CreamVinyl:ResidenceFinish.SlateVinyl;

        // Room geometry follows the actual divider/room model. Front kitchen
        // and living room are distinct finishes side by side (no fake wall).
        // Rear baths on combined plans have a real tiled wet side; dedicated
        // rear bedrooms are carpeted, wooden or cabin floorboards.
        public static List<ResidenceFloorPatch> FloorPlan(Parcel h)
        {
            var list=new List<ResidenceFloorPatch>(4);
            if(!ArtEligible(h))return list;
            float l=h.x-h.w+.10f,r=h.x+h.w-.10f,b=h.z-h.d+.10f,t=h.z+h.d-.10f,m=h.Divider;
            void Add(float x,float x1,float z,float z1,ResidenceFinish f)
            {if(x1-x>.015f&&z1-z>.015f)list.Add(new ResidenceFloorPatch(x,x1,z,z1,f));}
            var front=h.Find(Fixture.Fridge);
            bool kitchen=front!=null&&front.z<m;
            ResidenceFinish main=(h.plan is Plan.Flat or Plan.Duplex)&&Palette(h)%2!=0?Carpet(h):Wood(h);
            if(kitchen)
            {
                bool west=front.x<h.x;
                float boundary=west?h.x-h.w*.24f:h.x+h.w*.24f;
                Add(l,boundary,b,m,west?Wet(h):main);
                Add(boundary,r,b,m,west?main:Wet(h));
            }
            else Add(l,r,b,m,main);
            var bath=h.items.Find(o=>(o.kind is Fixture.Shower or Fixture.Bath or Fixture.Toilet)&&o.z>=m);
            ResidenceFinish bed=h.plan==Plan.Cabin||Palette(h)%3==0?Wood(h):Carpet(h);
            bool divided=h.Suite||h.w>5;
            if(divided||bath!=null)
            {
                bool west=bath!=null&&bath.x<h.x,east=bath!=null&&!west;
                // Some actual upstairs flats have only a rear kitchenette
                // within the second bedroom. Keep its wet strip at the real
                // refrigerator, not an imaginary separate room or surface
                // covering the entire bedroom.
                void Rear(float a,float c,bool wet)
                {
                    if(wet){Add(a,c,m,t,Wet(h));return;}
                    if(!kitchen&&front!=null&&front.z>=m&&front.x>=a&&front.x<c)
                    {
                        float edge=Math.Min(t,front.z+.85f);
                        Add(a,c,m,edge,Wet(h));Add(a,c,edge,t,bed);return;
                    }
                    Add(a,c,m,t,bed);
                }
                Rear(l,h.x,west);Rear(h.x,r,east);
            }
            else Add(l,r,m,t,bed);
            return list;
        }

        // Actual authored collision envelopes. Geometry solver treats operable
        // room doors as open for circulation checks, never alters their state.
        static List<Block> Obstacles(Parcel h)
        {
            var blocks=new List<Block>(h.walls);blocks.AddRange(h.grounds);
            foreach(var f in h.items)if(f.Solid&&!f.Passage)blocks.Add(f.Bounds);
            if(h.Find(Fixture.Stairs) is Fitting stair)
            {
                float start=h.z-h.d+1.06f,end=h.Divider-1.13f;
                if(end-start>.86f)blocks.Add(new Block(stair.X,(start+end)*.5f,1.35f,end-start-.86f));
            }
            return blocks;
        }
        static bool Touches(Block a,Block b,float margin=.025f)=>Math.Abs(a.x-b.x)<(a.w+b.w)*.5f+margin&&Math.Abs(a.z-b.z)<(a.d+b.d)*.5f+margin;
        public static bool Free(Parcel h,float x,float z)
        {
            if(x<h.x-h.w+.29f||x>h.x+h.w-.29f||z<h.z-h.d+.29f||z>h.z+h.d-.29f)return false;
            foreach(var o in Obstacles(h))if(o.Overlaps(x,z))return false;return true;
        }

        // Deterministic 32cm grid; every edge midpoint is checked too. Seed
        // from an actual external door or stair landing, and require all
        // previously reachable interaction approaches to remain reachable.
        // This makes repositioning fail closed on unusual authored plans.
        public static HashSet<int> Reachable(Parcel h)
        {
            const float step=.32f;
            int nx=(int)Math.Floor((h.w*2-.58f)/step)+1,nz=(int)Math.Floor((h.d*2-.58f)/step)+1;
            float l=h.x-(nx-1)*step*.5f,b=h.z-(nz-1)*step*.5f;
            var blocks=Obstacles(h);var free=new bool[nx*nz];var visited=new bool[nx*nz];
            bool Good(float x,float z)
            {foreach(var o in blocks)if(o.Overlaps(x,z))return false;return true;}
            for(int j=0;j<nz;j++)for(int i=0;i<nx;i++)free[j*nx+i]=Good(l+i*step,b+j*step);
            var entry=h.below==null?h.Find(Fixture.Door):h.Find(Fixture.Stairs);
            var result=new HashSet<int>();if(entry==null)return result;
            var queue=new Queue<int>();
            // Both sides of an upper landing are intentionally considered;
            // lower floor always starts just inside the original entrance.
            float ex=entry.X,ez=entry.Z+(h.below==null?.60f:.0f);
            int closest=-1;float best=1.28f*1.28f;
            for(int j=0;j<nz;j++)for(int i=0;i<nx;i++)
            {
                int index=j*nx+i;if(!free[index])continue;
                float dx=l+i*step-ex,dz=b+j*step-ez,dist=dx*dx+dz*dz;
                if(dist<best){closest=index;best=dist;}
            }
            if(closest<0)return result;
            visited[closest]=true;queue.Enqueue(closest);
            while(queue.Count>0)
            {
                int n=queue.Dequeue(),i=n%nx,j=n/nx;float x=l+i*step,z=b+j*step;
                foreach(var f in h.items)
                {
                    if(result.Contains(f.id))continue;
                    float dx=f.X-x,dz=f.Z-z;
                    if(dx*dx+dz*dz<=1.8f*1.8f&&h.Sight(x,z,f.X,f.Z))result.Add(f.id);
                    // Closed doors can block sight across the door plane, but
                    // their own adjacent approach still counts.
                    else if(f.Passage&&dx*dx+dz*dz<.8f*.8f)result.Add(f.id);
                }
                void Visit(int a,int c)
                {
                    if(a<0||a>=nx||c<0||c>=nz)return;int q=c*nx+a;
                    if(!free[q]||visited[q]||!Good((x+l+a*step)*.5f,(z+b+c*step)*.5f))return;
                    visited[q]=true;queue.Enqueue(q);
                }
                Visit(i-1,j);Visit(i+1,j);Visit(i,j-1);Visit(i,j+1);
            }
            return result;
        }
        readonly struct Placement
        {
            public readonly Fitting item;public readonly float x,z;public readonly int yaw,room;
            public Placement(Fitting f){item=f;x=f.x;z=f.z;yaw=f.yaw;room=f.house.Room(f.x,f.z);}
            public void Restore(){item.x=x;item.z=z;item.yaw=yaw;}
        }
        static int Yaw(int value)=>((value+180)%360+360)%360-180;
        static bool TryArrangement(Parcel h,List<Placement> group,HashSet<int> required,int turn,float dx,float dz)
        {
            if(group.Count==0)return false;
            var center=group[0];float RotateX(float x,float z)=>turn==90?z:turn==-90?-z:turn==180?-x:x;
            float RotateZ(float x,float z)=>turn==90?-x:turn==-90?x:turn==180?-z:z;
            foreach(var p in group)
            {
                float x=p.x-center.x,z=p.z-center.z;
                p.item.x=center.x+RotateX(x,z)+dx;p.item.z=center.z+RotateZ(x,z)+dz;p.item.yaw=Yaw(p.yaw+turn);
            }
            bool valid=true;
            foreach(var p in group)
            {
                var f=p.item;if(h.Room(f.x,f.z)!=p.room){valid=false;break;}
                if(f.height>0)continue;
                var box=f.Bounds;
                if(Math.Abs(box.x-h.x)+box.w*.5f>h.w-.15f||Math.Abs(box.z-h.z)+box.d*.5f>h.d-.15f){valid=false;break;}
                foreach(var wall in h.walls)if(Touches(box,wall)){valid=false;break;}
                if(!valid)break;
                foreach(var other in h.items)
                {
                    if(other==f||other.height>0||other.state.removed)continue;
                    if(group.Exists(q=>q.item==other)&&!other.Solid)continue;
                    if(other.Passage)
                    {
                        if(Touches(box,other.Bounds,.50f)){valid=false;break;}
                    }
                    else if(other.kind==Fixture.Stairs)
                    {
                        float start=h.z-h.d+1.06f,end=h.Divider-1.13f;
                        if(Touches(box,new Block(other.X,(start+end)*.5f,2.1f,end-start+1.6f),.25f)){valid=false;break;}
                    }
                    else if(other.Solid&&Touches(box,other.Bounds,.045f)){valid=false;break;}
                }
                if(!valid)break;
            }
            if(valid&&required.IsSubsetOf(Reachable(h)))return true;
            foreach(var p in group)p.Restore();return false;
        }
        static List<Placement> Group(Parcel h,Fitting pivot,bool dining)
        {
            var group=new List<Placement>();if(pivot==null||pivot.height!=0)return group;group.Add(new Placement(pivot));
            foreach(var f in h.items)
            {
                if(f==pivot)continue;float dx=f.x-pivot.x,dz=f.z-pivot.z;
                // A tabletop object stays with its real supporting table/desk.
                // A dining chair is moved together with the dining arrangement.
                if(f.height>0&&dx*dx+dz*dz<.025f || dining&&f.kind==Fixture.Chair&&dx*dx+dz*dz<1.8f)
                    group.Add(new Placement(f));
            }
            return group;
        }
        static bool Rearrange(Parcel h,Fitting pivot,bool dining,int style)
        {
            var group=Group(h,pivot,dining);
            if(group.Count==0)return false;var reach=Reachable(h);
            if(reach.Count==0)return false;
            float toward=group[0].x<h.x?1:-1;
            int turn=style%2==0?90:-90;
            var attempts=dining?new[]{(turn,toward*.45f,.0f),(-turn,toward*.6f,.0f),(180,toward*.35f,.25f),(0,toward*.68f,.25f)}:
                new[]{(turn,toward*.55f,.0f),(-turn,toward*.72f,.0f),(0,0f,-.58f),(0,toward*.48f,.0f)};
            foreach(var a in attempts)if(TryArrangement(h,group,reach,a.Item1,a.Item2,a.Item3))return true;
            return false;
        }
        static void Mirror(Parcel h)
        {
            for(int i=0;i<h.walls.Count;i++){var a=h.walls[i];h.walls[i]=new Block(h.x*2-a.x,a.z,a.w,a.d,a.movementOnly);}
            foreach(var f in h.items){f.x=h.x*2-f.x;f.yaw=Yaw(-f.yaw);}
        }
        public static void Apply(Parcel root)
        {
            if(!LayoutEligible(root)||root.residentialLayout!=0)return;
            var upper=root.above;
            if(upper!=null&&!LayoutEligible(upper))return;
            int style=Palette(root);
            // Mirror both floors together (even stairs), never just one.
            // Each floor then gets true adjusted furniture positions where a
            // collision and circulation check accepts them.
            foreach(var h in new[]{root,upper})
            {
                if(h==null)continue;
                if((style&1)!=0){Mirror(h);h.residentialMirrored=true;}
                h.residentialLayout=Version;
                var dining=h.Find(Fixture.Table);
                if(Rearrange(h,dining,true,style))h.residentialArrangements++;
                var second=h.Find(h.below!=null?Fixture.Bed:Fixture.Sofa);
                if(Rearrange(h,second,false,style))h.residentialArrangements++;
            }
        }
    }
    public sealed partial class Parcel
    {
        [NonSerialized] public int residentialLayout,residentialArrangements;
        [NonSerialized] public bool residentialMirrored;
    }
    public sealed partial class Expedition
    {
        // Missing in old saves = original geometry. Only new UI games enable
        // this before first entry; save restore applies it BEFORE saved moves,
        // stock, locks, barricades, dropped items or agent state are restored.
        public int residentialLayoutVersion;
        public bool EnableResidentialIdentity()
        {
            if(residentialLayoutVersion!=0||elapsed!=0||entries.Count!=0||Stage!=0||changes.Count!=0)return false;
            residentialLayoutVersion=ResidentialIdentity.Version;
            return RestoreResidentialIdentity();
        }
        internal bool RestoreResidentialIdentity()
        {
            if(residentialLayoutVersion==0)return true;
            if(residentialLayoutVersion!=ResidentialIdentity.Version)return false;
            foreach(var h in parcels)ResidentialIdentity.Apply(h);
            return true;
        }
    }
}
