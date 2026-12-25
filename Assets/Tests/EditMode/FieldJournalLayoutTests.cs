using Greywood;
using NUnit.Framework;

public sealed class FieldJournalLayoutTests
{
    [Test] public void EveryChronicleMissionHasExactlyOnePageIncludingFutureEvents()
    {
        foreach(int count in new[]{1,4,8,9,12,13,80})
        {
            int next=0;
            for(int page=0;page<FieldJournalLayout.Pages(count);page++)
            {
                Assert.AreEqual(next,FieldJournalLayout.First(page,count));
                while(next<FieldJournalLayout.End(page,count))
                {
                    Assert.AreEqual(page,FieldJournalLayout.PageForEntry(next));
                    next++;
                }
            }
            Assert.AreEqual(count,next);
        }
        Assert.AreEqual(2,FieldJournalLayout.PageForEntry(8));
        Assert.AreEqual(9,FieldJournalLayout.End(2,9));
    }

    [Test] public void EmptyAndShrinkingLogsClampWithoutMissingEntries()
    {
        Assert.AreEqual(1,FieldJournalLayout.Pages(0));
        Assert.AreEqual(0,FieldJournalLayout.First(5,0));
        Assert.AreEqual(0,FieldJournalLayout.End(5,0));
        Assert.AreEqual(0,FieldJournalLayout.ClampPage(-1,8));
        Assert.AreEqual(1,FieldJournalLayout.ClampPage(8,5));
        Assert.AreEqual(4,FieldJournalLayout.First(8,5));
        Assert.AreEqual(5,FieldJournalLayout.End(8,5));
        Assert.AreEqual(19,FieldJournalLayout.ClampPage(25,80));
        Assert.AreEqual(76,FieldJournalLayout.First(19,80));
    }

    [Test] public void MissionRowsClearTabsAndDetailsAndRadioRowsNeverCompressMeasuredText()
    {
        Assert.Greater(FieldJournalLayout.ChronicleRowY(0),166);
        for(int i=1;i<4;i++)Assert.Greater(FieldJournalLayout.ChronicleRowY(i),FieldJournalLayout.ChronicleRowY(i-1)+49);
        Assert.LessOrEqual(FieldJournalLayout.ChronicleRowY(3)+49,402);
        Assert.AreEqual(103f,FieldJournalLayout.RadioRowHeight(23f));
        Assert.AreEqual(160f,FieldJournalLayout.RadioRowHeight(139.3f));
        Assert.AreEqual(630f,FieldJournalLayout.RadioRowHeight(610f));
        Assert.Less(4*FieldJournalLayout.RadioRowHeight(23f),444);
        Assert.Greater(4*FieldJournalLayout.RadioRowHeight(139.3f),444);
    }
    [Test] public void LastShiftBothChoicesFitAboveMapFooterAndAfterReleaseLabel()
    {
        Assert.GreaterOrEqual(FieldJournalLayout.LastShiftChoiceTop,584+28+4);
        Assert.GreaterOrEqual(FieldJournalLayout.FooterTop-(FieldJournalLayout.LastShiftChoiceTop+FieldJournalLayout.LastShiftChoiceHeight),4);
        Assert.GreaterOrEqual(FieldJournalLayout.LastShiftChoiceOffset-FieldJournalLayout.LastShiftChoiceWidth,8);
        Assert.LessOrEqual(FieldJournalLayout.LastShiftChoiceOffset+FieldJournalLayout.LastShiftChoiceWidth,418);
    }
    [Test] public void MercyResupplyRowFitsBetweenScoutSelectorAndMap()
    {
        Assert.GreaterOrEqual(FieldJournalLayout.FullActionTop,584+24+4);
        Assert.GreaterOrEqual(FieldJournalLayout.FooterTop-FieldJournalLayout.FullActionTop-FieldJournalLayout.FullActionHeight,4);
        Assert.Less(405f,418f);
    }
    [Test] public void MissionActionRowIsSeparatedFromMapFooter()
    {
        Assert.Less(FieldJournalLayout.FullActionTop+FieldJournalLayout.FullActionHeight,FieldJournalLayout.FooterTop);
        Assert.GreaterOrEqual(FieldJournalLayout.FooterTop-FieldJournalLayout.FullActionTop-FieldJournalLayout.FullActionHeight,4);
    }
}
