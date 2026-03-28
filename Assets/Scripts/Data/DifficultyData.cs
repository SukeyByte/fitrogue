using System;
using System.Collections.Generic;

namespace FitRogue.Data
{
    [Serializable]
    public class FitnessLevelConfig
    {
        public string fitnessLevel;
        public float monsterHpMultiplier = 1f;
        public float monsterSpeedMultiplier = 1f;
        public float monsterCountMultiplier = 1f;
        public float spawnIntervalMultiplier = 1f;
    }

    [Serializable]
    public class DifficultyConfig
    {
        public List<FitnessLevelConfig> fitnessLevels = new List<FitnessLevelConfig>();
        public float adaptiveDifficultyThreshold = 0.5f;
        public float adaptiveDifficultyReduction = 0.2f;
    }
}
