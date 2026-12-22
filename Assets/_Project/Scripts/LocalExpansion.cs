using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Parcel
    {
        public const int Cinema=64, Graveyard=65, TestZone=69, ObservationPost=70, TestBunker=72, CinderBunker=472;
        public const int ProjectionBooth=464, Crypt=465, ResearchAnnex=469;
        public const int SilentViewer=14780, GraveCrawler=14781, Mourner=14782, ContainmentDrifter=14783, CryptKeeper=14784, SwarmedCorpse=14785, CinderStalker=14787, CinderCrawler=14788, CinderSubject=14789, CinderSoldier=14790;
        public const string CinemaLedger="Showtime register", CinemaControl="Projection control", ScreenGate="Auditorium shutter",
            GraveLedger="Burial and maintenance register", CryptGate="Memorial vault", CryptRecord="Restoration report",
            TestLog="Fictional incident ledger", TestControl="Containment ventilation", TestGate="Research archive release",
            TestRecord="Greywood archive • incident history", BunkerSeal="Shelter command seal", BunkerRecord="Bunker watch log";
        public bool LocalExpansion=>id is Cinema or ProjectionBooth or Graveyard or Crypt or TestZone or ResearchAnnex or ObservationPost or TestBunker or CinderBunker;
        public float Elevation=>id is Crypt or CinderBunker?-2.8f:below==null?0:2.8f;
        internal static void AddLocalExpansion(List<Parcel> all)
        {
            all.Add(ExpansionSite(Cinema,"Regent Cinema",-30,40,6.65f,7));
            all.Add(ExpansionSite(Graveyard,"Willow Cemetery",-34,-23,5.3f,4.9f));
            all.Add(ExpansionSite(TestZone,"Red Cordon • Research checkpoint",138,-140,6.45f,6.3f));
            all.Add(ExpansionSite(ObservationPost,"Red Cordon • Observation post",137,-155,4.4f,4.1f));
            all.Add(ExpansionSite(TestBunker,"Red Cordon • Shelter entrance",161,-154,4.85f,4.85f));
        }
        static Parcel ExpansionSite(int id,string name,float x,float z,float w,float d)
        {
            var h=new Parcel{id=id,name=name,x=x,z=z,w=w,d=d,zone=County.Zone(x,z),plan=Plan.Office};
            h.BuildLocalExpansion();
            if(id!=ObservationPost)
            {
                h.above=new Parcel{id=id+400,below=h,name=id==Cinema?"Regent • Projection booth":id==Graveyard?"Willow • Burial crypt":id==TestBunker?"Red Cordon • Underground shelter":"Red Cordon • Research annex",
                    x=x,z=z,w=w,d=d,zone=h.zone,plan=Plan.Office};
                h.above.BuildLocalExpansion();
            }
            if(id==Graveyard)
            {
                for(int row=0;row<3;row++)foreach(int side in new[]{-1,1})
                {
                    h.grounds.Add(new Block(x+side*2.4f,z+d+2+row*2,.7f,.36f));
                    h.grounds.Add(new Block(x+side*4.05f,z+d+2+row*2,.69f,.36f));
                }
            }
            return h;
        }
        void BuildLocalExpansion()
        {
            bool ground=below==null;
            float border=Divider-z;
            void W(float a,float b,float width,float depth)=>walls.Add(new Block(x+a,z+b,width,depth));
            Fitting Put(Fixture k,float a,float b,string label=null,Item loot=Item.Food,int count=0,float high=0,int yaw=0)
            {
                var o=Install(k,a,b,yaw,loot,count,high);o.label=label;return o;
            }
            foreach(int side in new[]{-1,1})
            {
                W(side*w,0,.19f,d*2);W(side*(w+1)*.5f,-d,w-1,.18f);
            }
            W(0,d,w*2,.2f);
            if(ground)Put(Fixture.Door,0,-d);else W(0,-d,w*2,.2f);
            foreach(int side in new[]{-1,1})W(side*(w+1)*.5f,border,w-1,.18f);
            var gate=Put(Fixture.InnerDoor,0,border,id==Cinema?ScreenGate:id==Crypt?CryptGate:id==ResearchAnnex?TestGate:id==CinderBunker?BunkerSeal:"Service door");
            gate.state.locked=id is Cinema or Crypt or ResearchAnnex or CinderBunker;
            if(id!=ObservationPost)Put(Fixture.Stairs,w-1.08f,ground?-d+1.06f:border-1.13f,
                id==Graveyard?"Steps down to crypt":id==Crypt?"Steps up to mausoleum":id==TestBunker?"Steps down to shelter":id==CinderBunker?"Steps up to checkpoint":null);
            if(id!=Crypt)Put(Fixture.Panel,w-.22f,-d+1.82f,"Breaker",high:1.13f,yaw:-90).state.on=false;
            if(id==Cinema)
            {
                clue="Check the showtime register at concessions, then operate the projection control upstairs.";
                Put(Fixture.Note,-1.5f,-d+2.05f,CinemaLedger,high:1.12f);
                Put(Fixture.Freezer,-w+.68f,-d+1.65f,"Concessions freezer",Item.Ration,3,yaw:90);
                Put(Fixture.Cupboard,-w+.68f,-d+3.12f,"Concessions counter",Item.Water,4,yaw:90);
                for(int row=0;row<3;row++)foreach(int side in new[]{-1,1})for(int seat=0;seat<3;seat++)
                    Put(Fixture.Chair,side*(1.55f+1.18f*seat),border+1.52f+row*1.38f,"Auditorium seat",yaw:0);
                Put(Fixture.Case,-w+.88f,d-.72f,"Stage supplies",Item.Torch,1);
                Put(Fixture.Medicine,w-.82f,d-.72f,"Usher first aid",Item.Bandage,3);
            }
            else if(id==ProjectionBooth)
            {
                clue="Restore booth power to release the screen shutter. The old show starts loud.";
                Put(Fixture.Desk,-w+1.12f,-d+1.64f,"Projection desk",Item.Cell,3,yaw:90);
                Put(Fixture.Computer,-w+1.12f,-d+1.64f,CinemaControl,high:.86f,yaw:90);
                Put(Fixture.Box,-w+.76f,d-1,"Film storage",Item.Parts,4);
                Put(Fixture.Note,w-.2f,border+1.94f,"Final screening",high:1.23f,yaw:-90);
            }
            else if(id==Graveyard)
            {
                clue="The caretaker left a record and key beside the entrance. Follow the steps down to the crypt.";
                Put(Fixture.Note,-1.52f,-d+2.1f,GraveLedger,high:1.11f);
                Put(Fixture.Desk,-w+1.05f,-d+1.48f,"Funeral office",Item.Journal,2,yaw:90);
                Put(Fixture.Medicine,-w+.62f,border+1.7f,"Funeral first aid",Item.Kit,1,yaw:90);
                Put(Fixture.Box,w-.8f,d-.88f,"Grounds maintenance",Item.Parts,3);
            }
            else if(id==Crypt)
            {
                clue="The vault opens with the maintenance key. There are fresh tracks behind the stone divider.";
                Put(Fixture.Box,-w+.73f,border-1.2f,"Maintenance crate",Item.Cell,3,yaw:90);
                Put(Fixture.Note,-w+.25f,d-1.45f,CryptRecord,high:1.12f,yaw:90);
                Put(Fixture.Case,1.35f,d-.72f,"Family deposit",Item.Kit,2);
                Put(Fixture.Box,w-.78f,d-.82f,"Memorial cache",Item.Antiseptic,3);
            }
            else if(id==TestZone)
            {
                clue="Warning: fictional Cinder exposure. Get the incident ledger beside the checkpoint. Stay out of marked hot patches until ventilation is running.";
                Put(Fixture.Note,-1.56f,-d+2.16f,TestLog,high:1.13f);
                Put(Fixture.Desk,-w+1.15f,-d+1.52f,"Checkpoint desk",Item.Cell,2);
                Put(Fixture.Medicine,w-.68f,border+2.4f,"Field medic cabinet",Item.Kit,2,yaw:-90);
                Put(Fixture.Box,-w+.76f,border+2.18f,"Supply cage",Item.Bandage,4,yaw:90);
                Put(Fixture.Tools,-2.1f,d-.75f,"Research tools",Item.Parts,4);
            }
            else if(id==ResearchAnnex)
            {
                clue="Restore annex power and start ventilation before entering the archive.";
                Put(Fixture.Desk,-w+1.17f,-d+1.51f,"Containment desk",Item.Journal,2,yaw:90);
                Put(Fixture.Computer,-w+1.17f,-d+1.51f,TestControl,high:.86f,yaw:90);
                Put(Fixture.Note,w-.21f,d-1.44f,TestRecord,high:1.23f,yaw:-90);
                Put(Fixture.Case,-w+.81f,d-.91f,"Protective kit",Item.Helmet,2);
                Put(Fixture.Medicine,w-.71f,d-.78f,"Annex trauma supplies",Item.Kit,2);
            }
            else if(id==TestBunker)
            {
                clue="The shelter is below this guard room. The command seal requires the incident ledger from the research checkpoint.";
                Put(Fixture.Note,-1.4f,-d+1.95f,"Shelter entrance orders",high:1.12f);
                Put(Fixture.Box,-w+.7f,d-.92f,"Barricade supply",Item.Wood,3);
                Put(Fixture.Tools,w-.72f,d-.98f,"Guard repair bench",Item.Parts,3,yaw:-90);
            }
            else if(id==CinderBunker)
            {
                clue="Recover the checkpoint incident ledger before trying the command seal.";
                Put(Fixture.Note,-w+.2f,d-1.25f,BunkerRecord,high:1.18f,yaw:90);
                Put(Fixture.Bed,-w+1.04f,border-1.04f, yaw:90);
                Put(Fixture.Medicine,w-.74f,d-.77f,"Shelter medical reserve",Item.Kit,2);
                Put(Fixture.Wardrobe,w-.76f,border+1.92f,"Sealed recovery outfit",Item.Coat,1,yaw:-90);
            }
            else
            {
                clue="Observation crew log: the archive holds the incident timeline. Recover it, then withdraw to clean ground.";
                Put(Fixture.Note,-1.4f,-d+1.75f,"Observation log",high:1.08f);
                Put(Fixture.Radio,-w+.64f,-d+1.1f,"Weather receiver",high:.86f,yaw:90);
                Put(Fixture.Box,w-.76f,d-.89f,"Observer cache",Item.Water,3);
            }
        }
    }
    public static class CinemaAppearance
    {
        public static bool Supports(Parcel h)=>h!=null&&h.id is Parcel.Cinema or Parcel.ProjectionBooth;
        public static bool Seat(Fitting f)=>f?.house?.id==Parcel.Cinema&&f.kind==Fixture.Chair&&f.label=="Auditorium seat";
        public static bool Projector(Fitting f)=>f?.house?.id==Parcel.ProjectionBooth&&f.kind==Fixture.Computer&&f.label==Parcel.CinemaControl;
        public static float ProjectorYaw(Fitting f)=>(float)(Math.Atan2(f.house.x-f.X,f.house.z+f.house.d-f.Z)*180/Math.PI);
    }
    public sealed partial class Expedition
    {
        public bool cinemaLedger,cinemaProjection,graveKey,cryptDocument,cordonLog,cordonVent,cordonArchive;
        public float cordonDose,cordonFilterWear;
        public bool bunkerReport;
        internal bool LocalExpansionAction(Fitting o,string action)
        {
            if(o.house?.LocalExpansion!=true)return false;
            string text;
            if(action=="Inspect" && o.label==Parcel.CinemaLedger)
            {cinemaLedger=true;text="Showtime register • Restore booth power and start the projector.";}
            else if(action=="Inspect" && o.label==Parcel.CinemaControl)
            {
                if(!o.house.Power)text="Projection booth offline • Restore its breaker.";
                else if(!cinemaLedger)text="Read the showtime register downstairs.";
                else
                {
                    if(!cinemaProjection)Noise(o.X,o.Z,28,"alarm");
                    o.house.below.Find(Fixture.Panel).state.on=true;Changed(o.house.below.Find(Fixture.Panel));
                    cinemaProjection=true;text="Last show started • Auditorium shutter release is unlocked. The speakers are loud.";
                }
            }
            else if(action=="Inspect" && o.label==Parcel.GraveLedger)
            {graveKey=true;text="Maintenance key recovered • The disturbed vault is below the mausoleum.";}
            else if(action=="Inspect" && o.label==Parcel.CryptRecord)
            {
                if(!cryptDocument && marks.Count<64)marks.Add(new Mark{labelKind=1,x=16,z=-14,text="Memorial list • fire crew trajectory"});
                cryptDocument=true;text="Memorial report recovered • One family took shelter with the fire crew.";
            }
            else if(action=="Inspect" && o.label==Parcel.TestLog)
            {cordonLog=true;text="Incident ledger recovered • Find the ventilation terminal in the research annex.";}
            else if(action=="Inspect" && o.label==Parcel.TestControl)
            {
                if(!o.house.Power)text="Restore annex power first.";
                else if(!cordonLog)text="Inspect the checkpoint ledger first.";
                else{cordonVent=true;text="Ventilation restored • Archive gate release unlocked. Exposure is falling.";}
            }
            else if(action=="Inspect" && o.label==Parcel.TestRecord)
            {cordonArchive=true;text="Archive recovered • Cinder was a fictional containment failure. Leave the marked area to recover.";}
            else if(action=="Inspect" && o.label==Parcel.BunkerRecord)
            {bunkerReport=true;text="Shelter watch log recovered • Last crew relocated to the observation post.";}
            else if(action=="Release" && (o.label is Parcel.ScreenGate or Parcel.CryptGate or Parcel.TestGate or Parcel.BunkerSeal))
            {
                bool ready=o.label==Parcel.ScreenGate?cinemaProjection && o.house.above.Power:o.label==Parcel.CryptGate?graveKey:o.label==Parcel.BunkerSeal?cordonLog:cordonVent && o.house.Power;
                if(!ready){Tell(o.house.clue);return true;}
                o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
                Noise(o.X,o.Z,o.label==Parcel.CryptGate?7:19,"door");
                text=o.Title+" open";
                if(o.label==Parcel.ScreenGate)Noise(o.X,o.Z,28,"alarm");
            }
            else return false;
            Tell(text);LogEntry(text);return true;
        }
        internal void LocalExpansionOccupants(Parcel h)
        {
            if(h.id is not (Parcel.Cinema or Parcel.Graveyard or Parcel.Crypt or Parcel.TestZone or Parcel.ResearchAnnex or Parcel.CinderBunker) || surveyed.Contains(h.id))return;
            surveyed.Add(h.id);
            void Add(int key,float side,int hp,bool crawler=false,bool brute=false,bool runner=false,bool armor=false)
            {
                for(int i=0;i<25;i++)
                {
                    float x=h.x+side+(i%5-2)*.61f,z=h.Divider+1.61f+(i/5)*.60f;
                    if(!h.Contains(x,z) || !Free(x,z) || Revealed(h,x,z) || Range(x,z)<2.8f ||
                       enemies.Exists(e=>e.hp>0 && e.level==h.Level && Distance(e.x,e.z,x,z)<1.18f))continue;
                    enemies.Add(new Infected(key,x,z,runner){level=h.Level,crawler=crawler,brute=brute,armored=armor,hp=hp,
                        cooldown=1.4f,injury=Affliction.Ambush});break;
                }
            }
            if(h.id==Parcel.Cinema)Add(Parcel.SilentViewer,0,65);
            if(h.id==Parcel.Graveyard)Add(Parcel.Mourner,0,65);
            if(h.id==Parcel.Crypt)
            {
                Add(Parcel.GraveCrawler,-1.45f,41,crawler:true);
                Add(Parcel.CryptKeeper,2.39f,111,brute:true);
                Add(Parcel.SwarmedCorpse,.55f,38);
            }
            if(h.id==Parcel.TestZone){Add(Parcel.CinderStalker,-2.35f,61,runner:true);Add(Parcel.CinderSoldier,2.75f,124,brute:true,armor:true);}
            if(h.id==Parcel.ResearchAnnex){Add(Parcel.ContainmentDrifter,1.8f,131,brute:true);Add(Parcel.CinderSubject,-2.12f,67,runner:true);}
            if(h.id==Parcel.CinderBunker)Add(Parcel.CinderCrawler,0,49,crawler:true);
        }
        public bool CordonHot
        {
            get
            {
                if(level is Parcel.ResearchAnnex or Parcel.CinderBunker)return !cordonVent;
                if(level!=0)return false;
                float a=X-138,b=Z+140;
                return !cordonVent && ((a>2.5f && a<12 && Math.Abs(b)<11) ||
                    (a>-10 && a<-3 && b>4 && b<12));
            }
        }
        void CordonExposure(float minutesPassed)
        {
            bool filter=gear[1]>0 && damage[1]<96;
            if(CordonHot && filter)
            {
                cordonFilterWear+=minutesPassed*.21f;
                int spent=(int)cordonFilterWear;
                if(spent>0){cordonFilterWear-=spent;damage[1]=Math.Min(96,damage[1]+spent);}
            }
            cordonDose=CordonHot?Math.Min(100,cordonDose+minutesPassed*(filter?.51f:.92f)):
                Math.Max(0,cordonDose-minutesPassed*.40f);
            if(CordonHot && cordonDose>58)
            {health=Math.Max(0,health-minutesPassed*.87f);damageFlash=.15f;}
        }
    }
}
