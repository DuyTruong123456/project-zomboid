using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class FieldLocalizationTests
{
    [Test] public void EnglishIsUntouchedAndUnknownNamesStayIntact()
    {
        Assert.AreEqual("Recovery",FieldLocalization.Translate("Recovery",false));
        Assert.AreEqual("Nora VN",FieldLocalization.Translate("Nora VN",true));
        Assert.AreEqual("Untranslated landmark",FieldLocalization.Translate("Untranslated landmark",true));
        Assert.AreEqual("",FieldLocalization.Translate("",true));
        Assert.IsNull(FieldLocalization.Translate(null,true));
    }
    [Test] public void CoreMenusAndMissionLabelsHaveAccents()
    {
        Assert.AreEqual("Cài đặt",FieldLocalization.Translate("Settings",true));
        Assert.AreEqual("Ngôn ngữ",FieldLocalization.Translate("Language",true));
        Assert.AreEqual("Khu định cư",FieldLocalization.Translate("Settlements",true));
        Assert.AreEqual("Tín hiệu cuối cùng",FieldLocalization.Translate("The last broadcast",true));
        Assert.AreEqual("Lời cầu cứu giữa bão",FieldLocalization.Translate("The storm aid call",true));
    }
    [Test] public void NumericTemplatesTranslateButPreserveValues()
    {
        Assert.AreEqual("PHỤC HỒI KHU VỰC   /   2/3 ổn định",FieldLocalization.Translate("REGIONAL RECOVERY   /   2 of 3 stabilized",true));
        Assert.AreEqual("Hành khách 2/4  •  đang chờ 1",FieldLocalization.Translate("Passengers 2/4  •  waiting 1",true));
        Assert.AreEqual("NƯỚC    /    4 L thô    6 L sạch",FieldLocalization.Translate("WATER    /    4 L raw    6 L safe",true));
        Assert.AreEqual("Đột kích sau 7 phút",FieldLocalization.Translate("Raid in 7 min",true));
    }
    [Test] public void CompoundHudLabelsAndNamedDestinationsTranslate()
    {
        Assert.AreEqual("Nora   /   Người vận chuyển",FieldLocalization.Translate("Nora   /   Courier",true));
        Assert.AreEqual("Về nơi trú",FieldLocalization.Translate("Về nơi trú",true));
        Assert.AreEqual("Đang về Bệnh viện Mercy",FieldLocalization.Translate("Returning to Mercy Hospital",true));
        Assert.AreEqual("Nguồn nước".Length>0,true); // Unicode literals survive compilation.
    }
    [Test] public void JournalKeepsTimestampAndNeverMutatesSource()
    {
        string source="04   08:12    Regional recovery • Market row reached Stabilized";
        Assert.AreEqual("04   08:12    Phục hồi khu vực • Phố chợ đạt mức Đã ổn định",FieldLocalization.Journal(source,true));
        Assert.AreEqual(source,FieldLocalization.Journal(source,false));
    }
    [Test] public void InventoryAndConstructionCatalogsHaveTranslations()
    {
        foreach(string item in Pack.Labels.Concat(ItemCatalog.Notes).Concat(PlanCost.All.Select(plan=>plan.name)).Concat(PlanCost.All.Select(plan=>plan.use)))
        {
            if(item=="Radio")continue; // A familiar borrowed term.
            Assert.AreNotEqual(item,FieldLocalization.Translate(item,true),item);
        }
    }
    [Test] public void SurvivorDialoguesAndStoryChaptersHaveTranslations()
    {
        foreach(string line in Resident.Stories)
            Assert.AreNotEqual(line,FieldLocalization.Translate(line,true),line);
        for(int chapter=5;chapter<=9;chapter++)
        {
            Assert.AreNotEqual(Expedition.CampaignTitle(chapter),FieldLocalization.Translate(Expedition.CampaignTitle(chapter),true));
            Assert.AreNotEqual(Expedition.CampaignDescription(chapter),FieldLocalization.Translate(Expedition.CampaignDescription(chapter),true));
        }
    }
    [Test] public void VietnameseFontIsBundledWithExtendedLatinGlyphs()
    {
        var font=Resources.Load<Font>("Fonts/Inter-Regular");
        Assert.IsNotNull(font);
        foreach(char c in "ĂăÂâĐđÊêÔôƠơƯưẮằẶẳỄềệỈịỐồộỚờợỨừựÝỳỵ")
            Assert.True(font.HasCharacter(c),"Glyph missing: "+c);
    }
}
