using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Reuses existing canopy/rush transforms. No new foliage geometry,
        // material duplication per plant, or changes to map/collision.
        sealed class WoodlandSway
        {
            public Transform node;public Vector3 position;
            public Quaternion rest;public int seed;public bool moved;
        }
        readonly List<WoodlandSway> woodlandTreeSway=new(),woodlandRushSway=new();
        Material[] boardwalkFinishes;
        Color[] boardwalkDry;
        BoardwalkFinish boardwalkLook;
        bool boardwalkInitialized;
        void RecordWoodlandPlant(Transform node,int seed,bool rush)
        {
            var item=new WoodlandSway{node=node,position=node.localPosition,rest=node.localRotation,seed=seed};
            (rush?woodlandRushSway:woodlandTreeSway).Add(item);
        }
        Material[] BoardwalkMaterialSet()
        {
            boardwalkFinishes=new[]{WoodlandFinish("Boardwalk dry oak",0x544639),
                WoodlandFinish("Boardwalk silver oak",0x867261),WoodlandFinish("Boardwalk worn oak",0x6d5847)};
            boardwalkDry=new Color[boardwalkFinishes.Length];
            for(int i=0;i<boardwalkFinishes.Length;i++)boardwalkDry[i]=boardwalkFinishes[i].color;
            return boardwalkFinishes;
        }
        void ResetWoodlandWind(List<WoodlandSway> list)
        {
            foreach(var plant in list)if(plant.moved&&plant.node)
            {plant.node.localRotation=plant.rest;plant.moved=false;}
        }
        void UpdateWoodlandWeather(bool show)
        {
            if(!show)
            {
                ResetWoodlandWind(woodlandTreeSway);ResetWoodlandWind(woodlandRushSway);return;
            }
            var finish=WoodlandWeatherAppearance.Boardwalk(game.Raining,game.pondLevel);
            if(!boardwalkInitialized||boardwalkLook!=finish)
            {
                boardwalkInitialized=true;boardwalkLook=finish;
                for(int i=0;i<boardwalkFinishes.Length;i++)
                {
                    var dry=boardwalkDry[i];float shade=WoodlandWeatherAppearance.Shade(finish);
                    boardwalkFinishes[i].color=new Color(dry.r*shade,dry.g*shade,dry.b*shade,dry.a);
                    boardwalkFinishes[i].SetFloat("_Smoothness",WoodlandWeatherAppearance.Smoothness(finish));
                }
            }
            bool enabled=WoodlandWeatherAppearance.SwayEnabled(economy,prefs.quietCamera);
            void Move(List<WoodlandSway> list,int cap,bool rush)
            {
                int active=0;
                foreach(var plant in list)
                {
                    bool animate=enabled&&active<cap&&plant.node.gameObject.activeSelf&&
                        WoodlandWeatherAppearance.Near(plant.position.x,plant.position.z,game.X,game.Z);
                    if(!animate)
                    {
                        if(plant.moved){plant.node.localRotation=plant.rest;plant.moved=false;}
                        continue;
                    }
                    float bend=WoodlandWeatherAppearance.Sway(clock,plant.seed,game.Raining,rush,false);
                    // Rotation relative to authored pose; trunk/root and all
                    // trail clearances remain fixed, no accumulation.
                    plant.node.localRotation=Quaternion.Euler(bend*.55f,0,bend)*plant.rest;
                    plant.moved=true;active++;
                }
            }
            Move(woodlandTreeSway,WoodlandWeatherAppearance.CanopyCap,false);
            Move(woodlandRushSway,WoodlandWeatherAppearance.RushCap,true);
        }
    }
}
