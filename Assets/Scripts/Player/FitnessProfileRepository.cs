using UnityEngine;

namespace FitRogue.Player
{
    public class FitnessProfileRepository
    {
        private const string PROFILE_KEY = "FitnessProfile";

        public FitnessProfile Load()
        {
            var json = PlayerPrefs.GetString(PROFILE_KEY, "");
            if (string.IsNullOrEmpty(json))
                return null;
            return JsonUtility.FromJson<FitnessProfile>(json);
        }

        public void Save(FitnessProfile profile)
        {
            var json = JsonUtility.ToJson(profile);
            PlayerPrefs.SetString(PROFILE_KEY, json);
            PlayerPrefs.Save();
        }

        public bool Exists()
        {
            return PlayerPrefs.HasKey(PROFILE_KEY);
        }
    }
}
