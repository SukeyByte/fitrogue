using UnityEngine;

namespace FitRogue.Camera
{
    /// <summary>
    /// 将骨骼髋部位置变化映射为游戏内角色移动增量。
    /// 内置低通滤波器平滑抖动，支持可配置灵敏度/死区。
    /// </summary>
    public class MovementMapper : MonoBehaviour
    {
        [Header("Mapping Settings")]
        [Range(0.5f, 5f)]
        public float sensitivity = 2.0f;
        [Range(0.01f, 0.1f)]
        public float deadZone = 0.02f;
        [Range(0.05f, 0.5f)]
        public float smoothing = 0.15f;
        [Range(0f, 1f)]
        public float minConfidence = 0.5f;

        private Vector2 calibratedHip;
        private Vector2 smoothedDelta;
        private bool isCalibrated;

        public bool IsCalibrated => isCalibrated;
        public Vector2 CalibratedPosition => calibratedHip;

        /// <summary>
        /// 记录校准位置，作为移动参考原点。
        /// </summary>
        public void Calibrate(Vector2 hipPosition)
        {
            calibratedHip = hipPosition;
            smoothedDelta = Vector2.zero;
            isCalibrated = true;
            Debug.Log($"[MovementMapper] Calibrated at ({hipPosition.x:F3}, {hipPosition.y:F3})");
        }

        public void ResetCalibration()
        {
            isCalibrated = false;
            smoothedDelta = Vector2.zero;
        }

        /// <summary>
        /// 根据当前骨骼数据计算本帧移动增量。
        /// 返回已平滑的归一化方向 × 灵敏度。
        /// </summary>
        public Vector2 CalculateMovementDelta(SkeletonData skeleton)
        {
            if (!isCalibrated || skeleton == null)
                return Vector2.zero;

            if (skeleton.confidence < minConfidence)
                return Vector2.zero;

            // 计算相对于校准位置的偏移
            var rawDelta = skeleton.hipCenter - calibratedHip;

            // 应用死区
            if (rawDelta.magnitude < deadZone)
            {
                // 在死区内，平滑归零
                smoothedDelta = Vector2.Lerp(smoothedDelta, Vector2.zero, smoothing);
                return smoothedDelta;
            }

            // 映射到游戏移动（乘灵敏度）
            var mapped = rawDelta * sensitivity;

            // 低通滤波平滑抖动
            smoothedDelta = Vector2.Lerp(smoothedDelta, mapped, smoothing);

            return smoothedDelta;
        }
    }
}
