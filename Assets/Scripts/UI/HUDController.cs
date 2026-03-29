using UnityEngine;
using System.Collections.Generic;
using FitRogue.Core;
using FitRogue.Player;
using FitRogue.Roguelike;

namespace FitRogue.UI
{
    public class HUDController : MonoBehaviour
    {
        private TextMesh hpText;
        private TextMesh waveText;
        private TextMesh levelText;
        private TextMesh scoreText;
        private List<TextMesh> skillTexts = new List<TextMesh>();
        private PlayerEntity[] players;

        private GameObject hudRoot;

        private void Awake()
        {
            CreateHUD();
            Hide();
        }

        private void CreateHUD()
        {
            hudRoot = new GameObject("HUD");
            hudRoot.transform.SetParent(transform);

            // HP Text (top-left)
            hpText = CreateTextElement("HPText", new Vector3(-8, 4.5f, 0), 16, Color.green);

            // Wave Text (bottom-left)
            waveText = CreateTextElement("WaveText", new Vector3(-8, -4.5f, 0), 14, Color.white);

            // Level Text (top-right)
            levelText = CreateTextElement("LevelText", new Vector3(8, 4.5f, 0), 14, Color.white);
            levelText.alignment = TextAlignment.Right;

            // Score Text (bottom-right)
            scoreText = CreateTextElement("ScoreText", new Vector3(8, -4.5f, 0), 14, Color.yellow);
            scoreText.alignment = TextAlignment.Right;
        }

        private TextMesh CreateTextElement(string name, Vector3 position, int fontSize, Color color)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(hudRoot.transform);
            obj.transform.localPosition = position;
            var tm = obj.AddComponent<TextMesh>();
            tm.fontSize = fontSize;
            tm.color = color;
            tm.anchor = TextAnchor.MiddleCenter;
            return tm;
        }

        public void Initialize(PlayerEntity[] playerEntities)
        {
            players = playerEntities;
        }

        public void UpdateSkillBar(SkillBar skillBar)
        {
            // Clean up old skill texts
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

                var skillObj = new GameObject($"Skill_{i}");
                skillObj.transform.SetParent(hudRoot.transform);
                float x = -3f + i * 2f;
                skillObj.transform.localPosition = new Vector3(x, -3f, 0);

                var tm = skillObj.AddComponent<TextMesh>();
                tm.fontSize = 12;
                tm.color = skill.currentCooldown > 0 ? Color.gray : Color.white;
                tm.anchor = TextAnchor.MiddleCenter;

                string cdText = skill.currentCooldown > 0 ? $" {skill.currentCooldown:F1}s" : " Ready";
                tm.text = $"{def.name}{cdText}";
                skillTexts.Add(tm);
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
