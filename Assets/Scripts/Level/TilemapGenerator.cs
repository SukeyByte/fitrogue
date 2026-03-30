using UnityEngine;
using System.Collections.Generic;
using FitRogue.Data;

namespace FitRogue.Level
{
    public class TilemapGenerator : MonoBehaviour
    {
        [Header("Chunk Settings")]
        public int chunkSize = 16;
        public int viewDistance = 3;
        [Range(0.5f, 2f)]
        public float removeDistanceMultiplier = 1.5f;

        private Dictionary<Vector2Int, GameObject> chunks = new Dictionary<Vector2Int, GameObject>();
        private LevelDefinition currentLevel;
        private Color groundColor;
        private Color groundColorAlt;
        private Transform playerTransform;
        private Vector2Int lastPlayerChunk;
        private bool initialized = false;

        // Shared sprites - created once, reused across all chunks
        private Sprite groundSprite;
        private Sprite groundAltSprite;
        private Sprite decoSprite;

        public void GenerateLevel(LevelDefinition level)
        {
            ClearExisting();
            currentLevel = level;

            ColorUtility.TryParseHtmlString(level.groundColor, out groundColor);
            ColorUtility.TryParseHtmlString(level.groundColorAlt, out groundColorAlt);

            CreateSharedSprites();
            initialized = true;

            // Find player
            var player = FindObjectOfType<FitRogue.Player.PlayerEntity>();
            if (player != null)
                playerTransform = player.transform;

            GenerateChunksAround(Vector2Int.zero);
            lastPlayerChunk = Vector2Int.zero;
        }

        private void CreateSharedSprites()
        {
            groundSprite = CreateSolidSprite(groundColor);
            groundAltSprite = CreateSolidSprite(groundColorAlt);
            decoSprite = CreateSolidSprite(new Color(0.3f, 0.5f, 0.3f, 1f));
        }

        private Sprite CreateSolidSprite(Color color, int size = 1)
        {
            var texture = new Texture2D(size, size);
            var pixels = new Color32[size * size];
            var c32 = color;
            for (int i = 0; i < pixels.Length; i++) pixels[i] = c32;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void Update()
        {
            if (!initialized || currentLevel == null) return;

            // Find player if not set
            if (playerTransform == null)
            {
                var player = FindObjectOfType<FitRogue.Player.PlayerEntity>();
                if (player != null)
                    playerTransform = player.transform;
                else return;
            }

            Vector2Int playerChunk = new Vector2Int(
                Mathf.FloorToInt(playerTransform.position.x / chunkSize),
                Mathf.FloorToInt(playerTransform.position.y / chunkSize)
            );

            if (playerChunk != lastPlayerChunk)
            {
                lastPlayerChunk = playerChunk;
                GenerateChunksAround(playerChunk);
                RemoveDistantChunks(playerChunk);
            }
        }

        private void GenerateChunksAround(Vector2Int center)
        {
            for (int dx = -viewDistance; dx <= viewDistance; dx++)
            {
                for (int dy = -viewDistance; dy <= viewDistance; dy++)
                {
                    var chunkCoord = new Vector2Int(center.x + dx, center.y + dy);
                    if (!chunks.ContainsKey(chunkCoord))
                    {
                        GenerateChunk(chunkCoord);
                    }
                }
            }
        }

        private void GenerateChunk(Vector2Int coord)
        {
            var chunkObj = new GameObject($"Chunk_{coord.x}_{coord.y}");
            chunkObj.transform.SetParent(transform);

            float offsetX = coord.x * chunkSize;
            float offsetY = coord.y * chunkSize;

            // Single ground tile for the whole chunk using shared sprite
            var ground = new GameObject("Ground");
            ground.transform.SetParent(chunkObj.transform);
            ground.transform.position = new Vector3(
                offsetX + chunkSize * 0.5f,
                offsetY + chunkSize * 0.5f,
                0
            );

            var groundRenderer = ground.AddComponent<SpriteRenderer>();
            groundRenderer.sprite = groundSprite;
            groundRenderer.sortingOrder = -1;
            ground.transform.localScale = new Vector3(chunkSize, chunkSize, 1);

            // Checkerboard overlay for subtle variation
            if ((Mathf.Abs(coord.x) + Mathf.Abs(coord.y)) % 2 == 1)
            {
                var overlay = new GameObject("Overlay");
                overlay.transform.SetParent(chunkObj.transform);
                overlay.transform.position = new Vector3(
                    offsetX + chunkSize * 0.5f,
                    offsetY + chunkSize * 0.5f,
                    0
                );
                var overlayRenderer = overlay.AddComponent<SpriteRenderer>();
                overlayRenderer.sprite = groundAltSprite;
                overlayRenderer.sortingOrder = -1;
                overlayRenderer.color = new Color(1, 1, 1, 0.15f); // very subtle tint
                overlay.transform.localScale = new Vector3(chunkSize, chunkSize, 1);
            }

            // Decorations - sparse, based on chunk seed
            CreateChunkDecorations(chunkObj, coord);

            chunks[coord] = chunkObj;
        }

        private void CreateChunkDecorations(GameObject chunkObj, Vector2Int coord)
        {
            if (currentLevel?.decorationColors == null || currentLevel.decorationColors.Count == 0) return;

            float offsetX = coord.x * chunkSize;
            float offsetY = coord.y * chunkSize;

            var rng = new System.Random(coord.x * 73856093 ^ coord.y * 19349663);
            int decoCount = 2;

            for (int i = 0; i < decoCount; i++)
            {
                var colorStr = currentLevel.decorationColors[rng.Next(currentLevel.decorationColors.Count)];
                Color decoColor;
                ColorUtility.TryParseHtmlString(colorStr, out decoColor);

                var obj = new GameObject($"Deco_{i}");
                obj.transform.SetParent(chunkObj.transform);
                obj.transform.position = new Vector3(
                    offsetX + rng.Next(chunkSize),
                    offsetY + rng.Next(chunkSize),
                    0
                );

                var renderer = obj.AddComponent<SpriteRenderer>();
                renderer.sprite = decoSprite;
                renderer.sortingOrder = 0;
            }
        }

        private void RemoveDistantChunks(Vector2Int playerChunk)
        {
            int removeDist = Mathf.CeilToInt(viewDistance * removeDistanceMultiplier);
            var toRemove = new List<Vector2Int>();

            foreach (var kvp in chunks)
            {
                int dx = Mathf.Abs(kvp.Key.x - playerChunk.x);
                int dy = Mathf.Abs(kvp.Key.y - playerChunk.y);
                if (dx > removeDist || dy > removeDist)
                {
                    toRemove.Add(kvp.Key);
                }
            }

            foreach (var coord in toRemove)
            {
                if (chunks.TryGetValue(coord, out var chunkObj))
                {
                    Destroy(chunkObj);
                    chunks.Remove(coord);
                }
            }
        }

        private void ClearExisting()
        {
            foreach (var kvp in chunks)
            {
                if (kvp.Value != null)
                    Destroy(kvp.Value);
            }
            chunks.Clear();

            while (transform.childCount > 0)
            {
                DestroyImmediate(transform.GetChild(0).gameObject);
            }

            currentLevel = null;
            playerTransform = null;
            initialized = false;
        }
    }
}
