using UnityEngine;
using FitRogue.Core;
using FitRogue.Data;

namespace FitRogue.UI
{
    public class TrainingRecordPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private TextMesh titleText;
        private TextMesh recordsText;
        private bool isVisible;

        private void Awake()
        {
            CreatePanel();
            Hide();
        }

        private void CreatePanel()
        {
            panelRoot = new GameObject("TrainingRecordPanel");
            panelRoot.transform.SetParent(transform);

            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panelRoot.transform);
            titleObj.transform.localPosition = new Vector3(0, 3, 0);
            titleText = titleObj.AddComponent<TextMesh>();
            titleText.text = "Training Records";
            titleText.fontSize = 28;
            titleText.color = Color.white;
            titleText.alignment = TextAlignment.Center;
            titleText.anchor = TextAnchor.MiddleCenter;

            var recordsObj = new GameObject("Records");
            recordsObj.transform.SetParent(panelRoot.transform);
            recordsObj.transform.localPosition = new Vector3(0, 0.5f, 0);
            recordsText = recordsObj.AddComponent<TextMesh>();
            recordsText.fontSize = 12;
            recordsText.color = Color.white;
            recordsText.alignment = TextAlignment.Center;
            recordsText.anchor = TextAnchor.MiddleCenter;

            CreateButton("Back", "ESC. Back", new Vector3(0, -4, 0));
        }

        private void CreateButton(string name, string text, Vector3 position)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(panelRoot.transform);
            btnObj.transform.localPosition = position;
            var tm = btnObj.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 18;
            tm.color = Color.white;
            tm.alignment = TextAlignment.Center;
            tm.anchor = TextAnchor.MiddleCenter;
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
            if (DataPersistenceManager.Instance == null) return;

            var records = DataPersistenceManager.Instance.LoadTrainingRecords();
            if (records == null || records.records.Count == 0)
            {
                recordsText.text = "No records yet.\nPlay a game first!";
                return;
            }

            string display = "";
            int count = Mathf.Min(records.records.Count, 5);
            for (int i = records.records.Count - 1; i >= records.records.Count - count; i--)
            {
                var r = records.records[i];
                display += $"{r.date}\n";
                display += $"  Lvls: {r.levelsCompleted} Kills: {r.enemiesKilled}\n";
                display += $"  Cal: {r.estimatedCalories:F1} Score: {r.score}\n\n";
            }
            recordsText.text = display.TrimEnd('\n');
        }

        private void Update()
        {
            if (!isVisible) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Hide();
                var mainMenu = FindObjectOfType<MainMenuPanel>();
                if (mainMenu != null) mainMenu.Show();
            }
        }
    }
}
