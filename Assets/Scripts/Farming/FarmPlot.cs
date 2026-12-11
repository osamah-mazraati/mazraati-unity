using UnityEngine;
using Mazraati.Core;

namespace Mazraati.Farming
{
    /// <summary>
    /// One square of farmland. It owns its placeholder art and its growth maths.
    /// Growth is computed from the clock (UTC ticks), so it keeps going while the game is closed.
    /// </summary>
    public class FarmPlot : MonoBehaviour
    {
        public int Index;
        public PlotState State = PlotState.Empty;
        public CropType Crop = CropType.Wheat;
        public long PlantedTicksUtc;

        private CropDefinition definition;
        private Renderer soilRenderer;
        private Transform plantBody;
        private GameObject readyMarker;
        private bool selected;
        private float tileSize = 2.2f;
        private int lastStage = -1;

        public void Build(int index, float size)
        {
            Index = index;
            tileSize = size;
            State = PlotState.Empty;

            GameObject soil = PrimitiveFactory.CreateBox("Soil", transform, new Vector3(0f, -0.1f, 0f),
                new Vector3(tileSize, 0.2f, tileSize), GamePalette.Soil);
            soilRenderer = soil.GetComponent<Renderer>();

            BoxCollider box = gameObject.AddComponent<BoxCollider>();
            box.size = new Vector3(tileSize, 0.4f, tileSize);
            box.center = new Vector3(0f, 0f, 0f);

            plantBody = PrimitiveFactory.CreateSphere("Plant", transform, new Vector3(0f, 0.2f, 0f),
                Vector3.one * 0.01f, GamePalette.Sprout).transform;

            readyMarker = PrimitiveFactory.CreateSphere("Ready", transform, new Vector3(0f, 1.05f, 0f),
                Vector3.one * 0.22f, GamePalette.Marker);
            readyMarker.SetActive(false);
        }

        public bool IsEmpty
        {
            get { return State == PlotState.Empty; }
        }

        public bool IsReady
        {
            get { return State == PlotState.Ready; }
        }

        public CropDefinition Definition
        {
            get { return definition; }
        }

        public void Plant(CropType crop, long nowTicks)
        {
            Crop = crop;
            definition = CropCatalog.Get(crop);
            PlantedTicksUtc = nowTicks;
            State = PlotState.Growing;
            lastStage = -1;
            Refresh(nowTicks);
        }

        public void Restore(CropType crop, long plantedTicksUtc, long nowTicks)
        {
            Crop = crop;
            definition = CropCatalog.Get(crop);
            PlantedTicksUtc = plantedTicksUtc;
            State = PlotState.Growing;
            lastStage = -1;
            Refresh(nowTicks);
        }

        public void Clear()
        {
            State = PlotState.Empty;
            definition = null;
            PlantedTicksUtc = 0L;
            lastStage = -1;
            if (plantBody != null) plantBody.localScale = Vector3.one * 0.01f;
            if (readyMarker != null) readyMarker.SetActive(false);
        }

        public int StageIndex(long nowTicks)
        {
            if (State == PlotState.Empty || definition == null) return -1;
            double elapsed = ElapsedSeconds(nowTicks);
            int stage = Mathf.FloorToInt((float)(elapsed / definition.SecondsPerStage));
            if (stage < 0) stage = 0;
            if (stage > definition.StageCount - 1) stage = definition.StageCount - 1;
            return stage;
        }

        public float Progress01(long nowTicks)
        {
            if (State == PlotState.Empty || definition == null) return 0f;
            if (definition.TotalSeconds <= 0.01f) return 1f;
            double elapsed = ElapsedSeconds(nowTicks);
            float progress = (float)(elapsed / definition.TotalSeconds);
            return Mathf.Clamp01(progress);
        }

        private double ElapsedSeconds(long nowTicks)
        {
            long delta = nowTicks - PlantedTicksUtc;
            if (delta < 0L) delta = 0L;
            return delta / 10000000.0;
        }

        /// <summary>Updates the placeholder art. Returns true when the visual stage changed.</summary>
        public bool Refresh(long nowTicks)
        {
            if (State == PlotState.Empty || definition == null)
            {
                if (soilRenderer != null) PrimitiveFactory.SetColor(soilRenderer, selected ? GamePalette.SoilSelected : GamePalette.Soil);
                return false;
            }

            int stage = StageIndex(nowTicks);
            bool ready = stage >= definition.StageCount - 1;
            State = ready ? PlotState.Ready : PlotState.Growing;

            if (plantBody != null)
            {
                float scale = definition.StageScale[stage];
                plantBody.localScale = new Vector3(scale, scale, scale);
                plantBody.localPosition = new Vector3(0f, 0.15f + scale * 0.5f, 0f);
                Renderer plantRenderer = plantBody.GetComponent<Renderer>();
                PrimitiveFactory.SetColor(plantRenderer, definition.StageColor[stage]);
            }

            if (readyMarker != null) readyMarker.SetActive(ready);
            if (soilRenderer != null) PrimitiveFactory.SetColor(soilRenderer, selected ? GamePalette.SoilSelected : GamePalette.Soil);

            bool changed = stage != lastStage;
            lastStage = stage;
            return changed;
        }

        public void SetSelected(bool value)
        {
            if (selected == value) return;
            selected = value;
            if (soilRenderer != null)
            {
                PrimitiveFactory.SetColor(soilRenderer, selected ? GamePalette.SoilSelected : GamePalette.Soil);
            }
        }

        public Vector3 TopPosition
        {
            get { return transform.position + new Vector3(0f, 1.6f, 0f); }
        }
    }
}
