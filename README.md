# FitRogueLike

双人/单人健身肉鸽手机游戏 - Unity + C#，像素风格，配置文件驱动。

## 前置条件

1. 安装 Unity Hub
2. 安装 Unity 2022.3 LTS
3. 安装时勾选 Android Build Support

## 初始化步骤

1. Unity Hub → Open → 选择本项目根目录
2. Unity 会自动导入项目
3. 菜单栏点击 **FitRogue → Bootstrap Scene**
4. 场景自动生成完毕，可以开始开发

## 开发说明

- 所有数值配置在 `Assets/Resources/Config/` 下的 JSON 文件中
- 修改配置不需要改代码，改 JSON 即可
- 前期用键盘输入测试（WASD / 方向键），后期接入骨骼捕捉

## 项目结构

```
Assets/
  Config/          → JSON 配置文件（已被 Resources/Config 替代）
  Prefabs/         → 预制体
  Resources/
    Config/        → JSON 配置（Resources.Load 加载）
    Skills/        → 技能资源
    Enemies/       → 怪物资源
    Levels/        → 关卡资源
    UI/            → UI 资源
  Scenes/          → Unity 场景
  Scripts/
    Core/          → GameManager, ConfigManager 等核心系统
    Data/          → JSON 数据模型类
    Player/        → 玩家控制和状态
    Camera/        → 摄像头和骨骼追踪
    Combat/        → 战斗系统
    Skills/        → 技能系统
    Level/         → 关卡系统
    Roguelike/     → 肉鸽随机系统
    UI/            → UI 面板
    Onboarding/    → 新手引导
    Editor/        → 编辑器工具脚本
```

## 游戏流程

1. 主菜单 → 选择单人/双人模式
2. 草地关 (5波小怪 + Boss) → 沙漠关 → 天空关
3. 每波结束后选择技能/升级
4. 全部通关显示结算画面

## 技术栈

- Unity 2022.3 LTS (2D)
- C# + JsonUtility
- MediaPipe Unity Plugin (Phase 6)
- 目标平台: Android
