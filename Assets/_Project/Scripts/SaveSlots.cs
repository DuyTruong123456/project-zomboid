using UnityEngine;
using System;
using System.IO;

namespace Greywood
{
    public static class SaveSlots
    {
        [Serializable] sealed class Record
        {
            public int version;
            public string data;
            public bool ended;
        }
        public static string PathFor(int slot)=>Path.Combine(Application.persistentDataPath,"greywood-"+slot+".json");
        public static bool Write(string path,Expedition run)
        {
            try
            {
                bool ended=run.hardcore && run.health<=0;
                if(!ended && run.health<=0) return false;
                var record=new Record{version=1,data=ended?"":JsonUtility.ToJson(run),ended=ended};
                string temp=path+".writing";
                File.WriteAllText(temp,JsonUtility.ToJson(record));
                if(File.Exists(path)) File.Replace(temp,path,null);
                else File.Move(temp,path);
                return true;
            }
            catch(Exception ex) { Debug.LogWarning(ex.Message); return false; }
        }
        public static Expedition Read(string path)
        {
            try
            {
                if(!File.Exists(path)) return null;
                var record=JsonUtility.FromJson<Record>(File.ReadAllText(path));
                if(record==null || record.version!=1 || record.ended || string.IsNullOrEmpty(record.data) ||
                    !record.data.Contains("\"collected\"") || !record.data.Contains("\"enemies\"")) return null;
                var g=new Expedition();
                JsonUtility.FromJsonOverwrite(record.data,g);
                if(g.entries==null || g.difficulty<0 || g.difficulty>3 || !(g.pressure>=.6f && g.pressure<=1.8f) || g.pistolWear<0 || g.pistolWear>100)return null;
                if(!(g.health>0 && g.health<=100 && Math.Abs(g.X)<=County.Edge && Math.Abs(g.Z)<=County.Edge &&
                    g.minutes>=0 && g.minutes<1440 && g.day>0 && g.bag.Valid() && g.locker.Valid()) ||
                    g.collected.Length<6 || g.collected.Length>Site.All.Length || g.enemies.Count>512 || !g.RestoreCounty()) return null;
                if(g.collected.Length<Site.All.Length) Array.Resize(ref g.collected,Site.All.Length);
                for(int i=0;i<g.collected.Length;i++)
                    if(g.collected[i]<0 || g.collected[i]>Site.All[i].loot.Length) return null;
                foreach(var e in g.enemies)
                {
                    if(e==null || !(Math.Abs(e.x)<=County.Edge && Math.Abs(e.z)<=County.Edge)) return null;
                    e.NormalizeVariant();e.CheckSearchSave();
                }
                g.RestoreStartChallenge();g.roamingLayoutCode=g.RoamingLayoutCode;g.RestoreWeather();g.RestoreWounds();g.RestoreMealUpset();g.RestoreThreatStress();g.RestorePlayerMood();g.RestorePlayerSkills();g.RestoreResidentTraining();g.RestoreRelationshipRecords();g.RestoreResidentTrauma();g.RestoreResidentHygiene();g.RestoreMedicalAppeal();g.RestoreForestGoods();g.RestoreHenReport();g.RestoreMaraWard();g.RestoreEliShift();g.RestoreMorganRefuge();g.RestoreIrisDispatch();g.RestoreNoaWaystation();g.RestoreCalderStation();g.RestoreInezRoute();g.RestoreAlderMap();g.RestoreNoaWinter();g.RestoreNoaWild();g.RestoreNoaTrace();g.RestoreEliWeather();g.RestoreEliGrid();g.RestoreEliBackup();g.RestoreCalderMill();g.RestoreCalderWeather();g.RestoreCalderRoad();g.RestoreIrisExit();g.RestoreIrisHandover();g.RestoreIrisReturn();g.RestoreMaraFollow();g.RestoreMaraField();g.RestoreMaraSupply();g.RestoreMorganLunch();g.RestoreMorganReading();g.RestoreMorganGarden();g.RestoreGardenDrought();g.RestoreColdChain();g.RestoreScrap();g.RestoreDuskWatch();g.CameraX=g.X; g.CameraZ=g.Z;
                return g;
            }
            catch(Exception) { return null; }
        }
    }
}
