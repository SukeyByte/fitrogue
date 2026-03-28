using UnityEngine;
using FitRogue.Player;

namespace FitRogue.Skills
{
    public class SkillExecutor : MonoBehaviour
    {
        public static SkillExecutor Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void ExecuteSkill(PlayerController player)
        {
            var entity = player.GetComponent<PlayerEntity>();
            if (entity.skills.Count == 0) return;

            // 找到第一个不在冷却中的技能
            SkillInstance activeSkill = null;
            foreach (var skill in entity.skills)
            {
                if (skill.currentCooldown <= 0)
                {
                    activeSkill = skill;
                    break;
                }
            }
            if (activeSkill == null) return;

            var definition = activeSkill.Definition;
            if (definition == null) return;

            float radius = activeSkill.ActualRange;
            float damage = activeSkill.ActualDamage;

            // AOE: 找到范围内所有敌人
            var hits = Physics2D.OverlapCircleAll(player.transform.position, radius);
            int hitCount = 0;
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<Combat.EnemyController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    hitCount++;
                }
            }

            // 显示 AOE 特效
            ShowAOEEffect(player.transform.position, radius, activeSkill);

            // 显示伤害数字
            if (hitCount > 0)
            {
                ShowDamageNumber(player.transform.position, damage, hitCount);
                entity.AddScore(hitCount * 10);
            }
        }

        private void ShowAOEEffect(Vector3 center, float radius, SkillInstance skill)
        {
            var effectObj = new GameObject("AOE_Effect");
            effectObj.transform.position = center;
            var renderer = effectObj.AddComponent<SpriteRenderer>();

            Color effectColor;
            switch (skill.Definition.tier)
            {
                case SkillTier.Warmup: effectColor = new Color(0.3f, 0.9f, 0.3f, 0.4f); break;
                case SkillTier.Standard: effectColor = new Color(0.3f, 0.5f, 0.9f, 0.4f); break;
                case SkillTier.Ultimate: effectColor = new Color(1f, 0.85f, 0f, 0.4f); break;
                default: effectColor = new Color(1f, 1f, 1f, 0.3f); break;
            }

            int pixelSize = Mathf.RoundToInt(radius * 16);
            var texture = new Texture2D(pixelSize, pixelSize);
            var pixels = new Color32[pixelSize * pixelSize];
            int centerPx = pixelSize / 2;
            int radiusPx = pixelSize / 2 - 1;
            for (int y = 0; y < pixelSize; y++)
            {
                for (int x = 0; x < pixelSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centerPx, centerPx));
                    if (dist <= radiusPx)
                        pixels[y * pixelSize + x] = effectColor;
                    else
                        pixels[y * pixelSize + x] = Color.clear;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, pixelSize, pixelSize), new Vector2(0.5f, 0.5f), 16);
            renderer.sprite = sprite;
            renderer.sortingOrder = 5;

            Destroy(effectObj, 0.5f);
        }

        private void ShowDamageNumber(Vector3 position, float damage, int hitCount)
        {
            var textObj = new GameObject("DamageText");
            textObj.transform.position = position + Vector3.up * 2;
            var textMesh = textObj.AddComponent<TextMesh>();
            textMesh.text = $"{Mathf.RoundToInt(damage)} x{hitCount}";
            textMesh.fontSize = 24;
            textMesh.color = Color.yellow;
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;

            Destroy(textObj, 1f);
        }
    }
}
