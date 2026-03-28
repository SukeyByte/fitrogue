using UnityEngine;

namespace FitRogue.Player
{
    [RequireComponent(typeof(PlayerEntity))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerEntity entity;
        private SpriteRenderer spriteRenderer;
        private float moveSpeed;

        // 键盘占位：P1 用 WASD，P2 用方向键
        private string hAxis;
        private string vAxis;

        public System.Action<PlayerController> OnSkillActivated;

        private void Awake()
        {
            entity = GetComponent<PlayerEntity>();
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        public void Initialize(int playerIndex)
        {
            entity.Initialize(playerIndex, GameManager.Instance.gameMode);
            moveSpeed = ConfigManager.Instance.PlayerConfig.moveSpeed;

            // 占位：用方块代表角色
            CreatePlaceholderSprite(playerIndex);

            // 设置输入轴
            hAxis = playerIndex == 1 ? "Horizontal" : "Horizontal2";
            vAxis = playerIndex == 1 ? "Vertical" : "Vertical2";
        }

        private void CreatePlaceholderSprite(int index)
        {
            var texture = new Texture2D(32, 32);
            var color = index == 1 ? Color.cyan : Color.magenta;
            var pixels = new Color32[32 * 32];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
            spriteRenderer.sprite = sprite;
        }

        private void Update()
        {
            if (!entity.isAlive) return;
            HandleMovement();
            HandleSkillInput();
        }

        private void HandleMovement()
        {
            float h = Input.GetAxisRaw(hAxis);
            float v = Input.GetAxisRaw(vAxis);
            var movement = new Vector3(h, v, 0).normalized * moveSpeed * Time.deltaTime;
            transform.position += movement;
        }

        private void HandleSkillInput()
        {
            // P1: 数字键 1-5, P2: 小键盘 1-5
            // 后期替换为骨骼捕捉触发
            for (int i = 0; i < entity.skills.Count; i++)
            {
                bool pressed = false;
                if (entity.playerIndex == 1)
                    pressed = Input.GetKeyDown(KeyCode.Alpha1 + i);
                else
                    pressed = Input.GetKeyDown(KeyCode.Keypad1 + i);

                if (pressed)
                {
                    TryActivateSkill(i);
                }
            }
        }

        private void TryActivateSkill(int skillIndex)
        {
            if (skillIndex >= entity.skills.Count) return;
            var skill = entity.skills[skillIndex];
            if (skill.currentCooldown > 0) return;

            skill.currentCooldown = skill.ActualCooldown;
            OnSkillActivated?.Invoke(this);
        }

        private void FixedUpdate()
        {
            // 更新冷却
            foreach (var skill in entity.skills)
            {
                if (skill.currentCooldown > 0)
                    skill.currentCooldown -= Time.fixedDeltaTime;
            }
        }
    }
}
