using UnityEngine;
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
        private TextMesh titleText;

        private void Awake()
        {
            CreatePanel();
            Hide();
        }

        private void CreatePanel()
        {
            panelRoot = new GameObject("SkillSelectPanel");
            panelRoot.transform.SetParent(transform);

            // Title
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panelRoot.transform);
            titleObj.transform.localPosition = new Vector3(0, 3, 0);
            titleText = titleObj.AddComponent<TextMesh>();
            titleText.text = "Choose a Card";
            titleText.fontSize = 28;
            titleText.color = Color.white;
            titleText.alignment = TextAlignment.Center;
            titleText.anchor = TextAnchor.MiddleCenter;
        }

        public void Show(RewardOption reward)
        {
            currentReward = reward;
            isVisible = true;
            panelRoot.SetActive(true);

            // Display new skill options
            for (int i = 0; i < reward.newSkillChoices.Count; i++)
            {
                CreateCard(reward.newSkillChoices[i], i, -3f + i * 3f, 1f, true);
            }

            // Display upgrade options
            for (int i = 0; i < reward.upgradeOptions.Count; i++)
            {
                CreateUpgradeCard(reward.upgradeOptions[i], i, -3f + i * 3f, -1.5f);
            }

            Debug.Log("[SkillSelectPanel] Showing selection. Press 1-3 for new skills, 4-6 for upgrades.");
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);

            // Clean up card objects
            foreach (Transform child in panelRoot.transform)
            {
                if (child.gameObject != titleText.gameObject)
                    Destroy(child.gameObject);
            }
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

        private void CreateCard(Data.SkillDefinition skill, int index, float x, float y, bool isNew)
        {
            var cardObj = new GameObject($"Card_{index}");
            cardObj.transform.SetParent(panelRoot.transform);
            cardObj.transform.localPosition = new Vector3(x, y, 0);

            // Card background
            var bg = cardObj.AddComponent<SpriteRenderer>();
            Color cardColor;
            switch (skill.tier)
            {
                case SkillTier.Warmup: cardColor = new Color(0.2f, 0.6f, 0.2f, 0.8f); break;
                case SkillTier.Standard: cardColor = new Color(0.2f, 0.4f, 0.8f, 0.8f); break;
                case SkillTier.Ultimate: cardColor = new Color(0.8f, 0.7f, 0.1f, 0.8f); break;
                default: cardColor = new Color(0.5f, 0.5f, 0.5f, 0.8f); break;
            }

            int size = 32;
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = cardColor;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;
            bg.sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32);
            bg.sortingOrder = 10;

            // Card text
            var textObj = new GameObject($"CardText_{index}");
            textObj.transform.SetParent(cardObj.transform);
            textObj.transform.localPosition = Vector3.back;
            var tm = textObj.AddComponent<TextMesh>();
            tm.text = $"{skill.name}\nDMG:{skill.baseDamage} CD:{skill.cooldown}s";
            tm.fontSize = 12;
            tm.color = Color.white;
            tm.alignment = TextAlignment.Center;
            tm.anchor = TextAnchor.MiddleCenter;
        }

        private void CreateUpgradeCard(SkillUpgradeOption option, int index, float x, float y)
        {
            var cardObj = new GameObject($"UpgradeCard_{index}");
            cardObj.transform.SetParent(panelRoot.transform);
            cardObj.transform.localPosition = new Vector3(x, y, 0);

            var textObj = new GameObject($"UpgradeText_{index}");
            textObj.transform.SetParent(cardObj.transform);
            textObj.transform.localPosition = Vector3.back;
            var tm = textObj.AddComponent<TextMesh>();
            tm.text = option.description;
            tm.fontSize = 14;
            tm.color = Color.cyan;
            tm.alignment = TextAlignment.Center;
            tm.anchor = TextAnchor.MiddleCenter;
        }
    }
}
