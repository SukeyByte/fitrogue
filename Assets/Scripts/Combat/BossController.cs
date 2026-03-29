using UnityEngine;
using FitRogue.Core;
using FitRogue.Data;

namespace FitRogue.Combat
{
    public class BossController : MonoBehaviour
    {
        private EnemyController enemyController;
        private float attackTimer;
        private bool isEnraged;
        private float originalMoveSpeed;
        private float originalAttackDamage;
        private float originalAttackInterval;
        private SpriteRenderer spriteRenderer;
        private float pulseTimer;

        public void Initialize(EnemyController controller)
        {
            enemyController = controller;
            attackTimer = controller.attackInterval;
            originalMoveSpeed = controller.moveSpeed;
            originalAttackDamage = controller.attackDamage;
            originalAttackInterval = controller.attackInterval;
            spriteRenderer = controller.GetComponent<SpriteRenderer>();

            // Set boss state
            GameManager.Instance.SetState(GameState.Boss);
        }

        private void Update()
        {
            if (enemyController == null || !enemyController.isActiveAndEnabled) return;

            CheckEnragePhase();
            HandleAreaAttack();
            HandleEnragePulse();
        }

        private void CheckEnragePhase()
        {
            if (isEnraged) return;

            float hpPercent = enemyController.currentHp / enemyController.maxHp;
            if (hpPercent < 0.5f)
            {
                isEnraged = true;
                enemyController.moveSpeed = originalMoveSpeed * 1.5f;
                enemyController.attackDamage = originalAttackDamage * 1.3f;
                enemyController.attackInterval = originalAttackInterval * 0.7f;
                Debug.Log("[BossController] Enrage phase activated!");
            }
        }

        private void HandleAreaAttack()
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                float range = originalAttackDamage * 2f; // 2x normal range
                float damage = enemyController.attackDamage;

                var hits = Physics2D.OverlapCircleAll(transform.position, range);
                foreach (var hit in hits)
                {
                    var player = hit.GetComponent<Player.PlayerEntity>();
                    if (player != null && player.isAlive)
                    {
                        player.TakeDamage(damage);
                    }
                }

                // Show AOE effect
                AOEEffect.Create(transform.position, range, SkillTier.Ultimate);

                attackTimer = enemyController.attackInterval;
            }
        }

        private void HandleEnragePulse()
        {
            if (!isEnraged || spriteRenderer == null) return;

            pulseTimer += Time.deltaTime * 4f;
            float pulse = Mathf.Abs(Mathf.Sin(pulseTimer));
            var color = spriteRenderer.color;
            color.r = Mathf.Lerp(0.8f, 1f, pulse);
            color.g = Mathf.Lerp(0f, 0.3f, pulse);
            color.b = Mathf.Lerp(0f, 0.3f, pulse);
            spriteRenderer.color = color;
        }
    }
}
