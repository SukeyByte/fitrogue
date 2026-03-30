using UnityEngine;
using FitRogue;

namespace FitRogue.Combat
{
    /// <summary>
    /// Particle burst on projectile hit: expanding ring + scattered particles.
    /// </summary>
    public class ImpactEffect : MonoBehaviour
    {
        private float duration = 0.4f;
        private float elapsed;
        private float maxRadius;
        private SpriteRenderer ringRenderer;
        private SkillTier tier;
        private Color effectColor;
        private bool hasAOE;

        public void Play(Vector3 position, SkillTier skillTier, float aoeRadius)
        {
            transform.position = position;
            tier = skillTier;
            hasAOE = aoeRadius > 0.5f;
            maxRadius = hasAOE ? aoeRadius : 0.8f;
            elapsed = 0f;

            effectColor = GetTierColor(tier);

            // Create ring
            ringRenderer = gameObject.AddComponent<SpriteRenderer>();
            ringRenderer.sortingOrder = 6;
            CreateRingSprite(effectColor);

            // Create scattered particles
            int particleCount = hasAOE ? 12 : 6;
            for (int i = 0; i < particleCount; i++)
            {
                float angle = (360f / particleCount) * i * Mathf.Deg2Rad;
                float speed = hasAOE ? 3f : 2f;
                var particleObj = new GameObject("ImpactParticle");
                particleObj.transform.position = position;
                particleObj.AddComponent<ImpactParticle>().Initialize(effectColor, angle, speed);
            }
        }

        private void CreateRingSprite(Color color)
        {
            int size = 32;
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            int cx = size / 2, cy = size / 2;
            int innerR = size / 2 - 3;
            int outerR = size / 2 - 1;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    if (dist >= innerR && dist <= outerR)
                        pixels[y * size + x] = new Color(color.r, color.g, color.b, 0.8f);
                    else
                        pixels[y * size + x] = Color.clear;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            ringRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16);
            transform.localScale = Vector3.zero;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Expand ring
            float scale = Mathf.Lerp(0f, maxRadius, t);
            transform.localScale = new Vector3(scale, scale, 1f);

            // Fade out
            if (ringRenderer != null)
            {
                var c = ringRenderer.color;
                c.a = 0.8f * (1f - t);
                ringRenderer.color = c;
            }

            if (elapsed >= duration)
                Destroy(gameObject);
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

        public static void Create(Vector3 position, SkillTier tier, float aoeRadius = 0f)
        {
            var obj = new GameObject("ImpactEffect");
            var effect = obj.AddComponent<ImpactEffect>();
            effect.Play(position, tier, aoeRadius);
        }
    }

    /// <summary>
    /// Individual impact particle that flies outward and fades.
    /// </summary>
    public class ImpactParticle : MonoBehaviour
    {
        private SpriteRenderer sr;
        private float duration = 0.3f;
        private float elapsed;
        private Vector2 velocity;
        private Color baseColor;

        public void Initialize(Color color, float angle, float speed)
        {
            baseColor = color;
            velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 7;

            var texture = new Texture2D(4, 4);
            var pixels = new Color32[16];
            for (int i = 0; i < 16; i++)
                pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            sr.sprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
            transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            transform.position += (Vector3)(velocity * Time.deltaTime);
            velocity *= 0.95f; // drag

            float scale = Mathf.Lerp(0.3f, 0f, t);
            transform.localScale = new Vector3(scale, scale, 1f);

            if (sr != null)
            {
                var c = baseColor;
                c.a = 1f - t;
                sr.color = c;
            }

            if (elapsed >= duration)
                Destroy(gameObject);
        }
    }
}
