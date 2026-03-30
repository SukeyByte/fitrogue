using UnityEngine;
using FitRogue;

namespace FitRogue.Combat
{
    public class TrailParticle : MonoBehaviour
    {
        private SpriteRenderer sr;
        private float duration;
        private float elapsed;
        private Color baseColor;
        private float baseScale;
        private SkillTier tier;

        public void Initialize(SkillTier skillTier)
        {
            tier = skillTier;
            elapsed = 0f;
            baseColor = GetTierTrailColor(tier);

            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 2;

            switch (tier)
            {
                case SkillTier.Warmup:
                    duration = 0.1f;
                    baseScale = 0.2f;
                    CreateDotSprite(baseColor, 3);
                    break;
                case SkillTier.Standard:
                    duration = 0.18f;
                    baseScale = 0.35f;
                    CreateGlowDot(baseColor, 5);
                    break;
                case SkillTier.Ultimate:
                    duration = 0.3f;
                    baseScale = 0.5f;
                    CreateSparkSprite(baseColor, 7);
                    break;
                default:
                    duration = 0.12f;
                    baseScale = 0.2f;
                    CreateDotSprite(baseColor, 4);
                    break;
            }

            transform.localScale = new Vector3(baseScale, baseScale, 1f);
        }

        private void CreateDotSprite(Color color, int size)
        {
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            int cx = size / 2, cy = size / 2;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    pixels[y * size + x] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;
            sr.sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void CreateGlowDot(Color color, int size)
        {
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
                        var c = color;
                        c.a = 0.5f;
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

        private void CreateSparkSprite(Color color, int size)
        {
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            int cx = size / 2, cy = size / 2;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    float normalized = dist / (size * 0.5f);
                    // Cross/star shape
                    bool onCross = (Mathf.Abs(x - cx) <= 1 || Mathf.Abs(y - cy) <= 1);
                    if (normalized <= 0.25f)
                        pixels[y * size + x] = Color.white;
                    else if (onCross && normalized <= 0.9f)
                        pixels[y * size + x] = color;
                    else if (normalized <= 0.6f)
                        pixels[y * size + x] = color;
                    else if (normalized <= 0.8f)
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

            float scale = Mathf.Lerp(baseScale, 0f, t);
            transform.localScale = new Vector3(scale, scale, 1f);

            var c = baseColor;
            c.a = 1f - t;
            sr.color = c;

            // Ultimate particles drift slightly
            if (tier == SkillTier.Ultimate)
            {
                transform.position += (Vector3)(Random.insideUnitSphere() * 0.3f * Time.deltaTime);
            }

            if (elapsed >= duration)
                Destroy(gameObject);
        }

        private Color GetTierTrailColor(SkillTier skillTier)
        {
            switch (skillTier)
            {
                case SkillTier.Warmup: return new Color(0.2f, 1f, 0.5f);
                case SkillTier.Standard: return new Color(0.3f, 0.7f, 1f);
                case SkillTier.Ultimate: return new Color(1f, 0.85f, 0.2f);
                default: return Color.white;
            }
        }
    }
}
