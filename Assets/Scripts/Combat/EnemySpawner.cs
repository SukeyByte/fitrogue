using UnityEngine;
using System.Collections.Generic;
using FitRogue.Core;
using FitRogue.Data;

namespace FitRogue.Combat
{
    public class EnemySpawner : MonoBehaviour
    {
        public System.Action<int> OnWaveComplete;
        public System.Action OnAllWavesComplete;

        private List<EnemyController> aliveEnemies = new List<EnemyController>();
        private int spawnedCount;
        private int targetCount;
        private float spawnTimer;
        private float spawnInterval;
        private float hpMultiplier = 1f;
        private float speedMultiplier = 1f;
        private LevelDefinition currentLevel;
        private bool isBossWave = false;

        private UnityEngine.Camera mainCamera;

        public void StartWave(int waveIndex, LevelDefinition level)
        {
            currentLevel = level;
            mainCamera = UnityEngine.Camera.main;
            var waveConfig = ConfigManager.Instance.Waves.waves[waveIndex];
            var modeMultipliers = GameManager.Instance.GetCurrentMultipliers();

            isBossWave = waveConfig.monsterCount == 1 && waveIndex == ConfigManager.Instance.Waves.waves.Count - 1;

            targetCount = Mathf.RoundToInt(waveConfig.monsterCount * modeMultipliers.monsterCountMultiplier);
            spawnInterval = waveConfig.spawnInterval;
            hpMultiplier = waveConfig.hpMultiplier * modeMultipliers.monsterHpMultiplier * level.difficultyMultiplier;
            speedMultiplier = 1f;
            spawnedCount = 0;
            spawnTimer = 0f;
            aliveEnemies.Clear();

            if (isBossWave)
            {
                SpawnBoss();
            }
        }

        private void Update()
        {
            if (isBossWave || spawnedCount >= targetCount) return;

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0)
            {
                SpawnEnemy();
                spawnTimer = spawnInterval;
            }
        }

        private void SpawnEnemy()
        {
            if (currentLevel == null || currentLevel.enemyTypes.Count == 0) return;

            string enemyType = currentLevel.enemyTypes[Random.Range(0, currentLevel.enemyTypes.Count)];
            var enemyDef = ConfigManager.Instance.GetEnemy(enemyType);
            if (enemyDef == null) return;

            var enemyObj = new GameObject($"Enemy_{enemyType}_{spawnedCount}");
            enemyObj.transform.SetParent(FindContainers("Enemies")?.transform);
            enemyObj.transform.position = GetSpawnPosition();

            var controller = enemyObj.AddComponent<EnemyController>();
            controller.Initialize(enemyType, enemyDef, hpMultiplier, speedMultiplier);
            controller.OnDeath += OnEnemyDeath;

            aliveEnemies.Add(controller);
            spawnedCount++;
        }

        private void SpawnBoss()
        {
            string bossType = currentLevel.bossType;
            var bossDef = ConfigManager.Instance.GetEnemy(bossType);
            if (bossDef == null) return;

            var modeMultipliers = GameManager.Instance.GetCurrentMultipliers();
            float bossHpMult = hpMultiplier * modeMultipliers.bossHpMultiplier;

            var bossObj = new GameObject($"Boss_{bossType}");
            bossObj.transform.SetParent(FindContainers("Enemies")?.transform);
            bossObj.transform.position = new Vector3(0, 8, 0);

            var controller = bossObj.AddComponent<EnemyController>();
            controller.Initialize(bossType, bossDef, bossHpMult, speedMultiplier);
            controller.OnDeath += OnEnemyDeath;

            aliveEnemies.Add(controller);
            spawnedCount = 1;
        }

        private Vector3 GetSpawnPosition()
        {
            float camHeight = mainCamera.orthographicSize;
            float camWidth = camHeight * mainCamera.aspect;
            Vector3 camPos = mainCamera.transform.position;

            int side = Random.Range(0, 4);
            return side switch
            {
                0 => new Vector3(camPos.x + Random.Range(-camWidth, camWidth), camPos.y + camHeight + 2, 0),
                1 => new Vector3(camPos.x + Random.Range(-camWidth, camWidth), camPos.y - camHeight - 2, 0),
                2 => new Vector3(camPos.x - camWidth - 2, camPos.y + Random.Range(-camHeight, camHeight), 0),
                _ => new Vector3(camPos.x + camWidth + 2, camPos.y + Random.Range(-camHeight, camHeight), 0)
            };
        }

        private void OnEnemyDeath(EnemyController enemy)
        {
            aliveEnemies.Remove(enemy);
            if (aliveEnemies.Count == 0 && spawnedCount >= targetCount)
            {
                int waveIndex = GameManager.Instance.currentWaveIndex;
                OnWaveComplete?.Invoke(waveIndex);
            }
        }

        private GameObject FindContainers(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) go = new GameObject(name);
            return go;
        }
    }
}
