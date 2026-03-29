using UnityEngine;

namespace FitRogue.Camera
{
    public class CameraManager : MonoBehaviour
    {
        public static CameraManager Instance { get; private set; }

        public System.Action<Texture> OnCameraStarted;
        public System.Action OnCameraStopped;

        [Header("Settings")]
        public int requestedWidth = 640;
        public int requestedHeight = 480;
        public int requestedFPS = 30;
        public bool mirrorHorizontal = true;

        public WebCamTexture CameraTexture { get; private set; }
        public bool IsRunning => CameraTexture != null && CameraTexture.isPlaying;

        private int selectedDeviceIndex = -1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void StartFrontCamera()
        {
            if (IsRunning) return;

            WebCamDevice[] devices = WebCamTexture.devices;
            if (devices.Length == 0)
            {
                Debug.LogError("[CameraManager] No camera devices found");
                return;
            }

            // Find front-facing camera
            string deviceName = "";
            for (int i = 0; i < devices.Length; i++)
            {
                if (devices[i].isFrontFacing)
                {
                    deviceName = devices[i].name;
                    selectedDeviceIndex = i;
                    break;
                }
            }

            // Fallback to first camera if no front-facing found
            if (string.IsNullOrEmpty(deviceName))
            {
                deviceName = devices[0].name;
                selectedDeviceIndex = 0;
                Debug.LogWarning("[CameraManager] No front camera found, using default");
            }

            CameraTexture = new WebCamTexture(deviceName, requestedWidth, requestedHeight, requestedFPS);
            CameraTexture.Play();

            Debug.Log($"[CameraManager] Camera started: {deviceName} ({CameraTexture.width}x{CameraTexture.height})");
            OnCameraStarted?.Invoke(CameraTexture);
        }

        public void StopCamera()
        {
            if (CameraTexture == null) return;

            CameraTexture.Stop();
            Debug.Log("[CameraManager] Camera stopped");
            OnCameraStopped?.Invoke();
        }

        public Texture GetCameraTexture()
        {
            return CameraTexture;
        }

        void OnDestroy()
        {
            StopCamera();
        }
    }
}
