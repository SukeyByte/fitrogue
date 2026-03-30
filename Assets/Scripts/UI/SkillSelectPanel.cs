using UnityEngine;
using UnityEngine.UI;
using FitRogue.Roguelike;
using FitRogue.Player;

namespace FitRogue.UI
{
    public class SkillSelectPanel : MonoBehaviour
    {
        public System.Action<int> OnNewSkillSelected;
        public System.Action<int> OnUpgradeSelected;

        private RewardOption currentReward;
        private bool isVisible;

        private GameObject panelRoot;
        private Text titleText;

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
            panelRoot = UIBuilder.CreatePanel("SkillSelectPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            var titleObj = UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "CHOOSE A CARD", 34, UIBuilder.Gold,
                new Vector2(0, 0.84f), new Vector2(1, 0.95f));
            titleText = titleObj.GetComponent<Text>();
        }

        public void Show(RewardOption reward)
        {
            currentReward = reward;
            isVisible = true;
            panelRoot.SetActive(true);

            // Clear previous cards
            foreach (Transform child in panelRoot.transform)
            {
                if (child.gameObject.name != "Title" && child.gameObject.name != "ScanTop" && child.gameObject.name != "ScanBot")
                    Destroy(child.gameObject);
            }

            // New Skills section
            if (reward.newSkillChoices.Count > 0)
            {
                UIBuilder.CreateTextAnchored("NewSkillsLabel", panelRoot.transform,
                    "-- NEW SKILLS --", 16, UIBuilder.NeonCyan,
                    new Vector2(0, 0.72f), new Vector2(1, 0.78f),
                    Vector2.zero, Vector2.zero,
                    TextAnchor.MiddleCenter, FontStyle.Bold);

                int count = reward.newSkillChoices.Count;
                float cardWidth = 0.24f;
                float gap = 0.03f;
                float totalWidth = count * cardWidth + (count - 1) * gap;
                float startX = 0.5f - totalWidth / 2f;

                for (int i = 0; i < count; i++)
                {
                    var skill = reward.newSkillChoices[i];
                    float x = startX + i * (cardWidth + gap);

                    Color tierColor = GetTierBorderColor(skill.tier);

                    var card = UIBuilder.CreateNeonFrame($"Card_{i}", panelRoot.transform,
                        new Vector2(x, 0.32f), new Vector2(x + cardWidth, 0.70f),
                        Vector2.zero, Vector2.zero,
                        tierColor, UIBuilder.BgDark);

                    // Skill name
                    UIBuilder.CreateTextAnchored($"Name_{i}", card.transform,
                        skill.name, 16, UIBuilder.TextBright,
                        new Vector2(0, 0.78f), new Vector2(1, 1f),
                        new Vector2(8, 0), new Vector2(-8, 0),
                        TextAnchor.MiddleCenter, FontStyle.Bold);

                    // Stats
                    string stats = $"DMG: {skill.baseDamage}\nCD: {skill.cooldown}s";
                    UIBuilder.CreateTextAnchored($"Stats_{i}", card.transform,
                        stats, 12, UIBuilder.TextDim,
                        new Vector2(0, 0.28f), new Vector2(1, 0.78f),
                        new Vector2(8, 0), new Vector2(-8, 0),
                        TextAnchor.MiddleCenter);

                    // Key badge
                    UIBuilder.CreateTextAnchored($"Key_{i}", card.transform,
                        $"[ {i + 1} ]", 20, UIBuilder.NeonYellow,
                        new Vector2(0, 0), new Vector2(1, 0.28f),
                        Vector2.zero, Vector2.zero,
                        TextAnchor.MiddleCenter, FontStyle.Bold);
                }
            }

            // Upgrades section
            if (reward.upgradeOptions.Count > 0)
            {
                UIBuilder.CreateTextAnchored("UpgradesLabel", panelRoot.transform,
                    "-- UPGRADES --", 16, UIBuilder.NeonMagenta,
                    new Vector2(0, 0.24f), new Vector2(1, 0.30f),
                    Vector2.zero, Vector2.zero,
                    TextAnchor.MiddleCenter, FontStyle.Bold);

                int count = reward.upgradeOptions.Count;
                float cardWidth = 0.24f;
                float gap = 0.03f;
                float totalWidth = count * cardWidth + (count - 1) * gap;
                float startX = 0.5f - totalWidth / 2f;

                for (int i = 0; i < count; i++)
                {
                    var upgrade = reward.upgradeOptions[i];
                    float x = startX + i * (cardWidth + gap);

                    var card = UIBuilder.CreateNeonFrame($"UpgradeCard_{i}", panelRoot.transform,
                        new Vector2(x, 0.04f), new Vector2(x + cardWidth, 0.24f),
                        Vector2.zero, Vector2.zero,
                        new Color(UIBuilder.NeonMagenta.r, UIBuilder.NeonMagenta.g, UIBuilder.NeonMagenta.b, 0.3f),
                        UIBuilder.BgDark);

                    UIBuilder.CreateTextAnchored($"UpgradeName_{i}", card.transform,
                        upgrade.description, 13, UIBuilder.TextWhite,
                        new Vector2(0, 0.25f), new Vector2(1, 0.85f),
                        new Vector2(6, 0), new Vector2(-6, 0),
                        TextAnchor.MiddleCenter);

                    UIBuilder.CreateTextAnchored($"UpgradeKey_{i}", card.transform,
                        $"[ {i + 4} ]", 18, UIBuilder.NeonMagenta,
                        new Vector2(0, 0), new Vector2(1, 0.25f),
                        Vector2.zero, Vector2.zero,
                        TextAnchor.MiddleCenter, FontStyle.Bold);
                }
            }

            Debug.Log("[SkillSelectPanel] Showing selection. Press 1-3 for new skills, 4-6 for upgrades.");
        }

        private Color GetTierBorderColor(SkillTier tier)
        {
            switch (tier)
            {
                case SkillTier.Warmup: return new Color(UIBuilder.NeonGreen.r, UIBuilder.NeonGreen.g, UIBuilder.NeonGreen.b, 0.4f);
                case SkillTier.Standard: return new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.4f);
                case SkillTier.Ultimate: return new Color(UIBuilder.NeonYellow.r, UIBuilder.NeonYellow.g, UIBuilder.NeonYellow.b, 0.5f);
                default: return new Color(UIBuilder.NeonMagenta.r, UIBuilder.NeonMagenta.g, UIBuilder.NeonMagenta.b, 0.3f);
            }
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);
            currentReward = null;
        }

        private void Update()
        {
            if (!isVisible || currentReward == null) return;

            if (Input.GetKeyDown(KeyCode.Alpha1) && currentReward.newSkillChoices.Count > 0)
            {
                OnNewSkillSelected?.Invoke(0);
                Hide();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) && currentReward.newSkillChoices.Count > 1)
            {
                OnNewSkillSelected?.Invoke(1);
                Hide();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) && currentReward.newSkillChoices.Count > 2)
            {
                OnNewSkillSelected?.Invoke(2);
                Hide();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4) && currentReward.upgradeOptions.Count > 0)
            {
                OnUpgradeSelected?.Invoke(0);
                Hide();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha5) && currentReward.upgradeOptions.Count > 1)
            {
                OnUpgradeSelected?.Invoke(1);
                Hide();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha6) && currentReward.upgradeOptions.Count > 2)
            {
                OnUpgradeSelected?.Invoke(2);
                Hide();
            }
        }
    }
}
