using UnityEngine;
using FitRogue.Core;
using FitRogue.Player;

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
            OnStepChanged?.Invoke(step);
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
            SetStep(OnboardingStep.InjurySelect);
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

            var repo = new FitnessProfileRepository();
            repo.Save(profile);

            GameManager.Instance.fitnessLevel = profile.level;
            GameManager.Instance.playerInjuries = profile.injuries.ToArray();
            GameManager.Instance.SaveOnboardingComplete();
            GameManager.Instance.SaveFitnessProfile();

            Debug.Log("[Onboarding] Complete! Profile saved.");
        }
    }
}
