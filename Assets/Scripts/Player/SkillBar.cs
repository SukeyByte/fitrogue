using System;
using System.Collections.Generic;
using FitRogue.Roguelike;
using FitRogue.Skills;

namespace FitRogue.Player
{
    public class SkillBar
    {
        private readonly List<SkillInstance> skills;
        private readonly int maxSlots;

        private SkillBar(List<SkillInstance> skills, int maxSlots)
        {
            this.skills = skills;
            this.maxSlots = maxSlots;
        }

        public static SkillBar Create(int maxSlots)
        {
            return new SkillBar(new List<SkillInstance>(), maxSlots);
        }

        public SkillBar AddSkill(SkillInstance skill)
        {
            if (skills.Count >= maxSlots)
                throw new InvalidOperationException($"SkillBar is full ({maxSlots}/{maxSlots})");

            var newSkills = new List<SkillInstance>(skills) { skill };
            return new SkillBar(newSkills, maxSlots);
        }

        public SkillBar RemoveSkill(int index)
        {
            if (index < 0 || index >= skills.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            var newSkills = new List<SkillInstance>(skills);
            newSkills.RemoveAt(index);
            return new SkillBar(newSkills, maxSlots);
        }

        public SkillBar UpgradeSkill(int index, UpgradeType type)
        {
            if (index < 0 || index >= skills.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            var newSkills = new List<SkillInstance>(skills);
            var original = newSkills[index];
            var upgraded = SkillUpgrader.Upgrade(original, type);
            newSkills[index] = upgraded;
            return new SkillBar(newSkills, maxSlots);
        }

        public SkillInstance GetSkill(int index)
        {
            if (index < 0 || index >= skills.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return skills[index];
        }

        public void TickAllCooldowns(float deltaTime)
        {
            foreach (var skill in skills)
            {
                if (skill.currentCooldown > 0)
                    skill.currentCooldown -= deltaTime;
            }
        }

        public IReadOnlyList<SkillInstance> Skills => skills.AsReadOnly();
        public bool IsFull => skills.Count >= maxSlots;
        public int Count => skills.Count;
        public int MaxSlots => maxSlots;
    }
}
