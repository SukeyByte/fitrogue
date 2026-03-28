using UnityEngine;
using FitRogue.Data;
using FitRogue.Player;
using FitRogue.Level;
using FitRogue.Roguelike;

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

        // Sub-managers
        private LevelManager levelManager;
        private WaveManager waveManager;
        private TilemapGenerator tilemapGenerator;
        private PlayerSpawner playerSpawner;
        private CardSelectionManager cardSelectionManager;
        private SkillPool currentSkillPool;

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

        public void StartNewGame()
        {
            currentLevelIndex = 0;
            currentWaveIndex = 0;
            SetState(GameState.ModeSelect);
        }

        public void StartGame(GameMode mode)
        {
            gameMode = mode;
            InitializeSubManagers();

            // 生成技能池
            var poolGen = new SkillPoolGenerator();
            currentSkillPool = poolGen.Generate(playerInjuries);

            // 生成玩家
            playerSpawner.SpawnPlayers(mode);

            // 加载第一关
            StartLevel(0);
        }

        private void InitializeSubManagers()
        {
            // Level Manager
            var levelObj = new GameObject("[LevelManager]");
            levelObj.transform.SetParent(transform);
            levelManager = levelObj.AddComponent<LevelManager>();
            levelManager.OnLevelLoaded += HandleLevelLoaded;
            levelManager.OnAllLevelsComplete += HandleAllLevelsComplete;

            // Tilemap Generator
            var tilemapObj = new GameObject("[TilemapGenerator]");
            tilemapObj.transform.SetParent(transform);
            tilemapGenerator = tilemapObj.AddComponent<TilemapGenerator>();

            // Wave Manager
            var waveObj = new GameObject("[WaveManager]");
            waveObj.transform.SetParent(transform);
            waveManager = waveObj.AddComponent<WaveManager>();
            waveManager.OnWaveStart += HandleWaveStart;
            waveManager.OnWaveBreak += HandleWaveBreak;
            waveManager.OnLevelComplete += HandleLevelComplete;

            // Player Spawner
            var spawnerObj = new GameObject("[PlayerSpawner]");
            spawnerObj.transform.SetParent(transform);
            playerSpawner = spawnerObj.AddComponent<PlayerSpawner>();

            // Card Selection Manager
            var cardObj = new GameObject("[CardSelectionManager]");
            cardObj.transform.SetParent(transform);
            cardSelectionManager = cardObj.AddComponent<CardSelectionManager>();
            cardSelectionManager.OnSelectionComplete += HandleCardSelectionComplete;

            // Skill Executor
            var executorObj = new GameObject("[SkillExecutor]");
            executorObj.transform.SetParent(transform);
            executorObj.AddComponent<Skills.SkillExecutor>();
        }

        private void StartLevel(int index)
        {
            currentLevelIndex = index;
            currentWaveIndex = 0;
            levelManager.LoadLevel(index);
        }

        private void HandleLevelLoaded(LevelDefinition level)
        {
            Debug.Log($"[GameManager] Level loaded: {level.name}");
            SetState(GameState.LevelTransition);

            // 生成地图
            tilemapGenerator.GenerateLevel(level);

            // 开始第一波
            waveManager.StartLevel(currentLevelIndex);
            SetState(GameState.Playing);
        }

        private void HandleWaveStart(int waveIndex)
        {
            currentWaveIndex = waveIndex;
            Debug.Log($"[GameManager] Wave {waveIndex} started");
        }

        private void HandleWaveBreak()
        {
            Debug.Log("[GameManager] Wave break - showing card selection");
            SetState(GameState.WaveRest);

            // 获取玩家技能用于选卡
            var players = FindObjectsOfType<PlayerEntity>();
            if (players.Length > 0)
            {
                cardSelectionManager.ShowSelection(currentSkillPool, players[0].skills, currentWaveIndex);
            }
        }

        private void HandleCardSelectionComplete()
        {
            Debug.Log("[GameManager] Card selection complete, continuing to next wave");
            SetState(GameState.Playing);
            waveManager.ContinueToNextWave();
        }

        private void HandleLevelComplete()
        {
            Debug.Log("[GameManager] Level complete!");
            SetState(GameState.LevelComplete);

            // 延迟后进入下一关
            currentLevelIndex++;
            if (currentLevelIndex >= ConfigManager.Instance.Levels.levels.Count)
            {
                SetState(GameState.Result);
            }
            else
            {
                currentWaveIndex = 0;
                StartLevel(currentLevelIndex);
            }
        }

        private void HandleAllLevelsComplete()
        {
            Debug.Log("[GameManager] All levels complete! Victory!");
            SetState(GameState.Result);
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
