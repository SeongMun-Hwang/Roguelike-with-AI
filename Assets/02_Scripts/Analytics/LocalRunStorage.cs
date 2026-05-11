using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;

namespace AI.Analytics
{
    public class LocalRunStorage : MonoBehaviour
    {
        public static LocalRunStorage Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void SaveRun(List<GameEvent> allEvents, RunSummaryData summary)
        {
            string fileName = $"RunData_{DateTime.Now:yyyyMMDD_HHmm}.json";
            string path = Path.Combine(Application.persistentDataPath, fileName);

            RunSaveData data = new RunSaveData
            {
                timestamp = DateTime.Now.ToString(),
                summary = summary,
                events = allEvents
            };

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(path, json);
            Debug.Log($"<color=green>[Storage]</color> Run saved to: {path}");
        }

        [Serializable]
        private class RunSaveData
        {
            public string timestamp;
            public RunSummaryData summary;
            public List<GameEvent> events;
        }
    }
}
