using UnityEngine;
using FitRogue.Combat;
using FitRogue.Data;

namespace FitRogue.Core
{
    public class WaveManager : MonoBehaviour
    {
        public System.Action<int> OnWaveStart;
        public System.Action OnWaveBreak;
        public System.Action OnLevelComplete;

        private EnemySpawner spawner;
        private bool isActive = false;

        private void Awake()
        {
            spawner = gameObject.AddComponent<EnemySpawner>();
            spawner.OnWaveComplete += HandleWaveComplete;
        }

        public void StartLevel(int levelIndex)
        {
            var level = ConfigManager.Instance.GetLevel(levelIndex);
            if (level == null)
            {
                Debug.LogError($"[WaveManager] Level not found: {levelIndex}");
                return;
            }

            GameManager.Instance.currentWaveIndex = 0;
            isActive = true;
            StartWave(0, level);
        }

        private void StartWave(int waveIndex, LevelDefinition level)
        {
            Debug.Log($"[WaveManager] Starting wave {waveIndex} in {level.name}");
            OnWaveStart?.Invoke(waveIndex);
            spawner.StartWave(waveIndex, level);
        }

        private void HandleWaveComplete(int waveIndex)
        {
            Debug.Log($"[WaveManager] Wave {waveIndex} complete");

            var waves = ConfigManager.Instance.Waves.waves;
            int nextWaveIndex = waveIndex + 1;

            if (nextWaveIndex >= waves.Count)
            {
                // 所有波次完成，关卡结束
                isActive = false;
                OnLevelComplete?.Invoke();
            }
            else
            {
                // 通知进入波次间歇
                GameManager.Instance.currentWaveIndex = nextWaveIndex;
                OnWaveBreak?.Invoke();
            }
        }

        public void ContinueToNextWave()
        {
            var level = ConfigManager.Instance.GetLevel(GameManager.Instance.currentLevelIndex);
            if (level == null) return;

            int waveIndex = GameManager.Instance.currentWaveIndex;
            if (waveIndex < ConfigManager.Instance.Waves.waves.Count)
            {
                StartWave(waveIndex, level);
            }
        }

        public void Stop()
        {
            isActive = false;
        }
    }
}
