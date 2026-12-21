using System;
namespace Greywood
{
    public static class CharacterSelectionRules
    {
        public const int PerPage=3;
        public static int PageCount=>(SurvivorBackground.Count+PerPage-1)/PerPage;
        public static bool Valid(SurvivorOrigin origin)=>(uint)origin<SurvivorBackground.Count;
        public static int ClampPage(int page)=>Math.Max(0,Math.Min(PageCount-1,page));
        public static int PageFor(SurvivorOrigin origin)=>Valid(origin)?(int)origin/PerPage:0;
        public static int First(int page)=>ClampPage(page)*PerPage;
        public static int End(int page)=>Math.Min(First(page)+PerPage,SurvivorBackground.Count);
        public static float CardY(int row)=>211+row*153;
        // Only actual Choose commits the origin/name. Merely inspecting a rig
        // never invokes this naming decision or modifies the expedition.
        public static string NameForChoice(string current,SurvivorOrigin previous,SurvivorOrigin next)=>
            string.IsNullOrWhiteSpace(current)||current==SurvivorBackground.Name(previous)?SurvivorBackground.Name(next):current;
    }
}
