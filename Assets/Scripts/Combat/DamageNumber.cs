using UnityEngine;

namespace FitRogue.Combat
{
    public class DamageNumber : MonoBehaviour
    {
        private TextMesh textMesh;
        private float duration = 1f;
        private float elapsed;
        private Vector3 startPosition;

        public void Show(Vector3 position, float damage, int hitCount)
        {
            startPosition = position + Vector3.up * 1.5f;
            transform.position = startPosition;
            elapsed = 0f;

            textMesh = gameObject.AddComponent<TextMesh>();
            textMesh.fontSize = 24;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;

            if (hitCount > 1)
            {
                textMesh.text = $"{Mathf.RoundToInt(damage)} x{hitCount}";
                textMesh.color = Color.yellow;
            }
            else
            {
                textMesh.text = $"{Mathf.RoundToInt(damage)}";
                textMesh.color = new Color(1f, 0.3f, 0.3f);
            }
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Float upward
            transform.position = startPosition + Vector3.up * t;

            // Fade out
            var c = textMesh.color;
            c.a = 1f - t;
            textMesh.color = c;

            if (elapsed >= duration)
            {
                Destroy(gameObject);
            }
        }

        public static void Create(Vector3 position, float damage, int hitCount)
        {
            var obj = new GameObject("DamageNumber");
            var dmgNum = obj.AddComponent<DamageNumber>();
            dmgNum.Show(position, damage, hitCount);
        }
    }
}
