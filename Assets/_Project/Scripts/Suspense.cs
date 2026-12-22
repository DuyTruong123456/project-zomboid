using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public int events;
        public float silence=3,shock;
        public bool scares=true;
        public bool Combat
        {
            get
            {
                foreach(var e in enemies) if(!BabyPassive(e)&&e.level==level && e.hp>0 && e.intent==Intent.Hunt && Range(e.x,e.z)<6) return true;
                return false;
            }
        }
        public void Suspense(float dt)
        {
            silence-=dt;
            for(int i=0;i<repeat.Length;i++)repeat[i]=Math.Max(0,repeat[i]-dt);
            shock=Math.Max(0,shock-dt);
            if(!scares || Combat || health<=0) { shock=0; return; }
            if(silence>0) return;
            if(searching!=null || climb>0 || driver!=0)return;
            if(inside!=null && inside.id!=88)
            {
                if((events&8)==0 && inside.id==Parcel.Mercy && Roll(280)==0)
                    Trigger(8,"alarm",inside.x+2,inside.z+3,"A monitor sounds upstairs");
                else if((events&16)==0 && inside.id==Parcel.Market && Roll(310)==0)
                    Trigger(16,"interference",inside.x+3,inside.z+3,"The speaker repeats the closing announcement");
                else if((events&32)==0 && inside.id==130 && !camp.people[0].seen)
                    Trigger(32,"scratch",26.7f,44.5f,"A weak voice behind the west door");
                else Direct(dt);
                return;
            }
            if((events&1)==0 && X>5 && X<11 && Math.Abs(Z)<7)
                Trigger(1,"growl",15,3,"A cry from the clinic");
            else if((events&2)==0 && X>11.5f && X<20 && Math.Abs(Z)<4)
            {
                Trigger(2,"glass",17,2,"Glass breaks behind the counter");
                // An approaching responder comes from the northern road outside the active camera.
                enemies.Add(new Infected(200,11,24){tx=16,tz=2,intent=Intent.Investigate,memory=19});
            }
            else if((events&4)==0 && Kit && Home && !Open)
            {
                Trigger(4,"knock",4.6f,0,"Three knocks. Then silence.");
                Noise(4.6f,0,11,"door");
            }
        }
        void Trigger(int bit,string cue,float x,float z,string text)
        {
            events|=bit; silence=8; shock=.62f;
            Sound?.Invoke(cue,x,z); Tell(text);LogEntry(text);
        }
    }
}
