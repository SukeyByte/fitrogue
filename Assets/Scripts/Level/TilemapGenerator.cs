using UnityEngine;
using FitRogue.Data;

namespace FitRogue.Level
{
    public class TilemapGenerator : MonoBehaviour
    {
        public void GenerateLevel(LevelDefinition level)
        {
            ClearExisting();

            // 解析颜色
            Color groundColor;
            Color groundColorAlt;
            ColorUtility.TryParseHtmlString(level.groundColor, out groundColor);
            ColorUtility.TryParseHtmlString(level.groundColorAlt, out groundColorAlt);

            // 创建地面
            CreateGround(level, groundColor, groundColorAlt);

            // 创建边界
            CreateBorders(level);

            // 创建装饰
            CreateDecorations(level);
        }

        private void CreateGround(LevelDefinition level, Color color1, Color color2)
        {
            var ground = new GameObject("Ground");
            ground.transform.SetParent(transform);

            float halfW = level.mapWidth * 0.5f;
            float halfH = level.mapHeight * 0.5f;

            for (int x = 0; x < level.mapWidth; x++)
            {
                for (int y = 0; y < level.mapHeight; y++)
                {
                    var tile = new GameObject($"Tile_{x}_{y}");
                    tile.transform.SetParent(ground.transform);
                    tile.transform.position = new Vector3(x - halfW, y - halfH, 0);

                    var renderer = tile.AddComponent<SpriteRenderer>();
                    var color = (x + y) % 2 == 0 ? color1 : color2;

                    var texture = new Texture2D(1, 1);
                    texture.SetPixel(0, 0, color);
                    texture.Apply();
                    texture.filterMode = FilterMode.Point;

                    var sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
                    renderer.sprite = sprite;
                    renderer.sortingOrder = -1;
                }
            }
        }

        private void CreateBorders(LevelDefinition level)
        {
            var borders = new GameObject("Borders");
            borders.transform.SetParent(transform);

            Color wallColor = new Color(0.3f, 0.3f, 0.3f);
            float halfW = level.mapWidth * 0.5f;
            float halfH = level.mapHeight * 0.5f;

            // 四面墙
            CreateWall(borders, "Wall_Top", new Vector3(0, halfH + 0.5f, 0), level.mapWidth + 2, 1, wallColor);
            CreateWall(borders, "Wall_Bottom", new Vector3(0, -halfH - 0.5f, 0), level.mapWidth + 2, 1, wallColor);
            CreateWall(borders, "Wall_Left", new Vector3(-halfW - 0.5f, 0, 0), 1, level.mapHeight + 2, wallColor);
            CreateWall(borders, "Wall_Right", new Vector3(halfW + 0.5f, 0, 0), 1, level.mapHeight + 2, wallColor);
        }

        private void CreateWall(GameObject parent, string name, Vector3 pos, float width, float height, Color color)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent.transform);
            wall.transform.position = pos;
            wall.layer = LayerMask.NameToLayer("Obstacle");

            var renderer = wall.AddComponent<SpriteRenderer>();
            int w = Mathf.RoundToInt(width);
            int h = Mathf.RoundToInt(height);
            var texture = new Texture2D(w, h);
            var pixels = new Color32[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            texture.filterMode = FilterMode.Point;

            var sprite = Sprite.Create(texture, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 1);
            renderer.sprite = sprite;
            renderer.sortingOrder = 0;

            var collider = wall.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(w, h);
        }

        private void CreateDecorations(LevelDefinition level)
        {
            if (level.decorationColors == null || level.decorationColors.Count == 0) return;

            var deco = new GameObject("Decorations");
            deco.transform.SetParent(transform);

            float halfW = level.mapWidth * 0.5f;
            float halfH = level.mapHeight * 0.5f;
            int decoCount = Mathf.RoundToInt(level.mapWidth * level.mapHeight * 0.02f);

            for (int i = 0; i < decoCount; i++)
            {
                var colorStr = level.decorationColors[Random.Range(0, level.decorationColors.Count)];
                Color decoColor;
                ColorUtility.TryParseHtmlString(colorStr, out decoColor);

                var obj = new GameObject($"Deco_{i}");
                obj.transform.SetParent(deco.transform);
                obj.transform.position = new Vector3(
                    Random.Range(-halfW + 2, halfW - 2),
                    Random.Range(-halfH + 2, halfH - 2),
                    0
                );

                var renderer = obj.AddComponent<SpriteRenderer>();
                var texture = new Texture2D(1, 1);
                texture.SetPixel(0, 0, decoColor);
                texture.Apply();
                texture.filterMode = FilterMode.Point;

                var sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
                renderer.sprite = sprite;
                renderer.sortingOrder = 0;
            }
        }

        private void ClearExisting()
        {
            while (transform.childCount > 0)
            {
                DestroyImmediate(transform.GetChild(0).gameObject);
            }
        }
    }
}
