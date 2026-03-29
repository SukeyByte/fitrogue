using UnityEngine;
using System.Collections;

namespace FitRogue.Camera
{
    /// <summary>
    /// MediaPipe Pose Tracking 初始化与生命周期管理。
    /// 使用 MEDIAPIPE_INSTALLED 条件编译——未安装插件时走 Editor 模拟路径。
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
        // ---- Real MediaPipe integration ----
        // When the MediaPipeUnityPlugin is imported, implement:
        // 1. Create PoseTracking solution
        // 2. Configure Bootstrap with model assets
        // 3. Set detection/tracking confidence
        // 4. Subscribe to pose landmark results
        // 5. Feed results into SkeletonTracker.ProcessLandmarks()

        private IEnumerator InitializeMediaPipe()
        {
            // TODO: Implement when MediaPipeUnityPlugin is imported
            // var bootstrap = FindObjectOfType<MediaPipe.Unity.Bootstrap>();
            // yield return new WaitUntil(() => bootstrap.IsFinished);
            //
            // var poseTracker = GetComponent<MediaPipe.Unity.PoseTracking>();
            // poseTracker.OnPoseLandmarks += HandlePoseLandmarks;
            // poseTracker.OnPoseLandmarksForMultiplePeople += HandleMultiPersonPose;

            yield return null;
            IsInitialized = true;
            OnInitialized?.Invoke();
        }

        // These methods will be connected to MediaPipe callbacks:
        //
        // private void HandlePoseLandmarks(IList<NormalizedLandmark> landmarks)
        // {
        //     if (skeletonTracker == null) skeletonTracker = FindObjectOfType<SkeletonTracker>();
        //     var positions = new List<Vector2>();
        //     float confidence = CalculateConfidence(landmarks);
        //     foreach (var lm in landmarks)
        //         positions.Add(new Vector2(lm.X, lm.Y));
        //     skeletonTracker.ProcessLandmarks(positions, confidence);
        // }
        //
        // private void HandleMultiPersonPose(IList<NormalizedLandmarkList> multiLandmarks)
        // {
        //     if (dualSkeletonTracker == null) dualSkeletonTracker = FindObjectOfType<DualSkeletonTracker>();
        //     var personLandmarks = new List<IList<Vector2>>();
        //     var confidences = new List<float>();
        //     var trackingIds = new List<int>();
        //     // Convert each person's landmarks
        //     for (int p = 0; p < multiLandmarks.Count; p++)
        //     {
        //         var person = new List<Vector2>();
        //         foreach (var lm in multiLandmarks[p].Landmark)
        //             person.Add(new Vector2(lm.X, lm.Y));
        //         personLandmarks.Add(person);
        //         confidences.Add(CalculateConfidence(multiLandmarks[p].Landmark));
        //         trackingIds.Add(p);
        //     }
        //     dualSkeletonTracker.ProcessMultiPersonLandmarks(personLandmarks, confidences, trackingIds);
        // }
#else
        // ---- Editor simulation: generates fake skeleton data from keyboard/mouse ----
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

            // Toggle tracking with T key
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

            // Simulate hip movement with IJKL keys
            float dx = 0f, dy = 0f;
            if (Input.GetKey(KeyCode.J)) dx -= 0.005f;
            if (Input.GetKey(KeyCode.L)) dx += 0.005f;
            if (Input.GetKey(KeyCode.I)) dy += 0.005f;
            if (Input.GetKey(KeyCode.K)) dy -= 0.005f;

            simulatedHip.x = Mathf.Clamp01(simulatedHip.x + dx);
            simulatedHip.y = Mathf.Clamp01(simulatedHip.y + dy);

            // Build simulated landmarks (33 points)
            var landmarks = new System.Collections.Generic.List<Vector2>(33);
            for (int i = 0; i < 33; i++)
                landmarks.Add(simulatedHip);

            // Set approximate positions for tracked joints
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
            if (skeletonTracker != null)
                skeletonTracker.StopTracking();
            IsInitialized = false;
            Debug.Log("[MediaPipeSetup] Shutdown complete");
        }
    }
}
