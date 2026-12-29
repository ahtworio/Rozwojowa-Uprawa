using Rozwojowa_Uprawa.src.Panels.Gameplay;
using System.Drawing.Drawing2D;

namespace Rozwojowa_Uprawa.src.Panels
{
    // Draws the open book of the notepad. All sizes are those of the author's design (1920 x 1080), and Scale fits them to the window.
    public sealed class BookPainter : IDisposable
    {
        public static readonly Size DesignSize = new(1191, 833);
        public static readonly Color PageColor = Color.FromArgb(221, 221, 221);

        private static readonly Color CoverColor = Color.FromArgb(97, 66, 36);
        private static readonly Color BindingColor = Color.FromArgb(73, 37, 2);
        private static readonly Color PageEdgeColor = Color.FromArgb(201, 201, 201);
        private static readonly Color InkColor = Color.FromArgb(20, 20, 20);
        private const TextFormatFlags TextStyle = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

        // Only the parts with text. The right page is narrower, because the open bookmark lies on it.
        private const int LeftPage = 64, RightPage = 633, PageTop = 62;
        private const int LeftWidth = 500, RightWidth = 415;
        private const int PictureWidth = 119, PictureHeight = 100;
        private const int SampleSize = 34;

        private readonly double scale;
        private Point corner; // the book's top left one
        private int pageWidth; // of the page that is being drawn
        private readonly Font titleFont, subheadingFont, pictureTitleFont, textFont;

        public BookPainter(double scale)
        {
            this.scale = scale;
            titleFont = NewFont(48);
            subheadingFont = NewFont(34, FontStyle.Underline);
            pictureTitleFont = NewFont(29);
            textFont = NewFont(22);
        }

        public void Dispose()
        {
            titleFont.Dispose();
            subheadingFont.Dispose();
            pictureTitleFont.Dispose();
            textFont.Dispose();
        }

        private Font NewFont(int pixels, FontStyle style = FontStyle.Regular) => new("Segoe UI", (float)(pixels * scale), style, GraphicsUnit.Pixel);
        private int Px(double size) => (int)Math.Round(size * scale);

        public void Draw(Graphics g, Point corner, Spread spread)
        {
            this.corner = corner;
            Fill(g, CoverColor, 0, 0, DesignSize.Width, DesignSize.Height);
            Fill(g, BindingColor, 573, 0, 48, DesignSize.Height);
            Fill(g, PageEdgeColor, 19, 31, 1152, 776);
            Fill(g, PageColor, 33, 40, 1124, 757);
            Fill(g, Color.FromArgb(84, 0, 0, 0), 587, 31, 19, 776); // the shadow where the pages meet

            DrawPage(g, spread.Left, LeftPage, LeftWidth);
            DrawPage(g, spread.Right, RightPage, RightWidth);
        }

        private void Fill(Graphics g, Color color, int x, int y, int width, int height)
        {
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, corner.X + Px(x), corner.Y + Px(y), Px(width), Px(height));
        }

        private void DrawPage(Graphics g, BookPage page, int designLeft, int designWidth)
        {
            pageWidth = Px(designWidth);
            int left = corner.X + Px(designLeft);
            int y = corner.Y + Px(PageTop);
            y += DrawText(g, page.Title, titleFont, left, y, pageWidth) + Px(8);
            foreach (var block in page.Blocks) y += DrawBlock(g, block, left, y);
        }

        // Returns how much of the page is used up, with the gap below it
        private int DrawBlock(Graphics g, PageBlock block, int left, int y)
        {
            switch (block)
            {
                case Paragraph paragraph: return DrawText(g, paragraph.Text, textFont, left, y, pageWidth) + Px(26);
                case Subheading heading: return DrawText(g, heading.Text, subheadingFont, left, y, pageWidth) + Px(10);
                case ColorSample sample: return DrawSample(g, sample, left, y);
                case PictureText picture: return DrawPictureText(g, picture, left, y);
                default: throw new ArgumentOutOfRangeException(nameof(block), block, null);
            }
        }

        private int DrawText(Graphics g, string text, Font font, int x, int y, int width, TextFormatFlags side = TextFormatFlags.Left)
        {
            int height = TextRenderer.MeasureText(g, text, font, new Size(width, int.MaxValue), TextStyle).Height;
            TextRenderer.DrawText(g, text, font, new Rectangle(x, y, width, height), InkColor, TextStyle | side);
            return height;
        }

        private int DrawSample(Graphics g, ColorSample sample, int left, int y)
        {
            int size = Px(SampleSize);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(sample.Color)) g.FillEllipse(brush, left, y, size, size);
            using (var ring = sample.GoldRing ? new Pen(Color.Gold, 3) : new Pen(Color.FromArgb(120, 0, 0, 0))) g.DrawEllipse(ring, left, y, size, size);
            g.SmoothingMode = SmoothingMode.None;

            int textLeft = size + Px(16);
            int textHeight = DrawText(g, sample.Text, textFont, left + textLeft, y + Px(2), pageWidth - textLeft);
            return Math.Max(size, textHeight) + Px(14);
        }

        // A picture on one side, the words on the other
        private int DrawPictureText(Graphics g, PictureText block, int left, int y)
        {
            int pictureWidth = Px(PictureWidth);
            int textWidth = pageWidth - pictureWidth - Px(20);
            int textLeft = block.PictureOnRight ? left : left + pageWidth - textWidth;
            var side = block.PictureOnRight ? TextFormatFlags.Left : TextFormatFlags.Right;
            int textHeight = DrawText(g, block.Title, pictureTitleFont, textLeft, y, textWidth, side);
            textHeight += DrawText(g, block.Text, textFont, textLeft, y + textHeight, textWidth, side);

            int pictureLeft = block.PictureOnRight ? left + pageWidth - pictureWidth : left;
            var frame = new Rectangle(pictureLeft, y, pictureWidth, Px(PictureHeight));
            DrawPicture(g, block.Picture, frame);
            return Math.Max(frame.Height, textHeight) + Px(14);
        }

        // Placeholder until the pixel art exists
        private static void DrawPicture(Graphics g, SoilPicture picture, Rectangle frame)
        {
            using (var soil = new SolidBrush(PlotView.SoilColor(6))) g.FillRectangle(soil, frame);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var center = new PointF(frame.X + frame.Width / 2f, frame.Y + frame.Height / 2f);
            if (picture.Plant is { } color) PlotView.DrawPlant(g, color, picture.Growth, center, frame.Height);

            // Alone, a weed stands in the middle. Around a plant, there is one for each corner.
            float size = picture.Plant == null ? frame.Height : frame.Height / 2f;
            using var blade = PlotView.NewBladePen(size);
            for (int i = 0; i < picture.Weeds; i++)
            {
                float left = i % 2 == 0 ? frame.Left : frame.Right - 0.6f * size; // a weed stands in the left half of its tile
                float top = i < 2 ? frame.Bottom - size : frame.Top;
                if (picture.Plant == null) left = center.X - 0.28f * size;
                PlotView.DrawWeed(g, blade, left, top, size);
            }
            g.SmoothingMode = SmoothingMode.None;
        }
    }
}
