using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum FixtureWearFamily { None, Enamel, Timber, Textile, Mechanical, Plumbing, Storage }
    public enum FixtureWearState { None, Weathered, SearchedClosed, SearchedOpen, EmptyOpen, Broken }
    public readonly struct FixtureWearProfile
    {
        public readonly FixtureWearFamily family;
        public readonly float shade,warmth,roughness;
        public readonly int markTint;
        public FixtureWearProfile(FixtureWearFamily family,float shade,float warmth,float roughness,int markTint)
        {this.family=family;this.shade=shade;this.warmth=warmth;this.roughness=roughness;this.markTint=markTint;}
    }
    // Visual policy only. Never disclose unknown stock, treat the content's
    // condition as object durability, or change a passage/siege/interaction state.
    public static class FixtureWearPlanner
    {
        public const int FullCap=6,EconomyCap=3;
        public static int Cap(bool economy)=>economy?EconomyCap:FullCap;
        public static FixtureWearFamily Family(Fixture kind)=>kind switch
        {
            Fixture.Fridge or Fixture.Freezer or Fixture.Cupboard or Fixture.Medicine or Fixture.Oven or Fixture.Microwave or Fixture.Washer=>FixtureWearFamily.Enamel,
            Fixture.Table or Fixture.Desk or Fixture.Drawer or Fixture.Wardrobe or Fixture.Bookcase or Fixture.Chair or Fixture.Workbench=>FixtureWearFamily.Timber,
            Fixture.Sofa or Fixture.Bed or Fixture.Curtain or Fixture.Case=>FixtureWearFamily.Textile,
            Fixture.Generator or Fixture.Tools or Fixture.TV or Fixture.Computer or Fixture.Radio or Fixture.Clock or Fixture.Phone=>FixtureWearFamily.Mechanical,
            Fixture.Sink or Fixture.Bath or Fixture.Shower or Fixture.Toilet=>FixtureWearFamily.Plumbing,
            Fixture.Box or Fixture.Bin or Fixture.Laundry or Fixture.Fuel or Fixture.FoodTin=>FixtureWearFamily.Storage,
            _=>FixtureWearFamily.None
        };
        public static bool Supports(Fitting f)=>f!=null && f.house!=null && !f.Passage && !SecurityAlarms.Is(f) && Family(f.kind)!=FixtureWearFamily.None;
        static uint Seed(int id,int channel)
        {
            unchecked
            {
                uint n=(uint)id*0x9e3779b9u+(uint)channel*0x85ebca6bu;
                n^=n>>16;n*=0x7feb352du;n^=n>>15;n*=0x846ca68bu;return n^(n>>16);
            }
        }
        public static float Sample(int id,int channel)=>(Seed(id,channel)&0xffffu)/65535f;
        public static FixtureWearProfile Profile(Fitting f)
        {
            if(!Supports(f))return default;
            var family=Family(f.kind);
            float neglect=f.house.id==80?0:f.house.zone is 3 or 6?.08f:f.house.id is Parcel.Mercy or Parcel.WardFloor?.045f:.035f;
            float shade=Math.Max(.70f,.94f-neglect-Sample(f.id,11)*.12f);
            float warmth=(Sample(f.id,12)-.5f)*.10f+(family is FixtureWearFamily.Timber or FixtureWearFamily.Storage?.03f:0);
            float roughness=.65f+.24f*Sample(f.id,13);
            int mark=family switch {
                FixtureWearFamily.Enamel=>f.id%2==0?0x806d53:0x8d8777,
                FixtureWearFamily.Timber=>0x75644e,FixtureWearFamily.Storage=>0x887b63,
                _=>0x7c7466
            };
            return new FixtureWearProfile(family,shade,warmth,roughness,mark);
        }
        public static FixtureWearState VisibleState(Fitting f)
        {
            if(!Supports(f)||f.state.removed)return FixtureWearState.None;
            if(f.state.broken)return FixtureWearState.Broken;
            if(!f.Container || !f.state.searched)return FixtureWearState.Weathered;
            if(!f.state.open)return FixtureWearState.SearchedClosed;
            return f.state.stock==0?FixtureWearState.EmptyOpen:FixtureWearState.SearchedOpen;
        }
        public static float StateShade(FixtureWearState state)=>state switch
        {
            FixtureWearState.Broken=>.72f,FixtureWearState.EmptyOpen=>.88f,
            FixtureWearState.SearchedOpen=>.96f,FixtureWearState.SearchedClosed=>.975f,_=>1
        };
        // Existing animated item model is the only object whose material can
        // represent stock/item condition. Unsearched/closed supplies stay unknown.
        public static bool ContentVisible(Fitting f)=>Supports(f)&&!f.state.removed&&f.state.stock>0 &&
            (f.kind==Fixture.Table || f.Container&&f.state.searched&&f.state.open);
        public static int ContentWearTier(Fitting f)
        {
            if(!ContentVisible(f))return -1;
            int condition=f.state.condition;
            return condition>=95?0:condition>=65?1:condition>=30?2:3;
        }
        public static float ContentShade(int tier)=>tier switch{1=>.91f,2=>.79f,3=>.66f,_=>1};
        // Use only flat moving panels/simple top surfaces for geometry; weathered
        // cloth, plumbing and electronics get instance-local material aging only.
        public static bool DecalCandidate(Fitting f)=>Supports(f) && f.kind is
            Fixture.Fridge or Fixture.Freezer or Fixture.Cupboard or Fixture.Medicine or Fixture.Oven or Fixture.Microwave or
            Fixture.Wardrobe or Fixture.Drawer or Fixture.Desk or Fixture.Table or Fixture.Workbench or Fixture.Box;
        static int Priority(Fitting f)=>f.kind switch
        {
            Fixture.Fridge or Fixture.Freezer or Fixture.Medicine=>0,
            Fixture.Cupboard or Fixture.Desk or Fixture.Drawer or Fixture.Box=>1,
            Fixture.Table or Fixture.Wardrobe or Fixture.Workbench=>2,_=>3
        };
        static int Compare(Fitting a,Fitting b)
        {
            int d=Priority(a)-Priority(b);if(d!=0)return d;
            uint sa=Seed(a.id,44),sb=Seed(b.id,44);
            return sa<sb?-1:sa>sb?1:a.id.CompareTo(b.id);
        }
        public static List<int> Decals(Parcel h,bool economy)
        {
            int cap=Cap(economy);var selected=new List<Fitting>(cap);
            if(h==null)return new List<int>();
            foreach(var f in h.items)
            {
                if(!DecalCandidate(f))continue;
                int i=0;while(i<selected.Count && Compare(f,selected[i])>0)i++;
                if(i>=cap)continue;
                if(selected.Count==cap)selected.RemoveAt(cap-1);
                selected.Insert(i,f);
            }
            var ids=new List<int>(selected.Count);foreach(var f in selected)ids.Add(f.id);
            return ids;
        }
    }
}
