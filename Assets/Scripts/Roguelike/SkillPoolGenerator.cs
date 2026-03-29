using System.Collections.Generic;
using UnityEngine;
using FitRogue.Core;
using FitRogue.Data;

namespace FitRogue.Roguelike
{
    public class SkillPoolGenerator
    {
        private System.Random rng;

        public SkillPoolGenerator(int? seed = null)
        {
            rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
        }

        public SkillPool Generate(InjuryZone[] injuries = null)
        {
            var skills = ConfigManager.Instance.Skills;
            var pool = new SkillPool();

            var injurySet = new HashSet<InjuryZone>(injuries ?? new InjuryZone[0]);

            // 从每个池子中随机选取
            pool.warmupSkills = PickRandom(skills.warmupPool, 3, injurySet);
            pool.standardSkills = PickRandom(skills.standardPool, 3, injurySet);
            pool.ultimateSkills = PickRandom(skills.ultimatePool, 1, injurySet);

            return pool;
        }

        private List<SkillDefinition> PickRandom(List<SkillDefinition> source, int count, HashSet<InjuryZone> injuries)
        {
            var filtered = source.FindAll(s =>
            {
                foreach (var injury in s.excludedInjuries)
                {
                    if (injuries.Contains(injury)) return false;
                }
                return true;
            });

            // Fisher-Yates shuffle
            for (int i = filtered.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var temp = filtered[i];
                filtered[i] = filtered[j];
                filtered[j] = temp;
            }

            var result = new List<SkillDefinition>();
            for (int i = 0; i < Mathf.Min(count, filtered.Count); i++)
            {
                result.Add(filtered[i]);
            }
            return result;
        }
    }

    public class SkillPool
    {
        public List<SkillDefinition> warmupSkills = new List<SkillDefinition>();
        public List<SkillDefinition> standardSkills = new List<SkillDefinition>();
        public List<SkillDefinition> ultimateSkills = new List<SkillDefinition>();

        public List<SkillDefinition> GetAllSkills()
        {
            var all = new List<SkillDefinition>();
            all.AddRange(warmupSkills);
            all.AddRange(standardSkills);
            all.AddRange(ultimateSkills);
            return all;
        }

        public List<SkillDefinition> GetUnownedSkills(List<string> ownedSkillIds)
        {
            var owned = new HashSet<string>(ownedSkillIds);
            var result = new List<SkillDefinition>();
            foreach (var skill in GetAllSkills())
            {
                if (!owned.Contains(skill.id))
                    result.Add(skill);
            }
            return result;
        }
    }
}
