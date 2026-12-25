using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Greywood
{
    // Display-only localization: gameplay IDs, save state and raw radio log strings stay English.
    // New languages can be added here without changing the simulation or requiring a new save.
    public static partial class FieldLocalization
    {
        const int CacheLimit=4096;
        static readonly Dictionary<string,string> cache=new(StringComparer.Ordinal);
        static readonly Lazy<Dictionary<string,string>> folded=new(()=>{
            var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach(var pair in vi)result[pair.Key]=pair.Value;
            foreach(var pair in supplement)result.TryAdd(pair.Key,pair.Value);
            foreach(var pair in personalVi)result.TryAdd(pair.Key,pair.Value);
            foreach(var pair in blackoutVi)result.TryAdd(pair.Key,pair.Value);
            foreach(var pair in polishVi)result.TryAdd(pair.Key,pair.Value);
            return result;
        });
        static readonly Regex slot=new(@"\{(\d+)\}",RegexOptions.CultureInvariant);
        static readonly Regex separators=new(@"(\r?\n|[ ]+[•/·][ ]+)",RegexOptions.CultureInvariant);
        static readonly Regex word=new(@"[A-Za-z]+",RegexOptions.CultureInvariant);
        static readonly Regex spaces=new(@" +",RegexOptions.CultureInvariant);
        static bool HasLatin(string text)
        {
            foreach(char c in text)if(c is >= 'A' and <= 'Z' or >= 'a' and <= 'z')return true;
            return false;
        }
        static bool Exact(string value,out string translated)
        {
            if(vi.TryGetValue(value,out translated)||supplement.TryGetValue(value,out translated)||personalVi.TryGetValue(value,out translated)||blackoutVi.TryGetValue(value,out translated)||polishVi.TryGetValue(value,out translated))return true;
            if(!folded.Value.TryGetValue(value,out translated))return false;
            if(value.Equals(value.ToUpperInvariant(),StringComparison.Ordinal))translated=translated.ToUpperInvariant();
            return true;
        }

        // Roster labels include a changing skill counter. Translate the role
        // first instead of passing the composite English button to the phrase
        // resolver. Keep the contextual duty names short for the 3-column UI.
        public static string RosterDutyCaption(Duty duty,int skill,bool vietnamese)
        {
            string role=vietnamese?duty switch
            {
                Duty.Rest=>"Nghỉ",
                Duty.Farmer=>"Trồng trọt",
                Duty.Builder=>"Xây dựng",
                Duty.Guard=>"Canh gác",
                Duty.Water=>"Cấp nước",
                Duty.Cook=>"Nấu ăn",
                Duty.Medic=>"Y tá",
                Duty.Mechanic=>"Sửa chữa",
                Duty.Scavenger=>"Thu gom",
                _=>duty.ToString()
            }:duty.ToString();
            return role+"   "+skill.ToString(CultureInfo.InvariantCulture)+"/3";
        }

        public static string Translate(string value,bool vietnamese)
        {
            if(!vietnamese || string.IsNullOrEmpty(value))return value;
            if(Exact(value,out var direct))return direct;
            if(!HasLatin(value))return value;
            lock(cache)
            {
                if(cache.TryGetValue(value,out var result))return result;
                result=Resolve(value,0);
                if(cache.Count>=CacheLimit)cache.Clear(); // time, inventory, and radio counters update continually
                cache[value]=result;return result;
            }
        }
        public static string Journal(string line,bool vietnamese)
        {
            if(!vietnamese||string.IsNullOrEmpty(line))return line;
            int start=line.IndexOf("    ",StringComparison.Ordinal);
            return start<0?Translate(line,true):line.Substring(0,start+4)+Translate(line.Substring(start+4),true);
        }
        static string Resolve(string value,int depth)
        {
            if(value.Length==0||depth>=6||!HasLatin(value))return value;
            if(Exact(value,out var exact))return exact;
            string trimmed=value.Trim();
            if(trimmed.Length==0)return value;
            if(trimmed.Length!=value.Length)
            {
                int start=value.IndexOf(trimmed,StringComparison.Ordinal);
                return value.Substring(0,start)+Resolve(trimmed,depth+1)+value.Substring(start+trimmed.Length);
            }
            if(TryDistanceHud(value,depth,out string distance))return distance;
            foreach(var template in templates.Value)
            {
                if(template.TryMatch(value,depth,out string translated))return translated;
            }
            // A composite HUD row is formed from separately stored labels (sometimes already
            // localized), separators, and counters. Translate only recognizable components.
            // Names, custom pins, values, units and coordinates stay intact.
            var parts=separators.Split(value);
            if(parts.Length<=1)return value;
            for(int i=0;i<parts.Length;i+=2)parts[i]=Resolve(parts[i],depth+1);
            return string.Concat(parts);
        }
        sealed class Phrase
        {
            readonly string target,anchor;
            readonly Regex pattern;
            readonly int groups;
            public Phrase(string source,string target)
            {
                this.target=target;
                var body=new StringBuilder("^");
                int offset=0,index=0;
                string longest="";
                void Literal(string value)
                {
                    // UI widths are padded with varying numbers of spaces. Match the words,
                    // not the width, but still anchor both ends of the original template.
                    foreach(Match m in word.Matches(value))
                        if(m.Length>longest.Length)longest=m.Value;
                    body.Append(spaces.Replace(Regex.Escape(value).Replace("\\ "," ")," +"));
                }
                foreach(Match m in slot.Matches(source))
                {
                    Literal(source.Substring(offset,m.Index-offset));
                    int id=int.Parse(m.Groups[1].Value,CultureInfo.InvariantCulture);
                    body.Append("(?<s").Append(id).Append(">.+?)");
                    index=Math.Max(index,id+1);offset=m.Index+m.Length;
                }
                Literal(source.Substring(offset));body.Append('$');
                pattern=new Regex(body.ToString(),RegexOptions.CultureInvariant|RegexOptions.Singleline);
                groups=index;anchor=longest;
            }
            public bool TryMatch(string value,int depth,out string translated)
            {
                translated=null;
                if(anchor.Length>0 && value.IndexOf(anchor,StringComparison.Ordinal)<0)return false;
                var match=pattern.Match(value);
                if(!match.Success)return false;
                var values=new object[groups];
                for(int i=0;i<groups;i++)values[i]=Resolve(match.Groups["s"+i].Value,depth+1);
                translated=string.Format(CultureInfo.InvariantCulture,target,values);return true;
            }
        }
        // Regex creation is deferred until needed. No pattern or cache participates in a save game.
        static readonly Lazy<Phrase[]> templates=new(()=>polishPatterns.Concat(patternPairs.Where(pair=>pair.source!="{0}  {1} m{2}")).Select(pair=>new Phrase(pair.source,pair.target)).ToArray());
    }
}
