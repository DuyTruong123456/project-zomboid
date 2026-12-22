using System;
using System.Collections.Generic;

namespace Greywood
{
    // Finite, anonymous authored civilian remains. These are separate from
    // actual residents, infected population, mission IDs and collectible loot.
    [Serializable] public sealed class AftermathBody
    {
        public int id,site,yaw;
        public float x,z;
        public float TorsoX=>x+.82f*(float)Math.Sin(yaw*Math.PI/180);
        public float TorsoZ=>z+.82f*(float)Math.Cos(yaw*Math.PI/180);
    }
    public enum GoreDetail { Off, Limited, Full }
    public static class AftermathAppearance
    {
        public static GoreDetail Detail(int preference,bool reducedMotion)
            => (GoreDetail)Math.Max(0,Math.Min(reducedMotion?1:2,preference));
        public static int Cloth(int id)
            => ((uint)id%6) switch {0=>0x74605b,1=>0x536268,2=>0x77745b,3=>0x686b59,4=>0x67596a,_=>0x637384};
        public static bool GroundStain(GoreDetail detail)=>detail!=GoreDetail.Off;
        public static bool ExtraDamage(GoreDetail detail)=>detail==GoreDetail.Full;
        // Not all bodies have an exposed injury. Authored anonymous scene
        // damage is fixed by identity; actual actors require real torso trauma.
        public static bool AuthoredDamage(int id)=>id>=Expedition.AftermathBodyBase&&
            id<Expedition.AftermathBodyBase+Expedition.MaxAftermathBodies&&id%3!=1;
        public static bool CorpseRelief(GoreDetail detail,bool dead,bool authored,bool torsoTrauma,int identity)
            =>dead&&ExtraDamage(detail)&&(authored?AuthoredDamage(identity):torsoTrauma);
    }
    public enum FeedingPhase { None, Approach, Feeding }
    public sealed partial class Infected
    {
        // Presentation/attention is transient. A save cannot replay feeding,
        // create new remains, or change health/loot by serializing this state.
        [NonSerialized] public FeedingPhase feeding;
        [NonSerialized] public int feedingId,feedingGeneration;
        [NonSerialized] public bool feedingAuthored;
        [NonSerialized] public float feedingX,feedingZ,feedingStandX,feedingStandZ,feedingTime,feedingRetry;
        public bool Feeding=>hp>0&&feeding==FeedingPhase.Feeding;
        public void EndFeeding(float retry=3)
        {
            if(feeding!=FeedingPhase.None)feedingRetry=Math.Max(feedingRetry,retry);
            feeding=FeedingPhase.None;feedingId=feedingGeneration=0;feedingAuthored=false;feedingTime=0;
        }
    }
    public sealed partial class Expedition
    {
        public const int AftermathLayoutVersion=1,AftermathBodyBase=8000000,MaxAftermathBodies=8;
        public int aftermathVersion;
        public List<AftermathBody> aftermathBodies=new();
        static readonly int[] AftermathSites={Parcel.Mercy,Parcel.Police,Parcel.Prison,Parcel.Mall,Parcel.Market,RailYard.Id,Parcel.AirportTerminal,Parcel.FireStation};
        public void EnableAftermath()
        {
            if(aftermathVersion!=0)return;
            aftermathVersion=AftermathLayoutVersion;aftermathBodies.Clear();
            MigrationObstacles();
            // One authored body per actual civic/industrial site, on conservative
            // outside floor clearance away from entrances, passing roads and
            // actual vehicle/facility collision. Never consumes existing stock.
            for(int i=0;i<AftermathSites.Length;i++)
            {
                var h=ByKey(AftermathSites[i]);if(h==null||h.Level!=0)continue;
                bool placed=false;
                for(int j=0;j<48&&!placed;j++)
                {
                    float side=(j%2==0?1:-1),shift=(j/2%6-2.5f)*.58f;
                    float gap=2.15f+(j/12)*.65f;
                    int edge=j/24;
                    float x=edge==0?h.x+side*(h.w+gap):h.x+side*(h.w*.64f)+shift;
                    float z=edge==0?h.z+shift:h.z+h.d+gap;
                    int yaw=(i*53+j*31)%360;
                    float dx=(float)Math.Sin(yaw*Math.PI/180),dz=(float)Math.Cos(yaw*Math.PI/180);
                    if(!MigrationClear(x,z,x+dx*1.82f,z+dz*1.82f,.52f)||
                        County.StreetDistance(x,z)<1.5f||PondWet(x,z))continue;
                    if(aftermathBodies.Exists(b=>Distance(x,z,b.x,b.z)<3.3f))continue;
                    aftermathBodies.Add(new AftermathBody{id=AftermathBodyBase+i,site=h.id,x=x,z=z,yaw=yaw});placed=true;
                }
            }
        }
        internal void RestoreAftermath()
        {
            if(aftermathBodies==null)aftermathBodies=new List<AftermathBody>();
            if(aftermathVersion!=AftermathLayoutVersion||aftermathBodies.Count>MaxAftermathBodies){aftermathVersion=0;aftermathBodies.Clear();return;}
            var unique=new HashSet<int>();
            for(int i=aftermathBodies.Count-1;i>=0;i--)
            {
                var b=aftermathBodies[i];
                int key=b==null?-1:b.id-AftermathBodyBase;
                var h=b==null?null:ByKey(b.site);
                if(key<0||key>=AftermathSites.Length||h==null||b.site!=AftermathSites[key]||
                   !(Math.Abs(b.x)<=County.Edge-2&&Math.Abs(b.z)<=County.Edge-2&&b.yaw>=0&&b.yaw<360)||
                   h.Contains(b.x,b.z)||Math.Abs(b.x-h.x)>h.w+6||Math.Abs(b.z-h.z)>h.d+6||!unique.Add(b.id))
                    aftermathBodies.RemoveAt(i);
            }
        }
        public bool IsOrdinaryBody(Infected e)=>e!=null&&e.hp<=0&&MayRenew(e)&&!e.stair.Active;
        bool CanFeed(Infected e)
            => !BabyMode&&scares&&e.hp>0&&e.intent==Intent.Idle&&MayRenew(e)&&!e.crawler&&!e.runner&&!e.brute&&
               !e.armored&&!e.firefighter&&!e.Hidden&&e.injury==Affliction.Normal&&e.heardWeight<.01f&&
               !e.regional.Active&&!e.stair.Active&&e.prone<=0&&e.stagger<=0&&e.burning<=0&&e.wind<=0&&!e.Calling;
        bool FeedTarget(Infected e,out float x,out float z)
        {
            if(e.feedingAuthored)
            {
                var b=aftermathBodies.Find(v=>v.id==e.feedingId);
                if(b!=null&&e.level==0){x=b.TorsoX;z=b.TorsoZ;return true;}
            }
            else
            {
                var b=enemies.Find(v=>v.id==e.feedingId);
                if(IsOrdinaryBody(b)&&b.level==e.level&&b.ambientRespawnGeneration==e.feedingGeneration)
                {x=b.x;z=b.z;return true;}
            }
            x=z=0;return false;
        }
        bool StandClear(Infected e,float x,float z)
        {
            if(!Free(x,z)||e.level==0&&PondWet(x,z)||!Clear(e.x,e.z,x,z,movement:true,padding:.08f))return false;
            foreach(var v in enemies)if(v!=e&&v.hp>0&&v.level==e.level&&
                (Distance(v.x,v.z,x,z)<.69f||v.feeding!=FeedingPhase.None&&Distance(v.feedingStandX,v.feedingStandZ,x,z)<.82f))return false;
            return true;
        }
        bool FindFeedingTarget(Infected e)
        {
            float best=3.15f,standX=0,standZ=0,targetX=0,targetZ=0;int identity=0,generation=0;bool authored=false;
            void Candidate(int id,int birth,float x,float z,bool scene)
            {
                float gap=Distance(e.x,e.z,x,z);
                if(gap>=best||gap<.1f||!Free(x,z)||!VisualClear(e.x,e.z,x,z)||e.level==0&&PondWet(x,z))return;
                int attending=0;foreach(var other in enemies)
                    if(other!=e&&other.hp>0&&other.feeding!=FeedingPhase.None&&other.feedingId==id&&other.feedingAuthored==scene)attending++;
                if(attending>=2)return;
                // Choose a short, physically clear approach to the edge of
                // the body; never walk through a corpse, wall or living actor.
                float start=(float)Math.Atan2(e.z-z,e.x-x);
                for(int k=0;k<8;k++)
                {
                    float angle=start+(k==0?0:((k+1)/2)*(k%2==1?1:-1)*(float)Math.PI/4);
                    float px=x+(float)Math.Cos(angle)*.83f,pz=z+(float)Math.Sin(angle)*.83f;
                    if(!StandClear(e,px,pz)||!Clear(px,pz,x,z,movement:true,padding:.025f))continue;
                    best=gap;identity=id;generation=birth;targetX=x;targetZ=z;standX=px;standZ=pz;authored=scene;break;
                }
            }
            if(e.level==0)foreach(var b in aftermathBodies)Candidate(b.id,0,b.TorsoX,b.TorsoZ,true);
            foreach(var b in enemies)if(IsOrdinaryBody(b)&&b.level==e.level)Candidate(b.id,b.ambientRespawnGeneration,b.x,b.z,false);
            if(identity==0)return false;
            e.feeding=FeedingPhase.Approach;e.feedingAuthored=authored;e.feedingId=identity;e.feedingGeneration=generation;
            e.feedingX=targetX;e.feedingZ=targetZ;e.feedingStandX=standX;e.feedingStandZ=standZ;e.feedingTime=8+(e.id%4);
            return true;
        }
        bool TickAftermathFeeding(Infected e,float dt)
        {
            if(!CanFeed(e)){e.EndFeeding();return false;}
            if(e.feeding==FeedingPhase.None)
            {
                if(e.feedingRetry>0||dt<=0)return false;
                e.feedingRetry=1.4f+(Math.Abs(e.id%8)*.12f);
                if(!FindFeedingTarget(e))return false;
            }
            if(!FeedTarget(e,out float tx,out float tz)||Distance(e.feedingX,e.feedingZ,tx,tz)>.12f||
                !Free(tx,tz)||!VisualClear(e.x,e.z,tx,tz)||!StandClear(e,e.feedingStandX,e.feedingStandZ))
            {e.EndFeeding();return false;}
            e.feedingTime-=dt;if(e.feedingTime<=0){e.EndFeeding(8);return false;}
            float gap=Distance(e.x,e.z,e.feedingStandX,e.feedingStandZ);
            if(gap>.06f)
            {
                e.feeding=FeedingPhase.Approach;
                float step=Math.Min(gap,dt*.72f),x=e.x+(e.feedingStandX-e.x)*step/gap,z=e.z+(e.feedingStandZ-e.z)*step/gap;
                if(!StandClear(e,x,z)){e.EndFeeding();return false;}
                float beforeX=e.x,beforeZ=e.z;e.x=x;e.z=z;
                LeaveInfectedTrack(e,beforeX,beforeZ);
                e.FaceCue(tx-e.x,tz-e.z);e.phase+=dt*4;
            }
            else {e.feeding=FeedingPhase.Feeding;e.FaceCue(tx-e.x,tz-e.z);}
            // No feeding damage, healing, ability/loot, invented scent, gameplay noise
            // or altered ordinary respawn timer. Presentation can emit a positional cue. Real cues/targets take priority.
            return true;
        }
    }
}
