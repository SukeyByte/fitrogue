using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using FitRogue.Core;
using FitRogue.Player;
using FitRogue.Roguelike;

namespace FitRogue.UI
{
    public class HUDController : MonoBehaviour
    {
        private Text hpText;
        private Text waveText;
        private Text levelText;
        private Text scoreText;
        private List<Text> skillTexts = new List<Text>();
        private PlayerEntity[] players;

        private GameObject hudRoot;

        private void Awake()
        {
            EnsureStretch();
            CreateHUD();
            Hide();
        }

        private void EnsureStretch()
        {
            var rect = GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
        }

        private void CreateHUD()
        {
            hudRoot = UIBuilder.CreatePanel("HUD", transform, new Color(0, 0, 0, 0));

            // HP bar area - top left
            UIBuilder.CreatePanelAnchored("HPBg", hudRoot.transform,
                new Vector2(0, 0.88f), new Vector2(0.35f, 0.97f),
                new Vector2(10, 0), new Vector2(0, 0),
                new Color(0.05f, 0.05f, 0.08f, 0.7f));

            var hpObj = UIBuilder.CreateTextAnchored("HPText", hudRoot.transform,
                "HP 100%", 20, Color.green,
                new Vector2(0, 0.88f), new Vector2(0.35f, 0.97f),
                new Vector2(16, 0), new Vector2(6, 0),
                TextAnchor.MiddleLeft, FontStyle.Bold);

            hpText = hpObj.GetComponent<Text>();

            // Wave/Level - top center
            var waveObj = UIBuilder.CreateTextAnchored("WaveText", hudRoot.transform,
                "Wave 1", 16, UIBuilder.TextDim,
                new Vector2(0.35f, 0.88f), new Vector2(0.65f, 0.97f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);

            waveText = waveObj.GetComponent<Text>();

            // Level name - top right
            var levelObj = UIBuilder.CreateTextAnchored("LevelText", hudRoot.transform,
                "", 16, UIBuilder.Accent,
                new Vector2(0.65f, 0.88f), new Vector2(1f, 0.97f),
                new Vector2(0, 0), new Vector2(-10, 0),
                TextAnchor.MiddleRight);

            levelText = levelObj.GetComponent<Text>();

            // Score - top right below level
            var scoreObj = UIBuilder.CreateTextAnchored("ScoreText", hudRoot.transform,
                "Score: 0", 14, UIBuilder.Gold,
                new Vector2(0.75f, 0.8f), new Vector2(1f, 0.88f),
                new Vector2(0, 0), new Vector2(-10, 0),
                TextAnchor.MiddleRight);

            scoreText = scoreObj.GetComponent<Text>();

            // Skill bar background - bottom center
            UIBuilder.CreatePanelAnchored("SkillBarBg", hudRoot.transform,
                new Vector2(0.1f, 0.01f), new Vector2(0.9f, 0.1f),
                Vector2.zero, Vector2.zero,
                new Color(0.05f, 0.05f, 0.08f, 0.7f));
        }

        public void Initialize(PlayerEntity[] playerEntities)
        {
            players = playerEntities;
        }

        public void UpdateSkillBar(SkillBar skillBar)
        {
            foreach (var st in skillTexts)
            {
                if (st != null) Destroy(st.gameObject);
            }
            skillTexts.Clear();

            if (skillBar == null) return;

            for (int i = 0; i < skillBar.Count; i++)
            {
                var skill = skillBar.GetSkill(i);
                var def = skill.Definition;
                if (def == null) continue;

                float slotWidth = 0.8f / Mathf.Max(skillBar.Count, 1);
                float xStart = 0.1f + i * slotWidth;

                var skillObj = UIBuilder.CreateTextAnchored($"Skill_{i}", hudRoot.transform,
                    "", 13, Color.white,
                    new Vector2(xStart, 0.01f), new Vector2(xStart + slotWidth, 0.1f),
                    new Vector2(4, 2), new Vector2(-4, -2),
                    TextAnchor.MiddleCenter);

                var uiText = skillObj.GetComponent<Text>();
                string cdText = skill.currentCooldown > 0 ? $" {skill.currentCooldown:F1}s" : " Ready";
                uiText.text = $"[{i + 1}] {def.name}{cdText}";
                uiText.color = skill.currentCooldown > 0 ? UIBuilder.TextDim : UIBuilder.TextWhite;
                skillTexts.Add(uiText);
            }
        }

        private void LateUpdate()
        {
            if (players == null || players.Length == 0) return;
            if (!hudRoot.activeSelf) return;

            // Update HP
            string hpDisplay = "";
            for (int i = 0; i < players.Length; i++)
            {
                var p = players[i];
                string prefix = players.Length > 1 ? $"P{i + 1}: " : "";
                float hpPercent = p.maxHp > 0 ? p.currentHp / p.maxHp : 0f;
                hpDisplay += $"{prefix}HP {Mathf.RoundToInt(p.currentHp)}/{Mathf.RoundToInt(p.maxHp)} ({Mathf.RoundToInt(hpPercent * 100)}%)\n";
            }
            hpText.text = hpDisplay.TrimEnd('\n');

            // Color based on HP
            if (players[0] != null)
            {
                float hpPct = players[0].maxHp > 0 ? players[0].currentHp / players[0].maxHp : 1f;
                hpText.color = Color.Lerp(Color.red, Color.green, hpPct);
            }

            // Update wave
            var gm = GameManager.Instance;
            if (gm != null)
            {
                waveText.text = $"Wave {gm.currentWaveIndex + 1}";
                var level = ConfigManager.Instance?.GetLevel(gm.currentLevelIndex);
                levelText.text = level != null ? level.name : "";
            }

            // Update score
            if (players[0] != null)
            {
                scoreText.text = $"Score: {players[0].score}";
            }
        }

        public void Show()
        {
            hudRoot.SetActive(true);
        }

        public void Hide()
        {
            hudRoot.SetActive(false);
        }
    }
}
