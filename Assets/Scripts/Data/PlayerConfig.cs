using System;

namespace FitRogue.Data
{
    [Serializable]
    public class PlayerConfigData
    {
        public float baseHp = 100f;
        public int skillSlots = 4;
        public int skillSlotsSingle = 5;
        public float moveSpeed = 5f;
        public float hpMultiplierSingle = 1.5f;
        public float moveSpeedSensitivity = 0.1f;
        public float moveDeadZone = 0.02f;
    }

    [Serializable]
    public class MultipliersConfig
    {
        public ModeMultipliers singlePlayer = new ModeMultipliers();
        public ModeMultipliers multiPlayer = new ModeMultipliers();
    }

    [Serializable]
    public class ModeMultipliers
    {
        public float monsterCountMultiplier = 1f;
        public float monsterHpMultiplier = 1f;
        public float monsterDamageMultiplier = 1f;
        public float playerHpMultiplier = 1f;
        public int skillSlots = 4;
        public float bossHpMultiplier = 1f;
        public float restDuration = 30f;
        public float cooldownMultiplier = 1f;
    }
}
