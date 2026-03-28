using UnityEngine;
using System.Collections;

namespace FitRogue.Camera
{
    public class CalibrationManager : MonoBehaviour
    {
        public System.Action OnCalibrationComplete;

        private SkeletonTracker skeletonTracker;
        private bool isCalibrating = false;

        public void StartCalibration()
        {
            skeletonTracker = FindObjectOfType<SkeletonTracker>();
            if (skeletonTracker == null)
            {
                Debug.LogError("[CalibrationManager] No SkeletonTracker found");
                return;
            }

            isCalibrating = true;
            StartCoroutine(CalibrationRoutine());
        }

        private IEnumerator CalibrationRoutine()
        {
            Debug.Log("[Calibration] Please stand in position...");

            // Wait for skeleton detection
            yield return new WaitUntil(() => skeletonTracker.IsTracking);
            Debug.Log("[Calibration] Player detected!");

            // Wait for stable position
            Debug.Log("[Calibration] Hold still for 3 seconds...");
            yield return new WaitForSeconds(3f);

            // Record calibration position
            var skeleton = skeletonTracker.CurrentSkeleton;
            if (skeleton != null)
            {
                Debug.Log("[Calibration] Calibration complete!");
                isCalibrating = false;
                OnCalibrationComplete?.Invoke();
            }
            else
            {
                Debug.LogWarning("[Calibration] Lost tracking during calibration, retrying...");
                StartCoroutine(CalibrationRoutine());
            }
        }
    }
}
