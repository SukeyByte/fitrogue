using UnityEngine;
using System.Collections.Generic;
using FitRogue.Player;
using FitRogue.Roguelike;

namespace FitRogue.Combat
{
    public class CombatSystem : MonoBehaviour
    {
        public System.Action<int> OnEnemiesKilled;

        private RunTracker runTracker;

        public void Initialize(RunTracker tracker)
        {
            runTracker = tracker;
        }

        public void RecordDamageTaken(float amount)
        {
            if (runTracker != null)
                runTracker = runTracker.RecordDamageTaken(amount);
        }

        public RunSnapshot GetSnapshot()
        {
            return runTracker?.GetSnapshot();
        }

        public void ExecuteSkill(PlayerController player, int skillIndex)
        {
            var entity = player.GetComponent<PlayerEntity>();
            if (entity == null || !entity.isAlive) return;
            if (skillIndex < 0 || skillIndex >= entity.skills.Count) return;

            var skill = entity.skills[skillIndex];
            if (skill.currentCooldown > 0) return;

            var definition = skill.Definition;
            if (definition == null) return;

            float radius = skill.ActualRange;
            float damage = skill.ActualDamage;

            // Detect enemies in range
            var hits = Physics2D.OverlapCircleAll(player.transform.position, radius);
            var hitEnemies = new List<EnemyController>();
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<EnemyController>();
                if (enemy != null)
                {
                    hitEnemies.Add(enemy);
                }
            }

            // Apply damage to each enemy
            int killedCount = 0;
            foreach (var enemy in hitEnemies)
            {
                enemy.TakeDamage(damage);

                // Show damage number at enemy position
                DamageNumber.Create(enemy.transform.position, damage, hitEnemies.Count > 1 ? hitEnemies.Count : 1);

                if (runTracker != null)
                {
                    runTracker = runTracker.RecordDamageDealt(damage);
                }
            }

            // Count killed enemies (those that will be destroyed)
            // We check currentHp since TakeDamage applies immediately
            foreach (var enemy in hitEnemies)
            {
                if (enemy.currentHp <= 0)
                {
                    killedCount++;
                }
            }

            // Show AOE effect at player position
            AOEEffect.Create(player.transform.position, radius, definition.tier);

            // Set cooldown
            skill.currentCooldown = skill.ActualCooldown;

            // Track skill usage
            if (runTracker != null)
            {
                runTracker = runTracker.RecordSkillUse(skill.skillId);
                for (int i = 0; i < killedCount; i++)
                {
                    runTracker = runTracker.RecordKill();
                }
            }

            // Add score
            entity.AddScore(hitEnemies.Count * 10);

            // Notify killed count
            if (killedCount > 0)
            {
                OnEnemiesKilled?.Invoke(killedCount);
            }
        }
    }
}
