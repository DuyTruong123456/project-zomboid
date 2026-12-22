using System;
namespace Greywood
{
    public sealed partial class Infected
    {
        public bool wildDeer,wildHarvested,wildSeen;
        [NonSerialized] public float wildTrackStride;
        public float wildFear,wildFearX,wildFearZ,wildGoalX,wildGoalZ,wildPause,wildDeathTime,wildTrackX,wildTrackZ,wildTrackTime;
    }
    public sealed partial class Expedition
    {
        public const int WildlifeEncounter=16309,FirstWildDeer=16310;
        public const int WildHarvestTask=100;
        public const float RawVenisonLifetime=480;
        public bool wildlifeMaterialized;
        [NonSerialized] int wildHarvestId;
        public float WildlifeNow=>day*1440+minutes;
        public bool WildlifeHarvesting=>ForestBusy&&forestTask==WildHarvestTask;
        public bool WildCarcassExpired(Infected e)=>e.wildDeer&&e.hp<=0&&e.wildDeathTime>0&&WildlifeNow-e.wildDeathTime>=1440;
        public bool WildCarcassVisible(Infected e)=>!e.wildDeer||e.hp>0||!WildCarcassExpired(e);
        bool WildSafe(float x,float z)
        {
            return x>=-145&&x<=-118&&z>=70&&z<=87&&!PondWet(x,z)&&!PondMud(x,z)&&
                !Foxglove.HutZone(x,z)&&ByKey(Reedwater.Cabin)?.Contains(x,z)!=true&&Free(x,z);
        }
        void WildlifeTravel()
        {
            if(!scares||level!=0||Range(-134,78)>25||surveyed.Contains(WildlifeEncounter)||enemies.Count>508)return;
            for(int j=0;j<3;j++)
            {
                int id=FirstWildDeer+j;if(enemies.Exists(e=>e.id==id))continue;
                float x0=j==0?-136.2f:j==1?-130.2f:-137.8f,z0=j==0?78.3f:j==1?83.3f:74.5f;
                for(int i=0;i<60;i++)
                {
                    double a=i*2.399963+j*.31;float radius=i==0?0:.18f*i;
                    float x=x0+radius*(float)Math.Cos(a),z=z0+radius*(float)Math.Sin(a);
                    if(Range(x,z)<8||County.StreetDistance(x,z)<2.4f||Foxglove.Clearing(x,z)||!WildSafe(x,z)||enemies.Exists(e=>e.hp>0&&e.level==0&&Distance(x,z,e.x,e.z)<1.4f))continue;
                    enemies.Add(new Infected(id,x,z){zooAnimal=3,zooHealthy=true,wildDeer=true,hp=62,wildPause=2+j,wildGoalX=x,wildGoalZ=z});wildlifeMaterialized=true;break;
                }
            }
            if(enemies.FindAll(e=>e.wildDeer&&e.id>=FirstWildDeer&&e.id<FirstWildDeer+3).Count==3)surveyed.Add(WildlifeEncounter);
        }
        void StartWildFear(Infected e,float x,float z,float duration)
        {
            if(!e.wildDeer||e.hp<=0)return;
            if(e.wildFear<duration||Distance(e.x,e.z,e.wildFearX,e.wildFearZ)<.5f)
            {e.wildFearX=x;e.wildFearZ=z;e.wildFear=duration;}
        }
        bool HearWildlife(Infected e,float x,float z,float radius)
        {
            if(!e.wildDeer)return false;
            if(e.hp>0&&e.level==level&&radius>=4&&Distance(x,z,e.x,e.z)<radius*1.2f)
                StartWildFear(e,x,z,radius>=14?9:4.5f);
            return true;
        }
        // A calm separated animal can rejoin a visible, living herd member.
        // Never override fear, pull toward a corpse, or cross the physical map.
        bool WildRegroupGoal(Infected e)
        {
            Infected peer=null;float nearest=18;
            foreach(var other in enemies)
            {
                if(other==e||!other.wildDeer||other.hp<=0||other.wildFear>0||other.level!=e.level)continue;
                float gap=Distance(e.x,e.z,other.x,other.z);
                if(gap>=nearest||!Clear(e.x,e.z,other.x,other.z))continue;
                nearest=gap;peer=other;
            }
            if(peer==null||nearest<=6.5f)return false;
            double toward=Math.Atan2(peer.z-e.z,peer.x-e.x);
            for(int i=0;i<9;i++)
            {
                int turn=i==0?0:(i%2==0?-1:1)*((i+1)/2);
                double a=toward+turn*.24;
                float x=e.x+2.7f*(float)Math.Cos(a),z=e.z+2.7f*(float)Math.Sin(a);
                if(Distance(x,z,peer.x,peer.z)>nearest-1f||!WildSafe(x,z)||
                    !Clear(e.x,e.z,x,z,movement:true,padding:.22f))continue;
                e.wildGoalX=x;e.wildGoalZ=z;return true;
            }
            return false;
        }
        void WildGoal(Infected e,bool flee)
        {
            if(!flee&&WildRegroupGoal(e))return;
            float dx=e.x-e.wildFearX,dz=e.z-e.wildFearZ;
            double baseAngle=flee?Math.Atan2(dz,dx):e.id*2.399963+WildlifeNow*.023+e.phase;
            for(int i=0;i<13;i++)
            {
                int turn=i==0?0:(i%2==0?-1:1)*((i+1)/2);
                double a=baseAngle+turn*.31;float length=flee?5.4f:2.7f;
                float x=e.x+length*(float)Math.Cos(a),z=e.z+length*(float)Math.Sin(a);
                if(!WildSafe(x,z)||!Clear(e.x,e.z,x,z,movement:true,padding:.22f))continue;
                e.wildGoalX=x;e.wildGoalZ=z;return;
            }
            // Fallback shorter movement through the real canopy geometry.
            for(int rings=0;rings<3;rings++)for(int i=0;i<16;i++)
            {
                double a=baseAngle+i*2.399963;float len=1.25f-rings*.35f,x=e.x+len*(float)Math.Cos(a),z=e.z+len*(float)Math.Sin(a);
                if(!WildSafe(x,z)||!Clear(e.x,e.z,x,z,movement:true,padding:.08f))continue;
                e.wildGoalX=x;e.wildGoalZ=z;return;
            }
            e.wildGoalX=e.x;e.wildGoalZ=e.z;
        }
        bool WildAnimalBehavior(Infected e,float dt,float range)
        {
            if(!e.wildDeer)return false;
            e.intent=Intent.Idle;e.wind=0;
            if(e.hp<=0)return true;
            e.wildFear=Math.Max(0,e.wildFear-dt);e.wildPause=Math.Max(0,e.wildPause-dt);
            if(range<12&&Clear(X,Z,e.x,e.z))
            {
                if(!e.wildSeen){e.wildSeen=true;LogEntry("Wild deer spotted in Alderbreak Forest. Approach quietly; shots frighten the herd.");}
                e.wildTrackX=e.x;e.wildTrackZ=e.z;e.wildTrackTime=WildlifeNow;
            }
            if(range<(playerCrouching?2.6f:5.4f)&&Clear(X,Z,e.x,e.z))StartWildFear(e,X,Z,5.6f);
            foreach(var other in enemies)
            {
                if(other==e||other.hp<=0||other.level!=0)continue;
                float d=Distance(e.x,e.z,other.x,other.z);
                if(!other.zooHealthy&&d<5.5f)StartWildFear(e,other.x,other.z,5.8f);
                else if(other.wildDeer&&other.wildFear>2&&d<7&&other.wildFear>e.wildFear+.3f)
                    StartWildFear(e,other.wildFearX,other.wildFearZ,other.wildFear-.35f);
            }
            if(e.stagger>0)return true;
            bool flee=e.wildFear>0;float gap=Distance(e.x,e.z,e.wildGoalX,e.wildGoalZ);
            if(flee)
            {
                e.wildPause=0;
                if(gap<.65f||Distance(e.wildGoalX,e.wildGoalZ,e.wildFearX,e.wildFearZ)<Distance(e.x,e.z,e.wildFearX,e.wildFearZ)+.55f)WildGoal(e,true);
            }
            else if(gap<.35f)
            {
                if(e.wildPause>0)return true;
                WildGoal(e,false);e.wildPause=Night?4.5f:7.5f;
            }
            float dx=e.wildGoalX-e.x,dz=e.wildGoalZ-e.z,distance=Distance(dx,dz,0,0);
            if(distance<.15f)return true;
            float speed=(flee?4.35f:.88f)*(e.limp>0?.58f:1);
            float step=Math.Min(1,speed*dt/distance),x=e.x+dx*step,z=e.z+dz*step;
            foreach(var other in enemies)if(other!=e&&other.wildDeer&&other.hp>0)
            {
                float d=Distance(e.x,e.z,other.x,other.z);
                if(d>.001f&&d<.8f){float push=(.8f-d)*dt*2/d;x+=(e.x-other.x)*push;z+=(e.z-other.z)*push;}
            }
            if(WildSafe(x,z)){LeaveWildTrack(e,x,z);e.x=x;e.z=z;e.phase+=dt*(flee?8:2);}
            else {e.wildGoalX=e.x;e.wildGoalZ=e.z;e.wildPause=0;}
            return true;
        }
        void WildDeerDied(Infected e)
        {
            e.intent=Intent.Dead;if(e.wildDeathTime<=0)e.wildDeathTime=WildlifeNow;
            LogEntry("Wild deer down • a finite source of venison if harvested before spoilage.");
        }
        void WildlifeClock()
        {
            if(!wildlifeMaterialized)return;
            foreach(var e in enemies)if(e.wildDeer&&e.hp<=0&&e.wildDeathTime<=0)e.wildDeathTime=WildlifeNow;
        }
        void RestoreWildlife()
        {
            wildlifeMaterialized=enemies.Exists(e=>e.wildDeer);
            foreach(var e in enemies)if(e.wildDeer)
            {
                e.zooAnimal=3;e.zooHealthy=true;e.level=0;
                e.wildFear=float.IsNaN(e.wildFear)?0:Math.Max(0,Math.Min(12,e.wildFear));e.wildPause=float.IsNaN(e.wildPause)?0:Math.Max(0,Math.Min(10,e.wildPause));
                if(!(Math.Abs(e.wildGoalX)<=County.Edge&&Math.Abs(e.wildGoalZ)<=County.Edge)){e.wildGoalX=e.x;e.wildGoalZ=e.z;}
                if(!(Math.Abs(e.wildTrackX)<=County.Edge&&Math.Abs(e.wildTrackZ)<=County.Edge))e.wildSeen=false;
                if(e.hp<=0&&!(e.wildDeathTime>0&&e.wildDeathTime<=WildlifeNow))e.wildDeathTime=WildlifeNow-RawVenisonLifetime;
            }
        }
        Infected WildCarcassNear()
        {
            if(level!=0||driver!=0||inside!=null)return null;
            Infected best=null;float gap=1.75f;
            foreach(var e in enemies)
            {
                if(!e.wildDeer||e.hp>0||e.wildHarvested||WildCarcassExpired(e))continue;
                float d=Range(e.x,e.z);if(d<gap&&Clear(X,Z,e.x,e.z)){best=e;gap=d;}
            }
            return best;
        }
        int WildBlade()
        {
            if(gear[5]>0&&Primary is Item.Knife or Item.Axe&&Wear<100)return -2;
            for(int i=0;i<bag.counts.Length;i++)if(bag.counts[i]>0&&(Item)bag.ids[i] is Item.Knife or Item.Axe&&bag.wear[i]<100)return i;
            return -1;
        }
        public float WildVenisonDeadline(Infected e)=>e!=null&&e.wildDeathTime>0&&e.wildDeathTime<=WildlifeNow?e.wildDeathTime+RawVenisonLifetime:0;
        public string WildHarvestPrompt=>WildVenisonDeadline(WildCarcassNear())<=WildlifeNow?"Venison spoiled • cannot harvest":WildBlade()==-1?"Knife or axe required":"E   Harvest venison";
        void StartWildHarvest()
        {
            var e=WildCarcassNear();if(e==null)return;
            if(WildVenisonDeadline(e)<=WildlifeNow){Tell("Venison spoiled • cannot harvest");return;}
            if(WildBlade()==-1){Tell("Need a usable knife or axe");return;}
            wildHarvestId=e.id;forestTask=WildHarvestTask;forestLeft=forestTotal=4.6f*GatherMultiplier;Plant();Noise(X,Z,5,"rustle");
        }
        (float x,float z) WildHarvestTarget()
        {
            var e=enemies.Find(v=>v.id==wildHarvestId&&v.wildDeer);
            return e==null?(X,Z):(e.x,e.z);
        }
        void CompleteWildHarvest()
        {
            var e=WildCarcassNear();int blade=WildBlade();
            if(e==null||e.id!=wildHarvestId||blade==-1){Tell("Cannot harvest here");return;}
            float deadline=WildVenisonDeadline(e);
            if(deadline<=WildlifeNow){Tell("Venison spoiled • cannot harvest");return;}
            if(!bag.AddVenison(deadline,2)){Tell("Pack full • venison left on carcass");return;}
            if(blade==-2)damage[5]=Math.Min(100,damage[5]+3);else bag.wear[blade]=Math.Min(100,bag.wear[blade]+3);
            e.wildHarvested=true;GainSkill(PlayerSkill.Trailcraft,2);Noise(X,Z,6,"rustle");
            Tell("Harvested two raw venison • cook before eating");
        }
        void CookVenison(Fitting o)
        {
            int duration=CookingMinutes(15);
            if(!UtilityCookingPower(o,duration))return;
            if(bag.FreshVenisonCount(MealNow+duration)<1){Tell("Need venison fresh enough to cook");return;}
            var after=bag.Copy();
            if(!after.TakeFreshVenison(MealNow+duration)||!after.AddMeal(MealNow+720+duration)){Tell("Need raw venison and pack space");return;}
            bag.Apply(after);Advance(duration);GainCookingPractice();
            Noise(o.X,o.Z,5,"knock");Tell("Cooked venison meal");
        }
        public string ProcessVenison(Installation s)
        {
            if(s==null||s.kind!=Facility.Hearth||!s.Ready||s.processing>0||!Current.sites.Contains(s))return "Station unavailable";
            if(Stores.FreshVenisonCount(MealNow+20f/s.rank)<1)return "Need venison fresh enough to cook";
            if(Current.water<1||!Pay(Item.Wood,1))return "Need raw venison in locker, clean water and wood";
            Current.water--;Stores.TakeFreshVenison(MealNow+20f/s.rank);s.recipe=2;s.processing=20f/s.rank;return "Batch started";
        }
    }
}
