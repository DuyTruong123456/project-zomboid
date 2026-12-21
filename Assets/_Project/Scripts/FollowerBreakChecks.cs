using System;
namespace Greywood
{
    public static class FollowerBreakChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Follower break: "+why);}
        public static Expedition ShelterPause()
        {
            var g=ResidentSocialChecks.SocialHome();g.X=g.CameraX=-2;g.Z=g.CameraZ=-2.5f;
            var p=g.camp.people[0];var q=g.camp.people[1];q.joined=q.seen=false;q.x=q.z=25;
            p.team=true;p.order=Order.Follow;p.fatigue=95;
            g.Refresh(true);g.Travel(0);g.Plant();
            Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(g.X,g.Z)),"actual sheltered free actors");
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        static Expedition UntilRest()
        {
            var g=ShelterPause();var p=g.camp.people[0];bool moving=false;float x0=p.x,z0=p.z;
            for(int i=0;i<160&&!g.FieldRestSafe(p);i++)
            {
                float x=p.x,z=p.z;Tick(g);
                Need(p.Gap(x,z)<.32f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"actual movement bounded and unobstructed");
                if(p.fieldPause==1&&p.Gap(p.fieldPauseX,p.fieldPauseZ)>.5f)moving=true;
            }
            Need(moving&&p.Gap(x0,z0)>.30f&&p.fieldPause==2&&g.FieldRestSafe(p)&&p.order==Order.Follow,"tired following companion walks to actual rest spot without changing order");
            return g;
        }
        public static void Run()
        {
            var g=UntilRest();var p=g.camp.people[0];float tired=p.fatigue;float bag=g.bag.Load;
            for(int i=0;i<80;i++)Tick(g);
            Need(g.FieldRestSafe(p)&&p.fatigue<tired&&g.bag.Load==bag,"uses existing real fatigue clock, no reward or stock");
            for(int i=0;i<160;i++)Tick(g);
            Need(p.fieldPause==0&&p.order==Order.Follow&&!g.FieldRestSafe(p),"short pause expires; ordinary following resumes");
            g=UntilRest();p=g.camp.people[0];
            g.Step(1,0,false,false,false,.05f);
            Need(p.fieldPause==0&&p.order==Order.Follow&&!g.FieldRestSafe(p),"leader motion immediately resumes follow");
            g=UntilRest();p=g.camp.people[0];p.order=Order.Hold;Tick(g);
            Need(p.fieldPause==0&&!g.FieldRestSafe(p)&&p.order==Order.Hold,"explicit Hold overrides fatigue break");
            g=UntilRest();p=g.camp.people[0];p.bleedRate=.5f;Tick(g);
            Need(p.fieldPause==0&&!g.FieldRestSafe(p)&&g.FieldNeedLabel(p)=="Bleeding • bandage","medical need interrupts rest");
            g=UntilRest();p=g.camp.people[0];p.thirst=75;Tick(g);
            Need(p.fieldPause==0&&g.FieldNeedLabel(p)=="Needs water","urgent needs precede rest");
            g=ShelterPause();p=g.camp.people[0];p.fatigue=45;
            for(int i=0;i<120;i++)Tick(g);
            Need(p.fieldPause==0&&!g.FieldRestSafe(p),"healthy follower doesn't pause");
            g=ShelterPause();p=g.camp.people[0];g.X=g.CameraX=8;g.Z=g.CameraZ=20;p.x=8;p.z=22;g.Refresh(true);g.Travel(0);g.Plant();
            for(int i=0;i<120;i++)Tick(g);
            Need(p.fieldPause==0&&!g.FieldRestSafe(p),"exposed road cannot create resting cover");
            g=UntilRest();p=g.camp.people[0];bool found=false;
            for(int i=0;i<16&&!found;i++)
            {
                float a=i*(float)Math.PI/8,x=p.x+2.4f*(float)Math.Cos(a),z=p.z+2.4f*(float)Math.Sin(a);
                if(g.obstacles.Exists(b=>b.Overlaps(x,z))||!g.VisualClear(p.x,p.z,x,z))continue;
                g.enemies.Add(new Infected(9925,x,z){stagger=999});found=true;
            }
            Need(found,"actual threatening actor on valid visible geometry");Tick(g);
            Need(p.fieldPause==0&&!g.FieldRestSafe(p),"real visible threat interrupts rest");
            Console.WriteLine("Follower break: actual shelter walking, finite existing fatigue recovery, resume on leader motion/order/care/threat, exposed road and healthy follower negatives passed");
        }
    }
}
