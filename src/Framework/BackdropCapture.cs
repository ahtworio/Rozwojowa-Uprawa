using System.Drawing.Drawing2D;

namespace Rozwojowa_Uprawa.src.Framework
{
    // Builds the dimmed, half-size screenshot of a form that a popup panel draws as its backdrop.
    // Must be called while the popup is still hidden, or the popup ends up in its own screenshot.
    internal static class BackdropCapture
    {
        private const int ShadeAlpha = 160; // 0 = no dimming, 255 = black

        public static Bitmap Create(Form host)
        {
            // a minimized form has a 0x0 client area, and a 0x0 Bitmap throws
            int width = Math.Max(1, host.ClientSize.Width);
            int height = Math.Max(1, host.ClientSize.Height);

            // full-size capture is temporary, the scaled copy is what the caller keeps
            using var full = new Bitmap(width, height);
            host.Refresh(); // the screenshot copies real pixels, so everything that changed must be on the screen first
            using (var g = Graphics.FromImage(full))
                g.CopyFromScreen(host.PointToScreen(Point.Empty), Point.Empty, new Size(width, height));

            var small = new Bitmap(Math.Max(1, width / 2), Math.Max(1, height / 2));
            using (var g = Graphics.FromImage(small))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.DrawImage(full, 0, 0, small.Width, small.Height);

                using var shade = new SolidBrush(Color.FromArgb(ShadeAlpha, 0, 0, 0));
                g.FillRectangle(shade, 0, 0, small.Width, small.Height);
            }
            return small;
        }
    }
}
