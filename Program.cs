using Gribland.Enums;
using Gribland.Models;

namespace Gribland
{
    class Program
    {
        static void Main()
        {
            using ScreenCapture capture = new();
            ScreenAnalysis analysis = new(capture);

            Console.WriteLine("Нажми ESC для выхода.");

            while (true)
            {
                capture.Update();

                if (analysis.IsTradingGUIOpen())
                {
                    TraderType traderType = analysis.GetTraderType();

                    IEnumerable<Point> activeButtons =
                        analysis.GetActiveTradingButtons(traderType);

                    Console.WriteLine($"Торговец: {traderType}");

                    foreach (Point point in activeButtons)
                    {
                        Console.WriteLine($"Активная ячейка: {point}");
                    }
                }

                Thread.Sleep(5000);
            }
        }
    }
}
