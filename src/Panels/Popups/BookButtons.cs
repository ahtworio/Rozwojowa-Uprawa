using System.Drawing.Drawing2D;

namespace Rozwojowa_Uprawa.src.Panels
{
    // A bookmark: one letter that sticks out of the book, and the whole name when it is pulled out over the page
    public sealed class BookTag : Button
    {
        private readonly Color color;
        private readonly string? sign; // instead of the first letter
        private Font? letterFont, nameFont;
        private bool pulledOut;

        public BookTag(Color color, string? sign = null)
        {
            this.color = color;
            this.sign = sign;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                letterFont?.Dispose();
                nameFont?.Dispose();
            }
            base.Dispose(disposing);
        }

        // Its right edge stays where it is, so it is pulled out to the left
        public void Place(int right, int top, Size letterSize, bool pulledOut)
        {
            letterFont?.Dispose();
            nameFont?.Dispose();
            letterFont = new Font("Segoe UI", letterSize.Height * 0.56f, GraphicsUnit.Pixel);
            nameFont = new Font("Segoe Print", letterSize.Height * 0.38f, GraphicsUnit.Pixel);
            this.pulledOut = pulledOut;

            int width = letterSize.Width;
            if (pulledOut) width += TextRenderer.MeasureText(Text, nameFont).Width;
            SetBounds(right - width, top, width, letterSize.Height);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(color);
            if (Text == "" || letterFont == null || nameFont == null) return;

            const TextFormatFlags middle = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            int nameWidth = pulledOut ? TextRenderer.MeasureText(Text, nameFont).Width : 0;
            var letter = new Rectangle(nameWidth, 0, Width - nameWidth, Height);
            TextRenderer.DrawText(e.Graphics, sign ?? Text[..1], letterFont, letter, Color.White, middle);
            if (pulledOut) TextRenderer.DrawText(e.Graphics, Text, nameFont, new Rectangle(0, 0, nameWidth, Height), Color.White, middle);
        }
    }

    // The bent arrow in a lower corner of a page. Only for the mouse: it never takes the focus, the arrow keys turn the pages anyway.
    public sealed class BookArrow : Button
    {
        private readonly bool forward;

        public BookArrow(bool forward)
        {
            this.forward = forward;
            SetStyle(ControlStyles.Selectable, false);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.FromArgb(193, 193, 193));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (!forward) // the same arrow, seen in a mirror
            {
                g.TranslateTransform(Width, 0);
                g.ScaleTransform(-1, 1);
            }

            using var ink = new Pen(Color.FromArgb(70, 70, 70), Math.Max(1.5f, Height / 24f));
            PointF At(float x, float y) => new(x * Width, y * Height);
            g.DrawBezier(ink, At(0.24f, 0.88f), At(0.32f, 0.50f), At(0.52f, 0.36f), At(0.76f, 0.46f));
            g.DrawLines(ink, [At(0.60f, 0.12f), At(0.76f, 0.46f), At(0.57f, 0.72f)]);
        }
    }
}
