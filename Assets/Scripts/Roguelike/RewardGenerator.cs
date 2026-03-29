using System.Collections.Generic;
using UnityEngine;
using FitRogue.Core;
using FitRogue.Data;
using FitRogue.Player;

namespace FitRogue.Roguelike
{
    public enum UpgradeType
    {
        Damage,
        Cooldown,
        Range
    }

    public class RewardOption
    {
        public List<SkillDefinition> newSkillChoices = new List<SkillDefinition>();
        public List<SkillUpgradeOption> upgradeOptions = new List<SkillUpgradeOption>();
    }

    public class SkillUpgradeOption
    {
        public SkillInstance skill;
        public UpgradeType upgradeType;
        public string description;
    }

    public class RewardGenerator
    {
        private System.Random rng = new System.Random();

        public RewardOption Generate(SkillPool pool, List<SkillInstance> currentSkills, int waveIndex)
        {
            var reward = new RewardOption();

            // 生成新技能选项（最多3个）
            var ownedIds = currentSkills.ConvertAll(s => s.skillId);
            var unowned = pool.GetUnownedSkills(ownedIds);

            int maxSlots = GameManager.Instance.GetSkillSlots();
            bool hasEmptySlots = currentSkills.Count < maxSlots;

            if (hasEmptySlots && unowned.Count > 0)
            {
                ShuffleList(unowned);
                int count = Mathf.Min(3, unowned.Count);
                for (int i = 0; i < count; i++)
                {
                    reward.newSkillChoices.Add(unowned[i]);
                }
            }

            // 生成升级选项（从已有技能中选一个，提供升级方向）
            if (currentSkills.Count > 0)
            {
                var upgradeable = currentSkills.FindAll(s => s.level < 3);
                if (upgradeable.Count > 0)
                {
                    int idx = rng.Next(upgradeable.Count);
                    var skill = upgradeable[idx];

                    reward.upgradeOptions.Add(new SkillUpgradeOption
                    {
                        skill = skill,
                        upgradeType = UpgradeType.Damage,
                        description = $"{skill.Definition.name} 伤害+30%"
                    });
                    reward.upgradeOptions.Add(new SkillUpgradeOption
                    {
                        skill = skill,
                        upgradeType = UpgradeType.Cooldown,
                        description = $"{skill.Definition.name} 冷却-20%"
                    });
                    reward.upgradeOptions.Add(new SkillUpgradeOption
                    {
                        skill = skill,
                        upgradeType = UpgradeType.Range,
                        description = $"{skill.Definition.name} 范围+20%"
                    });
                }
            }

            return reward;
        }

        private void ShuffleList<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}
