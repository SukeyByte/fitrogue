using UnityEngine;
using FitRogue.Core;

namespace FitRogue.Onboarding
{
    public class MoveTutorial : MonoBehaviour
    {
        private GameObject tutorialRoot;
        private TextMesh directionText;
        private TextMesh instructionText;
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
            tutorialRoot = new GameObject("MoveTutorial");
            tutorialRoot.transform.SetParent(transform);

            var dirObj = new GameObject("Direction");
            dirObj.transform.SetParent(tutorialRoot.transform);
            dirObj.transform.localPosition = new Vector3(0, 2f, 0);
            directionText = dirObj.AddComponent<TextMesh>();
            directionText.fontSize = 32;
            directionText.color = Color.cyan;
            directionText.alignment = TextAlignment.Center;
            directionText.anchor = TextAnchor.MiddleCenter;

            var instrObj = new GameObject("Instruction");
            instrObj.transform.SetParent(tutorialRoot.transform);
            instrObj.transform.localPosition = new Vector3(0, 0, 0);
            instructionText = instrObj.AddComponent<TextMesh>();
            instructionText.fontSize = 18;
            instructionText.color = Color.white;
            instructionText.alignment = TextAlignment.Center;
            instructionText.anchor = TextAnchor.MiddleCenter;

            var skipObj = new GameObject("SkipHint");
            skipObj.transform.SetParent(tutorialRoot.transform);
            skipObj.transform.localPosition = new Vector3(0, -2.5f, 0);
            var skipTM = skipObj.AddComponent<TextMesh>();
            skipTM.text = "Press SPACE to skip";
            skipTM.fontSize = 12;
            skipTM.color = Color.gray;
            skipTM.alignment = TextAlignment.Center;
            skipTM.anchor = TextAnchor.MiddleCenter;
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
