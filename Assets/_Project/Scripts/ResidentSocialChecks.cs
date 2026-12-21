using System;
namespace Greywood
{
    public static class ResidentSocialChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Resident social: "+why);}
        public static Expedition SocialHome()
        {
            var g=new Expedition{X=2.9f,Z=-.2f,CameraX=2.9f,CameraZ=-.2f,minutes=600,Open=true,scares=false,silence=999};
            g.camp.claimed=true;g.camp.nextRaid=99;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            var p=g.camp.people[0];var q=g.camp.people[1];
            p.joined=p.seen=q.joined=q.seen=true;p.job=q.job=Duty.Rest;
            p.x=-1.508f;p.z=-1.815f;q.x=1.508f;q.z=-.605f;
            Need(!g.Raining&&!g.Night&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(q.x,q.z)||b.Overlaps(g.X,g.Z)),
                "actual dry shelter rest anchors");
            Need(g.VisualClear(p.x,p.z,q.x,q.z)&&p.Gap(q.x,q.z)>2.4f,"idle buddies can see each other beyond speaking range");
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        static Expedition UntilChat()
        {
            var g=SocialHome();var p=g.camp.people[0];var q=g.camp.people[1];
            for(int i=0;i<200&&!p.socialTalking;i++)Tick(g);
            Need(p.socialTalking&&q.socialTalking,"actual idle pair reaches conversation");
            return g;
        }
        public static void Run()
        {
            var g=SocialHome();var p=g.camp.people[0];var q=g.camp.people[1];
            float start=p.Gap(q.x,q.z),px=p.x,pz=p.z;
            int skills=g.MissionSkillPoints;float bag=g.bag.Load,locker=g.locker.Load;
            bool moving=false,waiting=false;
            for(int i=0;i<200&&!p.socialTalking;i++)
            {
                float ax=p.x,az=p.z,bx=q.x,bz=q.z;Tick(g);
                Need(p.Gap(ax,az)<.25f&&q.Gap(bx,bz)<.25f,"actual local walking, no teleport");
                Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(q.x,q.z)),"no geometry clipping while meeting");
                if(p.activity=="Going to chat • Marcus")moving=true;
                if(q.activity=="Waiting to chat • Linh")waiting=true;
            }
            Need(moving&&waiting&&p.socialTalking&&q.socialTalking&&p.socialBuddy==q.id+1&&q.socialBuddy==p.id+1,"mutual bounded local pairing");
            Need(p.Gap(q.x,q.z)>=1&&p.Gap(q.x,q.z)<=2.15f&&p.Gap(px,pz)>.75f&&p.Gap(q.x,q.z)<start,"actually closes to speaking distance");
            Tick(g);
            Need(p.activity=="Chatting • Marcus"&&q.activity=="Chatting • Linh"&&
                 p.faceX*(q.x-p.x)+p.faceZ*(q.z-p.z)>0&&q.faceX*(p.x-q.x)+q.faceZ*(p.z-q.z)>0,
                 "named activity and reciprocal physical facing");
            Need(g.MissionSkillPoints==skills&&g.bag.Load==bag&&g.locker.Load==locker,"no invented skill or item reward");
            for(int i=0;i<180&&p.socialBuddy!=0;i++)Tick(g);
            Need(p.socialBuddy==0&&q.socialBuddy==0&&p.job==Duty.Rest&&q.job==Duty.Rest,"short scheduled conversation ends naturally");
            for(int i=0;i<300;i++)Tick(g);
            Need(p.socialBuddy==0&&q.socialBuddy==0,"shared pairing cooldown prevents chatter loop");

            g=UntilChat();p=g.camp.people[0];q=g.camp.people[1];string result=g.Command(p,Order.Stay);
            Need(p.team&&p.order==Order.Stay,"actual explicit command accepted: "+result);Tick(g);
            Need(p.socialBuddy==0&&q.socialBuddy==0&&p.team&&p.order==Order.Stay,"command interrupts both without override");

            g=UntilChat();p=g.camp.people[0];q=g.camp.people[1];p.bleedRate=.5f;p.woundSeverity=55;Tick(g);
            Need(p.socialBuddy==0&&q.socialBuddy==0&&p.activity.StartsWith("Awaiting medical care"),"real medical need preempts social rest");
            g=UntilChat();p=g.camp.people[0];q=g.camp.people[1];g.minutes=450;Tick(g);
            Need(p.socialBuddy==0&&q.socialBuddy==0&&g.Raining&&p.activity=="Sheltering from rain","real rain interrupts conversation for roof rest");

            g=UntilChat();p=g.camp.people[0];q=g.camp.people[1];
            bool found=false;
            for(int i=0;i<12&&!found;i++)
            {
                float angle=i*(float)Math.PI/6,x=p.x+2.6f*(float)Math.Cos(angle),z=p.z+2.6f*(float)Math.Sin(angle);
                if(g.obstacles.Exists(o=>o.Overlaps(x,z))||!g.VisualClear(p.x,p.z,x,z))continue;
                g.enemies.Add(new Infected(9946,x,z));found=true;
            }
            Need(found,"actual visible unsafe encounter");Tick(g);
            Need(p.socialBuddy==0&&q.socialBuddy==0,"visible active threat interrupts conversation");

            g=UntilChat();p=g.camp.people[0];q=g.camp.people[1];g.Open=false;g.Refresh(true);
            found=false;
            for(int i=0;i<24&&!found;i++)
            {
                float angle=i*(float)Math.PI/12,x=4.9f*(float)Math.Cos(angle),z=4.9f*(float)Math.Sin(angle);
                if(g.shelter.Contains(x,z)||g.obstacles.Exists(b=>b.Overlaps(x,z))||p.Gap(x,z)>=6||q.Gap(x,z)>=6||
                   g.VisualClear(p.x,p.z,x,z)||g.VisualClear(q.x,q.z,x,z))continue;
                g.enemies.Add(new Infected(9948,x,z));found=true;
            }
            Need(found,"actual closed home geometry hides nearby exterior infected");
            Tick(g);Need(p.socialTalking&&q.socialTalking,"unseen exterior actor doesn't magically break safe conversation");
            g=SocialHome();p=g.camp.people[0];q=g.camp.people[1];g.Open=false;p.x=3.1f;p.z=0;q.x=5.4f;q.z=0;g.Refresh(true);
            Need(!g.VisualClear(p.x,p.z,q.x,q.z),"actual closed door divides nearby rest members");
            for(int i=0;i<140;i++)Tick(g);Need(p.socialBuddy==0&&q.socialBuddy==0,"cannot pair through closed doorway");
            g=SocialHome();p=g.camp.people[0];q=g.camp.people[1];q.job=Duty.Guard;
            for(int i=0;i<140;i++)Tick(g);Need(p.socialBuddy==0&&q.socialBuddy==0&&q.job==Duty.Guard,"working guard never invited");
            g=SocialHome();p=g.camp.people[0];q=g.camp.people[1];g.minutes=1200;
            for(int i=0;i<140;i++)Tick(g);Need(p.socialBuddy==0&&q.socialBuddy==0,"night sleep not interrupted");
            Console.WriteLine("Resident social: actual dry-home physical meeting, facing, bounded duration/cooldown, no rewards, explicit order, medical/weather/threat/guard/night interruptions passed");
        }
    }
}
