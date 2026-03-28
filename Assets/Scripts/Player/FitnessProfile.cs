using System;
using System.Collections.Generic;

namespace FitRogue.Player
{
    [Serializable]
    public class FitnessProfile
    {
        public FitnessLevel level = FitnessLevel.Occasional;
        public List<InjuryZone> injuries = new List<InjuryZone>();
        public int ageRange = 1; // 0=young, 1=middle, 2=senior

        public FitnessProfile WithLevel(FitnessLevel newLevel)
        {
            return new FitnessProfile
            {
                level = newLevel,
                injuries = new List<InjuryZone>(injuries),
                ageRange = ageRange
            };
        }

        public FitnessProfile WithInjury(InjuryZone injury, bool add)
        {
            var newInjuries = new List<InjuryZone>(injuries);
            if (add && !newInjuries.Contains(injury))
                newInjuries.Add(injury);
            else if (!add)
                newInjuries.Remove(injury);

            return new FitnessProfile
            {
                level = level,
                injuries = newInjuries,
                ageRange = ageRange
            };
        }
    }
}
