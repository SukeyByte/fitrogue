using UnityEngine;
using System.Collections.Generic;
using FitRogue.Core;
using FitRogue.Data;

namespace FitRogue.Player
{
    public class PlayerEntity : MonoBehaviour
    {
        public int playerIndex = 1;
        public float currentHp;
        public float maxHp;
        public int score;
        public bool isAlive = true;
        public List<SkillInstance> skills = new List<SkillInstance>();

        public System.Action<PlayerEntity> OnDeath;
        public System.Action<PlayerEntity, float> OnDamageTaken;

        public void Initialize(int index, GameMode mode)
        {
            playerIndex = index;
            var multipliers = GameManager.Instance.GetCurrentMultipliers();
            var config = ConfigManager.Instance.PlayerConfig;
            maxHp = config.baseHp * multipliers.playerHpMultiplier;
            currentHp = maxHp;
            score = 0;
            isAlive = true;
        }

        public void TakeDamage(float amount)
        {
            if (!isAlive) return;
            currentHp -= amount;
            OnDamageTaken?.Invoke(this, amount);
            if (currentHp <= 0)
            {
                currentHp = 0;
                isAlive = false;
                OnDeath?.Invoke(this);
            }
        }

        public void AddScore(int points)
        {
            score += points;
        }
    }

    [System.Serializable]
    public class SkillInstance
    {
        public string skillId;
        public int level = 1;
        public float currentCooldown;
        public float damageBonus;
        public float cooldownBonus;
        public float rangeBonus;

        public SkillDefinition Definition
        {
            get { return ConfigManager.Instance?.GetSkill(skillId); }
        }

        public float ActualDamage
        {
            get { return Definition.baseDamage * (1f + 0.3f * (level - 1)) * (1f + damageBonus); }
        }

        public float ActualCooldown
        {
            get
            {
                var mult = GameManager.Instance.GetCurrentMultipliers().cooldownMultiplier;
                return Definition.cooldown * (1f - 0.2f * (level - 1)) * (1f - cooldownBonus) * mult;
            }
        }

        public float ActualRange
        {
            get { return Definition.aoeRadius * (1f + 0.2f * (level - 1)) * (1f + rangeBonus); }
        }
    }
}
