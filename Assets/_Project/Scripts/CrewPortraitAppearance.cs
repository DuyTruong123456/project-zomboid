namespace Greywood
{
    // Real close photos of the existing crew, not generated headshots.
    public static class CrewPortraitAppearance
    {
        public const int Layer=27,LightMask=1<<Layer;
        public static int Width(bool economy,bool mobile)=>economy||mobile?128:256;
        public static float HeadSize(bool helmet)=>helmet?.305f:.278f;
        // Native side-by-side actual bob01 screenshots at -32/+32 confirmed
        // negative orbit sees the real visible eye; positive hides the face.
        public static float Orbit(OriginHairStyle hair,int id,bool helmet)
        {
            if(helmet)return id%2==0?6:-6;
            if(hair==OriginHairStyle.LayeredBob)return -32;
            if(hair==OriginHairStyle.OpenBob)return -18;
            return id%2==0?9:-9;
        }
    }
}
