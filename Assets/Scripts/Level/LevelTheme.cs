using UnityEngine;
using FitRogue.Data;

namespace FitRogue.Level
{
    public class LevelTheme
    {
        public readonly string themeName;
        public readonly Color backgroundColor;
        public readonly Color groundColor;
        public readonly Color groundColorAlt;
        public readonly Color[] decorationColors;

        public LevelTheme(string themeName, Color backgroundColor, Color groundColor,
            Color groundColorAlt, Color[] decorationColors)
        {
            this.themeName = themeName;
            this.backgroundColor = backgroundColor;
            this.groundColor = groundColor;
            this.groundColorAlt = groundColorAlt;
            this.decorationColors = decorationColors;
        }

        public static LevelTheme FromLevelDefinition(LevelDefinition def)
        {
            Color bgColor = GetThemeBackground(def.theme);
            Color ground = ParseColor(def.groundColor, new Color(0.3f, 0.59f, 0.31f));
            Color groundAlt = ParseColor(def.groundColorAlt, ground * 0.85f);

            var decorations = new Color[def.decorationColors.Count];
            for (int i = 0; i < def.decorationColors.Count; i++)
            {
                decorations[i] = ParseColor(def.decorationColors[i], Color.white);
            }

            return new LevelTheme(def.theme, bgColor, ground, groundAlt, decorations);
        }

        private static Color GetThemeBackground(string theme)
        {
            switch (theme)
            {
                case "grassland":
                    return new Color(0.53f, 0.81f, 0.92f); // #87CEEB
                case "desert":
                    return new Color(1f, 0.65f, 0.15f); // #FFA726
                case "sky":
                    return new Color(0.7f, 0.9f, 0.99f); // #B3E5FC
                default:
                    return new Color(0.1f, 0.1f, 0.15f);
            }
        }

        private static Color ParseColor(string hex, Color fallback)
        {
            if (string.IsNullOrEmpty(hex)) return fallback;
            Color color;
            if (ColorUtility.TryParseHtmlString(hex, out color))
                return color;
            return fallback;
        }
    }
}
