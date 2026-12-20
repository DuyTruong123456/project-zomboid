using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        public int[] dutyPractice=new int[9],dutyPracticeToday=new int[9];
        public int dutyPracticeDay;
        public int Practice(Duty role)=>dutyPractice!=null && (uint)role<dutyPractice.Length?dutyPractice[(int)role]:0;
        public int PracticeToday(Duty role,int day)=>dutyPracticeDay==day && dutyPracticeToday!=null && (uint)role<dutyPracticeToday.Length?dutyPracticeToday[(int)role]:0;
        public int Skill(Duty role)=>Math.Min(3,NaturalSkill(role)+Practice(role)/4);
        public int PracticeTarget(Duty role)=>Skill(role)>=3?0:(Skill(role)-NaturalSkill(role)+1)*4;
        public void RestoreTraining(int day)
        {
            if(dutyPractice==null)dutyPractice=new int[9];else if(dutyPractice.Length!=9)Array.Resize(ref dutyPractice,9);
            if(dutyPracticeToday==null)dutyPracticeToday=new int[9];else if(dutyPracticeToday.Length!=9)Array.Resize(ref dutyPracticeToday,9);
            for(int i=0;i<9;i++)
            {dutyPractice[i]=Math.Max(0,Math.Min((3-NaturalSkill((Duty)i))*4,dutyPractice[i]));dutyPracticeToday[i]=Math.Max(0,Math.Min(3,dutyPracticeToday[i]));}
            if(dutyPracticeDay!=day){Array.Clear(dutyPracticeToday,0,9);dutyPracticeDay=day;}
        }
        public bool PracticeOnce(Duty role,int day)
        {
            if(role==Duty.Rest || Skill(role)>=3)return false;
            if(dutyPractice==null || dutyPractice.Length!=9 || dutyPracticeToday==null ||
                dutyPracticeToday.Length!=9 || dutyPracticeDay!=day)RestoreTraining(day);
            int i=(int)role;
            if(dutyPracticeToday[i]>=3)return false;
            int old=Skill(role);
            dutyPractice[i]++;dutyPracticeToday[i]++;
            return Skill(role)>old;
        }
    }
    public sealed partial class Expedition
    {
        void PracticeDuty(Resident p,Duty role)
        {
            if(p.joined && !p.team && p.hp>0 && p.PracticeOnce(role,day))
                Milestone(p.Name+" improved "+role+" • "+p.Skill(role)+"/3");
        }
        internal void RestoreResidentTraining()
        {
            foreach(var p in camp.people)p.RestoreTraining(day);
        }
    }
}
