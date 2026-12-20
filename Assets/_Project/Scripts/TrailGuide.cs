using System;
namespace Greywood
{
    public static class TrailGuide
    {
        public const int Count=9;
        public static string Name(int i)=>i switch {
            1=>"Alderbreak trails",2=>"Reedwater Pond",3=>"Foxglove campsite",4=>"Orchard swap",
            5=>"Sawtooth freight yard",6=>"Mercy hospital",7=>"Police station",8=>"Rainbreak turnout",9=>"Last Light",_=>""};
        public static string Note(int i)=>i switch {
            1=>"Follow the forest trail to the ranger cabin. Gather herbs and boards. Brambles hide; at night a direct flashlight can briefly repel a Shade, but light draws other infected.",
            2=>"Stay on the boardwalk: Mire crawlers move faster in the shallows. Draw raw water or craft a fishing rig from plank, cloth and scrap; cook two daily fish from the far deck.",
            3=>"The trail crew's hut has a coded first-aid chest. Bring wood for the fire ring, cook fish, warm up, or rest in a tent when the clearing is safe.",
            4=>"Rowan trades in dry daylight. Clear infected and help the wounded trader if safe. Pick ripe apples from nearby trees; they regrow after two days.",
            5=>"Read the freight manifest, restore workshop power, repair the signal and recover the sealed reserve. The journal has a separate freight field lead.",
            6=>"Secure admissions and the upstairs breaker to open the pharmacy. Alarms draw infected: cut power or isolate local security to escape quietly.",
            7=>"Detention hides an armored officer and sound-sensitive infected. Restore the station when safe; the local alarm can be isolated at its panel.",
            8=>"Rain drives walkers beneath the lodge overhang. The crew left supplies inside. Wait for dry weather or use a quiet distraction.",
            9=>"The dusk chime can draw infected toward the porch. Muffle it before searching the signal keeper's reserve.",_=>""};
    }
    public sealed partial class Expedition
    {
        public int guideTracking;
        public bool HasGuide=>guideTracking>=1 && guideTracking<=TrailGuide.Count;
        public bool GuideKnown(int i)=>i switch {
            1=>visited.Contains(Reedwater.ForestVisit),2=>visited.Contains(Reedwater.PondVisit),
            3=>visited.Contains(Foxglove.Hut),4=>traderKnown,5=>visited.Contains(RailYard.Id),
            6=>visited.Contains(Parcel.Mercy),7=>visited.Contains(Parcel.Police),8=>RainbreakSeen,9=>DuskWatchSeen,_=>false};
        public bool GuideSpot(int id,out float x,out float z)
        {
            x=z=0;
            int parcel=0;
            switch(id)
            {
                case 1:parcel=Reedwater.Cabin;break;
                case 2:x=ForestGoods.FishX;z=ForestGoods.FishZ;return true;
                case 3:x=Foxglove.RingX;z=Foxglove.RingZ+1.2f;return true;
                case 4:x=OrchardTrade.X-1.65f;z=OrchardTrade.Z;return true;
                case 5:parcel=RailYard.Id;break;
                case 6:parcel=Parcel.Mercy;break;
                case 7:parcel=Parcel.Police;break;
                case 8:x=Rainbreak.X+5;z=Rainbreak.Z-3;return true;
                case 9:x=DuskWatch.X+4.6f;z=DuskWatch.Z-3.5f;return true;
                default:return false;
            }
            var h=ByKey(parcel);if(h==null)return false;
            x=h.x;z=h.z-h.d-1.65f;
            // The marker is an exterior approach, not a locked interior objective.
            return true;
        }
        public bool TrackGuide(int id)
        {
            if(!GuideSpot(id,out _,out _))return false;
            guideTracking=id;pin=-1;return true;
        }
        public void ClearGuide(){guideTracking=0;}
    }
}

