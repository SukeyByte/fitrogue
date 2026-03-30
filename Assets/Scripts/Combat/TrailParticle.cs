using UnityEngine;

namespace FitRogue.Combat
{
    /// <summary>
    /// Simple trail particle spawned behind moving projectiles.
    /// Small colored dot that shrinks and fades.
    /// </summary>
    public class TrailParticle : MonoBehaviour
    {
        private SpriteRenderer sr;
        private float duration = 0.15f;
        private float elapsed;
        private Color baseColor;
        private Vector3 baseScale;

        public void Initialize(Color color)
        {
            elapsed = 0f;
            baseColor = color;
            baseScale = new Vector3(0.3f, 0.3f, 1f);
            transform.localScale = baseScale;

            sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 2;

            // Create small dot sprite
            var texture = new Texture2D(4, 4);
            var pixels = new Color32[16];
            for (int i = 0; i < 16; i++)
                pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            sr.sprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Shrink and fade
            float scale = Mathf.Lerp(0.3f, 0f, t);
            transform.localScale = new Vector3(scale, scale, 1f);

            var c = baseColor;
            c.a = 1f - t;
            sr.color = c;

            if (elapsed >= duration)
                Destroy(gameObject);
        }
    }
}
