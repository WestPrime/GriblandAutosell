using Gribland.Input;
using Gribland.Models;
using System.Diagnostics;

namespace Gribland
{
    class Program
    {
        static async Task Main()
        {
            MouseControl.MoveTo(new Point(600, 300));

            using CancellationTokenSource cts = new();

            Stopwatch stopwatch = Stopwatch.StartNew();

            Task<long> clickTask = Task.Run(
                () => Clicker.Run(cts.Token)
            );

            await Task.Delay(3000);

            cts.Cancel();

            long clicks = await clickTask;

            stopwatch.Stop();

            double cps = clicks / stopwatch.Elapsed.TotalSeconds;

            Console.WriteLine($"Кликов: {clicks:N0}");
            Console.WriteLine($"Время: {stopwatch.Elapsed.TotalSeconds:F3} сек.");
            Console.WriteLine($"Скорость: {cps:F1} CPS");
        }
    }
}