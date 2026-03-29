using UnityEngine;
using UnityEngine.UI;
using FitRogue.Camera;
using FitRogue.Core;

namespace FitRogue.UI
{
    /// <summary>
    /// 在游戏画面角落显示摄像头画面小窗。
    /// 使用 RawImage 组件程序化创建 UI。
    /// </summary>
    public class CameraPreviewUI : MonoBehaviour
    {
        [Header("Layout")]
        [Range(0.05f, 0.3f)]
        public float screenWidthRatio = 0.15f;
        public bool showOnLeft = true;

        private GameObject previewRoot;
        private RawImage previewImage;
        private Canvas parentCanvas;
        private bool isVisible;

        private void Awake()
        {
            CreateUI();
            Hide();
        }

        private void CreateUI()
        {
            // Find or create canvas
            parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas == null)
            {
                var canvasObj = new GameObject("PreviewCanvas");
                canvasObj.transform.SetParent(transform);
                parentCanvas = canvasObj.AddComponent<Canvas>();
                parentCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
            }

            // Preview root
            previewRoot = new GameObject("CameraPreview");
            previewRoot.transform.SetParent(parentCanvas.transform, false);

            // Position in corner
            var rectTransform = previewRoot.AddComponent<RectTransform>();
            float width = Screen.width * screenWidthRatio;
            float height = width * 0.75f; // 4:3 aspect
            rectTransform.sizeDelta = new Vector2(width, height);

            float margin = 10f;
            float xPos = showOnLeft ? margin + width * 0.5f : Screen.width - margin - width * 0.5f;
            rectTransform.anchorMin = new Vector2(0, 1);
            rectTransform.anchorMax = new Vector2(0, 1);
            rectTransform.pivot = new Vector2(0.5f, 1f);
            rectTransform.anchoredPosition = new Vector2(xPos, -margin);

            // Background
            var bgImage = previewRoot.AddComponent<Image>();
            bgImage.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);

            // Camera feed image
            var imageObj = new GameObject("FeedImage");
            imageObj.transform.SetParent(previewRoot.transform, false);
            var imgRect = imageObj.AddComponent<RectTransform>();
            imgRect.anchorMin = Vector2.zero;
            imgRect.anchorMax = Vector2.one;
            imgRect.offsetMin = new Vector2(2, 2);
            imgRect.offsetMax = new Vector2(-2, -2);

            previewImage = imageObj.AddComponent<RawImage>();
            previewImage.color = Color.black;

            // Border outline
            var outline = previewRoot.AddComponent<Outline>();
            outline.effectColor = Color.white;
            outline.effectDistance = new Vector2(1, -1);
        }

        public void Show()
        {
            isVisible = true;
            previewRoot.SetActive(true);

            var camMgr = CameraManager.Instance;
            if (camMgr != null && camMgr.IsRunning)
            {
                previewImage.texture = camMgr.GetCameraTexture();
            }
        }

        public void Hide()
        {
            isVisible = false;
            previewRoot.SetActive(false);
        }

        private void Update()
        {
            if (!isVisible) return;

            // Update texture if camera is running
            var camMgr = CameraManager.Instance;
            if (camMgr != null && camMgr.IsRunning && previewImage.texture == null)
            {
                previewImage.texture = camMgr.GetCameraTexture();
            }

            // Auto-show/hide based on game state
            if (GameManager.Instance != null)
            {
                bool shouldShow = GameManager.Instance.currentState == GameState.Playing
                    || GameManager.Instance.currentState == GameState.Boss
                    || GameManager.Instance.currentState == GameState.Calibration;

                if (shouldShow && !isVisible)
                    Show();
                else if (!shouldShow && isVisible)
                    Hide();
            }
        }
    }
}
