using UnityEngine;
using Mazraati.Settings;

namespace Mazraati.Core
{
    /// <summary>Saves on a timer and whenever the game loses focus, so progress is never lost.</summary>
    public class AutoSaver : MonoBehaviour
    {
        public GameBootstrap Owner;

        private float timer;

        private void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (timer < GameSettings.AutoSaveSeconds) return;
            timer = 0f;
            Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Save();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void Save()
        {
            if (Owner != null) Owner.SaveNow();
        }
    }
}
