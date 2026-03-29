using System.Collections.Generic;
using UnityEngine;

namespace FitRogue.Core
{
    public static class CalorieEstimator
    {
        private static readonly Dictionary<string, float> caloriesPerRep = new Dictionary<string, float>
        {
            { "jumping_jack", 0.5f },
            { "high_knees", 0.6f },
            { "march", 0.3f },
            { "arm_circles", 0.2f },
            { "side_steps", 0.4f },
            { "squat", 0.8f },
            { "lunge", 0.9f },
            { "pushup", 0.7f },
            { "situp", 0.6f },
            { "plank_tap", 0.5f },
            { "burpee", 1.5f },
            { "jump_squat", 1.2f },
            { "mountain_climber", 1.0f }
        };

        public static float EstimateCalories(string exerciseType, int reps)
        {
            if (caloriesPerRep.TryGetValue(exerciseType, out float calPerRep))
            {
                return calPerRep * reps;
            }
            return 0.5f * reps;
        }
    }
}
