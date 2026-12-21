using System;

namespace Greywood
{
    public enum SurvivorOrigin { Morgan, ClinicAide, RailTechnician, ForestSurveyor }
    public static class SurvivorBackground
    {
        public const int Count=4;
        public static string Name(SurvivorOrigin id)=>id switch
        {SurvivorOrigin.ClinicAide=>"Mara Bell",SurvivorOrigin.RailTechnician=>"Eli Mercer",SurvivorOrigin.ForestSurveyor=>"Noa Vale",_=>"Morgan"};
        public static string Role(SurvivorOrigin id)=>id switch
        {SurvivorOrigin.ClinicAide=>"Clinic aide",SurvivorOrigin.RailTechnician=>"Rail technician",SurvivorOrigin.ForestSurveyor=>"Forest surveyor",_=>"County survivor"};
        public static string Context(SurvivorOrigin id)=>id switch
        {
            SurvivorOrigin.ClinicAide=>"Mara helped patients through Mercy's first crowded nights. The ward staff vanished after lockdown. She needs to know whether any of their work can be salvaged.",
            SurvivorOrigin.RailTechnician=>"Eli maintained the Sawtooth freight signal before the evacuation train never came. His last shift ended with an unfinished delivery and a dark signal.",
            SurvivorOrigin.ForestSurveyor=>"Noa mapped the Alderbreak trails and kept the ranger notebook. The flood cut the old routes. A safe crossing and useful plants may be all that's left of the last expedition.",
            _=>"Morgan survived the first dark night in a modest shelter. Before the outbreak, Willow Academy was a familiar landmark. A final roll call may reveal what happened to the neighborhood."
        };
        public static string StartKit(SurvivorOrigin id)=>id switch
        {
            SurvivorOrigin.ClinicAide=>"First aid rank 1 • Extra bandage and salve • 4 rounds • More fatigue",
            SurvivorOrigin.RailTechnician=>"Workshop rank 1 • Two scrap and one plank • 3 rounds • More thirst",
            SurvivorOrigin.ForestSurveyor=>"Trailcraft rank 1 • Equipped spear and extra water • 2 rounds • More hunger",
            _=>"Standard survival kit • 6 rounds • Balanced starting needs"
        };
        public static int Accent(SurvivorOrigin id)=>id switch
        {SurvivorOrigin.ClinicAide=>0x91c1bc,SurvivorOrigin.RailTechnician=>0xd39154,SurvivorOrigin.ForestSurveyor=>0x809867,_=>0xeab965};
    }

    public sealed partial class Expedition
    {
        // Append independent state, so pre-background saves retain Morgan's original tutorial.
        public int origin,personalStoryStage;
        public bool originChosen;
        public const int PersonalStoryTracking=5;
        public const int PersonalStoryEnd=4;
        public SurvivorOrigin Origin=>(SurvivorOrigin)origin;
        public string OriginRole=>SurvivorBackground.Role(Origin);
        public bool HasPersonalStory=>originChosen && origin>=0 && origin<SurvivorBackground.Count;
        public int PersonalStoryStage=>personalStoryStage;
        public bool PersonalStoryCompleted=>HasPersonalStory && personalStoryStage==PersonalStoryEnd;
        public bool PersonalStoryActive=>HasPersonalStory&&!PersonalStoryCompleted;
        public string PersonalStoryTitle=>Origin switch
        {
            SurvivorOrigin.ClinicAide=>"The last ward",
            SurvivorOrigin.RailTechnician=>"The unfinished delivery",
            SurvivorOrigin.ForestSurveyor=>"The trail notebook",
            _=>"The final roll call"
        };

        // Only called on construction from the New game menu; never reapplies on load.
        public bool ChooseOrigin(SurvivorOrigin id)
        {
            if(originChosen || elapsed!=0 || entries.Count!=0 || Stage!=0 || (uint)id>=SurvivorBackground.Count)return false;
            origin=(int)id;originChosen=true;
            switch(id)
            {
                case SurvivorOrigin.ClinicAide:
                    bag.Add(Item.Bandage);bag.Add(Item.Antiseptic);rounds=4;fatigue=30;
                    skillExperience[(int)PlayerSkill.Care]=4;break;
                case SurvivorOrigin.RailTechnician:
                    bag.Add(Item.Parts,2);bag.Add(Item.Wood);rounds=3;thirst=49;
                    skillExperience[(int)PlayerSkill.Workshop]=4;break;
                case SurvivorOrigin.ForestSurveyor:
                    if(bag.Add(Item.Spear))Equip(Array.IndexOf(bag.ids,(int)Item.Spear));
                    bag.Add(Item.Water);rounds=2;hunger=45;
                    skillExperience[(int)PlayerSkill.Trailcraft]=4;break;
            }
            return true;
        }
        public string PersonalStepLabel(int stage)
        {
            if(stage==3)return "Return to the shelter and record your story";
            return Origin switch
            {
                SurvivorOrigin.ClinicAide=>stage switch
                {0=>"Read the Mercy admissions note",1=>"Restore power and unlock the upstairs pharmacy",2=>"Recover an actual medical kit from the pharmacy",_=>""},
                SurvivorOrigin.RailTechnician=>stage switch
                {0=>"Read the Sawtooth freight manifest",1=>"Restore workshop power and test the freight signal",2=>"Recover fuel from the unlocked sealed reserve",_=>""},
                SurvivorOrigin.ForestSurveyor=>stage switch
                {0=>"Read the ranger cabin notebook",1=>"Survey the far end of the Reedwater boardwalk on foot",2=>"Gather forest herbs from an available trail node",_=>""},
                _=>stage switch{0=>"Read the principal’s key file at Willow Academy",1=>"Release the barricaded classroom upstairs",2=>"Search a student desk inside Class 2B",_=>""}
            };
        }
        public string PersonalStoryObjective=>PersonalStoryCompleted?"Personal story completed":PersonalStepLabel(personalStoryStage);
        void PersonalAdvance(int step)
        {
            if(!PersonalStoryActive || health<=0 || personalStoryStage!=step || step>=3)return;
            personalStoryStage++;
            Milestone(personalStoryStage==3?"Personal report ready • Return to the shelter":PersonalStoryObjective);
        }
        // Called only from the authorized Inspect branch.
        void PersonalStoryInspect(Fitting o)
        {
            if(!PersonalStoryActive || personalStoryStage!=0 || o.house==null || o.kind!=Fixture.Note)return;
            bool match=Origin switch {
                SurvivorOrigin.ClinicAide=>o.house.id==Parcel.Mercy && o==o.house.Find(Fixture.Note),
                SurvivorOrigin.RailTechnician=>o.house.id==RailYard.Id && o.label==RailYard.Manifest,
                SurvivorOrigin.ForestSurveyor=>o.house.id==Reedwater.Cabin && o==o.house.Find(Fixture.Note),
                _=>o.house.id==Parcel.School && o.label==Parcel.ClassFile};
            if(match)PersonalAdvance(0);
        }
        public void PersonalStoryProgress()
        {
            if(!PersonalStoryActive || health<=0)return;
            if(Origin==SurvivorOrigin.Morgan)
            {
                var upper=ByKey(Parcel.School)?.above;
                var gate=upper?.items.Find(o=>o.label=="Class 2B barricade");
                if(gate==null)return;
                if(personalStoryStage==1&&classKey&&!gate.state.locked)PersonalAdvance(1);
                else if(personalStoryStage==2&&level==upper.Level&&driver==0&&boarding==0&&
                    upper.Contains(X,Z)&&upper.Room(X,Z)==1&&
                    upper.items.Exists(o=>o.label=="Student desk"&&o.state.searched))
                    PersonalAdvance(2);
                return;
            }
            if(personalStoryStage!=1)return;
            if(Origin==SurvivorOrigin.ClinicAide && staffPass && pharmacyOpened)
                PersonalAdvance(1);
            else if(Origin==SurvivorOrigin.RailTechnician && freightManifestRead && SignalLive)
                PersonalAdvance(1);
            else if(Origin==SurvivorOrigin.ForestSurveyor && level==0 && driver==0 && boarding==0 && Reedwater.Pier(X,Z) && X<=Reedwater.PierStart+1.15f)
                PersonalAdvance(1);
        }
        // Only called after a successful real Take: no duplicate item or artificial loot.
        void PersonalStoryTake(Fitting o)
        {
            PersonalStoryProgress();
            if(!PersonalStoryActive || personalStoryStage!=2 || o.house==null)return;
            if(Origin==SurvivorOrigin.ClinicAide && pharmacyOpened && o.house.id==Parcel.WardFloor && o.kind==Fixture.Medicine && o.loot==Item.Kit)
                PersonalAdvance(2);
            else if(Origin==SurvivorOrigin.RailTechnician && SignalReady && o.id==RailYard.Cache && o.loot==Item.Fuel)
                PersonalAdvance(2);
        }
        // Only called after actual successful gathering from a ForestGoods node.
        void PersonalStoryGather(Item item)
        {
            PersonalStoryProgress();
            if(PersonalStoryActive && Origin==SurvivorOrigin.ForestSurveyor && personalStoryStage==2 && item==Item.Herbs)PersonalAdvance(2);
        }
        public bool TrackPersonalStory()
        {
            if(!PersonalStoryActive)return false;
            tracking=PersonalStoryTracking;pin=-1;ClearGuide();return true;
        }
        public bool FilePersonalStory()
        {
            if(!PersonalStoryActive || personalStoryStage!=3 || !FieldLeadHome)return false;
            personalStoryStage=PersonalStoryEnd;
            if(tracking==PersonalStoryTracking)tracking=0;
            Milestone("Personal story completed");AwardPersonalStoryOnce();
            LogEntry(Origin switch
            {
                SurvivorOrigin.ClinicAide=>"Mara's ward report: Mercy's work survives in every life we keep safe.",
                SurvivorOrigin.RailTechnician=>"Eli's manifest is closed: the freight line can serve people again, not an absent evacuation train.",
                SurvivorOrigin.ForestSurveyor=>"Noa's notebook is updated: the trails are more than an escape route; they can feed a home.",
                _=>"Morgan’s roll call: the classroom is open. The old names belong to a neighborhood worth rebuilding."
            });
            return true;
        }
        public bool PersonalStoryDestination(out float x,out float z)
        {
            x=z=0;if(!PersonalStoryActive)return false;
            if(personalStoryStage==3)return true;
            Fitting target=null;
            if(Origin==SurvivorOrigin.ClinicAide)
            {
                if(personalStoryStage==0)target=ByKey(Parcel.Mercy)?.Find(Fixture.Note);
                else
                {
                    var ward=ByKey(Parcel.WardFloor);
                    target=personalStoryStage==1 && (ward==null||!ward.Power)?ward?.Find(Fixture.Panel):ward?.Find(Fixture.Medicine);
                }
            }
            else if(Origin==SurvivorOrigin.RailTechnician)
            {
                var yard=ByKey(RailYard.Id);
                target=personalStoryStage==0?yard?.Find(Fixture.Note):personalStoryStage==1?(yard?.Power==true?RailSignal:yard?.Find(Fixture.Panel)):yard?.items.Find(o=>o.id==RailYard.Cache);
            }
            else if(Origin==SurvivorOrigin.Morgan)
            {
                var school=ByKey(Parcel.School);var upper=school?.above;
                if(personalStoryStage==0)target=school?.items.Find(o=>o.label==Parcel.ClassFile);
                else if(personalStoryStage==1)target=upper?.items.Find(o=>o.label=="Class 2B barricade");
                else target=upper?.items.Find(o=>o.label=="Student desk"&&!o.state.searched)
                    ??upper?.items.Find(o=>o.label=="Student desk");
            }
            else
            {
                if(personalStoryStage==0)target=ByKey(Reedwater.Cabin)?.Find(Fixture.Note);
                else if(personalStoryStage==1){x=Reedwater.PierStart+.72f;z=Reedwater.Z;return true;}
                else
                {
                    int best=-1;float range=float.MaxValue;
                    for(int j=0;j<ForestGoods.All.Length;j++)
                    {
                        var node=ForestGoods.All[j];if(!node.Herb||!ForestNodeReady(j))continue;
                        float distance=Range(node.x,node.z);if(distance<range){range=distance;best=j;}
                    }
                    // Keep a usable destination even if herbs are on their normal regrowth timer.
                    var f=ForestGoods.All[best<0?0:best];x=f.x;z=f.z;return true;
                }
            }
            if(target==null)return false;
            if(target.house.Level!=level)
            {
                var stair=level==0?target.house.below?.Find(Fixture.Stairs):ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null)target=stair;
            }
            x=target.X;z=target.Z;return true;
        }
        bool RestorePersonalStory()
        {
            if(origin<0||origin>=SurvivorBackground.Count||personalStoryStage<0||personalStoryStage>PersonalStoryEnd||
                !originChosen&&(origin!=0||personalStoryStage!=0))return false;
            if(tracking==PersonalStoryTracking&&!PersonalStoryActive)tracking=0;
            return true;
        }
    }
}
