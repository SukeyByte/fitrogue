using System;
using System.Collections.Generic;

namespace FitRogue.Data
{
    [Serializable]
    public class LevelDefinition
    {
        public string id;
        public string name;
        public string theme;
        public string groundColor;
        public string groundColorAlt;
        public List<string> decorationColors = new List<string>();
        public List<string> enemyTypes = new List<string>();
        public string bossType;
        public float difficultyMultiplier;
        public int mapWidth;
        public int mapHeight;
    }

    [Serializable]
    public class LevelsConfig
    {
        public List<LevelDefinition> levels = new List<LevelDefinition>();
    }
}
