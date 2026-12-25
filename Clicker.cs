using Gribland.Input;
using Gribland.Models;
using System.Diagnostics;

namespace Gribland
{
    public static class Clicker
    {
        public static long Run(Point clickPoint, CancellationToken token)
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
                    if (!MouseControl.IsCursorAt(clickPoint))
                        MouseControl.MoveTo(clickPoint);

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

                    Thread.SpinWait(10);
                }

                if (token.IsCancellationRequested)
                    break;

                if (!MouseControl.IsCursorAt(clickPoint))
                    MouseControl.MoveTo(clickPoint);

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
