using System;
namespace Greywood
{
    public readonly struct GardenPlantLook
    {
        public readonly int Crop,Stage,SoilColor,LeafColor,FruitColor,Overripe;
        public readonly float Height,Spread;
        public readonly bool Thirsty,Fruit;
        public GardenPlantLook(int crop,int stage,int soil,int leaf,int fruit,float height,float spread,bool thirsty,bool mature,int overripe)
        {Crop=crop;Stage=stage;SoilColor=soil;LeafColor=leaf;FruitColor=fruit;Height=height;Spread=spread;Thirsty=thirsty;Fruit=mature;Overripe=overripe;}
    }
    public static class GardenAppearance
    {
        static readonly int[] Leaf={0x587748,0x547b48,0x4e713b,0x7a8950,0x77904a,0x859968,0x597f52,0x697e41};
        static readonly int[] Fruit={0,0,0xc45136,0,0xbca65f,0,0x93a660,0xba7736};
        static readonly float[] Height={.23f,.24f,.48f,.29f,.77f,.20f,.51f,.17f};
        public static int Rows(bool economy)=>economy?3:6;
        public static int PieceCap(bool economy)=>economy?13:22;
        public static int Moisture(Installation s)=>s.wet<=0?0:s.wet<28?1:2;
        public static bool Fertile(Installation s)=>s.soil>=45;
        public static int Key(Installation s,bool economy)
        {
            if(s.kind!=Facility.Garden||!s.Ready)return 0;
            return 1+(s.crop+1)*5+Math.Max(0,Math.Min(5,s.Stage))*50+Moisture(s)*350+(Fertile(s)?1050:0)+(economy?2100:0)+s.HarvestLoss*4200+(s.Mulched?14000:0);
        }
        public static GardenPlantLook Look(Installation s)
        {
            int crop=s.Ready&&s.kind==Facility.Garden&&s.crop>=0&&s.crop<Leaf.Length?s.crop:-1;
            int stage=crop<0?0:Math.Max(1,Math.Min(5,s.Stage));
            int moisture=Moisture(s);
            bool fertile=Fertile(s),thirsty=moisture==0&&crop>=0&&stage<5;
            int soil=moisture==0?(fertile?0x776044:0x8d795c):moisture==1?(fertile?0x624b38:0x77614b):(fertile?0x44372d:0x59483a);
            float scale=.24f+stage*.152f;int overripe=s.HarvestLoss;
            int leaf=crop<0?0:thirsty?0x8b8050:overripe==2?0x8d774c:overripe==1?0x8b8755:Leaf[crop];
            int fruit=crop<0?0:overripe>0?0x9b774c:Fruit[crop];
            return new GardenPlantLook(crop,stage,soil,leaf,
                fruit,crop<0?0:Height[crop]*scale*(thirsty?.73f:1-overripe*.10f),
                crop<0?0:(crop==5?.29f:crop==7?.34f:.22f)*scale,thirsty,stage==5&&crop>=0&&Fruit[crop]!=0,overripe);
        }
    }
}
