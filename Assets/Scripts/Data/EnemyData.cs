using System;
using System.Collections.Generic;
using UnityEngine;

namespace FitRogue.Data
{
    [Serializable]
    public class EnemyDefinition
    {
        public string id;
        public string name;
        public float baseHp;
        public float moveSpeed;
        public float attackDamage;
        public float attackInterval;
        public string spriteName;
        public bool isBoss;
        public List<string> spawnLevels = new List<string>();
    }

    [Serializable]
    public class EnemiesConfig
    {
        public List<EnemyDefinition> enemies = new List<EnemyDefinition>();
    }
}
