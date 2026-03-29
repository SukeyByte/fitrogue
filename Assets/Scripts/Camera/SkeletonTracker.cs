using UnityEngine;
using System.Collections.Generic;

namespace FitRogue.Camera
{
    public class SkeletonTracker : MonoBehaviour
    {
        public System.Action<SkeletonData> OnSkeletonUpdated;
        public System.Action OnTrackingLost;

        private SkeletonData currentSkeleton;
        private bool isTracking = false;
        private float trackingLostTimer = 0f;

        [Header("Settings")]
        [Range(0.3f, 1f)]
        public float confidenceThreshold = 0.5f;
        public float trackingLostTimeout = 1f;

        public bool IsTracking => isTracking;
        public SkeletonData CurrentSkeleton => currentSkeleton;

        // Smoothing buffers for landmark positions
        private Vector2 smoothHipCenter;
        private Vector2 smoothLeftShoulder;
        private Vector2 smoothRightShoulder;
        private Vector2 smoothLeftWrist;
        private Vector2 smoothRightWrist;
        private Vector2 smoothLeftKnee;
        private Vector2 smoothRightKnee;
        private Vector2 smoothLeftAnkle;
        private Vector2 smoothRightAnkle;
        private bool smoothingInitialized = false;
        private float landmarkSmoothFactor = 0.3f;

        public void Initialize()
        {
            Debug.Log("[SkeletonTracker] Initialized");
        }

        public void StartTracking()
        {
            isTracking = true;
            smoothingInitialized = false;
            trackingLostTimer = 0f;
            Debug.Log("[SkeletonTracker] Tracking started");
        }

        public void StopTracking()
        {
            isTracking = false;
            currentSkeleton = null;
            smoothingInitialized = false;
            Debug.Log("[SkeletonTracker] Tracking stopped");
        }

        private void Update()
        {
            if (!isTracking) return;

            // Handle tracking lost timeout
            if (currentSkeleton == null)
            {
                trackingLostTimer += Time.deltaTime;
                if (trackingLostTimer >= trackingLostTimeout)
                {
                    OnTrackingLost?.Invoke();
                    trackingLostTimer = 0f;
                }
            }
            else
            {
                trackingLostTimer = 0f;
            }
        }

        /// <summary>
        /// Process raw landmark positions (33 points) into SkeletonData.
        /// Called by MediaPipeSetup when new pose data arrives.
        /// </summary>
        public void ProcessLandmarks(IList<Vector2> landmarks, float confidence)
        {
            if (landmarks == null || landmarks.Count < 33)
            {
                currentSkeleton = null;
                return;
            }

            if (confidence < confidenceThreshold)
            {
                currentSkeleton = null;
                return;
            }

            // Extract raw positions
            var rawHipCenter = (landmarks[23] + landmarks[24]) * 0.5f;
            var rawLeftShoulder = landmarks[11];
            var rawRightShoulder = landmarks[12];
            var rawLeftWrist = landmarks[15];
            var rawRightWrist = landmarks[16];
            var rawLeftKnee = landmarks[25];
            var rawRightKnee = landmarks[26];
            var rawLeftAnkle = landmarks[27];
            var rawRightAnkle = landmarks[28];

            // Initialize or smooth landmarks
            if (!smoothingInitialized)
            {
                smoothHipCenter = rawHipCenter;
                smoothLeftShoulder = rawLeftShoulder;
                smoothRightShoulder = rawRightShoulder;
                smoothLeftWrist = rawLeftWrist;
                smoothRightWrist = rawRightWrist;
                smoothLeftKnee = rawLeftKnee;
                smoothRightKnee = rawRightKnee;
                smoothLeftAnkle = rawLeftAnkle;
                smoothRightAnkle = rawRightAnkle;
                smoothingInitialized = true;
            }
            else
            {
                float f = landmarkSmoothFactor;
                smoothHipCenter = Vector2.Lerp(smoothHipCenter, rawHipCenter, f);
                smoothLeftShoulder = Vector2.Lerp(smoothLeftShoulder, rawLeftShoulder, f);
                smoothRightShoulder = Vector2.Lerp(smoothRightShoulder, rawRightShoulder, f);
                smoothLeftWrist = Vector2.Lerp(smoothLeftWrist, rawLeftWrist, f);
                smoothRightWrist = Vector2.Lerp(smoothRightWrist, rawRightWrist, f);
                smoothLeftKnee = Vector2.Lerp(smoothLeftKnee, rawLeftKnee, f);
                smoothRightKnee = Vector2.Lerp(smoothRightKnee, rawRightKnee, f);
                smoothLeftAnkle = Vector2.Lerp(smoothLeftAnkle, rawLeftAnkle, f);
                smoothRightAnkle = Vector2.Lerp(smoothRightAnkle, rawRightAnkle, f);
            }

            currentSkeleton = new SkeletonData
            {
                hipCenter = smoothHipCenter,
                leftShoulder = smoothLeftShoulder,
                rightShoulder = smoothRightShoulder,
                leftWrist = smoothLeftWrist,
                rightWrist = smoothRightWrist,
                leftKnee = smoothLeftKnee,
                rightKnee = smoothRightKnee,
                leftAnkle = smoothLeftAnkle,
                rightAnkle = smoothRightAnkle,
                confidence = confidence
            };

            OnSkeletonUpdated?.Invoke(currentSkeleton);
        }
    }
}
