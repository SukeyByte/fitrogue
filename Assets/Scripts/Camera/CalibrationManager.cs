using UnityEngine;
using System.Collections;

namespace FitRogue.Camera
{
    public enum CalibrationStage
    {
        Idle,
        WaitingForDetection,
        Stabilizing,
        Complete,
        Failed
    }

    public class CalibrationManager : MonoBehaviour
    {
        public System.Action<Vector2> OnCalibrationComplete;
        public System.Action<string> OnStageChanged;

        [Header("Settings")]
        public float stabilizeDuration = 3f;
        public float detectionTimeout = 15f;
        [Range(0f, 1f)]
        public float requiredConfidence = 0.7f;

        public CalibrationStage Stage { get; private set; } = CalibrationStage.Idle;
        public Vector2 CalibratedHipCenter { get; private set; }

        private SkeletonTracker skeletonTracker;
        private MovementMapper movementMapper;
        private Coroutine calibrationCoroutine;

        private void Awake()
        {
            Stage = CalibrationStage.Idle;
        }

        public void StartCalibration()
        {
            skeletonTracker = FindObjectOfType<SkeletonTracker>();
            movementMapper = FindObjectOfType<MovementMapper>();

            if (skeletonTracker == null)
            {
                Debug.LogError("[CalibrationManager] No SkeletonTracker found");
                SetStage(CalibrationStage.Failed);
                return;
            }

            if (calibrationCoroutine != null)
                StopCoroutine(calibrationCoroutine);

            calibrationCoroutine = StartCoroutine(CalibrationRoutine());
        }

        public void CancelCalibration()
        {
            if (calibrationCoroutine != null)
            {
                StopCoroutine(calibrationCoroutine);
                calibrationCoroutine = null;
            }
            SetStage(CalibrationStage.Idle);
        }

        private void SetStage(CalibrationStage stage)
        {
            Stage = stage;
            OnStageChanged?.Invoke(stage.ToString());
        }

        private IEnumerator CalibrationRoutine()
        {
            SetStage(CalibrationStage.WaitingForDetection);
            Debug.Log("[Calibration] Please stand in front of the camera...");

            // Wait for skeleton detection with timeout
            float elapsed = 0f;
            while (!skeletonTracker.IsTracking || skeletonTracker.CurrentSkeleton == null)
            {
                elapsed += Time.deltaTime;
                if (elapsed >= detectionTimeout)
                {
                    Debug.LogError("[Calibration] Detection timed out");
                    SetStage(CalibrationStage.Failed);
                    yield break;
                }
                yield return null;
            }

            Debug.Log("[Calibration] Player detected! Hold still...");
            SetStage(CalibrationStage.Stabilizing);

            // Wait for stable position — skeleton must maintain confidence for stabilizeDuration
            float stableTime = 0f;
            Vector2 accumulatedHip = Vector2.zero;
            int sampleCount = 0;

            while (stableTime < stabilizeDuration)
            {
                var skeleton = skeletonTracker.CurrentSkeleton;
                if (skeleton == null || skeleton.confidence < requiredConfidence)
                {
                    // Lost tracking — reset timer
                    stableTime = 0f;
                    sampleCount = 0;
                    accumulatedHip = Vector2.zero;
                }
                else
                {
                    stableTime += Time.deltaTime;
                    accumulatedHip += skeleton.hipCenter;
                    sampleCount++;
                }
                yield return null;
            }

            // Calculate average hip position as calibration reference
            if (sampleCount > 0)
            {
                CalibratedHipCenter = accumulatedHip / sampleCount;

                // Initialize MovementMapper with calibration data
                if (movementMapper != null)
                    movementMapper.Calibrate(CalibratedHipCenter);

                Debug.Log($"[Calibration] Complete! Hip center: ({CalibratedHipCenter.x:F3}, {CalibratedHipCenter.y:F3})");
                SetStage(CalibrationStage.Complete);
                OnCalibrationComplete?.Invoke(CalibratedHipCenter);
            }
            else
            {
                Debug.LogError("[Calibration] Failed — no valid samples collected");
                SetStage(CalibrationStage.Failed);
            }

            calibrationCoroutine = null;
        }
    }
}
