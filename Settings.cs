using Gribland.Models;
using Gribland.Enums;

namespace Gribland
{
    public static class Settings
    {
        // Начало имени окна
        public static readonly string WindowTitle = "GribLand";
        public static readonly Point CaptureAnchor = new(623, 175);
        public static readonly int CaptureWidth = 674;
        public static readonly int CaptureHeight = 556;

        // Точка и цвет проверки GUI торговца
        public static readonly Point TradingGUIPoint = new(877, 246);
        public static readonly RgbColor TradingGUIColor = new(255, 255, 85);
        
        // Цвет стрелочки доступной сделки
        public static readonly RgbColor TradingButtonActiveColor = new(197, 197, 197);

        // Количество кликов за серию
        public static readonly int MaxClicks = 50;

        // Интервал проверки ячейки
        public static readonly int ScreenCheckInterval = 100;

        // Целевой CPS
        public static readonly int TargetCPS = 200;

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

        #region Координаты торговых точек
        // Координаты точек, доступные всем
        private static readonly Point[] BasicPoints = 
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

        // Координаты точек, запрещённые Инженеру
        private static readonly Point[] ForbiddenForEngineer =
        [
            new(958, 680),
            new(1166, 344),
            new(1166, 392)
        ];

        // Координаты точек, запрещённые Пчеловоду
        private static readonly Point[] ForbiddenForBeekeeper =
        [
            new(1166, 488),
            new(1166, 536)
        ];

        private static readonly Point[] EngineerTradePoints =
        [
            .. BasicPoints,
            .. ForbiddenForBeekeeper
        ];

        private static readonly Point[] BeekeeperTradePoints =
        [
            .. BasicPoints,
            .. ForbiddenForEngineer
        ];

        private static readonly Point[] NormalTradePoints =
        [
            .. BasicPoints,
            .. ForbiddenForBeekeeper,
            .. ForbiddenForEngineer
        ];
        #endregion Координаты торговых точек

        public static IReadOnlyList<Point> TradingButtonPoints(TraderType traderType)
        {
            return traderType switch
            {
              TraderType.Engineer => EngineerTradePoints,  
              TraderType.Beekeeper => BeekeeperTradePoints,
              TraderType.Normal => NormalTradePoints,
              _ => throw new ArgumentOutOfRangeException(nameof(traderType))
            };
        }
    }
}