using UnityEngine;
using FitRogue.Core;
using FitRogue.Combat;
using FitRogue.Data;
using FitRogue.Player;

namespace FitRogue.Onboarding
{
    public class PracticeBattle : MonoBehaviour
    {
        private GameObject battleRoot;
        private TextMesh statusText;
        private TextMesh instructionText;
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
            battleRoot = new GameObject("PracticeBattle");
            battleRoot.transform.SetParent(transform);

            var statusObj = new GameObject("Status");
            statusObj.transform.SetParent(battleRoot.transform);
            statusObj.transform.localPosition = new Vector3(0, 3f, 0);
            statusText = statusObj.AddComponent<TextMesh>();
            statusText.fontSize = 24;
            statusText.color = Color.yellow;
            statusText.alignment = TextAlignment.Center;
            statusText.anchor = TextAnchor.MiddleCenter;

            var instrObj = new GameObject("Instruction");
            instrObj.transform.SetParent(battleRoot.transform);
            instrObj.transform.localPosition = new Vector3(0, 1f, 0);
            instructionText = instrObj.AddComponent<TextMesh>();
            instructionText.fontSize = 16;
            instructionText.color = Color.white;
            instructionText.alignment = TextAlignment.Center;
            instructionText.anchor = TextAnchor.MiddleCenter;

            var skipObj = new GameObject("SkipHint");
            skipObj.transform.SetParent(battleRoot.transform);
            skipObj.transform.localPosition = new Vector3(0, -3f, 0);
            var skipTM = skipObj.AddComponent<TextMesh>();
            skipTM.text = "Press SPACE to skip practice";
            skipTM.fontSize = 12;
            skipTM.color = Color.gray;
            skipTM.alignment = TextAlignment.Center;
            skipTM.anchor = TextAnchor.MiddleCenter;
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

            // Check if all enemies are dead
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

            // Skip option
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
            // Spawn 3 weak practice enemies
            for (int i = 0; i < 3; i++)
            {
                var enemyObj = new GameObject($"PracticeEnemy_{i}");
                enemyObj.transform.SetParent(FindGameObject("Enemies")?.transform);
                enemyObj.transform.position = new Vector3(-3f + i * 3f, 3f, 0);

                var controller = enemyObj.AddComponent<EnemyController>();

                // Create weak enemy definition inline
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
