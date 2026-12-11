using System;
using System.IO;
using UnityEngine;
using Mazraati.Settings;

namespace Mazraati.SaveSystem
{
    /// <summary>Reads and writes the save file as JSON under Application.persistentDataPath.</summary>
    public static class SaveStore
    {
        public static string SavePath
        {
            get { return Path.Combine(Application.persistentDataPath, GameSettings.SaveFileName); }
        }

        public static bool Exists()
        {
            return File.Exists(SavePath);
        }

        public static bool Save(SaveData data)
        {
            if (data == null) return false;
            try
            {
                data.version = GameSettings.SaveVersion;
                data.savedAtTicksUtc = DateTime.UtcNow.Ticks;
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
                return true;
            }
            catch (Exception error)
            {
                Debug.LogError("Mazraati: could not save. " + error.Message);
                return false;
            }
        }

        public static SaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath)) return null;
                string json = File.ReadAllText(SavePath);
                if (string.IsNullOrEmpty(json)) return null;
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                if (data == null) return null;
                if (data.plots == null) data.plots = new System.Collections.Generic.List<PlotSaveData>();
                return data;
            }
            catch (Exception error)
            {
                Debug.LogError("Mazraati: could not load the save, starting a new farm. " + error.Message);
                return null;
            }
        }

        public static void Delete()
        {
            try
            {
                if (File.Exists(SavePath)) File.Delete(SavePath);
            }
            catch (Exception error)
            {
                Debug.LogError("Mazraati: could not delete the save. " + error.Message);
            }
        }
    }
}
