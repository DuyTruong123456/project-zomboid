using System;
using System.Collections.Generic;
namespace Greywood
{
    // Legacy saves used the authored, pre-setback world coordinates. Keep
    // the floor/old parcel identity separate from the new point: an outdoor
    // actor cannot be classified from the NEW building footprint.
    internal sealed class StreetSetbackMigration
    {
        internal Parcel PlayerParcel;
        internal readonly Dictionary<Infected,Parcel> Enemies=new();
        internal readonly Dictionary<Resident,Parcel> Residents=new();
        internal readonly Dictionary<Vehicle,Parcel> Vehicles=new();
        internal readonly Dictionary<Change,Parcel> Drops=new();
        internal readonly Dictionary<BloodTrace,Parcel> Blood=new();
        internal readonly Dictionary<MudTrack,Parcel> Tracks=new();

        static (float x,float z) Delta(Parcel p)=>p==null?(0f,0f):County.Setback((p.below??p).id);
        static Parcel LegacyParcel(Expedition g,float x,float z,int floor)
        {
            if(floor==0&&g.shelter.Contains(x,z))return g.shelter;
            foreach(var baseLot in g.parcels)
            {
                var h=floor==0?baseLot:baseLot.above;
                if(h==null||h.Level!=floor)continue;
                var (dx,dz)=Delta(h);
                if(h.Contains(x+dx,z+dz))return h;
            }
            return null;
        }
        static Parcel Shift(Expedition g,ref float x,ref float z,int floor)
        {
            var p=LegacyParcel(g,x,z,floor);var (dx,dz)=Delta(p);x+=dx;z+=dz;return p;
        }

        // Vehicle motion is atomic with its seated/transitioning passengers.
        // Approaching passengers are still independent pedestrians.
        internal static void ShiftRide(Resident p,Vehicle v,float dx,float dz)
        {
            if(p.ride==null||p.ride.vehicle!=v.id||p.ride.stage==RideStage.None||p.ride.stage==RideStage.Approach)return;
            p.x+=dx;p.z+=dz;
            if(p.ride.stage==RideStage.Entering||p.ride.stage==RideStage.Exiting)
            {
                p.ride.fromX+=dx;p.ride.fromZ+=dz;
                p.ride.toX+=dx;p.ride.toZ+=dz;
            }
        }
        internal static StreetSetbackMigration BeforeRestore(Expedition g)
        {
            var m=new StreetSetbackMigration();
            m.PlayerParcel=g.driver==0?Shift(g,ref g.X,ref g.Z,g.level):LegacyParcel(g,g.X,g.Z,g.level);
            foreach(var e in g.enemies)
            {
                m.Enemies[e]=Shift(g,ref e.x,ref e.z,e.level);
                if(e.memory>0)Shift(g,ref e.tx,ref e.tz,e.level);
            }
            foreach(var p in g.camp.people)
            {
                m.Residents[p]=p.ride!=null&&p.ride.Active&&p.ride.stage!=RideStage.Approach?
                    LegacyParcel(g,p.x,p.z,p.level):Shift(g,ref p.x,ref p.z,p.level);
                if(p.order==Order.Move)Shift(g,ref p.aimX,ref p.aimZ,p.level);
            }
            foreach(var v in g.fleet)
            {
                var p=LegacyParcel(g,v.x,v.z,0);m.Vehicles[v]=p;var (dx,dz)=Delta(p);
                if(dx==0&&dz==0)continue;
                v.x+=dx;v.z+=dz;
                // Preserve invalid original driver offsets for ValidFleet to reject.
                if(g.driver==v.id){g.X+=dx;g.Z+=dz;}
                foreach(var resident in g.camp.people)ShiftRide(resident,v,dx,dz);
            }
            foreach(var c in g.changes)if(c.id>=100000)m.Drops[c]=Shift(g,ref c.x,ref c.z,c.level);
            foreach(var b in g.outposts)
            {
                var (dx,dz)=County.Setback(b.id);
                foreach(var site in b.sites)if(site.placed){site.worldX+=dx;site.worldZ+=dz;}
            }
            if(g.bloodTraces!=null)foreach(var b in g.bloodTraces)if(b!=null)m.Blood[b]=Shift(g,ref b.x,ref b.z,b.floor);
            void MoveTracks(List<MudTrack> tracks)
            {
                if(tracks!=null)foreach(var t in tracks)if(t!=null)m.Tracks[t]=Shift(g,ref t.x,ref t.z,t.floor);
            }
            MoveTracks(g.mudTracks);MoveTracks(g.deerTracks);MoveTracks(g.infectedTracks);
            return m;
        }
    }

    public sealed partial class Expedition
    {
        bool StreetSetbackMovedLotPoint(float x,float z)
        {
            foreach(var p in parcels)
            {
                var (dx,dz)=County.Setback(p.id);
                if(dx==0&&dz==0)continue;
                if(p.Contains(x,z))return true;
                foreach(var b in p.walls)if(b.Overlaps(x,z))return true;
                foreach(var b in p.grounds)if(b.Overlaps(x,z))return true;
                foreach(var f in p.items)if(f.Solid&&f.Bounds.Overlaps(x,z))return true;
                bool Hit(float a,float c,float w,float d)=>new Block(a,c,w,d).Overlaps(x,z);
                if(p.plan<=Plan.Flat&&Hit(p.x-p.w-1,p.z,.12f,8.9f))return true;
                if((p.plan==Plan.Depot||p.plan==Plan.Garage)&&Hit(p.x-p.w-1,p.z-1.5f,.76f,1.82f))return true;
                if(p.plan==Plan.Depot&&Hit(p.x+p.w-1.12f,p.z+1.2f,1.08f,3.38f))return true;
                if(p.Parking&&Hit(p.x+p.w+1.68f,p.z-1,1.88f,4))return true;
                if(p.zone==2&&Hit(p.x-2.15f,p.z-p.d-1,.91f,.64f))return true;
                if(p.id%3==1&&Hit(p.x+2.87f,p.z-p.d-1.31f,.15f,.15f))return true;
            }
            return false;
        }
        bool StreetSetbackOutside(float x,float z)=>!shelter.Contains(x,z)&&!parcels.Exists(p=>p.Contains(x,z));
        bool StreetSetbackMovedVehicleContact(Vehicle v)
        {
            foreach(var p in parcels)
            {
                var (dx,dz)=County.Setback(p.id);
                if(dx==0&&dz==0)continue;
                if(p.Contains(v.x,v.z))return true;
                foreach(var b in p.walls)if(Contact(v,b,v.Sin,v.Cos))return true;
                foreach(var b in p.grounds)if(Contact(v,b,v.Sin,v.Cos))return true;
                foreach(var f in p.items)if(f.Solid&&Contact(v,f.Bounds,v.Sin,v.Cos))return true;
                // Mirror the existing generated exterior props in Refresh.
                // Exact candidate safety still uses the actual Obstructed/Free.
                bool Hit(float x,float z,float w,float d)=>Contact(v,new Block(x,z,w,d),v.Sin,v.Cos);
                if(p.plan<=Plan.Flat&&Hit(p.x-p.w-1,p.z,.12f,8.9f))return true;
                if((p.plan==Plan.Depot||p.plan==Plan.Garage)&&Hit(p.x-p.w-1,p.z-1.5f,.76f,1.82f))return true;
                if(p.plan==Plan.Depot&&Hit(p.x+p.w-1.12f,p.z+1.2f,1.08f,3.38f))return true;
                if(p.Parking&&Hit(p.x+p.w+1.68f,p.z-1,1.88f,4))return true;
                if(p.zone==2&&Hit(p.x-2.15f,p.z-p.d-1,.91f,.64f))return true;
                if(p.id%3==1&&Hit(p.x+2.87f,p.z-p.d-1.31f,.15f,.15f))return true;
            }
            return false;
        }

        static bool StreetSetbackSeek(float x,float z,Func<float,float,bool> ok,out float a,out float b)
        {
            // Deterministic, bounded concentric search; no random teleport,
            // no crossing the map or silently altering unrelated saved points.
            for(int ring=1;ring<=56;ring++)
            {
                float radius=ring*.35f;
                for(int i=0;i<32;i++)
                {
                    double angle=i*Math.PI/16;
                    a=x+radius*(float)Math.Cos(angle);b=z+radius*(float)Math.Sin(angle);
                    if(ok(a,b))return true;
                }
            }
            a=x;b=z;return false;
        }

        internal bool RecoverStreetSetbackCollisions(StreetSetbackMigration m)
        {
            float playerX=X,playerZ=Z;int playerLevel=level,playerDriver=driver;
            // Refresh reads around the currently selected point; restore player
            // context before returning. Never call Travel/Step (no discovery,
            // clock, random spawning, inventory or mission side effects).
            void Focus(float x,float z,int floor,int driving)
            {X=x;Z=z;level=floor;driver=driving;Refresh(true);}
            bool PointFree(float x,float z)
            {
                if(!StreetSetbackOutside(x,z)||!Free(x,z))return false;
                foreach(var v in fleet)if(v.Contains(x,z,.29f))return false;
                return true;
            }
            bool RecoverPoint(ref float x,ref float z,int floor,Parcel oldRoom,bool avoidActors,Infected self=null,Resident person=null,bool player=false)
            {
                // Preserve indoor offsets, upper floors and unaffected ground.
                // The newly occupied old exterior is the only corrected case.
                if(floor!=0||oldRoom!=null||!StreetSetbackMovedLotPoint(x,z))return true;
                Focus(x,z,0,playerDriver);
                if(PointFree(x,z))return true;
                bool Allowed(float a,float b)
                {
                    if(!PointFree(a,b))return false;
                    if(!avoidActors)return true;
                    if(!player&&playerLevel==0&&playerDriver==0&&Distance(a,b,playerX,playerZ)<.7f)return false;
                    foreach(var e in enemies)if(e!=self&&e.hp>0&&e.level==0&&Distance(e.x,e.z,a,b)<.7f)return false;
                    foreach(var p in camp.people)if(p!=person&&p.hp>0&&p.level==0&&!p.ride.Seated&&p.Gap(a,b)<.7f)return false;
                    return true;
                }
                if(!StreetSetbackSeek(x,z,Allowed,out float a,out float b))return false;
                x=a;z=b;return true;
            }
            try
            {
                foreach(var pair in m.Vehicles)
                {
                    var v=pair.Key;
                    if(pair.Value!=null||!StreetSetbackMovedVehicleContact(v))continue;
                    float x=v.x,z=v.z;
                    Focus(x,z,0,v.id); // omit own parked footprint, as real driving does.
                    bool Allowed(float a,float b)
                    {
                        v.x=a;v.z=b;
                        // Model collision covers all actual nearby blocks and people.
                        return StreetSetbackOutside(a,b)&&!Obstructed(v);
                    }
                    if(Allowed(x,z))continue;
                    if(!StreetSetbackSeek(x,z,Allowed,out float a,out float b))
                    {v.x=x;v.z=z;return false;}
                    v.x=a;v.z=b;
                    float dx=a-x,dz=b-z;
                    if(playerDriver==v.id){playerX+=dx;playerZ+=dz;}
                    foreach(var resident in camp.people)StreetSetbackMigration.ShiftRide(resident,v,dx,dz);
                }
                if(playerDriver==0&&!WalkingStairs&&!RecoverPoint(ref playerX,ref playerZ,playerLevel,m.PlayerParcel,true,player:true))return false;
                foreach(var pair in m.Enemies)
                {
                    var e=pair.Key;
                    if(e.stair!=null&&e.stair.Active)continue;
                    if(!RecoverPoint(ref e.x,ref e.z,e.level,pair.Value,e.hp>0,e))return false;
                }
                foreach(var pair in m.Residents)
                {
                    var p=pair.Key;
                    if(p.stair!=null&&p.stair.Active||p.ride!=null&&p.ride.Active&&p.ride.stage!=RideStage.Approach)continue;
                    if(!RecoverPoint(ref p.x,ref p.z,p.level,pair.Value,p.hp>0,person:p))return false;
                }
                foreach(var pair in m.Drops){var c=pair.Key;if(!RecoverPoint(ref c.x,ref c.z,c.level,pair.Value,false))return false;}
                foreach(var pair in m.Blood){var b=pair.Key;if(!bloodTraces.Contains(b))continue;if(!RecoverPoint(ref b.x,ref b.z,b.floor,pair.Value,false))return false;}
                foreach(var pair in m.Tracks){var t=pair.Key;if(!mudTracks.Contains(t)&&!deerTracks.Contains(t)&&!infectedTracks.Contains(t))continue;if(!RecoverPoint(ref t.x,ref t.z,t.floor,pair.Value,false))return false;}
                return true;
            }
            finally
            {
                X=playerX;Z=playerZ;level=playerLevel;driver=playerDriver;
                Plant();Refresh(true);
            }
        }
    }
}
