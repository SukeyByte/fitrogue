using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;
using FitRogue.Player;

namespace FitRogue.UI
{
    public class SettingsPanel : MonoBehaviour
    {
        private GameObject panelRoot;
        private Text infoText;
        private Text statusText;
        private bool isVisible;
        private bool awaitingResetConfirm;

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
            panelRoot = UIBuilder.CreatePanel("SettingsPanel", transform, UIBuilder.OverlayBg);
            UIBuilder.AddScanLines(panelRoot.transform);

            // Neon title
            UIBuilder.CreateNeonTitle("Title", panelRoot.transform,
                "SETTINGS", 38, UIBuilder.NeonMagenta,
                new Vector2(0, 0.84f), new Vector2(1, 0.95f));
            UIBuilder.CreateTitleDecor(panelRoot.transform, 0.84f, UIBuilder.NeonMagenta);

            // Profile info frame
            var infoFrame = UIBuilder.CreateNeonFrame("InfoFrame", panelRoot.transform,
                new Vector2(0.1f, 0.38f), new Vector2(0.9f, 0.78f),
                Vector2.zero, Vector2.zero,
                new Color(UIBuilder.NeonCyan.r, UIBuilder.NeonCyan.g, UIBuilder.NeonCyan.b, 0.15f),
                UIBuilder.BgDark);

            var infoObj = UIBuilder.CreateTextAnchored("InfoText", infoFrame.transform,
                "", 16, UIBuilder.TextWhite,
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(20, 10), new Vector2(-20, -10),
                TextAnchor.UpperLeft);
            infoText = infoObj.GetComponent<Text>();

            // Status text
            var statusObj = UIBuilder.CreateTextAnchored("StatusText", panelRoot.transform,
                "", 14, UIBuilder.NeonYellow,
                new Vector2(0.1f, 0.30f), new Vector2(0.9f, 0.38f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
            statusText = statusObj.GetComponent<Text>();

            // Buttons
            UIBuilder.CreateNeonButton("BtnReset", "[ 1 ]  RESET PROFILE", panelRoot.transform,
                0.21f, 0.06f, 0.22f, 0.78f,
                OnResetClicked, UIBuilder.Danger);

            UIBuilder.CreateNeonButton("BtnControls", "[ 2 ]  CONTROLS", panelRoot.transform,
                0.12f, 0.06f, 0.22f, 0.78f,
                OnControlsClicked, UIBuilder.NeonCyan);

            UIBuilder.CreateNeonButton("BtnBack", "[ ESC ]  BACK", panelRoot.transform,
                0.02f, 0.055f, 0.30f, 0.70f,
                OnBackClicked, UIBuilder.TextDim);
        }

        public void Show()
        {
            isVisible = true;
            awaitingResetConfirm = false;
            panelRoot.SetActive(true);
            RefreshProfileInfo();
        }

        public void Hide()
        {
            isVisible = false;
            panelRoot.SetActive(false);
        }

        private void RefreshProfileInfo()
        {
            var repo = new FitnessProfileRepository();
            var profile = repo.Load();

            if (profile == null)
            {
                infoText.text = "  No profile found.\n\n  Complete onboarding to create\n  your fitness profile.";
                return;
            }

            string injuries = profile.injuries != null && profile.injuries.Count > 0
                ? string.Join(", ", profile.injuries)
                : "None";

            infoText.text =
                $"  <b>FITNESS LEVEL</b>     {profile.level}\n\n" +
                $"  <b>INJURIES</b>          {injuries}\n\n" +
                $"  <b>ONBOARDING</b>        Complete\n\n" +
                $"  <b>GAME MODE</b>         {(GameManager.Instance.gameMode == GameMode.SinglePlayer ? "Solo" : "Co-op")}";
        }

        private void OnResetClicked()
        {
            awaitingResetConfirm = true;
            statusText.text = "Press [Y] to confirm  |  [N] to cancel";
            statusText.color = UIBuilder.Danger;
        }

        private void OnControlsClicked()
        {
            infoText.text =
                "  <b>MOVEMENT</b>\n\n" +
                "  WASD / Arrow Keys\n" +
                "  Body Tracking (if enabled)\n\n" +
                "  <b>SKILLS</b>\n\n" +
                "  Number Keys [1] - [5]\n\n" +
                "  <b>NAVIGATION</b>\n\n" +
                "  Number Keys to select\n" +
                "  [ESC] pause / go back";
        }

        private void OnBackClicked()
        {
            Hide();
            FindObjectOfType<MainMenuPanel>()?.Show();
        }

        private void Update()
        {
            if (!isVisible) return;

            if (awaitingResetConfirm)
            {
                if (Input.GetKeyDown(KeyCode.Y))
                {
                    PlayerPrefs.DeleteKey("FitnessProfile");
                    PlayerPrefs.DeleteKey("OnboardingComplete");
                    PlayerPrefs.DeleteKey("FitnessLevel");
                    PlayerPrefs.DeleteKey("TrainingRecords");
                    PlayerPrefs.Save();

                    awaitingResetConfirm = false;
                    statusText.text = "Profile reset! Restart to begin onboarding.";
                    statusText.color = UIBuilder.Success;
                    RefreshProfileInfo();
                }
                else if (Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.Escape))
                {
                    awaitingResetConfirm = false;
                    statusText.text = "";
                }
                return;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1)) OnResetClicked();
            else if (Input.GetKeyDown(KeyCode.Alpha2)) OnControlsClicked();
            else if (Input.GetKeyDown(KeyCode.Escape)) OnBackClicked();
        }
    }
}
