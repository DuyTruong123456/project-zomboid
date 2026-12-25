using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;

public sealed class FieldLocalizationPolishTests
{
    static string Tr(string text)=>FieldLocalization.Translate(text,true);
    static void Converted(string text)
    {
        if(string.IsNullOrEmpty(text))return;
        // Juniper is a proper name with no descriptive suffix.
        if(text=="Juniper"||text=="Greywood"||text=="Radio")return;
        Assert.AreNotEqual(text,Tr(text),text);
        Assert.AreEqual(text,FieldLocalization.Translate(text,false),"English changed: "+text);
    }
    [Test] public void AllNineRosterDutyButtonsLocalizeBeforeSkillCounter()
    {
        string[] names={"Nghỉ","Trồng trọt","Xây dựng","Canh gác","Cấp nước","Nấu ăn","Y tá","Sửa chữa","Thu gom"};
        Assert.AreEqual(names.Length,Enum.GetValues(typeof(Duty)).Length);
        for(int j=0;j<names.Length;j++)
        for(int skill=0;skill<=3;skill++)
        {
            var duty=(Duty)j;
            string counter="   "+skill+"/3";
            Assert.AreEqual(duty+counter,FieldLocalization.RosterDutyCaption(duty,skill,false));
            string label=FieldLocalization.RosterDutyCaption(duty,skill,true);
            Assert.AreEqual(names[j]+counter,label);
            Assert.AreEqual(label,FieldLocalization.Translate(label,true),"button localization must preserve the already-localized caption");
        }
    }
    [Test] public void DefaultSurvivorAndEmptySaveHaveCompactVietnameseLabels()
    {
        Assert.AreEqual("Cư dân Greywood",Tr(SurvivorBackground.Role(SurvivorOrigin.Morgan)));
        Assert.AreEqual("Trống",Tr("Empty"));
        Assert.AreEqual("County survivor",FieldLocalization.Translate("County survivor",false));
    }
    [Test] public void ActualGeneratedParcelsRoomsCluesAndFittingsAreLocalized()
    {
        var game=new Expedition();var unique=new HashSet<string>();
        void Check(string category,string text)
        {
            if(!string.IsNullOrEmpty(text)&&unique.Add(category+"\n"+text))Converted(text);
        }
        void House(Parcel h)
        {
            Check("map",h.name);Check("clue",h.clue);
            for(int i=0;i<3;i++)Check("room",h.RoomName(i));
            foreach(var f in h.items)Check("fixture",f.Title);
            if(h.above!=null)House(h.above);
        }
        House(game.shelter);foreach(var h in game.parcels)House(h);
        Assert.True(unique.Count>650,"Expected the full generated county, not just a sample.");
    }
    [Test] public void LandmarkAndClueTranslationsAreCompleteNotPartialEnglish()
    {
        var game=new Expedition();
        Assert.AreEqual("Đồn cảnh sát • Khu giam giữ và tang vật",Tr(game.ByKey(Parcel.PoliceFloor).name));
        Assert.AreEqual("Trạm cứu hỏa • Tháp huấn luyện",Tr(game.ByKey(Parcel.FireTower).name));
        Assert.AreEqual("Học viện Willow • Các lớp học",Tr(game.ByKey(Parcel.School).above.name));
        Assert.AreEqual("Hồ chứa 3 • tầng trên",Tr("Reservoir 3 • upstairs"));
        Assert.AreEqual("Sổ chôn cất và bảo trì",Tr("Burial and maintenance register"));
        Assert.AreEqual("Cụm van nước trạm",Tr("Station water manifold"));
        Assert.AreEqual("Phiếu giao hàng ghi nhiên liệu và một tài xế mất tích tại Cổng xưởng đúc.",
            Tr("The delivery sheet lists fuel and a missing driver at Foundry gate."));
        Assert.AreEqual("Đội cuối mắc kẹt trong tháp huấn luyện. Khôi phục cầu dao và mở cụm van nước.",
            Tr("The last crew is trapped in the training tower. Restore the breaker and open the water manifold."));
    }
    [Test] public void AllSixFieldLeadsAndActualPersonalStoryTasksStayLocalized()
    {
        var game=new Expedition();
        for(int lead=Expedition.RangerLead;lead<=Expedition.ReconLead;lead++)
        {
            Converted(Expedition.FieldLeadName(lead));Converted(Expedition.FieldLeadDescription(lead));Converted(Expedition.FieldLeadReward(lead));
            game.fieldLead=lead;
            for(int step=0;step<=3;step++)
            {
                game.fieldLeadStep=step;Converted(game.FieldLeadInstruction);
            }
        }
        for(int id=0;id<SurvivorBackground.Count;id++)
        {
            var origin=(SurvivorOrigin)id;game.origin=id;
            Converted(SurvivorBackground.Role(origin));Converted(SurvivorBackground.Context(origin));
            Converted(SurvivorBackground.StartKit(origin));Converted(OriginAppearance.Caption(origin));
            Converted(game.PersonalStoryTitle);
            for(int step=0;step<Expedition.PersonalStoryEnd;step++)Converted(game.PersonalStepLabel(step));
            Assert.AreEqual(SurvivorBackground.Name(origin),Tr(SurvivorBackground.Name(origin)));
        }
    }
    [Test] public void MissionCrewAndTalentMessagesPreserveCountersNamesAndTimestamp()
    {
        const string raw="07   11:02    Field lead filed: Reedwater crossing • 2 planks in the shelter locker";
        Assert.AreEqual("07   11:02    Đã nộp báo cáo: Vượt qua Reedwater • 2 ván trong kho nơi trú",FieldLocalization.Journal(raw,true));
        Assert.AreEqual(raw,FieldLocalization.Journal(raw,false));
        Assert.AreEqual("Nora • đang tới giường",Tr("Nora • going to bunk"));
        Assert.AreEqual("Đã cầm máu cho người vận chuyển • Nora",Tr("Courier bleeding stopped • Nora"));
        Assert.AreEqual("Nhà • cảnh giới 4",Tr("Home • watch 4"));
        Assert.AreEqual("Đã thu hồi hàng vận chuyển của Nora • 2 ván",Tr("Recovered Nora’s courier cargo • 2 planks"));
        Assert.AreEqual("Điểm kỹ năng còn lại    3",Tr("Skill points available    3"));
        Assert.AreEqual("Đã nhận điểm kỹ năng • +3",Tr("Skill points earned • +3"));
    }
    [Test] public void DistanceHudRequiresActualNumericCounterAndUnknownTextIsNotMutated()
    {
        Assert.AreEqual("Đi theo  12 m  3/6",Tr("Follow  12 m  3/6"));
        Assert.AreEqual("Đi theo  7 m",Tr("Follow  7 m"));
        Assert.AreEqual("An unknown maintenance manual",Tr("An unknown maintenance manual"));
        Assert.AreEqual("Juniper",Tr("Juniper"));
        Assert.AreEqual("Nora",Tr("Nora"));
        // UI bypass (localize:false) is for user-assigned callsigns and pins,
        // even when they happen to match a recognized game label.
        Assert.AreEqual("Shelter",FieldLocalization.Translate("Shelter",false));
        Assert.AreEqual("Nơi trú ẩn",Tr("Shelter"));
        var game=new Expedition();
        game.marks.Add(new Mark{text="Shelter",labelKind=2});game.pin=0;
        Assert.True(game.HasCustomPin);
        game.marks.Add(new Mark{text="Dispatch • last fire crew call"});game.pin=1;
        Assert.False(game.HasCustomPin,"legacy authored clue stays localized");
        game.marks[1].labelKind=2;Assert.True(game.HasCustomPin,"player-edited title stays raw even if identical");
        game.marks[1].labelKind=1;Assert.False(game.HasCustomPin,"new authored mark stays localized");

    }
}
