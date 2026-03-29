using UnityEngine;
using FitRogue.Core;
using FitRogue.Data;

namespace FitRogue.Level
{
    public class LevelManager : MonoBehaviour
    {
        public System.Action<LevelDefinition> OnLevelLoaded;
        public System.Action OnAllLevelsComplete;

        private int currentLevelIndex = 0;
        private LevelDefinition currentLevel;

        public LevelDefinition CurrentLevel => currentLevel;

        public void LoadLevel(int index)
        {
            var level = ConfigManager.Instance.GetLevel(index);
            if (level == null)
            {
                Debug.LogError($"[LevelManager] Level {index} not found");
                OnAllLevelsComplete?.Invoke();
                return;
            }

            currentLevelIndex = index;
            currentLevel = level;
            GameManager.Instance.currentLevelIndex = index;

            Debug.Log($"[LevelManager] Loaded level: {level.name} ({level.theme})");
            OnLevelLoaded?.Invoke(level);
        }

        public void AdvanceToNextLevel()
        {
            int nextIndex = currentLevelIndex + 1;
            if (nextIndex >= ConfigManager.Instance.Levels.levels.Count)
            {
                Debug.Log("[LevelManager] All levels complete!");
                OnAllLevelsComplete?.Invoke();
            }
            else
            {
                LoadLevel(nextIndex);
            }
        }

        public void RestartFromFirst()
        {
            LoadLevel(0);
        }
    }
}
