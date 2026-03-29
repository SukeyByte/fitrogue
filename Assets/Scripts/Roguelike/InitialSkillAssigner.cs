using UnityEngine;
using FitRogue.Core;
using FitRogue.Player;

namespace FitRogue.Roguelike
{
    public class InitialSkillAssigner
    {
        public SkillBar CreateInitialSkillBar(SkillPool pool, GameMode mode)
        {
            int maxSlots = GameManager.Instance.GetSkillSlots();
            var bar = SkillBar.Create(maxSlots);

            int count = mode == GameMode.SinglePlayer ? 2 : 1;
            int warmupCount = Mathf.Min(count, pool.warmupSkills.Count);

            for (int i = 0; i < warmupCount; i++)
            {
                bar = bar.AddSkill(new SkillInstance
                {
                    skillId = pool.warmupSkills[i].id,
                    level = 1
                });
            }

            return bar;
        }
    }
}
