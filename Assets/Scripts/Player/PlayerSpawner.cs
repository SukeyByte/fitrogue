using UnityEngine;

namespace FitRogue.Player
{
    public class PlayerSpawner : MonoBehaviour
    {
        public GameObject playerPrefab;
        private DynamicCamera dynamicCamera;

        public void SpawnPlayers(GameMode mode)
        {
            dynamicCamera = FindObjectOfType<DynamicCamera>();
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

                // 初始技能：每人给2个热身技能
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

                dynamicCamera.AddTarget(playerObj.transform);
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
