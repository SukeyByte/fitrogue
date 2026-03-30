using UnityEngine;
using System.Collections.Generic;
using FitRogue.Data;
using FitRogue.Player;
using FitRogue.Level;
using FitRogue.Roguelike;
using FitRogue.Combat;
using FitRogue.UI;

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
        private CombatSystem combatSystem;
        private LevelThemeApplier themeApplier;

        // UI Panels
        private MainMenuPanel mainMenuPanel;
        private HUDController hudController;
        private PauseMenu pauseMenu;
        private ResultPanel resultPanel;
        private SkillSelectPanel skillSelectPanel;

        // Active players
        private List<PlayerEntity> activePlayers = new List<PlayerEntity>();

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

        private void Start()
        {
            FindUIPanels();
        }

        private void FindUIPanels()
        {
            mainMenuPanel = FindObjectOfType<MainMenuPanel>();
            hudController = FindObjectOfType<HUDController>();
            pauseMenu = FindObjectOfType<PauseMenu>();
            resultPanel = FindObjectOfType<ResultPanel>();
            skillSelectPanel = FindObjectOfType<SkillSelectPanel>();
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
            UpdateUIPanels(newState);
            OnStateChanged?.Invoke(oldState, newState);
        }

        private void UpdateUIPanels(GameState state)
        {
            // Hide all panels
            if (mainMenuPanel != null) mainMenuPanel.Hide();
            if (hudController != null) hudController.Hide();
            if (pauseMenu != null) pauseMenu.Hide();
            if (resultPanel != null) resultPanel.Hide();
            if (skillSelectPanel != null) skillSelectPanel.Hide();

            switch (state)
            {
                case GameState.Menu:
                    if (mainMenuPanel != null) mainMenuPanel.Show();
                    break;

                case GameState.ModeSelect:
                    // Auto-start single player mode
                    StartGame(GameMode.SinglePlayer);
                    break;

                case GameState.Playing:
                case GameState.Boss:
                    if (hudController != null) hudController.Show();
                    break;

                case GameState.WaveRest:
                    if (hudController != null) hudController.Show();
                    break;

                case GameState.Paused:
                    if (hudController != null) hudController.Show();
                    if (pauseMenu != null) pauseMenu.Show();
                    break;

                case GameState.GameOver:
                    if (resultPanel != null)
                    {
                        var snapshot = combatSystem?.GetSnapshot();
                        resultPanel.Show(snapshot, false);
                    }
                    break;

                case GameState.Result:
                    if (resultPanel != null)
                    {
                        var snapshot = combatSystem?.GetSnapshot();
                        resultPanel.Show(snapshot, true);
                    }
                    break;
            }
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

            // Generate skill pool
            var poolGen = new SkillPoolGenerator();
            currentSkillPool = poolGen.Generate(playerInjuries);

            // Spawn players
            playerSpawner.SpawnPlayers(mode);

            // Wire up player events
            WirePlayerEvents();

            // Load first level
            StartLevel(0);
        }

        private void WirePlayerEvents()
        {
            activePlayers.Clear();
            var players = FindObjectsOfType<PlayerEntity>();
            foreach (var player in players)
            {
                activePlayers.Add(player);
                player.OnDeath += HandlePlayerDeath;
                player.OnDamageTaken += HandlePlayerDamageTaken;

                var controller = player.GetComponent<PlayerController>();
                if (controller != null)
                {
                    controller.OnSkillActivated += HandleSkillActivated;
                }
            }

            // Initialize HUD with players
            if (hudController != null)
            {
                hudController.Initialize(players);
            }
        }

        private void HandleSkillActivated(PlayerController player, int skillIndex)
        {
            if (combatSystem != null)
            {
                combatSystem.ExecuteSkill(player, skillIndex);
            }
        }

        private void HandlePlayerDeath(PlayerEntity player)
        {
            Debug.Log($"[GameManager] Player {player.playerIndex} died!");
            SetState(GameState.GameOver);
        }

        private void HandlePlayerDamageTaken(PlayerEntity player, float amount)
        {
            if (combatSystem != null)
            {
                combatSystem.RecordDamageTaken(amount);
            }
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

            // Combat System
            var combatObj = new GameObject("[CombatSystem]");
            combatObj.transform.SetParent(transform);
            combatSystem = combatObj.AddComponent<CombatSystem>();
            combatSystem.Initialize(new RunTracker());

            // Skill Executor
            var executorObj = new GameObject("[SkillExecutor]");
            executorObj.transform.SetParent(transform);
            executorObj.AddComponent<Skills.SkillExecutor>();

            // Level Theme Applier
            var themeObj = new GameObject("[LevelThemeApplier]");
            themeObj.transform.SetParent(transform);
            themeApplier = themeObj.AddComponent<LevelThemeApplier>();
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

            // Apply level theme
            if (themeApplier != null)
            {
                var theme = LevelTheme.FromLevelDefinition(level);
                themeApplier.Apply(theme);
            }

            // Generate tilemap
            tilemapGenerator.GenerateLevel(level);

            // Start first wave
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

            // Get player skills for card selection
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

            // Proceed to next level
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
