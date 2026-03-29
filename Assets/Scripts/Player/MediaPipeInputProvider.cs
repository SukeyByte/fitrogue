using UnityEngine;
using FitRogue.Camera;

namespace FitRogue.Player
{
    /// <summary>
    /// 基于 MediaPipe 骨骼追踪的输入提供者。
    /// 从 SkeletonTracker → MovementMapper 获取移动增量。
    /// </summary>
    public class MediaPipeInputProvider : IInputProvider
    {
        private readonly int playerIndex;
        private readonly MovementMapper movementMapper;
        private readonly SkeletonTracker skeletonTracker;
        private bool calibrated = false;

        public System.Action OnTrackingLost;

        public MediaPipeInputProvider(int playerIndex, MovementMapper movementMapper)
        {
            this.playerIndex = playerIndex;
            this.movementMapper = movementMapper;
            this.skeletonTracker = Object.FindObjectOfType<SkeletonTracker>();
        }

        public void Calibrate(Vector2 hipPosition)
        {
            movementMapper.Calibrate(hipPosition);
            calibrated = true;
        }

        public Vector2 GetMovementDelta()
        {
            if (!calibrated || skeletonTracker == null || movementMapper == null)
                return Vector2.zero;

            var skeleton = skeletonTracker.CurrentSkeleton;
            if (skeleton == null)
            {
                OnTrackingLost?.Invoke();
                return Vector2.zero;
            }

            return movementMapper.CalculateMovementDelta(skeleton);
        }

        public bool IsAvailable()
        {
            return calibrated && movementMapper != null && movementMapper.IsCalibrated;
        }
    }
}
