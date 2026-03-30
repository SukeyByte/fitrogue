using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;

namespace FitRogue.UI
{
    public class PauseMenu : MonoBehaviour
    {
        private GameObject panelRoot;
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
            panelRoot = UIBuilder.CreatePanel("PauseMenu", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Neon paused title
            UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "PAUSED", 48, UIBuilder.NeonCyan,
                new Vector2(0, 0.65f), new Vector2(1, 0.82f));
            UIBuilder.CreateTitleDecor(panelRoot.transform, 0.65f, UIBuilder.NeonCyan);

            UIBuilder.CreateDivider("Div1", panelRoot.transform, 0.60f, 0.003f,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.2f));

            // Buttons
            UIBuilder.CreateNeonButton("Resume", "[ 1 ]  RESUME", panelRoot.transform,
                0.50f, 0.065f, 0.22f, 0.78f,
                () => { Hide(); GameManager.Instance.SetState(GameState.Playing); },
                UIBuilder.NeonGreen);

            UIBuilder.CreateNeonButton("Restart", "[ 2 ]  RESTART", panelRoot.transform,
                0.38f, 0.065f, 0.22f, 0.78f,
                () => { Hide(); GameManager.Instance.StartNewGame(); },
                UIBuilder.NeonYellow);

            UIBuilder.CreateNeonButton("Quit", "[ 3 ]  MAIN MENU", panelRoot.transform,
                0.26f, 0.065f, 0.22f, 0.78f,
                () => { Hide(); GameManager.Instance.ReturnToMenu(); },
                UIBuilder.Danger);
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
                GameManager.Instance.ReturnToMenu();
            }
        }
    }
}
