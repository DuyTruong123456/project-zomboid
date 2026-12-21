using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        GameObject[] forestHarvest;
        GameObject shorelineBuiltView;
        Renderer shorelineFlag;
        Material[] shorelineFlagColors;
        void BuildForestGoods()
        {
            forestHarvest=new GameObject[ForestGoods.All.Length];
            var leaf=WoodlandFinish("Forage broad leaf",0x456637,.12f);
            var pale=WoodlandFinish("Forage pale growth",0x86a356,.15f);
            var flower=WoodlandFinish("Wild yarrow cream",0xe3d5a1,.10f);
            var bark=WoodlandFinish("Salvage raw timber",0x8c6d42,.12f);
            var old=WoodlandFinish("Salvage weathered timber",0x5e594a,.16f);
            var metal=WoodlandFinish("Pond tin dipper",0x727c7b,.38f);
            var water=WoodlandFinish("Dipper dark interior",0x2e4d52,.2f);
            Transform Piece(Transform root,string name,PrimitiveType kind,Vector3 pos,Vector3 scale,Material skin,float yaw=0)
            {
                var obj=GameObject.CreatePrimitive(kind);obj.name=name;var t=obj.transform;t.SetParent(root,false);
                t.localPosition=pos;t.localScale=scale;t.localRotation=Quaternion.Euler(0,yaw,0);
                var c=obj.GetComponent<Collider>();c.enabled=false;Destroy(c);
                obj.GetComponent<Renderer>().sharedMaterial=skin;return t;
            }
            for(int i=0;i<ForestGoods.All.Length;i++)
            {
                var n=ForestGoods.All[i];var parent=new GameObject(n.Herb?"Forest herb patch "+i:"Weathered trail boards "+i).transform;
                parent.SetParent(reedwaterRoot,false);parent.localPosition=new Vector3(n.x,-.055f,n.z);
                var ready=new GameObject("Gatherable growth");ready.transform.SetParent(parent,false);forestHarvest[i]=ready;
                if(n.Herb)
                {
                    for(int j=0;j<9;j++)
                    {
                        float angle=j*2.399963f,r=.13f+.045f*j;
                        float x=Mathf.Cos(angle)*r,z=Mathf.Sin(angle)*r;
                        Piece(parent,"Low foliage",PrimitiveType.Sphere,new Vector3(x,.075f,z),new Vector3(.22f,.12f,.37f),leaf,j*47);
                        Piece(ready.transform,"Fresh stem",PrimitiveType.Cylinder,new Vector3(x,.165f,z),new Vector3(.023f,.16f,.023f),pale);
                        Piece(ready.transform,"Bright yarrow head",PrimitiveType.Sphere,new Vector3(x,.34f,z),new Vector3(.12f,.055f,.12f),flower);
                    }
                }
                else
                {
                    Piece(parent,"Left-over trail slat",PrimitiveType.Cube,new Vector3(0,.028f,0),new Vector3(.9f,.065f,.195f),old,18);
                    for(int j=0;j<4;j++)
                        Piece(ready.transform,"Salvageable board",PrimitiveType.Cube,new Vector3((j%2-.5f)*.18f,.085f+j*.038f,(j%2-.5f)*.11f),
                            new Vector3(.81f+.12f*(j%2),.07f,.19f),j%2==0?bark:old,j*11-12);
                }
            }
            var dock=new GameObject("Pond collection station").transform;dock.SetParent(reedwaterRoot,false);
            dock.localPosition=new Vector3(ForestGoods.WaterX,.055f,ForestGoods.WaterZ+.54f);
            Piece(dock,"Dipper metal body",PrimitiveType.Cylinder,new Vector3(0,.13f,0),new Vector3(.30f,.14f,.30f),metal);
            Piece(dock,"Dipper interior",PrimitiveType.Cylinder,new Vector3(0,.272f,0),new Vector3(.26f,.006f,.26f),water);
            Piece(dock,"Dipper handle",PrimitiveType.Cube,new Vector3(.10f,.34f,0),new Vector3(.03f,.034f,.29f),metal);
            Piece(dock,"Water station post",PrimitiveType.Cube,new Vector3(.43f,.35f,0),new Vector3(.085f,.70f,.085f),old);
            Piece(dock,"Raw water board",PrimitiveType.Cube,new Vector3(.43f,.63f,0),new Vector3(.74f,.22f,.08f),bark);
            var tag=new GameObject("RAW WATER").AddComponent<TextMesh>();tag.transform.SetParent(dock,false);
            tag.transform.localPosition=new Vector3(.43f,.63f,-.052f);tag.anchor=TextAnchor.MiddleCenter;tag.alignment=TextAlignment.Center;
            tag.fontSize=46;tag.characterSize=.047f;tag.text="RAW WATER";tag.color=Tint(0xe8e4c7);
            var fish=new GameObject("Boardwalk fishing station").transform;fish.SetParent(reedwaterRoot,false);
            fish.localPosition=new Vector3(ForestGoods.FishX,.055f,ForestGoods.FishZ-.47f);
            Piece(fish,"Fishing sign post",PrimitiveType.Cube,new Vector3(0,.37f,0),new Vector3(.085f,.74f,.085f),old);
            Piece(fish,"Fishing sign board",PrimitiveType.Cube,new Vector3(0,.66f,0),new Vector3(.71f,.22f,.08f),bark);
            var fishingTag=new GameObject("FISHING").AddComponent<TextMesh>();fishingTag.transform.SetParent(fish,false);
            fishingTag.transform.localPosition=new Vector3(0,.66f,-.052f);fishingTag.anchor=TextAnchor.MiddleCenter;fishingTag.alignment=TextAlignment.Center;
            fishingTag.fontSize=46;fishingTag.characterSize=.047f;fishingTag.text="FISHING";fishingTag.color=Tint(0xe8e4c7);
            // Fictional shoreline service marker; no functional real-world
            // catching equipment is modeled. The state marker is only art.
            var station=new GameObject("Shoreline station marker").transform;station.SetParent(reedwaterRoot,false);
            station.localPosition=new Vector3(ShorelineStation.X,.055f,ShorelineStation.Z);
            Piece(station,"Station marker post",PrimitiveType.Cube,new Vector3(0,.28f,0),new Vector3(.09f,.56f,.09f),old);
            Piece(station,"Weathered station marker",PrimitiveType.Cube,new Vector3(0,.55f,0),new Vector3(.53f,.20f,.075f),bark);
            var stationTag=new GameObject("STATION").AddComponent<TextMesh>();stationTag.transform.SetParent(station,false);
            stationTag.transform.localPosition=new Vector3(0,.55f,-.048f);stationTag.anchor=TextAnchor.MiddleCenter;stationTag.alignment=TextAlignment.Center;
            stationTag.fontSize=40;stationTag.characterSize=.039f;stationTag.text="STATION";stationTag.color=Tint(0xe8e4c7);
            shorelineBuiltView=new GameObject("Prepared shoreline station");shorelineBuiltView.transform.SetParent(station,false);
            var built=shorelineBuiltView.transform;
            Piece(built,"Closed fictional service box",PrimitiveType.Cube,new Vector3(.18f,.10f,-.05f),new Vector3(.35f,.20f,.26f),metal);
            shorelineFlagColors=new[]{WoodlandFinish("Station idle",0x78827a,.15f),WoodlandFinish("Station waiting",0xba8d3a,.15f),WoodlandFinish("Station caught",0x83bd6f,.18f),WoodlandFinish("Station empty",0x754e43,.15f)};
            shorelineFlag=Piece(built,"Shoreline service status",PrimitiveType.Cube,new Vector3(.18f,.24f,-.05f),new Vector3(.17f,.09f,.17f),shorelineFlagColors[0]).GetComponent<Renderer>();
            shorelineBuiltView.SetActive(false);
        }
        void UpdateForestGoods()
        {
            if(forestHarvest==null)return;
            if(shorelineBuiltView)
            {
                shorelineBuiltView.SetActive(game.shorelineStationBuilt);
                if(shorelineFlag&&shorelineFlagColors!=null)shorelineFlag.sharedMaterial=shorelineFlagColors[Mathf.Clamp(game.shorelineStationState,0,3)];
            }
            for(int i=0;i<forestHarvest.Length;i++)
                if(forestHarvest[i].activeSelf!=game.ForestNodeReady(i))forestHarvest[i].SetActive(game.ForestNodeReady(i));
        }
    }
}
