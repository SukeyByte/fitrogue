using UnityEngine;
using FitRogue.Player;

namespace FitRogue.Combat
{
    public class AOEEffect : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private float duration = 0.5f;
        private float elapsed;

        public void Play(Vector3 center, float radius, SkillTier tier)
        {
            transform.position = center;
            elapsed = 0f;

            Color effectColor;
            switch (tier)
            {
                case SkillTier.Warmup:
                    effectColor = new Color(0.3f, 0.9f, 0.3f, 0.4f);
                    break;
                case SkillTier.Standard:
                    effectColor = new Color(0.3f, 0.5f, 0.9f, 0.4f);
                    break;
                case SkillTier.Ultimate:
                    effectColor = new Color(1f, 0.85f, 0f, 0.4f);
                    break;
                default:
                    effectColor = new Color(1f, 1f, 1f, 0.3f);
                    break;
            }

            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = 5;

            int pixelSize = Mathf.RoundToInt(radius * 32);
            pixelSize = Mathf.Max(pixelSize, 4);
            var texture = new Texture2D(pixelSize, pixelSize);
            var pixels = new Color32[pixelSize * pixelSize];
            int centerPx = pixelSize / 2;
            int radiusPx = pixelSize / 2 - 1;

            for (int y = 0; y < pixelSize; y++)
            {
                for (int x = 0; x < pixelSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centerPx, centerPx));
                    pixels[y * pixelSize + x] = dist <= radiusPx ? effectColor : Color.clear;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, pixelSize, pixelSize), new Vector2(0.5f, 0.5f), 32);
            spriteRenderer.sprite = sprite;

            // Start small, expand animation
            transform.localScale = Vector3.zero;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Ease-out scale animation
            transform.localScale = Vector3.one * t;

            // Fade out in last half
            if (t > 0.5f)
            {
                var c = spriteRenderer.color;
                c.a = 0.4f * (1f - (t - 0.5f) * 2f);
                spriteRenderer.color = c;
            }

            if (elapsed >= duration)
            {
                Destroy(gameObject);
            }
        }

        public static void Create(Vector3 center, float radius, SkillTier tier)
        {
            var obj = new GameObject("AOE_Effect");
            var effect = obj.AddComponent<AOEEffect>();
            effect.Play(center, radius, tier);
        }
    }
}
