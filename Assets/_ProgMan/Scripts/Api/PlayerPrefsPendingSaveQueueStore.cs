using System;
using UnityEngine;

namespace ProgMan.Api
{
    public sealed class PlayerPrefsPendingSaveQueueStore : IPendingSaveQueueStore
    {
        public const string DefaultKey = "progman:api:pendingSaveQueue:v1";

        private readonly string key;

        public PlayerPrefsPendingSaveQueueStore(string key = DefaultKey)
        {
            this.key = string.IsNullOrEmpty(key) ? DefaultKey : key;
        }

        public PendingSaveQueueSnapshot Load()
        {
            if (!PlayerPrefs.HasKey(key))
            {
                return new PendingSaveQueueSnapshot();
            }

            string json = PlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                return new PendingSaveQueueSnapshot();
            }

            try
            {
                PendingSaveQueueSnapshot snapshot = JsonUtility.FromJson<PendingSaveQueueSnapshot>(json);
                return PendingSaveQueue.CloneSnapshot(snapshot);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[ProgMan API] Pending save queue restore failed: " + exception.Message);
                return new PendingSaveQueueSnapshot();
            }
        }

        public void Save(PendingSaveQueueSnapshot snapshot)
        {
            string json = JsonUtility.ToJson(PendingSaveQueue.CloneSnapshot(snapshot));
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}
