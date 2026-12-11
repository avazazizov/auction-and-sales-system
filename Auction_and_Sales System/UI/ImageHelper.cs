using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Auction_and_Sales_System.UI;

public static class ImageHelper
{
    // Şəkli maksimum ölçüyə kiçildib JPEG baytlarına çevirir
    public static byte[] ToJpegBytes(Image img, int maxSize = 1000)
    {
        double scale = Math.Min(1.0, (double)maxSize / Math.Max(img.Width, img.Height));
        int w = Math.Max(1, (int)(img.Width * scale));
        int h = Math.Max(1, (int)(img.Height * scale));

        using var bmp = new Bitmap(w, h);
        using (var g = Graphics.FromImage(bmp))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Color.White);
            g.DrawImage(img, 0, 0, w, h);
        }
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Jpeg);
        return ms.ToArray();
    }

    // Bazadakı baytlardan şəkil yaradır
    public static Image FromBytes(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var temp = Image.FromStream(ms);
        return new Bitmap(temp);
    }

    // Şəkli çərçivəni tam dolduracaq şəkildə kəsir (CSS-dəki "cover" kimi)
    public static Image Cover(Image src, int width, int height)
    {
        var bmp = new Bitmap(width, height);
        using var g = Graphics.FromImage(bmp);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        float scale = Math.Max((float)width / src.Width, (float)height / src.Height);
        int w = (int)(src.Width * scale);
        int h = (int)(src.Height * scale);
        g.DrawImage(src, (width - w) / 2, (height - h) / 2, w, h);
        return bmp;
    }
}