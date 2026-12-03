using UnityEngine;

namespace PaletteRoom
{
    /// <summary>
    /// The look of the code-built furniture: wood tone, metal finish and leg shape. Each palette implies a
    /// style (a Japandi palette gets Japandi furniture), so picking a palette restyles the pieces as well as
    /// recoloring them. Scanned pieces keep their own look.
    /// </summary>
    public enum FurnitureStyle
    {
        Scandinavian, // pale oak, slim tapered legs, dark metal
        MidCentury,   // walnut, splayed tapered legs, brass
        Japandi,      // smoked oak, low square legs, matte black
        Industrial,   // rough-sawn wood, thin black steel legs
        Boho,         // honey rattan-toned wood, turned legs, antique brass
    }

    public enum LegShape
    {
        Tapered,
        Splayed,
        Square,
        Steel,
        Turned,
    }

    /// <summary>What a style changes on a piece.</summary>
    public readonly struct StyleLook
    {
        public readonly string name;
        /// <summary>Multiplies the oak texture (white keeps it as scanned).</summary>
        public readonly Color wood;
        public readonly float woodSmoothness;
        public readonly Color metal;
        public readonly float metalMetallic, metalSmoothness;
        public readonly LegShape legs;
        /// <summary>Legs are made of the metal rather than the wood.</summary>
        public bool MetalLegs => legs == LegShape.Steel;

        public StyleLook(string name, Color wood, float woodSmoothness, Color metal, float metalMetallic, float metalSmoothness, LegShape legs)
        {
            this.name = name;
            this.wood = wood;
            this.woodSmoothness = woodSmoothness;
            this.metal = metal;
            this.metalMetallic = metalMetallic;
            this.metalSmoothness = metalSmoothness;
            this.legs = legs;
        }
    }

    public static class FurnitureStyles
    {
        public static StyleLook Look(FurnitureStyle style)
        {
            switch (style)
            {
                case FurnitureStyle.MidCentury:
                    return new StyleLook("Mid-century", new Color(0.52f, 0.33f, 0.22f), 0.5f, new Color(0.83f, 0.66f, 0.36f), 0.9f, 0.7f, LegShape.Splayed);
                case FurnitureStyle.Japandi:
                    return new StyleLook("Japandi", new Color(0.45f, 0.38f, 0.32f), 0.3f, new Color(0.12f, 0.12f, 0.12f), 0.3f, 0.35f, LegShape.Square);
                case FurnitureStyle.Industrial:
                    return new StyleLook("Industrial", new Color(0.62f, 0.47f, 0.34f), 0.22f, new Color(0.08f, 0.08f, 0.09f), 0.75f, 0.45f, LegShape.Steel);
                case FurnitureStyle.Boho:
                    return new StyleLook("Boho", new Color(0.92f, 0.72f, 0.48f), 0.35f, new Color(0.66f, 0.52f, 0.33f), 0.8f, 0.45f, LegShape.Turned);
                default:
                    return new StyleLook("Scandinavian", Color.white, 0.38f, new Color(0.18f, 0.18f, 0.19f), 0.6f, 0.5f, LegShape.Tapered);
            }
        }

        /// <summary>
        /// The style a palette suggests: the built-in palettes are each paired with one; a palette the user
        /// made is judged from its colors (deep and saturated reads mid-century, dark and grey industrial,
        /// warm and earthy boho, quiet and muted Japandi, light and airy Scandinavian).
        /// </summary>
        public static FurnitureStyle ForPalette(ColorPalette palette)
        {
            if (palette == null)
                return FurnitureStyle.Scandinavian;
            switch (palette.name)
            {
                case "Scandinavian":
                case "Coastal":
                case "Lemon Grove":
                case "Sea Glass":
                case "Pastel Triad":
                case "Blush Tonal":
                    return FurnitureStyle.Scandinavian;
                case "Moody Jewel":
                case "Mid-Century":
                case "Sunset Pop":
                case "Navy & Brass":
                case "Berry Patch":
                case "Citrus Burst":
                    return FurnitureStyle.MidCentury;
                case "Monochrome Sage":
                case "Japandi":
                case "Forest Floor":
                    return FurnitureStyle.Japandi;
                case "Ocean Depths":
                case "Primary Studio":
                case "Ocean Tonal":
                    return FurnitureStyle.Industrial;
                case "Terracotta Desert":
                case "Olive & Plum":
                case "Teal & Terracotta":
                case "Desert Rose":
                case "Bohemian":
                case "Garden Party":
                    return FurnitureStyle.Boho;
            }
            return FromColors(palette);
        }

        static FurnitureStyle FromColors(ColorPalette p)
        {
            Color[] colors = { p.dominant, p.secondary, p.accent, p.neutral, p.highlight };
            float sat = 0f, val = 0f, warm = 0f;
            foreach (var c in colors)
            {
                Color.RGBToHSV(c, out float h, out float s, out float v);
                sat += s;
                val += v;
                // Reds, oranges and yellows count as warm; weighted by how colorful they are.
                if (h < 0.17f || h > 0.94f)
                    warm += s;
            }
            sat /= colors.Length;
            val /= colors.Length;
            warm /= colors.Length;
            if (val < 0.45f && sat < 0.35f)
                return FurnitureStyle.Industrial;
            if (sat > 0.45f && val < 0.7f)
                return FurnitureStyle.MidCentury;
            if (warm > 0.25f)
                return FurnitureStyle.Boho;
            if (sat < 0.2f)
                return val > 0.7f ? FurnitureStyle.Scandinavian : FurnitureStyle.Japandi;
            return FurnitureStyle.Scandinavian;
        }
    }
}
