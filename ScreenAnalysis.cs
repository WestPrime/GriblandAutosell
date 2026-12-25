
using Gribland.Enums;
using Gribland.Models;

namespace Gribland
{
    public class ScreenAnalysis
    {
        private readonly ScreenCapture _capture;

        public ScreenAnalysis(ScreenCapture capture)
        {
            _capture = capture;
        }

        /// <summary>
        /// Проверить, открыт ли интерфейс торговли
        /// </summary>
        public bool IsTradingGUIOpen()
        {
            RgbColor color = _capture.GetPixel(
                Settings.TradingGUIPoint
            );

            return color == Settings.TradingGUIColor;
        }

        /// <summary>
        /// Определить тип торговца
        /// </summary>
        /// <returns></returns>
        public TraderType GetTraderType()
        {
            foreach (TraderSettings ts in Settings.Traders)
            {
                if (_capture.GetPixel(ts.Point) == ts.Color)
                {
                    return ts.Type;
                }
            }

            return TraderType.Normal;
        }

        /// <summary>
        /// Проверка аактивных предложеие
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public bool IsTradingButtonActive(Point point)
        {
            RgbColor color = _capture.GetPixel(point);
            return color == Settings.TradingButtonActiveColor;
        }

        public IEnumerable<Point> GetActiveTradingButtons(TraderType tt)
        {
            foreach (Point pt in Settings.TradingButtonPoints(tt))
            {
                if (IsTradingButtonActive(pt))
                {
                    yield return pt;
                }
            }
        }
    }
}
