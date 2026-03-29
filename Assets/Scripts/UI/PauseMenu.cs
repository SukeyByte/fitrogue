using UnityEngine;
using FitRogue.Core;

namespace FitRogue.UI
{
    public class PauseMenu : MonoBehaviour
    {
        private GameObject panelRoot;
        private bool isVisible;

        private void Awake()
        {
            CreatePanel();
            Hide();
        }

        private void CreatePanel()
        {
            panelRoot = new GameObject("PauseMenu");
            panelRoot.transform.SetParent(transform);

            // Title
            var titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panelRoot.transform);
            titleObj.transform.localPosition = new Vector3(0, 2, 0);
            var titleText = titleObj.AddComponent<TextMesh>();
            titleText.text = "PAUSED";
            titleText.fontSize = 32;
            titleText.color = Color.white;
            titleText.alignment = TextAlignment.Center;
            titleText.anchor = TextAnchor.MiddleCenter;

            // Buttons
            CreateButton("Resume", "1. Resume", new Vector3(0, 0, 0));
            CreateButton("Restart", "2. Restart", new Vector3(0, -1.5f, 0));
            CreateButton("Quit", "3. Main Menu", new Vector3(0, -3f, 0));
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

        public void Show()
        {
            isVisible = true;
            panelRoot.SetActive(true);
            Time.timeScale = 0f;
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);
            Time.timeScale = 1f;
        }

        private void Update()
        {
            // ESC key triggers pause
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isVisible)
                {
                    Hide();
                    GameManager.Instance.SetState(GameState.Playing);
                }
                else if (GameManager.Instance.currentState == GameState.Playing)
                {
                    GameManager.Instance.SetState(GameState.Paused);
                    Show();
                }
            }

            if (!isVisible) return;

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Hide();
                GameManager.Instance.SetState(GameState.Playing);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                Hide();
                GameManager.Instance.StartNewGame();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                Hide();
                GameManager.Instance.SetState(GameState.Menu);
            }
        }
    }
}
