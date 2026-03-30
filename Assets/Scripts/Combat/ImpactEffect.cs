using UnityEngine;
using FitRogue;

namespace FitRogue.Combat
{
    public class ImpactEffect : MonoBehaviour
    {
        private float duration;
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
            elapsed = 0f;

            effectColor = GetTierColor(tier);

            switch (tier)
            {
                case SkillTier.Warmup:
                    duration = 0.3f;
                    maxRadius = hasAOE ? aoeRadius : 0.6f;
                    break;
                case SkillTier.Standard:
                    duration = 0.4f;
                    maxRadius = hasAOE ? aoeRadius : 0.8f;
                    break;
                case SkillTier.Ultimate:
                    duration = 0.6f;
                    maxRadius = hasAOE ? aoeRadius : 1.2f;
                    break;
                default:
                    duration = 0.3f;
                    maxRadius = hasAOE ? aoeRadius : 0.6f;
                    break;
            }

            CreateRingSprite(effectColor);
            SpawnParticles(position, skillTier);
        }

        private void CreateRingSprite(Color color)
        {
            ringRenderer = gameObject.AddComponent<SpriteRenderer>();
            ringRenderer.sortingOrder = 6;

            int size = 32;
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            int cx = size / 2, cy = size / 2;

            int thickness = tier == SkillTier.Ultimate ? 4 : (tier == SkillTier.Standard ? 3 : 2);
            int outerR = size / 2 - 1;
            int innerR = outerR - thickness;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    if (dist >= innerR && dist <= outerR)
                    {
                        var c = color;
                        // Fade from inner to outer edge
                        float edgeFade = (dist - innerR) / thickness;
                        c.a = Mathf.Lerp(0.9f, 0.3f, edgeFade);
                        pixels[y * size + x] = c;
                    }
                    else if (tier == SkillTier.Ultimate && dist < innerR)
                    {
                        // Inner glow for ultimate
                        var c = color;
                        c.a = 0.15f;
                        pixels[y * size + x] = c;
                    }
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

        private void SpawnParticles(Vector3 center, SkillTier skillTier)
        {
            int particleCount;
            float particleSpeed;
            float particleSize;

            switch (skillTier)
            {
                case SkillTier.Warmup:
                    particleCount = hasAOE ? 8 : 4;
                    particleSpeed = hasAOE ? 2.5f : 1.5f;
                    particleSize = 0.2f;
                    break;
                case SkillTier.Standard:
                    particleCount = hasAOE ? 12 : 8;
                    particleSpeed = hasAOE? 3f : 2f;
                    particleSize = 0.25f;
                    break;
                case SkillTier.Ultimate:
                    particleCount = hasAOE ? 20 : 12;
                    particleSpeed = hasAOE ? 4f : 3f;
                    particleSize = 0.35f;
                    break;
                default:
                    particleCount = hasAOE ? 8 : 4;
                    particleSpeed = 2f;
                    particleSize = 0.2f;
                    break;
            }

            for (int i = 0; i < particleCount; i++)
            {
                float angle = (360f / particleCount) * i * Mathf.Deg2Rad;
                var particleObj = new GameObject("ImpactParticle");
                particleObj.transform.position = center;
                particleObj.AddComponent<ImpactParticle>().Initialize(
                    effectColor, angle, particleSpeed, particleSize, skillTier);
            }
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Expand ring with ease-out
            float eased = 1f - (1f - t) * (1f - t);
            float scale = Mathf.Lerp(0f, maxRadius, eased);
            transform.localScale = new Vector3(scale, scale, 1f);

            if (ringRenderer != null)
            {
                var c = ringRenderer.color;
                c.a = 0.9f * (1f - t);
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

    public class ImpactParticle : MonoBehaviour
    {
        private SpriteRenderer sr;
        private float duration;
        private float elapsed;
        private Vector2 velocity;
        private Color baseColor;
        private float baseScale;
        private SkillTier tier;
        private bool useGravity;

        public void Initialize(Color color, float angle, float speed, float size, SkillTier skillTier)
        {
            baseColor = color;
            baseScale = size;
            tier = skillTier;
            velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            elapsed = 0f;

            switch (tier)
            {
                case SkillTier.Warmup:
                    duration = 0.25f;
                    useGravity = false;
                    break;
                case SkillTier.Standard:
                    duration = 0.35f;
                    useGravity = false;
                    break;
                case SkillTier.Ultimate:
                    duration = 0.5f;
                    useGravity = true;
                    break;
                default:
                    duration = 0.25f;
                    useGravity = false;
                    break;
            }

            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 7;

            CreateParticleSprite(color, tier);
            transform.localScale = new Vector3(baseScale, baseScale, 1f);
        }

        private void CreateParticleSprite(Color color, SkillTier skillTier)
        {
            int size = skillTier == SkillTier.Ultimate ? 6 : (skillTier == SkillTier.Standard ? 5 : 4);
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            int cx = size / 2, cy = size / 2;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    float normalized = dist / (size * 0.5f);
                    if (normalized <= 0.3f)
                        pixels[y * size + x] = Color.white;
                    else if (normalized <= 0.7f)
                        pixels[y * size + x] = color;
                    else if (normalized <= 1f)
                    {
                        var c = color; c.a = 0.4f;
                        pixels[y * size + x] = c;
                    }
                    else
                        pixels[y * size + x] = Color.clear;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;
            sr.sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            transform.position += (Vector3)(velocity * Time.deltaTime);
            velocity *= 0.93f;

            // Gravity for ultimate particles
            if (useGravity)
                velocity += Vector2.down * 3f * Time.deltaTime;

            float scale = Mathf.Lerp(baseScale, 0f, t);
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
