namespace Mazraati.Settings
{
    /// <summary>All tunable numbers for Phase 1 live here, so balance is one file.</summary>
    public static class GameSettings
    {
        public const int GridColumns = 3;
        public const int GridRows = 3;
        public const float TileSpacing = 2.6f;
        public const float TileSize = 2.2f;

        public const int StartCoins = 120;
        public const int StartLevel = 1;

        public const float AutoSaveSeconds = 15f;
        public const string SaveFileName = "mazraati-save.json";
        public const int SaveVersion = 1;

        public const float CameraMinZoom = 5f;
        public const float CameraMaxZoom = 16f;
        public const float CameraStartZoom = 8.5f;
        public const float CameraPanMargin = 8f;

        public const string FontResourcePath = "Fonts/Amiri-Regular";
    }
}
