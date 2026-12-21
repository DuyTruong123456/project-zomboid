namespace Greywood
{
    // Appearance is independent of enemy kind, movement, damage, game RNG,
    // current district, health and save payload. Same ID keeps original look.
    public static class InfectedModelAppearance
    {
        public static string BaseModel(int kind)=>kind switch {0=>"Resident",1=>"Walker",2=>"Runner",3=>"Brute",4=>"Crawler",_=>"Walker"};
        static uint Salt(int id)
        {
            unchecked{uint x=(uint)id^0xb5297a4du;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);}
        }
        public static string Desired(int kind,int id,bool armored=false,bool firefighter=false,InfectedVariant variant=InfectedVariant.Classic)
        {
            string original=BaseModel(kind);
            if(kind<1||kind>4||armored||firefighter||variant!=InfectedVariant.Classic||
                InfectedAppearance.Attire(id,armored,firefighter,variant)==InfectedAttire.Authored)return original;
            uint roll=Salt(id);
            return kind switch {
                1=>(roll%4) switch{1=>"WalkerCivilianA",2=>"WalkerCivilianB",3=>"WalkerCivilianC",_=>original},
                2=>(roll%3) switch{1=>"RunnerCivilianA",2=>"RunnerCivilianB",_=>original},
                3=>roll%2==1?"BruteCivilianA":original,
                4=>roll%2==1?"CrawlerCivilianA":original,_=>original};
        }
        public static int IdFor(int kind,string model,int ordinal=0)
        {
            for(int id=100;id<3000;id++)if(Desired(kind,id)==model)
            {if(ordinal--<=0)return id;}
            return -1;
        }
    }
}
