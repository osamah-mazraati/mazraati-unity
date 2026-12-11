using UnityEngine;
using UnityEngine.UI;
using Mazraati.Core;
using Mazraati.Economy;
using Mazraati.Farming;

namespace Mazraati.UI
{
    /// <summary>
    /// Builds and updates the whole Phase 1 interface: coin and level readout, crop picker,
    /// a hint line and a short message line. Everything is right aligned for Arabic.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        public CropType SelectedCrop { get; private set; }

        private FarmManager farm;
        private Wallet wallet;
        private Canvas canvas;
        private Text coinsText;
        private Text levelText;
        private Text hintText;
        private Text messageText;
        private Button[] cropButtons;
        private float messageTimer;

        public void Initialize(FarmManager farmManager, Wallet playerWallet)
        {
            farm = farmManager;
            wallet = playerWallet;
            SelectedCrop = CropType.Wheat;

            canvas = UIBuilder.CreateCanvas("HUD");
            canvas.transform.SetParent(transform, false);

            BuildTopBar();
            BuildBottomBar();

            messageText = UIBuilder.CreateText(canvas.transform, "Message", "", 44, GamePalette.Accent, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -260f), new Vector2(900f, 80f));
            messageText.gameObject.SetActive(false);

            if (farm != null) farm.Changed += Refresh;
            if (wallet != null) wallet.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (farm != null) farm.Changed -= Refresh;
            if (wallet != null) wallet.Changed -= Refresh;
        }

        private void BuildTopBar()
        {
            RectTransform bar = UIBuilder.CreatePanel(canvas.transform, "TopBar",
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -20f), new Vector2(-40f, 160f), GamePalette.Panel);

            coinsText = UIBuilder.CreateText(bar, "Coins", "", 46, GamePalette.Accent, TextAnchor.MiddleRight,
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-30f, 0f), new Vector2(420f, 80f));

            levelText = UIBuilder.CreateText(bar, "Level", "", 40, GamePalette.TextLight, TextAnchor.MiddleLeft,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(30f, 0f), new Vector2(560f, 80f));
        }

        private void BuildBottomBar()
        {
            RectTransform bar = UIBuilder.CreatePanel(canvas.transform, "BottomBar",
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 20f), new Vector2(-40f, 300f), GamePalette.Panel);

            Text title = UIBuilder.CreateText(bar, "CropTitle", Localization.Get("ui.selectCrop"), 36, GamePalette.TextLight,
                TextAnchor.MiddleRight, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -18f), new Vector2(600f, 60f));

            hintText = UIBuilder.CreateText(bar, "Hint", Localization.Get("ui.hint"), 30, GamePalette.TextLight,
                TextAnchor.MiddleRight, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-30f, 18f), new Vector2(980f, 70f));

            CropDefinition[] crops = CropCatalog.All;
            cropButtons = new Button[crops.Length];
            float buttonWidth = 280f;
            float buttonHeight = 120f;
            for (int i = 0; i < crops.Length; i++)
            {
                CropType crop = crops[i].Type;
                int cost = crops[i].SeedCost;
                string label = Localization.Get(crops[i].NameKey) + "  " + cost;
                float x = -30f - i * (buttonWidth + 20f);

                Button button = UIBuilder.CreateButton(bar, "Crop_" + crop, label, 36,
                    GamePalette.ButtonIdle, GamePalette.TextLight, null,
                    new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                    new Vector2(x, -90f), new Vector2(buttonWidth, buttonHeight));

                Button captured = button;
                CropType capturedCrop = crop;
                button.onClick.AddListener(delegate { SelectCrop(capturedCrop); });
                cropButtons[i] = captured;
            }
        }

        public void SelectCrop(CropType crop)
        {
            SelectedCrop = crop;
            Refresh();
        }

        public void ShowMessage(string key)
        {
            if (messageText == null) return;
            messageText.text = Localization.Get(key);
            messageText.gameObject.SetActive(true);
            messageTimer = 2.2f;
        }

        public void ShowPlotInfo(FarmPlot plot)
        {
            if (hintText == null || plot == null) return;

            if (plot.IsEmpty)
            {
                hintText.text = Localization.Get("state.empty");
                return;
            }

            if (plot.IsReady)
            {
                hintText.text = Localization.Get("state.ready");
                return;
            }

            int percent = Mathf.RoundToInt(plot.Progress01(System.DateTime.UtcNow.Ticks) * 100f);
            hintText.text = Localization.Get("state.growing") + " " + percent + "%";
        }

        public void ResetHint()
        {
            if (hintText != null) hintText.text = Localization.Get("ui.hint");
        }

        private void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.unscaledDeltaTime;
                if (messageTimer <= 0f && messageText != null) messageText.gameObject.SetActive(false);
            }
        }

        public void Refresh()
        {
            if (wallet != null)
            {
                if (coinsText != null) coinsText.text = Localization.Get("ui.coins") + " " + wallet.Coins;
                if (levelText != null)
                {
                    levelText.text = Localization.Get("ui.level") + " " + wallet.Level + "  -  "
                        + Localization.Get("ui.xp") + " " + wallet.Xp + "/" + wallet.XpToNextLevel;
                }
            }

            if (cropButtons == null) return;
            CropDefinition[] crops = CropCatalog.All;
            for (int i = 0; i < cropButtons.Length && i < crops.Length; i++)
            {
                bool selected = crops[i].Type == SelectedCrop;
                UIBuilder.SetButtonColor(cropButtons[i], selected ? GamePalette.ButtonSelected : GamePalette.ButtonIdle);
            }
        }
    }
}
