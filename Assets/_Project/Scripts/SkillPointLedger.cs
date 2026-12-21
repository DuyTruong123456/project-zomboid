using System.Collections.Generic;
namespace Greywood
{
    public enum SkillLedgerKind { District, Landmark, Mission, FieldReport, Personal, Talent, Training }
    public readonly struct SkillLedgerEntry
    {
        public readonly SkillLedgerKind Kind;
        public readonly string Title;
        public readonly int Points,Rank;
        public SkillLedgerEntry(SkillLedgerKind kind,string title,int points,int rank=0)
        {Kind=kind;Title=title;Points=points;Rank=rank;}
        public string Category=>Kind switch
        {
            SkillLedgerKind.District=>"Discovered district",SkillLedgerKind.Landmark=>"Discovered landmark",
            SkillLedgerKind.Mission=>"Completed mission",SkillLedgerKind.FieldReport=>"Filed field report",
            SkillLedgerKind.Personal=>"Personal report",SkillLedgerKind.Training=>"Studied training notes",_=>"Talent rank"
        };
    }
    public sealed partial class Expedition
    {
        // Use the authoritative, immutable reward claim masks, not a duplicated
        // history or simulated replay. Invalid out-of-range bits are ignored.
        public List<SkillLedgerEntry> EarnedSkillLedger()
        {
            var rows=new List<SkillLedgerEntry>();
            int districts=skillPointDistricts&DistrictRewardMask;
            for(int i=0;i<County.Names.Length;i++)if((districts&(1<<i))!=0)
                rows.Add(new SkillLedgerEntry(SkillLedgerKind.District,explored?.Contains(i)==true?County.Names[i]:"Previously recorded discovery",1));
            int landmarks=skillPointLandmarks&Mask(SkillLandmarks.Length);
            for(int i=0;i<SkillLandmarks.Length;i++)if((landmarks&(1<<i))!=0)
            {
                int id=SkillLandmarks[i];
                // Historical claim still counts if a damaged save lost its visit
                // entry, but do not reveal a location that isn't in the visit ledger.
                string label=visited?.Contains(id)!=true?"Previously recorded discovery":id switch
                {-1=>"Clinic",Reedwater.ForestVisit=>"Alderbreak Forest",Reedwater.PondVisit=>"Reedwater Pond",_=>ByKey(id)?.name??"Previously recorded discovery"};
                rows.Add(new SkillLedgerEntry(SkillLedgerKind.Landmark,label,1));
            }
            int missions=skillPointMissions&Mask(MissionRewardCount);
            for(int i=0;i<MissionRewardCount;i++)if((missions&(1<<i))!=0)
                rows.Add(new SkillLedgerEntry(SkillLedgerKind.Mission,MissionClaimTitle(i),2));
            int leads=skillPointLeads&Mask(LeadRewardCount);
            for(int i=0;i<LeadRewardCount;i++)if((leads&(1<<i))!=0)
                rows.Add(new SkillLedgerEntry(SkillLedgerKind.FieldReport,FieldLeadName(RangerLead+i),1));
            if(skillPersonalStoryRewarded)
                rows.Add(new SkillLedgerEntry(SkillLedgerKind.Personal,HasPersonalStory?PersonalStoryTitle:"Personal story completed",3));
            AppendTrainingLedger(rows);
            return rows;
        }
        static string MissionClaimTitle(int index)
        {
            if(index>=0&&index<5)return ObjectiveInbox.InitialChapter(index);
            if(index>=5&&index<9)return CampaignTitle(index);
            return index switch
            {
                9=>"County survey",10=>"Clear five walkers",11=>"The storm aid call",
                12=>"Hiker rescue",13=>"Rowan relief",14=>"Regional recovery",
                15=>"Hospital medical production",16=>"Municipal water network",
                17=>"Roadside distress",18=>"Pump blackout relief",19=>"Community aid",
                _=>"Completed mission"
            };
        }
        public List<SkillLedgerEntry> SpentSkillLedger()
        {
            var rows=new List<SkillLedgerEntry>(TalentPathCount);
            for(int i=0;i<TalentPathCount;i++)
            {
                var path=(TalentPath)i;
                rows.Add(new SkillLedgerEntry(SkillLedgerKind.Talent,TalentName(path),TalentSpent(path),TalentRank(path)));
            }
            return rows;
        }
    }
}
