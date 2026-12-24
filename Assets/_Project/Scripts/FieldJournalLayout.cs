using System;
namespace Greywood
{
    // Shared paging geometry for both the four-entry radio log and Chronicle's
    // four-mission pages. New mission rows automatically receive a further page.
    public static class FieldJournalLayout
    {
        public const int PageSize=4;
        public const float FullActionTop=617,FullActionHeight=32,FooterTop=653;
        // The two historical choices occupy the dedicated action row, not
        // the Map footer which is always drawn later by Notebook().
        public const float LastShiftChoiceWidth=198,LastShiftChoiceOffset=209;
        public const float LastShiftChoiceTop=FullActionTop,LastShiftChoiceHeight=FullActionHeight;
        public static int Pages(int count)=>Math.Max(1,(Math.Max(0,count)+PageSize-1)/PageSize);
        public static int ClampPage(int page,int count)=>Math.Max(0,Math.Min(Pages(count)-1,page));
        public static int ClampEntry(int entry,int count)=>Math.Max(0,Math.Min(count-1,entry));
        public static int First(int page,int count)=>ClampPage(page,count)*PageSize;
        public static int End(int page,int count)=>Math.Min(Math.Max(0,count),First(page,count)+PageSize);
        public static int PageForEntry(int entry)=>Math.Max(0,entry)/PageSize;
        public static float ChronicleRowY(int row)=>174+55*row;
        public static float RadioRowHeight(float measured)=>Math.Max(103,(float)Math.Ceiling(measured)+20);
    }
}
