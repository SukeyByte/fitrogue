using UnityEngine;
using FitRogue.Core;

namespace FitRogue.Onboarding
{
    public class MovementTutorial : MonoBehaviour
    {
        private GameObject tutorialRoot;
        private TextMesh actionText;
        private TextMesh countText;
        private TextMesh instructionText;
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
            tutorialRoot = new GameObject("MovementTutorial");
            tutorialRoot.transform.SetParent(transform);

            // Action name
            var actionObj = new GameObject("ActionName");
            actionObj.transform.SetParent(tutorialRoot.transform);
            actionObj.transform.localPosition = new Vector3(0, 3f, 0);
            actionText = actionObj.AddComponent<TextMesh>();
            actionText.fontSize = 28;
            actionText.color = Color.yellow;
            actionText.alignment = TextAlignment.Center;
            actionText.anchor = TextAnchor.MiddleCenter;

            // Count
            var countObj = new GameObject("Count");
            countObj.transform.SetParent(tutorialRoot.transform);
            countObj.transform.localPosition = new Vector3(0, 1f, 0);
            countText = countObj.AddComponent<TextMesh>();
            countText.fontSize = 24;
            countText.color = Color.green;
            countText.alignment = TextAlignment.Center;
            countText.anchor = TextAnchor.MiddleCenter;

            // Instruction
            var instrObj = new GameObject("Instruction");
            instrObj.transform.SetParent(tutorialRoot.transform);
            instrObj.transform.localPosition = new Vector3(0, -1f, 0);
            instructionText = instrObj.AddComponent<TextMesh>();
            instructionText.fontSize = 16;
            instructionText.color = Color.white;
            instructionText.alignment = TextAlignment.Center;
            instructionText.anchor = TextAnchor.MiddleCenter;

            // Skip hint
            var skipObj = new GameObject("SkipHint");
            skipObj.transform.SetParent(tutorialRoot.transform);
            skipObj.transform.localPosition = new Vector3(0, -3f, 0);
            var skipTM = skipObj.AddComponent<TextMesh>();
            skipTM.text = "Press SPACE to skip / simulate completion";
            skipTM.fontSize = 12;
            skipTM.color = Color.gray;
            skipTM.alignment = TextAlignment.Center;
            skipTM.anchor = TextAnchor.MiddleCenter;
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

            // SPACE simulates a completed action (for testing without MediaPipe)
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
