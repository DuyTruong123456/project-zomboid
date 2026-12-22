using System;
using System.Collections.Generic;

namespace Greywood
{
    public struct Block
    {
        public readonly float x,z,w,d;
        public readonly bool movementOnly;
        public Block(float x,float z,float w,float d,bool movementOnly=false)
        { this.x=x; this.z=z; this.w=w; this.d=d; this.movementOnly=movementOnly; }
        public bool Overlaps(float px,float pz)
        {
            return Math.Abs(px-x)<w*.5f+.29f && Math.Abs(pz-z)<d*.5f+.29f;
        }
    }

    [Serializable]
    public sealed partial class Expedition
    {
        public readonly Block door = new Block(4,0,.18f,1.8f);
        public float X;
        public float Z;
        public float Energy=1;
        public float CameraX,CameraZ;
        public float FaceX=1,FaceZ;
        public bool Open;
        public bool Kit;
        public bool Done;
        float vx,vz;
        public bool AtDoor => Math.Abs(X-4)<1.8f && Math.Abs(Z)<1.5f;
        public bool AtKit => Math.Abs(X-14)<1.8f && Math.Abs(Z)<1.6f;
        public bool Home => X<3.55f && X>-4 && Math.Abs(Z)<3.8f;
        public Expedition()
        {
            BindResidentialFeeders();
            bag.Add(Item.Bandage,2); bag.Add(Item.Water); bag.Add(Item.Food);
            Populate();
            Neighborhood.Build(obstacles);ParkedBlocks();
        }
        bool Free(float x,float z)
        {
            if(Math.Abs(x)>County.Edge || Math.Abs(z)>County.Edge || (!Open && door.Overlaps(x,z))) return false;
            foreach(var b in obstacles) if( b.Overlaps(x,z)) return false;
            return true;
        }
        bool CanMove(float x,float z)
        {
            if(!Free(x,z)) return false;
            foreach(var e in enemies)
            {
                if(e.level!=level || e.hp<=0 || e.stair.InFlight) continue;
                float gap=Distance(x,z,e.x,e.z);
                if(gap<(e.brute?.79f:e.crawler?.85f:.66f) && gap<Range(e.x,e.z)) return false;
            }
            return true;
        }
        public void Plant(){vx=vz=0;}
        public void Step(float right,float up,bool sprint,bool crouch,bool interact,float dt)
        {
            formationQuietInput=crouch&&!sprint&&health>0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0;
            if(health<=0){ResetIrisExitWalk();ResetNoaWinterWalk();CancelInezWalk();ResetWatch();return;}
            if(driver!=0 || boarding!=0){ResetIrisExitWalk();ResetNoaWinterWalk();CancelInezWalk();ResetFormationNavigation();ResetWatch();CancelForestWork();Drive(up,right,false,dt);return;}
            float moodSeconds=dt;TickClock(dt);
            dt=Math.Min(.05f,Math.Max(0,dt));
            if(WalkingStairs){ResetIrisExitWalk();ResetNoaWinterWalk();CancelInezWalk();ResetFormationNavigation();ResetWatch();WalkStairs(right,up,crouch,dt);damageFlash=Math.Max(0,damageFlash-dt);TickStairAgents(dt);return;}
            if(climb>0)
            {
                CancelInezWalk();ResetFormationNavigation();ResetWatch();
                climb=Math.Max(0,climb-dt*.79f);
                CameraX=X+(fromX-X)*climb;CameraZ=Z+(fromZ-Z)*climb;
                if(climb==0)Travel(0);
                TickStairAgents(dt);
                return;
            }
            eventTime=Math.Max(0,eventTime-dt);
            Travel(dt);
            if(dt>0)ExposureCough();
            if(interact) Interact();
            float magnitude=(float)Math.Sqrt(right*right+up*up);ForestTick(dt,magnitude);
            MoodIdleTick(moodSeconds,magnitude,interact);
            if(searching!=null && magnitude>.28f){searching=null;Tell("Search cancelled");}
            if(magnitude>.1f)
            {
                float fx=(right-up)*.707107f,fz=(right+up)*.707107f,fl=(float)Math.Sqrt(fx*fx+fz*fz);
                if(fl>.01f){FaceX=fx/fl;FaceZ=fz/fl;}
            }
            bool fast=sprint && !crouch && Energy>.01f && magnitude>.1f;
            Metabolism(dt,magnitude,fast,crouch);
            Energy=Math.Min(1,Math.Max(0,Energy+dt*(fast?(-.17f+.05f*GarmentProtection(3))*SprintStaminaMultiplier:sprint?0:.12f*(1-fatigue*.007f)*WeatherRecovery*WoundRecovery*StressRecovery*BoredomRecovery*FitnessRecovery)));
            float speed=(crouch?1.6f:fast?5.8f:3.2f)*(health<30?.72f:1)*(fatigue>85?.8f:1)*LegMobility*.707107f/Math.Max(1,magnitude);
            if(grab>0 || searching!=null || ForestBusy || pushTime>.2f){speed=0;vx=vz=0;}
            else if(!pistolDrawn && Primary==Item.Spear)speed*=.87f;
            if(ShoreWading)speed*=.59f;else if(ShoreMud)speed*=.82f;
            float t=1-(float)Math.Exp(-16*dt);
            vx+=((right-up)*speed-vx)*t;
            vz+=((right+up)*speed-vz)*t;
            if(speed>0 && TryWalkStairs((right-up)*.707107f,(right+up)*.707107f))
            {CancelInezWalk();ResetFormationNavigation();WalkStairs(right,up,crouch,dt);TickStairAgents(dt);return;}
            float surveyOldX=X,surveyOldZ=Z;
            if(CanMove(X+vx*dt,Z)) X+=vx*dt;
            if(CanMove(X,Z+vz*dt)) Z+=vz*dt;
            WindowRunContact(surveyOldX,surveyOldZ,fast,dt);
            Footstep(surveyOldX,surveyOldZ,dt,magnitude,fast,crouch);
            FitnessPractice(surveyOldX,surveyOldZ,fast);
            PondSurveyWalk(surveyOldX,surveyOldZ);LeaveBloodTrace(surveyOldX,surveyOldZ);MoodWalk(surveyOldX,surveyOldZ);ObserveInezWalk(surveyOldX,surveyOldZ);ObserveAlderTrailWalk(surveyOldX,surveyOldZ);ObserveNoaWinterWalk(surveyOldX,surveyOldZ);ObserveNoaWildWalk(surveyOldX,surveyOldZ);ObserveNoaTraceWalk(surveyOldX,surveyOldZ);
            if(Kit && Home && !Open) Done=true;
            float follow=1-(float)Math.Exp(-7*dt);
            CameraX+=(X-CameraX)*follow;
            CameraZ+=(Z-CameraZ)*follow;

            TickPassengerRides(dt);TickStairAgents(dt);var irisExitX=AuditIris.x;var irisExitZ=AuditIris.z;People(dt);ObserveIrisExit(irisExitX,irisExitZ);Think(dt,crouch);WatchTick(dt,crouch,magnitude);
            Suspense(dt);
        }
    }
}
