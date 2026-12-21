using System;
namespace Greywood
{
    public static class FirstNight
    {
        public static void Play(StartChallenge challenge=StartChallenge.Standard)
        {
            // The same movement and interaction calls as the player, with the starting population active.
            var g=new Expedition();
            if(challenge!=StartChallenge.Standard&&(!g.ChooseOrigin(SurvivorOrigin.Morgan)||!g.ChooseStartChallenge(challenge)))
                throw new Exception("Alternate first night setup failed");
            void Tick(float x,float z,bool use=false)
            {
                if(g.enemies.Exists(e=>e.hp>0 && g.Range(e.x,e.z)<3 && g.Clear(g.X,g.Z,e.x,e.z)))
                    g.Attack(g.rounds>0);
                g.Step((x+z)*.707107f,(z-x)*.707107f,false,false,use,1f/60);
            }
            void Go(float x,float z)
            {
                for(int i=0;i<500 && g.Range(x,z)>.13f;i++)
                {
                    float r=g.Range(x,z);
                    Tick((x-g.X)/r,(z-g.Z)/r);
                }
                if(g.Range(x,z)>.2f) throw new Exception("Unreachable "+x+","+z+" from "+g.X+","+g.Z);
                for(int i=0;i<22;i++) Tick(0,0);
            }
            Go(3,0); Tick(0,0,true);
            Go(13,0); Tick(0,0,true);
            Go(3,0); Tick(0,0,true);
            if(!g.Kit || !g.Done || g.kills==0) throw new Exception("Supply run failed");
            g.Barricade();
            Go(-1.65f,1.8f);
            g.Consume(Item.Water); g.Consume(Item.Food);
            if(g.bleeding>0) g.Consume(Item.Bandage);
            for(int i=0;i<390;i++) Tick(0,0);
            Tick(0,0,true);
            if(!g.rested || g.day!=2 || g.boards!=1 || g.health<=0)
                throw new Exception("First night failed "+g.notice+" boards "+g.boards);
        }
    }
}
