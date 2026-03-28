# FitRogueLike 实施计划

## 概述

FitRogueLike 是一款 Unity + C# 开发的 Android 双人健身肉鸽游戏。本计划将整个开发过程拆分为 8 个阶段，从最小可玩原型开始，逐步叠加复杂度。每个阶段结束时产生一个可测试、可验证的里程碑。核心原则：**先跑通游戏循环，再接摄像头，最后打磨品质**。

## 依赖关系总览

```
Phase 1: 项目骨架 + JSON 配置框架
    |
Phase 2: 核心游戏循环（键盘/触屏操控角色移动 + 怪物生成）
    |
Phase 3: 战斗系统（AOE 技能 + 伤害计算 + 怪物死亡）
    |
Phase 4: 肉鸽系统（随机技能选择 + 技能升级 + 成长系统）
    |
Phase 5: 关卡系统（3个主题关卡 + 波次管理 + Boss 战）
    |
Phase 6: 摄像头与骨骼追踪（MediaPipe 集成 + 身体控制角色）
    |
Phase 7: 双人模式 + 动态视野 + 语音控制 + 体能保护
    |
Phase 8: 新手引导 + 数据持久化 + 打磨 + Android 适配
```

---

## Phase 1: 项目骨架与 JSON 配置框架

**目标**: 建立 Unity 项目结构，实现 JSON 配置加载框架，所有后续开发都基于此框架。

**里程碑**: 项目可在 Unity Editor 中运行，能在 Console 中打印出所有 JSON 配置文件的加载结果。

### 1.1 创建 Unity 项目

- **操作**: 在 Unity Hub 中创建新的 2022 LTS 2D 项目，项目名 `FitRogueLike`
- **为什么**: 2D 模板自带 Tilemap、2D 物理引擎等必要组件
- **风险**: 低

### 1.2 建立目录结构

- **操作**: 在 `Assets/` 下创建完整目录树
- **文件列表**:
  ```
  Assets/Scripts/Core/
  Assets/Scripts/Combat/
  Assets/Scripts/Skills/
  Assets/Scripts/Player/
  Assets/Scripts/Camera/
  Assets/Scripts/Level/
  Assets/Scripts/UI/
  Assets/Scripts/Roguelike/
  Assets/Scripts/Onboarding/
  Assets/Scripts/Editor/
  Assets/Scripts/Data/            # 新增：JSON 数据模型
  Assets/Config/
  Assets/Resources/Skills/
  Assets/Resources/Enemies/
  Assets/Resources/Levels/
  Assets/Resources/UI/
  Assets/Prefabs/
  Assets/Scenes/
  ```
- **风险**: 低

### 1.3 创建 JSON 配置文件

- **文件**: `Assets/Config/skills.json`
  ```json
  {
    "skills": [
      {
        "id": "jumping_jack",
        "name": "开合跳",
        "nameEn": "Jumping Jack",
        "pool": "warmup",
        "damageMultiplier": 1.0,
        "cooldown": 5.0,
        "range": 3.0,
        "actionType": "jumping_jack",
        "description": "简单开合跳，低伤害短冷却"
      }
    ]
  }
  ```
- **文件**: `Assets/Config/enemies.json`
  ```json
  {
    "enemies": [
      {
        "id": "slime",
        "name": "史莱姆",
        "hp": 30,
        "speed": 1.0,
        "attack": 5,
        "levels": ["grassland"],
        "spriteColor": "#44CC44"
      }
    ]
  }
  ```
- **文件**: `Assets/Config/waves.json`
  ```json
  {
    "waves": [
      {
        "waveIndex": 1,
        "enemyCount": 8,
        "spawnInterval": 2.0,
        "difficultyMultiplier": 1.0,
        "duration": 120
      }
    ]
  }
  ```
- **文件**: `Assets/Config/levels.json`
- **文件**: `Assets/Config/player.json`
- **文件**: `Assets/Config/difficulty.json`
- **风险**: 低

### 1.4 创建 JSON 数据模型类 (C# Plain Objects)

- **文件**: `Assets/Scripts/Data/SkillData.cs`
  - `SkillData` 类：映射 `skills.json` 中每个技能对象的所有字段
  - `SkillConfig` 类：包含 `List<SkillData> skills` 的根对象
- **文件**: `Assets/Scripts/Data/EnemyData.cs`
  - `EnemyData` 类：映射 `enemies.json` 中每个怪物对象
  - `EnemyConfig` 类：根对象
- **文件**: `Assets/Scripts/Data/WaveData.cs`
  - `WaveData` 类：映射 `waves.json` 中每个波次配置
  - `WaveConfig` 类：根对象
- **文件**: `Assets/Scripts/Data/LevelData.cs`
  - `LevelData` 类：关卡配置（主题、地图大小、可用怪物ID列表、Boss ID）
  - `LevelConfig` 类：根对象
- **文件**: `Assets/Scripts/Data/PlayerData.cs`
  - `PlayerDefaultData` 类：默认玩家属性（血量、技能栏大小、移动速度等）
  - `PlayerConfig` 类：根对象
- **文件**: `Assets/Scripts/Data/DifficultyData.cs`
  - `DifficultyLevel` 类：每个体能等级的参数映射
  - `DifficultyConfig` 类：根对象
- **风险**: 低

### 1.5 创建配置加载器

- **文件**: `Assets/Scripts/Core/ConfigLoader.cs`
  - 职责：使用 `JsonUtility.FromJson` 加载所有 JSON 配置
  - 方法签名：`SkillConfig LoadSkills()`, `EnemyConfig LoadEnemies()`, `WaveConfig LoadWaves()`, `LevelConfig LoadLevels()`, `PlayerConfig LoadPlayer()`, `DifficultyConfig LoadDifficulty()`
  - 实现热重载支持：`ReloadConfig<T>(string path)`
  - 缓存已加载的配置，避免重复 IO
  - 配置加载失败时抛出清晰的异常信息（包含文件路径和具体错误）
- **文件**: `Assets/Scripts/Core/GameConfig.cs`
  - 职责：单例，持有所有已加载配置的引用，供全局访问
  - 使用不可变模式：初始化后配置不可更改
- **风险**: 低

### 1.6 创建主场景骨架

- **文件**: `Assets/Scenes/Main.unity`
  - 空场景，包含一个 `GameManager` GameObject
  - 挂载 `GameManager` 脚本和 `ConfigLoader` 脚本
- **文件**: `Assets/Scripts/Core/GameManager.cs`
  - 职责：游戏入口单例，管理全局状态（菜单/战斗/暂停/结算）
  - 定义 `enum GameState { Menu, Playing, Paused, WaveBreak, GameOver, Victory }`
  - `Awake()` 中调用 `ConfigLoader` 加载所有配置
  - 提供状态切换方法：`ChangeState(GameState newState)`
  - 提供状态变更事件：`event Action<GameState, GameState> OnStateChanged`
- **风险**: 低

**Phase 1 验收标准**:
- [ ] Unity 项目可编译运行
- [ ] Console 中打印出所有 JSON 配置文件的内容摘要
- [ ] `GameManager` 状态切换正常，事件触发正确
- [ ] 配置文件路径错误时给出清晰的错误提示

---

## Phase 2: 核心游戏循环

**目标**: 实现最小可玩原型 -- 角色可通过键盘/触屏移动，怪物从四面八方生成并走向角色，角色被怪物碰到会扣血。

**里程碑**: 一个可操作的色块角色在空地上移动，有色块怪物持续生成并追踪角色。

### 2.1 创建占位 Prefab

- **文件**: `Assets/Prefabs/Player.prefab`
  - 绿色方块 Sprite (32x32 像素)
  - 添加 `Rigidbody2D`（Gravity Scale = 0，防止下落）
  - 添加 `BoxCollider2D`
  - 添加 `SpriteRenderer`
- **文件**: `Assets/Prefabs/Enemy.prefab`
  - 红色方块 Sprite (32x32 像素)
  - 添加 `Rigidbody2D`（Gravity Scale = 0）
  - 添加 `BoxCollider2D`
  - 添加 `SpriteRenderer`
- **风险**: 低

### 2.2 玩家系统

- **文件**: `Assets/Scripts/Player/PlayerController.cs`
  - 职责：处理玩家移动输入
  - Phase 2 阶段使用键盘输入（WASD / 方向键）控制
  - 移动速度从 `PlayerConfig` 读取
  - 使用不可变模式：通过 `Rigidbody2D.velocity` 设置移动，不直接修改 transform
- **文件**: `Assets/Scripts/Player/PlayerState.cs`
  - 职责：持有玩家运行时状态
  - 字段：`float CurrentHp`, `float MaxHp`, `int PlayerIndex` (0 或 1)
  - 方法：`TakeDamage(float amount)` 返回新的 `PlayerState`（不可变）
  - 方法：`Heal(float amount)` 返回新的 `PlayerState`
  - 事件：`event Action<PlayerState> OnStateChanged`
- **文件**: `Assets/Scripts/Player/PlayerSpawner.cs`
  - 职责：在场景中实例化玩家 Prefab
  - 根据模式（单人/双人）决定生成 1 或 2 个玩家
  - 初始化 `PlayerState`
- **风险**: 低

### 2.3 怪物系统

- **文件**: `Assets/Scripts/Combat/EnemyController.cs`
  - 职责：怪物 AI -- 追踪最近的玩家
  - 每帧计算到最近玩家的方向，设置 `Rigidbody2D.velocity` 朝该方向移动
  - 移动速度从 `EnemyData` 读取
  - 碰到玩家时造成伤害（通过 `OnCollisionEnter2D`）
- **文件**: `Assets/Scripts/Combat/EnemyState.cs`
  - 职责：怪物运行时状态
  - 字段：`float CurrentHp`, `float MaxHp`, `float Speed`, `float Attack`, `string EnemyId`
  - 方法：`TakeDamage(float amount)` 返回包含 `isDead` 标志的 `DamageResult`
- **文件**: `Assets/Scripts/Combat/EnemyFactory.cs`
  - 职责：根据 `EnemyData` 创建怪物实例
  - 方法：`GameObject SpawnEnemy(string enemyId, Vector2 position)`
  - 从 `GameConfig.Enemies` 查找配置，设置 `EnemyState` 初始值
- **风险**: 低

### 2.4 怪物生成器

- **文件**: `Assets/Scripts/Combat/EnemySpawner.cs`
  - 职责：在战斗区域内随机位置生成怪物
  - 生成位置：屏幕四边之外的随机点（确保怪物从四面八方涌来）
  - 从 `WaveConfig` 读取生成数量和间隔
  - 提供事件：`event Action<int> OnWaveComplete` (参数为击杀数)
  - 提供事件：`event Action OnAllWavesComplete`
- **计算生成位置的方法**:
  ```
  获取摄像机视口四角的世界坐标
  在视口外扩 2-3 个单位的区域内随机选取
  确保生成点不在摄像机视口内
  ```
- **风险**: 低

### 2.5 波次管理器

- **文件**: `Assets/Scripts/Core/WaveManager.cs`
  - 职责：管理当前关卡的波次流程
  - 状态机：`enum WavePhase { Spawning, Fighting, Break, BossWave, LevelComplete }`
  - 协调 `EnemySpawner` 的生成逻辑
  - 每波结束后触发波次间歇（Phase 2 阶段简单等待固定时间）
  - 事件：`event Action<int> OnWaveStart`, `event Action OnWaveBreak`, `event Action OnLevelComplete`
- **风险**: 中 -- 波次状态管理需要仔细处理边界条件（所有怪物死亡 vs 超时）

### 2.6 游戏流程串联

- **修改**: `Assets/Scripts/Core/GameManager.cs`
  - 添加启动游戏流程：`StartGame(GameMode mode)` -- 调用 `PlayerSpawner` 生成玩家，通知 `WaveManager` 开始第一波
  - 监听 `WaveManager.OnLevelComplete`，切换到 `GameState.Victory` 或进入下一关
  - 监听 `PlayerState.OnStateChanged`，检查玩家死亡切换到 `GameState.GameOver`
- **风险**: 低

**Phase 2 验收标准**:
- [ ] 按键盘方向键/WASD，绿色方块（玩家）在屏幕上移动
- [ ] 红色方块（怪物）从屏幕边缘生成，自动走向玩家
- [ ] 怪物碰到玩家，玩家血量减少，UI 显示当前血量
- [ ] 一波怪物全部消灭后，短暂等待，下一波开始
- [ ] 玩家血量归零，游戏结束

---

## Phase 3: 战斗系统

**目标**: 实现完整的 AOE 技能战斗系统。玩家可以释放技能，以角色为中心造成范围伤害，消灭怪物。

**里程碑**: 玩家可通过按键释放技能，屏幕显示 AOE 范围特效，范围内怪物受到伤害并死亡。

### 3.1 技能接口与基础架构

- **文件**: `Assets/Scripts/Skills/SkillBase.cs`
  - 抽象基类，定义所有技能的通用行为
  - 字段：`SkillData Data`, `float CurrentCooldown`, `int Level`
  - 方法：`bool CanUse()` -- 检查冷却是否结束
  - 方法：`SkillResult Use(Vector2 origin)` -- 释放技能，返回伤害结果
  - 方法：`void TickCooldown(float deltaTime)` -- 每帧更新冷却
  - `SkillResult` 结构体：`int HitCount`, `float TotalDamage`, `List<EnemyState> HitEnemies`
- **文件**: `Assets/Scripts/Skills/ActiveSkill.cs`
  - 继承 `SkillBase`
  - 实现 AOE 伤害逻辑：以 origin 为圆心，Data.range 为半径，查找所有碰撞体
  - 使用 `Physics2D.OverlapCircleAll` 检测范围内敌人
  - 计算伤害：`Data.damageMultiplier * baseDamage * LevelMultiplier`
  - 冷却时间随等级递减：`Data.cooldown * (1 - 0.2 * (Level - 1))`
- **文件**: `Assets/Scripts/Skills/PassiveSkill.cs`
  - 继承 `SkillBase`
  - 提供持续增益：护盾（减伤百分比）、回血（每秒恢复量）、伤害加成（乘数）
  - 无冷却，始终生效
- **风险**: 低

### 3.2 技能栏系统

- **文件**: `Assets/Scripts/Player/SkillBar.cs`
  - 职责：管理玩家装备的技能集合
  - 字段：`List<SkillBase> Skills`（不可变，添加/移除返回新实例）
  - 最大技能数：单人 5 个，双人 4 个（从 `PlayerConfig` 读取）
  - 方法：`SkillBar AddSkill(SkillBase skill)` -- 返回新 `SkillBar`
  - 方法：`SkillBar UpgradeSkill(int index, UpgradeType type)` -- 返回新 `SkillBar`
  - 方法：`SkillBase GetSkill(int index)`
  - 方法：`void TickAllCooldowns(float deltaTime)`
- **风险**: 低

### 3.3 技能输入处理

- **文件**: `Assets/Scripts/Skills/SkillInputHandler.cs`
  - Phase 3 阶段使用键盘输入
  - 按键映射：数字键 1-5 对应技能栏 1-5
  - 按下按键时调用 `SkillBar.GetSkill(index).CanUse()` 检查
  - 可释放时调用 `Skill.Use(playerPosition)` 并传入玩家当前位置
  - 触发技能释放特效
- **风险**: 低

### 3.4 AOE 特效系统

- **文件**: `Assets/Scripts/Combat/AOEEffect.cs`
  - 职责：可视化技能释放范围
  - Phase 3 阶段：简单的圆形扩散动画（白色半透明圆逐渐扩大并消失）
  - 使用 Unity 动画曲线控制缩放和透明度
  - 根据技能类型设置颜色：热身=绿色，标准=蓝色，大招=金色
  - 动画结束后自动销毁 GameObject
- **文件**: `Assets/Prefabs/AOEEffect.prefab`
  - 包含 `SpriteRenderer`（初始为圆形 Sprite）和 `AOEEffect` 脚本
- **风险**: 低

### 3.5 伤害显示

- **文件**: `Assets/Scripts/Combat/DamageNumber.cs`
  - 职责：在受伤位置弹出伤害数字
  - Phase 3 阶段：简单文字（红色数字）向上飘动并消失
  - 使用 `TextMeshPro` 显示数字
  - 动画：向上移动 + 逐渐透明，持续 1 秒
- **风险**: 低

### 3.6 怪物死亡处理

- **修改**: `Assets/Scripts/Combat/EnemyController.cs`
  - 监听 `EnemyState` 的 HP 变化
  - HP <= 0 时：播放简单死亡动画（缩小并消失），然后销毁 GameObject
  - 通知 `EnemySpawner` 该怪物已死亡
- **修改**: `Assets/Scripts/Combat/EnemySpawner.cs`
  - 维护当前存活怪物列表
  - 所有怪物死亡时触发 `OnWaveComplete`
- **风险**: 低

### 3.7 战斗反馈整合

- **文件**: `Assets/Scripts/Combat/CombatSystem.cs`
  - 职责：整合技能释放 -> AOE 检测 -> 伤害计算 -> 特效播放 -> 怪物死亡的完整流程
  - 方法：`void ExecuteSkill(SkillBase skill, Vector2 origin)`
  - 流程：
    1. 调用 `skill.Use(origin)` 获取 `SkillResult`
    2. 对命中的每个敌人调用 `enemyState.TakeDamage`
    3. 在 origin 位置生成 `AOEEffect`
    4. 为每个受伤的敌人生成 `DamageNumber`
- **风险**: 中 -- 需要确保伤害计算、特效生成、状态更新的执行顺序正确

**Phase 3 验收标准**:
- [ ] 按数字键 1-5 释放对应技能
- [ ] 技能释放时，以角色为中心显示 AOE 圆形特效
- [ ] 范围内怪物受到伤害，头顶飘出伤害数字
- [ ] 怪物 HP 归零后播放死亡动画并消失
- [ ] 技能有冷却时间，冷却中无法释放
- [ ] 一波怪物全部消灭后自动进入下一波

---

## Phase 4: 肉鸽系统

**目标**: 实现每局随机的技能池、波次间歇的技能选择/升级、局内成长系统。

**里程碑**: 游戏开始时随机抽取可用技能，每波结束后弹出选择界面，玩家可选择新技能或升级已有技能，后续战斗中使用新配置。

### 4.1 随机技能池生成

- **文件**: `Assets/Scripts/Roguelike/SkillPoolGenerator.cs`
  - 职责：每局开始时从全部技能中随机抽取子集
  - 逻辑：热身池随机选 3 个，标准池随机选 3 个，大招池随机选 1 个
  - 使用 `System.Random` + 种子，确保结果可重现（用于测试）
  - 方法：`SkillPool Generate(int? seed = null)` 返回包含 7 个技能的池
  - `SkillPool` 类：`List<SkillData> WarmupSkills`, `List<SkillData> StandardSkills`, `List<SkillData> UltimateSkills`
  - 需要过滤伤病相关技能（如果体能保护系统数据已设置）
- **风险**: 低

### 4.2 初始技能分配

- **文件**: `Assets/Scripts/Roguelike/InitialSkillAssigner.cs`
  - 职责：从技能池中为玩家分配初始技能
  - 逻辑：每人初始获得 1 个热身技能
  - 方法：`SkillBar CreateInitialSkillBar(SkillPool pool)`
  - 单人模式可初始获得 2 个热身技能
- **风险**: 低

### 4.3 波次间歇选择系统

- **文件**: `Assets/Scripts/Roguelike/RewardGenerator.cs`
  - 职责：每波结束后生成奖励选项
  - 选项 A：从技能池（尚未获得的技能中）随机 3 个新技能
  - 选项 B：从已有技能中随机 1 个，提供 3 种升级方向（伤害/冷却/范围）
  - 方法：`RewardOption GenerateReward(SkillPool pool, SkillBar currentBar, int waveIndex)`
  - `RewardOption` 类：`List<SkillData> NewSkillChoices`, `SkillUpgradeOption UpgradeOption`
- **风险**: 低

### 4.4 技能升级系统

- **文件**: `Assets/Scripts/Skills/SkillUpgrader.cs`
  - 职责：执行技能升级
  - 三种升级方向：
    - 伤害 +30%：`damageMultiplier *= 1.3`
    - 冷却 -20%：`cooldown *= 0.8`
    - 范围 +20%：`range *= 1.2`
  - 方法：`SkillBase Upgrade(SkillBase skill, UpgradeType type)` 返回新的技能实例（不可变）
  - 技能等级上限为 3 级，满级后不可再升级
- **风险**: 低

### 4.5 选择界面 UI 逻辑

- **文件**: `Assets/Scripts/UI/SkillSelectPanel.cs`
  - 职责：波次间歇时显示技能选择界面
  - 显示 3 张新技能卡 + 已有技能升级选项
  - Phase 4 阶段：键盘 1-3 选择新技能，4-6 选择升级方向
  - 选择后调用 `RewardGenerator` 应用选择
  - 通知 `GameManager` 继续下一波
- **文件**: `Assets/Prefabs/SkillCard.prefab`
  - 色块卡片：显示技能名称、伤害系数、冷却时间
  - 根据技能池类型设置边框颜色（绿/蓝/金）
- **风险**: 中 -- UI 交互逻辑需要与游戏状态机紧密配合

### 4.6 局内成长追踪

- **文件**: `Assets/Scripts/Roguelike/RunTracker.cs`
  - 职责：追踪本局游戏的成长数据
  - 记录：已选技能、升级历史、击杀数、受到伤害、技能使用次数
  - 方法：`RunSnapshot GetSnapshot()` 返回不可变的快照
  - 用于结算画面展示和自适应难度调整
- **风险**: 低

### 4.7 与波次管理器集成

- **修改**: `Assets/Scripts/Core/WaveManager.cs`
  - 波次间歇状态时：调用 `RewardGenerator` 生成奖励
  - 触发 UI 显示技能选择界面
  - 等待玩家选择完成后再开始下一波
  - 波次间歇时间从配置读取（单人 40 秒，双人 30 秒）
- **风险**: 低

**Phase 4 验收标准**:
- [ ] 游戏开始时随机生成技能池（每次不同）
- [ ] 玩家初始获得 1 个热身技能
- [ ] 第一波结束后，弹出技能选择界面
- [ ] 可以选择新技能加入技能栏
- [ ] 可以选择升级已有技能（伤害/冷却/范围）
- [ ] 选择后，下一波战斗中可使用新配置
- [ ] 技能满级后不再出现在升级选项中
- [ ] 技能栏满后不再出现"学新技能"选项

---

## Phase 5: 关卡系统

**目标**: 实现 3 个主题关卡（草地/沙漠/天空）、完整的 6 波结构（5 波小怪 + 1 波 Boss）、关卡切换和难度递增。

**里程碑**: 完整的一局游戏流程 -- 从草地关到沙漠关到天空关，每关 5 波小怪 + Boss，全部通关后显示结算画面。

### 5.1 关卡管理器

- **文件**: `Assets/Scripts/Level/LevelManager.cs`
  - 职责：管理关卡加载、切换、通关流程
  - 字段：`int CurrentLevelIndex` (0-2)
  - 方法：`void LoadLevel(int levelIndex)` -- 加载关卡配置和主题
  - 方法：`void AdvanceToNextLevel()` -- 当前关卡通关后进入下一关
  - 事件：`event Action<LevelData> OnLevelLoaded`, `event Action OnAllLevelsComplete`
  - 通关全部 3 关后通知 `GameManager` 进入胜利状态
- **风险**: 低

### 5.2 关卡主题系统

- **文件**: `Assets/Scripts/Level/LevelTheme.cs`
  - 职责：定义关卡视觉主题
  - 字段：`Color BackgroundColor`, `Color GroundColor`, `Color DecorColor`, `string ThemeName`
  - 三个预设主题（Phase 5 使用纯色方案）：
    - 草地：背景浅蓝，地面绿色
    - 沙漠：背景橙色，地面黄色
    - 天空：背景淡蓝，地面白色
- **文件**: `Assets/Scripts/Level/LevelThemeApplier.cs`
  - 职责：将主题应用到场景中的 SpriteRenderer
  - 修改背景色、地面色、装饰物颜色
  - 场景切换时平滑过渡颜色
- **风险**: 低

### 5.3 简易 Tilemap 地图

- **文件**: `Assets/Scripts/Level/TilemapGenerator.cs`
  - 职责：根据 `LevelData` 生成简单的瓦片地图
  - Phase 5 实现：生成矩形地面区域，用 `Tilemap` 填充
  - 地图大小从 `LevelData.mapSize` 读取
  - 瓦片颜色根据主题设置
  - 添加边界墙壁（不可通过的边缘）
  - 在地图上随机放置装饰物（色块方块模拟树木/仙人掌/云朵）
- **风险**: 低

### 5.4 关卡专属怪物

- **修改**: `Assets/Scripts/Combat/EnemyFactory.cs`
  - `SpawnEnemy` 增加 `LevelData` 参数
  - 只从当前关卡可用的怪物列表中选取
  - 怪物属性乘以关卡难度系数（草地 x1.0, 沙漠 x1.3, 天空 x1.6）
- **修改**: `Assets/Scripts/Combat/EnemySpawner.cs`
  - 根据当前关卡的怪物列表随机生成
  - 波次越高，出现更强怪物的概率越高
- **风险**: 低

### 5.5 Boss 战系统

- **文件**: `Assets/Scripts/Combat/BossController.cs`
  - 继承自或组合 `EnemyController`
  - Boss 特殊行为：
    - 更大的体积（2x-3x 普通怪物）
    - 更高的血量
    - 定时释放特殊攻击（环形弹幕 / 冲刺攻击）
    - 血量低于 50% 时进入狂暴阶段（速度加快，攻击力提升）
  - 第 6 波（Boss 波）时由 `EnemySpawner` 生成
- **文件**: `Assets/Prefabs/Boss.prefab`
  - 大号色块（64x64 或 96x96 像素）
  - 边框闪烁效果
- **风险**: 高 -- Boss AI 行为树较为复杂，建议先实现简单追踪 + 定时范围攻击

### 5.6 单人/双人模式参数

- **文件**: `Assets/Scripts/Core/GameModeConfig.cs`
  - 职责：根据当前游戏模式（单人/双人）计算参数修正
  - 方法：`ModeParams GetParams(GameMode mode)`
  - `ModeParams` 结构体：
    ```
    float EnemyCountMultiplier    // 单人 0.6, 双人 1.0
    float EnemyHpMultiplier       // 单人 0.7, 双人 1.0
    float EnemyAttackMultiplier   // 单人 0.6, 双人 1.0
    float PlayerHpMultiplier      // 单人 1.5, 双人 1.0
    int MaxSkillSlots             // 单人 5, 双人 4
    float BossHpMultiplier        // 单人 0.55, 双人 1.0
    float WaveBreakDuration       // 单人 40s, 双人 30s
    float CooldownMultiplier      // 单人 0.8, 双人 1.0
    ```
- **修改**: `Assets/Scripts/Combat/EnemySpawner.cs`
  - 生成数量乘以 `ModeParams.EnemyCountMultiplier`
- **修改**: `Assets/Scripts/Combat/EnemyFactory.cs`
  - 怪物属性乘以 `ModeParams.EnemyHpMultiplier` 和 `ModeParams.EnemyAttackMultiplier`
- **风险**: 低

### 5.7 游戏完整流程串联

- **修改**: `Assets/Scripts/Core/GameManager.cs`
  - 流程：
    1. `StartMenu` -> 选择单人/双人 -> `StartGame(mode)`
    2. `StartGame` -> `LevelManager.LoadLevel(0)` -> 草地关
    3. 每关通关 -> `LevelManager.AdvanceToNextLevel()`
    4. 3 关全部通关 -> `GameState.Victory`
    5. 玩家死亡 -> `GameState.GameOver`
- **风险**: 低

**Phase 5 验收标准**:
- [ ] 可从菜单选择单人或双人模式
- [ ] 进入草地关，地面绿色，怪物为史莱姆/蘑菇等
- [ ] 5 波小怪逐步增强
- [ ] 第 6 波生成 Boss，Boss 有特殊行为
- [ ] 击败 Boss 后进入沙漠关，地面变黄色，怪物变化
- [ ] 沙漠关通关后进入天空关
- [ ] 天空关 Boss 击败后显示胜利结算画面
- [ ] 单人模式怪物数量明显少于双人模式
- [ ] 玩家死亡显示游戏结束画面

---

## Phase 6: 摄像头与骨骼追踪

**目标**: 集成 MediaPipe 骨骼追踪，实现通过身体移动控制角色。这是整个项目技术风险最高的阶段。

**里程碑**: 玩家站在摄像头前，角色跟随身体移动实时响应。

### 6.1 MediaPipe 环境搭建

- **操作**: 导入 `homuler/MediaPipeUnityPlugin` 到 Unity 项目
  - 下载最新 release 的 `.unitypackage`
  - 导入到项目中
  - 确认 Android 构建设置正确（需要在 build.gradle 中添加相关依赖）
- **文件**: `Assets/Scripts/Camera/MediaPipeSetup.cs`
  - 职责：初始化 MediaPipe Pose Tracking
  - 配置追踪模式为 `Pose`（全身骨骼）
  - 设置最小检测置信度和最小追踪置信度
  - 提供初始化完成事件：`event Action OnInitialized`
  - 提供错误处理：初始化失败时给出明确提示
- **风险**: 极高 -- MediaPipe Unity Plugin 配置复杂，Android 兼容性问题多
  - **缓解措施**: 先在 Windows Editor 中使用摄像头测试，确认骨骼追踪可用后再打包到 Android
  - **降级方案**: 如果 MediaPipe 表现不佳，可考虑使用 Unity 的 `Kinect` 或其他骨骼追踪方案

### 6.2 前置摄像头管理

- **文件**: `Assets/Scripts/Camera/CameraManager.cs`
  - 职责：管理前置摄像头生命周期
  - 方法：`void StartFrontCamera()` -- 启动前置摄像头
  - 方法：`void StopCamera()`
  - 将摄像头画面渲染到 UI 上的小窗 RawImage
  - 管理摄像头分辨率和帧率（建议 640x480 @ 30fps，性能考虑）
- **风险**: 中

### 6.3 骨骼数据提取

- **文件**: `Assets/Scripts/Camera/SkeletonTracker.cs`
  - 职责：从 MediaPipe 结果中提取骨骼关键点
  - 关注的关键点：
    - 髋部中心 (`leftHip` + `rightHip` 的中点) -- 用于移动追踪
    - 肩膀、手肘、手腕、膝盖、脚踝 -- 用于动作判定
  - 数据结构：
    ```
    class SkeletonData {
      Vector2 HipCenter       // 髋部中心归一化坐标 (0-1)
      Vector2 LeftShoulder
      Vector2 RightShoulder
      Vector2 LeftWrist
      Vector2 RightWrist
      Vector2 LeftKnee
      Vector2 RightKnee
      Vector2 LeftAnkle
      Vector2 RightAnkle
      float Confidence         // 追踪置信度
    }
    ```
  - 方法：`SkeletonData GetSkeleton()` 返回当前帧的骨骼数据
  - 追踪丢失时返回 `null` 并触发事件 `OnTrackingLost`
- **风险**: 高 -- 数据噪声大，需要平滑滤波

### 6.4 移动映射系统

- **文件**: `Assets/Scripts/Camera/MovementMapper.cs`
  - 职责：将骨骼位置变化映射为游戏内角色移动
  - 核心逻辑：
    1. 记录初始髋部位置（校准位置）
    2. 计算当前髋部位置与校准位置的偏移
    3. 将偏移量乘以灵敏度系数映射到游戏世界坐标
    4. 应用低通滤波器平滑抖动
  - 灵敏度从 `player.json` 读取
  - 方法：`Vector2 CalculateMovementDelta(SkeletonData skeleton)` 返回本帧移动增量
  - 当追踪置信度低于阈值时，冻结移动（避免误操作）
- **风险**: 中 -- 需要大量实地调试灵敏度和平滑参数

### 6.5 开局校准

- **文件**: `Assets/Scripts/Camera/CalibrationManager.cs`
  - 职责：开局校准流程
  - 流程：
    1. 显示"请站在各自位置"提示
    2. 检测到两副骨骼后（或一副骨骼，单人模式）显示"检测到玩家"
    3. 提示"请保持站姿 3 秒" -- 记录初始髋部位置
    4. 双人模式：提示"左边玩家请举手" -- 通过 x 坐标确认身份
    5. 校准完成，进入游戏
  - 事件：`event Action OnCalibrationComplete`
- **风险**: 低

### 6.6 替换输入源

- **修改**: `Assets/Scripts/Player/PlayerController.cs`
  - 添加 `IInputProvider` 接口：
    ```
    interface IInputProvider {
      Vector2 GetMovementDelta()
      bool IsAvailable()
    }
    ```
  - `KeyboardInputProvider`：实现键盘控制（用于 Editor 调试）
  - `MediaPipeInputProvider`：包装 `MovementMapper`，实现摄像头控制
  - `PlayerController` 根据平台和设置选择 `InputProvider`
  - 保留键盘控制作为 fallback（MediaPipe 不可用时自动降级）
- **风险**: 低

### 6.7 摄像头画面 UI 小窗

- **文件**: `Assets/Scripts/UI/CameraPreviewUI.cs`
  - 职责：在游戏画面左上角和右上角显示摄像头画面小窗
  - 使用 `RawImage` 组件显示摄像头画面
  - 小窗大小：屏幕宽度的 15%，保持宽高比
  - 可选显示骨骼线条叠加
  - 仅在战斗状态下显示
- **风险**: 低

**Phase 6 验收标准**:
- [ ] 前置摄像头启动，画面显示在 UI 小窗中
- [ ] 站在摄像头前，MediaPipe 正确识别全身骨骼
- [ ] 校准流程正常完成
- [ ] 身体左右移动 -> 角色左右移动
- [ ] 身体前后移动 -> 角色上下移动
- [ ] 移动平滑，无明显抖动
- [ ] 追踪丢失时角色冻结不动，而非乱动
- [ ] 键盘控制仍可作为 fallback 使用

---

## Phase 7: 双人模式 + 动态视野 + 语音 + 体能保护

**目标**: 完善双人协作机制、实现动态摄像机、集成语音控制和体能保护系统。

**里程碑**: 两人同时站在摄像头前，各自控制角色，镜头自动调节，可通过语音选择技能。

### 7.1 双人骨骼追踪

- **文件**: `Assets/Scripts/Camera/DualSkeletonTracker.cs`
  - 职责：同时追踪两副骨骼并区分玩家
  - 逻辑：
    - 使用 MediaPipe 的多人 Pose Tracking
    - 按 x 坐标排序：左边为玩家 1，右边为玩家 2
    - 两副骨骼交叉时保持 ID 不变（使用追踪 ID 而非每帧重新分配）
  - 方法：`Tuple<SkeletonData, SkeletonData> GetBothSkeletons()`
  - 事件：`event Action OnSecondPlayerLost`, `event Action OnSecondPlayerFound`
- **风险**: 高 -- MediaPipe 多人追踪稳定性需要实测

### 7.2 动态摄像机

- **文件**: `Assets/Scripts/Camera/DynamicCamera.cs`
  - 职责：根据两个玩家位置动态调整摄像机
  - 核心逻辑：
    1. 计算两玩家中点作为摄像机目标位置
    2. 计算两玩家距离
    3. 距离越大 -> `orthographicSize` 越大（拉远镜头）
    4. 距离越小 -> `orthographicSize` 越小（拉近镜头）
    5. 平滑插值位置和大小（`Mathf.Lerp`，lerp 因子 0.05-0.1）
  - 参数（从配置读取或硬编码）：
    - `minOrthographicSize`: 5
    - `maxOrthographicSize`: 15
    - `distanceToSizeFactor`: 根据实际测试调整
    - `maxPlayerDistance`: 超过此距离限制玩家继续分离
  - 单人模式：固定跟随，不调节大小
- **风险**: 中 -- 需要大量实地调试，避免镜头抖动和频繁缩放

### 7.3 玩家距离限制

- **文件**: `Assets/Scripts/Player/PlayerDistanceLimiter.cs`
  - 职责：限制两个玩家的最大分离距离
  - 当两玩家距离超过 `maxPlayerDistance` 时，限制远离方向的移动
  - 视觉反馈：接近距离上限时显示红色警告线
  - 单人模式下不启用
- **风险**: 低

### 7.4 语音控制系统

- **文件**: `Assets/Scripts/Core/VoiceInputManager.cs`
  - 职责：封装 Android 语音识别
  - 使用 Unity 的 `AndroidJavaObject` 调用 Android 原生语音识别 API
  - 识别的命令：
    - "选第一个" / "选第二个" / "选第三个" -- 技能选择
    - "暂停" / "继续" -- 暂停/继续游戏
    - "大招" -- 释放大招
  - 将识别结果映射为 `VoiceCommand` 枚举
  - 事件：`event Action<VoiceCommand> OnVoiceCommand`
- **文件**: `Assets/Scripts/Core/VoiceCommand.cs`
  - 枚举定义：`Select1, Select2, Select3, Pause, Resume, Ultimate`
- **风险**: 高 -- Android 语音识别 API 调用复杂，且需要网络权限
  - **缓解措施**: 先在 Editor 中使用键盘模拟语音命令，Android 适配放到最后

### 7.5 语音命令处理

- **文件**: `Assets/Scripts/Core/VoiceCommandHandler.cs`
  - 职责：将 `VoiceCommand` 转化为游戏操作
  - 监听 `VoiceInputManager.OnVoiceCommand`
  - 根据当前游戏状态分发命令：
    - `WaveBreak` 状态：`Select1/2/3` -> 技能选择
    - `Playing` 状态：`Ultimate` -> 释放大招
    - 任何状态：`Pause/Resume` -> 暂停控制
- **风险**: 低

### 7.6 体能保护系统 -- 用户画像

- **文件**: `Assets/Scripts/Player/FitnessProfile.cs`
  - 职责：管理用户体能画像
  - 数据结构：
    ```
    class FitnessProfile {
      FitnessLevel Level     // Sedentary / Occasional / Active
      List<string> Injuries  // ["knee", "shoulder", ...]
      int AgeRange           // 0=young, 1=middle, 2=senior
    }
    ```
  - 不可变：修改返回新实例
  - 本地持久化（使用 `JsonUtility` + `Application.persistentDataPath`）
- **文件**: `Assets/Scripts/Player/FitnessProfileRepository.cs`
  - 职责：读写 `FitnessProfile` 到本地文件
  - 方法：`FitnessProfile Load()`, `void Save(FitnessProfile profile)`
- **风险**: 低

### 7.7 体能保护系统 -- 自适应难度

- **文件**: `Assets/Scripts/Core/AdaptiveDifficulty.cs`
  - 职责：根据体能画像和实时表现调整难度
  - 基于体能等级的调整：
    - 从 `difficulty.json` 读取每个等级的参数映射
    - 影响：怪物血量、生成速度、每波数量
  - 基于伤病部位的过滤：
    - 从 `FitnessProfile.Injuries` 读取
    - 过滤涉及对应部位的技能（如膝盖伤病 -> 过滤深蹲、弓步蹲）
  - 基于实时表现的调整：
    - 监听 `RunTracker` 数据
    - 如果玩家动作频率下降（疲劳指标），下一波减少 10%-20% 怪物数量
    - 如果玩家几乎无伤通关，下一波增加 10% 怪物血量
- **风险**: 中 -- 自适应算法需要大量测试以避免过易或过难

### 7.8 安全提示系统

- **文件**: `Assets/Scripts/Core/SafetyReminder.cs`
  - 职责：在适当时机显示安全提示
  - 提示时机：
    - 游戏开始前：热身提醒
    - 每 10 分钟：补水提醒
    - 动作频率过高时：节奏提醒
    - 游戏结束后：拉伸引导
    - 两玩家走远时：空间安全提醒
  - 提示方式：UI 文字 + 可选语音播报（使用 `TextToSpeech`）
  - 提示不中断游戏（非阻塞式）
- **风险**: 低

**Phase 7 验收标准**:
- [ ] 两人同时站在摄像头前，各自控制角色移动
- [ ] 镜头自动跟随两人中点，距离大时拉远，距离小时拉近
- [ ] 两人走远到上限时，移动被限制
- [ ] 语音说"暂停"，游戏暂停；说"继续"，游戏继续
- [ ] 语音说"选第一个"，在技能选择界面选中第一个技能
- [ ] 首次启动可设置体能等级和伤病部位
- [ ] 膝盖伤病时，深蹲/弓步蹲不出现
- [ ] 游戏中显示补水提醒等安全提示
- [ ] 单人模式下动态摄像机正常跟随

---

## Phase 8: 新手引导 + 数据持久化 + 打磨 + Android 适配

**目标**: 实现完整的新手引导流程、训练数据持久化、Android 平台适配优化、UI 打磨。

**里程碑**: 完整的可发布 Android APK -- 从新手引导到完整游戏流程到数据记录。

### 8.1 新手引导 -- 体能问卷

- **文件**: `Assets/Scripts/Onboarding/OnboardingManager.cs`
  - 职责：管理整个新手引导流程
  - 状态机：`enum OnboardingStep { Welcome, FitnessSurvey, InjurySelect, MovementTutorial, MoveTutorial, PracticeBattle, Complete }`
  - 首次启动检测：检查 `FitnessProfileRepository.Load()` 是否存在
  - 事件：`event Action<OnboardingStep> OnStepChanged`
  - 完成后保存 `FitnessProfile` 并进入正式游戏
- **文件**: `Assets/Scripts/UI/Onboarding/FitnessSurveyPanel.cs`
  - 显示 3 个问题：
    1. 体能等级：久坐 / 偶尔运动 / 经常运动（3 个按钮）
    2. 伤病部位：膝盖 / 腰部 / 肩膀 / 手腕 / 无（多选）
    3. 年龄段选择
  - 选择后构建 `FitnessProfile`
- **风险**: 低

### 8.2 新手引导 -- 动作教学

- **文件**: `Assets/Scripts/Onboarding/MovementTutorial.cs`
  - 职责：引导玩家练习 3 个基础动作（开合跳、深蹲、高抬腿）
  - 流程：
    1. 显示动作名称和图示
    2. 显示骨骼追踪画面，实时标注关节角度
    3. 玩家做动作，检测完成 -> 绿色勾号
    4. 完成 3 次正确动作后进入下一个教学
  - 使用 `SkeletonTracker` 获取骨骼数据
  - 使用 `ActionDetector`（Phase 6 中实现）判断动作是否正确
- **风险**: 中 -- 动作检测准确性需要调优

### 8.3 新手引导 -- 移动教学

- **文件**: `Assets/Scripts/Onboarding/MoveTutorial.cs`
  - 职责：引导玩家练习身体移动控制角色
  - 流程：
    1. "向左走!" -- 玩家身体左移，角色左移，到达标记点
    2. "向右走!" -- 同上
    3. "向前走!" -- 身体前移
    4. "向后走!" -- 身体后移
    5. 完成后进入教学战斗
- **风险**: 低

### 8.4 新手引导 -- 教学战斗

- **文件**: `Assets/Scripts/Onboarding/PracticeBattle.cs`
  - 职责：1 波弱怪教学战斗
  - 特点：
    - 怪物不攻击（或极少伤害 1 点）
    - 屏幕上方显示"现在做 5 个深蹲!"
    - 骨骼追踪实时反馈（对了绿勾，错了红叉）
    - 移动引导文字
  - 击败所有弱怪后引导完成
- **风险**: 低

### 8.5 动作检测系统

- **文件**: `Assets/Scripts/Skills/ActionDetector.cs`
  - 职责：根据骨骼数据判断是否完成特定动作
  - 检测逻辑（基于关节角度变化）：
    - 深蹲：膝盖角度从 ~170 度变到 ~90 度再回来 = 1 次
    - 开合跳：手臂从身侧展开到头顶再回来 = 1 次
    - 高抬腿：膝盖抬到髋部高度再放下 = 1 次
    - 俯卧撑：身体从直立变为水平再回来 = 1 次
    - 波比跳：下蹲 -> 俯卧撑 -> 跳跃的组合 = 1 次
  - 动作标准度评分（0-100%）：
    - 基于关节角度与标准角度的偏差
    - 影响伤害系数：`actualDamage = baseDamage * (0.5 + 0.5 * score)`
  - 方法：`ActionDetectResult DetectAction(ActionType type, SkeletonData skeleton)`
  - `ActionDetectResult`：`bool Detected`, `float QualityScore`, `int RepCount`
- **文件**: `Assets/Scripts/Skills/ActionRegistry.cs`
  - 职责：注册所有动作类型的检测器
  - 每个动作类型对应一组关节角度规则
  - 配置化：动作规则可通过 JSON 扩展
- **风险**: 高 -- 动作检测准确性是核心体验，需要大量真人测试

### 8.6 数据持久化

- **文件**: `Assets/Scripts/Core/DataPersistenceManager.cs`
  - 职责：统一管理本地数据存储
  - 存储路径：`Application.persistentDataPath`
  - 保存的数据类型：
    - `FitnessProfile` -- 体能画像
    - `GameSettings` -- 游戏设置（难度、音量等）
    - `TrainingRecord` -- 训练记录列表
    - `AchievementData` -- 成就数据
  - 保存/加载方法：`void Save<T>(string key, T data)`, `T Load<T>(string key)`
  - 使用 `JsonUtility.ToJson` / `FromJson` 序列化
  - 自动存档：每局结束时自动保存
- **文件**: `Assets/Scripts/Data/TrainingRecord.cs`
  - 数据结构：
    ```
    class TrainingRecord {
      string Date
      GameMode Mode
      int LevelsCompleted        // 0-3
      float Duration
      int TotalReps              // 总运动次数
      float EstimatedCalories    // 估算卡路里
      Dictionary<string, int> SkillUsage  // 技能使用统计
      int EnemiesKilled
      float DamageTaken
      int Score
    }
    ```
- **文件**: `Assets/Scripts/Core/CalorieEstimator.cs`
  - 职责：根据运动类型和次数估算卡路里消耗
  - 简单估算：每种动作有固定卡路里/次（从配置读取）
- **风险**: 低

### 8.7 训练记录 UI

- **文件**: `Assets/Scripts/UI/TrainingRecordPanel.cs`
  - 显示历史训练记录列表
  - 每条记录显示：日期、时长、关卡通关数、卡路里、得分
  - 支持按日期排序
  - 显示个人最佳：最快通关时间、最高得分
- **风险**: 低

### 8.8 结算画面

- **文件**: `Assets/Scripts/UI/ResultPanel.cs`
  - 胜利/失败共用面板
  - 显示内容：
    - 通关/失败状态
    - 总运动次数、各技能使用次数
    - 估算卡路里消耗
    - 击杀数、得分
    - 关卡通关情况
    - "再来一局" / "返回主菜单" 按钮
  - 自动保存 `TrainingRecord`
- **风险**: 低

### 8.9 主菜单 UI

- **文件**: `Assets/Scripts/UI/MainMenuPanel.cs`
  - 按钮：
    - 开始游戏（进入模式选择）
    - 每日推荐（显示今日随机技能组合）
    - 设置（体能、伤病、难度）
    - 训练记录（打开 `TrainingRecordPanel`）
  - 调用 `FitnessProfileRepository.Load()` 检查是否首次启动
  - 首次启动自动进入新手引导
- **风险**: 低

### 8.10 Android 平台适配

- **文件**: `Assets/Scripts/Editor/BuildSettings.cs`
  - 配置 Android 构建设置：
    - 横屏方向（`LandscapeLeft`）
    - 目标 API Level
    - 权限声明：`CAMERA`, `RECORD_AUDIO`, `INTERNET`
    - 分辨率适配
- **操作**:
  - 配置 `Project Settings -> Player`:
    - Resolution: Landscape
    - Scripting Backend: IL2CPP（性能更好）
    - Target Architectures: ARM64
    - Internet 和 Camera 权限
  - 配置 `Quality Settings`:
    - 降低阴影质量
    - 限制帧率为 30fps（减少发热）
  - 性能优化：
    - 对象池化（`EnemySpawner` 使用对象池而非 Instantiate/Destroy）
    - 减少 Draw Call（合并相同 Sprite）
    - MediaPipe 推理使用 GPU 模式（如果设备支持）
- **风险**: 中 -- Android 设备碎片化，需要在多种设备上测试

### 8.11 对象池系统

- **文件**: `Assets/Scripts/Core/ObjectPool.cs`
  - 职责：通用对象池，减少运行时实例化和销毁
  - 用于：怪物、技能特效、伤害数字、子弹等频繁创建销毁的对象
  - 方法：`GameObject Get()`, `void Return(GameObject obj)`
  - 初始预填充：游戏开始时预创建一定数量的对象
- **修改**: `Assets/Scripts/Combat/EnemySpawner.cs` -- 使用对象池
- **修改**: `Assets/Scripts/Combat/AOEEffect.cs` -- 使用对象池
- **风险**: 低

**Phase 8 验收标准**:
- [ ] 首次启动自动进入新手引导
- [ ] 体能问卷 3 个问题正常显示和保存
- [ ] 动作教学：完成 3 个基础动作练习
- [ ] 移动教学：左右前后移动控制角色
- [ ] 教学战斗：1 波弱怪，怪物不攻击
- [ ] 完成新手引导后进入正式游戏
- [ ] 非首次启动直接进入主菜单
- [ ] 每局结束显示结算画面，数据正确
- [ ] 训练记录保存并可在主菜单查看
- [ ] Android APK 构建成功
- [ ] 在 Android 设备上摄像头和语音正常工作
- [ ] 帧率稳定在 30fps 以上
- [ ] 发热可控（连续游玩 30 分钟不超过温控阈值）

---

## 风险总览

| 风险 | 严重度 | 出现阶段 | 缓解措施 |
|------|--------|----------|----------|
| MediaPipe Android 兼容性 | 极高 | Phase 6 | 先在 Editor 中验证，提前做技术预研，准备备选方案 |
| 动作检测准确度 | 高 | Phase 8 | 大量真人测试，设置宽容阈值，逐步收紧 |
| 多人骨骼追踪稳定性 | 高 | Phase 7 | 使用追踪 ID 保持身份，考虑手部追踪辅助确认 |
| Boss AI 复杂度 | 高 | Phase 5 | 先实现最简 Boss 行为，逐步增加复杂度 |
| Android 语音识别 | 高 | Phase 7 | 先用键盘模拟，确保核心流程不受语音限制 |
| 自适应难度平衡 | 中 | Phase 7 | 保守调整幅度（10%-20%），逐步扩大 |
| 移动设备性能 | 中 | Phase 8 | 对象池、降低帧率、GPU 推理、性能 Profiling |
| 波次状态管理边界 | 中 | Phase 2 | 完善单元测试覆盖所有边界场景 |

## 关键文件索引

**配置文件**:
- `Assets/Config/skills.json` -- 技能定义
- `Assets/Config/enemies.json` -- 怪物定义
- `Assets/Config/waves.json` -- 波次配置
- `Assets/Config/levels.json` -- 关卡配置
- `Assets/Config/player.json` -- 玩家属性
- `Assets/Config/difficulty.json` -- 难度映射

**核心系统**:
- `Assets/Scripts/Core/GameManager.cs` -- 游戏入口与状态管理
- `Assets/Scripts/Core/ConfigLoader.cs` -- JSON 配置加载
- `Assets/Scripts/Core/WaveManager.cs` -- 波次流程控制
- `Assets/Scripts/Core/ObjectPool.cs` -- 对象池

**战斗系统**:
- `Assets/Scripts/Combat/EnemyController.cs` -- 怪物 AI
- `Assets/Scripts/Combat/CombatSystem.cs` -- 战斗流程编排
- `Assets/Scripts/Combat/BossController.cs` -- Boss 战

**技能系统**:
- `Assets/Scripts/Skills/SkillBase.cs` -- 技能基类
- `Assets/Scripts/Skills/ActionDetector.cs` -- 动作检测
- `Assets/Scripts/Player/SkillBar.cs` -- 技能栏

**摄像头与追踪**:
- `Assets/Scripts/Camera/SkeletonTracker.cs` -- 骨骼数据提取
- `Assets/Scripts/Camera/MovementMapper.cs` -- 移动映射
- `Assets/Scripts/Camera/DynamicCamera.cs` -- 动态摄像机
- `Assets/Scripts/Camera/DualSkeletonTracker.cs` -- 双人追踪

**肉鸽系统**:
- `Assets/Scripts/Roguelike/SkillPoolGenerator.cs` -- 随机技能池
- `Assets/Scripts/Roguelike/RewardGenerator.cs` -- 奖励生成

**关卡系统**:
- `Assets/Scripts/Level/LevelManager.cs` -- 关卡管理
- `Assets/Scripts/Level/TilemapGenerator.cs` -- 地图生成

**新手引导**:
- `Assets/Scripts/Onboarding/OnboardingManager.cs` -- 引导流程

**数据**:
- `Assets/Scripts/Core/DataPersistenceManager.cs` -- 数据持久化
- `Assets/Scripts/Data/TrainingRecord.cs` -- 训练记录模型

## 工期估算参考

| 阶段 | 估算工期 | 关键路径 |
|------|----------|----------|
| Phase 1: 项目骨架 | 3-5 天 | 无阻塞 |
| Phase 2: 核心游戏循环 | 5-7 天 | 无阻塞 |
| Phase 3: 战斗系统 | 5-7 天 | 依赖 Phase 2 |
| Phase 4: 肉鸽系统 | 5-7 天 | 依赖 Phase 3 |
| Phase 5: 关卡系统 | 7-10 天 | Boss AI 是难点 |
| Phase 6: 摄像头与骨骼追踪 | 10-15 天 | MediaPipe 是最大风险 |
| Phase 7: 双人 + 语音 + 体能 | 7-10 天 | 依赖 Phase 6 |
| Phase 8: 引导 + 持久化 + 打磨 | 10-15 天 | 动作检测需要反复测试 |
| **总计** | **52-76 天** | |

建议在每个 Phase 之间设置 1-2 天的缓冲时间，用于修复上一阶段的 bug 和进行集成测试。Phase 6（MediaPipe 集成）建议提前独立进行技术预研，确认可行性后再正式进入该阶段开发。
