using UnityEngine;
using System.Collections.Generic;

namespace FitRogue.Skills
{
    public struct JointAngleRule
    {
        public readonly string jointA;
        public readonly string jointB;
        public readonly string jointC;
        public readonly float targetAngle;
        public readonly float threshold;
        public readonly float minDuration;

        public JointAngleRule(string jointA, string jointB, string jointC,
            float targetAngle, float threshold, float minDuration = 0.2f)
        {
            this.jointA = jointA;
            this.jointB = jointB;
            this.jointC = jointC;
            this.targetAngle = targetAngle;
            this.threshold = threshold;
            this.minDuration = minDuration;
        }
    }

    public class ActionRegistry
    {
        private readonly Dictionary<string, JointAngleRule[]> rules = new Dictionary<string, JointAngleRule[]>();

        public ActionRegistry()
        {
            RegisterDefaults();
        }

        public JointAngleRule[] GetRules(string actionType)
        {
            if (rules.TryGetValue(actionType, out var result))
                return result;
            return new JointAngleRule[0];
        }

        public void RegisterRule(string actionType, JointAngleRule[] actionRules)
        {
            rules[actionType] = actionRules;
        }

        private void RegisterDefaults()
        {
            // Squat: hip-knee-ankle angle changes
            rules["squat"] = new JointAngleRule[]
            {
                new JointAngleRule("hip", "leftKnee", "leftAnkle", 90f, 30f, 0.3f),
                new JointAngleRule("hip", "rightKnee", "rightAnkle", 90f, 30f, 0.3f),
                new JointAngleRule("hip", "leftKnee", "leftAnkle", 170f, 20f, 0.2f)
            };

            // Jumping jack: arms go from sides to overhead
            rules["jumping_jack"] = new JointAngleRule[]
            {
                new JointAngleRule("leftShoulder", "hip", "rightShoulder", 160f, 30f, 0.2f),
                new JointAngleRule("hip", "leftShoulder", "leftWrist", 150f, 30f, 0.2f),
                new JointAngleRule("hip", "rightShoulder", "rightWrist", 150f, 30f, 0.2f)
            };

            // High knees: knee reaches hip height
            rules["high_knees"] = new JointAngleRule[]
            {
                new JointAngleRule("hip", "leftKnee", "leftAnkle", 90f, 25f, 0.15f),
                new JointAngleRule("hip", "rightKnee", "rightAnkle", 90f, 25f, 0.15f)
            };

            // Pushup: body goes from upright to horizontal
            rules["pushup"] = new JointAngleRule[]
            {
                new JointAngleRule("leftShoulder", "hip", "leftKnee", 90f, 25f, 0.4f),
                new JointAngleRule("rightShoulder", "hip", "rightKnee", 90f, 25f, 0.4f),
                new JointAngleRule("leftShoulder", "hip", "leftKnee", 170f, 20f, 0.3f)
            };

            // Burpee: squat then jump
            rules["burpee"] = new JointAngleRule[]
            {
                new JointAngleRule("hip", "leftKnee", "leftAnkle", 90f, 30f, 0.3f),
                new JointAngleRule("hip", "rightKnee", "rightAnkle", 90f, 30f, 0.3f),
                new JointAngleRule("leftShoulder", "hip", "rightShoulder", 160f, 30f, 0.3f)
            };
        }
    }
}
