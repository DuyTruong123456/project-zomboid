using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Stable append-only authored claim IDs, independent of arbitrary book
        // inventory or generic notes. Old saves have no claim until a real study.
        public int skillPointTraining;
        public const int TrainingNoteCount=4,TrainingStudyMinutes=8;
        public const string ColdStoreTrainingNote="Cold-store training notes",MaintenanceTrainingNote="Maintenance training log",SchoolTrainingNote="Willow preparedness notes";
        static readonly (int parcel,string label,string title,string lesson)[] TrainingNotes={
            (Parcel.Market,ColdStoreTrainingNote,ColdStoreTrainingNote,
                "Separate fresh and stale servings. Fresh prepared meals satisfy more hunger; moving food between bags and lockers does not reset freshness."),
            (Parcel.Mall+400,MaintenanceTrainingNote,MaintenanceTrainingNote,
                "A powered alarm goes quiet when its breaker is cut. Repair damaged gear at a workbench using scrap; a repair of sound gear gives no practice."),
            (Parcel.ObservationPost,"Observation log","Observation training notes",
                "The county weather changes on a regular calendar. Listen through a working radio for its six-hour outlook and seek cover when rain starts."),
            (Parcel.School+400,SchoolTrainingNote,SchoolTrainingNote,
                "Willow staff kept supplies for evacuation groups. Search actual containers before taking supplies. Bring a real library book to Maya only once she is safely settled.")
        };
        public int TrainingSkillPoints=>Bits(skillPointTraining&Mask(TrainingNoteCount));
        int TrainingNoteIndex(Fitting o)
        {
            if(o==null||o.house==null||o.kind!=Fixture.Note||o.state.removed||o.state.broken||
                ByKey(o.house.id)!=o.house||!o.house.items.Contains(o))return -1;
            for(int i=0;i<TrainingNotes.Length;i++)
                if(o.house.id==TrainingNotes[i].parcel&&o.label==TrainingNotes[i].label)return i;
            return -1;
        }
        public bool TrainingNoteAvailable(Fitting o)
        {
            int index=TrainingNoteIndex(o);
            return index>=0&&(skillPointTraining&(1<<index))==0;
        }
        void StudyTrainingNote(Fitting o)
        {
            int index=TrainingNoteIndex(o);
            if(index<0||(skillPointTraining&(1<<index))!=0)return;
            if(HandsBusy||driver!=0||boarding!=0||inside!=o.house||level!=o.house.Level||
                Range(o.X,o.Z)>2||!o.house.Sight(X,Z,o.X,o.Z)||!visited.Contains(o.house.below?.id??o.house.id))
            {Tell("Approach the training notes");return;}
            if(Combat||enemies.Exists(e=>e.level==level&&e.hp>0&&!e.wildDeer&&!e.zooHealthy&&Range(e.x,e.z)<4))
            {Tell("Clear threats before studying");return;}
            Advance(TrainingStudyMinutes);
            if(health<=0)return;
            int before=SkillPointsEarned;
            skillPointTraining|=1<<index;
            ReportSkillPoints(before,true);
            LogEntry("Training notes studied • "+TrainingNotes[index].title);
            Tell(TrainingNotes[index].lesson);LogEntry(notice);
        }
        void AppendTrainingLedger(List<SkillLedgerEntry> rows)
        {
            int claims=skillPointTraining&Mask(TrainingNoteCount);
            for(int i=0;i<TrainingNotes.Length;i++)if((claims&(1<<i))!=0)
            {
                var entry=TrainingNotes[i];var house=ByKey(entry.parcel);
                bool known=house!=null&&visited?.Contains(house.below?.id??house.id)==true;
                rows.Add(new SkillLedgerEntry(SkillLedgerKind.Training,known?entry.title:"Previously recorded training",1));
            }
        }
    }
}
