using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace GUiWinevdm.Services;

public class IconExtractorService
{
    public string? Extract(string exePath, string appId)
    {
        try
        {
            var iconPath = Path.Combine(AppDataService.IconsDir, $"{appId}.png");
            Icon? icon = null;

            try
            {
                icon = Icon.ExtractAssociatedIcon(exePath);
            }
            catch
            {
                // Fallback: try extracting first icon from file directly
            }

            if (icon is null) return null;

            using var bitmap = icon.ToBitmap();
            var resized = new Bitmap(64, 64);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(bitmap, 0, 0, 64, 64);
            }
            resized.Save(iconPath, ImageFormat.Png);
            icon.Dispose();
            resized.Dispose();
            return iconPath;
        }
        catch
        {
            return null;
        }
    }
}
