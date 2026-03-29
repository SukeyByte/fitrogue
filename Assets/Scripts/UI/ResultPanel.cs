using UnityEngine;
using FitRogue.Core;
using FitRogue.Roguelike;
using FitRogue.Data;

namespace FitRogue.UI
{
    public class ResultPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private TextMesh titleText;
        private TextMesh statsText;

        private void Awake()
        {
            CreatePanel();
            Hide();
        }

        private void CreatePanel()
        {
            panelRoot = new GameObject("ResultPanel");
            panelRoot.transform.SetParent(transform);

            // Title
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panelRoot.transform);
            titleObj.transform.localPosition = new Vector3(0, 3, 0);
            titleText = titleObj.AddComponent<TextMesh>();
            titleText.fontSize = 32;
            titleText.alignment = TextAlignment.Center;
            titleText.anchor = TextAnchor.MiddleCenter;

            // Stats
            var statsObj = new GameObject("Stats");
            statsObj.transform.SetParent(panelRoot.transform);
            statsObj.transform.localPosition = new Vector3(0, 0.5f, 0);
            statsText = statsObj.AddComponent<TextMesh>();
            statsText.fontSize = 16;
            statsText.color = Color.white;
            statsText.alignment = TextAlignment.Center;
            statsText.anchor = TextAnchor.MiddleCenter;

            // Buttons
            CreateButton("Retry", "1. Play Again", new Vector3(0, -3, 0));
            CreateButton("MainMenu", "2. Main Menu", new Vector3(0, -4.5f, 0));
        }

        private void CreateButton(string name, string text, Vector3 position)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(panelRoot.transform);
            btnObj.transform.localPosition = position;
            var tm = btnObj.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 20;
            tm.color = Color.white;
            tm.alignment = TextAlignment.Center;
            tm.anchor = TextAnchor.MiddleCenter;
        }

        public void Show(RunSnapshot snapshot, bool isVictory)
        {
            panelRoot.SetActive(true);

            titleText.text = isVictory ? "VICTORY!" : "GAME OVER";
            titleText.color = isVictory ? Color.yellow : Color.red;

            // Build stats text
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

            // Save training record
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
