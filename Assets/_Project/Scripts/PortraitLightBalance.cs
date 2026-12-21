namespace Greywood
{
    // Actual camera-only studio exposure and directional key/fill contrast.
    // Keep existing three lights, ordinary scene rendering and full outfit
    // composition. A weaker off-axis fill retains cheek/jaw form and prevents
    // the pale source atlas losing microcontrast in close photographs.
    public static class PortraitLightBalance
    {
        public const float FullKey=2.30f,FullFill=1.24f,FullRim=1.65f,FullExposure=-.16f,FullContrast=5,FullSaturation=-8;
        public const float CloseKey=1.92f,CloseFill=1.22f,CloseRim=1.15f,CloseExposure=-.17f,CloseContrast=5,CloseSaturation=-5;
        public const int CloseFillColor=0xe0ded6;
        public const float CloseFillX=.52f,CloseFillY=-.18f,CloseFillZ=.80f;
        // The original open-neck jacket needs lower, near-axis bounce.
        // Keep the existing close light's intensity/color and all other roles.
        public const float MorganFillX=.14f,MorganFillY=-.38f,MorganFillZ=1.10f,MorganFillAimY=-.18f,MorganFillAimZ=2.20f;
        public const float CrewKey=1.74f,CrewFill=1.13f,CrewRim=.85f,CrewExposure=-.14f,CrewContrast=5,CrewSaturation=-6;
        public const float CrewFillX=.48f,CrewFillY=-.23f,CrewFillZ=.72f;
    }
}
