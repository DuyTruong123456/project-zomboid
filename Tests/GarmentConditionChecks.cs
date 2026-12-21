using System;
using Greywood;
public static class GarmentConditionChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Garment condition: "+why);}
    static Expedition At(float x,float z,int day=1,float minutes=450)
    {
        var g=new Expedition{X=x,Z=z,day=day,minutes=minutes,scares=false,silence=999};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.Refresh(true);g.Travel(0);return g;
    }
    static Expedition Hit(int coatWear)
    {
        var g=At(0,0,1,750);g.Open=true;g.obstacles.Clear();
        g.gear[1]=(int)Item.Coat+1;g.gear[2]=(int)Item.Jeans+1;g.gear[3]=(int)Item.Boots+1;g.damage[1]=coatWear;
        g.enemies.Add(new Infected(991,.7f,0));
        for(int i=0;i<30;i++)g.Think(.02f,false);
        Need(g.bleeding==1,"actual accepted bite");g.enemies.Clear();return g;
    }
    public static void Run()
    {
        var full=Hit(0);var worn=Hit(100);
        Need(full.health==92&&worn.health==89&&full.damage[1]==6&&full.damage[2]==2&&full.damage[3]==0,"intact protection unchanged and actual ground bite wears clothes");
        Need(worn.damage[1]==100&&worn.gear[1]==(int)Item.Coat+1&&worn.Armor<full.Armor,"fully worn clothing never deleted, reduced armor");
        var fresh=At(-90,49);var torn=At(-90,49);
        fresh.gear[1]=torn.gear[1]=(int)Item.Coat+1;torn.damage[1]=100;
        fresh.Advance(108);torn.Advance(108);
        Need(fresh.damage[1]==2&&torn.damage[1]==100&&fresh.wetness<torn.wetness*.5f&&fresh.chill<torn.chill*.6f,"actual outdoor harsh rain slowly wears coat and condition affects weather");
        var boots=At(Reedwater.X+8.7f,Reedwater.Z+1.64f,2,760);var wornBoots=At(Reedwater.X+8.7f,Reedwater.Z+1.64f,2,760);
        boots.gear[3]=wornBoots.gear[3]=(int)Item.Boots+1;wornBoots.damage[3]=100;
        boots.Advance(24);wornBoots.Advance(24);
        Need(boots.ShoreWading&&boots.wetness<wornBoots.wetness&&boots.damage[3]>=1&&wornBoots.damage[3]==100,"actual wading wears boots, worn boots lose protection");
        var sheltered=At(0,0);sheltered.gear[1]=(int)Item.Coat+1;sheltered.Advance(108);
        Need(sheltered.RainCover&&sheltered.damage[1]==0,"sheltered rain no exposure wear");
        var g=At(-90,49);g.gear[1]=(int)Item.Coat+1;g.damage[1]=80;g.bag.Add(Item.Cloth);
        Need(g.MendWornGarment(1)=="Return to a safe shelter table or camp workshop"&&g.bag.Count(Item.Cloth)==1&&g.damage[1]==80,"remote mending refused");
        var table=g.shelter.Find(Fixture.Table);g.X=g.CameraX=table.X;g.Z=g.CameraZ=table.Z-.85f;g.Refresh(true);g.Travel(0);
        g.enemies.Add(new Infected(992,g.X+.5f,g.Z));
        Need(g.MendWornGarment(1)=="Return to a safe shelter table or camp workshop"&&g.bag.Count(Item.Cloth)==1,"unsafe mending refused");g.enemies.Clear();
        float before=g.minutes;Need(g.MendWornGarment(1)=="Clothing mended"&&g.damage[1]==45&&g.bag.Count(Item.Cloth)==0&&Math.Abs(g.minutes-before-12)<.01f,"one finite cloth and twelve minutes repair real worn coat");
        Need(g.MendWornGarment(1)=="Need one cloth to mend clothing"&&g.damage[1]==45,"no free mending");
        g.Unequip(1);int slot=Array.IndexOf(g.bag.ids,(int)Item.Coat);
        Need(slot>=0&&g.bag.wear[slot]==45&&g.gear[1]==0,"actual unequip preserves condition");
        g.locker.Add(Item.Cloth);Need(g.MendPackedGarment(slot)=="Clothing mended"&&g.bag.wear[slot]==10&&g.locker.Count(Item.Cloth)==0,"finite local locker cloth on packed garment");
        g.Equip(slot);Need(g.gear[1]==(int)Item.Coat+1&&g.damage[1]==10&&g.GarmentProtection(1)>.89f,"actual re-equip preserves repaired condition");
        g.camp.claimed=true;g.camp.nextRaid=99;
        var workshop=new Installation{kind=Facility.Workshop,bay=0,placed=true,worldX=-7,worldZ=-4};g.camp.sites.Add(workshop);
        g.X=g.CameraX=-7;g.Z=g.CameraZ=-5;g.Refresh(true);g.Travel(0);g.locker.Add(Item.Cloth);
        Need(g.MendWornGarment(1)=="Clothing mended"&&g.damage[1]==0&&g.locker.Count(Item.Cloth)==0,"real ready workshop restores bounded remaining wear");
        g.locker.Add(Item.Cloth);Need(g.MendWornGarment(1)=="Clothing already in good condition"&&g.locker.Count(Item.Cloth)==1,"no spend on pristine clothing");
        Need(g.MendWornGarment(0)=="Select a real worn garment","helmet not silently changed");
        var stair=At(0,0,1,740);var hospital=stair.ByKey(Parcel.Mercy);var a=hospital.Find(Fixture.Stairs);
        stair.X=a.X;stair.Z=a.Z;stair.Refresh(true);stair.Travel(0);stair.gear[1]=(int)Item.Coat+1;
        var pursuer=new Infected(8801,a.X-.85f,a.Z){level=0,intent=Intent.Hunt,memory=5};stair.enemies.Add(pursuer);
        for(int i=0;i<20;i++)stair.Step(1,1,false,false,false,.0333f);
        Need(stair.WalkingStairs&&pursuer.stair.Active,"actual stair pursuit");
        for(int i=0;i<85;i++)stair.Step(0,0,false,false,false,.0333f);
        Need(stair.health<100&&stair.damage[1]>0&&stair.WalkingStairs,"actual stair bite also wears coat");
        var fraction=At(-90,49);fraction.gear[1]=(int)Item.Coat+1;fraction.Advance(30);
        float carry=fraction.coatExposureCarry;Need(carry>.6f&&carry<.7f&&fraction.damage[1]==0,"sub-point exposure retained");
        fraction.RestoreWeather();Need(fraction.coatExposureCarry==carry,"restore keeps valid fractional exposure");fraction.Advance(16);
        Need(fraction.damage[1]==1&&fraction.coatExposureCarry<.1f,"next actual exposure completes one wear point");
        Console.WriteLine("Garment condition: actual accepted bite, weather/wading protection and wear, safe finite cloth mending and equipment condition transfers passed");
    }
}
