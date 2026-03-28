using System;
using System.Collections.Generic;
using UnityEngine;

namespace FitRogue.Data
{
    [Serializable]
    public class SkillDefinition
    {
        public string id;
        public string name;
        public string nameEn;
        public string exerciseType;
        public SkillTier tier;
        public float baseDamage;
        public float cooldown;
        public float aoeRadius;
        public string description;
        public string spriteName;
        public List<InjuryZone> excludedInjuries = new List<InjuryZone>();
    }

    [Serializable]
    public class SkillsConfig
    {
        public List<SkillDefinition> warmupPool = new List<SkillDefinition>();
        public List<SkillDefinition> standardPool = new List<SkillDefinition>();
        public List<SkillDefinition> ultimatePool = new List<SkillDefinition>();
    }
}
