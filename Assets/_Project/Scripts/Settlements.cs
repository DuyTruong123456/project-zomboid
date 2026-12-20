using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public List<Settlement> outposts=new();
        public int selectedCamp;
        [NonSerialized] Settlement simulation;
        public Settlement Base(int id)
        {
            if(id==0)return camp;
            foreach(var b in outposts)if(b.id==id)return b;
            return null;
        }
        public Settlement Current=>simulation??Base(selectedCamp)??camp;
        public Pack Stores=>Current==camp?locker:Current.stores;
        public bool AtCamp=>level==0 && Math.Abs(X-Current.X)<=13 && Math.Abs(Z-Current.Z)<=13;
        public bool Depot=>AtCamp && ((Current==camp?Home:Current.house.Contains(X,Z)) || Current.Levels(Facility.Store)>0);
        public int BedsUsed(Settlement b,bool reserved=false)
        {
            int n=0;
            foreach(var p in camp.people)if(p.hp>0 && p.homeId==b.id && (p.joined || reserved && p.escort))n++;
            return n;
        }
        public void SelectLocal()
        {
            if(level!=0)return;
            float best=Range(0,0);int id=0;
            foreach(var b in outposts)if(Range(b.X,b.Z)<best){best=Range(b.X,b.Z);id=b.id;}
            if(best<19)selectedCamp=id;
        }
        public Parcel Candidate=>level!=0?null:parcels.Find(h=>h.Contains(X,Z) && h.Find(Fixture.Door)!=null && h.id!=88);
        public string Establish()
        {
            if(!camp.claimed)return "Claim Greywood first";
            var h=Candidate;
            if(h==null)return "Enter a property on the ground floor";
            if(Base(h.id)!=null)return "Already settled";
            if(outposts.Count>=4)return "All four outposts established";
            var door=h.Find(Fixture.Door);
            if(fires.Exists(f=>f.Active && f.building==h.id))return "Put out the fire first";
            if(Combat || door.state.open || door.state.broken || enemies.Exists(e=>e.hp>0 && e.level==0 && h.Contains(e.x,e.z)))
                return "Clear the property and secure its door";
            var b=new Settlement{id=h.id,house=h,claimed=true,inspected=true,nextRaid=day+1};
            b.people.Clear();
            outposts.Add(b);selectedCamp=b.id;
            LogEntry("Settled "+b.Name);return b.Name+" claimed • bring companions to settle here";
        }
        public string Relocate(Resident p)
        {
            var b=Current;
            if(!AtCamp || !b.claimed || Combat || !p.team || !p.joined || p.hp<=0 || p.level!=0 || p.Gap(b.X,b.Z)>14 || Range(p.x,p.z)>5)
                return "Bring a companion within 5 m at a safe settlement";
            if(p.homeId!=b.id && BedsUsed(b,true)>=b.Capacity)return "No spare beds";
            p.homeId=b.id;p.team=false;p.order=Order.Follow;p.job=Duty.Rest;p.bay=-1;
            p.target=null;p.task=p.wait=p.waitRoute=0;p.activity="Resting";
            return p.Name+" settled at "+b.Name;
        }
        bool ValidBases()
        {
            if(camp==null || camp.id!=0 || !camp.Valid() || outposts==null || outposts.Count>4 || !camp.claimed && outposts.Count>0)return false;
            var ids=new HashSet<int>{0};
            foreach(var b in outposts)
            {
                if(b==null || !ids.Add(b.id) || !b.claimed || b.stores==null || !b.stores.Valid())return false;
                b.house=parcels.Find(h=>h.id==b.id);
                if(b.house?.Find(Fixture.Door)==null || !b.Valid())return false;
            }
            return ids.Contains(selectedCamp) && camp.people.TrueForAll(p=>ids.Contains(p.homeId));
        }
        string CheckGround(Installation s)
        {
            var c=Current;var b=s.Bounds;
            if(!(Math.Abs(s.X-c.X)<=12 && Math.Abs(s.Z-c.Z)<=12))return "Outside the 24 m plot";
            if(County.StreetDistance(s.X,s.Z)<4.9f)return "Keep roads clear";
            bool Near(float x,float z,float w,float d)=>Math.Abs(x-s.X)<w+b.w/2 && Math.Abs(z-s.Z)<d+b.d/2;
            if(Near(0,0,4.35f,4.35f) || Near(5,0,1.6f,1.3f) || Near(0,-6,.95f,.95f))return "Keep the house and pump clear";
            foreach(var box in caches)if(Near(box.x,box.z,.64f,.64f))return "Supply cache";
            foreach(var h in parcels)
            {
                if((h.plan==Plan.Cabin || h.zone==0) && Near(h.x+h.w+2.5f,h.z+.5f,1,3))return "Tree line";
                if(h.Institution && Near(h.x,h.z+h.d+4,7.8f,4.2f))return "Reserved grounds";
                if(Near(h.x,h.z,h.w+.38f,h.d+.38f))return "Outdoor space required";
                if(Near(h.x,h.z-h.d,1.35f,2.35f) || Near(h.x,h.z+h.d,1.1f,1.6f))return "Keep entrances clear";
            }
            bool Crowds(Settlement owner)=>owner.sites.Exists(a=>Near(a.X,a.Z,a.Bounds.w/2+.86f,a.Bounds.d/2+.86f));
            if(Crowds(camp) || outposts.Exists(Crowds))return "Leave walking space between buildings";
            return "";
        }
    }
}
