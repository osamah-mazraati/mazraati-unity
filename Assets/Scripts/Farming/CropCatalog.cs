using UnityEngine;
using Mazraati.Core;

namespace Mazraati.Farming
{
    /// <summary>The crop table. Balance numbers live here and nowhere else.</summary>
    public static class CropCatalog
    {
        private static CropDefinition[] all;

        public static CropDefinition[] All
        {
            get
            {
                if (all == null) all = Build();
                return all;
            }
        }

        public static CropDefinition Get(CropType type)
        {
            CropDefinition[] crops = All;
            for (int i = 0; i < crops.Length; i++)
            {
                if (crops[i].Type == type) return crops[i];
            }
            return crops[0];
        }

        private static CropDefinition[] Build()
        {
            CropDefinition wheat = new CropDefinition();
            wheat.Type = CropType.Wheat;
            wheat.NameKey = "crop.wheat";
            wheat.SeedCost = 6;
            wheat.HarvestCoins = 14;
            wheat.HarvestXp = 4;
            wheat.SecondsPerStage = 8f;
            wheat.StageColor = new Color[] { GamePalette.Sprout, GamePalette.Stem, new Color(0.72f, 0.78f, 0.32f), GamePalette.Wheat };

            CropDefinition carrot = new CropDefinition();
            carrot.Type = CropType.Carrot;
            carrot.NameKey = "crop.carrot";
            carrot.SeedCost = 10;
            carrot.HarvestCoins = 24;
            carrot.HarvestXp = 6;
            carrot.SecondsPerStage = 12f;
            carrot.StageColor = new Color[] { GamePalette.Sprout, GamePalette.Stem, new Color(0.45f, 0.70f, 0.35f), GamePalette.Carrot };

            CropDefinition tomato = new CropDefinition();
            tomato.Type = CropType.Tomato;
            tomato.NameKey = "crop.tomato";
            tomato.SeedCost = 16;
            tomato.HarvestCoins = 40;
            tomato.HarvestXp = 9;
            tomato.SecondsPerStage = 18f;
            tomato.StageColor = new Color[] { GamePalette.Sprout, GamePalette.Stem, new Color(0.40f, 0.66f, 0.32f), GamePalette.Tomato };

            return new CropDefinition[] { wheat, carrot, tomato };
        }
    }
}
