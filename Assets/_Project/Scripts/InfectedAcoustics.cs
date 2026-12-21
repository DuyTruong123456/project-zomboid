using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        // Sound uses the same solid gameplay footprints as sight and movement.
        // A single solid obstacle keeps the old attenuation. Only physically
        // separated, wall-like barriers create an additional muffling layer.
        static bool SoundWallInterval(Block wall,float x,float z,float tx,float tz,out float enter,out float leave)
        {
            enter=0;leave=1;
            if(wall.movementOnly || Math.Min(wall.w,wall.d)>.38f || Math.Max(wall.w,wall.d)<.95f)return false;
            return Slab(tx-x,x-wall.x,wall.w*.5f,ref enter,ref leave) &&
                Slab(tz-z,z-wall.z,wall.d*.5f,ref enter,ref leave) && leave>.005f && enter<.995f;
        }
        static bool Slab(float delta,float start,float half,ref float lo,ref float hi)
        {
            if(Math.Abs(delta)<.0001f)return Math.Abs(start)<=half;
            float a=(-half-start)/delta,b=(half-start)/delta;
            lo=Math.Max(lo,Math.Min(a,b));hi=Math.Min(hi,Math.Max(a,b));
            return lo<=hi;
        }
        int SoundLayers(Infected e,float x,float z,out float nearWall)
        {
            nearWall=float.PositiveInfinity;
            if(Clear(x,z,e.x,e.z))return 0;
            float gap=Distance(e.x,e.z,x,z),entry=float.PositiveInfinity,exit=0,lastEntry=float.NegativeInfinity;
            void Sample(Block wall)
            {
                if(!SoundWallInterval(wall,e.x,e.z,x,z,out float a,out float b))return;
                float start=a*gap,end=b*gap;
                // Earliest barrier and farthest entry must have a real clear
                // gap between their intervals. Overlapping or duplicate
                // footprints cannot manufacture an extra acoustic layer.
                if(start<entry){entry=start;exit=end;}
                else if(Math.Abs(start-entry)<.01f)exit=Math.Max(exit,end);
                lastEntry=Math.Max(lastEntry,start);
            }
            if(!Open)Sample(door);
            foreach(var wall in obstacles)Sample(wall);
            nearWall=entry;
            return lastEntry-exit>=.62f?2:1;
        }
        bool SoundRoofed(float x,float z,int floor)
        {
            if(floor!=0 || shelter.Contains(x,z) || Foxglove.Cover(x,z))return true;
            // The static clinic and legacy site footprints are also present in
            // the existing Indoors calculation, including before a refresh.
            if(Math.Abs(x-16)<4 && Math.Abs(z)<4)return true;
            foreach(var site in Site.All)if(Math.Abs(x-site.x)<4 && Math.Abs(z-site.z)<4)return true;
            foreach(var h in nearby)if(h.Contains(x,z))return true;
            // Match the physical rainbreak tarp rather than shielding a whole district.
            if(Math.Abs(x-Rainbreak.X)<2.18f && Math.Abs(z-Rainbreak.Z)<5 && ByKey(Rainbreak.Lodge) is Parcel lodge)
            {
                float dz=lodge.z-lodge.d-z;if(dz>.08f&&dz<2.51f)return true;
            }
            return false;
        }
        // The visual streaks must use the same actual roof footprints as
        // weather protection, not an approximation of the road grid.
        public bool RainVisualCovered(float x,float z)=>SoundRoofed(x,z,0);
        bool MaskedByRain(Infected e,float x,float z)
        {
            if(!Raining)return false;
            // Ambient rain acts at an actual emitter/listener location, not at
            // the player's current room. Thrown scrap may land out in the rain.
            if(e.level!=level)return !Indoors; // other floors retain legacy stair cues
            return !SoundRoofed(x,z,level)||!SoundRoofed(e.x,e.z,e.level);
        }
        void MuffledCueTarget(Infected e,float x,float z,float nearWall,out float tx,out float tz)
        {
            float gap=Distance(e.x,e.z,x,z);
            // Direction remains perceptible. Weak sound across two barriers is
            // not a precise coordinate through walls; estimate a safe point on
            // this side and let the existing local sweep search that vicinity.
            float fraction=Math.Max(0,Math.Min(1,(nearWall-.65f)/Math.Max(.01f,gap)));
            tx=e.x+(x-e.x)*fraction;tz=e.z+(z-e.z)*fraction;
            if(!Free(tx,tz)||!Clear(e.x,e.z,tx,tz,movement:true))
            {tx=e.x;tz=e.z;}
        }
    }
}
