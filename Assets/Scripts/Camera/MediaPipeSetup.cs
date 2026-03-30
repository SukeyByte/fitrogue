using UnityEngine;
using System.Collections;
using System.Collections.Generic;

#if MEDIAPIPE_INSTALLED
using Mediapipe;
using Mediapipe.Tasks.Vision.PoseLandmarker;
using Mediapipe.Tasks.Components.Containers;
using Mediapipe.Unity.Experimental;
#endif

namespace FitRogue.Camera
{
    /// <summary>
    /// MediaPipe Pose Tracking initialization and lifecycle management.
    /// Uses MEDIAPIPE_INSTALLED conditional compilation.
    /// </summary>
    public class MediaPipeSetup : MonoBehaviour
    {
        public static MediaPipeSetup Instance { get; private set; }

        public System.Action OnInitialized;
        public System.Action<string> OnError;

        [Header("Tracking Settings")]
        [Range(0f, 1f)]
        public float minDetectionConfidence = 0.5f;
        [Range(0f, 1f)]
        public float minTrackingConfidence = 0.5f;
        public bool runningInEditor = true;

        [Header("Camera Settings")]
        public int webcamWidth = 1280;
        public int webcamHeight = 720;
        public int webcamFPS = 30;
        public string modelPath = "pose_landmarker_full.bytes";

        public bool IsInitialized { get; private set; }

        private SkeletonTracker skeletonTracker;
        private DualSkeletonTracker dualSkeletonTracker;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public IEnumerator Initialize()
        {
            Debug.Log("[MediaPipeSetup] Initializing pose tracking...");

#if MEDIAPIPE_INSTALLED
            yield return InitializeMediaPipe();
#else
            yield return InitializeEditorSimulation();
#endif
        }

#if MEDIAPIPE_INSTALLED
        // ---- Real MediaPipe integration using PoseLandmarker Tasks API ----

        private PoseLandmarker poseLandmarker;
        private WebCamTexture webcamTexture;
        private TextureFramePool textureFramePool;
        private Texture2D conversionTexture;
        private int numPoses = 1;
        private long timestampMs = 0;
        private bool detectionRunning = false;
        private readonly object resultLock = new object();
        private PoseLandmarkerResult latestResult;
        private bool hasNewResult = false;

        private IEnumerator InitializeMediaPipe()
        {
            runningInEditor = false;

            skeletonTracker = FindObjectOfType<SkeletonTracker>();
            dualSkeletonTracker = FindObjectOfType<DualSkeletonTracker>();

            // Determine number of poses from game mode
            var gm = Core.GameManager.Instance;
            numPoses = (gm != null && gm.gameMode == GameMode.MultiPlayer) ? 2 : 1;

            // Load model bytes from StreamingAssets
            Debug.Log($"[MediaPipeSetup] Loading model: {modelPath}");
            byte[] modelBytes = null;
            var fullPath = System.IO.Path.Combine(Application.streamingAssetsPath, modelPath);

#if UNITY_ANDROID && !UNITY_EDITOR
            // Android: StreamingAssets are inside the APK, use UnityWebRequest
            var unityWebRequest = UnityEngine.Networking.UnityWebRequest.Get(fullPath);
            unityWebRequest.SendWebRequest();
            yield return unityWebRequest;
            if (unityWebRequest.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
                modelBytes = unityWebRequest.downloadHandler.data;
#else
            // Desktop: direct file read
            if (System.IO.File.Exists(fullPath))
                modelBytes = System.IO.File.ReadAllBytes(fullPath);
#endif

            if (modelBytes == null || modelBytes.Length == 0)
            {
                Debug.LogError($"[MediaPipeSetup] Failed to load model: {fullPath}");
                OnError?.Invoke($"Model file not found: {modelPath}");
                yield break;
            }

            // Determine compute delegate
            var delegateType =
#if UNITY_ANDROID && !UNITY_EDITOR
                Mediapipe.Tasks.Core.BaseOptions.Delegate.GPU;
#else
                Mediapipe.Tasks.Core.BaseOptions.Delegate.CPU;
#endif

            // Create PoseLandmarker with live stream mode
            var options = new PoseLandmarkerOptions(
                new Mediapipe.Tasks.Core.BaseOptions(delegateType, modelAssetBuffer: modelBytes),
                runningMode: Mediapipe.Tasks.Vision.Core.RunningMode.LIVE_STREAM,
                numPoses: numPoses,
                minPoseDetectionConfidence: minDetectionConfidence,
                minPosePresenceConfidence: minDetectionConfidence,
                minTrackingConfidence: minTrackingConfidence,
                outputSegmentationMasks: false,
                resultCallback: OnPoseLandmarksDetected
            );

            poseLandmarker = PoseLandmarker.CreateFromOptions(options);
            Debug.Log("[MediaPipeSetup] PoseLandmarker created successfully");

            // Start webcam
            webcamTexture = new WebCamTexture(webcamWidth, webcamHeight, webcamFPS);
            webcamTexture.Play();
            yield return new WaitUntil(() => webcamTexture.width > 100);

            // Create texture frame pool for efficient image processing
            textureFramePool = new TextureFramePool(
                webcamTexture.width, webcamTexture.height,
                TextureFormat.RGBA32, 10
            );

            // Create conversion texture for fallback
            conversionTexture = new Texture2D(
                webcamTexture.width, webcamTexture.height,
                TextureFormat.RGBA32, false
            );

            IsInitialized = true;
            OnInitialized?.Invoke();
            Debug.Log($"[MediaPipeSetup] Initialized. Webcam: {webcamTexture.width}x{webcamTexture.height}, Poses: {numPoses}");

            // Start detection loop
            StartCoroutine(PoseDetectionLoop());
        }

        private IEnumerator PoseDetectionLoop()
        {
            detectionRunning = true;
            var waitForEndOfFrame = new WaitForEndOfFrame();

            while (detectionRunning && poseLandmarker != null && webcamTexture != null && webcamTexture.isPlaying)
            {
                yield return waitForEndOfFrame;

                if (!webcamTexture.didUpdateThisFrame) continue;

                // Process latest detection results on main thread
                ProcessLatestResult();

                // Build image from webcam frame
                Image image = null;
                if (textureFramePool != null && textureFramePool.TryGetTextureFrame(out var textureFrame))
                {
                    textureFrame.ReadTextureOnCPU(webcamTexture);
                    image = textureFrame.BuildCPUImage();
                    textureFrame.Release();
                }

                if (image == null)
                {
                    // Fallback: use Texture2D conversion
                    conversionTexture.SetPixels32(webcamTexture.GetPixels32());
                    conversionTexture.Apply();
                    image = new Image(conversionTexture);
                }

                timestampMs += 33; // ~30fps
                poseLandmarker.DetectAsync(image, timestampMs);
            }
        }

        private void OnPoseLandmarksDetected(PoseLandmarkerResult result, Image image, long timestamp)
        {
            // Called from MediaPipe worker thread — store result for main thread processing
            lock (resultLock)
            {
                latestResult = result;
                hasNewResult = true;
            }
        }

        private void ProcessLatestResult()
        {
            PoseLandmarkerResult result;
            lock (resultLock)
            {
                if (!hasNewResult) return;
                result = latestResult;
                hasNewResult = false;
            }

            if (result.poseLandmarks == null || result.poseLandmarks.Count == 0) return;

            if (numPoses > 1 && result.poseLandmarks.Count > 1)
            {
                HandleMultiPersonResult(result);
            }
            else
            {
                HandleSinglePersonResult(result);
            }
        }

        private void HandleSinglePersonResult(PoseLandmarkerResult result)
        {
            if (skeletonTracker == null) return;

            var normalizedLandmarks = result.poseLandmarks[0].landmarks;
            if (normalizedLandmarks == null || normalizedLandmarks.Count < 33) return;

            var positions = new List<Vector2>(normalizedLandmarks.Count);
            float totalVisibility = 0f;

            foreach (var lm in normalizedLandmarks)
            {
                positions.Add(new Vector2(lm.x, lm.y));
                totalVisibility += lm.visibility ?? 0f;
            }

            float confidence = normalizedLandmarks.Count > 0
                ? totalVisibility / normalizedLandmarks.Count
                : 0f;

            if (!skeletonTracker.IsTracking)
                skeletonTracker.StartTracking();
            skeletonTracker.ProcessLandmarks(positions, confidence);
        }

        private void HandleMultiPersonResult(PoseLandmarkerResult result)
        {
            if (dualSkeletonTracker == null) return;

            var personLandmarks = new List<IList<Vector2>>();
            var confidences = new List<float>();
            var trackingIds = new List<int>();

            for (int p = 0; p < result.poseLandmarks.Count; p++)
            {
                var normalizedLandmarks = result.poseLandmarks[p].landmarks;
                if (normalizedLandmarks == null || normalizedLandmarks.Count < 33) continue;

                var person = new List<Vector2>(normalizedLandmarks.Count);
                float totalVis = 0f;

                foreach (var lm in normalizedLandmarks)
                {
                    person.Add(new Vector2(lm.x, lm.y));
                    totalVis += lm.visibility ?? 0f;
                }

                personLandmarks.Add(person);
                confidences.Add(normalizedLandmarks.Count > 0 ? totalVis / normalizedLandmarks.Count : 0f);
                trackingIds.Add(p);
            }

            dualSkeletonTracker.ProcessMultiPersonLandmarks(personLandmarks, confidences, trackingIds);
        }

#else
        // ---- Editor simulation: generates fake skeleton data from keyboard ----
        private Vector2 simulatedHip = new Vector2(0.5f, 0.5f);
        private bool editorTrackingActive = false;

        private IEnumerator InitializeEditorSimulation()
        {
            runningInEditor = true;
            Debug.Log("[MediaPipeSetup] Running in editor simulation mode (no MediaPipe plugin)");

            skeletonTracker = FindObjectOfType<SkeletonTracker>();
            dualSkeletonTracker = FindObjectOfType<DualSkeletonTracker>();

            IsInitialized = true;
            OnInitialized?.Invoke();
            yield return null;
        }

        private void Update()
        {
            if (!IsInitialized || !runningInEditor) return;

            if (Input.GetKeyDown(KeyCode.T))
            {
                editorTrackingActive = !editorTrackingActive;
                Debug.Log($"[MediaPipeSetup] Editor tracking: {(editorTrackingActive ? "ON" : "OFF")}");
            }

            if (!editorTrackingActive)
            {
                if (skeletonTracker != null && skeletonTracker.IsTracking)
                    skeletonTracker.StopTracking();
                return;
            }

            float dx = 0f, dy = 0f;
            if (Input.GetKey(KeyCode.J)) dx -= 0.005f;
            if (Input.GetKey(KeyCode.L)) dx += 0.005f;
            if (Input.GetKey(KeyCode.I)) dy += 0.005f;
            if (Input.GetKey(KeyCode.K)) dy -= 0.005f;

            simulatedHip.x = Mathf.Clamp01(simulatedHip.x + dx);
            simulatedHip.y = Mathf.Clamp01(simulatedHip.y + dy);

            var landmarks = new List<Vector2>(33);
            for (int i = 0; i < 33; i++)
                landmarks.Add(simulatedHip);

            landmarks[11] = simulatedHip + new Vector2(-0.05f, 0.1f);   // left shoulder
            landmarks[12] = simulatedHip + new Vector2(0.05f, 0.1f);    // right shoulder
            landmarks[15] = simulatedHip + new Vector2(-0.1f, 0.2f);    // left wrist
            landmarks[16] = simulatedHip + new Vector2(0.1f, 0.2f);     // right wrist
            landmarks[23] = simulatedHip + new Vector2(-0.04f, 0f);     // left hip
            landmarks[24] = simulatedHip + new Vector2(0.04f, 0f);      // right hip
            landmarks[25] = simulatedHip + new Vector2(-0.04f, -0.15f); // left knee
            landmarks[26] = simulatedHip + new Vector2(0.04f, -0.15f);  // right knee
            landmarks[27] = simulatedHip + new Vector2(-0.04f, -0.3f);  // left ankle
            landmarks[28] = simulatedHip + new Vector2(0.04f, -0.3f);   // right ankle

            if (skeletonTracker != null)
            {
                if (!skeletonTracker.IsTracking)
                    skeletonTracker.StartTracking();
                skeletonTracker.ProcessLandmarks(landmarks, 0.95f);
            }
        }

        public Vector2 GetSimulatedHip()
        {
            return simulatedHip;
        }
#endif

        public void Shutdown()
        {
#if MEDIAPIPE_INSTALLED
            detectionRunning = false;

            if (webcamTexture != null && webcamTexture.isPlaying)
                webcamTexture.Stop();

            if (textureFramePool != null)
            {
                textureFramePool.Dispose();
                textureFramePool = null;
            }

            if (poseLandmarker != null)
            {
                poseLandmarker.Close();
                poseLandmarker = null;
            }
#endif

            if (skeletonTracker != null)
                skeletonTracker.StopTracking();

            IsInitialized = false;
            Debug.Log("[MediaPipeSetup] Shutdown complete");
        }
    }
}
