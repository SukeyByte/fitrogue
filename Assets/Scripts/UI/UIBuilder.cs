using UnityEngine;
using UnityEngine.UI;

namespace FitRogue.UI
{
    /// <summary>
    /// Neon Arcade UI theme — dark backgrounds, glowing borders, retro-futuristic aesthetic.
    /// All UI is generated programmatically with no external assets.
    /// </summary>
    public static class UIBuilder
    {
        // ── Neon Arcade Palette ──────────────────────────────────────
        public static readonly Color BgDark       = new Color(0.03f, 0.03f, 0.06f, 0.97f);
        public static readonly Color OverlayBg    = new Color(0.02f, 0.02f, 0.05f, 0.85f);
        public static readonly Color PanelBg      = new Color(0.05f, 0.05f, 0.10f, 0.95f);
        public static readonly Color CardBg       = new Color(0.07f, 0.07f, 0.14f, 0.95f);
        public static readonly Color ButtonBg     = new Color(0.06f, 0.06f, 0.12f, 0.90f);
        public static readonly Color ButtonBorder = new Color(0.15f, 0.15f, 0.30f, 1f);

        // Accent colors
        public static readonly Color NeonCyan     = new Color(0f, 0.9f, 1f);
        public static readonly Color NeonMagenta  = new Color(1f, 0f, 0.8f);
        public static readonly Color NeonGreen    = new Color(0f, 1f, 0.53f);
        public static readonly Color NeonYellow   = new Color(1f, 0.95f, 0.2f);
        public static readonly Color Gold         = NeonYellow;

        // Text colors
        public static readonly Color TextWhite    = new Color(0.85f, 0.85f, 0.95f);
        public static readonly Color TextBright   = new Color(0.95f, 0.95f, 1f);
        public static readonly Color TextDim      = new Color(0.35f, 0.35f, 0.50f);
        public static readonly Color Accent       = NeonCyan;

        // Semantic
        public static readonly Color Danger       = new Color(1f, 0.2f, 0.33f);
        public static readonly Color Success      = NeonGreen;

        // Glow colors (same hues but lower alpha for outlines)
        public static readonly Color GlowCyan     = new Color(0f, 0.9f, 1f, 0.6f);
        public static readonly Color GlowMagenta  = new Color(1f, 0f, 0.8f, 0.4f);
        public static readonly Color GlowGreen    = new Color(0f, 1f, 0.53f, 0.4f);
        public static readonly Color GlowYellow   = new Color(1f, 0.95f, 0.2f, 0.5f);

        // Scan line color
        public static readonly Color ScanLine     = new Color(0f, 0.9f, 1f, 0.08f);

        // ── Font ─────────────────────────────────────────────────────
        private static Font cachedFont;

        public static Font GetFont()
        {
            if (cachedFont != null) return cachedFont;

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

            var osFonts = new[] { "Arial", "Helvetica", "Verdana", "Segoe UI" };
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

        // ── Basic Panel Creation ─────────────────────────────────────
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
            image.color = bgColor ?? OverlayBg;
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

        // ── Text Creation ────────────────────────────────────────────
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
            return obj;
        }

        // ── Neon Glow Effect ─────────────────────────────────────────
        /// <summary>
        /// Adds a neon glow outline to any GameObject with a Graphic component.
        /// Uses multiple Outline layers for a soft glow appearance.
        /// </summary>
        public static void AddGlow(GameObject obj, Color glowColor, int distance = 3)
        {
            // Inner glow (tight)
            var inner = obj.AddComponent<Outline>();
            inner.effectColor = glowColor;
            inner.effectDistance = new Vector2(1, -1);

            // Outer glow (soft)
            var outer = obj.AddComponent<Outline>();
            outer.effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, glowColor.a * 0.4f);
            outer.effectDistance = new Vector2(distance, -distance);
        }

        /// <summary>
        /// Adds a subtle shadow for depth.
        /// </summary>
        public static void AddShadow(GameObject obj, Color? shadowColor = null, Vector2? distance = null)
        {
            var shadow = obj.AddComponent<Shadow>();
            shadow.effectColor = shadowColor ?? new Color(0, 0, 0, 0.5f);
            shadow.effectDistance = distance ?? new Vector2(2, -2);
        }

        // ── Neon Decorative Elements ─────────────────────────────────

        /// <summary>
        /// Creates horizontal scan lines across the top/bottom of a panel.
        /// </summary>
        public static void AddScanLines(Transform parent)
        {
            // Top scan line
            CreatePanelAnchored("ScanTop", parent,
                new Vector2(0, 0.96f), new Vector2(1, 0.965f),
                Vector2.zero, Vector2.zero, ScanLine);

            // Bottom scan line
            CreatePanelAnchored("ScanBot", parent,
                new Vector2(0, 0.035f), new Vector2(1, 0.04f),
                Vector2.zero, Vector2.zero, ScanLine);
        }

        /// <summary>
        /// Creates a horizontal divider line with optional neon glow.
        /// </summary>
        public static GameObject CreateDivider(string name, Transform parent,
            float yCenter, float thickness, Color lineColor)
        {
            float half = thickness / 2f;
            return CreatePanelAnchored(name, parent,
                new Vector2(0.08f, yCenter - half), new Vector2(0.92f, yCenter + half),
                Vector2.zero, Vector2.zero,
                lineColor);
        }

        /// <summary>
        /// Creates a neon-bordered frame panel (dark interior, glowing edge).
        /// </summary>
        public static GameObject CreateNeonFrame(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax,
            Color borderColor, Color? interiorColor = null)
        {
            var frame = CreatePanelAnchored(name, parent,
                anchorMin, anchorMax, offsetMin, offsetMax,
                borderColor);
            AddGlow(frame, new Color(borderColor.r, borderColor.g, borderColor.b, 0.3f), 4);

            // Interior slightly inset
            var interior = CreatePanelAnchored(name + "_Inner", frame.transform,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(2, 2), new Vector2(-2, -2),
                interiorColor ?? BgDark);
            return frame;
        }

        // ── Neon Button Factory ──────────────────────────────────────

        /// <summary>
        /// Creates a neon arcade-styled button with glowing border.
        /// </summary>
        public static Button CreateNeonButton(string name, string label, Transform parent,
            float center, float height, float widthMin, float widthMax,
            UnityEngine.Events.UnityAction onClick, Color? accentColor = null)
        {
            var accent = accentColor ?? NeonCyan;
            float half = height / 2f;

            // Button frame (border color)
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            var rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(widthMin, center - half);
            rect.anchorMax = new Vector2(widthMax, center + half);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var bg = btnObj.AddComponent<Image>();
            bg.color = ButtonBg;

            // Border glow
            AddGlow(btnObj, new Color(accent.r, accent.g, accent.b, 0.15f), 3);

            // Border outline
            var border = btnObj.AddComponent<Outline>();
            border.effectColor = new Color(accent.r, accent.g, accent.b, 0.4f);
            border.effectDistance = new Vector2(1, -1);

            // Button component
            var button = btnObj.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.3f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.9f);
            button.colors = colors;

            // Label text
            CreateButtonLabel(btnObj.transform, label, accent);

            return button;
        }

        /// <summary>
        /// Creates a key badge indicator (e.g., "[1]", "[ESC]").
        /// </summary>
        public static GameObject CreateKeyBadge(string keyText, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Color badgeColor)
        {
            var badge = CreatePanelAnchored("Key_" + keyText, parent,
                anchorMin, anchorMax, Vector2.zero, Vector2.zero,
                new Color(badgeColor.r, badgeColor.g, badgeColor.b, 0.15f));

            var border = badge.AddComponent<Outline>();
            border.effectColor = new Color(badgeColor.r, badgeColor.g, badgeColor.b, 0.5f);
            border.effectDistance = new Vector2(1, -1);

            var text = CreateText("Label", badge.transform, keyText, 12, badgeColor);
            return badge;
        }

        private static void CreateButtonLabel(Transform parent, string text, Color accentColor)
        {
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(parent, false);

            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(12, 0);
            textRect.offsetMax = new Vector2(-12, 0);

            var uiText = textObj.AddComponent<Text>();
            uiText.text = text;
            uiText.font = GetFont();
            uiText.fontSize = 20;
            uiText.color = TextBright;
            uiText.alignment = TextAnchor.MiddleCenter;

            // Text shadow for readability
            var shadow = textObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.6f);
            shadow.effectDistance = new Vector2(1, -1);
        }

        // ── Neon Title ───────────────────────────────────────────────

        /// <summary>
        /// Creates a glowing neon title with optional decorative side lines.
        /// </summary>
        public static GameObject CreateNeonTitle(string name, Transform parent,
            string text, int fontSize, Color glowColor,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var obj = CreateTextAnchored(name, parent, text, fontSize, glowColor,
                anchorMin, anchorMax, Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            // Double glow for strong neon effect
            var glow1 = obj.AddComponent<Outline>();
            glow1.effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0.5f);
            glow1.effectDistance = new Vector2(2, -2);

            var glow2 = obj.AddComponent<Outline>();
            glow2.effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0.2f);
            glow2.effectDistance = new Vector2(4, -4);

            return obj;
        }

        /// <summary>
        /// Creates decorative side dashes around a title (── TITLE ──).
        /// </summary>
        public static void CreateTitleDecor(Transform parent, float yCenter, Color lineColor)
        {
            // Left dash
            CreatePanelAnchored("DecorL", parent,
                new Vector2(0.06f, yCenter - 0.003f), new Vector2(0.28f, yCenter + 0.003f),
                Vector2.zero, Vector2.zero,
                new Color(lineColor.r, lineColor.g, lineColor.b, 0.3f));

            // Right dash
            CreatePanelAnchored("DecorR", parent,
                new Vector2(0.72f, yCenter - 0.003f), new Vector2(0.94f, yCenter + 0.003f),
                Vector2.zero, Vector2.zero,
                new Color(lineColor.r, lineColor.g, lineColor.b, 0.3f));
        }
    }
}
