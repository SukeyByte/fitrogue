using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;

namespace FitRogue.UI
{
    public class TrainingRecordPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private Text recordsText;
        private bool isVisible;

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
            panelRoot = UIBuilder.CreatePanel("TrainingRecordPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Neon title
            UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "TRAINING RECORDS", 34, UIBuilder.NeonYellow,
                new Vector2(0, 0.84f), new Vector2(1, 0.96f));
            UIBuilder.CreateTitleDecor(panelRoot.transform, 0.84f, UIBuilder.NeonYellow);

            // Records area — neon frame
            var recordsFrame = UIBuilder.CreateNeonFrame("RecordsFrame", panelRoot.transform,
                new Vector2(0.06f, 0.12f), new Vector2(0.94f, 0.80f),
                Vector2.zero, Vector2.zero,
                new Color(UIBuilder.NeonYellow.r, UIBuilder.NeonYellow.g, UIBuilder.NeonYellow.b, 0.12f),
                UIBuilder.BgDark);

            var recObj = UIBuilder.CreateTextAnchored("RecordsText", recordsFrame.transform,
                "", 14, UIBuilder.TextWhite,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(16, 8), new Vector2(-16, -8),
                TextAnchor.UpperLeft);
            recordsText = recObj.GetComponent<Text>();

            // Back button
            UIBuilder.CreateNeonButton("BtnBack", "[ ESC ]  BACK", panelRoot.transform,
                0.03f, 0.06f, 0.28f, 0.72f,
                () => { Hide(); FindObjectOfType<MainMenuPanel>()?.Show(); },
                UIBuilder.TextDim);
        }

        public void Show()
        {
            isVisible = true;
            panelRoot.SetActive(true);
            LoadRecords();
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);
        }

        private void LoadRecords()
        {
            if (DataPersistenceManager.Instance == null)
            {
                recordsText.text = "  Data system not available.";
                return;
            }

            var records = DataPersistenceManager.Instance.LoadTrainingRecords();
            if (records == null || records.records.Count == 0)
            {
                recordsText.text =
                    "\n  <b>No training records yet.</b>\n\n" +
                    "  Play a game to see your\n" +
                    "  workout history!\n\n" +
                    "  Each session tracks:\n" +
                    "   - Duration and calories\n" +
                    "   - Enemies and score\n" +
                    "   - Skills and total reps";
                return;
            }

            string display = "";
            int count = Mathf.Min(records.records.Count, 10);

            for (int i = records.records.Count - 1; i >= records.records.Count - count; i--)
            {
                var r = records.records[i];
                int num = records.records.Count - i;

                display += $"\n  <b>#{num}  {r.date}</b>\n\n";
                display += $"    Mode:  {(r.mode == GameMode.SinglePlayer ? "Solo" : "Co-op")}\n";
                display += $"    Levels:  {r.levelsCompleted}    Kills:  {r.enemiesKilled}\n";
                display += $"    Calories:  {r.estimatedCalories:F1}    Score:  {r.score}\n";
                if (r.totalReps > 0)
                    display += $"    Total Reps:  {r.totalReps}\n";
                display += "\n";
            }

            recordsText.text = display.TrimEnd('\n');
        }

        private void Update()
        {
            if (!isVisible) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Hide();
                FindObjectOfType<MainMenuPanel>()?.Show();
            }
        }
    }
}
