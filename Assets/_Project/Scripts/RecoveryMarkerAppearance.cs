using System;
namespace Greywood
{
    public enum RecoveryMarkerState { Absent, Claimed, PoweredWaiting, ServiceReady }
    public static class RecoveryMarkerAppearance
    {
        public const int MaxPieces=7;
        public static bool Supported(Parcel house)=>house!=null && house.below==null &&
            (house.id==Parcel.Mercy||house.id==Expedition.PumpGridSource);
        // Attach only to substantial actual front wall sections. The plate is
        // shallow and cannot cross a window, door opening or indoor cover.
        public static int WallIndex(Parcel house)
        {
            if(!Supported(house))return -1;
            int best=-1;
            for(int i=0;i<house.walls.Count;i++)
            {
                var b=house.walls[i];
                if(b.w<b.d||b.w<.86f||Math.Abs(b.z-(house.z-house.d))>.24f)continue;
                // Prefer the rightmost front panel (away from old central signs).
                if(best<0||b.x>house.walls[best].x)best=i;
            }
            return best;
        }
        public static RecoveryMarkerState Status(Expedition game,Parcel house)
        {
            if(!Supported(house))return RecoveryMarkerState.Absent;
            var owner=game.Base(house.id);
            if(owner==null||!owner.claimed)return RecoveryMarkerState.Absent;
            if(owner.Levels(Facility.Generator)==0||owner.diesel<=0)return RecoveryMarkerState.Claimed;
            // Use the existing operational gates: actual installed workbench,
            // pharmacy security, staffed controls, worker health and threats.
            bool ready=house.id==Parcel.Mercy?game.MercyClinicBlocker.Length==0:game.WaterGridReady;
            return ready?RecoveryMarkerState.ServiceReady:RecoveryMarkerState.PoweredWaiting;
        }
    }
}
