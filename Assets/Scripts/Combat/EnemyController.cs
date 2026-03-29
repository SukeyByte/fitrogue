using UnityEngine;
using FitRogue.Core;
using FitRogue.Data;
using FitRogue.Player;

namespace FitRogue.Combat
{
    public class EnemyController : MonoBehaviour
    {
        public string enemyId;
        public float currentHp;
        public float maxHp;
        public float moveSpeed;
        public float attackDamage;
        public float attackInterval;
        public bool isBoss;

        private Transform target;
        private float attackTimer;
        private SpriteRenderer spriteRenderer;
        private bool isDead = false;

        public System.Action<EnemyController> OnDeath;

        private void Awake()
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        public void Initialize(string id, EnemyDefinition def, float hpMultiplier, float speedMultiplier)
        {
            enemyId = id;
            maxHp = def.baseHp * hpMultiplier;
            currentHp = maxHp;
            moveSpeed = def.moveSpeed * speedMultiplier;
            attackDamage = def.attackDamage;
            attackInterval = def.attackInterval;
            isBoss = def.isBoss;
            CreatePlaceholderSprite(def);
        }

        private void CreatePlaceholderSprite(EnemyDefinition def)
        {
            int size = isBoss ? 48 : 24;
            Color color;
            ColorUtility.TryParseHtmlString("#FF4444", out color);
            if (def.spawnLevels.Contains("desert"))
                ColorUtility.TryParseHtmlString("#FF8800", out color);
            else if (def.spawnLevels.Contains("sky"))
                ColorUtility.TryParseHtmlString("#8844FF", out color);

            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            spriteRenderer.sprite = sprite;
        }

        private void Update()
        {
            if (isDead) return;
            FindNearestPlayer();
            if (target == null) return;

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > 1f)
            {
                MoveTowardTarget();
            }
            else
            {
                AttackTarget();
            }
        }

        private void FindNearestPlayer()
        {
            var players = FindObjectsOfType<PlayerEntity>();
            float minDist = float.MaxValue;
            foreach (var p in players)
            {
                if (!p.isAlive) continue;
                float dist = Vector3.Distance(transform.position, p.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    target = p.transform;
                }
            }
        }

        private void MoveTowardTarget()
        {
            var direction = (target.position - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        private void AttackTarget()
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                var entity = target.GetComponent<PlayerEntity>();
                if (entity != null && entity.isAlive)
                {
                    entity.TakeDamage(attackDamage);
                }
                attackTimer = attackInterval;
            }
        }

        public void TakeDamage(float amount)
        {
            if (isDead) return;
            currentHp -= amount;
            if (currentHp <= 0)
            {
                isDead = true;
                OnDeath?.Invoke(this);
                Destroy(gameObject);
            }
        }
    }
}
