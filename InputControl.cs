using System.Runtime.InteropServices;
using Gribland.Models;

namespace Gribland.Input
{
    public static class KeyboardControl
    {
        private const byte VK_ESCAPE = 0x1B;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        [DllImport("user32.dll")]
        private static extern void keybd_event(
            byte bVk,
            byte bScan,
            uint dwFlags,
            UIntPtr dwExtraInfo
        );

        public static void PressEscape()
        {
            keybd_event(VK_ESCAPE, 0, 0, UIntPtr.Zero);
            keybd_event(VK_ESCAPE, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }
    }

    public static class MouseControl
    {
        private const uint INPUT_MOUSE = 0;
        private const uint MOUSEEVENTF_MOVE = 0x0001;
        private const uint MOUSEEVENTF_ABSOLUTE = 0x8000;
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public UIntPtr dwExtraInfo;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(
            uint nInputs,
            INPUT[] pInputs,
            int cbSize
        );

        /// <summary>
        /// Переместить курсор в глобальные координаты экрана
        /// </summary>
        public static void MoveTo(Point point)
        {
            int width = GetSystemMetrics(0);
            int height = GetSystemMetrics(1);

            int x = (int)Math.Round(point.X * 65535.0 / (width - 1));
            int y = (int)Math.Round(point.Y * 65535.0 / (height - 1));

            SendMouseInput(x, y, MOUSEEVENTF_MOVE |
                                   MOUSEEVENTF_ABSOLUTE);
        }

        public static void LeftDown() =>
            SendMouseInput(0, 0, MOUSEEVENTF_LEFTDOWN);

        public static void LeftUp() =>
            SendMouseInput(0, 0, MOUSEEVENTF_LEFTUP);

        public static void RightDown() =>
            SendMouseInput(0, 0, MOUSEEVENTF_RIGHTDOWN);

        public static void RightUp() =>
            SendMouseInput(0, 0, MOUSEEVENTF_RIGHTUP);

        public static void LeftClick()
        {
            INPUT[] inputs =
            [
                new INPUT
                {
                    type = INPUT_MOUSE,
                    mi = new MOUSEINPUT
                    {
                        dwFlags = MOUSEEVENTF_LEFTDOWN
                    }
                },
                new INPUT
                {
                    type = INPUT_MOUSE,
                    mi = new MOUSEINPUT
                    {
                        dwFlags = MOUSEEVENTF_LEFTUP
                    }
                }
            ];

            uint sent = SendInput(
                (uint)inputs.Length,
                inputs,
                Marshal.SizeOf<INPUT>()
            );

            if (sent != inputs.Length)
                throw new InvalidOperationException(
                    "Не удалось отправить событие мыши."
                );
        }

        public static void RightClick()
        {
            RightDown();
            RightUp();
        }

        public static bool IsCursorAt(Point point)
        {
            if (!GetCursorPos(out POINT cursor))
                throw new InvalidOperationException(
                    "Не удалось получить положение курсора."
                );

            return cursor.X == point.X &&
                   cursor.Y == point.Y;
        }

        private static void SendMouseInput(int x, int y, uint flags)
        {
            INPUT[] inputs =
            [
                new INPUT
                {
                    type = INPUT_MOUSE,
                    mi = new MOUSEINPUT
                    {
                        dx = x,
                        dy = y,
                        dwFlags = flags
                    }
                }
            ];

            uint sent = SendInput(
                (uint)inputs.Length,
                inputs,
                Marshal.SizeOf<INPUT>()
            );

            if (sent != inputs.Length)
                throw new InvalidOperationException(
                    "Не удалось отправить событие мыши."
                );
        }

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);
    }
}
