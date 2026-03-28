using UnityEngine;
using FitRogue.Data;

namespace FitRogue.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        public GameState currentState = GameState.Menu;
        public GameMode gameMode = GameMode.SinglePlayer;

        [Header("Progress")]
        public int currentLevelIndex = 0;
        public int currentWaveIndex = 0;
        public bool isOnboardingComplete = false;

        [Header("Fitness Profile")]
        public FitnessLevel fitnessLevel = FitnessLevel.Occasional;
        public InjuryZone[] playerInjuries = new InjuryZone[0];

        public System.Action<GameState, GameState> OnStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadPlayerPrefs();
        }

        private void LoadPlayerPrefs()
        {
            isOnboardingComplete = PlayerPrefs.GetInt("OnboardingComplete", 0) == 1;
            int fitnessInt = PlayerPrefs.GetInt("FitnessLevel", 1);
            fitnessLevel = (FitnessLevel)fitnessInt;
        }

        public void SetState(GameState newState)
        {
            var oldState = currentState;
            currentState = newState;
            Debug.Log($"[GameManager] State: {oldState} -> {newState}");
            OnStateChanged?.Invoke(oldState, newState);
        }

        public void SetGameMode(GameMode mode)
        {
            gameMode = mode;
        }

        public ModeMultipliers GetCurrentMultipliers()
        {
            if (ConfigManager.Instance == null || ConfigManager.Instance.Multipliers == null)
                return new ModeMultipliers();

            return gameMode == GameMode.SinglePlayer
                ? ConfigManager.Instance.Multipliers.singlePlayer
                : ConfigManager.Instance.Multipliers.multiPlayer;
        }

        public int GetSkillSlots()
        {
            return GetCurrentMultipliers().skillSlots;
        }

        public void AdvanceWave()
        {
            var waves = ConfigManager.Instance.Waves.waves;
            currentWaveIndex++;
            if (currentWaveIndex >= waves.Count)
            {
                SetState(GameState.LevelComplete);
            }
            else if (currentWaveIndex == waves.Count - 1)
            {
                SetState(GameState.Boss);
            }
            else
            {
                SetState(GameState.WaveRest);
            }
        }

        public void AdvanceLevel()
        {
            currentLevelIndex++;
            currentWaveIndex = 0;
            if (currentLevelIndex >= ConfigManager.Instance.Levels.levels.Count)
            {
                SetState(GameState.Result);
            }
            else
            {
                SetState(GameState.LevelTransition);
            }
        }

        public void StartNewGame()
        {
            currentLevelIndex = 0;
            currentWaveIndex = 0;
            SetState(GameState.ModeSelect);
        }

        public void SaveOnboardingComplete()
        {
            isOnboardingComplete = true;
            PlayerPrefs.SetInt("OnboardingComplete", 1);
            PlayerPrefs.Save();
        }

        public void SaveFitnessProfile()
        {
            PlayerPrefs.SetInt("FitnessLevel", (int)fitnessLevel);
            PlayerPrefs.Save();
        }
    }
}
