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

            // Title
            var titleObj = UIBuilder.CreateTextAnchored("Title", panelRoot.transform,
                "", 40, UIBuilder.Gold,
                new Vector2(0, 0.75f), new Vector2(1, 0.92f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);
            titleText = titleObj.GetComponent<Text>();

            // Stats background
            UIBuilder.CreatePanelAnchored("StatsBg", panelRoot.transform,
                new Vector2(0.15f, 0.2f), new Vector2(0.85f, 0.72f),
                Vector2.zero, Vector2.zero,
                new Color(0.05f, 0.05f, 0.08f, 0.8f));

            // Stats text
            var statsObj = UIBuilder.CreateTextAnchored("Stats", panelRoot.transform,
                "", 16, UIBuilder.TextWhite,
                new Vector2(0.15f, 0.2f), new Vector2(0.85f, 0.72f),
                new Vector2(20, 10), new Vector2(-20, -10),
                TextAnchor.MiddleCenter);
            statsText = statsObj.GetComponent<Text>();

            // Buttons
            UIBuilder.CreateTextAnchored("BtnRetry", panelRoot.transform,
                "1  Play Again", 22, UIBuilder.TextWhite,
                new Vector2(0, 0.06f), new Vector2(1, 0.16f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Normal);

            UIBuilder.CreateTextAnchored("BtnMenu", panelRoot.transform,
                "2  Main Menu", 22, UIBuilder.TextDim,
                new Vector2(0, -0.04f), new Vector2(1, 0.06f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Normal);
        }

        public void Show(RunSnapshot snapshot, bool isVictory)
        {
            panelRoot.SetActive(true);

            titleText.text = isVictory ? "VICTORY!" : "GAME OVER";
            titleText.color = isVictory ? UIBuilder.Gold : new Color(1f, 0.3f, 0.3f);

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
                stats += $"Kills: {snapshot.totalKills}\n";
                stats += $"Damage Dealt: {Mathf.RoundToInt(snapshot.totalDamageDealt)}\n";
                stats += $"Damage Taken: {Mathf.RoundToInt(snapshot.totalDamageTaken)}\n";
                stats += $"Calories: {calories:F1}\n";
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
                GameManager.Instance.SetState(GameState.Menu);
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
