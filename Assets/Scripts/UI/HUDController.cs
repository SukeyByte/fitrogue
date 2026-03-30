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

            // HP bar — top left, neon-framed
            var hpFrame = UIBuilder.CreateNeonFrame("HPFrame", hudRoot.transform,
                new Vector2(0, 0.89f), new Vector2(0.32f, 0.97f),
                new Vector2(10, 0), new Vector2(0, 0),
                new Color(UIBuilder.NeonGreen.r, UIBuilder.NeonGreen.g, UIBuilder.NeonGreen.b, 0.2f),
                UIBuilder.BgDark);

            var hpObj = UIBuilder.CreateTextAnchored("HPText", hpFrame.transform,
                "HP 100%", 18, UIBuilder.NeonGreen,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(10, 0), new Vector2(-10, 0),
                TextAnchor.MiddleLeft, FontStyle.Bold);
            hpText = hpObj.GetComponent<Text>();

            // Wave — top center
            var waveObj = UIBuilder.CreateTextAnchored("WaveText", hudRoot.transform,
                "WAVE 1", 15, UIBuilder.NeonCyan,
                new Vector2(0.33f, 0.89f), new Vector2(0.67f, 0.97f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);
            waveText = waveObj.GetComponent<Text>();

            // Level — top right
            var levelObj = UIBuilder.CreateTextAnchored("LevelText", hudRoot.transform,
                "", 14, UIBuilder.TextDim,
                new Vector2(0.67f, 0.89f), new Vector2(1f, 0.97f),
                new Vector2(0, 0), new Vector2(-10, 0),
                TextAnchor.MiddleRight);
            levelText = levelObj.GetComponent<Text>();

            // Score
            var scoreObj = UIBuilder.CreateTextAnchored("ScoreText", hudRoot.transform,
                "0", 16, UIBuilder.NeonYellow,
                new Vector2(0.75f, 0.82f), new Vector2(1f, 0.89f),
                new Vector2(0, 0), new Vector2(-10, 0),
                TextAnchor.MiddleRight, FontStyle.Bold);
            scoreText = scoreObj.GetComponent<Text>();

            // Skill bar — bottom, neon frame
            UIBuilder.CreateNeonFrame("SkillBarFrame", hudRoot.transform,
                new Vector2(0.08f, 0.01f), new Vector2(0.92f, 0.09f),
                Vector2.zero, Vector2.zero,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.1f),
                new Color(0.03f, 0.03f, 0.06f, 0.85f));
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

            var barFrame = hudRoot.transform.Find("SkillBarFrame");
            if (barFrame == null) return;

            for (int i = 0; i < skillBar.Count; i++)
            {
                var skill = skillBar.GetSkill(i);
                var def = skill.Definition;
                if (def == null) continue;

                float slotWidth = 0.95f / Mathf.Max(skillBar.Count, 1);
                float xStart = 0.025f + i * slotWidth;

                bool ready = skill.currentCooldown <= 0;
                Color slotColor = ready ? UIBuilder.NeonCyan : UIBuilder.TextDim;

                var skillObj = UIBuilder.CreateTextAnchored($"Skill_{i}", barFrame.transform,
                    "", 13, slotColor,
                    new Vector2(xStart, 0), new Vector2(xStart + slotWidth, 1),
                    new Vector2(4, 2), new Vector2(-4, -2),
                    TextAnchor.MiddleCenter);

                var uiText = skillObj.GetComponent<Text>();
                string cdText = ready ? " READY" : $" {skill.currentCooldown:F1}s";
                uiText.text = $"[{i + 1}] {def.name}{cdText}";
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
                string prefix = players.Length > 1 ? $"P{i + 1} " : "";
                float hpPercent = p.maxHp > 0 ? p.currentHp / p.maxHp : 0f;
                hpDisplay += $"{prefix}HP {Mathf.RoundToInt(p.currentHp)}/{Mathf.RoundToInt(p.maxHp)} ({Mathf.RoundToInt(hpPercent * 100)}%)\n";
            }
            hpText.text = hpDisplay.TrimEnd('\n');

            // HP color: green → yellow → red
            if (players[0] != null)
            {
                float hpPct = players[0].maxHp > 0 ? players[0].currentHp / players[0].maxHp : 1f;
                if (hpPct > 0.5f)
                    hpText.color = Color.Lerp(UIBuilder.NeonYellow, UIBuilder.NeonGreen, (hpPct - 0.5f) * 2f);
                else
                    hpText.color = Color.Lerp(UIBuilder.Danger, UIBuilder.NeonYellow, hpPct * 2f);
            }

            var gm = GameManager.Instance;
            if (gm != null)
            {
                waveText.text = $"WAVE {gm.currentWaveIndex + 1}";
                var level = ConfigManager.Instance?.GetLevel(gm.currentLevelIndex);
                levelText.text = level != null ? level.name : "";
            }

            if (players[0] != null)
            {
                scoreText.text = $"{players[0].score}";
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
