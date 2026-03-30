using UnityEngine;
using UnityEngine.UI;
using FitRogue.Core;
using FitRogue.Combat;
using FitRogue.Data;
using FitRogue.Player;
using FitRogue.UI;

namespace FitRogue.Onboarding
{
    public class PracticeBattle : MonoBehaviour
    {
        private GameObject battleRoot;
        private Text statusText;
        private Text instructionText;
        private OnboardingManager onboardingManager;
        private bool isActive;
        private bool battleStarted;

        private void Awake()
        {
            CreateBattle();
            Hide();
        }

        private void CreateBattle()
        {
            battleRoot = UIBuilder.CreatePanel("PracticeBattlePanel", transform, UIBuilder.OverlayBg);

            UIBuilder.CreateTextAnchored("Title", battleRoot.transform,
                "Practice Battle", 28, UIBuilder.Gold,
                new Vector2(0, 0.8f), new Vector2(1, 0.92f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);

            var statusObj = UIBuilder.CreateTextAnchored("Status", battleRoot.transform,
                "", 24, UIBuilder.Accent,
                new Vector2(0.1f, 0.5f), new Vector2(0.9f, 0.75f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter, FontStyle.Bold);
            statusText = statusObj.GetComponent<Text>();

            var instrObj = UIBuilder.CreateTextAnchored("Instruction", battleRoot.transform,
                "", 18, UIBuilder.TextWhite,
                new Vector2(0.1f, 0.25f), new Vector2(0.9f, 0.5f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
            instructionText = instrObj.GetComponent<Text>();

            UIBuilder.CreateTextAnchored("SkipHint", battleRoot.transform,
                "Press SPACE to skip practice", 14, UIBuilder.TextDim,
                new Vector2(0.1f, 0.05f), new Vector2(0.9f, 0.18f),
                Vector2.zero, Vector2.zero,
                TextAnchor.MiddleCenter);
        }

        public void Show(OnboardingManager manager)
        {
            onboardingManager = manager;
            isActive = true;
            battleStarted = false;
            battleRoot.SetActive(true);

            statusText.text = "Practice Battle";
            instructionText.text = "Defeat the practice enemies!\nPress SPACE to start";

            GameManager.Instance.SetState(GameState.Playing);
        }

        public void Hide()
        {
            isActive = false;
            battleRoot.SetActive(false);
        }

        private void Update()
        {
            if (!isActive) return;

            if (!battleStarted)
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    battleStarted = true;
                    SpawnPracticeEnemies();
                    statusText.text = "Defeat all enemies!";
                    instructionText.text = "Use skills with keys 1-5\nPress SPACE to auto-complete";
                }
                return;
            }

            var enemies = FindObjectsOfType<EnemyController>();
            if (enemies.Length == 0)
            {
                Debug.Log("[PracticeBattle] All practice enemies defeated!");
                statusText.text = "Victory!";
                instructionText.text = "Practice complete!";
                onboardingManager.CompletePracticeBattle();
                Hide();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                foreach (var enemy in enemies)
                {
                    Destroy(enemy.gameObject);
                }
                Debug.Log("[PracticeBattle] Practice skipped!");
                onboardingManager.CompletePracticeBattle();
                Hide();
            }
        }

        private void SpawnPracticeEnemies()
        {
            for (int i = 0; i < 3; i++)
            {
                var enemyObj = new GameObject($"PracticeEnemy_{i}");
                enemyObj.transform.SetParent(FindGameObject("Enemies")?.transform);
                enemyObj.transform.position = new Vector3(-3f + i * 3f, 3f, 0);

                var controller = enemyObj.AddComponent<EnemyController>();

                var weakDef = new EnemyDefinition
                {
                    id = "practice",
                    name = "Practice Dummy",
                    baseHp = 20f,
                    moveSpeed = 0.5f,
                    attackDamage = 1f,
                    attackInterval = 3f
                };

                controller.Initialize("practice", weakDef, 0.5f, 0.5f);
            }
        }

        private GameObject FindGameObject(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) go = new GameObject(name);
            return go;
        }
    }
}
