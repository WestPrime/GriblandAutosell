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

        public static readonly Point[] TradingButtonPoints(TraderType traderType)
        {
            List<Point> basicPoints = 
            [
                new(750, 344),	new(958, 344),
                new(750, 392),	new(958, 392),
                new(750, 440),	new(958, 440),	new(1166, 440),
                new(750, 488),	new(958, 488),	
                new(750, 536),	new(958, 536),	
                new(750, 584),	new(958, 584),	new(1166, 584),
                new(750, 632),	new(958, 632),	new(1166, 632),
                new(750, 680),	    	        new(1166, 680)
            ];

            List<Point> forbiddenForEngineer =
            [
                new(958, 680),
                new(1166, 344),
                new(1166, 392)
            ];

            List<Point> forbiddenForBeekeeper =
            [
                new(1166, 488),
                new(1166, 536)
            ];

            return traderType switch
            {
              TraderType.Engineer => basicPoints.Concat(forbiddenForBeekeeper).ToArray(),  
              TraderType.Beekeeper => basicPoints.Concat(forbiddenForEngineer).ToArray(),
              TraderType.Normal => basicPoints.Concat(forbiddenForBeekeeper).Concat(forbiddenForEngineer).ToArray()
            };
        }
    }
}