using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;
using FitRogue.UI;

namespace FitRogue.Onboarding
{
    public class MovementTutorial : MonoBehaviour
    {
        private GameObject tutorialRoot;
        private Text actionText;
        private Text countText;
        private Text instructionText;
        private OnboardingManager onboardingManager;
        private int completedCount;
        private int requiredCount = 3;
        private int currentActionIndex;
        private bool isActive;

        private readonly string[] actionNames = { "Jumping Jack", "Squat", "High Knees" };
        private readonly string[] actionHints =
        {
            "Spread arms overhead then back down",
            "Bend knees to 90 degrees then stand",
            "Bring knees up to hip height alternating"
        };

        private void Awake()
        {
            CreateTutorial();
            Hide();
        }

        private void CreateTutorial()
        {
            tutorialRoot = UIBuilder.CreatePanel("MovementTutorialPanel", transform, UIBuilder.OverlayBg);

            UIBuilder.CreateTextAnchored("Title", tutorialRoot.transform,
                "Movement Tutorial", 28, UIBuilder.Gold,
                new Vector2(0, 0.8f), new Vector2(1, 0.92f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            var actionObj = UIBuilder.CreateTextAnchored("ActionName", tutorialRoot.transform,
                "", 32, UIBuilder.Accent,
                new Vector2(0.1f, 0.55f), new Vector2(0.9f, 0.75f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);
            actionText = actionObj.GetComponent<Text>();

            var countObj = UIBuilder.CreateTextAnchored("Count", tutorialRoot.transform,
                "", 28, Color.green,
                new Vector2(0.1f, 0.35f), new Vector2(0.9f, 0.55f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
            countText = countObj.GetComponent<Text>();

            var instrObj = UIBuilder.CreateTextAnchored("Instruction", tutorialRoot.transform,
                "", 18, UIBuilder.TextWhite,
                new Vector2(0.1f, 0.18f), new Vector2(0.9f, 0.35f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
            instructionText = instrObj.GetComponent<Text>();

            UIBuilder.CreateTextAnchored("SkipHint", tutorialRoot.transform,
                "Press SPACE to skip / simulate completion", 14, UIBuilder.TextDim,
                new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.15f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
        }

        public void Show(OnboardingManager manager)
        {
            onboardingManager = manager;
            currentActionIndex = 0;
            completedCount = 0;
            isActive = true;
            tutorialRoot.SetActive(true);
            UpdateDisplay();
        }

        public void Hide()
        {
            isActive = false;
            tutorialRoot.SetActive(false);
        }

        private void UpdateDisplay()
        {
            if (currentActionIndex < actionNames.Length)
            {
                actionText.text = $"Action: {actionNames[currentActionIndex]}";
                countText.text = $"{completedCount} / {requiredCount}";
                instructionText.text = actionHints[currentActionIndex];
            }
        }

        private void Update()
        {
            if (!isActive) return;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                completedCount++;
                UpdateDisplay();

                if (completedCount >= requiredCount)
                {
                    currentActionIndex++;
                    completedCount = 0;

                    if (currentActionIndex >= actionNames.Length)
                    {
                        Debug.Log("[MovementTutorial] All actions completed!");
                        onboardingManager.CompleteMovementTutorial();
                        Hide();
                        return;
                    }
                    UpdateDisplay();
                }
            }
        }
    }
}
