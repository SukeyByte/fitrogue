using UnityEngine;
using System.Collections;

namespace FitRogue.Core
{
    public class SafetyReminder : MonoBehaviour
    {
        private float gameStartTime;
        private float lastHydrationReminder;
        private const float HYDRATION_INTERVAL = 600f; // 10 minutes

        public System.Action<string> OnSafetyMessage;

        public void StartSession()
        {
            gameStartTime = Time.time;
            lastHydrationReminder = Time.time;
            ShowMessage("Game starting! Remember to warm up first!");
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.currentState != GameState.Playing) return;

            // Hydration reminder
            if (Time.time - lastHydrationReminder >= HYDRATION_INTERVAL)
            {
                lastHydrationReminder = Time.time;
                ShowMessage("Remember to hydrate! Take a sip of water.");
            }
        }

        private void ShowMessage(string message)
        {
            Debug.Log($"[Safety] {message}");
            OnSafetyMessage?.Invoke(message);
        }

        public void OnGameEnd()
        {
            float duration = Time.time - gameStartTime;
            if (duration > 300f) // 5 minutes
            {
                ShowMessage("Great workout! Remember to stretch and cool down.");
            }
        }
    }
}
