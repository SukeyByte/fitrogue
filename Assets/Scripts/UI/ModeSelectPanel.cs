using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;

namespace FitRogue.UI
{
    public class ModeSelectPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private bool isVisible;

        private void Awake()
        {
            EnsureStretch();
            CreatePanel();
            Hide();
        }

        private void EnsureStretch()
        {
            var rect = GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
        }

        private void CreatePanel()
        {
            panelRoot = UIBuilder.CreatePanel("ModeSelectPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Neon title
            UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "SELECT MODE", 42, UIBuilder.NeonCyan,
                new Vector2(0, 0.74f), new Vector2(1, 0.88f));
            UIBuilder.CreateTitleDecor(panelRoot.transform, 0.74f, UIBuilder.NeonCyan);

            // Subtitle
            UIBuilder.CreateTextAnchored("Subtitle", panelRoot.transform,
                "CHOOSE YOUR BATTLE STYLE", 13, UIBuilder.TextDim,
                new Vector2(0, 0.64f), new Vector2(1, 0.74f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);

            UIBuilder.CreateDivider("Div1", panelRoot.transform, 0.60f, 0.003f,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.2f));

            // Solo — cyan accent
            CreateModeCard("BtnSolo", "1", "SOLO", "Single player  |  Full challenge",
                0.46f, UIBuilder.NeonCyan,
                () => OnModeSelected(GameMode.SinglePlayer));

            // Co-op — magenta accent
            CreateModeCard("BtnCoop", "2", "CO-OP", "Two players  |  Team battle",
                0.32f, UIBuilder.NeonMagenta,
                () => OnModeSelected(GameMode.MultiPlayer));

            // Back
            UIBuilder.CreateNeonButton("BtnBack", "[ ESC ]  BACK", panelRoot.transform,
                0.12f, 0.06f, 0.28f, 0.72f,
                () => { Hide(); FindObjectOfType<MainMenuPanel>()?.Show(); },
                UIBuilder.TextDim);
        }

        private void CreateModeCard(string name, string key, string title, string desc,
            float center, Color accent, UnityEngine.Events.UnityAction onClick)
        {
            // Card frame with glow border
            var frame = UIBuilder.CreateNeonFrame(name, panelRoot.transform,
                new Vector2(0.15f, center - 0.06f), new Vector2(0.85f, center + 0.06f),
                Vector2.zero, Vector2.zero,
                new Color(accent.r, accent.g, accent.b, 0.25f),
                UIBuilder.BgDark);

            // Make it clickable
            var button = frame.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.1f, 1.1f, 1.2f);
            button.colors = colors;

            // Add image for raycast
            var img = frame.GetComponent<Image>();
            if (img == null) img = frame.AddComponent<Image>();

            // Key badge
            UIBuilder.CreateTextAnchored("Key", frame.transform,
                $"[ {key} ]", 22, accent,
                new Vector2(0, 0), new Vector2(0.18f, 1),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            // Title
            UIBuilder.CreateTextAnchored("Label", frame.transform,
                title, 24, UIBuilder.TextBright,
                new Vector2(0.18f, 0.4f), new Vector2(1, 1),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleLeft, FontStyle.Bold);

            // Description
            UIBuilder.CreateTextAnchored("Desc", frame.transform,
                desc, 13, UIBuilder.TextDim,
                new Vector2(0.18f, 0), new Vector2(1, 0.45f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleLeft);
        }

        private void OnModeSelected(GameMode mode)
        {
            Hide();
            GameManager.Instance.SetGameMode(mode);
            GameManager.Instance.StartGame(mode);
        }

        public void Show()
        {
            isVisible = true;
            panelRoot.SetActive(true);
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);
        }

        private void Update()
        {
            if (!isVisible) return;

            if (Input.GetKeyDown(KeyCode.Alpha1))
                OnModeSelected(GameMode.SinglePlayer);
            else if (Input.GetKeyDown(KeyCode.Alpha2))
                OnModeSelected(GameMode.MultiPlayer);
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                Hide();
                FindObjectOfType<MainMenuPanel>()?.Show();
            }
        }
    }
}
