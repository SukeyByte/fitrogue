using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;
using FitRogue.Player;
using FitRogue.UI;

namespace FitRogue.Onboarding
{
    public enum OnboardingStep
    {
        Welcome,
        FitnessSurvey,
        InjurySelect,
        MovementTutorial,
        MoveTutorial,
        PracticeBattle,
        Complete
    }

    public class OnboardingManager : MonoBehaviour
    {
        public System.Action<OnboardingStep> OnStepChanged;

        public OnboardingStep currentStep = OnboardingStep.Welcome;

        private FitnessProfile profile;

        // Tutorial panel instances
        private FitnessSurveyPanel fitnessSurveyPanel;
        private MovementTutorial movementTutorial;
        private MoveTutorial moveTutorial;
        private PracticeBattle practiceBattle;

        private GameObject welcomeRoot;

        private void Start()
        {
            var repo = new FitnessProfileRepository();
            if (repo.Exists())
            {
                GameManager.Instance.isOnboardingComplete = true;
                return;
            }

            profile = new FitnessProfile();
            SetStep(OnboardingStep.Welcome);
        }

        public void SetStep(OnboardingStep step)
        {
            currentStep = step;
            Debug.Log($"[Onboarding] Step: {step}");
            HideAllPanels();
            ShowPanelForStep(step);
            OnStepChanged?.Invoke(step);
        }

        private void ShowPanelForStep(OnboardingStep step)
        {
            switch (step)
            {
                case OnboardingStep.Welcome:
                    ShowWelcome();
                    break;
                case OnboardingStep.FitnessSurvey:
                    ShowFitnessSurvey();
                    break;
                case OnboardingStep.InjurySelect:
                    ShowFitnessSurvey();
                    break;
                case OnboardingStep.MovementTutorial:
                    ShowMovementTutorial();
                    break;
                case OnboardingStep.MoveTutorial:
                    ShowMoveTutorial();
                    break;
                case OnboardingStep.PracticeBattle:
                    ShowPracticeBattle();
                    break;
                case OnboardingStep.Complete:
                    CompleteOnboarding();
                    break;
            }
        }

        private Canvas FindParentCanvas()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null) return canvas;
            // Fallback: find any canvas
            return FindObjectOfType<Canvas>();
        }

        private Transform GetCanvasTransform()
        {
            var canvas = FindParentCanvas();
            return canvas != null ? canvas.transform : transform;
        }

        private void ShowWelcome()
        {
            if (welcomeRoot != null) Destroy(welcomeRoot);

            var canvasT = GetCanvasTransform();
            welcomeRoot = UIBuilder.CreatePanel("WelcomePanel", canvasT, UIBuilder.OverlayBg);

            UIBuilder.CreateTextAnchored("WelcomeTitle", welcomeRoot.transform,
                "Welcome to FitRogue!", 36, UIBuilder.Gold,
                new Vector2(0, 0.55f), new Vector2(1, 0.75f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            UIBuilder.CreateTextAnchored("WelcomeSub", welcomeRoot.transform,
                "A Fitness Roguelike Adventure", 18, UIBuilder.TextDim,
                new Vector2(0, 0.4f), new Vector2(1, 0.55f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Italic);

            UIBuilder.CreateTextAnchored("WelcomeInstruction", welcomeRoot.transform,
                "Press SPACE to begin setup", 20, UIBuilder.TextWhite,
                new Vector2(0, 0.2f), new Vector2(1, 0.35f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
        }

        private void ShowFitnessSurvey()
        {
            if (fitnessSurveyPanel == null)
            {
                var obj = new GameObject("FitnessSurveyPanel");
                obj.transform.SetParent(GetCanvasTransform(), false);
                fitnessSurveyPanel = obj.AddComponent<FitnessSurveyPanel>();
            }
            fitnessSurveyPanel.Show(this);
        }

        private void ShowMovementTutorial()
        {
            if (movementTutorial == null)
            {
                var obj = new GameObject("MovementTutorial");
                obj.transform.SetParent(GetCanvasTransform(), false);
                movementTutorial = obj.AddComponent<MovementTutorial>();
            }
            movementTutorial.Show(this);
        }

        private void ShowMoveTutorial()
        {
            if (moveTutorial == null)
            {
                var obj = new GameObject("MoveTutorial");
                obj.transform.SetParent(GetCanvasTransform(), false);
                moveTutorial = obj.AddComponent<MoveTutorial>();
            }
            moveTutorial.Show(this);
        }

        private void ShowPracticeBattle()
        {
            if (practiceBattle == null)
            {
                var obj = new GameObject("PracticeBattle");
                obj.transform.SetParent(GetCanvasTransform(), false);
                practiceBattle = obj.AddComponent<PracticeBattle>();
            }
            practiceBattle.Show(this);
        }

        private void HideAllPanels()
        {
            if (welcomeRoot != null) welcomeRoot.SetActive(false);
            if (fitnessSurveyPanel != null) fitnessSurveyPanel.Hide();
            if (movementTutorial != null) movementTutorial.Hide();
            if (moveTutorial != null) moveTutorial.Hide();
            if (practiceBattle != null) practiceBattle.Hide();
        }

        private void Update()
        {
            if (currentStep == OnboardingStep.Welcome && Input.GetKeyDown(KeyCode.Space))
            {
                SetStep(OnboardingStep.FitnessSurvey);
            }
        }

        private void CompleteOnboarding()
        {
            var repo = new FitnessProfileRepository();
            repo.Save(profile);

            GameManager.Instance.fitnessLevel = profile.level;
            GameManager.Instance.playerInjuries = profile.injuries.ToArray();
            GameManager.Instance.SaveOnboardingComplete();
            GameManager.Instance.SaveFitnessProfile();

            Debug.Log("[Onboarding] Complete! Profile saved.");

            GameManager.Instance.SetState(GameState.Menu);
        }

        public void SetFitnessLevel(FitnessLevel level)
        {
            profile = profile.WithLevel(level);
        }

        public void ToggleInjury(InjuryZone injury, bool selected)
        {
            profile = profile.WithInjury(injury, selected);
        }

        public void CompleteSurvey()
        {
            SetStep(OnboardingStep.MovementTutorial);
        }

        public void CompleteInjurySelect()
        {
            SetStep(OnboardingStep.MovementTutorial);
        }

        public void CompleteMovementTutorial()
        {
            SetStep(OnboardingStep.MoveTutorial);
        }

        public void CompleteMoveTutorial()
        {
            SetStep(OnboardingStep.PracticeBattle);
        }

        public void CompletePracticeBattle()
        {
            SetStep(OnboardingStep.Complete);
        }
    }
}
