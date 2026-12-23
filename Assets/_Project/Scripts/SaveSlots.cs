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
            public bool ended,streetSetbacks;
        }
        const string LegacyMacProduct="After the Fall";
        public static string ResolveSaveRoot(string current,string legacy)
        {
            // Never overwrite or combine independent slot directories. Existing
            // migrated users continue writing the original actual save files.
            bool HasSlots(string root)
            {
                if(string.IsNullOrEmpty(root)||!Directory.Exists(root))return false;
                for(int i=1;i<=3;i++)if(File.Exists(Path.Combine(root,"greywood-"+i+".json")))return true;
                return false;
            }
            return HasSlots(current)||!HasSlots(legacy)?current:legacy;
        }
        public static string SaveRoot()
        {
            string current=Application.persistentDataPath;
            if(Application.platform is RuntimePlatform.OSXPlayer or RuntimePlatform.OSXEditor)
            {
                string parent=Path.GetDirectoryName(current);
                if(!string.IsNullOrEmpty(parent)&&Path.GetFileName(parent)=="Greywood")
                    return ResolveSaveRoot(current,Path.Combine(parent,LegacyMacProduct));
            }
            return current;
        }
        public static string PathFor(int slot)=>Path.Combine(SaveRoot(),"greywood-"+slot+".json");
        public static string LegacyMacPreferences()
        {
            if(Application.platform!=RuntimePlatform.OSXPlayer||Application.productName==LegacyMacProduct)return null;
            try
            {
                // Read ONLY the original game's one known preference key,
                // never change the old domain or any other user's data.
                using var process=new System.Diagnostics.Process();
                process.StartInfo=new System.Diagnostics.ProcessStartInfo("/usr/bin/defaults","read \"unity.Greywood.After the Fall\" field-ui"){
                    UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,CreateNoWindow=true};
                if(!process.Start())return null;
                string value=process.StandardOutput.ReadToEnd();
                if(!process.WaitForExit(1500)||process.ExitCode!=0)return null;
                value=value.Trim();
                return value.StartsWith("{",StringComparison.Ordinal)&&value.EndsWith("}",StringComparison.Ordinal)?value:null;
            }
            catch(Exception){return null;}
        }
        public static bool Write(string path,Expedition run)
        {
            try
            {
                bool ended=run.hardcore && run.health<=0;
                if(!ended && run.health<=0) return false;
                var record=new Record{version=1,streetSetbacks=true,data=ended?"":JsonUtility.ToJson(run),ended=ended};
                string temp=path+".writing";
                File.WriteAllText(temp,JsonUtility.ToJson(record));
                if(File.Exists(path)) File.Replace(temp,path,null);
                else File.Move(temp,path);
                return true;
            }
            catch(Exception ex) { Debug.LogWarning(ex.Message); return false; }
        }
        // Fixture changes are relative to their authored base, but people,
        // loose items and settlement installations use absolute coordinates.
        static void MoveLegacyInteriors(Expedition g)
        {
            void Move(ref float x,ref float z,int floor)
            {
                foreach(var h in g.parcels)
                {
                    if(floor!=0 && h.above?.id!=floor)continue;
                    var (dx,dz)=County.Setback(h.id);
                    if((dx==0&&dz==0)||!h.Contains(x+dx,z+dz))continue;
                    x+=dx;z+=dz;return;
                }
            }
            Move(ref g.X,ref g.Z,g.level);
            foreach(var e in g.enemies)Move(ref e.x,ref e.z,e.level);
            foreach(var p in g.camp.people)Move(ref p.x,ref p.z,p.level);
            foreach(var c in g.changes)if(c.id>=100000)Move(ref c.x,ref c.z,c.level);
            foreach(var b in g.outposts)
            {
                var (dx,dz)=County.Setback(b.id);
                foreach(var site in b.sites)if(site.placed){site.worldX+=dx;site.worldZ+=dz;}
            }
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
                if(!record.streetSetbacks)MoveLegacyInteriors(g);
                if(g.entries==null || !Expedition.ValidDifficulty(g.difficulty) || !(g.pressure>=.6f && g.pressure<=1.8f) || g.pistolWear<0 || g.pistolWear>100)return null;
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
                g.RestoreStartChallenge();g.roamingLayoutCode=g.RoamingLayoutCode;g.RestoreWeather();g.RestoreWounds();g.RestoreMealUpset();g.RestoreThreatStress();g.RestorePlayerMood();g.RestorePlayerSkills();g.RestoreResidentTraining();g.RestoreRelationshipRecords();g.RestoreResidentTrauma();g.RestoreResidentHygiene();g.RestoreMedicalAppeal();g.RestoreForestGoods();g.RestoreHenReport();g.RestoreMaraWard();g.RestoreEliShift();g.RestoreMorganRefuge();g.RestoreIrisDispatch();g.RestoreNoaWaystation();g.RestoreCalderStation();g.RestoreInezRoute();g.RestoreAlderMap();g.RestoreNoaWinter();g.RestoreNoaWild();g.RestoreNoaTrace();g.RestoreEliWeather();g.RestoreEliGrid();g.RestoreEliBackup();g.RestoreCalderMill();g.RestoreCalderWeather();g.RestoreCalderRoad();g.RestoreIrisExit();g.RestoreIrisHandover();g.RestoreIrisReturn();g.RestoreMaraFollow();g.RestoreMaraField();g.RestoreMaraSupply();g.RestoreMorganLunch();g.RestoreMorganReading();g.RestoreMorganGarden();g.RestoreGardenDrought();g.RestoreColdChain();g.RestoreScrap();g.RestoreDuskWatch();g.RestorePopulationRenewal();g.RestoreAftermath();g.MaintainBabyNeeds();g.CameraX=g.X; g.CameraZ=g.Z;
                return g;
            }
            catch(Exception) { return null; }
        }
    }
}
