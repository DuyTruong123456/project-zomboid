namespace Greywood
{
    // The encounter ID and variant are persisted. Never derive attire from the
    // current position, current gait, HP, or random state (migrants retain clothes).
    public enum InfectedAttire { Civilian, Academic, Detention, Retail, Officer, FireCrew, Wilderness, Rain, Worksite, Patient, Listener, Shade, Mire, Authored }
    public static class InfectedAppearance
    {
        public static InfectedAttire Attire(int id,bool armored,bool firefighter,InfectedVariant variant)
        {
            if(id is Parcel.CinderStalker or Parcel.CinderCrawler or Parcel.CinderSubject or Parcel.CinderSoldier or Parcel.ContainmentDrifter or Parcel.CryptKeeper or Parcel.SwarmedCorpse)return InfectedAttire.Authored;
            if(firefighter)return InfectedAttire.FireCrew;
            if(armored)return InfectedAttire.Officer;
            switch(variant)
            {
                case InfectedVariant.Bramble:return InfectedAttire.Wilderness;
                case InfectedVariant.Wader:return InfectedAttire.Rain;
                case InfectedVariant.Caller:return InfectedAttire.Worksite;
                case InfectedVariant.WardDrifter:return InfectedAttire.Patient;
                case InfectedVariant.Listener:return InfectedAttire.Listener;
                case InfectedVariant.Shade:return InfectedAttire.Shade;
                case InfectedVariant.MireCrawler:return InfectedAttire.Mire;
            }
            // Rooms.cs creates institution occupants as 9000 + floor ID * 10 + index.
            int campus=(id-9000)/10;
            if(id>=9000)
            {
                if(campus==Parcel.School || campus==Parcel.School+400)return InfectedAttire.Academic;
                if(campus==Parcel.Prison || campus==Parcel.Prison+400)return InfectedAttire.Detention;
                if(campus==Parcel.Mall || campus==Parcel.Mall+400)return InfectedAttire.Retail;
            }
            return InfectedAttire.Civilian;
        }
        static uint Hash(int id)
        {
            unchecked{uint x=(uint)id+0x9e3779b9u;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);}
        }
        public static int Pattern(int id)=>(int)(Hash(id)%4);
        static readonly int[] Civilian={0x837667,0x75868b,0x78645d,0x727c66};
        static readonly int[] Hair={0x4b4239,0x756b58,0x3e3833,0x8a8274};
        static readonly int[] Denim={0x646a6a,0x555e66,0x776e5e,0x66675e};
        // Return -1 for materials intentionally unchanged, including skin, eyes
        // and scripted location-specific named subjects. No new materials.
        public static int Tint(InfectedAttire attire,int id,string material)
        {
            if(attire==InfectedAttire.Authored)return -1;
            int p=Pattern(id);
            if(material.StartsWith("Hair_"))return Hair[p];
            if(material=="Cloth_boots")return attire==InfectedAttire.FireCrew?0x4b4941:attire==InfectedAttire.Rain||attire==InfectedAttire.Mire?0x454f44:Denim[p];
            if(material=="Cloth_jeans")return attire switch {
                InfectedAttire.Officer=>0x424d58,InfectedAttire.FireCrew=>0x5d5141,InfectedAttire.Detention=>0x817568,
                InfectedAttire.Patient=>0x9caeaa,InfectedAttire.Rain=>0x506b70,InfectedAttire.Mire=>0x4f5b45,_=>Denim[p]};
            if(!material.StartsWith("Cloth_"))return -1;
            return attire switch {
                InfectedAttire.Civilian=>Civilian[p],InfectedAttire.Academic=>p%2==0?0x566677:0x827e6f,
                InfectedAttire.Detention=>p%2==0?0x9a7858:0x96826e,InfectedAttire.Retail=>p%2==0?0x685a62:0x5c7776,
                InfectedAttire.Officer=>0x465766,InfectedAttire.FireCrew=>0x8a7453,
                InfectedAttire.Wilderness=>p%2==0?0x677652:0x807356,InfectedAttire.Rain=>p%2==0?0x577f87:0x658581,
                InfectedAttire.Worksite=>p%2==0?0xa47d43:0x87714f,InfectedAttire.Patient=>p%2==0?0xb0c8c0:0xa7bbb5,
                InfectedAttire.Listener=>p%2==0?0x5c6470:0x68606a,InfectedAttire.Shade=>p%2==0?0x594951:0x535361,
                InfectedAttire.Mire=>p%2==0?0x536951:0x61745c,_=>-1};
        }
        // Existing seven specialized silhouettes stay intact. Only classic
        // humans get restrained clothing trim, at most two physical pieces.
        public static int TrimCount(InfectedAttire attire)=>attire switch {
            InfectedAttire.Civilian or InfectedAttire.Academic or InfectedAttire.Retail or InfectedAttire.Detention=>1,
            InfectedAttire.Officer or InfectedAttire.FireCrew=>2,_=>0};
    }
}
