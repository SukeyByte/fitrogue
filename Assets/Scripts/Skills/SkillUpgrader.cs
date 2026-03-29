using FitRogue.Player;
using FitRogue.Roguelike;

namespace FitRogue.Skills
{
    public static class SkillUpgrader
    {
        private const int MaxLevel = 3;

        public static SkillInstance Upgrade(SkillInstance skill, UpgradeType type)
        {
            if (skill.level >= MaxLevel)
                throw new System.InvalidOperationException($"Skill {skill.skillId} is already at max level {MaxLevel}");

            var newSkill = new SkillInstance
            {
                skillId = skill.skillId,
                level = skill.level + 1,
                currentCooldown = skill.currentCooldown,
                damageBonus = skill.damageBonus,
                cooldownBonus = skill.cooldownBonus,
                rangeBonus = skill.rangeBonus
            };

            switch (type)
            {
                case UpgradeType.Damage:
                    newSkill.damageBonus = skill.damageBonus + 0.3f;
                    break;
                case UpgradeType.Cooldown:
                    newSkill.cooldownBonus = skill.cooldownBonus + 0.2f;
                    break;
                case UpgradeType.Range:
                    newSkill.rangeBonus = skill.rangeBonus + 0.2f;
                    break;
            }

            return newSkill;
        }
    }
}
