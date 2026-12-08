using System;
using System.IO;
using UnityEngine;

namespace XMap.Core
{
    public static class LocalSaveSystem
    {
        private const int CurrentVersion = 1;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "xmap-world.json");

        [Serializable]
        private sealed class VersionedSave
        {
            public int version = CurrentVersion;
            public MapSaveData data;
        }

        public static void Save(MapSaveData data)
        {
            var envelope = new VersionedSave { data = data };
            string json = JsonUtility.ToJson(envelope, true);
            string temp = SavePath + ".tmp";
            File.WriteAllText(temp, json);
            if (File.Exists(SavePath)) File.Copy(SavePath, SavePath + ".bak", true);
            if (File.Exists(SavePath)) File.Delete(SavePath);
            File.Move(temp, SavePath);
        }

        public static MapSaveData Load()
        {
            if (!File.Exists(SavePath)) return null;
            try
            {
                var envelope = JsonUtility.FromJson<VersionedSave>(File.ReadAllText(SavePath));
                if (envelope == null || envelope.version > CurrentVersion) return null;
                return envelope.data;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("xMap: сохранение не удалось прочитать: " + exception.Message);
                string backup = SavePath + ".bak";
                if (File.Exists(backup))
                {
                    try
                    {
                        var fallback = JsonUtility.FromJson<VersionedSave>(File.ReadAllText(backup));
                        return fallback != null && fallback.version <= CurrentVersion ? fallback.data : null;
                    }
                    catch { return null; }
                }
                return null;
            }
        }
    }
}
