using UnityEngine;
using FitRogue;

namespace FitRogue.Combat
{
    /// <summary>
    /// Projectile that flies toward enemies, deals damage on impact,
    /// and optionally explodes in an AOE radius.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        private float damage;
        private float speed;
        private float aoeRadius;
        private SkillTier tier;
        private GameObject owner;
        private Rigidbody2D rb;
        private CircleCollider2D col;
        private SpriteRenderer spriteRenderer;
        private float lifetime = 3f;
        private float elapsed;
        private Vector2 direction;
        private bool initialized;

        // Callbacks for stat tracking
        public System.Action<float> OnDamageDealt;
        public System.Action OnEnemyKilled;

        public void Initialize(float damage, float speed, Vector2 direction, float aoeRadius,
            SkillTier tier, GameObject owner)
        {
            this.damage = damage;
            this.speed = speed;
            this.direction = direction.normalized;
            this.aoeRadius = aoeRadius;
            this.tier = tier;
            this.owner = owner;
            this.elapsed = 0f;
            this.initialized = true;

            // Setup components if not already done
            SetupComponents();
            CreateVisual(tier);
        }

        private void SetupComponents()
        {
            // Rigidbody
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.bodyType = RigidbodyType2D.Dynamic;

            // Collider (trigger)
            col = GetComponent<CircleCollider2D>();
            if (col == null)
            {
                col = gameObject.AddComponent<CircleCollider2D>();
            }
            col.radius = 0.25f;
            col.isTrigger = true;

            // Layer
            gameObject.layer = 10; // Projectile layer

            // Sprite
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
            spriteRenderer.sortingOrder = 3;

            // Set velocity
            rb.velocity = direction * speed;
        }

        private void CreateVisual(SkillTier skillTier)
        {
            Color mainColor;
            switch (skillTier)
            {
                case SkillTier.Warmup: mainColor = new Color(0.2f, 1f, 0.5f); break;
                case SkillTier.Standard: mainColor = new Color(0.3f, 0.7f, 1f); break;
                case SkillTier.Ultimate: mainColor = new Color(1f, 0.9f, 0.2f); break;
                default: mainColor = Color.white; break;
            }

            // Create 8x8 glowing projectile sprite
            int size = 8;
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            int cx = size / 2, cy = size / 2;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    if (dist <= 2f)
                        pixels[y * size + x] = Color.white;
                    else if (dist <= 3.5f)
                        pixels[y * size + x] = mainColor;
                    else
                        pixels[y * size + x] = Color.clear;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 8);
            spriteRenderer.sprite = sprite;
        }

        private void Update()
        {
            if (!initialized) return;

            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            // Spawn trail particle
            SpawnTrailParticle();
        }

        private void SpawnTrailParticle()
        {
            var trailObj = new GameObject("Trail");
            trailObj.transform.position = transform.position;
            trailObj.AddComponent<TrailParticle>().Initialize(GetTierColor(tier));
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!initialized) return;

            // Only hit enemies (layer 9)
            if (other.gameObject.layer != 9) return;
            // Don't hit owner
            if (other.gameObject == owner) return;

            var enemy = other.GetComponent<EnemyController>();
            if (enemy == null) return;

            // Deal direct damage
            enemy.TakeDamage(damage);
            OnDamageDealt?.Invoke(damage);
            DamageNumber.Create(enemy.transform.position, damage, 1);

            // Check if killed
            if (enemy.currentHp <= 0)
                OnEnemyKilled?.Invoke();

            // AOE explosion
            if (aoeRadius > 0.5f)
            {
                ExplodeAOE(enemy.transform.position);
            }

            // Impact effect
            ImpactEffect.Create(transform.position, tier, aoeRadius > 0.5f ? aoeRadius : 0f);

            // Destroy projectile
            Destroy(gameObject);
        }

        private void ExplodeAOE(Vector3 center)
        {
            // Show AOE visual
            AOEEffect.Create(center, aoeRadius, tier);

            // Damage all enemies in AOE radius
            var hits = Physics2D.OverlapCircleAll(center, aoeRadius);
            int aoeHitCount = 0;
            foreach (var hit in hits)
            {
                if (hit.gameObject == owner) continue;
                var enemy = hit.GetComponent<EnemyController>();
                if (enemy != null && enemy.currentHp > 0)
                {
                    enemy.TakeDamage(damage * 0.5f); // 50% damage to nearby enemies
                    aoeHitCount++;
                    OnDamageDealt?.Invoke(damage * 0.5f);
                    if (enemy.currentHp <= 0)
                        OnEnemyKilled?.Invoke();
                }
            }
        }

        private Color GetTierColor(SkillTier skillTier)
        {
            switch (skillTier)
            {
                case SkillTier.Warmup: return new Color(0.2f, 1f, 0.5f);
                case SkillTier.Standard: return new Color(0.3f, 0.7f, 1f);
                case SkillTier.Ultimate: return new Color(1f, 0.9f, 0.2f);
                default: return Color.white;
            }
        }

        public static GameObject Create(float damage, float speed, Vector2 direction, float aoeRadius,
            SkillTier tier, Vector3 position, GameObject owner)
        {
            var obj = new GameObject("Projectile");
            obj.transform.position = position;
            var projectile = obj.AddComponent<Projectile>();
            projectile.Initialize(damage, speed, direction, aoeRadius, tier, owner);
            return obj;
        }
    }
}
