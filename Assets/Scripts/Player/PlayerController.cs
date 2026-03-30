using UnityEngine;
using FitRogue.Core;

namespace FitRogue.Player
{
    [RequireComponent(typeof(PlayerEntity))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerEntity entity;
        private SpriteRenderer spriteRenderer;
        private Rigidbody2D rb;
        private float moveSpeed;
        private IInputProvider inputProvider;
        private Vector2 lastMoveDir = Vector2.right;
        private bool isKnockedBack;

        public System.Action<PlayerController, int> OnSkillActivated;

        public Vector2 FacingDirection => lastMoveDir;
        public bool IsKnockedBack => isKnockedBack;

        private void Awake()
        {
            entity = GetComponent<PlayerEntity>();
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

            // Physics setup
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.bodyType = RigidbodyType2D.Dynamic;

            var collider = gameObject.AddComponent<CircleCollider2D>();
            collider.radius = 0.4f;
            collider.isTrigger = false;

            gameObject.layer = 8; // Player layer
        }

        public void Initialize(int playerIndex)
        {
            entity.Initialize(playerIndex, GameManager.Instance.gameMode);
            moveSpeed = ConfigManager.Instance.PlayerConfig.moveSpeed;

            CreatePlaceholderSprite(playerIndex);
        }

        /// <summary>
        /// 设置输入源——支持 KeyboardInputProvider 或 MediaPipeInputProvider。
        /// </summary>
        public void SetInputProvider(IInputProvider provider)
        {
            inputProvider = provider;
            Debug.Log($"[PlayerController] Input provider set: {provider.GetType().Name}");
        }

        public IInputProvider GetInputProvider()
        {
            return inputProvider;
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
            if (isKnockedBack) return;
            if (inputProvider == null || !inputProvider.IsAvailable())
                return;

            var delta = inputProvider.GetMovementDelta();
            if (delta.sqrMagnitude < 0.0001f) return;

            var movement = (Vector2)delta * moveSpeed * Time.deltaTime;
            rb.MovePosition(rb.position + movement);

            // Track facing direction
            if (delta.x != 0 || delta.y != 0)
                lastMoveDir = delta.normalized;
        }

        public void ApplyKnockback(Vector2 direction, float force, float duration)
        {
            if (isKnockedBack) return;
            isKnockedBack = true;
            rb.velocity = direction * force;
            Invoke(nameof(EndKnockback), duration);
        }

        private void EndKnockback()
        {
            isKnockedBack = false;
            rb.velocity = Vector2.zero;
        }

        private void HandleSkillInput()
        {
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

            OnSkillActivated?.Invoke(this, skillIndex);
        }

        private void FixedUpdate()
        {
            foreach (var skill in entity.skills)
            {
                if (skill.currentCooldown > 0)
                    skill.currentCooldown -= Time.fixedDeltaTime;
            }
        }
    }
}
