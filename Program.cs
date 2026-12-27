using Gribland.Input;
using Gribland.Models;

namespace Gribland
{
    class Program
    {
        static async Task PrepareScreenForScan(ScreenCapture capture, CancellationToken token)
        {
            MouseControl.MoveTo(new Point(600, 300));

            // Даём игре время убрать тултип
            await Task.Delay(100, token);

            // Получаем чистый кадр
            capture.Update();
        }

        static async Task Main()
        {
            using ScreenCapture capture = new();
            ScreenAnalysis analysis = new(capture);

            using CancellationTokenSource shutdown = new();

            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                shutdown.Cancel();
            };

            MouseControl.MoveTo(new Point(600, 300));

            Console.WriteLine("Gribland Autosell запущен.");
            Console.WriteLine("Для остановки нажмите Ctrl+C.");

            try
            {
                await RunController(
                    capture,
                    analysis,
                    shutdown.Token
                );
            }
            catch (OperationCanceledException)
            {
                // Штатная остановка
            }

            Console.WriteLine("Работа завершена.");
        }

        static async Task RunController(
            ScreenCapture capture,
            ScreenAnalysis analysis,
            CancellationToken token)
        {
            bool noTradesHandled = false;

            while (!token.IsCancellationRequested)
            {
                // 1. Получаем актуальный кадр
                capture.Update();

                // 2. Проверяем наличие торгового интерфейса
                if (!analysis.IsTradingGUIOpen())
                {
                    await Task.Delay(Settings.ScreenCheckInterval, token);
                    continue;
                }

                // Подготавливаем экран к распознаванию
                await PrepareScreenForScan(capture, token);

                // 3. Определяем торговца
                var traderType = analysis.GetTraderType();

                // 4. Ищем доступные предложения
                Point[] activeButtons = analysis
                    .GetActiveTradingButtons(traderType)
                    .ToArray();

                if (activeButtons.Length == 0)
                {
                    Console.WriteLine("Нет доступных предложений.");

                    if (!noTradesHandled)
                    {
                        Console.WriteLine("Торговля завершена!");

                        KeyboardControl.PressEscape();
                        noTradesHandled = true;
                    }

                    await Task.Delay(Settings.ScreenCheckInterval, token);
                    continue;
                }

                noTradesHandled = false;

                // 5. Выбираем первую доступную ячейку
                Point target = activeButtons[0];

                Point clickPoint = new(
                    target.X + 77,
                    target.Y
                );

                Console.WriteLine(
                    $"Обрабатываем ячейку: {target.X}, {target.Y}"
                );

                MouseControl.MoveTo(clickPoint);

                // 6. Запускаем непрерывный поток кликов
                using CancellationTokenSource clickCts =
                    CancellationTokenSource.CreateLinkedTokenSource(token);

                Task<long> clickTask = Task.Run(() => Clicker.Run(clickPoint, clickCts.Token));

                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        await Task.Delay(
                            Settings.ScreenCheckInterval,
                            token
                        );

                        // Проверяем, не завершился ли кликер с ошибкой
                        if (clickTask.IsFaulted)
                            await clickTask;

                        // 7. Получаем новый кадр
                        capture.Update();

                        // Торговец мог закрыть интерфейс
                        if (!analysis.IsTradingGUIOpen())
                        {
                            Console.WriteLine("Торговый интерфейс закрыт.");
                            break;
                        }

                        // 8. Проверяем цвет выбранной ячейки
                        if (!analysis.IsTradingButtonActive(target))
                        {
                            Console.WriteLine("Предложение обработано.");
                            break;
                        }
                    }
                }
                finally
                {
                    // 9. Останавливаем клики и дожидаемся завершения
                    clickCts.Cancel();
                    await clickTask;
                }

                // Возвращаемся к началу цикла:
                // новый скриншот и повторное сканирование.
            }
        }
    }
}
