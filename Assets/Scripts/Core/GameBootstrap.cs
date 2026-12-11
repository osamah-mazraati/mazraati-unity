using UnityEngine;
using UnityEngine.EventSystems;
using Mazraati.Economy;
using Mazraati.Farming;
using Mazraati.SaveSystem;
using Mazraati.Settings;
using Mazraati.UI;

namespace Mazraati.Core
{
    /// <summary>
    /// The only script you add to the scene. It builds the whole Phase 1 slice at runtime:
    /// light, ground, farm grid, isometric camera, interface, save loading and autosave.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Tooltip("Tick this to ignore the existing save file and start a new farm.")]
        public bool StartFresh = false;

        private Wallet wallet;
        private FarmManager farm;
        private HudController hud;
        private Camera mainCamera;
        private FarmPlot[] plots;

        private void Awake()
        {
            Application.targetFrameRate = 60;

            EnsureLight();
            BuildGround();
            BuildCamera();
            BuildPlots();
            EnsureEventSystem();
            BuildGame();
            BuildInterface();
            BuildSelector();
            BuildAutoSaver();

            Debug.Log("Mazraati: save file is " + SaveStore.SavePath);
        }

        private void EnsureLight()
        {
            Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional) return;
            }

            GameObject lightObject = new GameObject("Sun");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sun.color = new Color(1f, 0.97f, 0.9f);
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.6f);
        }

        private void BuildGround()
        {
            float size = Mathf.Max(GameSettings.GridColumns, GameSettings.GridRows) * GameSettings.TileSpacing + 14f;
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.2f, 0f);
            ground.transform.localScale = new Vector3(size / 10f, 1f, size / 10f);
            Renderer renderer = ground.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = PrimitiveFactory.CreateMaterial(GamePalette.Grass);
        }

        private void BuildCamera()
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                mainCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            mainCamera.orthographic = true;
            mainCamera.orthographicSize = GameSettings.CameraStartZoom;
            mainCamera.transform.position = new Vector3(0f, 16f, -14f);
            mainCamera.transform.rotation = Quaternion.Euler(42f, 0f, 0f);
            mainCamera.backgroundColor = GamePalette.Sky;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.nearClipPlane = 0.3f;
            mainCamera.farClipPlane = 120f;

            IsoCameraController controller = mainCamera.GetComponent<IsoCameraController>();
            if (controller == null) controller = mainCamera.gameObject.AddComponent<IsoCameraController>();

            float limit = Mathf.Max(GameSettings.GridColumns, GameSettings.GridRows) * GameSettings.TileSpacing * 0.5f
                + GameSettings.CameraPanMargin;
            controller.Configure(mainCamera, limit, limit);
        }

        private void BuildPlots()
        {
            GameObject farmRoot = new GameObject("Farm");
            farmRoot.transform.position = Vector3.zero;

            int total = GameSettings.GridColumns * GameSettings.GridRows;
            plots = new FarmPlot[total];

            float halfColumns = (GameSettings.GridColumns - 1) * 0.5f;
            float halfRows = (GameSettings.GridRows - 1) * 0.5f;

            int index = 0;
            for (int row = 0; row < GameSettings.GridRows; row++)
            {
                for (int column = 0; column < GameSettings.GridColumns; column++)
                {
                    float x = (column - halfColumns) * GameSettings.TileSpacing;
                    float z = (row - halfRows) * GameSettings.TileSpacing;

                    GameObject plotObject = new GameObject("Plot_" + index);
                    plotObject.transform.SetParent(farmRoot.transform, false);
                    plotObject.transform.localPosition = new Vector3(x, 0f, z);

                    FarmPlot plot = plotObject.AddComponent<FarmPlot>();
                    plot.Build(index, GameSettings.TileSize);
                    plots[index] = plot;
                    index++;
                }
            }
        }

        private void EnsureEventSystem()
        {
            EventSystem[] existing = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            if (existing.Length > 0) return;

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private void BuildGame()
        {
            SaveData save = StartFresh ? null : SaveStore.Load();

            if (save != null)
            {
                wallet = new Wallet(save.coins, save.xp, save.level);
            }
            else
            {
                wallet = new Wallet(GameSettings.StartCoins, 0, GameSettings.StartLevel);
            }

            farm = gameObject.AddComponent<FarmManager>();
            farm.Setup(wallet, plots);
            if (save != null) farm.Apply(save, wallet);
        }

        private void BuildInterface()
        {
            hud = gameObject.AddComponent<HudController>();
            hud.Initialize(farm, wallet);
        }

        private void BuildSelector()
        {
            PlotSelector selector = gameObject.AddComponent<PlotSelector>();
            selector.Initialize(mainCamera, OnPlotTapped);
        }

        private void BuildAutoSaver()
        {
            AutoSaver saver = gameObject.AddComponent<AutoSaver>();
            saver.Owner = this;
        }

        private void OnPlotTapped(FarmPlot plot)
        {
            if (plot == null || farm == null || hud == null) return;

            if (plot.IsEmpty)
            {
                hud.ShowMessage(farm.Plant(plot, hud.SelectedCrop));
            }
            else if (plot.IsReady)
            {
                hud.ShowMessage(farm.Harvest(plot));
            }
            else
            {
                hud.ShowMessage("msg.growing");
            }

            hud.ShowPlotInfo(plot);
        }

        /// <summary>Called by the autosaver, and safe to call any time.</summary>
        public void SaveNow()
        {
            if (farm == null) return;
            SaveStore.Save(farm.Capture());
        }

        public void DeleteSaveAndRestart()
        {
            SaveStore.Delete();
            Debug.Log("Mazraati: save deleted. Press Play again to start a new farm.");
        }
    }
}
