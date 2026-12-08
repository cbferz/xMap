using System;
using System.IO;
using UnityEngine;

namespace XMap.Core
{
    public static class LocalSaveSystem
    {
        private const int CurrentVersion = 1;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "xmap-world.json");
        private static string BackupPath => SavePath + ".bak";

        [Serializable]
        private sealed class VersionedSave
        {
            public int version = CurrentVersion;
            public MapSaveData data;
        }

        public static void Save(MapSaveData data)
        {
            var envelope = new VersionedSave { data = data };
            string temp = SavePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(envelope, true));
            if (File.Exists(SavePath)) File.Copy(SavePath, BackupPath, true);
            if (File.Exists(SavePath)) File.Delete(SavePath);
            File.Move(temp, SavePath);
        }

        public static MapSaveData Load()
        {
            if (File.Exists(SavePath))
            {
                MapSaveData current = TryRead(SavePath);
                if (current != null) return current;
            }
            if (File.Exists(BackupPath))
            {
                MapSaveData backup = TryRead(BackupPath);
                if (backup != null)
                {
                    Debug.LogWarning("xMap: загружена резервная копия сохранения.");
                    return backup;
                }
            }
            return null;
        }

        private static MapSaveData TryRead(string path)
        {
            try
            {
                var envelope = JsonUtility.FromJson<VersionedSave>(File.ReadAllText(path));
                if (envelope == null || envelope.version > CurrentVersion) return null;
                return envelope.data;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("xMap: сохранение " + path + " не удалось прочитать: " + exception.Message);
                return null;
            }
        }
    }
}
