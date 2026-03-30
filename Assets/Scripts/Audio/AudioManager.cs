using UnityEngine;
using FitRogue;

namespace FitRogue.Audio
{
    /// <summary>
    /// Generates procedural sound effects for combat.
    /// No audio files needed — all sounds synthesized at runtime.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Range(0f, 1f)]
        public float masterVolume = 0.7f;

        private int sampleRate = 44100;
        private AudioSource bgmSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public static void PlayCast(SkillTier tier)
        {
            if (Instance == null) return;
            Instance.PlaySoundCached("cast", tier);
        }

        public static void PlayImpact(SkillTier tier)
        {
            if (Instance == null) return;
            Instance.PlaySoundCached("impact", tier);
        }

        public static void PlayAOE()
        {
            if (Instance == null) return;
            Instance.PlaySoundCached("aoe", SkillTier.Ultimate);
        }

        public static void PlayHit()
        {
            if (Instance == null) return;
            Instance.PlayOneShot(GenerateHitSound(), 0.4f);
        }

        public static void PlayKill()
        {
            if (Instance == null) return;
            Instance.PlayOneShot(GenerateKillSound(), 0.6f);
        }

        public static void PlayUISelect()
        {
            if (Instance == null) return;
            Instance.PlayOneShot(GenerateUISelectSound(), 0.3f);
        }

        private void PlaySoundCached(string type, SkillTier tier)
        {
            AudioClip clip = GenerateSound(type, tier);
            PlayOneShot(clip, masterVolume);
        }

        private void PlayOneShot(AudioClip clip, float volume)
        {
            if (clip == null) return;
            var obj = new GameObject("SFX_" + clip.name);
            obj.transform.SetParent(transform);
            var source = obj.AddComponent<AudioSource>();
            source.clip = clip;
            source.volume = Mathf.Clamp01(volume * masterVolume);
            source.Play();
            Destroy(obj, clip.length);
        }

        private AudioClip GenerateSound(string type, SkillTier tier)
        {
            switch (type)
            {
                case "cast":
                    return GenerateCastSound(tier);
                case "impact":
                    return GenerateImpactSound(tier);
                case "aoe":
                    return GenerateAOESound();
                default:
                    return GenerateTone(440, 0.1f);
            }
        }

        private AudioClip GenerateCastSound(SkillTier tier)
        {
            switch (tier)
            {
                case SkillTier.Warmup:
                    return GenerateSweepSound(300, 600, 0.15f, 0.08f);
                case SkillTier.Standard:
                    return GenerateSweepSound(400, 900, 0.12f, 0.1f);
                case SkillTier.Ultimate:
                    return GenerateChargedSound(0.2f);
                default:
                    return GenerateTone(440, 0.1f);
            }
        }

        private AudioClip GenerateImpactSound(SkillTier tier)
        {
            switch (tier)
            {
                case SkillTier.Warmup:
                    return GenerateNoiseBurstSound(0.08f, 800, 0.6f);
                case SkillTier.Standard:
                    return GenerateNoiseBurstSound(0.1f, 1200, 0.5f);
                case SkillTier.Ultimate:
                    return GenerateExplosionSound(0.3f);
                default:
                    return GenerateTone(440, 0.1f);
            }
        }

        private AudioClip GenerateAOESound()
        {
            return GenerateExplosionSound(0.4f);
        }

        // --- Low-level sound generators ---

        private AudioClip GenerateTone(float frequency, float duration)
        {
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t);
            }
            return MakeClip("Tone", data);
        }

        private AudioClip GenerateSweepSound(float startFreq, float endFreq, float duration, float sweepDuration)
        {
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float sweepT = Mathf.Clamp01(t / sweepDuration);
                float freq = Mathf.Lerp(startFreq, endFreq, sweepT);
                float envelope = 1f - Mathf.Clamp01(t / duration, 0f, 1f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope;
            }
            return MakeClip("Sweep", data);
        }

        private AudioClip GenerateChargedSound(float duration)
        {
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = 1f - Mathf.Clamp01(t / duration, 0f, 1f);
                // Rising pitch with harmonics
                float baseFreq = 200f + t * 3000f;
                float harmonic1 = baseFreq * 1.5f;
                data[i] = (Mathf.Sin(2f * Mathf.PI * baseFreq * t) * 0.6f
                    + Mathf.Sin(2f * Mathf.PI * harmonic1 * t) * 0.3f) * envelope;
            }
            return MakeClip("Charged", data);
        }

        private AudioClip GenerateNoiseBurstSound(float duration, float frequency, float decay)
        {
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t / duration * 3f) * decay;
                float noise = (Random.value * 2f - 1f) * 0.3f;
                float tone = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.5f;
                data[i] = (noise + tone) * envelope;
            }
            return MakeClip("Burst", data);
        }

        private AudioClip GenerateExplosionSound(float duration)
        {
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t / duration * 2.5f);
                // Low rumble + high crack
                float rumble = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.4f;
                float crack = Mathf.Sin(2f * Mathf.PI * 800f * t) * 0.3f;
                float noise = (Random.value * 2f - 1f) * 0.2f;
                data[i] = (rumble + crack + noise) * envelope;
            }
            return MakeClip("Explosion", data);
        }

        private AudioClip GenerateHitSound()
        {
            return GenerateNoiseBurstSound(0.06f, 600, 0.5f);
        }

        private AudioClip GenerateKillSound()
        {
            return GenerateSweepSound(800, 200, 0.15f, 0.1f);
        }

        private AudioClip GenerateUISelectSound()
        {
            return GenerateTone(880, 0.05f);
        }

        private AudioClip MakeClip(string name, float[] data)
        {
            float max = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float absVal = Mathf.Abs(data[i]);
                if (absVal > max) max = absVal;
            }
            if (max > 0.001f)
            {
                for (int i = 0; i < data.Length; i++)
                    data[i] = data[i] / max * 0.8f;
            }

            var clip = AudioClip.Create(name, data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
