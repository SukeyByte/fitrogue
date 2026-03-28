using UnityEngine;
using FitRogue.Data;

namespace FitRogue.Core
{
    public class ConfigManager : MonoBehaviour
    {
        public static ConfigManager Instance { get; private set; }

        public SkillsConfig Skills { get; private set; }
        public EnemiesConfig Enemies { get; private set; }
        public WavesConfig Waves { get; private set; }
        public LevelsConfig Levels { get; private set; }
        public MultipliersConfig Multipliers { get; private set; }
        public DifficultyConfig Difficulty { get; private set; }
        public PlayerConfigData PlayerConfig { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllConfigs();
        }

        private void LoadAllConfigs()
        {
            Skills = LoadConfig<SkillsConfig>("Config/skills");
            Enemies = LoadConfig<EnemiesConfig>("Config/enemies");
            Waves = LoadConfig<WavesConfig>("Config/waves");
            Levels = LoadConfig<LevelsConfig>("Config/levels");
            Multipliers = LoadConfig<MultipliersConfig>("Config/player");
            Difficulty = LoadConfig<DifficultyConfig>("Config/difficulty");
            PlayerConfig = new PlayerConfigData();

            Debug.Log("[ConfigManager] All configs loaded successfully.");
        }

        private T LoadConfig<T>(string path) where T : class, new()
        {
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                Debug.LogError($"[ConfigManager] Config not found: {path}");
                return new T();
            }
            return JsonUtility.FromJson<T>(asset.text);
        }

        public EnemyDefinition GetEnemy(string enemyId)
        {
            return Enemies.enemies.Find(e => e.id == enemyId);
        }

        public SkillDefinition GetSkill(string skillId)
        {
            var skill = Skills.warmupPool.Find(s => s.id == skillId);
            if (skill != null) return skill;
            skill = Skills.standardPool.Find(s => s.id == skillId);
            if (skill != null) return skill;
            skill = Skills.ultimatePool.Find(s => s.id == skillId);
            return skill;
        }

        public LevelDefinition GetLevel(int index)
        {
            if (index >= 0 && index < Levels.levels.Count)
                return Levels.levels[index];
            return null;
        }
    }
}
