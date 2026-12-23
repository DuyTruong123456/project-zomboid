using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        ArtLibrary art;
        readonly List<Transform> masks=new();
        readonly List<Light> streetLights=new();
        readonly List<Transform> foliage=new();
        readonly List<Transform> streets=new();
        Transform terrainRoot;
        Vector2 lastRoadCenter=new(999,999);
        Transform[] supplies;
        Transform hinge,plank,kit,jamb;
        Transform homeRoof,clinicRoof;
        Light paraffin;
        float openness;
        Transform Put(string model,float x,float z,float y=.053f,float yaw=0,float scale=1,int variant=0)
            =>art.Place(model,new Vector3(x,y,z),yaw,scale,variant);
        Light Bulb(string name,Vector3 pos,Color color,float range,float intensity)
        {
            var light=new GameObject(name).AddComponent<Light>();
            light.transform.position=pos;light.type=LightType.Point;
            light.color=color;light.range=range;light.intensity=intensity;
            return light;
        }
        void Shelter()
        {
            homeRoof=Put("Roof",0,0,0);
            Put("Foundation",0,0,0);
            masks.Add(Put("Sash",0,4));
            masks.Add(Put("Wall",-4,0,.05f,90));
            Put("Sill",0,-4);
            foreach(int s in new[]{-1,1}) Put("HalfSill",4,s*2.5f,.05f,90);
            Put("Carpet",0,0,.052f);
            jamb=Put("Jamb",4,0,.04f,90);
            hinge=new GameObject("Hinged door").transform;
            hinge.position=new Vector3(4,0,.9f);
            Put("Entry",4,0,.045f,90).SetParent(hinge,true);
            plank=Put("Boards",4.22f,0,1.11f,90);
            Put("vintage_day_bed",-2.96f,1.86f,.05f,90,1.31f);
            Put("throw_pillows_01",-2.8f,2.77f,.72f,62,.87f);
            Put("painted_wooden_cabinet",-3.05f,-2.48f,.05f,90,1.26f);
            Put("vintage_oil_lamp",-2.92f,-2.39f,1.54f,-37,.7f);
            Put("vintage_radio_transceiver",-3.02f,-2.88f,1.54f,95,.58f);
            Put("painted_wooden_nightstand",-3.03f,-1.49f,.05f,90,1.2f);
            Put("plastic_bottle_gallon",-3.06f,-1.53f,.8f,128,.9f);
            paraffin=Bulb("Paraffin",new Vector3(-2.65f,1.88f,-2.31f),Tint(0xffa24d),6,3.2f);
            Put("industrial_wall_lamp",-3.78f,.1f,1.75f,90);
        }
        void Clinic()
        {
            clinicRoof=Put("Roof",16,0,0);
            Put("Foundation",16,0,0,0,1,1);
            masks.Add(Put("Wall",16,4,.05f,0,1,1));
            masks.Add(Put("Sash",20,0,.05f,90,1,1));
            Put("Cross",15,3.76f,1.38f,0,2.53f);
            var table=Put("wooden_table_02",14,0,.05f,90);
            table.localScale=new Vector3(2.05f,1.1f,1.48f);
            kit=Put("medical_box",14,0,.94f,39,1.46f);
            Put("Cross",14,0,1.09f,0,.65f).SetParent(kit,true);
            kit.GetChild(kit.childCount-1).rotation=Quaternion.Euler(90,39,0);
            Put("wheelchair_01",17.2f,2.29f,.05f,-49);
            Put("painted_wooden_shelves",17.97f,3.48f,.05f,0,1.35f);
            Put("industrial_wall_lamp",16,3.78f,1.8f);
            streetLights.Add(Bulb("Emergency",new Vector3(15,2.16f,3.2f),Tint(0xff7952),6,0));
        }
        void Stores()
        {
            supplies=new Transform[0];
        }
        void Landscape()
        {
            terrainRoot=new GameObject("Exterior terrain").transform;
            for(int i=-3;i<=3;i++)for(int j=-3;j<=3;j++)Put("Land",i*84,j*84,0).SetParent(terrainRoot,true);
            for(int i=-27;i<=27;i++)
            {
                foreach(int lane in County.RoadsX){var palette=RegionalRoadAppearance.At(true,lane,i);var tile=Put("Street",lane,9*i,0,variant:palette.Variant);tile.SetParent(terrainRoot,true);ClipStreetJunctionArm(tile,true,i);streets.Add(tile);}
                foreach(int lane in County.RoadsZ){var palette=RegionalRoadAppearance.At(false,lane,i);var tile=Put("Street",9*i,lane,.013f,90,variant:palette.Variant);tile.SetParent(terrainRoot,true);ClipStreetJunctionArm(tile,false,i);streets.Add(tile);}
            }
            BuildStreetIntersections();
            foreach(int cross in new[]{-7,0,9}) Put("Zebra",8,cross,0);
            foreach(int side in new[]{-1,1})
            {
                for(int i=-2;i<=2;i++)
                {
                    float x=8+side*3.37f,z=12*i+side*4.67f;
                    Put("street_lamp_01",x,z,0,side*90);
                    streetLights.Add(Bulb("Streetlight",new Vector3(x-side*.26f,3.26f,z),Tint(0xffc483),7,0));
                    if(i%2==0)
                    {
                        Put("metal_trash_can",x,z+1.17f,.04f,90,.88f);
                        Put("trashbag",x+.21f,z+1.88f,.04f,72,1.2f);
                    }
                }
            }
            var random=new System.Random(761);
            float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            for(int i=0;i<630;i++)
            {
                float x=Rand(-237,237),z=Rand(-237,237);
                if(Mathf.Abs(x)<95 && Mathf.Abs(z)<95 || Reedwater.InForest(x,z)) continue;
                if(County.StreetDistance(x,z)<5 || game.parcels.Exists(h=>Mathf.Abs(h.x-x)<h.w+2 && Mathf.Abs(h.z-z)<h.d+2))continue;
                if(i%2==0)
                {
                    float yaw=Rand(0,360),size=Rand(2.4f,5.8f);
                    if(RegionalVegetation.KeepPine(x,z,i)&&SceneryClearance.BuildingFree(game.parcels,x,z,Mathf.Max(2,.57f*size)))foliage.Add(Put("pine_sapling_small",x,z,-.18f,yaw,size));
                }
            }
            BuildReedwater();
            for(int i=0;i<530;i++)
            {
                float x=Rand(-30,30),z=Rand(-29,29);
                if(Mathf.Abs(x-8)<4) continue;
                if(Mathf.Abs(x)>25 || Mathf.Abs(z)>23)
                {
                    if(i%2==0 && Mathf.Abs(x-8)>4 && Mathf.Abs(z)<26)
                    {
                        float yaw=Rand(0,360),size=Rand(2.5f,5.7f);
                        if(RegionalVegetation.KeepPine(x,z,1000+i)&&SceneryClearance.BuildingFree(game.parcels,x,z,Mathf.Max(2,.57f*size)))foliage.Add(Put("pine_sapling_small",x,z,-.2f,yaw,size));
                    }
                    continue;
                }
                if(Mathf.Abs(x-16*Mathf.Round(x/16))<4.35f && Mathf.Abs(z-14*Mathf.Round(z/14))<4.35f) continue;
                string plant=i%7==0?"fern_02":i%2==0?"grass_medium_01":"weed_plant_02";
                float plantYaw=Rand(0,360),plantSize=plant=="fern_02"?Rand(.6f,1.4f):Rand(1.5f,3.4f);
                if(SceneryClearance.BuildingFree(game.parcels,x,z,Mathf.Max(.25f,plantSize*.24f)))foliage.Add(Put(plant,x,z,-.115f,plantYaw,plantSize));
                if(i%9==0 && Mathf.Abs(z)>5 && Mathf.Abs(x)>5)
                {
                    float yaw=Rand(0,360),size=Rand(1.45f,2.45f);
                    if(RegionalVegetation.KeepPine(x,z,2000+i)&&SceneryClearance.BuildingFree(game.parcels,x,z,Mathf.Max(1.15f,size*.57f)))foliage.Add(Put("pine_sapling_small",x,z,-.15f,yaw,size));
                }
            }
        }
    }
}
