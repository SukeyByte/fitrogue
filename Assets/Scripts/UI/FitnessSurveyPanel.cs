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
            panelRoot = UIBuilder.CreatePanel("FitnessSurveyPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Neon title
            UIBuilder.CreateNeonTitle("PanelTitle", panelRoot.transform,
                "FITNESS SURVEY", 32, UIBuilder.NeonCyan,
                new Vector2(0, 0.82f), new Vector2(1, 0.94f));
            UIBuilder.CreateTitleDecor(panelRoot.transform, 0.82f, UIBuilder.NeonCyan);

            // Question area — neon frame
            var questionFrame = UIBuilder.CreateNeonFrame("QuestionFrame", panelRoot.transform,
                new Vector2(0.1f, 0.28f), new Vector2(0.9f, 0.78f),
                Vector2.zero, Vector2.zero,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.12f),
                UIBuilder.BgDark);

            var qObj = UIBuilder.CreateTextAnchored("Question", questionFrame.transform,
                "", 20, UIBuilder.TextWhite,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(20, 10), new Vector2(-20, -10),
                TextAnchor.MiddleCenter);
            questionText = qObj.GetComponent<Text>();

            // Instruction bar
            var instrFrame = UIBuilder.CreateNeonFrame("InstrFrame", panelRoot.transform,
                new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.24f),
                Vector2.zero, Vector2.zero,
                new Color(UIBuilder.NeonMagenta.r, UIBuilder.NeonMagenta.g, UIBuilder.NeonMagenta.b, 0.1f),
                UIBuilder.BgDark);

            var iObj = UIBuilder.CreateTextAnchored("Instruction", instrFrame.transform,
                "", 14, UIBuilder.NeonMagenta,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(10, 0), new Vector2(-10, 0),
                TextAnchor.MiddleCenter);
            instructionText = iObj.GetComponent<Text>();

            // Progress indicator
            UIBuilder.CreateTextAnchored("Progress", panelRoot.transform,
                "QUESTION 1 OF 2", 12, UIBuilder.TextDim,
                new Vector2(0, 0.04f), new Vector2(1, 0.1f),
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

            var progressText = panelRoot.transform.Find("Progress")?.GetComponent<Text>();
            if (progressText != null)
                progressText.text = $"QUESTION {index + 1} OF 2";

            switch (index)
            {
                case 0:
                    questionText.text = "Your fitness level?\n\n" +
                        $"<color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonGreen)}>  [ 1 ]  Sedentary</color>\n\n" +
                        $"<color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonCyan)}>  [ 2 ]  Occasional</color>\n\n" +
                        $"<color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonYellow)}>  [ 3 ]  Active</color>";
                    instructionText.text = "Press [1]-[3] to select";
                    break;
                case 1:
                    questionText.text = "Any injuries? (multi-select)\n\n" +
                        $"  <color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonCyan)}>[ 1 ] Knee</color>" +
                        $"     <color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonCyan)}>[ 2 ] Back</color>\n\n" +
                        $"  <color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonCyan)}>[ 3 ] Shoulder</color>" +
                        $"   <color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonCyan)}>[ 4 ] Wrist</color>\n\n" +
                        $"\n  <color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.NeonGreen)}>[ 5 ] None</color>" +
                        $"         <color=#{ColorUtility.ToHtmlStringRGBA(UIBuilder.TextDim)}>[ 0 ] Done</color>";
                    instructionText.text = "Press number to toggle, [0] to continue";
                    break;
            }
        }

        private void Update()
        {
            if (!isVisible || onboardingManager == null) return;

            switch (currentQuestion)
            {
                case 0:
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

                case 1:
                    if (Input.GetKeyDown(KeyCode.Alpha1))
                        onboardingManager.ToggleInjury(InjuryZone.Knee, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha2))
                        onboardingManager.ToggleInjury(InjuryZone.Back, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha3))
                        onboardingManager.ToggleInjury(InjuryZone.Shoulder, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha4))
                        onboardingManager.ToggleInjury(InjuryZone.Wrist, true);
                    else if (Input.GetKeyDown(KeyCode.Alpha5))
                        ShowQuestion(2);
                    else if (Input.GetKeyDown(KeyCode.Alpha0))
                        onboardingManager.CompleteSurvey();
                    break;

                case 2:
                    onboardingManager.CompleteSurvey();
                    break;
            }
        }
    }
}
