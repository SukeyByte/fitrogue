using UnityEngine;
using System.Collections.Generic;
using FitRogue.Player;
using FitRogue.Roguelike;
using FitRogue.Data;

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

            float damage = skill.ActualDamage;
            float aoeRadius = skill.ActualRange;
            float projectileSpeed = 12f;
            int projectileCount = GetProjectileCount(definition.tier);

            // Find aim direction: toward nearest enemy, or facing direction
            Vector2 aimDir = GetAimDirection(player);

            // Spawn projectiles
            for (int i = 0; i < projectileCount; i++)
            {
                float spreadAngle = 0f;
                if (projectileCount > 1)
                {
                    float totalSpread = 30f; // degrees
                    float anglePer = totalSpread / (projectileCount - 1);
                    spreadAngle = -totalSpread / 2f + anglePer * i;
                }

                Vector2 dir = Quaternion.Euler(0, 0, spreadAngle) * aimDir;
                Vector3 spawnPos = player.transform.position + (Vector3)(dir * 0.5f);

                var projectileObj = Projectile.Create(
                    damage, projectileSpeed, dir, aoeRadius,
                    definition.tier, spawnPos, player.gameObject);

                var projectile = projectileObj.GetComponent<Projectile>();
                projectile.OnDamageDealt += (dmg) =>
                {
                    if (runTracker != null)
                        runTracker = runTracker.RecordDamageDealt(dmg);
                };
                projectile.OnEnemyKilled += () =>
                {
                    if (runTracker != null)
                        runTracker = runTracker.RecordKill();
                    entity.AddScore(10);
                    OnEnemiesKilled?.Invoke(1);
                };
            }

            // Track skill usage
            if (runTracker != null)
                runTracker = runTracker.RecordSkillUse(skill.skillId);

            // Set cooldown
            skill.currentCooldown = skill.ActualCooldown;
        }

        private int GetProjectileCount(SkillTier tier)
        {
            switch (tier)
            {
                case SkillTier.Warmup: return 1;
                case SkillTier.Standard: return 2;
                case SkillTier.Ultimate: return 3;
                case SkillTier.Passive: return 1;
                default: return 1;
            }
        }

        private Vector2 GetAimDirection(PlayerController player)
        {
            // Find nearest enemy
            var enemies = FindObjectsOfType<EnemyController>();
            float minDist = float.MaxValue;
            Vector2 nearestDir = player.FacingDirection;

            foreach (var enemy in enemies)
            {
                if (enemy.currentHp <= 0) continue;
                float dist = Vector2.Distance(player.transform.position, enemy.transform.position);
                if (dist < minDist && dist < 20f) // max targeting range
                {
                    minDist = dist;
                    nearestDir = (enemy.transform.position - player.transform.position).normalized;
                }
            }

            return nearestDir.sqrMagnitude > 0.01f ? nearestDir : player.FacingDirection;
        }
    }
}
