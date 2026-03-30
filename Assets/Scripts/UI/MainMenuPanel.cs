using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;
using FitRogue.Player;

namespace FitRogue.UI
{
    public class MainMenuPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private bool isVisible;

        private void Awake()
        {
            EnsureStretch();
            CreatePanel();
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

        private void Start()
        {
            var repo = new FitnessProfileRepository();
            if (!repo.Exists())
            {
                var onboardingObj = new GameObject("[OnboardingManager]");
                onboardingObj.transform.SetParent(transform);
                onboardingObj.AddComponent<Onboarding.OnboardingManager>();
                Hide();
                return;
            }

            Show();
        }

        private void CreatePanel()
        {
            panelRoot = UIBuilder.CreatePanel("MainMenuPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Title with neon glow
            UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "FIT ROGUE", 52, UIBuilder.NeonCyan,
                new Vector2(0, 0.72f), new Vector2(1, 0.88f));

            UIBuilder.CreateTitleDecor(panelRoot.transform, 0.72f, UIBuilder.NeonCyan);

            // Subtitle
            UIBuilder.CreateTextAnchored("Subtitle", panelRoot.transform,
                "FITNESS  x  ROGUELIKE", 14, UIBuilder.TextDim,
                new Vector2(0, 0.62f), new Vector2(1, 0.72f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);

            // Decorative divider
            UIBuilder.CreateDivider("Div1", panelRoot.transform, 0.58f, 0.003f,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.2f));

            // Menu buttons — vertical arcade style
            CreateNeonMenuButton("BtnStart", "1", "START GAME", 0.48f, UIBuilder.NeonCyan, OnStartGameClicked);
            CreateNeonMenuButton("BtnDaily", "2", "DAILY RECOMMEND", 0.37f, UIBuilder.NeonGreen, OnDailyClicked);
            CreateNeonMenuButton("BtnRecords", "3", "TRAINING RECORDS", 0.26f, UIBuilder.NeonYellow, OnRecordsClicked);
            CreateNeonMenuButton("BtnSettings", "4", "SETTINGS", 0.15f, UIBuilder.NeonMagenta, OnSettingsClicked);

            // Bottom decoration
            UIBuilder.CreateDivider("DivBot", panelRoot.transform, 0.06f, 0.002f,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.15f));
        }

        private Button CreateNeonMenuButton(string name, string key, string label,
            float center, Color accent, UnityEngine.Events.UnityAction onClick)
        {
            return UIBuilder.CreateNeonButton(name, $"[ {key} ]  {label}", panelRoot.transform,
                center, 0.07f, 0.18f, 0.82f, onClick, accent);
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

            if (Input.GetKeyDown(KeyCode.Alpha1)) OnStartGameClicked();
            else if (Input.GetKeyDown(KeyCode.Alpha2)) OnDailyClicked();
            else if (Input.GetKeyDown(KeyCode.Alpha3)) OnRecordsClicked();
            else if (Input.GetKeyDown(KeyCode.Alpha4)) OnSettingsClicked();
        }

        private void OnStartGameClicked()
        {
            Hide();
            GameManager.Instance.StartNewGame();
        }

        private void OnDailyClicked()
        {
            Hide();
            var panel = FindObjectOfType<DailyRecPanel>();
            if (panel != null) panel.Show();
        }

        private void OnRecordsClicked()
        {
            Hide();
            var panel = FindObjectOfType<TrainingRecordPanel>();
            if (panel != null) panel.Show();
        }

        private void OnSettingsClicked()
        {
            Hide();
            var panel = FindObjectOfType<SettingsPanel>();
            if (panel != null) panel.Show();
        }
    }
}
