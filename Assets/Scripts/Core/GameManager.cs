using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using FitRogue.Data;
using FitRogue.Player;
using FitRogue.Level;
using FitRogue.Roguelike;
using FitRogue.Combat;
using FitRogue.Camera;
using FitRogue.Audio;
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

        // Camera / Skeleton tracking
        private MediaPipeSetup mediaPipeSetup;
        private CameraManager cameraManager;
        private SkeletonTracker skeletonTracker;
        private MovementMapper movementMapper;
        private CalibrationManager calibrationManager;
        private CameraPreviewUI cameraPreviewUI;

        // Loading overlay
        private UnityEngine.UI.Text loadingStatusText;
        private UnityEngine.UI.Image loadingBarFill;
        private GameObject loadingOverlay;

        // UI Panels
        private MainMenuPanel mainMenuPanel;
        private HUDController hudController;
        private PauseMenu pauseMenu;
        private ResultPanel resultPanel;
        private SkillSelectPanel skillSelectPanel;
        private ModeSelectPanel modeSelectPanel;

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
            SetupPhysicsLayers();
            LoadPlayerPrefs();
        }

        private void SetupPhysicsLayers()
        {
            // Layer 8: Player, Layer 9: Enemy, Layer 10: Projectile
            for (int i = 0; i < 32; i++)
            {
                Physics2D.IgnoreLayerCollision(8, i, i != 9);   // Player ↔ Enemy only
                Physics2D.IgnoreLayerCollision(9, i, i != 8 && i != 10); // Enemy ↔ Player + Projectile
                Physics2D.IgnoreLayerCollision(10, i, i != 9);  // Projectile ↔ Enemy only
            }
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
            modeSelectPanel = FindObjectOfType<ModeSelectPanel>();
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
            if (mainMenuPanel != null) mainMenuPanel.Hide();
            if (hudController != null) hudController.Hide();
            if (pauseMenu != null) pauseMenu.Hide();
            if (resultPanel != null) resultPanel.Hide();
            if (skillSelectPanel != null) skillSelectPanel.Hide();
            if (modeSelectPanel != null) modeSelectPanel.Hide();

            switch (state)
            {
                case GameState.Menu:
                    if (mainMenuPanel != null) mainMenuPanel.Show();
                    break;

                case GameState.ModeSelect:
                    if (modeSelectPanel != null)
                        modeSelectPanel.Show();
                    else
                        StartGame(GameMode.SinglePlayer);
                    break;

                case GameState.Playing:
                case GameState.Boss:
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
            StartCoroutine(StartGameRoutine());
        }

        private IEnumerator StartGameRoutine()
        {
            // 1. Show loading screen
            SetState(GameState.Calibration);
            CreateLoadingOverlay();
            SetLoadingStatus("正在初始化...");

            // 2. Create all sub-managers + camera components
            InitializeSubManagers();

            // 3. Initialize camera + MediaPipe
            SetLoadingStatus("正在启动摄像头...");
            yield return InitializeCameraSystem();

            if (mediaPipeSetup != null && mediaPipeSetup.IsInitialized)
            {
                // 4. Run calibration
                CreateCameraPreview();
                SetLoadingStatus("请站到摄像头前...");
                yield return RunCalibration();

                if (calibrationManager.Stage == CalibrationStage.Complete)
                {
                    SetLoadingStatus("校准完成！即将开始...");
                    yield return new WaitForSeconds(0.5f);
                }
            }

            // 5. Remove loading overlay
            DestroyLoadingOverlay();

            // 6. Generate skill pool
            var poolGen = new SkillPoolGenerator();
            currentSkillPool = poolGen.Generate(playerInjuries);

            // 7. Spawn players (MediaPipe is already ready, so spawner will use it)
            playerSpawner.SpawnPlayers(gameMode);

            // 8. Calibrate player input providers with calibrated hip position
            if (mediaPipeSetup != null && mediaPipeSetup.IsInitialized
                && movementMapper != null && movementMapper.IsCalibrated)
            {
                var hipCenter = calibrationManager.CalibratedHipCenter;
                foreach (var pc in FindObjectsOfType<PlayerController>())
                {
                    var provider = pc.GetInputProvider() as MediaPipeInputProvider;
                    if (provider != null)
                        provider.Calibrate(hipCenter);
                }
            }

            // 9. Wire events and start
            WirePlayerEvents();
            StartLevel(0);
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;

            // Destroy sub-managers
            if (levelManager != null) { Destroy(levelManager.gameObject); levelManager = null; }
            if (waveManager != null) { Destroy(waveManager.gameObject); waveManager = null; }
            if (tilemapGenerator != null) { Destroy(tilemapGenerator.gameObject); tilemapGenerator = null; }
            if (playerSpawner != null) { Destroy(playerSpawner.gameObject); playerSpawner = null; }
            if (cardSelectionManager != null) { Destroy(cardSelectionManager.gameObject); cardSelectionManager = null; }
            if (combatSystem != null) { Destroy(combatSystem.gameObject); combatSystem = null; }
            if (themeApplier != null) { Destroy(themeApplier.gameObject); themeApplier = null; }

            // Shutdown camera & skeleton system
            if (mediaPipeSetup != null) { mediaPipeSetup.Shutdown(); Destroy(mediaPipeSetup.gameObject); mediaPipeSetup = null; }
            if (cameraManager != null) { cameraManager.StopCamera(); Destroy(cameraManager.gameObject); cameraManager = null; }
            if (skeletonTracker != null) { Destroy(skeletonTracker.gameObject); skeletonTracker = null; }
            if (movementMapper != null) { Destroy(movementMapper.gameObject); movementMapper = null; }
            if (calibrationManager != null) { Destroy(calibrationManager.gameObject); calibrationManager = null; }
            if (cameraPreviewUI != null) { Destroy(cameraPreviewUI.gameObject); cameraPreviewUI = null; }

            // Destroy all players
            foreach (var p in activePlayers)
            {
                if (p != null) Destroy(p.gameObject);
            }
            activePlayers.Clear();

            // Clear containers
            ClearContainer("Players");
            ClearContainer("Enemies");
            ClearContainer("Effects");

            SetState(GameState.Menu);
        }

        private void ClearContainer(string name)
        {
            var container = GameObject.Find(name);
            if (container != null)
            {
                for (int i = container.transform.childCount - 1; i >= 0; i--)
                    Destroy(container.transform.GetChild(i).gameObject);
            }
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
                    controller.OnSkillActivated += HandleSkillActivated;
            }

            if (hudController != null)
                hudController.Initialize(players);
        }

        private void HandleSkillActivated(PlayerController player, int skillIndex)
        {
            if (combatSystem != null)
                combatSystem.ExecuteSkill(player, skillIndex);
        }

        private void HandlePlayerDeath(PlayerEntity player)
        {
            Debug.Log($"[GameManager] Player {player.playerIndex} died!");
            SetState(GameState.GameOver);
        }

        private void HandlePlayerDamageTaken(PlayerEntity player, float amount)
        {
            if (combatSystem != null)
                combatSystem.RecordDamageTaken(amount);
        }

        private void InitializeSubManagers()
        {
            var levelObj = new GameObject("[LevelManager]");
            levelObj.transform.SetParent(transform);
            levelManager = levelObj.AddComponent<LevelManager>();
            levelManager.OnLevelLoaded += HandleLevelLoaded;
            levelManager.OnAllLevelsComplete += HandleAllLevelsComplete;

            var tilemapObj = new GameObject("[TilemapGenerator]");
            tilemapObj.transform.SetParent(transform);
            tilemapGenerator = tilemapObj.AddComponent<TilemapGenerator>();

            var waveObj = new GameObject("[WaveManager]");
            waveObj.transform.SetParent(transform);
            waveManager = waveObj.AddComponent<WaveManager>();
            waveManager.OnWaveStart += HandleWaveStart;
            waveManager.OnWaveBreak += HandleWaveBreak;
            waveManager.OnLevelComplete += HandleLevelComplete;

            var spawnerObj = new GameObject("[PlayerSpawner]");
            spawnerObj.transform.SetParent(transform);
            playerSpawner = spawnerObj.AddComponent<PlayerSpawner>();

            var cardObj = new GameObject("[CardSelectionManager]");
            cardObj.transform.SetParent(transform);
            cardSelectionManager = cardObj.AddComponent<CardSelectionManager>();
            cardSelectionManager.OnSelectionComplete += HandleCardSelectionComplete;

            var combatObj = new GameObject("[CombatSystem]");
            combatObj.transform.SetParent(transform);
            combatSystem = combatObj.AddComponent<CombatSystem>();
            combatSystem.Initialize(new RunTracker());

            var executorObj = new GameObject("[SkillExecutor]");
            executorObj.transform.SetParent(transform);
            executorObj.AddComponent<Skills.SkillExecutor>();

            var themeObj = new GameObject("[LevelThemeApplier]");
            themeObj.transform.SetParent(transform);
            themeApplier = themeObj.AddComponent<LevelThemeApplier>();

            // Camera & Skeleton tracking system
            var camObj = new GameObject("[CameraManager]");
            camObj.transform.SetParent(transform);
            cameraManager = camObj.AddComponent<CameraManager>();

            var skelObj = new GameObject("[SkeletonTracker]");
            skelObj.transform.SetParent(transform);
            skeletonTracker = skelObj.AddComponent<SkeletonTracker>();

            var mapperObj = new GameObject("[MovementMapper]");
            mapperObj.transform.SetParent(transform);
            movementMapper = mapperObj.AddComponent<MovementMapper>();

            var calibObj = new GameObject("[CalibrationManager]");
            calibObj.transform.SetParent(transform);
            calibrationManager = calibObj.AddComponent<CalibrationManager>();

            var mpObj = new GameObject("[MediaPipeSetup]");
            mpObj.transform.SetParent(transform);
            mediaPipeSetup = mpObj.AddComponent<MediaPipeSetup>();

            // Audio manager
            var audioObj = new GameObject("[AudioManager]");
            audioObj.transform.SetParent(transform);
            audioObj.AddComponent<AudioManager>();
        }

        private IEnumerator InitializeCameraSystem()
        {
            cameraManager.StartFrontCamera();
            SetLoadingStatus("正在启动摄像头...");
            Debug.Log("[GameManager] Camera system starting...");

            // Wait a frame for camera to start
            yield return null;

            SetLoadingStatus("正在加载姿态检测模型...");
            yield return mediaPipeSetup.Initialize();

            if (!mediaPipeSetup.IsInitialized)
            {
                Debug.LogWarning("[GameManager] MediaPipe init failed — keyboard only");
                SetLoadingStatus("摄像头未就绪，使用键盘控制");
                yield return new WaitForSeconds(1f);
            }
        }

        private IEnumerator RunCalibration()
        {
            calibrationManager.StartCalibration();

            // Wait for detection
            SetLoadingStatus("请站到摄像头前...");
            while (calibrationManager.Stage == CalibrationStage.WaitingForDetection
                || calibrationManager.Stage == CalibrationStage.Idle)
            {
                yield return null;
            }

            if (calibrationManager.Stage == CalibrationStage.Stabilizing)
            {
                SetLoadingStatus("保持姿势，校准中...请勿移动");
                while (calibrationManager.Stage == CalibrationStage.Stabilizing)
                {
                    yield return null;
                }
            }

            if (calibrationManager.Stage == CalibrationStage.Complete)
            {
                Debug.Log("[GameManager] Calibration successful");
            }
            else if (calibrationManager.Stage == CalibrationStage.Failed)
            {
                Debug.LogWarning("[GameManager] Calibration failed — keyboard only");
                SetLoadingStatus("校准失败，使用键盘控制");
                yield return new WaitForSeconds(1f);
            }
        }

        private void CreateCameraPreview()
        {
            var previewObj = new GameObject("[CameraPreview]");
            var canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                previewObj.transform.SetParent(canvas.transform, false);
            }

            cameraPreviewUI = previewObj.AddComponent<CameraPreviewUI>();
            cameraPreviewUI.Show();
        }

        private void CreateLoadingOverlay()
        {
            var canvas = FindObjectOfType<Canvas>();
            if (canvas == null) return;

            loadingOverlay = new GameObject("[LoadingOverlay]");
            loadingOverlay.transform.SetParent(canvas.transform, false);

            var rect = loadingOverlay.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // Dark background
            var bg = loadingOverlay.AddComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0.02f, 0.02f, 0.06f, 0.97f);

            // Title "FIT ROGUE"
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(loadingOverlay.transform, false);
            var titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.2f, 0.62f);
            titleRect.anchorMax = new Vector2(0.8f, 0.72f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            var titleText = titleObj.AddComponent<UnityEngine.UI.Text>();
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 42;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(0.3f, 0.9f, 1f);
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.text = "FIT ROGUE";
            var titleOutline = titleObj.AddComponent<Outline>();
            titleOutline.effectColor = new Color(0.3f, 0.9f, 1f, 0.5f);
            titleOutline.effectDistance = new Vector2(2, -2);

            // Status text
            var textObj = new GameObject("StatusText");
            textObj.transform.SetParent(loadingOverlay.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.15f, 0.45f);
            textRect.anchorMax = new Vector2(0.85f, 0.55f);
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            loadingStatusText = textObj.AddComponent<UnityEngine.UI.Text>();
            loadingStatusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            loadingStatusText.fontSize = 22;
            loadingStatusText.color = new Color(0.6f, 0.8f, 0.9f);
            loadingStatusText.alignment = TextAnchor.MiddleCenter;
            loadingStatusText.text = "正在初始化...";

            // Progress bar background
            var barBgObj = new GameObject("BarBg");
            barBgObj.transform.SetParent(loadingOverlay.transform, false);
            var barBgRect = barBgObj.AddComponent<RectTransform>();
            barBgRect.anchorMin = new Vector2(0.15f, 0.35f);
            barBgRect.anchorMax = new Vector2(0.85f, 0.39f);
            barBgRect.offsetMin = Vector2.zero;
            barBgRect.offsetMax = Vector2.zero;
            var barBg = barBgObj.AddComponent<UnityEngine.UI.Image>();
            barBg.color = new Color(0.1f, 0.1f, 0.15f);
            var barBgOutline = barBgObj.AddComponent<Outline>();
            barBgOutline.effectColor = new Color(0.3f, 0.7f, 1f, 0.3f);
            barBgOutline.effectDistance = new Vector2(1, -1);

            // Progress bar fill
            var barFillObj = new GameObject("BarFill");
            barFillObj.transform.SetParent(barBgObj.transform, false);
            var barFillRect = barFillObj.AddComponent<RectTransform>();
            barFillRect.anchorMin = Vector2.zero;
            barFillRect.anchorMax = new Vector2(0.01f, 1f);
            barFillRect.offsetMin = Vector2.zero;
            barFillRect.offsetMax = Vector2.zero;
            var barFill = barFillObj.AddComponent<UnityEngine.UI.Image>();
            barFill.color = new Color(0.2f, 0.8f, 1f);
        }

        private void SetLoadingStatus(string status)
        {
            if (loadingStatusText != null)
                loadingStatusText.text = status;
        }

        private void SetLoadingProgress(float progress)
        {
            if (loadingBarFill != null)
            {
                loadingBarFill.fillAmount = Mathf.Clamp01(progress);
            }
        }

        private void DestroyLoadingOverlay()
        {
            if (loadingOverlay != null)
            {
                Destroy(loadingOverlay);
                loadingOverlay = null;
                loadingStatusText = null;
            }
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

            if (themeApplier != null)
            {
                var theme = LevelTheme.FromLevelDefinition(level);
                themeApplier.Apply(theme);
            }

            tilemapGenerator.GenerateLevel(level);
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

            var players = FindObjectsOfType<PlayerEntity>();
            if (players.Length > 0)
                cardSelectionManager.ShowSelection(currentSkillPool, players[0].skills, currentWaveIndex);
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

            currentLevelIndex++;
            if (currentLevelIndex >= ConfigManager.Instance.Levels.levels.Count)
                SetState(GameState.Result);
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
                SetState(GameState.LevelComplete);
            else if (currentWaveIndex == waves.Count - 1)
                SetState(GameState.Boss);
            else
                SetState(GameState.WaveRest);
        }

        public void AdvanceLevel()
        {
            currentLevelIndex++;
            currentWaveIndex = 0;
            if (currentLevelIndex >= ConfigManager.Instance.Levels.levels.Count)
                SetState(GameState.Result);
            else
                SetState(GameState.LevelTransition);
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
