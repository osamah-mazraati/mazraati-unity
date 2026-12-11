using System.Collections.Generic;

namespace Mazraati.UI
{
    /// <summary>
    /// Every player-facing string lives here. Arabic is the default; English is already wired
    /// so a language switch is a one line change, not a rewrite.
    /// Arabic strings are stored in logical order and shaped for display on the way out.
    /// </summary>
    public static class Localization
    {
        public enum Language
        {
            Arabic = 0,
            English = 1
        }

        public static Language Current = Language.Arabic;

        private static readonly Dictionary<string, string> ArabicText = new Dictionary<string, string>()
        {
            { "app.title", "مزرعتي" },
            { "ui.coins", "ذهب" },
            { "ui.level", "المستوى" },
            { "ui.xp", "خبرة" },
            { "ui.selectCrop", "اختر المحصول" },
            { "ui.hint", "اضغط على الأرض الفارغة للزراعة، وعلى المحصول الجاهز للحصاد" },
            { "ui.zoomHint", "اسحب بإصبع للتحريك، وبإصبعين للتقريب" },
            { "crop.wheat", "قمح" },
            { "crop.carrot", "جزر" },
            { "crop.tomato", "طماطم" },
            { "state.empty", "فارغة" },
            { "state.growing", "ينمو" },
            { "state.ready", "جاهز للحصاد" },
            { "msg.planted", "تمت الزراعة" },
            { "msg.harvested", "تم الحصاد" },
            { "msg.noCoins", "لا يوجد ذهب كافٍ" },
            { "msg.growing", "المحصول ما زال ينمو" },
            { "msg.notReady", "لم ينضج بعد" },
            { "msg.emptyPlot", "الأرض فارغة" },
            { "msg.harvestFirst", "احصد المحصول أولاً" },
            { "msg.noPlot", "لم يتم اختيار أرض" },
            { "msg.levelUp", "مبروك، ارتفع مستواك" }
        };

        private static readonly Dictionary<string, string> EnglishText = new Dictionary<string, string>()
        {
            { "app.title", "Mazraati" },
            { "ui.coins", "Coins" },
            { "ui.level", "Level" },
            { "ui.xp", "XP" },
            { "ui.selectCrop", "Choose a crop" },
            { "ui.hint", "Tap empty soil to plant, tap a ripe crop to harvest" },
            { "ui.zoomHint", "Drag to pan, pinch to zoom" },
            { "crop.wheat", "Wheat" },
            { "crop.carrot", "Carrot" },
            { "crop.tomato", "Tomato" },
            { "state.empty", "Empty" },
            { "state.growing", "Growing" },
            { "state.ready", "Ready" },
            { "msg.planted", "Planted" },
            { "msg.harvested", "Harvested" },
            { "msg.noCoins", "Not enough coins" },
            { "msg.growing", "Still growing" },
            { "msg.notReady", "Not ripe yet" },
            { "msg.emptyPlot", "The plot is empty" },
            { "msg.harvestFirst", "Harvest it first" },
            { "msg.noPlot", "No plot selected" },
            { "msg.levelUp", "Level up" }
        };

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;

            Dictionary<string, string> table = Current == Language.Arabic ? ArabicText : EnglishText;
            string value;
            if (!table.TryGetValue(key, out value))
            {
                value = key;
            }

            if (Current == Language.Arabic) return ArabicShaper.Shape(value);
            return value;
        }

        public static string Get(string key, object arg0)
        {
            return Get(key).Replace("{0}", arg0 == null ? string.Empty : arg0.ToString());
        }
    }
}
