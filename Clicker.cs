
using Gribland.Input;
using System.Diagnostics;

namespace Gribland
{
    public static class Clicker
    {
        public static long Run(CancellationToken token)
        {
            int targetCps = Settings.TargetCPS;

            if (targetCps < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(Settings.TargetCPS)
                );

            // Режим без ограничения
            if (targetCps == 0)
            {
                long clicks = 0;

                while (!token.IsCancellationRequested)
                {
                    MouseControl.LeftClick();
                    clicks++;
                }

                return clicks;
            }

            long interval = Stopwatch.Frequency / targetCps;
            long nextClick = Stopwatch.GetTimestamp();
            long totalClicks = 0;

            while (!token.IsCancellationRequested)
            {
                // Ждём запланированного момента клика
                while (!token.IsCancellationRequested)
                {
                    long remaining =
                        nextClick - Stopwatch.GetTimestamp();

                    if (remaining <= 0)
                        break;

                    // Грубое ожидание
                    if (remaining > Stopwatch.Frequency / 500)
                    {
                        if (token.WaitHandle.WaitOne(1))
                            break;
                    }
                    // Точное ожидание последних ~2 мс
                    else
                    {
                        Thread.SpinWait(10);
                    }
                }

                if (token.IsCancellationRequested)
                    break;

                MouseControl.LeftClick();
                totalClicks++;

                nextClick += interval;

                // Не допускаем серии ускоренных кликов
                // при опоздании относительно расписания
                long now = Stopwatch.GetTimestamp();

                if (nextClick <= now)
                    nextClick = now + interval;
            }

            return totalClicks;
        }
    }
}
