using System;
using System.Collections.Generic;
using FitRogue;

namespace FitRogue.Data
{
    [Serializable]
    public class TrainingRecord
    {
        public string date;
        public GameMode mode;
        public int levelsCompleted;
        public float duration;
        public int totalReps;
        public float estimatedCalories;
        public int enemiesKilled;
        public float damageTaken;
        public int score;
        public List<string> skillsUsed = new List<string>();

        public TrainingRecord WithDate(string d)
        {
            return new TrainingRecord
            {
                date = d,
                mode = mode,
                levelsCompleted = levelsCompleted,
                duration = duration,
                totalReps = totalReps,
                estimatedCalories = estimatedCalories,
                enemiesKilled = enemiesKilled,
                damageTaken = damageTaken,
                score = score,
                skillsUsed = new List<string>(skillsUsed)
            };
        }
    }

    [Serializable]
    public class TrainingRecordList
    {
        public List<TrainingRecord> records = new List<TrainingRecord>();
    }
}
