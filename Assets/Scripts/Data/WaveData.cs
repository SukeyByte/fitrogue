using System;
using System.Collections.Generic;

namespace FitRogue.Data
{
    [Serializable]
    public class WaveConfig
    {
        public int waveIndex;
        public int monsterCount;
        public float spawnInterval;
        public float hpMultiplier;
    }

    [Serializable]
    public class WavesConfig
    {
        public List<WaveConfig> waves = new List<WaveConfig>();
        public float restDuration = 30f;
        public float restDurationSingle = 40f;
    }
}
