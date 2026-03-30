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
            // Dark overlay
            panelRoot = UIBuilder.CreatePanel("PauseMenu", transform, UIBuilder.OverlayBg);

            // Title
            UIBuilder.CreateTextAnchored("Title", panelRoot.transform,
                "PAUSED", 42, UIBuilder.TextWhite,
                new Vector2(0, 0.65f), new Vector2(1, 0.85f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            // Buttons
            CreateMenuButton("Resume", "1  Resume", 0.5f, () => { Hide(); GameManager.Instance.SetState(GameState.Playing); });
            CreateMenuButton("Restart", "2  Restart", 0.38f, () => { Hide(); GameManager.Instance.StartNewGame(); });
            CreateMenuButton("Quit", "3  Main Menu", 0.26f, () => { Hide(); GameManager.Instance.SetState(GameState.Menu); });
        }

        private void CreateMenuButton(string name, string text, float center, UnityEngine.Events.UnityAction onClick)
        {
            var btnObj = new GameObject(name);
            btnObj.transform.SetParent(panelRoot.transform, false);

            var rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.3f, center - 0.04f);
            rect.anchorMax = new Vector2(0.7f, center + 0.04f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var bg = btnObj.AddComponent<Image>();
            bg.color = UIBuilder.ButtonBg;

            var button = btnObj.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            button.colors = colors;

            var textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);

            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var uiText = textObj.AddComponent<Text>();
            uiText.text = text;
            uiText.font = UIBuilder.GetFont();
            uiText.fontSize = 22;
            uiText.color = UIBuilder.TextWhite;
            uiText.alignment = TextAnchor.MiddleCenter;

            var outline = textObj.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, 0.4f);
            outline.effectDistance = new Vector2(1, -1);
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
                GameManager.Instance.SetState(GameState.Menu);
            }
        }
    }
}
