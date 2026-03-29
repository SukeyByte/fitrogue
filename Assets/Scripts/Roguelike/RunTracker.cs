using System;
using System.Collections.Generic;
using FitRogue.Core;

namespace FitRogue.Roguelike
{
    public class UpgradeRecord
    {
        public readonly string skillId;
        public readonly UpgradeType upgradeType;
        public readonly int waveIndex;

        public UpgradeRecord(string skillId, UpgradeType upgradeType, int waveIndex)
        {
            this.skillId = skillId;
            this.upgradeType = upgradeType;
            this.waveIndex = waveIndex;
        }
    }

    public class RunSnapshot
    {
        public readonly int totalKills;
        public readonly float totalDamageDealt;
        public readonly float totalDamageTaken;
        public readonly Dictionary<string, int> skillUsageCount;
        public readonly List<UpgradeRecord> upgradeHistory;

        public RunSnapshot(int totalKills, float totalDamageDealt, float totalDamageTaken,
            Dictionary<string, int> skillUsageCount, List<UpgradeRecord> upgradeHistory)
        {
            this.totalKills = totalKills;
            this.totalDamageDealt = totalDamageDealt;
            this.totalDamageTaken = totalDamageTaken;
            this.skillUsageCount = new Dictionary<string, int>(skillUsageCount);
            this.upgradeHistory = new List<UpgradeRecord>(upgradeHistory);
        }
    }

    public class RunTracker
    {
        private readonly int totalKills;
        private readonly float totalDamageDealt;
        private readonly float totalDamageTaken;
        private readonly Dictionary<string, int> skillUsageCount;
        private readonly List<UpgradeRecord> upgradeHistory;

        public RunTracker()
        {
            totalKills = 0;
            totalDamageDealt = 0f;
            totalDamageTaken = 0f;
            skillUsageCount = new Dictionary<string, int>();
            upgradeHistory = new List<UpgradeRecord>();
        }

        private RunTracker(int kills, float dealt, float taken,
            Dictionary<string, int> usage, List<UpgradeRecord> history)
        {
            totalKills = kills;
            totalDamageDealt = dealt;
            totalDamageTaken = taken;
            skillUsageCount = usage;
            upgradeHistory = history;
        }

        public RunTracker RecordKill()
        {
            return new RunTracker(
                totalKills + 1,
                totalDamageDealt,
                totalDamageTaken,
                new Dictionary<string, int>(skillUsageCount),
                new List<UpgradeRecord>(upgradeHistory)
            );
        }

        public RunTracker RecordDamageDealt(float amount)
        {
            return new RunTracker(
                totalKills,
                totalDamageDealt + amount,
                totalDamageTaken,
                new Dictionary<string, int>(skillUsageCount),
                new List<UpgradeRecord>(upgradeHistory)
            );
        }

        public RunTracker RecordDamageTaken(float amount)
        {
            return new RunTracker(
                totalKills,
                totalDamageDealt,
                totalDamageTaken + amount,
                new Dictionary<string, int>(skillUsageCount),
                new List<UpgradeRecord>(upgradeHistory)
            );
        }

        public RunTracker RecordSkillUse(string skillId)
        {
            var newUsage = new Dictionary<string, int>(skillUsageCount);
            if (newUsage.ContainsKey(skillId))
                newUsage[skillId]++;
            else
                newUsage[skillId] = 1;

            return new RunTracker(
                totalKills,
                totalDamageDealt,
                totalDamageTaken,
                newUsage,
                new List<UpgradeRecord>(upgradeHistory)
            );
        }

        public RunTracker RecordUpgrade(string skillId, UpgradeType type)
        {
            var newHistory = new List<UpgradeRecord>(upgradeHistory)
            {
                new UpgradeRecord(skillId, type, GameManager.Instance.currentWaveIndex)
            };

            return new RunTracker(
                totalKills,
                totalDamageDealt,
                totalDamageTaken,
                new Dictionary<string, int>(skillUsageCount),
                newHistory
            );
        }

        public RunSnapshot GetSnapshot()
        {
            return new RunSnapshot(totalKills, totalDamageDealt, totalDamageTaken,
                skillUsageCount, upgradeHistory);
        }
    }
}
