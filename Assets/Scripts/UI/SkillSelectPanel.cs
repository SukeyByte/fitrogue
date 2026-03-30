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
            // Full-screen dark overlay
            panelRoot = UIBuilder.CreatePanel("SkillSelectPanel", transform, UIBuilder.OverlayBg);

            // Title
            var titleObj = UIBuilder.CreateTextAnchored("Title", panelRoot.transform,
                "Choose a Card", 32, UIBuilder.Gold,
                new Vector2(0, 0.82f), new Vector2(1, 0.95f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);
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
                if (child.gameObject.name != "Title")
                    Destroy(child.gameObject);
            }

            // Section: New Skills
            if (reward.newSkillChoices.Count > 0)
            {
                UIBuilder.CreateTextAnchored("NewSkillsLabel", panelRoot.transform,
                    "New Skills", 18, UIBuilder.Accent,
                    new Vector2(0, 0.7f), new Vector2(1, 0.78f),
                    Vector2.zero, Vector2.zero,
                    TextAnchor.MiddleCenter, FontStyle.Bold);

                int count = reward.newSkillChoices.Count;
                float cardWidth = 0.22f;
                float totalWidth = count * cardWidth + (count - 1) * 0.03f;
                float startX = 0.5f - totalWidth / 2f;

                for (int i = 0; i < count; i++)
                {
                    var skill = reward.newSkillChoices[i];
                    float x = startX + i * (cardWidth + 0.03f);

                    Color tierColor;
                    switch (skill.tier)
                    {
                        case SkillTier.Warmup: tierColor = new Color(0.15f, 0.4f, 0.15f, 0.95f); break;
                        case SkillTier.Standard: tierColor = new Color(0.15f, 0.25f, 0.5f, 0.95f); break;
                        case SkillTier.Ultimate: tierColor = new Color(0.5f, 0.4f, 0.1f, 0.95f); break;
                        default: tierColor = UIBuilder.CardBg; break;
                    }

                    var card = UIBuilder.CreatePanelAnchored($"Card_{i}", panelRoot.transform,
                        new Vector2(x, 0.3f), new Vector2(x + cardWidth, 0.68f),
                        Vector2.zero, Vector2.zero, tierColor);

                    // Card border
                    var outline = card.AddComponent<Outline>();
                    outline.effectColor = new Color(0, 0, 0, 0.6f);
                    outline.effectDistance = new Vector2(2, -2);

                    // Skill name
                    UIBuilder.CreateTextAnchored($"Name_{i}", card.transform,
                        skill.name, 15, UIBuilder.TextWhite,
                        new Vector2(0, 0.8f), new Vector2(1, 1f),
                        new Vector2(6, 0), new Vector2(-6, 0),
                        TextAnchor.MiddleCenter, FontStyle.Bold);

                    // Stats
                    string stats = $"DMG: {skill.baseDamage}\nCD: {skill.cooldown}s";
                    UIBuilder.CreateTextAnchored($"Stats_{i}", card.transform,
                        stats, 12, UIBuilder.TextDim,
                        new Vector2(0, 0.25f), new Vector2(1, 0.8f),
                        new Vector2(6, 0), new Vector2(-6, 0),
                        TextAnchor.MiddleCenter);

                    // Key hint
                    UIBuilder.CreateTextAnchored($"Key_{i}", card.transform,
                        $"[ {i + 1} ]", 18, UIBuilder.Gold,
                        new Vector2(0, 0), new Vector2(1, 0.25f),
                        Vector2.zero, Vector2.zero,
                        TextAnchor.MiddleCenter, FontStyle.Bold);
                }
            }

            // Section: Upgrades
            if (reward.upgradeOptions.Count > 0)
            {
                UIBuilder.CreateTextAnchored("UpgradesLabel", panelRoot.transform,
                    "Upgrades", 18, new Color(0.7f, 0.5f, 1f),
                    new Vector2(0, 0.22f), new Vector2(1, 0.3f),
                    Vector2.zero, Vector2.zero,
                    TextAnchor.MiddleCenter, FontStyle.Bold);

                int count = reward.upgradeOptions.Count;
                float cardWidth = 0.22f;
                float totalWidth = count * cardWidth + (count - 1) * 0.03f;
                float startX = 0.5f - totalWidth / 2f;

                for (int i = 0; i < count; i++)
                {
                    var upgrade = reward.upgradeOptions[i];
                    float x = startX + i * (cardWidth + 0.03f);

                    var card = UIBuilder.CreatePanelAnchored($"UpgradeCard_{i}", panelRoot.transform,
                        new Vector2(x, 0.02f), new Vector2(x + cardWidth, 0.22f),
                        Vector2.zero, Vector2.zero,
                        new Color(0.3f, 0.2f, 0.4f, 0.95f));

                    var outline = card.AddComponent<Outline>();
                    outline.effectColor = new Color(0, 0, 0, 0.6f);
                    outline.effectDistance = new Vector2(2, -2);

                    UIBuilder.CreateTextAnchored($"UpgradeName_{i}", card.transform,
                        upgrade.description, 12, UIBuilder.TextWhite,
                        new Vector2(0, 0.25f), new Vector2(1, 0.85f),
                        new Vector2(6, 0), new Vector2(-6, 0),
                        TextAnchor.MiddleCenter);

                    UIBuilder.CreateTextAnchored($"UpgradeKey_{i}", card.transform,
                        $"[ {i + 4} ]", 16, UIBuilder.Gold,
                        new Vector2(0, 0), new Vector2(1, 0.25f),
                        Vector2.zero, Vector2.zero,
                        TextAnchor.MiddleCenter, FontStyle.Bold);
                }
            }

            Debug.Log("[SkillSelectPanel] Showing selection. Press 1-3 for new skills, 4-6 for upgrades.");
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
