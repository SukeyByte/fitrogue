using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;
using FitRogue.UI;

namespace FitRogue.Onboarding
{
    public class MoveTutorial : MonoBehaviour
    {
        private GameObject tutorialRoot;
        private Text directionText;
        private Text instructionText;
        private OnboardingManager onboardingManager;
        private int currentStep;
        private bool isActive;

        private readonly string[] directions = { "Left", "Right", "Forward", "Backward" };
        private readonly KeyCode[] keys = { KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S };

        private void Awake()
        {
            CreateTutorial();
            Hide();
        }

        private void CreateTutorial()
        {
            tutorialRoot = UIBuilder.CreatePanel("MoveTutorialPanel", transform, UIBuilder.OverlayBg);

            UIBuilder.CreateTextAnchored("Title", tutorialRoot.transform,
                "Move Tutorial", 28, UIBuilder.Gold,
                new Vector2(0, 0.8f), new Vector2(1, 0.92f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            var dirObj = UIBuilder.CreateTextAnchored("Direction", tutorialRoot.transform,
                "", 40, UIBuilder.Accent,
                new Vector2(0.1f, 0.5f), new Vector2(0.9f, 0.75f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);
            directionText = dirObj.GetComponent<Text>();

            var instrObj = UIBuilder.CreateTextAnchored("Instruction", tutorialRoot.transform,
                "", 20, UIBuilder.TextWhite,
                new Vector2(0.1f, 0.25f), new Vector2(0.9f, 0.5f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
            instructionText = instrObj.GetComponent<Text>();

            UIBuilder.CreateTextAnchored("SkipHint", tutorialRoot.transform,
                "Press SPACE to skip", 14, UIBuilder.TextDim,
                new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.18f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
        }

        public void Show(OnboardingManager manager)
        {
            onboardingManager = manager;
            currentStep = 0;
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
            if (currentStep < directions.Length)
            {
                directionText.text = $"Move {directions[currentStep]}!";
                instructionText.text = $"Press {keys[currentStep]} or lean {directions[currentStep].ToLower()}";
            }
        }

        private void Update()
        {
            if (!isActive) return;

            if (Input.GetKeyDown(keys[currentStep]) || Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log($"[MoveTutorial] Completed: {directions[currentStep]}");
                currentStep++;

                if (currentStep >= directions.Length)
                {
                    Debug.Log("[MoveTutorial] All movements completed!");
                    onboardingManager.CompleteMoveTutorial();
                    Hide();
                    return;
                }
                UpdateDisplay();
            }
        }
    }
}
