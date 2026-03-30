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
            // Full-screen dark background
            panelRoot = UIBuilder.CreatePanel("MainMenuPanel", transform, UIBuilder.OverlayBg);

            // Title
            UIBuilder.CreateTextAnchored("Title", panelRoot.transform,
                "FIT ROGUE", 48, UIBuilder.Gold,
                new Vector2(0, 0.65f), new Vector2(1, 0.85f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            // Subtitle
            UIBuilder.CreateTextAnchored("Subtitle", panelRoot.transform,
                "- Fitness Roguelike -", 18, UIBuilder.TextDim,
                new Vector2(0, 0.55f), new Vector2(1, 0.65f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Italic);

            // Menu buttons
            CreateMenuButton("BtnStart", "1  Start Game", 0.42f, OnStartGameClicked);
            CreateMenuButton("BtnDaily", "2  Daily Recommendation", 0.33f, OnDailyClicked);
            CreateMenuButton("BtnRecords", "3  Training Records", 0.24f, OnRecordsClicked);
            CreateMenuButton("BtnSettings", "4  Settings", 0.15f, OnSettingsClicked);
        }

        private void CreateMenuButton(string name, string text, float center, UnityEngine.Events.UnityAction onClick)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(panelRoot.transform, false);

            var rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.25f, center - 0.04f);
            rect.anchorMax = new Vector2(0.75f, center + 0.04f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var bg = btnObj.AddComponent<Image>();
            bg.color = UIBuilder.ButtonBg;

            var button = btnObj.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            button.colors = colors;

            // Button text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);

            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var uiText = textObj.AddComponent<Text>();
            uiText.text = text;
            uiText.font = UIBuilder.GetFont();
            uiText.fontSize = 22;
            uiText.color = UIBuilder.TextWhite;
            uiText.alignment = TextAnchor.MiddleCenter;

            var outline = textObj.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.4f);
            outline.effectDistance = new Vector2(1, -1);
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
            var poolGen = new Roguelike.SkillPoolGenerator();
            var pool = poolGen.Generate(GameManager.Instance.playerInjuries);
            Debug.Log("[MainMenu] Today's recommended skills:");
            foreach (var skill in pool.GetAllSkills())
                Debug.Log($"  - {skill.name} ({skill.tier})");
        }

        private void OnRecordsClicked()
        {
            Hide();
            var recordsPanel = FindObjectOfType<TrainingRecordPanel>();
            if (recordsPanel != null)
                recordsPanel.Show();
            else
                Debug.Log("[MainMenu] Training records panel not available yet.");
        }

        private void OnSettingsClicked()
        {
            Debug.Log("[MainMenu] Settings panel not implemented yet.");
        }
    }
}
