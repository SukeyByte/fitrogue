using UnityEngine;
using UnityEngine.UI;
using FitRogue;
using FitRogue.Core;
using FitRogue.Onboarding;
using FitRogue.Player;

namespace FitRogue.UI
{
    public class FitnessSurveyPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private OnboardingManager onboardingManager;
        private int currentQuestion;
        private Text questionText;
        private Text instructionText;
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
            // Dark panel background
            panelRoot = UIBuilder.CreatePanel("FitnessSurveyPanel", transform, UIBuilder.OverlayBg);

            // Title bar
            UIBuilder.CreatePanelAnchored("TitleBar", panelRoot.transform,
                new Vector2(0.15f, 0.8f), new Vector2(0.85f, 0.93f),
                Vector2.zero, Vector2.zero,
                new Color(0.1f, 0.08f, 0.15f, 0.9f));

            UIBuilder.CreateTextAnchored("PanelTitle", panelRoot.transform,
                "Fitness Survey", 28, UIBuilder.Gold,
                new Vector2(0.15f, 0.8f), new Vector2(0.85f, 0.93f),
                new Vector2(10, 0), new Vector2(-10, 0),
                TextAnchor.MiddleCenter, FontStyle.Bold);

            // Question area background
            UIBuilder.CreatePanelAnchored("QuestionBg", panelRoot.transform,
                new Vector2(0.15f, 0.25f), new Vector2(0.85f, 0.78f),
                Vector2.zero, Vector2.zero,
                new Color(0.08f, 0.08f, 0.12f, 0.95f));

            // Question text
            var qObj = UIBuilder.CreateTextAnchored("Question", panelRoot.transform,
                "", 20, UIBuilder.TextWhite,
                new Vector2(0.15f, 0.25f), new Vector2(0.85f, 0.78f),
                new Vector2(20, 10), new Vector2(-20, -10),
                TextAnchor.MiddleCenter);
            questionText = qObj.GetComponent<Text>();

            // Instruction bar at bottom
            UIBuilder.CreatePanelAnchored("InstrBar", panelRoot.transform,
                new Vector2(0.15f, 0.1f), new Vector2(0.85f, 0.22f),
                Vector2.zero, Vector2.zero,
                new Color(0.1f, 0.1f, 0.13f, 0.9f));

            var iObj = UIBuilder.CreateTextAnchored("Instruction", panelRoot.transform,
                "", 14, UIBuilder.TextDim,
                new Vector2(0.15f, 0.1f), new Vector2(0.85f, 0.22f),
                new Vector2(10, 0), new Vector2(-10, 0),
                TextAnchor.MiddleCenter);
            instructionText = iObj.GetComponent<Text>();

            // Progress dots area
            UIBuilder.CreateTextAnchored("Progress", panelRoot.transform,
                "Question 1 of 2", 12, UIBuilder.TextDim,
                new Vector2(0.15f, 0.04f), new Vector2(0.85f, 0.1f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
        }

        public void Show(OnboardingManager manager)
        {
            onboardingManager = manager;
            currentQuestion = 0;
            isVisible = true;
            panelRoot.SetActive(true);
            ShowQuestion(0);
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);
        }

        private void ShowQuestion(int index)
        {
            currentQuestion = index;

            // Update progress
            var progressText = panelRoot.transform.Find("Progress")?.GetComponent<Text>();
            if (progressText != null)
                progressText.text = $"Question {index + 1} of 2";

            switch (index)
            {
                case 0:
                    questionText.text = "Your fitness level?\n\n" +
                        "<color=#4CAF50>  1  Sedentary</color>\n\n" +
                        "<color=#2196F3>  2  Occasional</color>\n\n" +
                        "<color=#FF9800>  3  Active</color>";
                    instructionText.text = "Press 1-3 to select";
                    break;
                case 1:
                    questionText.text = "Any injuries? (multi-select)\n\n" +
                        "  1  Knee     2  Back\n\n" +
                        "  3  Shoulder  4  Wrist\n\n" +
                        "  5  None     0  Done";
                    instructionText.text = "Press number to toggle, 0 to continue";
                    break;
            }
        }

        private void Update()
        {
            if (!isVisible || onboardingManager == null) return;

            switch (currentQuestion)
            {
                case 0: // Fitness level
                    if (Input.GetKeyDown(KeyCode.Alpha1))
                    {
                        onboardingManager.SetFitnessLevel(FitnessLevel.Sedentary);
                        ShowQuestion(1);
                    }
                    else if (Input.GetKeyDown(KeyCode.Alpha2))
                    {
                        onboardingManager.SetFitnessLevel(FitnessLevel.Occasional);
                        ShowQuestion(1);
                    }
                    else if (Input.GetKeyDown(KeyCode.Alpha3))
                    {
                        onboardingManager.SetFitnessLevel(FitnessLevel.Active);
                        ShowQuestion(1);
                    }
                    break;

                case 1: // Injury zones (multi-select)
                    if (Input.GetKeyDown(KeyCode.Alpha1))
                        onboardingManager.ToggleInjury(InjuryZone.Knee, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha2))
                        onboardingManager.ToggleInjury(InjuryZone.Back, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha3))
                        onboardingManager.ToggleInjury(InjuryZone.Shoulder, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha4))
                        onboardingManager.ToggleInjury(InjuryZone.Wrist, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha5))
                        ShowQuestion(2); // Skip - no injuries
                    else if (Input.GetKeyDown(KeyCode.Alpha0))
                        onboardingManager.CompleteSurvey();
                    break;

                case 2: // Age range (skipped, go straight to complete)
                    onboardingManager.CompleteSurvey();
                    break;
            }
        }
    }
}
