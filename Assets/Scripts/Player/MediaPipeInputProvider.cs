using UnityEngine;

namespace FitRogue.Player
{
    public class MediaPipeInputProvider : IInputProvider
    {
        private Vector2 lastHipPosition;
        private Vector2 currentMovement;
        private bool calibrated = false;
        private float sensitivity = 0.1f;
        private float deadZone = 0.02f;

        public System.Action OnTrackingLost;

        public void Calibrate(Vector2 hipPosition)
        {
            lastHipPosition = hipPosition;
            calibrated = true;
        }

        public void UpdateSkeleton(Vector2 currentHipPosition, float confidence)
        {
            if (!calibrated) return;

            if (confidence < 0.5f)
            {
                currentMovement = Vector2.zero;
                OnTrackingLost?.Invoke();
                return;
            }

            var delta = currentHipPosition - lastHipPosition;
            lastHipPosition = currentHipPosition;

            if (delta.magnitude < deadZone)
            {
                currentMovement = Vector2.zero;
                return;
            }

            currentMovement = delta * sensitivity;
        }

        public Vector2 GetMovementDelta()
        {
            return currentMovement;
        }

        public bool IsAvailable()
        {
            return calibrated;
        }
    }
}
