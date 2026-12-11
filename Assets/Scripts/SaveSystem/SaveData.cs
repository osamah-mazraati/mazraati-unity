using System;
using System.Collections.Generic;

namespace Mazraati.SaveSystem
{
    /// <summary>One plot as it is written to disk.</summary>
    [Serializable]
    public class PlotSaveData
    {
        public int index;
        public bool occupied;
        public string crop = "";
        public long plantedTicksUtc;
    }

    /// <summary>The whole save file. Keep this stable: later phases add fields, never rename.</summary>
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int coins;
        public int xp;
        public int level = 1;
        public long savedAtTicksUtc;
        public List<PlotSaveData> plots = new List<PlotSaveData>();
    }
}
