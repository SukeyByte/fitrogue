using UnityEngine;
using System.Collections.Generic;

namespace FitRogue.Camera
{
    public class DualSkeletonTracker : MonoBehaviour
    {
        public System.Action<SkeletonData, SkeletonData> OnBothSkeletonsUpdated;
        public System.Action OnSecondPlayerLost;
        public System.Action OnSecondPlayerFound;

        private SkeletonTracker primaryTracker;
        private SkeletonData player1Skeleton;
        private SkeletonData player2Skeleton;
        private int player1TrackingId = -1;
        private int player2TrackingId = -1;

        public void Initialize()
        {
            Debug.Log("[DualSkeletonTracker] Initializing dual tracking...");
        }

        public (SkeletonData, SkeletonData) GetBothSkeletons()
        {
            return (player1Skeleton, player2Skeleton);
        }

        public void ProcessMultiPersonLandmarks(List<IList<Vector2>> personLandmarks, List<float> confidences, List<int> trackingIds)
        {
            if (personLandmarks == null || personLandmarks.Count == 0)
            {
                player1Skeleton = null;
                player2Skeleton = null;
                return;
            }

            // Sort by x coordinate: leftmost = player 1
            var sorted = new List<(int index, float x)>();
            for (int i = 0; i < personLandmarks.Count; i++)
            {
                if (personLandmarks[i] != null && personLandmarks[i].Count >= 33)
                {
                    var hipCenter = (personLandmarks[i][23] + personLandmarks[i][24]) * 0.5f;
                    sorted.Add((i, hipCenter.x));
                }
            }

            sorted.Sort((a, b) => a.x.CompareTo(b.x));

            if (sorted.Count >= 1)
            {
                var data1 = new SkeletonData();
                ExtractSkeleton(personLandmarks[sorted[0].index], confidences[sorted[0].index], data1);
                player1Skeleton = data1;
            }

            if (sorted.Count >= 2)
            {
                if (player2Skeleton == null)
                    OnSecondPlayerFound?.Invoke();

                var data2 = new SkeletonData();
                ExtractSkeleton(personLandmarks[sorted[1].index], confidences[sorted[1].index], data2);
                player2Skeleton = data2;
            }
            else
            {
                if (player2Skeleton != null)
                    OnSecondPlayerLost?.Invoke();
                player2Skeleton = null;
            }
        }

        private void ExtractSkeleton(IList<Vector2> landmarks, float confidence, SkeletonData data)
        {
            data.leftShoulder = landmarks[11];
            data.rightShoulder = landmarks[12];
            data.leftWrist = landmarks[15];
            data.rightWrist = landmarks[16];
            data.leftKnee = landmarks[25];
            data.rightKnee = landmarks[26];
            data.leftAnkle = landmarks[27];
            data.rightAnkle = landmarks[28];
            data.hipCenter = (landmarks[23] + landmarks[24]) * 0.5f;
            data.confidence = confidence;
        }
    }
}
