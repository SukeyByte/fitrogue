using UnityEngine;
using System.Collections.Generic;

namespace FitRogue.Camera
{
    public class DynamicCamera : MonoBehaviour
    {
        [Header("Settings")]
        public float minOrthoSize = 6f;
        public float maxOrthoSize = 15f;
        public float zoomPadding = 3f;
        public float followSmoothTime = 0.3f;
        public float zoomSmoothTime = 0.5f;

        private UnityEngine.Camera cam;
        private List<Transform> targets = new List<Transform>();
        private Vector3 velocity;

        private void Awake()
        {
            cam = GetComponent<UnityEngine.Camera>();
        }

        public void AddTarget(Transform target)
        {
            targets.Add(target);
        }

        public void ClearTargets()
        {
            targets.Clear();
        }

        private void LateUpdate()
        {
            if (targets.Count == 0) return;

            var center = GetCenterPoint();
            transform.position = Vector3.SmoothDamp(
                transform.position,
                new Vector3(center.x, center.y, transform.position.z),
                ref velocity,
                followSmoothTime
            );

            if (targets.Count > 1)
            {
                float distance = GetMaxDistance();
                float requiredSize = distance * 0.5f + zoomPadding;
                requiredSize = Mathf.Clamp(requiredSize, minOrthoSize, maxOrthoSize);
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, requiredSize, Time.deltaTime / zoomSmoothTime);
            }
            else
            {
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, minOrthoSize, Time.deltaTime / zoomSmoothTime);
            }
        }

        private Vector3 GetCenterPoint()
        {
            if (targets.Count == 1) return targets[0].position;
            var bounds = new Bounds(targets[0].position, Vector3.zero);
            foreach (var t in targets)
                bounds.Encapsulate(t.position);
            return bounds.center;
        }

        private float GetMaxDistance()
        {
            if (targets.Count < 2) return 0f;
            float maxDist = 0f;
            for (int i = 0; i < targets.Count; i++)
            {
                for (int j = i + 1; j < targets.Count; j++)
                {
                    float dist = Vector3.Distance(targets[i].position, targets[j].position);
                    if (dist > maxDist) maxDist = dist;
                }
            }
            return maxDist;
        }
    }
}
