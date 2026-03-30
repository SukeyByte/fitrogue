using UnityEngine;
using FitRogue.Core;
using FitRogue.Camera;

namespace FitRogue.Player
{
    public class PlayerSpawner : MonoBehaviour
    {
        public GameObject playerPrefab;
        private DynamicCamera dynamicCamera;

        public void SpawnPlayers(GameMode mode)
        {
            dynamicCamera = FindObjectOfType<DynamicCamera>();
            if (dynamicCamera != null)
                dynamicCamera.ClearTargets();

            int count = mode == GameMode.SinglePlayer ? 1 : 2;
            float spacing = 2f;

            for (int i = 0; i < count; i++)
            {
                var playerObj = new GameObject($"Player_{i + 1}");
                playerObj.transform.SetParent(FindGameObject("Players")?.transform);
                playerObj.transform.position = new Vector3(
                    (i - (count - 1) * 0.5f) * spacing,
                    0, 0
                );

                var entity = playerObj.AddComponent<PlayerEntity>();
                var controller = playerObj.AddComponent<PlayerController>();
                controller.Initialize(i + 1);

                // Assign input provider
                var inputProvider = CreateInputProvider(i + 1);
                controller.SetInputProvider(inputProvider);

                // Initial warmup skills
                var warmupPool = ConfigManager.Instance.Skills.warmupPool;
                int startSkills = Mathf.Min(2, warmupPool.Count);
                for (int s = 0; s < startSkills; s++)
                {
                    entity.skills.Add(new SkillInstance
                    {
                        skillId = warmupPool[s].id,
                        level = 1
                    });
                }

                if (dynamicCamera != null)
                    dynamicCamera.AddTarget(playerObj.transform);
            }
        }

        private IInputProvider CreateInputProvider(int playerIndex)
        {
            // Check if MediaPipe is available
            var mediaPipeSetup = FindObjectOfType<MediaPipeSetup>();
            if (mediaPipeSetup != null && mediaPipeSetup.IsInitialized)
            {
                var movementMapper = FindObjectOfType<MovementMapper>();
                if (movementMapper != null)
                {
                    var provider = new MediaPipeInputProvider(playerIndex, movementMapper);
                    Debug.Log($"[PlayerSpawner] Created MediaPipeInputProvider for P{playerIndex}");
                    return provider;
                }
            }

            // Fallback to keyboard
            Debug.Log($"[PlayerSpawner] Created KeyboardInputProvider for P{playerIndex}");
            return new KeyboardInputProvider(playerIndex);
        }

        private GameObject FindGameObject(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) go = new GameObject(name);
            return go;
        }
    }
}
