using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;
using FitRogue.Roguelike;
using FitRogue.Data;

namespace FitRogue.UI
{
    public class ResultPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private Text titleText;
        private Text statsText;

        private void Awake()
        {
            EnsureStretch();
            CreatePanel();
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

        private void CreatePanel()
        {
            panelRoot = UIBuilder.CreatePanel("ResultPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Title (set dynamically)
            var titleObj = UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "", 44, UIBuilder.NeonCyan,
                new Vector2(0, 0.76f), new Vector2(1, 0.92f));
            titleText = titleObj.GetComponent<Text>();

            // Stats frame
            var statsFrame = UIBuilder.CreateNeonFrame("StatsFrame", panelRoot.transform,
                new Vector2(0.12f, 0.22f), new Vector2(0.88f, 0.72f),
                Vector2.zero, Vector2.zero,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.12f),
                UIBuilder.BgDark);

            var statsObj = UIBuilder.CreateTextAnchored("Stats", statsFrame.transform,
                "", 16, UIBuilder.TextWhite,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(24, 12), new Vector2(-24, -12),
                TextAnchor.MiddleCenter);
            statsText = statsObj.GetComponent<Text>();

            // Buttons
            UIBuilder.CreateNeonButton("BtnRetry", "[ 1 ]  PLAY AGAIN", panelRoot.transform,
                0.10f, 0.065f, 0.22f, 0.78f,
                () => { Hide(); GameManager.Instance.StartNewGame(); },
                UIBuilder.NeonGreen);

            UIBuilder.CreateNeonButton("BtnMenu", "[ 2 ]  MAIN MENU", panelRoot.transform,
                0.02f, 0.065f, 0.22f, 0.78f,
                () => { Hide(); GameManager.Instance.ReturnToMenu(); },
                UIBuilder.TextDim);
        }

        public void Show(RunSnapshot snapshot, bool isVictory)
        {
            panelRoot.SetActive(true);

            // Update title glow color based on result
            titleText.text = isVictory ? "VICTORY!" : "GAME OVER";
            Color titleColor = isVictory ? UIBuilder.NeonGreen : UIBuilder.Danger;
            titleText.color = titleColor;

            // Update title glow outlines
            var outlines = titleText.GetComponents<Outline>();
            foreach (var outline in outlines)
            {
                var c = outline.effectColor;
                outline.effectColor = new Color(titleColor.r, titleColor.g, titleColor.b, c.a);
            }

            float calories = 0f;
            var gm = GameManager.Instance;
            if (gm != null)
            {
                var players = FindObjectsOfType<Player.PlayerEntity>();
                foreach (var p in players)
                {
                    foreach (var skill in p.skills)
                    {
                        if (skill.Definition != null)
                        {
                            int uses = 0;
                            snapshot.skillUsageCount.TryGetValue(skill.skillId, out uses);
                            calories += CalorieEstimator.EstimateCalories(skill.Definition.exerciseType, uses);
                        }
                    }
                }
            }

            string stats = "";
            if (snapshot != null)
            {
                stats += $"Kills:  {snapshot.totalKills}\n";
                stats += $"Damage Dealt:  {Mathf.RoundToInt(snapshot.totalDamageDealt)}\n";
                stats += $"Damage Taken:  {Mathf.RoundToInt(snapshot.totalDamageTaken)}\n";
                stats += $"Calories:  {calories:F1}\n";
                stats += $"\nSkill Usage:\n";
                foreach (var kvp in snapshot.skillUsageCount)
                {
                    var def = ConfigManager.Instance?.GetSkill(kvp.Key);
                    string skillName = def != null ? def.name : kvp.Key;
                    stats += $"  {skillName}: {kvp.Value}\n";
                }
            }
            statsText.text = stats.TrimEnd('\n');

            SaveRecord(snapshot, isVictory, calories);
        }

        public void Hide()
        {
            panelRoot.SetActive(false);
        }

        private void Update()
        {
            if (!panelRoot.activeSelf) return;

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Hide();
                GameManager.Instance.StartNewGame();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                Hide();
                GameManager.Instance.ReturnToMenu();
            }
        }

        private void SaveRecord(RunSnapshot snapshot, bool isVictory, float calories)
        {
            if (snapshot == null) return;

            var record = new TrainingRecord
            {
                date = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                mode = GameManager.Instance.gameMode,
                levelsCompleted = GameManager.Instance.currentLevelIndex,
                duration = Time.time,
                estimatedCalories = calories,
                enemiesKilled = snapshot.totalKills,
                damageTaken = snapshot.totalDamageTaken,
                score = 0
            };

            foreach (var kvp in snapshot.skillUsageCount)
            {
                record.skillsUsed.Add(kvp.Key);
                record.totalReps += kvp.Value;
            }

            var players = FindObjectsOfType<Player.PlayerEntity>();
            if (players.Length > 0)
                record.score = players[0].score;

            DataPersistenceManager.Instance.SaveTrainingRecord(record);
        }
    }
}
