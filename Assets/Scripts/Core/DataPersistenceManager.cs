using UnityEngine;
using System.Collections.Generic;

namespace FitRogue.Core
{
    public class DataPersistenceManager : MonoBehaviour
    {
        public static DataPersistenceManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void Save<T>(string key, T data) where T : class
        {
            var json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }

        public T Load<T>(string key) where T : class
        {
            var json = PlayerPrefs.GetString(key, "");
            if (string.IsNullOrEmpty(json)) return null;
            return JsonUtility.FromJson<T>(json);
        }

        public void SaveTrainingRecord(Data.TrainingRecord record)
        {
            var list = LoadTrainingRecords();
            list.records.Add(record);
            Save("TrainingRecords", list);
        }

        public Data.TrainingRecordList LoadTrainingRecords()
        {
            var json = PlayerPrefs.GetString("TrainingRecords", "");
            if (string.IsNullOrEmpty(json))
                return new Data.TrainingRecordList();
            return JsonUtility.FromJson<Data.TrainingRecordList>(json);
        }
    }
}
