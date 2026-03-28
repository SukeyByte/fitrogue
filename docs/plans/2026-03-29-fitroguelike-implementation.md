# FitRogueLike 实现计划

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** 构建一个双人/单人健身肉鸽手机游戏，Unity + C#，像素风格，配置文件驱动

**Architecture:** Unity 2022 LTS 项目，所有数据通过 JSON 配置文件驱动，场景通过 Editor 脚本自动生成。游戏核心为状态机驱动的 GameManager，配合 ConfigManager 加载所有数值。前期用键盘输入作为骨骼捕捉的占位。

**Tech Stack:** Unity 2022 LTS, C#, JsonUtility, MediaPipe Unity Plugin (Phase 6)

---

## Phase 1: 项目搭建与核心框架

### Task 1.1: 创建项目目录结构

**Files:**
- Create: `Assets/Scripts/Core/` 目录
- Create: `Assets/Scripts/Data/` 目录
- Create: `Assets/Scripts/Player/` 目录
- Create: `Assets/Scripts/Camera/` 目录
- Create: `Assets/Scripts/Combat/` 目录
- Create: `Assets/Scripts/Skills/` 目录
- Create: `Assets/Scripts/Level/` 目录
- Create: `Assets/Scripts/Roguelike/` 目录
- Create: `Assets/Scripts/UI/` 目录
- Create: `Assets/Scripts/Onboarding/` 目录
- Create: `Assets/Scripts/Editor/` 目录
- Create: `Assets/Resources/Config/` 目录
- Create: `Assets/Resources/Skills/` 目录
- Create: `Assets/Resources/Enemies/` 目录
- Create: `Assets/Resources/Levels/` 目录
- Create: `Assets/Resources/UI/` 目录
- Create: `Assets/Prefabs/` 目录

**Step 1:** 创建所有目录

**Step 2:** 创建 `.gitkeep` 文件保持空目录（Unity 会自动生成 .meta 文件）

**Step 3:** Commit
```
git add .
git commit -m "chore: create project directory structure"
```

---

### Task 1.2: 创建枚举定义

**Files:**
- Create: `Assets/Scripts/Core/GameState.cs`
- Create: `Assets/Scripts/Core/GameMode.cs`

**Step 1:** 创建 GameState.cs

```csharp
namespace FitRogue
{
    public enum GameState
    {
        Menu,
        ModeSelect,
        Calibration,
        SkillSelect,
        Playing,
        WaveRest,
        CardSelect,
        Boss,
        LevelTransition,
        LevelComplete,
        GameOver,
        Result,
        Paused
    }
}
```

**Step 2:** 创建 GameMode.cs

```csharp
namespace FitRogue
{
    public enum GameMode
    {
        SinglePlayer,
        MultiPlayer
    }

    public enum SkillTier
    {
        Warmup,
        Standard,
        Ultimate,
        Passive
    }

    public enum FitnessLevel
    {
        Sedentary,
        Occasional,
        Active
    }

    public enum InjuryZone
    {
        None,
        Knee,
        Back,
        Shoulder,
        Wrist
    }
}
```

**Step 3:** Commit
```
git add Assets/Scripts/Core/GameState.cs Assets/Scripts/Core/GameMode.cs
git commit -m "feat: add game state and enum definitions"
```

---

### Task 1.3: 创建数据模型

**Files:**
- Create: `Assets/Scripts/Data/SkillData.cs`
- Create: `Assets/Scripts/Data/EnemyData.cs`
- Create: `Assets/Scripts/Data/WaveData.cs`
- Create: `Assets/Scripts/Data/LevelData.cs`
- Create: `Assets/Scripts/Data/PlayerConfig.cs`
- Create: `Assets/Scripts/Data/DifficultyData.cs`

**Step 1:** 创建 SkillData.cs

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FitRogue.Data
{
    [Serializable]
    public class SkillDefinition
    {
        public string id;
        public string name;
        public string nameEn;
        public string exerciseType;
        public SkillTier tier;
        public float baseDamage;
        public float cooldown;
        public float aoeRadius;
        public string description;
        public string spriteName;
        public List<InjuryZone> excludedInjuries = new List<InjuryZone>();
    }

    [Serializable]
    public class SkillsConfig
    {
        public List<SkillDefinition> warmupPool = new List<SkillDefinition>();
        public List<SkillDefinition> standardPool = new List<SkillDefinition>();
        public List<SkillDefinition> ultimatePool = new List<SkillDefinition>();
    }
}
```

**Step 2:** 创建 EnemyData.cs

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FitRogue.Data
{
    [Serializable]
    public class EnemyDefinition
    {
        public string id;
        public string name;
        public float baseHp;
        public float moveSpeed;
        public float attackDamage;
        public float attackInterval;
        public string spriteName;
        public bool isBoss;
        public List<string> spawnLevels = new List<string>();
    }

    [Serializable]
    public class EnemiesConfig
    {
        public List<EnemyDefinition> enemies = new List<EnemyDefinition>();
    }
}
```

**Step 3:** 创建 WaveData.cs

```csharp
using System;
using System.Collections.Generic;

namespace FitRogue.Data
{
    [Serializable]
    public class WaveConfig
    {
        public int waveIndex;
        public int monsterCount;
        public float spawnInterval;
        public float hpMultiplier;
    }

    [Serializable]
    public class WavesConfig
    {
        public List<WaveConfig> waves = new List<WaveConfig>();
        public float restDuration = 30f;
        public float restDurationSingle = 40f;
    }
}
```

**Step 4:** 创建 LevelData.cs

```csharp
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
```

**Step 5:** 创建 PlayerConfig.cs

```csharp
using System;

namespace FitRogue.Data
{
    [Serializable]
    public class PlayerConfigData
    {
        public float baseHp = 100f;
        public int skillSlots = 4;
        public int skillSlotsSingle = 5;
        public float moveSpeed = 5f;
        public float hpMultiplierSingle = 1.5f;
        public float moveSpeedSensitivity = 0.1f;
        public float moveDeadZone = 0.02f;
    }

    [Serializable]
    public class MultipliersConfig
    {
        public ModeMultipliers singlePlayer = new ModeMultipliers();
        public ModeMultipliers multiPlayer = new ModeMultipliers();
    }

    [Serializable]
    public class ModeMultipliers
    {
        public float monsterCountMultiplier = 1f;
        public float monsterHpMultiplier = 1f;
        public float monsterDamageMultiplier = 1f;
        public float playerHpMultiplier = 1f;
        public int skillSlots = 4;
        public float bossHpMultiplier = 1f;
        public float restDuration = 30f;
        public float cooldownMultiplier = 1f;
    }
}
```

**Step 6:** 创建 DifficultyData.cs

```csharp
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
```

**Step 7:** Commit
```
git add Assets/Scripts/Data/
git commit -m "feat: add all data models for config system"
```

---

### Task 1.4: 创建 JSON 配置文件

**Files:**
- Create: `Assets/Resources/Config/skills.json`
- Create: `Assets/Resources/Config/enemies.json`
- Create: `Assets/Resources/Config/waves.json`
- Create: `Assets/Resources/Config/levels.json`
- Create: `Assets/Resources/Config/player.json`
- Create: `Assets/Resources/Config/difficulty.json`

**Step 1:** 创建 skills.json

```json
{
  "warmupPool": [
    {
      "id": "jumping_jack",
      "name": "开合跳",
      "nameEn": "Jumping Jack",
      "exerciseType": "jumping_jack",
      "tier": 0,
      "baseDamage": 10,
      "cooldown": 3,
      "aoeRadius": 3,
      "description": "简单有效的全身热身动作",
      "spriteName": "skill_jumping_jack",
      "excludedInjuries": [3]
    },
    {
      "id": "high_knees",
      "name": "高抬腿",
      "nameEn": "High Knees",
      "exerciseType": "high_knees",
      "tier": 0,
      "baseDamage": 12,
      "cooldown": 3,
      "aoeRadius": 3,
      "description": "提升心率，快速移动",
      "spriteName": "skill_high_knees",
      "excludedInjuries": [1]
    },
    {
      "id": "march_in_place",
      "name": "原地踏步",
      "nameEn": "March in Place",
      "exerciseType": "march",
      "tier": 0,
      "baseDamage": 8,
      "cooldown": 2,
      "aoeRadius": 2,
      "description": "轻松原地踏步，适合恢复",
      "spriteName": "skill_march",
      "excludedInjuries": []
    },
    {
      "id": "arm_circles",
      "name": "手臂画圈",
      "nameEn": "Arm Circles",
      "exerciseType": "arm_circles",
      "tier": 0,
      "baseDamage": 8,
      "cooldown": 2,
      "aoeRadius": 2,
      "description": "活动肩关节，热身上半身",
      "spriteName": "skill_arm_circles",
      "excludedInjuries": [3, 4]
    },
    {
      "id": "side_steps",
      "name": "侧步走",
      "nameEn": "Side Steps",
      "exerciseType": "side_steps",
      "tier": 0,
      "baseDamage": 9,
      "cooldown": 2,
      "aoeRadius": 2.5,
      "description": "左右移动，简单有效",
      "spriteName": "skill_side_steps",
      "excludedInjuries": [1]
    }
  ],
  "standardPool": [
    {
      "id": "squat",
      "name": "深蹲",
      "nameEn": "Squat",
      "exerciseType": "squat",
      "tier": 1,
      "baseDamage": 20,
      "cooldown": 8,
      "aoeRadius": 4,
      "description": "经典下肢训练，强力攻击",
      "spriteName": "skill_squat",
      "excludedInjuries": [1, 2]
    },
    {
      "id": "lunge",
      "name": "弓步蹲",
      "nameEn": "Lunge",
      "exerciseType": "lunge",
      "tier": 1,
      "baseDamage": 22,
      "cooldown": 8,
      "aoeRadius": 4,
      "description": "单腿前蹲，强化输出",
      "spriteName": "skill_lunge",
      "excludedInjuries": [1, 2]
    },
    {
      "id": "pushup",
      "name": "俯卧撑",
      "nameEn": "Push-up",
      "exerciseType": "pushup",
      "tier": 1,
      "baseDamage": 18,
      "cooldown": 7,
      "aoeRadius": 3.5,
      "description": "上肢力量训练",
      "spriteName": "skill_pushup",
      "excludedInjuries": [3, 4]
    },
    {
      "id": "situp",
      "name": "仰卧起坐",
      "nameEn": "Sit-up",
      "exerciseType": "situp",
      "tier": 1,
      "baseDamage": 18,
      "cooldown": 7,
      "aoeRadius": 3.5,
      "description": "核心力量训练",
      "spriteName": "skill_situp",
      "excludedInjuries": [2]
    },
    {
      "id": "plank_tap",
      "name": "平板支撑拍肩",
      "nameEn": "Plank Tap",
      "exerciseType": "plank_tap",
      "tier": 1,
      "baseDamage": 16,
      "cooldown": 6,
      "aoeRadius": 3,
      "description": "核心稳定训练，持续输出",
      "spriteName": "skill_plank_tap",
      "excludedInjuries": [2, 3, 4]
    }
  ],
  "ultimatePool": [
    {
      "id": "burpee",
      "name": "波比跳",
      "nameEn": "Burpee",
      "exerciseType": "burpee",
      "tier": 2,
      "baseDamage": 40,
      "cooldown": 20,
      "aoeRadius": 6,
      "description": "终极全身训练，毁灭性伤害！",
      "spriteName": "skill_burpee",
      "excludedInjuries": [1, 2, 3, 4]
    },
    {
      "id": "jump_squat",
      "name": "跳蹲",
      "nameEn": "Jump Squat",
      "exerciseType": "jump_squat",
      "tier": 2,
      "baseDamage": 35,
      "cooldown": 18,
      "aoeRadius": 5.5,
      "description": "爆发力训练，大范围打击",
      "spriteName": "skill_jump_squat",
      "excludedInjuries": [1, 2]
    },
    {
      "id": "mountain_climber",
      "name": "登山跑",
      "nameEn": "Mountain Climber",
      "exerciseType": "mountain_climber",
      "tier": 2,
      "baseDamage": 38,
      "cooldown": 19,
      "aoeRadius": 5,
      "description": "高强度核心+有氧，持续伤害",
      "spriteName": "skill_mountain_climber",
      "excludedInjuries": [2, 4]
    }
  ]
}
```

**Step 2:** 创建 enemies.json

```json
{
  "enemies": [
    {
      "id": "slime",
      "name": "史莱姆",
      "baseHp": 30,
      "moveSpeed": 1.5,
      "attackDamage": 5,
      "attackInterval": 2,
      "spriteName": "enemy_slime",
      "isBoss": false,
      "spawnLevels": ["grassland"]
    },
    {
      "id": "mushroom",
      "name": "毒蘑菇",
      "baseHp": 25,
      "moveSpeed": 1,
      "attackDamage": 8,
      "attackInterval": 3,
      "spriteName": "enemy_mushroom",
      "isBoss": false,
      "spawnLevels": ["grassland"]
    },
    {
      "id": "grass_sprite",
      "name": "草精灵",
      "baseHp": 20,
      "moveSpeed": 2.5,
      "attackDamage": 4,
      "attackInterval": 1.5,
      "spriteName": "enemy_grass_sprite",
      "isBoss": false,
      "spawnLevels": ["grassland"]
    },
    {
      "id": "tree_king",
      "name": "大树精",
      "baseHp": 300,
      "moveSpeed": 0.8,
      "attackDamage": 15,
      "attackInterval": 3,
      "spriteName": "boss_tree_king",
      "isBoss": true,
      "spawnLevels": ["grassland"]
    },
    {
      "id": "sandworm",
      "name": "沙虫",
      "baseHp": 40,
      "moveSpeed": 2,
      "attackDamage": 7,
      "attackInterval": 2,
      "spriteName": "enemy_sandworm",
      "isBoss": false,
      "spawnLevels": ["desert"]
    },
    {
      "id": "scorpion",
      "name": "蝎子",
      "baseHp": 35,
      "moveSpeed": 1.8,
      "attackDamage": 10,
      "attackInterval": 2.5,
      "spriteName": "enemy_scorpion",
      "isBoss": false,
      "spawnLevels": ["desert"]
    },
    {
      "id": "mummy",
      "name": "木乃伊",
      "baseHp": 50,
      "moveSpeed": 1,
      "attackDamage": 12,
      "attackInterval": 3,
      "spriteName": "enemy_mummy",
      "isBoss": false,
      "spawnLevels": ["desert"]
    },
    {
      "id": "desert_worm",
      "name": "沙漠巨虫",
      "baseHp": 450,
      "moveSpeed": 1,
      "attackDamage": 20,
      "attackInterval": 2.5,
      "spriteName": "boss_desert_worm",
      "isBoss": true,
      "spawnLevels": ["desert"]
    },
    {
      "id": "bird",
      "name": "雷鸟",
      "baseHp": 30,
      "moveSpeed": 3,
      "attackDamage": 8,
      "attackInterval": 1.5,
      "spriteName": "enemy_bird",
      "isBoss": false,
      "spawnLevels": ["sky"]
    },
    {
      "id": "cloud_monster",
      "name": "云怪",
      "baseHp": 45,
      "moveSpeed": 1.5,
      "attackDamage": 10,
      "attackInterval": 2,
      "spriteName": "enemy_cloud_monster",
      "isBoss": false,
      "spawnLevels": ["sky"]
    },
    {
      "id": "thunder_spirit",
      "name": "雷精灵",
      "baseHp": 35,
      "moveSpeed": 2.5,
      "attackDamage": 12,
      "attackInterval": 2,
      "spriteName": "enemy_thunder_spirit",
      "isBoss": false,
      "spawnLevels": ["sky"]
    },
    {
      "id": "storm_dragon",
      "name": "风暴巨龙",
      "baseHp": 600,
      "moveSpeed": 1.2,
      "attackDamage": 25,
      "attackInterval": 2,
      "spriteName": "boss_storm_dragon",
      "isBoss": true,
      "spawnLevels": ["sky"]
    }
  ]
}
```

**Step 3:** 创建 waves.json

```json
{
  "waves": [
    { "waveIndex": 0, "monsterCount": 8, "spawnInterval": 2.0, "hpMultiplier": 0.8 },
    { "waveIndex": 1, "monsterCount": 12, "spawnInterval": 1.8, "hpMultiplier": 0.9 },
    { "waveIndex": 2, "monsterCount": 15, "spawnInterval": 1.5, "hpMultiplier": 1.0 },
    { "waveIndex": 3, "monsterCount": 18, "spawnInterval": 1.3, "hpMultiplier": 1.1 },
    { "waveIndex": 4, "monsterCount": 22, "spawnInterval": 1.2, "hpMultiplier": 1.2 },
    { "waveIndex": 5, "monsterCount": 1, "spawnInterval": 0, "hpMultiplier": 1.0 }
  ],
  "restDuration": 30,
  "restDurationSingle": 40
}
```

**Step 4:** 创建 levels.json

```json
{
  "levels": [
    {
      "id": "grassland",
      "name": "翡翠草原",
      "theme": "grassland",
      "groundColor": "#4CAF50",
      "groundColorAlt": "#388E3C",
      "decorationColors": ["#FFEB3B", "#FFF9C4", "#795548"],
      "enemyTypes": ["slime", "mushroom", "grass_sprite"],
      "bossType": "tree_king",
      "difficultyMultiplier": 1.0,
      "mapWidth": 40,
      "mapHeight": 30
    },
    {
      "id": "desert",
      "name": "灼热沙漠",
      "theme": "desert",
      "groundColor": "#FFC107",
      "groundColorAlt": "#FF8F00",
      "decorationColors": ["#4CAF50", "#795548", "#FF6F00"],
      "enemyTypes": ["sandworm", "scorpion", "mummy"],
      "bossType": "desert_worm",
      "difficultyMultiplier": 1.3,
      "mapWidth": 45,
      "mapHeight": 35
    },
    {
      "id": "sky",
      "name": "云端天际",
      "theme": "sky",
      "groundColor": "#E3F2FD",
      "groundColorAlt": "#BBDEFB",
      "decorationColors": ["#FFFFFF", "#FFD54F", "#F48FB1"],
      "enemyTypes": ["bird", "cloud_monster", "thunder_spirit"],
      "bossType": "storm_dragon",
      "difficultyMultiplier": 1.6,
      "mapWidth": 50,
      "mapHeight": 40
    }
  ]
}
```

**Step 5:** 创建 player.json

```json
{
  "singlePlayer": {
    "monsterCountMultiplier": 0.6,
    "monsterHpMultiplier": 0.7,
    "monsterDamageMultiplier": 0.6,
    "playerHpMultiplier": 1.5,
    "skillSlots": 5,
    "bossHpMultiplier": 0.55,
    "restDuration": 40,
    "cooldownMultiplier": 0.8
  },
  "multiPlayer": {
    "monsterCountMultiplier": 1.0,
    "monsterHpMultiplier": 1.0,
    "monsterDamageMultiplier": 1.0,
    "playerHpMultiplier": 1.0,
    "skillSlots": 4,
    "bossHpMultiplier": 1.0,
    "restDuration": 30,
    "cooldownMultiplier": 1.0
  }
}
```

**Step 6:** 创建 difficulty.json

```json
{
  "fitnessLevels": [
    {
      "fitnessLevel": "Sedentary",
      "monsterHpMultiplier": 0.7,
      "monsterSpeedMultiplier": 0.7,
      "monsterCountMultiplier": 0.7,
      "spawnIntervalMultiplier": 1.5
    },
    {
      "fitnessLevel": "Occasional",
      "monsterHpMultiplier": 0.85,
      "monsterSpeedMultiplier": 0.85,
      "monsterCountMultiplier": 0.85,
      "spawnIntervalMultiplier": 1.2
    },
    {
      "fitnessLevel": "Active",
      "monsterHpMultiplier": 1.0,
      "monsterSpeedMultiplier": 1.0,
      "monsterCountMultiplier": 1.0,
      "spawnIntervalMultiplier": 1.0
    }
  ],
  "adaptiveDifficultyThreshold": 0.5,
  "adaptiveDifficultyReduction": 0.2
}
```

**Step 7:** Commit
```
git add Assets/Resources/Config/
git commit -m "feat: add all JSON config files"
```

---

### Task 1.5: 创建 ConfigManager

**Files:**
- Create: `Assets/Scripts/Core/ConfigManager.cs`

**Step 1:** 创建 ConfigManager.cs

```csharp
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
```

**Step 2:** Commit
```
git add Assets/Scripts/Core/ConfigManager.cs
git commit -m "feat: add ConfigManager for JSON config loading"
```

---

### Task 1.6: 创建 GameManager

**Files:**
- Create: `Assets/Scripts/Core/GameManager.cs`

**Step 1:** 创建 GameManager.cs

```csharp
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
```

**Step 2:** Commit
```
git add Assets/Scripts/Core/GameManager.cs
git commit -m "feat: add GameManager with state machine and game flow"
```

---

### Task 1.7: 创建 SceneBootstrap 编辑器脚本

**Files:**
- Create: `Assets/Scripts/Editor/SceneBootstrap.cs`

**Step 1:** 创建 SceneBootstrap.cs

```csharp
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace FitRogue.Editor
{
    public static class SceneBootstrap
    {
        [MenuItem("FitRogue/Bootstrap Scene")]
        public static void Bootstrap()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Main Camera
            var cameraObj = new GameObject("Main Camera");
            var camera = cameraObj.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 10f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            cameraObj.tag = "MainCamera";
            cameraObj.transform.position = new Vector3(0, 0, -10);

            // Canvas
            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Event System
            var eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // ConfigManager
            var configObj = new GameObject("[ConfigManager]");
            configObj.AddComponent<FitRogue.Core.ConfigManager>();

            // GameManager
            var gameObj = new GameObject("[GameManager]");
            gameObj.AddComponent<FitRogue.Core.GameManager>();

            // Player Container
            new GameObject("Players");

            // Enemy Container
            new GameObject("Enemies");

            // Effect Container
            new GameObject("Effects");

            // UI Containers
            new GameObject("HUD");
            new GameObject("CameraWindows");

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            Debug.Log("[SceneBootstrap] Scene created successfully at Assets/Scenes/Main.unity");
        }
    }
}
#endif
```

注意：需要 `using UnityEngine.UI;` 的引用。为避免编译问题，在文件顶部添加：

```csharp
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
```

**Step 2:** 创建 Scenes 目录占位

```
Assets/Scenes/.gitkeep
```

**Step 3:** Commit
```
git add Assets/Scripts/Editor/ Assets/Scenes/
git commit -m "feat: add SceneBootstrap editor script for auto scene generation"
```

---

### Task 1.8: 创建 Unity 项目配置文件

**Files:**
- Create: `Assets/Scripts/AssemblyInfo.cs` (可选，确保编译)

**Step 1:** 创建 ProjectSettings 相关说明文件

在项目根目录创建 README 说明如何初始化项目：

```markdown
# FitRogueLike 项目初始化

## 前置条件
1. 安装 Unity Hub
2. 安装 Unity 2022.3 LTS
3. 安装时勾选 Android Build Support

## 初始化步骤
1. Unity Hub → Open → 选择本项目根目录
2. Unity 会自动导入项目
3. 菜单栏点击 FitRogue → Bootstrap Scene
4. 场景自动生成完毕，可以开始开发

## 开发说明
- 所有数值配置在 Assets/Resources/Config/ 下的 JSON 文件中
- 修改配置不需要改代码，改 JSON 即可
- 前期用键盘输入测试（WASD / 方向键），后期接入骨骼捕捉
```

**Step 2:** Commit
```
git add README.md
git commit -m "docs: add project initialization guide"
```

---

## Phase 2: 角色移动与动态摄像机

### Task 2.1: PlayerEntity 玩家数据组件

**Files:**
- Create: `Assets/Scripts/Player/PlayerEntity.cs`

```csharp
using UnityEngine;
using System.Collections.Generic;
using FitRogue.Data;

namespace FitRogue.Player
{
    public class PlayerEntity : MonoBehaviour
    {
        public int playerIndex = 1;
        public float currentHp;
        public float maxHp;
        public int score;
        public bool isAlive = true;
        public List<SkillInstance> skills = new List<SkillInstance>();

        public System.Action<PlayerEntity> OnDeath;
        public System.Action<PlayerEntity, float> OnDamageTaken;

        public void Initialize(int index, GameMode mode)
        {
            playerIndex = index;
            var multipliers = GameManager.Instance.GetCurrentMultipliers();
            var config = ConfigManager.Instance.PlayerConfig;
            maxHp = config.baseHp * multipliers.playerHpMultiplier;
            currentHp = maxHp;
            score = 0;
            isAlive = true;
        }

        public void TakeDamage(float amount)
        {
            if (!isAlive) return;
            currentHp -= amount;
            OnDamageTaken?.Invoke(this, amount);
            if (currentHp <= 0)
            {
                currentHp = 0;
                isAlive = false;
                OnDeath?.Invoke(this);
            }
        }

        public void AddScore(int points)
        {
            score += points;
        }
    }

    [System.Serializable]
    public class SkillInstance
    {
        public string skillId;
        public int level = 1;
        public float currentCooldown;

        public SkillDefinition Definition
        {
            get { return ConfigManager.Instance?.GetSkill(skillId); }
        }

        public float ActualDamage
        {
            get { return Definition.baseDamage * (1f + 0.3f * (level - 1)); }
        }

        public float ActualCooldown
        {
            get
            {
                var mult = GameManager.Instance.GetCurrentMultipliers().cooldownMultiplier;
                return Definition.cooldown * (1f - 0.2f * (level - 1)) * mult;
            }
        }

        public float ActualRange
        {
            get { return Definition.aoeRadius * (1f + 0.2f * (level - 1)); }
        }
    }
}
```

---

### Task 2.2: PlayerController 角色控制

**Files:**
- Create: `Assets/Scripts/Player/PlayerController.cs`

```csharp
using UnityEngine;

namespace FitRogue.Player
{
    [RequireComponent(typeof(PlayerEntity))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerEntity entity;
        private SpriteRenderer spriteRenderer;
        private float moveSpeed;

        // 键盘占位：P1 用 WASD，P2 用方向键
        private string hAxis;
        private string vAxis;

        public System.Action<PlayerController> OnSkillActivated;

        private void Awake()
        {
            entity = GetComponent<PlayerEntity>();
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        public void Initialize(int playerIndex)
        {
            entity.Initialize(playerIndex, GameManager.Instance.gameMode);
            moveSpeed = ConfigManager.Instance.PlayerConfig.moveSpeed;

            // 占位：用方块代表角色
            CreatePlaceholderSprite(playerIndex);

            // 设置输入轴
            hAxis = playerIndex == 1 ? "Horizontal" : "Horizontal2";
            vAxis = playerIndex == 1 ? "Vertical" : "Vertical2";
        }

        private void CreatePlaceholderSprite(int index)
        {
            var texture = new Texture2D(32, 32);
            var color = index == 1 ? Color.cyan : Color.magenta;
            var pixels = new Color32[32 * 32];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
            spriteRenderer.sprite = sprite;
        }

        private void Update()
        {
            if (!entity.isAlive) return;
            HandleMovement();
            HandleSkillInput();
        }

        private void HandleMovement()
        {
            float h = Input.GetAxisRaw(hAxis);
            float v = Input.GetAxisRaw(vAxis);
            var movement = new Vector3(h, v, 0).normalized * moveSpeed * Time.deltaTime;
            transform.position += movement;
        }

        private void HandleSkillInput()
        {
            // P1: 数字键 1-5, P2: 小键盘 1-5
            // 后期替换为骨骼捕捉触发
            for (int i = 0; i < entity.skills.Count; i++)
            {
                bool pressed = false;
                if (entity.playerIndex == 1)
                    pressed = Input.GetKeyDown(KeyCode.Alpha1 + i);
                else
                    pressed = Input.GetKeyDown(KeyCode.Keypad1 + i);

                if (pressed)
                {
                    TryActivateSkill(i);
                }
            }
        }

        private void TryActivateSkill(int skillIndex)
        {
            if (skillIndex >= entity.skills.Count) return;
            var skill = entity.skills[skillIndex];
            if (skill.currentCooldown > 0) return;

            skill.currentCooldown = skill.ActualCooldown;
            OnSkillActivated?.Invoke(this);
        }

        private void FixedUpdate()
        {
            // 更新冷却
            foreach (var skill in entity.skills)
            {
                if (skill.currentCooldown > 0)
                    skill.currentCooldown -= Time.fixedDeltaTime;
            }
        }
    }
}
```

---

### Task 2.3: DynamicCamera 动态摄像机

**Files:**
- Create: `Assets/Scripts/Camera/DynamicCamera.cs`

```csharp
using UnityEngine;
using System.Collections.Generic;

namespace FitRogue.Camera
{
    public class DynamicCamera : MonoBehaviour
    {
        [Header("Settings")]
        public float minOrthoSize = 6f;
        public float maxOrthoSize = 15f;
        public float zoomPadding = 3f;
        public float followSmoothTime = 0.3f;
        public float zoomSmoothTime = 0.5f;

        private UnityEngine.Camera cam;
        private List<Transform> targets = new List<Transform>();
        private Vector3 velocity;

        private void Awake()
        {
            cam = GetComponent<UnityEngine.Camera>();
        }

        public void AddTarget(Transform target)
        {
            targets.Add(target);
        }

        public void ClearTargets()
        {
            targets.Clear();
        }

        private void LateUpdate()
        {
            if (targets.Count == 0) return;

            var center = GetCenterPoint();
            transform.position = Vector3.SmoothDamp(
                transform.position,
                new Vector3(center.x, center.y, transform.position.z),
                ref velocity,
                followSmoothTime
            );

            if (targets.Count > 1)
            {
                float distance = GetMaxDistance();
                float requiredSize = distance * 0.5f + zoomPadding;
                requiredSize = Mathf.Clamp(requiredSize, minOrthoSize, maxOrthoSize);
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, requiredSize, Time.deltaTime / zoomSmoothTime);
            }
            else
            {
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, minOrthoSize, Time.deltaTime / zoomSmoothTime);
            }
        }

        private Vector3 GetCenterPoint()
        {
            if (targets.Count == 1) return targets[0].position;
            var bounds = new Bounds(targets[0].position, Vector3.zero);
            foreach (var t in targets)
                bounds.Encapsulate(t.position);
            return bounds.center;
        }

        private float GetMaxDistance()
        {
            if (targets.Count < 2) return 0f;
            float maxDist = 0f;
            for (int i = 0; i < targets.Count; i++)
            {
                for (int j = i + 1; j < targets.Count; j++)
                {
                    float dist = Vector3.Distance(targets[i].position, targets[j].position);
                    if (dist > maxDist) maxDist = dist;
                }
            }
            return maxDist;
        }
    }
}
```

---

### Task 2.4: PlayerSpawner 玩家生成

**Files:**
- Create: `Assets/Scripts/Player/PlayerSpawner.cs`

```csharp
using UnityEngine;

namespace FitRogue.Player
{
    public class PlayerSpawner : MonoBehaviour
    {
        public GameObject playerPrefab;
        private DynamicCamera dynamicCamera;

        public void SpawnPlayers(GameMode mode)
        {
            dynamicCamera = FindObjectOfType<DynamicCamera>();
            dynamicCamera.ClearTargets();

            int count = mode == GameMode.SinglePlayer ? 1 : 2;
            float spacing = 2f;

            for (int i = 0; i < count; i++)
            {
                var playerObj = new GameObject($"Player_{i + 1}");
                playerObj.transform.SetParent(FindGameObject("Players")?.transform);
                playerObj.transform.position = new Vector3(
                    (i - (count - 1) * 0.5f) * spacing,
                    0, 0
                );

                var entity = playerObj.AddComponent<PlayerEntity>();
                var controller = playerObj.AddComponent<PlayerController>();
                controller.Initialize(i + 1);

                // 初始技能：每人给2个热身技能
                var warmupPool = ConfigManager.Instance.Skills.warmupPool;
                int startSkills = Mathf.Min(2, warmupPool.Count);
                for (int s = 0; s < startSkills; s++)
                {
                    entity.skills.Add(new SkillInstance
                    {
                        skillId = warmupPool[s].id,
                        level = 1
                    });
                }

                dynamicCamera.AddTarget(playerObj.transform);
            }
        }

        private GameObject FindGameObject(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) go = new GameObject(name);
            return go;
        }
    }
}
```

---

## Phase 3: 战斗系统

### Task 3.1: EnemyController 怪物控制

**Files:**
- Create: `Assets/Scripts/Combat/EnemyController.cs`

```csharp
using UnityEngine;
using FitRogue.Data;

namespace FitRogue.Combat
{
    public class EnemyController : MonoBehaviour
    {
        public string enemyId;
        public float currentHp;
        public float maxHp;
        public float moveSpeed;
        public float attackDamage;
        public float attackInterval;
        public bool isBoss;

        private Transform target;
        private float attackTimer;
        private SpriteRenderer spriteRenderer;
        private bool isDead = false;

        public System.Action<EnemyController> OnDeath;

        private void Awake()
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        public void Initialize(string id, EnemyDefinition def, float hpMultiplier, float speedMultiplier)
        {
            enemyId = id;
            maxHp = def.baseHp * hpMultiplier;
            currentHp = maxHp;
            moveSpeed = def.moveSpeed * speedMultiplier;
            attackDamage = def.attackDamage;
            attackInterval = def.attackInterval;
            isBoss = def.isBoss;
            CreatePlaceholderSprite(def);
        }

        private void CreatePlaceholderSprite(EnemyDefinition def)
        {
            int size = isBoss ? 48 : 24;
            Color color;
            ColorUtility.TryParseHtmlString("#FF4444", out color);
            if (def.spawnLevels.Contains("desert"))
                ColorUtility.TryParseHtmlString("#FF8800", out color);
            else if (def.spawnLevels.Contains("sky"))
                ColorUtility.TryParseHtmlString("#8844FF", out color);

            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            spriteRenderer.sprite = sprite;
        }

        private void Update()
        {
            if (isDead) return;
            FindNearestPlayer();
            if (target == null) return;

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > 1f)
            {
                MoveTowardTarget();
            }
            else
            {
                AttackTarget();
            }
        }

        private void FindNearestPlayer()
        {
            var players = FindObjectsOfType<PlayerEntity>();
            float minDist = float.MaxValue;
            foreach (var p in players)
            {
                if (!p.isAlive) continue;
                float dist = Vector3.Distance(transform.position, p.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    target = p.transform;
                }
            }
        }

        private void MoveTowardTarget()
        {
            var direction = (target.position - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        private void AttackTarget()
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                var entity = target.GetComponent<PlayerEntity>();
                if (entity != null && entity.isAlive)
                {
                    entity.TakeDamage(attackDamage);
                }
                attackTimer = attackInterval;
            }
        }

        public void TakeDamage(float amount)
        {
            if (isDead) return;
            currentHp -= amount;
            if (currentHp <= 0)
            {
                isDead = true;
                OnDeath?.Invoke(this);
                Destroy(gameObject);
            }
        }
    }
}
```

---

### Task 3.2: EnemySpawner 怪物生成器

**Files:**
- Create: `Assets/Scripts/Combat/EnemySpawner.cs`

```csharp
using UnityEngine;
using System.Collections.Generic;
using FitRogue.Data;

namespace FitRogue.Combat
{
    public class EnemySpawner : MonoBehaviour
    {
        public System.Action<int> OnWaveComplete;
        public System.Action OnAllWavesComplete;

        private List<EnemyController> aliveEnemies = new List<EnemyController>();
        private int spawnedCount;
        private int targetCount;
        private float spawnTimer;
        private float spawnInterval;
        private float hpMultiplier = 1f;
        private float speedMultiplier = 1f;
        private LevelDefinition currentLevel;
        private bool isBossWave = false;

        private UnityEngine.Camera mainCamera;

        public void StartWave(int waveIndex, LevelDefinition level)
        {
            currentLevel = level;
            mainCamera = UnityEngine.Camera.main;
            var waveConfig = ConfigManager.Instance.Waves.waves[waveIndex];
            var modeMultipliers = GameManager.Instance.GetCurrentMultipliers();

            isBossWave = waveConfig.monsterCount == 1 && waveIndex == ConfigManager.Instance.Waves.waves.Count - 1;

            targetCount = Mathf.RoundToInt(waveConfig.monsterCount * modeMultipliers.monsterCountMultiplier);
            spawnInterval = waveConfig.spawnInterval;
            hpMultiplier = waveConfig.hpMultiplier * modeMultipliers.monsterHpMultiplier * level.difficultyMultiplier;
            speedMultiplier = 1f;
            spawnedCount = 0;
            spawnTimer = 0f;
            aliveEnemies.Clear();

            if (isBossWave)
            {
                SpawnBoss();
            }
        }

        private void Update()
        {
            if (isBossWave || spawnedCount >= targetCount) return;

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0)
            {
                SpawnEnemy();
                spawnTimer = spawnInterval;
            }
        }

        private void SpawnEnemy()
        {
            if (currentLevel == null || currentLevel.enemyTypes.Count == 0) return;

            string enemyType = currentLevel.enemyTypes[Random.Range(0, currentLevel.enemyTypes.Count)];
            var enemyDef = ConfigManager.Instance.GetEnemy(enemyType);
            if (enemyDef == null) return;

            var enemyObj = new GameObject($"Enemy_{enemyType}_{spawnedCount}");
            enemyObj.transform.SetParent(FindContainers("Enemies")?.transform);
            enemyObj.transform.position = GetSpawnPosition();

            var controller = enemyObj.AddComponent<EnemyController>();
            controller.Initialize(enemyType, enemyDef, hpMultiplier, speedMultiplier);
            controller.OnDeath += OnEnemyDeath;

            aliveEnemies.Add(controller);
            spawnedCount++;
        }

        private void SpawnBoss()
        {
            string bossType = currentLevel.bossType;
            var bossDef = ConfigManager.Instance.GetEnemy(bossType);
            if (bossDef == null) return;

            var modeMultipliers = GameManager.Instance.GetCurrentMultipliers();
            float bossHpMult = hpMultiplier * modeMultipliers.bossHpMultiplier;

            var bossObj = new GameObject($"Boss_{bossType}");
            bossObj.transform.SetParent(FindContainers("Enemies")?.transform);
            bossObj.transform.position = new Vector3(0, 8, 0);

            var controller = bossObj.AddComponent<EnemyController>();
            controller.Initialize(bossType, bossDef, bossHpMult, speedMultiplier);
            controller.OnDeath += OnEnemyDeath;

            aliveEnemies.Add(controller);
            spawnedCount = 1;
        }

        private Vector3 GetSpawnPosition()
        {
            float camHeight = mainCamera.orthographicSize;
            float camWidth = camHeight * mainCamera.aspect;
            Vector3 camPos = mainCamera.transform.position;

            int side = Random.Range(0, 4);
            return side switch
            {
                0 => new Vector3(camPos.x + Random.Range(-camWidth, camWidth), camPos.y + camHeight + 2, 0),
                1 => new Vector3(camPos.x + Random.Range(-camWidth, camWidth), camPos.y - camHeight - 2, 0),
                2 => new Vector3(camPos.x - camWidth - 2, camPos.y + Random.Range(-camHeight, camHeight), 0),
                _ => new Vector3(camPos.x + camWidth + 2, camPos.y + Random.Range(-camHeight, camHeight), 0)
            };
        }

        private void OnEnemyDeath(EnemyController enemy)
        {
            aliveEnemies.Remove(enemy);
            if (aliveEnemies.Count == 0 && spawnedCount >= targetCount)
            {
                int waveIndex = GameManager.Instance.currentWaveIndex;
                OnWaveComplete?.Invoke(waveIndex);
            }
        }

        private GameObject FindContainers(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) go = new GameObject(name);
            return go;
        }
    }
}
```

---

### Task 3.3: SkillExecutor 技能执行器（AOE伤害）

**Files:**
- Create: `Assets/Scripts/Skills/SkillExecutor.cs`

```csharp
using UnityEngine;
using FitRogue.Player;

namespace FitRogue.Skills
{
    public class SkillExecutor : MonoBehaviour
    {
        public static SkillExecutor Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void ExecuteSkill(PlayerController player)
        {
            var entity = player.GetComponent<PlayerEntity>();
            if (entity.skills.Count == 0) return;

            // 找到第一个不在冷却中的技能
            SkillInstance activeSkill = null;
            foreach (var skill in entity.skills)
            {
                if (skill.currentCooldown <= 0)
                {
                    activeSkill = skill;
                    break;
                }
            }
            if (activeSkill == null) return;

            var definition = activeSkill.Definition;
            if (definition == null) return;

            float radius = activeSkill.ActualRange;
            float damage = activeSkill.ActualDamage;

            // AOE: 找到范围内所有敌人
            var hits = Physics2D.OverlapCircleAll(player.transform.position, radius);
            int hitCount = 0;
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<Combat.EnemyController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    hitCount++;
                }
            }

            // 显示 AOE 特效
            ShowAOEEffect(player.transform.position, radius, activeSkill);

            // 显示伤害数字
            if (hitCount > 0)
            {
                ShowDamageNumber(player.transform.position, damage, hitCount);
                entity.AddScore(hitCount * 10);
            }
        }

        private void ShowAOEEffect(Vector3 center, float radius, SkillInstance skill)
        {
            var effectObj = new GameObject("AOE_Effect");
            effectObj.transform.position = center;
            var renderer = effectObj.AddComponent<SpriteRenderer>();

            Color effectColor;
            switch (skill.Definition.tier)
            {
                case SkillTier.Warmup: effectColor = new Color(0.3f, 0.9f, 0.3f, 0.4f); break;
                case SkillTier.Standard: effectColor = new Color(0.3f, 0.5f, 0.9f, 0.4f); break;
                case SkillTier.Ultimate: effectColor = new Color(1f, 0.85f, 0f, 0.4f); break;
                default: effectColor = new Color(1f, 1f, 1f, 0.3f); break;
            }

            int pixelSize = Mathf.RoundToInt(radius * 16);
            var texture = new Texture2D(pixelSize, pixelSize);
            var pixels = new Color32[pixelSize * pixelSize];
            int centerPx = pixelSize / 2;
            int radiusPx = pixelSize / 2 - 1;
            for (int y = 0; y < pixelSize; y++)
            {
                for (int x = 0; x < pixelSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centerPx, centerPx));
                    if (dist <= radiusPx)
                        pixels[y * pixelSize + x] = effectColor;
                    else
                        pixels[y * pixelSize + x] = Color.clear;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, pixelSize, pixelSize), new Vector2(0.5f, 0.5f), 16);
            renderer.sprite = sprite;
            renderer.sortingOrder = 5;

            Destroy(effectObj, 0.5f);
        }

        private void ShowDamageNumber(Vector3 position, float damage, int hitCount)
        {
            var textObj = new GameObject("DamageText");
            textObj.transform.position = position + Vector3.up * 2;
            var textMesh = textObj.AddComponent<TextMesh>();
            textMesh.text = $"{Mathf.RoundToInt(damage)} x{hitCount}";
            textMesh.fontSize = 24;
            textMesh.color = Color.yellow;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;

            Destroy(textObj, 1f);
        }
    }
}
```

---

## Phase 4-8 概要（详细代码在实现时展开）

### Phase 4: 关卡系统与地图生成
- `LevelManager.cs` — 关卡加载、切换、进度管理
- `TilemapGenerator.cs` — 根据关卡主题生成像素瓦片地图
- `LevelTransitionEffect.cs` — 关卡间过渡动画（淡入淡出+关卡名）

### Phase 5: 肉鸽系统
- `SkillPool.cs` — 开局随机抽取技能池
- `CardSelectionManager.cs` — 波次间歇的选卡逻辑
- `CardUI.cs` — 技能卡 UI 显示
- `SkillUpgradeUI.cs` — 升级选择 UI
- `SkillInventory.cs` — 玩家技能背包管理

### Phase 6: 摄像头与骨骼捕捉
- `CameraFeedManager.cs` — 前置摄像头画面显示
- `PoseDetector.cs` — MediaPipe 骨骼追踪
- `MovementTracker.cs` — 位移检测 → 角色移动
- `ExerciseDetector.cs` — 动作识别（深蹲/开合跳等）
- `CalibrationManager.cs` — 开局校准

### Phase 7: 体能保护与新手引导
- `FitnessProfile.cs` — 用户体能档案
- `DifficultyAdjuster.cs` — 自适应难度
- `PerformanceMonitor.cs` — 实时表现监控
- `SafetyManager.cs` — 安全提示
- `OnboardingManager.cs` — 新手引导流程

### Phase 8: UI 美化与像素素材
- `MainMenuUI.cs` — 主菜单
- `HUDController.cs` — 战斗 HUD
- `ResultScreen.cs` — 结算画面
- `PauseMenu.cs` — 暂停菜单
- `PixelArtHelper.cs` — 像素渲染工具
