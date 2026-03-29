using UnityEngine;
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
            CreatePanel();
        }

        private void Start()
        {
            // Check if first launch
            var repo = new FitnessProfileRepository();
            if (!repo.Exists())
            {
                // First launch - go to onboarding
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
            panelRoot = new GameObject("MainMenuPanel");
            panelRoot.transform.SetParent(transform);

            // Title
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panelRoot.transform);
            titleObj.transform.localPosition = new Vector3(0, 3, 0);
            var titleText = titleObj.AddComponent<TextMesh>();
            titleText.text = "FitRogueLike";
            titleText.fontSize = 36;
            titleText.color = Color.yellow;
            titleText.alignment = TextAlignment.Center;
            titleText.anchor = TextAnchor.MiddleCenter;

            // Buttons
            CreateButton("StartGame", "1. Start Game", new Vector3(0, 1, 0));
            CreateButton("Daily", "2. Daily Recommendation", new Vector3(0, -0.5f, 0));
            CreateButton("Records", "3. Training Records", new Vector3(0, -2f, 0));
            CreateButton("Settings", "4. Settings", new Vector3(0, -3.5f, 0));
        }

        private void CreateButton(string name, string text, Vector3 position)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(panelRoot.transform);
            btnObj.transform.localPosition = position;

            var tm = btnObj.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 20;
            tm.color = Color.white;
            tm.alignment = TextAlignment.Center;
            tm.anchor = TextAnchor.MiddleCenter;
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
            {
                Debug.Log($"  - {skill.name} ({skill.tier})");
            }
        }

        private void OnRecordsClicked()
        {
            Hide();
            // Show TrainingRecordPanel (created in batch 4)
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
