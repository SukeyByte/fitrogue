using UnityEngine;
using FitRogue.Data;

namespace FitRogue.Core
{
    public class AdaptiveDifficulty : MonoBehaviour
    {
        private DifficultyConfig difficultyConfig;
        private FitnessLevel currentFitnessLevel;

        public void Initialize(FitnessLevel level)
        {
            currentFitnessLevel = level;
            difficultyConfig = ConfigManager.Instance.Difficulty;
        }

        public FitnessLevelConfig GetCurrentDifficultyParams()
        {
            if (difficultyConfig == null) return new FitnessLevelConfig();

            foreach (var config in difficultyConfig.fitnessLevels)
            {
                if (config.fitnessLevel == currentFitnessLevel.ToString())
                    return config;
            }

            return new FitnessLevelConfig();
        }

        public float GetAdjustedMonsterCount(float baseCount)
        {
            var config = GetCurrentDifficultyParams();
            return baseCount * config.monsterCountMultiplier;
        }

        public float GetAdjustedMonsterHp(float baseHp)
        {
            var config = GetCurrentDifficultyParams();
            return baseHp * config.monsterHpMultiplier;
        }

        public float GetAdjustedSpawnInterval(float baseInterval)
        {
            var config = GetCurrentDifficultyParams();
            return baseInterval * config.spawnIntervalMultiplier;
        }

        // Adaptive: if player performance drops, reduce difficulty
        public float GetAdaptiveReduction(float performanceScore)
        {
            if (difficultyConfig == null) return 0f;

            if (performanceScore < difficultyConfig.adaptiveDifficultyThreshold)
            {
                return difficultyConfig.adaptiveDifficultyReduction;
            }
            return 0f;
        }
    }
}
