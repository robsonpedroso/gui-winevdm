using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GUiWinevdm.Converters;

public class IconSourceConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var path = value as string;
        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
        {
            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(path, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch { }
        }
        return CreateDefaultIcon();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();

    private static BitmapSource CreateDefaultIcon()
    {
        // Draw a simple pixel art monitor icon as fallback
        const int size = 64;
        var wb = new WriteableBitmap(size, size, 96, 96, PixelFormats.Bgra32, null);
        var pixels = new byte[size * size * 4];

        var bg = (R: 0x45, G: 0x47, B: 0x5A, A: 255);
        var fg = (R: 0x89, G: 0xB4, B: 0xFA, A: 255);

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            int i = (y * size + x) * 4;
            bool isMonitor =
                (x >= 12 && x <= 52 && y >= 14 && y <= 40) ||
                (x >= 27 && x <= 37 && y >= 40 && y <= 46) ||
                (x >= 20 && x <= 44 && y >= 46 && y <= 50);

            bool isBorder =
                (x == 12 || x == 52 || y == 14 || y == 40) &&
                (x >= 12 && x <= 52 && y >= 14 && y <= 40);

            var color = isMonitor ? (isBorder ? fg : bg) : (R: 0x1E, G: 0x1E, B: 0x2E, A: 0);
            if (!isMonitor) color.A = 0;

            pixels[i + 0] = (byte)color.B;
            pixels[i + 1] = (byte)color.G;
            pixels[i + 2] = (byte)color.R;
            pixels[i + 3] = (byte)color.A;
        }

        wb.WritePixels(new System.Windows.Int32Rect(0, 0, size, size), pixels, size * 4, 0);
        wb.Freeze();
        return wb;
    }
}
