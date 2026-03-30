using UnityEngine;
using UnityEngine.UI;

namespace FitRogue.UI
{
    public static class UIBuilder
    {
        public static readonly Color PanelBg = new Color(0.08f, 0.08f, 0.12f, 0.92f);
        public static readonly Color OverlayBg = new Color(0f, 0f, 0f, 0.7f);
        public static readonly Color CardBg = new Color(0.12f, 0.12f, 0.18f, 0.95f);
        public static readonly Color ButtonBg = new Color(0.18f, 0.18f, 0.25f, 0.9f);
        public static readonly Color Gold = new Color(1f, 0.85f, 0.3f);
        public static readonly Color Accent = new Color(0.3f, 0.7f, 1f);
        public static readonly Color TextWhite = new Color(0.9f, 0.9f, 0.95f);
        public static readonly Color TextDim = new Color(0.55f, 0.55f, 0.6f);

        private static Font cachedFont;

        public static Font GetFont()
        {
            if (cachedFont != null) return cachedFont;

            // Try Unity built-in fonts
            var fontNames = new[] { "LegacyRuntime.ttf", "Arial.ttf" };
            foreach (var fontName in fontNames)
            {
                try
                {
                    cachedFont = Resources.GetBuiltinResource<Font>(fontName);
                    if (cachedFont != null)
                    {
                        Debug.Log($"[UIBuilder] Loaded built-in font: {fontName}");
                        return cachedFont;
                    }
                }
                catch (System.ArgumentException) { }
            }

            // Fallback: load system font
            var osFonts = new[] { "Arial", "Helvetica", "Verdana" };
            foreach (var osFont in osFonts)
            {
                cachedFont = Font.CreateDynamicFontFromOSFont(osFont, 14);
                if (cachedFont != null)
                {
                    Debug.Log($"[UIBuilder] Loaded OS font: {osFont}");
                    return cachedFont;
                }
            }

            Debug.LogWarning("[UIBuilder] No font found, using default");
            cachedFont = new Font();
            return cachedFont;
        }

        public static GameObject CreatePanel(string name, Transform parent, Color? bgColor = null)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = obj.AddComponent<Image>();
            image.color = bgColor ?? PanelBg;
            return obj;
        }

        public static GameObject CreatePanelAnchored(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax,
            Color? bgColor = null)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            var image = obj.AddComponent<Image>();
            image.color = bgColor ?? PanelBg;
            return obj;
        }

        public static GameObject CreateText(string name, Transform parent, string text,
            int fontSize, Color color, TextAnchor alignment = TextAnchor.MiddleCenter,
            FontStyle fontStyle = FontStyle.Normal)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var uiText = obj.AddComponent<Text>();
            uiText.text = text;
            uiText.font = GetFont();
            uiText.fontSize = fontSize;
            uiText.color = color;
            uiText.alignment = alignment;
            uiText.fontStyle = fontStyle;

            var outline = obj.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.5f);
            outline.effectDistance = new Vector2(1, -1);
            return obj;
        }

        public static GameObject CreateTextAnchored(string name, Transform parent, string text,
            int fontSize, Color color, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax,
            TextAnchor alignment = TextAnchor.MiddleCenter,
            FontStyle fontStyle = FontStyle.Normal)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            var uiText = obj.AddComponent<Text>();
            uiText.text = text;
            uiText.font = GetFont();
            uiText.fontSize = fontSize;
            uiText.color = color;
            uiText.alignment = alignment;
            uiText.fontStyle = fontStyle;

            var outline = obj.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.5f);
            outline.effectDistance = new Vector2(1, -1);
            return obj;
        }
    }
}
