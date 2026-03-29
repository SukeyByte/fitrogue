# FitRogueLike 补全实施计划

## 概述

基于对设计文档（`2026-03-29-implementation-plan.md` 和 `2026-03-29-fitroguelike-implementation.md`）与实际代码的逐项对比，发现 **24 个文件完全缺失**、**4 个现有文件存在逻辑缺口**、**6 个系统已创建但未接入主流程**。

本计划按依赖顺序分 4 个批次执行，每批次结束后可独立测试验证。

---

## 依赖关系总览

```
批次1: 战斗与肉鸽核心补全（无UI依赖，纯逻辑）
    |
批次2: UI系统补全（依赖批次1的CombatSystem/SkillBar等）
    |
批次3: 现有文件修复 + 系统接入（依赖批次2的UI面板）
    |
批次4: 摄像头/教学/数据系统（依赖批次3的完整流程）
```

---

## 批次1: 核心战斗与肉鸽补全（8 个新文件）

**目标**: 补全战斗管线和肉鸽成长系统的所有逻辑组件。此批次不涉及UI，所有交互仍用键盘占位。

**里程碑**: 可通过键盘完成完整一局：打怪 → 选卡升级 → 打Boss → 通关/死亡。

### 1.1 创建 `Combat/AOEEffect.cs` — 独立AOE特效组件

**风险**: 低

```csharp
// 职责：可视化技能释放范围
// - 圆形扩散动画（从小到大），持续0.5秒
// - 颜色按技能池：Warmup=绿, Standard=蓝, Ultimate=金
// - 半透明，sortingOrder=5
// - 动画结束后自动销毁
// 方法：void Play(Vector3 center, float radius, SkillTier tier)
```

### 1.2 创建 `Combat/DamageNumber.cs` — 伤害数字飘字

**风险**: 低

```csharp
// 职责：在受伤位置弹出伤害数字
// - 使用TextMesh显示红色/黄色数字
// - 向上飘动1单位 + 逐渐透明，持续1秒
// - 支持连击显示："{damage} x{hitCount}"
// 方法：void Show(Vector3 position, float damage, int hitCount)
// 静态工厂：static void Create(Vector3 pos, float dmg, int hits)
```

### 1.3 创建 `Combat/CombatSystem.cs` — 战斗流程编排器

**风险**: 中（需确保伤害→特效→状态更新执行顺序正确）

```csharp
// 职责：整合 技能释放 → AOE检测 → 伤害计算 → 特效播放 → 怪物死亡 的完整流程
// 方法：void ExecuteSkill(PlayerController player, int skillIndex)
// 流程：
//   1. 从PlayerEntity.skills[skillIndex]获取SkillInstance
//   2. 检查currentCooldown <= 0
//   3. 计算ActualDamage和ActualRange
//   4. Physics2D.OverlapCircleAll检测范围内敌人
//   5. 对每个敌人调用enemy.TakeDamage(damage)
//   6. 在player位置调用AOEEffect.Play()
//   7. 为每个受伤敌人调用DamageNumber.Create()
//   8. 设置skill.currentCooldown = skill.ActualCooldown
//   9. 通知RunTracker记录技能使用和击杀
// 事件：event Action<int> OnEnemiesKilled (参数为击杀数)
```

**依赖**: AOEEffect, DamageNumber, PlayerEntity, EnemyController

### 1.4 创建 `Combat/BossController.cs` — Boss AI

**风险**: 高（行为树复杂度）

```csharp
// 职责：Boss特殊行为
// 继承：不继承EnemyController，而是组合模式（持有EnemyController引用）
// 行为：
//   - 追踪最近玩家（复用EnemyController的追踪逻辑）
//   - 定时范围攻击：每attackInterval秒，以自身为中心造成范围伤害
//     范围 = 普通怪的2倍，伤害从EnemyDefinition读取
//   - 狂暴阶段：HP < 50% 时
//     moveSpeed *= 1.5, attackDamage *= 1.3, attackInterval *= 0.7
//     视觉：sprite颜色闪烁（红色脉冲）
//   - Boss战时GameManager.SetState(GameState.Boss)
// 方法：
//   void Initialize(EnemyController controller)
//   override Update() — 检查狂暴条件，执行范围攻击
```

**依赖**: EnemyController

### 1.5 创建 `Player/SkillBar.cs` — 不可变技能栏

**风险**: 低

```csharp
// 职责：管理玩家装备的技能集合（不可变模式）
// 字段：
//   readonly List<SkillInstance> skills
//   readonly int maxSlots
// 方法（全部返回新实例）：
//   SkillBar AddSkill(SkillInstance skill) — 超出maxSlots时抛异常
//   SkillBar RemoveSkill(int index)
//   SkillBar UpgradeSkill(int index, UpgradeType type)
//   SkillInstance GetSkill(int index)
//   void TickAllCooldowns(float deltaTime)
//   bool IsFull => skills.Count >= maxSlots
//   int Count => skills.Count
// 静态工厂：
//   static SkillBar Create(int maxSlots)
```

### 1.6 创建 `Skills/SkillUpgrader.cs` — 技能升级逻辑

**风险**: 低

```csharp
// 职责：执行技能升级（不可变，返回新SkillInstance）
// 三种升级方向：
//   Damage:  level++, 伤害系数 *= 1.3
//   Cooldown: level++, 冷却系数 *= 0.8
//   Range:   level++, 范围系数 *= 1.2
// 等级上限：3（满级后不可再升级）
// 方法：SkillInstance Upgrade(SkillInstance skill, UpgradeType type)
// 注意：由于SkillInstance是可变的，升级时直接修改level，
//       但ActualDamage/ActualCooldown/ActualRange的计算公式已包含level因子，
//       所以升级方向(type)只影响描述，实际效果通过level自动计算。
//       如果需要区分不同升级方向的效果，需在SkillInstance中增加
//       damageBonus/cooldownBonus/rangeBonus字段。
```

### 1.7 创建 `Roguelike/InitialSkillAssigner.cs` — 初始技能分配

**风险**: 低

```csharp
// 职责：从技能池为玩家分配初始技能
// 逻辑：
//   - 单人模式：初始2个热身技能
//   - 双人模式：每人初始1个热身技能
// 方法：
//   SkillBar CreateInitialSkillBar(SkillPool pool, GameMode mode)
//   实现：
//     var maxSlots = GameManager.Instance.GetSkillSlots()
//     var bar = SkillBar.Create(maxSlots)
//     int count = mode == SinglePlayer ? 2 : 1
//     for (i = 0; i < count && i < pool.warmupSkills.Count; i++)
//       bar = bar.AddSkill(new SkillInstance { skillId = pool.warmupSkills[i].id })
//     return bar
```

### 1.8 创建 `Roguelike/RunTracker.cs` — 局内成长追踪

**风险**: 低

```csharp
// 职责：追踪本局游戏的成长数据（不可变快照模式）
// 记录：
//   int totalKills
//   float totalDamageDealt
//   float totalDamageTaken
//   Dictionary<string, int> skillUsageCount
//   List<UpgradeRecord> upgradeHistory
// 方法：
//   RunTracker RecordKill() — 返回新实例
//   RunTracker RecordDamageDealt(float amount) — 返回新实例
//   RunTracker RecordDamageTaken(float amount) — 返回新实例
//   RunTracker RecordSkillUse(string skillId) — 返回新实例
//   RunTracker RecordUpgrade(string skillId, UpgradeType type) — 返回新实例
//   RunSnapshot GetSnapshot() — 返回不可变快照
// RunSnapshot 类：所有字段readonly，用于结算画面和自适应难度
// UpgradeRecord 类：skillId, UpgradeType, int waveIndex
```

**批次1 验收标准**:
- [ ] CombatSystem可执行完整的 技能释放→伤害→特效→死亡 流程
- [ ] BossController正确触发狂暴阶段
- [ ] SkillBar的不可变操作正确（Add/Remove/Upgrade返回新实例）
- [ ] SkillUpgrader的升级效果在SkillInstance的计算属性中正确体现
- [ ] RunTracker的快照数据与实际游戏行为一致

---

## 批次2: UI系统补全（5 个新文件）

**目标**: 实现所有游戏面板的UI逻辑，使用Unity Canvas + 占位色块渲染（无美术资源）。

**里程碑**: 游戏可通过UI完成完整流程：主菜单→模式选择→战斗→选卡→结算。

### 2.1 创建 `UI/SkillSelectPanel.cs` — 波次间歇选卡界面

**风险**: 中（需与CardSelectionManager和GameState紧密配合）

```csharp
// 职责：波次间歇时显示技能选择界面
// 显示内容：
//   - 最多3张新技能卡（显示：技能名、伤害、冷却、范围）
//   - 1个已有技能的3种升级方向
//   - 卡片边框颜色按tier：绿/蓝/金
// 占位渲染：用色块矩形+TextMesh文字
// 键盘操作：1-3选新技能，4-6选升级方向
// 流程：
//   1. CardSelectionManager.ShowSelection() 调用后，本面板激活
//   2. 监听键盘/触屏输入
//   3. 选择后通知CardSelectionManager
//   4. CardSelectionManager.OnSelectionComplete 触发后，面板隐藏
// 方法：
//   void Show(RewardOption reward)
//   void Hide()
// 事件：event Action<int> OnNewSkillSelected, event Action<int> OnUpgradeSelected
```

**依赖**: RewardOption, CardSelectionManager

### 2.2 创建 `UI/MainMenuPanel.cs` — 主菜单

**风险**: 低

```csharp
// 职责：游戏主菜单界面
// 按钮（占位：用色块+TextMesh）：
//   - "开始游戏" → GameManager.StartNewGame() → ModeSelect
//   - "每日推荐" → 显示今日随机技能组合（调用SkillPoolGenerator）
//   - "训练记录" → 显示TrainingRecordPanel
//   - "设置" → 修改体能等级/伤病/难度
// 逻辑：
//   - Awake时检查FitnessProfileRepository.Load()
//   - 首次启动（无存档）→ 自动进入OnboardingManager
//   - 非首次 → 显示主菜单
// 方法：
//   void Show(), void Hide()
//   void OnStartGameClicked()
//   void OnDailyClicked()
//   void OnRecordsClicked()
//   void OnSettingsClicked()
```

**依赖**: GameManager, OnboardingManager, DataPersistenceManager

### 2.3 创建 `UI/HUDController.cs` — 战斗HUD

**风险**: 中（需实时更新多个面板元素）

```csharp
// 职责：战斗中的实时信息显示
// 显示内容：
//   - 左上：玩家HP条（绿色→红色渐变，宽度=HP百分比）
//   - 左下：当前波次 "第 X / Y 波"
//   - 右上：当前关卡名称
//   - 底部中央：技能栏（N个方块，显示技能名+冷却倒计时）
//   - 右下：击杀数、得分
//   - 双人模式：两个HP条，分别标注P1/P2
// 占位渲染：色块+TextMesh
// 更新频率：每帧（LateUpdate）
// 监听：
//   - PlayerEntity.OnDamageTaken → 更新HP
//   - WaveManager.OnWaveStart → 更新波次
//   - RunTracker变更 → 更新击杀/得分
// 方法：
//   void Initialize(PlayerEntity[] players)
//   void UpdateSkillBar(SkillBar skillBar)
//   void Show(), void Hide()
```

**依赖**: PlayerEntity, SkillBar, WaveManager, RunTracker

### 2.4 创建 `UI/ResultPanel.cs` — 胜利/失败结算画面

**风险**: 低

```csharp
// 职责：游戏结束结算画面（胜利/失败共用）
// 显示内容：
//   - 通关/失败状态标题
//   - 总运动次数（从RunTracker）
//   - 各技能使用次数
//   - 估算卡路里消耗（调用CalorieEstimator）
//   - 击杀数、得分
//   - 关卡通关情况 "X / 3"
//   - "再来一局" 按钮 → GameManager.StartNewGame()
//   - "返回主菜单" 按钮 → GameManager.SetState(Menu)
// 逻辑：
//   - 显示时自动保存TrainingRecord
//   - 调用DataPersistenceManager.SaveTrainingRecord()
// 方法：
//   void Show(RunSnapshot snapshot, bool isVictory)
//   void Hide()
```

**依赖**: RunTracker, CalorieEstimator, DataPersistenceManager, GameManager

### 2.5 创建 `UI/PauseMenu.cs` — 暂停菜单

**风险**: 低

```csharp
// 职责：暂停状态下的菜单
// 按钮：
//   - "继续" → GameManager.SetState(Playing)
//   - "重新开始" → GameManager.StartNewGame()
//   - "退出到主菜单" → GameManager.SetState(Menu)
// 触发：
//   - ESC键
//   - VoiceCommand.Pause
//   - 屏幕角落暂停按钮（触屏）
// 方法：void Show(), void Hide()
```

**依赖**: GameManager

**批次2 验收标准**:
- [ ] 主菜单显示4个按钮，点击"开始游戏"进入模式选择
- [ ] 战斗HUD实时显示HP、波次、技能栏冷却
- [ ] 波次间歇显示选卡界面，选择后正确应用
- [ ] 游戏结束显示结算画面，数据正确保存
- [ ] 暂停菜单可通过ESC键触发

---

## 批次3: 现有文件修复 + 系统接入（4 个修改）

**目标**: 将批次1-2的新组件接入现有代码，修复所有断开的连接。

### 3.1 修改 `PlayerController.cs` — 接入 IInputProvider 接口

**修改内容**:
```csharp
// 当前：直接使用 Input.GetAxisRaw(hAxis)
// 改为：
//   private IInputProvider inputProvider;
//   public void SetInputProvider(IInputProvider provider)
//   HandleMovement() 改为调用 inputProvider.GetMovementDelta()
//   默认使用 KeyboardInputProvider
//   保留 MediaPipeInputProvider 作为后期替换
```

**风险**: 低

### 3.2 修改 `GameManager.cs` — 处理玩家死亡 + 接入新系统

**修改内容**:
```csharp
// 1. 监听 PlayerEntity.OnDeath → SetState(GameOver)
//    在 PlayerSpawner.SpawnPlayers() 中为每个玩家注册
// 2. 创建并初始化 CombatSystem, RunTracker, AdaptiveDifficulty
// 3. 将 PlayerController.OnSkillActivated 订阅到 CombatSystem.ExecuteSkill
// 4. 将 VoiceCommandHandler 纳入 InitializeSubManagers()
// 5. 处理 GameOver 状态 → 显示 ResultPanel
// 6. 处理 Paused 状态 → 显示 PauseMenu
```

**风险**: 中（状态管理需要仔细处理）

### 3.3 修改 `CardSelectionManager.cs` — 与 UI 面板集成

**修改内容**:
```csharp
// 1. ShowSelection() 中激活 SkillSelectPanel
// 2. 移除 Update() 中的键盘检测（交由 SkillSelectPanel 处理）
// 3. SkillSelectPanel 选择后回调 CardSelectionManager
```

**风险**: 低

### 3.4 修改 `SkillExecutor.cs` — 使用独立组件

**修改内容**:
```csharp
// 当前：内联创建AOE特效和伤害数字
// 改为：
//   ShowAOEEffect() → 调用 AOEEffect.Play()
//   ShowDamageNumber() → 调用 DamageNumber.Create()
//   ExecuteSkill() 改为接受 skillIndex 参数，不再自动选第一个
// 注意：此修改可能被 CombatSystem 替代，需确认是否保留 SkillExecutor
//       建议将 SkillExecutor 的逻辑迁移到 CombatSystem，SkillExecutor 保留为空壳或删除
```

**风险**: 低

**批次3 验收标准**:
- [ ] PlayerController 通过 IInputProvider 获取输入
- [ ] 玩家死亡触发 GameOver 状态并显示 ResultPanel
- [ ] 技能释放通过 CombatSystem 完整执行（不再有断开的连接）
- [ ] CardSelectionManager 与 SkillSelectPanel 正确交互
- [ ] 所有子系统（AdaptiveDifficulty, VoiceCommandHandler, DataPersistenceManager）都被正确初始化

---

## 批次4: 摄像头/教学/数据系统（12 个新文件 + 1 个编辑器脚本）

**目标**: 实现高级功能——动作检测、关卡主题、摄像头管理、新手引导教学、训练记录UI。

**里程碑**: 完整的可发布功能集（MediaPipe集成除外，需外部插件）。

### 4.1 创建 `Skills/ActionDetector.cs` — 骨骼动作检测

**风险**: 高（动作检测准确性需要大量测试）

```csharp
// 职责：根据骨骼数据判断是否完成特定动作
// 检测逻辑（基于关节角度变化）：
//   深蹲: 膝盖角度 ~170° → ~90° → ~170° = 1次
//   开合跳: 手臂身侧展开到头顶再回来 = 1次
//   高抬腿: 膝盖抬到髋部高度再放下 = 1次
//   俯卧撑: 身体从直立变为水平再回来 = 1次
//   波比跳: 下蹲→俯卧撑→跳跃的组合 = 1次
// 动作标准度评分(0-100%)：
//   基于关节角度与标准角度的偏差
//   影响伤害系数：actualDamage = baseDamage * (0.5 + 0.5 * score)
// 方法：
//   ActionDetectResult DetectAction(string actionType, SkeletonData skeleton)
// ActionDetectResult: bool Detected, float QualityScore, int RepCount
```

### 4.2 创建 `Skills/ActionRegistry.cs` — 动作规则注册

**风险**: 中

```csharp
// 职责：注册所有动作类型的检测规则
// 每个动作对应一组关节角度规则：
//   struct JointAngleRule {
//     string jointA, jointB, jointC  // 三个关节点
//     float targetAngle             // 目标角度
//     float threshold               // 允许偏差
//     float minDuration             // 持续时间
//   }
// 内置规则：
//   squat, jumping_jack, high_knees, pushup, burpee, ...
// 可通过JSON扩展（从Resources/Config/actions.json加载）
// 方法：
//   JointAngleRule[] GetRules(string actionType)
//   void RegisterRule(string actionType, JointAngleRule[] rules)
```

### 4.3 创建 `Level/LevelTheme.cs` — 关卡主题数据

**风险**: 低

```csharp
// 职责：定义关卡视觉主题
// 字段：
//   string ThemeName
//   Color BackgroundColor
//   Color GroundColor
//   Color GroundColorAlt
//   Color[] DecorationColors
// 三个预设主题（从levels.json的color字段解析）：
//   草地: 背景浅蓝 #87CEEB, 地面绿色 #4CAF50
//   沙漠: 背景橙色 #FFA726, 地面黄色 #FFC107
//   天空: 背景淡蓝 #B3E5FC, 地面白色 #E3F2FD
// 静态工厂：
//   static LevelTheme FromLevelDefinition(LevelDefinition def)
```

### 4.4 创建 `Level/LevelThemeApplier.cs` — 主题应用器

**风险**: 低

```csharp
// 职责：将主题应用到场景
// 方法：
//   void Apply(LevelTheme theme)
//   修改：
//     - Camera.backgroundColor = theme.BackgroundColor
//     - 已有地面瓦片的颜色更新
//   场景切换时平滑过渡颜色（Lerp, 0.5秒）
```

### 4.5 创建 `Camera/CameraManager.cs` — 前置摄像头管理

**风险**: 中（设备兼容性）

```csharp
// 职责：管理前置摄像头生命周期
// 方法：
//   void StartFrontCamera() — 启动640x480@30fps前置摄像头
//   void StopCamera()
//   Texture GetCameraTexture() — 返回当前帧
// 将画面渲染到UI上的RawImage小窗
// 注意：Unity WebCamTexture API
```

### 4.6 创建 `UI/CameraPreviewUI.cs` — 摄像头小窗

**风险**: 低

```csharp
// 职责：在游戏画面角落显示摄像头画面
// 位置：左上(P1) + 右上(P2)，大小=屏幕宽度15%
// 使用RawImage组件显示WebCamTexture
// 可选叠加骨骼线条
// 仅在Playing/Boss状态显示
```

### 4.7 创建 `UI/Onboarding/FitnessSurveyPanel.cs` — 体能问卷UI

**风险**: 低

```csharp
// 职责：显示3个体能问题
// 问题1: 体能等级 (3个按钮：久坐/偶尔/经常)
// 问题2: 伤病部位 (多选：膝盖/腰部/肩膀/手腕/无)
// 问题3: 年龄段 (3个按钮)
// 选择后构建FitnessProfile并通知OnboardingManager
```

### 4.8 创建 `Onboarding/MovementTutorial.cs` — 动作教学

**风险**: 中（需ActionDetector配合）

```csharp
// 职责：引导玩家练习3个基础动作
// 流程：
//   1. 显示动作名称和图示
//   2. 骨骼追踪实时标注关节角度
//   3. 玩家做动作 → ActionDetector检测 → 绿色勾号
//   4. 完成3次正确动作后进入下一个
// 动作顺序：开合跳 → 深蹲 → 高抬腿
// 使用SkeletonTracker获取数据
```

### 4.9 创建 `Onboarding/MoveTutorial.cs` — 移动教学

**风险**: 低

```csharp
// 职责：引导玩家练习身体移动控制角色
// 流程：
//   1. "向左走!" → 玩家身体左移 → 角色到达标记点
//   2. "向右走!" → 同上
//   3. "向前走!" → 身体前移
//   4. "向后走!" → 身体后移
// 前期键盘占位：WASD控制
```

### 4.10 创建 `Onboarding/PracticeBattle.cs` — 教学战斗

**风险**: 低

```csharp
// 职责：1波弱怪教学战斗
// 特点：
//   - 怪物不攻击（attackDamage=1）
//   - 屏幕上方显示"做5个深蹲!"
//   - 骨骼追踪实时反馈
//   - 击败所有弱怪后引导完成
```

### 4.11 创建 `UI/TrainingRecordPanel.cs` — 训练记录UI

**风险**: 低

```csharp
// 职责：显示历史训练记录
// 每条记录：日期、时长、关卡通关数、卡路里、得分
// 支持按日期排序
// 显示个人最佳：最快通关、最高得分
// 从DataPersistenceManager.LoadTrainingRecords()读取
```

### 4.12 创建 `Editor/BuildSettings.cs` — Android构建设置

**风险**: 中（Android设备碎片化）

```csharp
// 职责：Editor脚本配置Android构建
// 配置：
//   - 横屏方向 LandscapeLeft
//   - Scripting Backend: IL2CPP
//   - Target Architectures: ARM64
//   - 权限：CAMERA, RECORD_AUDIO, INTERNET
//   - 限制帧率30fps
//   - 降低阴影质量
// MenuItem: "FitRogue/Configure Android Build"
```

**批次4 验收标准**:
- [ ] ActionDetector能识别5种基本动作（深蹲/开合跳/高抬腿/俯卧撑/波比跳）
- [ ] 关卡切换时背景色正确变化
- [ ] 前置摄像头可启动并在小窗显示
- [ ] 新手引导完整流程：问卷→动作教学→移动教学→教学战斗
- [ ] 训练记录可保存和查看
- [ ] Android构建配置正确

---

## 风险总览

| 风险 | 严重度 | 批次 | 缓解措施 |
|------|--------|------|----------|
| Boss AI行为复杂度 | 高 | 1 | 先实现追踪+定时攻击，狂暴作为增强 |
| 动作检测准确性 | 高 | 4 | 设置宽松阈值，后期收紧 |
| UI与状态机耦合 | 中 | 2 | UI只负责渲染，逻辑留在Manager中 |
| GameManager状态管理 | 中 | 3 | 完善状态转换矩阵，防止非法跳转 |
| Android兼容性 | 中 | 4 | 先在Editor验证，最后适配 |
| 现有代码突变问题 | 低 | 3 | 新代码严格使用不可变模式 |

## 预计工作量

| 批次 | 新文件 | 修改文件 | 预估复杂度 |
|------|--------|----------|-----------|
| 批次1 | 8 | 0 | 中 |
| 批次2 | 5 | 0 | 中 |
| 批次3 | 0 | 4 | 中 |
| 批次4 | 12 | 0 | 高 |
| **合计** | **25** | **4** | |

## 执行建议

1. 严格按批次顺序执行，每批次完成后运行 `FitRogue → Bootstrap Scene` 验证
2. 批次1完成后，确保核心战斗管线可用键盘完整操作
3. 批次2完成后，确保UI面板可正常切换
4. 批次3完成后，确保所有系统正确连接
5. 批次4完成后，进行端到端流程测试
6. 每个批次结束时提交一次 commit
