using UnityEngine;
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
                    ShowFitnessSurvey(); // Re-use survey panel for injury selection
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

        private void ShowWelcome()
        {
            welcomeRoot = new GameObject("WelcomePanel");
            welcomeRoot.transform.SetParent(transform);

            var titleObj = new GameObject("WelcomeTitle");
            titleObj.transform.SetParent(welcomeRoot.transform);
            titleObj.transform.localPosition = new Vector3(0, 2f, 0);
            var titleTM = titleObj.AddComponent<TextMesh>();
            titleTM.text = "Welcome to FitRogue!";
            titleTM.fontSize = 28;
            titleTM.color = Color.yellow;
            titleTM.alignment = TextAlignment.Center;
            titleTM.anchor = TextAnchor.MiddleCenter;

            var instrObj = new GameObject("WelcomeInstruction");
            instrObj.transform.SetParent(welcomeRoot.transform);
            instrObj.transform.localPosition = new Vector3(0, 0, 0);
            var instrTM = instrObj.AddComponent<TextMesh>();
            instrTM.text = "Press SPACE to begin setup";
            instrTM.fontSize = 18;
            instrTM.color = Color.white;
            instrTM.alignment = TextAlignment.Center;
            instrTM.anchor = TextAnchor.MiddleCenter;
        }

        private void ShowFitnessSurvey()
        {
            if (fitnessSurveyPanel == null)
            {
                var obj = new GameObject("FitnessSurveyPanel");
                obj.transform.SetParent(transform);
                fitnessSurveyPanel = obj.AddComponent<FitnessSurveyPanel>();
            }
            fitnessSurveyPanel.Show(this);
        }

        private void ShowMovementTutorial()
        {
            if (movementTutorial == null)
            {
                var obj = new GameObject("MovementTutorial");
                obj.transform.SetParent(transform);
                movementTutorial = obj.AddComponent<MovementTutorial>();
            }
            movementTutorial.Show(this);
        }

        private void ShowMoveTutorial()
        {
            if (moveTutorial == null)
            {
                var obj = new GameObject("MoveTutorial");
                obj.transform.SetParent(transform);
                moveTutorial = obj.AddComponent<MoveTutorial>();
            }
            moveTutorial.Show(this);
        }

        private void ShowPracticeBattle()
        {
            if (practiceBattle == null)
            {
                var obj = new GameObject("PracticeBattle");
                obj.transform.SetParent(transform);
                practiceBattle = obj.AddComponent<PracticeBattle>();
            }
            practiceBattle.Show(this);
        }

        private void HideAllPanels()
        {
            if (welcomeRoot != null) Destroy(welcomeRoot);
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

            // Return to main menu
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
