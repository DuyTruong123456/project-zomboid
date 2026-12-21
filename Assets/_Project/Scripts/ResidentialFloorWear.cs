using System;
using System.Collections.Generic;
namespace Greywood
{
    public readonly struct ResidentialFloorTrace
    {
        public readonly Fitting fixture;
        public readonly Block footprint;
        public readonly int room;
        public ResidentialFloorTrace(Fitting fixture,Block footprint,int room){this.fixture=fixture;this.footprint=footprint;this.room=room;}
    }
    // Original floor wear remains at the original furniture position across
    // movement, dismantling, save/load and chunk rebuild. The trace is not a
    // fixture, resource, trackable object, loot hint or movement obstacle.
    public static class ResidentialFloorWear
    {
        public const int FullCap=2,EconomyCap=1;
        public const float Rim=.11f;
        public static bool Supports(Parcel h)=>h!=null&&h.id!=80&&h.id!=88&&!h.Institution&&!h.PoliceStation&&!h.LocalExpansion&&
            (h.plan<=Plan.Flat||h.plan==Plan.Cabin);
        public static Block Original(Fitting f)=>new Block(f.x,f.z,f.Bounds.w,f.Bounds.d);
        public static bool Candidate(Fitting f)=>f!=null&&Supports(f.house)&&f.height==0&&
            f.kind is Fixture.Chair or Fixture.Table or Fixture.Sofa;
        // A real pushed or dismantled object exposes its aged footprint. Do
        // not imply a move/sweep/clean action, condition or hidden stock otherwise.
        public static bool Exposed(Fitting f)=>Candidate(f)&&(f.state.removed||
            f.state.x*f.state.x+f.state.z*f.state.z>.30f*.30f);
        static bool Touches(Block a,Block b,float margin=0)=>Math.Abs(a.x-b.x)<(a.w+b.w)*.5f+margin&&
            Math.Abs(a.z-b.z)<(a.d+b.d)*.5f+margin;
        public static bool Clear(Fitting f)
        {
            if(!Candidate(f))return false;
            var h=f.house;var footprint=Original(f);
            var envelope=new Block(footprint.x,footprint.z,footprint.w+2*Rim,footprint.d+2*Rim);
            int room=h.Room(footprint.x,footprint.z);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
            {
                float x=envelope.x+a*envelope.w*.5f,z=envelope.z+b*envelope.d*.5f;
                if(!h.Contains(x,z)||h.Room(x,z)!=room)return false;
            }
            foreach(var wall in h.walls)if(Touches(envelope,wall,.02f))return false;
            foreach(var other in h.items)
            {
                if(other==f)continue;
                if(other.Passage && Touches(envelope,Original(other),.48f))return false;
                if(other.kind==Fixture.Stairs)
                {
                    if(Touches(envelope,new Block(other.x,other.z,3.5f,3.5f)))return false;
                    var opposite=(h.above??h.below)?.Find(Fixture.Stairs);
                    if(opposite!=null)
                    {
                        var stair=new Block((other.x+opposite.x)*.5f,(other.z+opposite.z)*.5f,
                            Math.Abs(other.x-opposite.x)+1.8f,Math.Abs(other.z-opposite.z)+1.8f);
                        if(Touches(envelope,stair))return false;
                    }
                }
                else if(!other.Passage&&other.height==0&&Touches(envelope,Original(other),.015f))return false;
            }
            return true;
        }
        static int Priority(Fitting f)=>f.kind==Fixture.Chair?0:f.kind==Fixture.Sofa?1:2;
        public static List<ResidentialFloorTrace> Layout(Parcel h,bool economy=false)
        {
            int cap=economy?EconomyCap:FullCap;
            var result=new List<ResidentialFloorTrace>(cap);
            if(!Supports(h))return result;
            for(int pass=0;pass<2&&result.Count<cap;pass++)
            for(int priority=0;priority<3&&result.Count<cap;priority++)
            foreach(var f in h.items)
            {
                if(result.Count>=cap||Priority(f)!=priority||!Clear(f))continue;
                var footprint=Original(f);int room=h.Room(f.x,f.z);bool used=false;
                foreach(var existing in result)
                    if(existing.fixture==f||pass==0&&existing.room==room||Touches(footprint,existing.footprint,2*Rim)){used=true;break;}
                if(!used)result.Add(new ResidentialFloorTrace(f,footprint,room));
            }
            return result;
        }
    }
}
