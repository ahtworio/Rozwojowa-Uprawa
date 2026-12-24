namespace Rozwojowa_Uprawa.src.Framework
{
    internal static class ImageFit
    {
        public static RectangleF Cover(Size container, Size image)
        {
            float scale = Math.Max((float)container.Width / image.Width,
                                       (float)container.Height / image.Height);
            float w = image.Width * scale;
            float h = image.Height * scale;
            return new RectangleF((container.Width - w) / 2f, (container.Height - h) / 2f, w, h);
        }
    }
}
