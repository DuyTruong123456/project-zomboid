using System;
namespace Greywood
{
    public enum OriginAccessoryStyle { PaddedPouch, FoldedFlap, Webbing, ClothBand, FoldedScarf, WeatheredBadge, Hardware }
    public static class OriginAccessoryAppearance
    {
        public const int MaxVertices=400,MeshKinds=7;
        public static OriginAccessoryStyle Style(OriginWearPart part)
        {
            string n=part.label.ToLowerInvariant();
            if(part.shape==OriginShape.Cylinder)return n.Contains("scarf")?OriginAccessoryStyle.FoldedScarf:OriginAccessoryStyle.ClothBand;
            if(n.Contains("buckle")||n.Contains("closure")||n.Contains("aerial")||n.Contains("radio case"))return OriginAccessoryStyle.Hardware;
            if(n.Contains("staff badge"))return OriginAccessoryStyle.WeatheredBadge;
            if(n.Contains("flap")||n.Contains("crease")||n.Contains("fastening")||n.Contains("cloth tab")||n.Contains("scarf fold"))
                return OriginAccessoryStyle.FoldedFlap;
            if(n.Contains("pouch")&&!n.Contains("strap")||n.Contains("satchel")&&!n.Contains("seam"))return OriginAccessoryStyle.PaddedPouch;
            return OriginAccessoryStyle.Webbing;
        }
        public static bool Cloth(OriginAccessoryStyle style)=>style!=OriginAccessoryStyle.WeatheredBadge&&style!=OriginAccessoryStyle.Hardware;
        public static bool CastsShadow(OriginAccessoryStyle style)=>style is OriginAccessoryStyle.PaddedPouch or OriginAccessoryStyle.FoldedScarf or OriginAccessoryStyle.WeatheredBadge;
        public static float Corner(OriginAccessoryStyle style)=>style switch {
            OriginAccessoryStyle.PaddedPouch=>.19f,OriginAccessoryStyle.FoldedFlap=>.16f,
            OriginAccessoryStyle.Webbing=>.12f,OriginAccessoryStyle.WeatheredBadge=>.10f,_=>.085f};
    }
}
