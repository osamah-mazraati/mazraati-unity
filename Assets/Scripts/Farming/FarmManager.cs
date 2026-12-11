using System;
using UnityEngine;
using Mazraati.Economy;
using Mazraati.SaveSystem;

namespace Mazraati.Farming
{
    /// <summary>
    /// Owns the plots and the rules of planting and harvesting. It returns localisation keys
    /// for anything the player should read, so the UI stays free of game rules.
    /// </summary>
    public class FarmManager : MonoBehaviour
    {
        public Wallet Wallet;
        public FarmPlot[] Plots;

        public event Action Changed;

        private float refreshTimer;
        private const float RefreshInterval = 0.2f;

        public void Setup(Wallet wallet, FarmPlot[] plots)
        {
            Wallet = wallet;
            Plots = plots;
            if (Wallet != null) Wallet.Changed += RaiseChanged;
        }

        private void OnDestroy()
        {
            if (Wallet != null) Wallet.Changed -= RaiseChanged;
        }

        private void Update()
        {
            refreshTimer += Time.unscaledDeltaTime;
            if (refreshTimer < RefreshInterval) return;
            refreshTimer = 0f;

            long now = DateTime.UtcNow.Ticks;
            bool changed = false;
            if (Plots != null)
            {
                for (int i = 0; i < Plots.Length; i++)
                {
                    if (Plots[i] == null) continue;
                    if (Plots[i].Refresh(now)) changed = true;
                }
            }
            if (changed) RaiseChanged();
        }

        public long NowTicks
        {
            get { return DateTime.UtcNow.Ticks; }
        }

        /// <summary>Returns a localisation key for the message to show the player.</summary>
        public string Plant(FarmPlot plot, CropType crop)
        {
            if (plot == null) return "msg.noPlot";
            if (!plot.IsEmpty) return plot.IsReady ? "msg.harvestFirst" : "msg.growing";

            CropDefinition definition = CropCatalog.Get(crop);
            if (Wallet == null || !Wallet.TrySpend(definition.SeedCost)) return "msg.noCoins";

            plot.Plant(crop, NowTicks);
            RaiseChanged();
            return "msg.planted";
        }

        /// <summary>Returns a localisation key. On success the key is "msg.harvested".</summary>
        public string Harvest(FarmPlot plot)
        {
            if (plot == null) return "msg.noPlot";
            if (plot.IsEmpty) return "msg.emptyPlot";
            if (!plot.IsReady) return "msg.notReady";

            CropDefinition definition = plot.Definition;
            plot.Clear();
            if (Wallet != null)
            {
                Wallet.AddCoins(definition.HarvestCoins);
                Wallet.AddXp(definition.HarvestXp);
            }
            RaiseChanged();
            return "msg.harvested";
        }

        public SaveData Capture()
        {
            SaveData data = new SaveData();
            if (Wallet != null)
            {
                data.coins = Wallet.Coins;
                data.xp = Wallet.Xp;
                data.level = Wallet.Level;
            }
            if (Plots != null)
            {
                for (int i = 0; i < Plots.Length; i++)
                {
                    PlotSaveData plotData = new PlotSaveData();
                    plotData.index = i;
                    if (Plots[i] != null && !Plots[i].IsEmpty)
                    {
                        plotData.occupied = true;
                        plotData.crop = Plots[i].Crop.ToString();
                        plotData.plantedTicksUtc = Plots[i].PlantedTicksUtc;
                    }
                    data.plots.Add(plotData);
                }
            }
            return data;
        }

        public void Apply(SaveData data, Wallet wallet)
        {
            if (data == null) return;
            Wallet = wallet;
            if (Plots == null) return;

            long now = NowTicks;
            for (int i = 0; i < Plots.Length; i++)
            {
                if (Plots[i] == null) continue;
                Plots[i].Clear();
            }

            for (int i = 0; i < data.plots.Count; i++)
            {
                PlotSaveData plotData = data.plots[i];
                if (plotData == null || !plotData.occupied) continue;
                if (plotData.index < 0 || plotData.index >= Plots.Length) continue;
                FarmPlot plot = Plots[plotData.index];
                if (plot == null) continue;

                CropType crop;
                try
                {
                    crop = (CropType)Enum.Parse(typeof(CropType), plotData.crop);
                }
                catch (Exception)
                {
                    crop = CropType.Wheat;
                }
                plot.Restore(crop, plotData.plantedTicksUtc, now);
            }
            RaiseChanged();
        }

        private void RaiseChanged()
        {
            if (Changed != null) Changed();
        }
    }
}
