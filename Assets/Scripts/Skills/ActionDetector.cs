using UnityEngine;
using FitRogue.Camera;

namespace FitRogue.Skills
{
    public struct ActionDetectResult
    {
        public readonly bool detected;
        public readonly float qualityScore;
        public readonly int repCount;

        public ActionDetectResult(bool detected, float qualityScore, int repCount)
        {
            this.detected = detected;
            this.qualityScore = qualityScore;
            this.repCount = repCount;
        }
    }

    public class ActionDetector
    {
        private readonly ActionRegistry registry;

        // State tracking per action type
        private float phaseTimer;
        private int currentReps;
        private string lastDetectedAction;
        private int lastPhaseIndex;

        public ActionDetector()
        {
            registry = new ActionRegistry();
            currentReps = 0;
            lastPhaseIndex = -1;
        }

        public ActionDetectResult DetectAction(string actionType, SkeletonData skeleton)
        {
            if (skeleton == null || skeleton.confidence < 0.5f)
                return new ActionDetectResult(false, 0f, currentReps);

            var rules = registry.GetRules(actionType);
            if (rules == null || rules.Length == 0)
                return new ActionDetectResult(false, 0f, currentReps);

            // Reset if action type changed
            if (lastDetectedAction != actionType)
            {
                lastDetectedAction = actionType;
                currentReps = 0;
                lastPhaseIndex = -1;
                phaseTimer = 0f;
            }

            // Check each phase rule
            float totalQuality = 0f;
            int phaseMatched = -1;

            for (int i = 0; i < rules.Length; i++)
            {
                var rule = rules[i];
                float angle = CalculateJointAngle(skeleton, rule);
                float deviation = Mathf.Abs(angle - rule.targetAngle);

                if (deviation <= rule.threshold)
                {
                    float quality = 1f - (deviation / rule.threshold);
                    totalQuality += quality;
                    phaseMatched = i;
                }
            }

            // Detect phase transitions (exercise reps)
            bool detected = false;
            float qualityScore = rules.Length > 0 ? totalQuality / rules.Length : 0f;

            if (phaseMatched >= 0 && phaseMatched != lastPhaseIndex)
            {
                phaseTimer += Time.deltaTime;

                // Full cycle: went through all phases
                if (lastPhaseIndex >= 0 && phaseMatched == 0 && lastPhaseIndex == rules.Length - 1)
                {
                    currentReps++;
                    detected = true;
                    qualityScore = Mathf.Clamp01(qualityScore);
                }

                lastPhaseIndex = phaseMatched;
            }
            else
            {
                phaseTimer = 0f;
            }

            return new ActionDetectResult(detected, qualityScore, currentReps);
        }

        public void Reset()
        {
            currentReps = 0;
            lastPhaseIndex = -1;
            phaseTimer = 0f;
            lastDetectedAction = null;
        }

        private float CalculateJointAngle(SkeletonData skeleton, JointAngleRule rule)
        {
            Vector2 pointA = GetJointPosition(skeleton, rule.jointA);
            Vector2 pointB = GetJointPosition(skeleton, rule.jointB);
            Vector2 pointC = GetJointPosition(skeleton, rule.jointC);

            Vector2 ba = pointA - pointB;
            Vector2 bc = pointC - pointB;

            float angle = Vector2.Angle(ba, bc);
            return angle;
        }

        private Vector2 GetJointPosition(SkeletonData skeleton, string jointName)
        {
            switch (jointName)
            {
                case "hip": return skeleton.hipCenter;
                case "leftShoulder": return skeleton.leftShoulder;
                case "rightShoulder": return skeleton.rightShoulder;
                case "leftWrist": return skeleton.leftWrist;
                case "rightWrist": return skeleton.rightWrist;
                case "leftKnee": return skeleton.leftKnee;
                case "rightKnee": return skeleton.rightKnee;
                case "leftAnkle": return skeleton.leftAnkle;
                case "rightAnkle": return skeleton.rightAnkle;
                default: return Vector2.zero;
            }
        }
    }
}
