using UnityEngine;
using FitRogue;

namespace FitRogue.Combat
{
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
        private float pulsePhase;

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
            this.pulsePhase = 0f;
            this.initialized = true;

            SetupComponents();
            CreateVisual(tier);
        }

        private void SetupComponents()
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.bodyType = RigidbodyType2D.Dynamic;

            col = GetComponent<CircleCollider2D>();
            if (col == null) col = gameObject.AddComponent<CircleCollider2D>();
            col.radius = 0.25f;
            col.isTrigger = true;

            gameObject.layer = 10;

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = 3;

            rb.velocity = direction * speed;
        }

        private void CreateVisual(SkillTier skillTier)
        {
            Color mainColor, glowColor;
            int pixelSize;
            float colliderRadius;

            switch (skillTier)
            {
                case SkillTier.Warmup:
                    mainColor = new Color(0.2f, 1f, 0.5f);
                    glowColor = new Color(0.6f, 1f, 0.8f);
                    pixelSize = 8;
                    colliderRadius = 0.2f;
                    break;
                case SkillTier.Standard:
                    mainColor = new Color(0.3f, 0.7f, 1f);
                    glowColor = new Color(0.6f, 0.9f, 1f);
                    pixelSize = 12;
                    colliderRadius = 0.25f;
                    break;
                case SkillTier.Ultimate:
                    mainColor = new Color(1f, 0.9f, 0.2f);
                    glowColor = new Color(1f, 1f, 0.6f);
                    pixelSize = 16;
                    colliderRadius = 0.3f;
                    break;
                default:
                    mainColor = Color.white;
                    glowColor = Color.gray;
                    pixelSize = 8;
                    colliderRadius = 0.25f;
                    break;
            }

            col.radius = colliderRadius;

            var texture = new Texture2D(pixelSize, pixelSize);
            var pixels = new Color32[pixelSize * pixelSize];
            int cx = pixelSize / 2, cy = pixelSize / 2;

            for (int y = 0; y < pixelSize; y++)
            {
                for (int x = 0; x < pixelSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    float normalizedDist = dist / (pixelSize * 0.5f);

                    if (normalizedDist <= 0.2f)
                        pixels[y * pixelSize + x] = Color.white;
                    else if (normalizedDist <= 0.5f)
                        pixels[y * pixelSize + x] = mainColor;
                    else if (normalizedDist <= 0.8f)
                        pixels[y * pixelSize + x] = glowColor;
                    else if (normalizedDist <= 1.0f)
                    pixels[y * pixelSize + x] = new Color(mainColor.r, mainColor.g, mainColor.b, 0.3f);
                    else
                        pixels[y * pixelSize + x] = Color.clear;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            spriteRenderer.sprite = Sprite.Create(texture,
                new Rect(0, 0, pixelSize, pixelSize),
                new Vector2(0.5f, 0.5f), pixelSize);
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

            // Ultimate projectiles pulse/glow
            if (tier == SkillTier.Ultimate)
            {
                pulsePhase += Time.deltaTime * 8f;
                float pulse = 1f + Mathf.Sin(pulsePhase) * 0.15f;
                transform.localScale = new Vector3(pulse, pulse, 1f);
            }

            SpawnTrailParticle();
        }

        private void SpawnTrailParticle()
        {
            var trailObj = new GameObject("Trail");
            trailObj.transform.position = transform.position;
            trailObj.AddComponent<TrailParticle>().Initialize(tier);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!initialized) return;
            if (other.gameObject.layer != 9) return;
            if (other.gameObject == owner) return;

            var enemy = other.GetComponent<EnemyController>();
            if (enemy == null) return;

            // Play impact sound
            AudioManager.PlayImpact(tier);

            enemy.TakeDamage(damage);
            OnDamageDealt?.Invoke(damage);
            DamageNumber.Create(enemy.transform.position, damage, 1);

            if (enemy.currentHp <= 0)
            {
                AudioManager.PlayKill();
                OnEnemyKilled?.Invoke();
            }

            if (aoeRadius > 0.5f)
                ExplodeAOE(enemy.transform.position);

            ImpactEffect.Create(transform.position, tier, aoeRadius > 0.5f ? aoeRadius : 0f);

            Destroy(gameObject);
        }

        private void ExplodeAOE(Vector3 center)
        {
            AOEEffect.Create(center, aoeRadius, tier);

            var hits = Physics2D.OverlapCircleAll(center, aoeRadius);
            foreach (var hit in hits)
            {
                if (hit.gameObject == owner) continue;
                var enemy = hit.GetComponent<EnemyController>();
                if (enemy != null && enemy.currentHp > 0)
                {
                    enemy.TakeDamage(damage * 0.5f);
                    OnDamageDealt?.Invoke(damage * 0.5f);
                    if (enemy.currentHp <= 0)
                        OnEnemyKilled?.Invoke();
                }
            }
        }

        public static GameObject Create(float damage, float speed, Vector2 direction, float aoeRadius,
            SkillTier tier, Vector3 position, GameObject owner)
        {
            var obj = new GameObject("Projectile");
            obj.transform.position = position;
            var projectile = obj.AddComponent<Projectile>();
            projectile.Initialize(damage, speed, direction, aoeRadius, tier, owner);

            // Play cast sound
            AudioManager.PlayCast(tier);

            return obj;
        }
    }
}
