using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using FitRogue.Core;
using FitRogue.Roguelike;

namespace FitRogue.UI
{
    public class DailyRecPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private bool isVisible;
        private List<GameObject> skillCards = new List<GameObject>();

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
            panelRoot = UIBuilder.CreatePanel("DailyRecPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Neon title
            UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "DAILY RECOMMENDATION", 34, UIBuilder.NeonGreen,
                new Vector2(0, 0.84f), new Vector2(1, 0.96f));
            UIBuilder.CreateTitleDecor(panelRoot.transform, 0.84f, UIBuilder.NeonGreen);

            // Subtitle
            UIBuilder.CreateTextAnchored("Subtitle", panelRoot.transform,
                "RECOMMENDED SKILLS FOR YOUR FITNESS LEVEL", 12, UIBuilder.TextDim,
                new Vector2(0, 0.76f), new Vector2(1, 0.84f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);

            // Skill cards area — neon frame
            UIBuilder.CreateNeonFrame("CardsArea", panelRoot.transform,
                new Vector2(0.06f, 0.12f), new Vector2(0.94f, 0.74f),
                Vector2.zero, Vector2.zero,
                new Color(UIBuilder.NeonGreen.r, UIBuilder.NeonGreen.g, UIBuilder.NeonGreen.b, 0.12f),
                UIBuilder.BgDark);

            // Bottom bar
            UIBuilder.CreateNeonButton("BtnBack", "[ ESC ]  BACK", panelRoot.transform,
                0.02f, 0.055f, 0.05f, 0.42f,
                () => { Hide(); FindObjectOfType<MainMenuPanel>()?.Show(); },
                UIBuilder.TextDim);

            UIBuilder.CreateNeonButton("BtnStart", "[ SPACE ]  START GAME", panelRoot.transform,
                0.02f, 0.055f, 0.55f, 0.95f,
                () => { Hide(); GameManager.Instance.StartNewGame(); },
                UIBuilder.NeonCyan);
        }

        public void Show()
        {
            isVisible = true;
            panelRoot.SetActive(true);
            PopulateSkills();
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);
        }

        private void PopulateSkills()
        {
            foreach (var card in skillCards)
            {
                if (card != null) Destroy(card);
            }
            skillCards.Clear();

            var poolGen = new SkillPoolGenerator();
            var pool = poolGen.Generate(GameManager.Instance.playerInjuries);
            var allSkills = pool.GetAllSkills();

            // Find CardsArea to parent skill cards inside it
            var cardsArea = panelRoot.transform.Find("CardsArea");
            Transform parent = cardsArea != null ? cardsArea : panelRoot.transform;

            float y = 0.94f; // start from top of cards area (normalized within CardsArea)
            SkillTier currentTier = (SkillTier)(-1);

            foreach (var skill in allSkills)
            {
                if (skill.tier != currentTier)
                {
                    currentTier = skill.tier;
                    Color tierColor = GetTierColor(currentTier);
                    string tierLabel = GetTierLabel(currentTier);

                    var tierObj = UIBuilder.CreateTextAnchored($"Tier_{currentTier}", parent,
                        tierLabel, 15, tierColor,
                        new Vector2(0.04f, y - 0.05f), new Vector2(0.96f, y),
                        Vector2.zero, Vector2.zero,
                        TextAnchor.MiddleLeft, FontStyle.Bold);
                    skillCards.Add(tierObj);
                    y -= 0.06f;
                }

                if (y < 0.06f) break;

                // Skill card — small neon-bordered row
                var cardFrame = UIBuilder.CreateNeonFrame($"Skill_{skill.name}", parent,
                    new Vector2(0.04f, y - 0.05f), new Vector2(0.96f, y),
                    Vector2.zero, Vector2.zero,
                    new Color(0.12f, 0.12f, 0.22f, 0.6f),
                    UIBuilder.BgDark);
                skillCards.Add(cardFrame);

                // Skill info text
                float calPerUse = Core.CalorieEstimator.EstimateCalories(skill.exerciseType, 1);
                string cardText = $"<b>{skill.name}</b>    " +
                    $"<color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.TextDim)}>" +
                    $"{skill.exerciseType}  |  ~{calPerUse:F1} cal/use</color>";

                var textObj = UIBuilder.CreateTextAnchored($"Text_{skill.name}", cardFrame.transform,
                    cardText, 14, UIBuilder.TextWhite,
                    new Vector2(0, 0), new Vector2(1, 1),
                    new Vector2(10, 2), new Vector2(-10, -2),
                    TextAnchor.MiddleLeft);
                skillCards.Add(textObj);

                y -= 0.065f;
            }

            if (allSkills.Count == 0)
            {
                var emptyObj = UIBuilder.CreateTextAnchored("Empty", parent,
                    "No skills available.\nCheck your config files.", 16, UIBuilder.TextDim,
                    new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.7f),
                    Vector2.zero, Vector2.zero,
                    TextAnchor.MiddleCenter);
                skillCards.Add(emptyObj);
            }
        }

        private Color GetTierColor(SkillTier tier)
        {
            switch (tier)
            {
                case SkillTier.Warmup: return UIBuilder.NeonGreen;
                case SkillTier.Standard: return UIBuilder.NeonCyan;
                case SkillTier.Ultimate: return UIBuilder.NeonYellow;
                case SkillTier.Passive: return UIBuilder.NeonMagenta;
                default: return UIBuilder.TextWhite;
            }
        }

        private string GetTierLabel(SkillTier tier)
        {
            switch (tier)
            {
                case SkillTier.Warmup: return "-- WARMUP --";
                case SkillTier.Standard: return "-- STANDARD --";
                case SkillTier.Ultimate: return "-- ULTIMATE --";
                case SkillTier.Passive: return "-- PASSIVE --";
                default: return $"-- {tier.ToString().ToUpper()} --";
            }
        }

        private void Update()
        {
            if (!isVisible) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Hide();
                FindObjectOfType<MainMenuPanel>()?.Show();
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                Hide();
                GameManager.Instance.StartNewGame();
            }
        }
    }
}
