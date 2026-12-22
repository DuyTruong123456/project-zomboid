using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class InfectedIndividualChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Infected individuals: "+why);}
        public static int[] GroupIds()=>new[]{1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16};
        static string Signature(InfectedAttire attire,int id)
        {
            string result="";
            foreach(string material in new[]{"Skin","Hair_short02","Cloth_jacket","Cloth_shirt","Cloth_tshirt","Cloth_hoodie","Cloth_jeans","Cloth_boots"})
                result+=InfectedAppearance.Tint(attire,id,material)+"/";
            return result+InfectedAppearance.Wear(id)+"/"+InfectedAppearance.WearTint(id);
        }
        public static void Postures()
        {
            var counts=new int[4];for(int id=100;id<300;id++)
            {
                int k=(int)InfectedPostureAppearance.Profile(id);counts[k]++;
                var pose=InfectedPostureAppearance.Pose(id,1.7f,1,1);var same=InfectedPostureAppearance.Pose(id,1.7f,1,1);
                Need(pose.SpinePitch==same.SpinePitch&&pose.LeftArm==same.LeftArm,"stable ordinary individual pose");
                var zero=InfectedPostureAppearance.Pose(id,1.7f,1,0);
                Need(zero.SpinePitch==0&&zero.SpineRoll==0&&zero.LeftArm==0&&zero.RightArm==0,"actual action blend zero");
                Need(Math.Abs(pose.SpinePitch)<=12&&Math.Abs(pose.SpineRoll)<=13&&Math.Abs(pose.LeftArm)<=23&&Math.Abs(pose.RightArm)<=23,"bounded upper-body offsets");
            }
            foreach(int n in counts)Need(n>30&&n<72,"genuine independent four-posture diversity");
            Need(InfectedPostureAppearance.Eligible(1,120,InfectedVariant.Classic,false,false,false)&&
                !InfectedPostureAppearance.Eligible(1,120,InfectedVariant.Classic,false,false,true)&&
                !InfectedPostureAppearance.Eligible(4,120,InfectedVariant.Classic,false,false,false)&&
                !InfectedPostureAppearance.Eligible(1,120,InfectedVariant.Listener,false,false,false)&&
                !InfectedPostureAppearance.Eligible(1,120,InfectedVariant.Classic,true,false,false),"actual injury, special and crawl exclusion");
            Console.WriteLine("Infected individual posture: four stable same-kind looks, bounded visual only, actual action/injury and specialized exclusions passed");
        }
        static void RegionalCrowdClothing()
        {
            var contexts=new HashSet<CrowdClothingContext>();int contextual=0;
            var g=new Expedition{ambientPopulation=AmbientPopulation.Crowded,scares=false};
            g.EnablePopulationRenewal();
            for(int d=0;d<9;d++)
            {
                int budget=g.SupplementalBudget(d),count=0;var colors=new HashSet<int>();
                for(int slot=0;slot<budget;slot++)
                {
                    int id=Expedition.SupplementalId(d,slot);var ctx=InfectedAppearance.CrowdContext(id);
                    int color=InfectedAppearance.CrowdTopTint(id);
                    if(ctx==CrowdClothingContext.Everyday){Need(color==-1,"ordinary fallback retains original palette");continue;}
                    contextual++;count++;contexts.Add(ctx);colors.Add(color);
                    Need(slot%3==1&&InfectedAppearance.Attire(id,false,false,InfectedVariant.Classic)==InfectedAttire.Civilian&&
                        InfectedAppearance.TrimCount(InfectedAttire.Civilian)==1,"same type and existing individual trim");
                    foreach(string channel in new[]{"Cloth_shirt","Cloth_hoodie","Cloth_jacket","Cloth_tshirt"})
                        Need(InfectedAppearance.Tint(InfectedAttire.Civilian,id,channel)==color,"stable same garment accent");
                    var actor=new Infected(id,1,2);string before=Signature(InfectedAttire.Civilian,id);
                    actor.x=130;actor.z=-150;actor.hp=2;
                    Need(Signature(InfectedAppearance.Attire(actor.id,false,false,actor.variant),actor.id)==before,"actual immutable identity despite travel and damage");
                }
                Need(d is 3 or 4?count==0:count>0&&count<=budget/3+1&&colors.Count>=Math.Min(2,count),"each eligible district bounded contextual variety");
            }
            Need(contexts.Count==7&&contextual==35&&InfectedAppearance.CrowdTopTint(100)==-1&&InfectedAppearance.CrowdTopTint(Parcel.CinderSoldier)==-1,
                "all seven actual originating district palettes and protected existing identities");
            Console.WriteLine("Regional crowd clothing: "+contextual+" actual configured ordinary IDs receive seven original district palettes; other actors and special roles unchanged");
        }
        public static void Run()
        {
            Postures();RegionalCrowdClothing();
            var signatures=new HashSet<string>();var trims=new HashSet<CivilianWear>();
            var top=new HashSet<int>();var skin=new HashSet<int>();var hair=new HashSet<int>();var trousers=new HashSet<int>();var shoes=new HashSet<int>();
            foreach(int id in GroupIds())
            {
                var a=InfectedAppearance.Attire(id,false,false,InfectedVariant.Classic);
                Need(a==InfectedAttire.Civilian&&InfectedAppearance.TrimCount(a)==1,"same actual Classic civilian type");
                Need(signatures.Add(Signature(a,id)),"distinct same-type material and trim combinations");
                var e=new Infected(id,8,20);string prior=Signature(a,id);e.x=55;e.z=-60;e.hp=12;e.stagger=.8f;
                Need(Signature(InfectedAppearance.Attire(e.id,e.armored,e.firefighter,e.variant),e.id)==prior,"same persistent ID retains outfit after movement and damage");
            }
            for(int id=1;id<=512;id++)
            {
                trims.Add(InfectedAppearance.Wear(id));top.Add(InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Cloth_shirt"));
                skin.Add(InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Skin"));hair.Add(InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Hair_short02"));
                trousers.Add(InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Cloth_jeans"));shoes.Add(InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Cloth_boots"));
            }
            Need(signatures.Count==16&&trims.Count==8&&top.Count==16&&skin.Count==8&&hair.Count==8&&trousers.Count==8&&shoes.Count==6,"actual independent swatch and physical wear diversity");
            var contrasts=new HashSet<int>();int brighter=0;
            for(int id=100;id<1100;id++)
            {
                int index=InfectedAppearance.ContrastIndex(id);
                if(index<0)continue;
                brighter++;contrasts.Add(InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Cloth_shirt"));
                int shade=InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Cloth_shirt");
                Need(shade==InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Cloth_hoodie"),"stable occasional recognisable color for visible outer garments");
            }
            Need(brighter>200&&brighter<300&&contrasts.Count==InfectedAppearance.CivilianContrastCount,"bounded 25 percent six washed colors, original muted majority");
            for(int i=0;i<InfectedAppearance.CivilianContrastCount;i++)
            {
                int id=InfectedAppearance.ContrastIdFor(1,"Walker",i);
                Need(id>0&&InfectedModelAppearance.Desired(1,id)=="Walker"&&InfectedAppearance.ContrastIndex(id)==i,"same exact Walker mesh all six accents");
            }
            var headwear=new HashSet<CivilianHeadwear>();int hats=0;
            for(int id=100;id<1100;id++)
            {
                var style=InfectedAppearance.Headwear(InfectedAttire.Civilian,id,1);
                if(style!=CivilianHeadwear.None){hats++;headwear.Add(style);}
                Need(InfectedAppearance.Headwear(InfectedAttire.Officer,id,1)==CivilianHeadwear.None&&InfectedAppearance.Headwear(InfectedAttire.Civilian,id,4)==CivilianHeadwear.None,"authored uniform and crawling exclusions");
            }
            Need(hats>200&&hats<300&&headwear.Count==3,"bounded independently varied headwear on ordinary same-kind infected");
            foreach(CivilianHeadwear style in Enum.GetValues(typeof(CivilianHeadwear)))
            {
                int id=InfectedAppearance.HeadwearIdFor(1,"Walker",style);
                Need(id>0&&InfectedModelAppearance.Desired(1,id)=="Walker"&&InfectedAppearance.Headwear(InfectedAttire.Civilian,id,1)==style,"exact same model across actual headwear variants");
            }
            var frames=new HashSet<CivilianEyewear>();int glasses=0;
            for(int id=100;id<1100;id++)
            {
                var style=InfectedAppearance.Eyewear(InfectedAttire.Civilian,id,1);
                if(style!=CivilianEyewear.None){glasses++;frames.Add(style);}
                Need(InfectedAppearance.Eyewear(InfectedAttire.Military,id,1)==CivilianEyewear.None&&
                    InfectedAppearance.Eyewear(InfectedAttire.Civilian,id,4)==CivilianEyewear.None,"special and crawling exclusion");
            }
            Need(glasses>150&&glasses<250&&frames.Count==3,"bounded independently varied three eyewear styles");
            foreach(CivilianEyewear style in Enum.GetValues(typeof(CivilianEyewear)))
            {
                int id=InfectedAppearance.EyewearIdFor(1,"Walker",style);
                Need(id>0&&InfectedModelAppearance.Desired(1,id)=="Walker"&&InfectedAppearance.Eyewear(InfectedAttire.Civilian,id,1)==style,"actual same model across eyewear");
            }
            foreach(int id in new[]{16550,16552,16553,16555})
                Need(InfectedAppearance.Attire(id,false,false,InfectedVariant.Classic)==InfectedAttire.Military,"actual authored former service role");
            Need(InfectedAppearance.Attire(16551,false,false,InfectedVariant.Listener)==InfectedAttire.Listener&&
                 InfectedAppearance.Attire(16554,false,false,InfectedVariant.WardDrifter)==InfectedAttire.Patient,"special Fort silhouettes preserved");
            Need(InfectedAppearance.Attire(Parcel.CinderSoldier,true,false,InfectedVariant.Classic)==InfectedAttire.Authored&&
                InfectedAppearance.Tint(InfectedAttire.Authored,Parcel.CinderSoldier,"Skin")==-1&&
                InfectedAppearance.Tint(InfectedAttire.Authored,Parcel.CinderSoldier,"Cloth_jacket")==-1,"named special subject unchanged");
            foreach(InfectedVariant variant in Enum.GetValues(typeof(InfectedVariant)))
                if(variant!=InfectedVariant.Classic)
                    Need(InfectedAppearance.Tint(InfectedAppearance.Attire(16100,false,false,variant),16100,"Skin")==-1,"distinct variant skin untouched");
            var fabricAssets=new HashSet<string>();
            foreach(var group in new[]{(1,"Walker","Cloth_shirt"),(1,"WalkerCivilianA","Cloth_hoodie"),(1,"WalkerCivilianB","Cloth_shirt"),(1,"WalkerCivilianC","Cloth_shirt"),(2,"Runner","Cloth_hoodie"),(2,"RunnerCivilianA","Cloth_shirt"),(2,"RunnerCivilianB","Cloth_hoodie"),(3,"Brute","Cloth_tshirt"),(3,"BruteCivilianA","Cloth_hoodie"),(4,"Crawler","Cloth_tshirt"),(4,"CrawlerCivilianA","Cloth_shirt")})
                foreach(InfectedFabricPattern pattern in Enum.GetValues(typeof(InfectedFabricPattern)))
                {
                    int id=InfectedFabricAppearance.IdFor(group.Item1,group.Item2,group.Item3,pattern);
                    Need(id>0&&InfectedModelAppearance.Desired(group.Item1,id)==group.Item2&&InfectedFabricAppearance.Pattern(InfectedAttire.Civilian,id,group.Item3)==pattern,"all three actual fabrics within each same model");
                    var asset=InfectedFabricAppearance.Asset(group.Item3,pattern);
                    if(asset!=null)fabricAssets.Add(asset);
                    foreach(InfectedAttire attire in Enum.GetValues(typeof(InfectedAttire)))
                        if(attire!=InfectedAttire.Civilian)Need(InfectedFabricAppearance.Pattern(attire,id,group.Item3)==InfectedFabricPattern.Plain,"special role stays original");
                    Need(InfectedFabricAppearance.Pattern(InfectedAttire.Civilian,id,"Cloth_jeans")==InfectedFabricPattern.Plain,"unsupported material unchanged");
                }
            Need(fabricAssets.Count==6,"bounded six original UV fabric maps");
            Console.WriteLine("Same-model infected fabric: plain, stripes and checks on every existing civilian model; six source UV maps");
            foreach(CivilianWear style in Enum.GetValues(typeof(CivilianWear)))
            {
                int id=InfectedAppearance.WearIdFor(1,"Walker",style);
                Need(id>0&&InfectedAppearance.Wear(id)==style&&InfectedModelAppearance.Desired(1,id)=="Walker","all eight physical woven trims on exactly the same model");
            }
            Console.WriteLine("Civilian sewn wear: all eight original distinct stable silhouettes on actual same Walker model");
            Console.WriteLine("Infected individuals: 16 unique same-class combinations, 16 tops/8 skin/8 hair/8 jeans/6 boots/8 physical trim styles, stable IDs and authored roles passed");
        }
    }
}
