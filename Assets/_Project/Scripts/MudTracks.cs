using System;
using System.Collections.Generic;
namespace Greywood
{
    [Serializable] public sealed class MudTrack
    {
        public int floor;
        public float x,z,yaw,life,strength;
        public bool exposed,frost;
    }
    public sealed partial class Expedition
    {
        public const int MudTrackCap=18,MudCarryCap=6;
        public const float MudTrackLifetime=12,MudCarryLifetime=35,FrostTrackLifetime=8;
        public List<MudTrack> mudTracks=new();
        public const int DeerTrackCap=24;
        public const float DeerTrackLifetime=22,DeerFrostLifetime=14;
        public List<MudTrack> deerTracks=new();
        public const int InfectedTrackCap=32;
        public const float InfectedTrackLifetime=10,InfectedFrostLifetime=7;
        public List<MudTrack> infectedTracks=new();
        // Local physical movement only; no distant population/teleport marks,
        // actor identity, map cue, artificial sound or change to enemy AI.
        void LeaveInfectedTrack(Infected e,float oldX,float oldZ)
        {
            if(e.level!=0||e.hp<=0||e.wildDeer||e.zooAnimal!=0||e.crawler||
                e.stair.InFlight||level!=0||Range(e.x,e.z)>24)
            {e.trackStride=0;return;}
            bool frost=CountyFrostAppearance.Condition(this)==GroundFrost.Heavy;
            if((!Raining&&!frost&&!PondMud(e.x,e.z))||County.StreetDistance(e.x,e.z)<3.91f||
                PondWet(e.x,e.z)||Reedwater.Pier(e.x,e.z)||SoundRoofed(e.x,e.z,0))
            {e.trackStride=0;return;}
            float dx=e.x-oldX,dz=e.z-oldZ,d=Distance(e.x,e.z,oldX,oldZ);
            if(d<.001f)return;
            if(d>.6f){e.trackStride=0;return;}
            float stride=e.runner?.72f:.43f;
            e.trackStride+=d;if(e.trackStride<stride)return;
            e.trackStride-=stride;
            float side=e.trackLeft?-.095f:.095f;e.trackLeft=!e.trackLeft;
            float x=e.x+dz/d*side,z=e.z-dx/d*side;
            if(!Free(x,z)||County.StreetDistance(x,z)<3.91f||SoundRoofed(x,z,0)||PondWet(x,z)){x=e.x;z=e.z;}
            if(infectedTracks.Count>=InfectedTrackCap)infectedTracks.RemoveAt(0);
            infectedTracks.Add(new MudTrack{floor=0,x=x,z=z,yaw=(float)(Math.Atan2(dx,dz)*180/Math.PI),
                life=frost?InfectedFrostLifetime:InfectedTrackLifetime,strength=e.runner?.78f:1,exposed=true,frost=frost});
        }
        void LeaveWildTrack(Infected deer,float x,float z)
        {
            // Trails come only from accepted physical animal movement on
            // imprintable outdoor ground; no unseen map marker or new actor.
            bool frost=CountyFrostAppearance.Condition(this)==GroundFrost.Heavy;
            if(deer.level!=0||deer.hp<=0||County.StreetDistance(x,z)<3.91f||PondWet(x,z)||Reedwater.Pier(x,z)||SoundRoofed(x,z,0)||(!Raining&&!PondMud(x,z)&&!frost))
            {deer.wildTrackStride=0;return;}
            float dx=x-deer.x,dz=z-deer.z,d=Distance(x,z,deer.x,deer.z);
            if(d<.001f||d>.6f){deer.wildTrackStride=0;return;}
            deer.wildTrackStride+=d;
            if(deer.wildTrackStride<.48f)return;
            deer.wildTrackStride-=.48f;
            if(deerTracks.Count>=DeerTrackCap)deerTracks.RemoveAt(0);
            deerTracks.Add(new MudTrack{floor=0,x=deer.x,z=deer.z,yaw=(float)(Math.Atan2(dx,dz)*180/Math.PI),life=frost?DeerFrostLifetime:DeerTrackLifetime,strength=1,exposed=true,frost=frost});
        }
        public int mudBootSteps;
        public float mudBootUntil;
        public bool mudLeft;
        // Called only by the existing post-displacement footstep cadence.
        // Purely visual, never an extra Noise, tracking cue, or movement buff.
        void LeaveMudTrack(FootGround ground,float oldX,float oldZ)
        {
            if(ground==FootGround.Water){mudBootSteps=0;mudBootUntil=0;return;}
            if(ground==FootGround.Stairs||health<=0||driver!=0||boarding!=0||WalkingStairs)return;
            bool loaded=ground is FootGround.Mud or FootGround.WetGrass;
            bool frozen=ground==FootGround.FrostGrass&&(mudBootSteps<=0||MealNow>=mudBootUntil);
            if(loaded){mudBootSteps=MudCarryCap;mudBootUntil=MealNow+MudCarryLifetime;}
            else if(!frozen&&(mudBootSteps<=0||MealNow>=mudBootUntil))return;
            float dx=X-oldX,dz=Z-oldZ,d=Distance(oldX,oldZ,X,Z);
            if(d<.001f)return;
            float strength=frozen?1:mudBootSteps/(float)MudCarryCap,side=mudLeft?-.075f:.075f;
            mudLeft=!mudLeft;
            float x=X+dz/d*side,z=Z-dx/d*side;
            if(!Free(x,z)){x=X;z=Z;}
            if(mudTracks.Count>=MudTrackCap)mudTracks.RemoveAt(0);
            mudTracks.Add(new MudTrack{floor=level,x=x,z=z,yaw=(float)(Math.Atan2(dx,dz)*180/Math.PI),life=frozen?FrostTrackLifetime:MudTrackLifetime,strength=strength,exposed=!SoundRoofed(X,Z,level),frost=frozen});
            if(!loaded&&!frozen&&--mudBootSteps<=0)mudBootUntil=0;
        }
        void AgeMudTracks(float amount)
        {
            if(MealNow>=mudBootUntil){mudBootSteps=0;mudBootUntil=0;}
            if(amount<=0||mudTracks.Count+deerTracks.Count+infectedTracks.Count==0)return;
            if(amount>=DeerTrackLifetime){mudTracks.Clear();deerTracks.Clear();infectedTracks.Clear();return;}
            double end=(day-1)*1440d+minutes+clockResidual;float rain=0;
            for(double t=end-amount;t<end-1e-6;)
            {
                double now=Math.Max(0,t),dayStart=Math.Floor(now/1440d)*1440d;
                int d=1+(int)(dayStart/1440d),block=(int)((now-dayStart)/150);
                double boundary=Math.Min(end,dayStart+Math.Min(1440,(block+1)*150));
                if(boundary<=t)break;
                if(WeatherCalendar.RainBlock(d,block,CalendarOffset))rain+=(float)(boundary-t);
                t=boundary;
            }
            for(int i=mudTracks.Count-1;i>=0;i--)
            {
                var m=mudTracks[i];m.life-=amount+(m.exposed?rain*1.4f:0);
                if(m.life<=0||m.frost&&CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy)mudTracks.RemoveAt(i);
            }
            for(int i=infectedTracks.Count-1;i>=0;i--)
            {
                var m=infectedTracks[i];m.life-=amount+rain*1.4f;
                if(m.life<=0||m.frost&&CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy)infectedTracks.RemoveAt(i);
            }
            for(int i=deerTracks.Count-1;i>=0;i--)
            {
                var m=deerTracks[i];m.life-=amount+rain*1.4f;
                if(m.life<=0||m.frost&&CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy)deerTracks.RemoveAt(i);
            }
        }
        void RestoreMudTracks()
        {
            infectedTracks??=new List<MudTrack>();
            if(infectedTracks.Count>InfectedTrackCap)infectedTracks.Clear();
            infectedTracks.RemoveAll(m=>m==null||m.floor!=0||!m.exposed||
                !(m.life>0&&m.life<=(m.frost?InfectedFrostLifetime:InfectedTrackLifetime)&&m.strength>0&&m.strength<=1&&Math.Abs(m.x)<=County.Edge&&Math.Abs(m.z)<=County.Edge&&Math.Abs(m.yaw)<=180)||
                County.StreetDistance(m.x,m.z)<3.91f||PondWet(m.x,m.z)||SoundRoofed(m.x,m.z,0)||m.frost&&CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy);
            deerTracks??=new List<MudTrack>();
            if(deerTracks.Count>DeerTrackCap)deerTracks.Clear();
            deerTracks.RemoveAll(m=>m==null||m.floor!=0||!m.exposed||!(m.life>0&&m.life<=(m.frost?DeerFrostLifetime:DeerTrackLifetime)&&m.strength==1&&Math.Abs(m.x)<=County.Edge&&Math.Abs(m.z)<=County.Edge&&Math.Abs(m.yaw)<=180)||
                County.StreetDistance(m.x,m.z)<3.91f||!Reedwater.InForest(m.x,m.z)||PondWet(m.x,m.z)||SoundRoofed(m.x,m.z,0)||m.frost&&CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy);
            mudTracks??=new List<MudTrack>();
            if(mudTracks.Count>MudTrackCap)mudTracks.Clear();
            mudTracks.RemoveAll(m=>m==null||!(m.life>0&&m.life<=(m.frost?FrostTrackLifetime:MudTrackLifetime)&&m.strength>0&&m.strength<=1&&
                Math.Abs(m.x)<=County.Edge&&Math.Abs(m.z)<=County.Edge&&Math.Abs(m.yaw)<=180)||
                m.floor!=0&&(ByKey(m.floor)?.below==null||!ByKey(m.floor).Contains(m.x,m.z))||m.frost&&(m.floor!=0||!m.exposed||CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy));
            if(mudBootSteps<0||mudBootSteps>MudCarryCap||!(mudBootUntil>MealNow&&mudBootUntil<=MealNow+MudCarryLifetime+.001f))
            {mudBootSteps=0;mudBootUntil=0;}
            if(mudBootSteps==0)mudBootUntil=0;
        }
    }
}
