using Gribland.Models;
using Gribland.Enums;

namespace Gribland
{
    public static class Settings
    {
        public static readonly string WindowTitle = "GribLand";
        public static readonly Point CaptureAnchor = new(623, 175);
        public static readonly int CaptureWidth = 674;
        public static readonly int CaptureHeight = 556;

        // Точка проверки GUI торговца
        public static readonly Point TradingGUIPoint = new(877, 246);
        public static readonly RgbColor TradingGUIColor = new(255, 255, 85);

        // Торговцы
        public static readonly IReadOnlyList<TraderSettings> Traders =
        [
            new(
                TraderType.Engineer,
                new(255, 85, 85),
                new(790, 175)
            ),
            new(
                TraderType.Beekeeper,
                new(255, 170, 0),
                new(772, 175)
            )
        ];
    }
}