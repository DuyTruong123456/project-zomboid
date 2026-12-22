using System;
namespace Greywood
{
    public enum FootGround { Pavement, WetPavement, Grass, WetGrass, Interior, Boardwalk, Mud, Water, Stairs, FrostGrass }
    public static class FootstepSurfaces
    {
        public static float Radius(FootGround ground,bool fast,bool crouch,float skill)
        {
            // Preserve original pavement/shore endpoints. Different real
            // surfaces only make a modest, bounded difference on dry ground.
            float normal=fast?13:crouch?1.4f:4;
            float radius=ground switch {
                FootGround.Water=>fast?16:crouch?3.25f:7,
                FootGround.Mud=>fast?14:crouch?2.2f:5.5f,
                FootGround.Grass=>normal*.82f,
                FootGround.FrostGrass=>normal*.98f,
                FootGround.WetGrass=>normal*.91f,
                FootGround.WetPavement=>normal*1.08f,
                FootGround.Interior=>normal*1.07f,
                FootGround.Boardwalk=>normal*1.15f,
                _=>normal};
            return radius*(crouch?skill:1);
        }
        public static string Sound(FootGround ground)=>ground switch {
            FootGround.Water=>"splash",FootGround.Mud=>"stepMud",
            FootGround.Grass=>"stepGrass",FootGround.FrostGrass=>"stepFrost",FootGround.WetGrass=>"stepMud",
            FootGround.WetPavement=>"stepWet",FootGround.Interior=>"stepIndoor",
            FootGround.Boardwalk or FootGround.Stairs=>"stepBoardwalk",_=>"step"};
    }
    public sealed partial class Expedition
    {
        public FootGround CurrentFootGround
        {
            get
            {
                if(WalkingStairs)return FootGround.Stairs;
                // Test actual post-movement position: the cached inside room
                // may still describe the previous frame at a doorway.
                if(level!=0||shelter.Contains(X,Z)||inside?.Contains(X,Z)==true)return FootGround.Interior;
                foreach(var baseHouse in nearby)if(Active(baseHouse).Contains(X,Z))return FootGround.Interior;
                if(Reedwater.Pier(X,Z))return FootGround.Boardwalk;
                if(PondWet(X,Z))return FootGround.Water;
                if(PondMud(X,Z))return FootGround.Mud;
                bool hard=County.StreetDistance(X,Z)<3.91f;
                return hard?(Raining?FootGround.WetPavement:FootGround.Pavement):
                    (Raining?FootGround.WetGrass:CountyFrostAppearance.Condition(this)==GroundFrost.Heavy?FootGround.FrostGrass:FootGround.Grass);
            }
        }
        public FootGround InfectedFootGround(Infected e)
        {
            if(e.stair.InFlight)return FootGround.Stairs;
            if(e.level!=0||shelter.Contains(e.x,e.z))return FootGround.Interior;
            foreach(var h in nearby)if(h.Contains(e.x,e.z))return FootGround.Interior;
            if(Reedwater.Pier(e.x,e.z))return FootGround.Boardwalk;
            if(PondWet(e.x,e.z))return FootGround.Water;
            if(PondMud(e.x,e.z))return FootGround.Mud;
            bool hard=County.StreetDistance(e.x,e.z)<3.91f;
            return hard?(Raining?FootGround.WetPavement:FootGround.Pavement):
                (Raining?FootGround.WetGrass:CountyFrostAppearance.Condition(this)==GroundFrost.Heavy?FootGround.FrostGrass:FootGround.Grass);
        }
        void Footstep(float oldX,float oldZ,float dt,float magnitude,bool fast,bool crouch)
        {
            // Actual displacement, not intended input. Pressing against a
            // wall, planted attack, stopped stairs, or gathering cannot make
            // repeated phantom footsteps. Keep the original walk cadence.
            if(magnitude<=.1f||Distance(oldX,oldZ,X,Z)<.001f||footTimer>0)return;
            // Carry sub-frame remainder rather than rounding each interval;
            // a long stationary gap never accumulates a backlog.
            footTimer=Math.Max(-dt,footTimer)+(fast?.28f:crouch?.78f:.46f);
            FootGround ground=CurrentFootGround;
            LeaveMudTrack(ground,oldX,oldZ);GrimeFootstep(ground);
            Noise(X,Z,FootstepSurfaces.Radius(ground,fast,crouch,QuietFootMultiplier),FootstepSurfaces.Sound(ground));
        }
    }
}
