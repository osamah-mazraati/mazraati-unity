using UnityEngine;

namespace Mazraati.Farming
{
    /// <summary>Data for one crop: cost, timings, reward and how it looks at each stage.</summary>
    public class CropDefinition
    {
        public CropType Type;
        public string NameKey;
        public int SeedCost;
        public int HarvestCoins;
        public int HarvestXp;

        /// <summary>Seconds per growth stage. Four stages means three intervals to ready.</summary>
        public float SecondsPerStage;

        public int StageCount = 4;
        public float[] StageScale = new float[] { 0.18f, 0.34f, 0.52f, 0.72f };
        public Color[] StageColor = new Color[4];

        public float TotalSeconds
        {
            get { return SecondsPerStage * (StageCount - 1); }
        }
    }
}
