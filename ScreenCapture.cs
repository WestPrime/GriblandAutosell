using System.Drawing;
using Gribland.Models;
using System.Drawing.Imaging;
using Point = Gribland.Models.Point;

namespace Gribland
{
    public class ScreenCapture : IDisposable
    {
        private readonly Bitmap _bitmap;
        private BitmapData? _bitmapData;
        private bool _disposed;

        public ScreenCapture()
        {
            _bitmap = new Bitmap(
                Settings.CaptureWidth,
                Settings.CaptureHeight,
                PixelFormat.Format32bppArgb
            );
        }

        /// <summary>
        /// Захватить область экрана
        /// </summary>
        public void Update()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            // Освобождаем предыдущую блокировку
            if (_bitmapData != null)
            {
                _bitmap.UnlockBits(_bitmapData);
                _bitmapData = null;
            }

            // Делаем новый снимок
            using (Graphics graphics = Graphics.FromImage(_bitmap))
            {
                graphics.CopyFromScreen(
                    Settings.CaptureAnchor.X,
                    Settings.CaptureAnchor.Y,
                    0,
                    0,
                    _bitmap.Size,
                    CopyPixelOperation.SourceCopy
                );
            }

            // Блокируем память изображения для быстрого чтения
            _bitmapData = _bitmap.LockBits(
                new Rectangle(0, 0, _bitmap.Width, _bitmap.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppArgb
            );
        }

        /// <summary>
        /// Получить цвет пикселя по глобальным координатам
        /// </summary>
        /// <param name="globalPoint"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public unsafe RgbColor GetPixel(Point globalPoint)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_bitmapData == null)
                throw new InvalidOperationException(
                    "Сначала необходимо вызвать Update()."
                );

            // Переводим глобальные координаты в координаты снимка
            int x = globalPoint.X - Settings.CaptureAnchor.X;
            int y = globalPoint.Y - Settings.CaptureAnchor.Y;

            // Проверяем, находится ли точка в области захвата
            if (x < 0 || x >= _bitmap.Width ||
                y < 0 || y >= _bitmap.Height)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(globalPoint),
                    "Точка находится за пределами области захвата."
                );
            }

            // Получаем адрес пикселя
            byte* pixel = (byte*)_bitmapData.Scan0
                + y * _bitmapData.Stride
                + x * 4;

            // Формат памяти: BGRA
            return new RgbColor(
                pixel[2], // R
                pixel[1], // G
                pixel[0]  // B
            );
        }

        /// <summary>
        /// Избавиться от скриншота
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            if (_bitmapData != null)
            {
                _bitmap.UnlockBits(_bitmapData);
                _bitmapData = null;
            }

            _bitmap.Dispose();
            _disposed = true;
        }
    }
}
