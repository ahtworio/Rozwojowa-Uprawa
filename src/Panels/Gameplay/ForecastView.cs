using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // Two weeks of weather, one card per day. The less certain a day is, the paler its card.
    public class ForecastView : Control
    {
        private const int Gap = 6;
        private const int MaxCardHeight = 190;

        private List<ForecastDay> days = new();

        public ForecastView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = new Font("Segoe UI", 10F);
        }

        public void ShowForecast(List<ForecastDay> days)
        {
            this.days = days;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int width = (Width - 6 * Gap) / 7;
            int height = Math.Min(MaxCardHeight, (Height - Gap) / 2);
            for (int i = 0; i < days.Count; i++)
            {
                DrawDay(e.Graphics, days[i], i, new Rectangle(i % 7 * (width + Gap), i / 7 * (height + Gap), width, height));
            }
        }

        private void DrawDay(Graphics g, ForecastDay day, int index, Rectangle card)
        {
            int alpha = (int)(255 * (0.25 + 0.75 * day.Certainty)); // even a pure guess stays readable
            using var paper = new SolidBrush(Color.FromArgb(alpha, 250, 246, 232));
            using var ink = new SolidBrush(Color.FromArgb(alpha, 40, 40, 40));
            using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.FillRectangle(paper, card);

            var culture = CultureInfo.GetCultureInfo(Loc.Code);
            string name = index == 0 ? Loc.Get("home.today") : culture.DateTimeFormat.GetAbbreviatedDayName((DayOfWeek)((index + 1) % 7)); // a week starts on Monday
            int line = card.Height / 5;
            g.DrawString(name, Font, ink, new RectangleF(card.X, card.Y, card.Width, line), centered);
            g.DrawString($"{day.Temperature:F0} °C", Font, ink, new RectangleF(card.X, card.Bottom - 2 * line, card.Width, line), centered);
            g.DrawString(Loc.Get($"rain.{day.Rain}"), Font, ink, new RectangleF(card.X, card.Bottom - line, card.Width, line), centered);

            DrawSky(g, day.Rain, alpha, new Rectangle(card.X, card.Y + line, card.Width, 2 * line));
        }

        // a sun, or one to three drops
        private static void DrawSky(Graphics g, RainIntensity rain, int alpha, Rectangle area)
        {
            float size = Math.Min(area.Width, area.Height) * 0.6f;
            float middleX = area.X + area.Width / 2f;
            float middleY = area.Y + area.Height / 2f;

            if (rain == RainIntensity.None)
            {
                using var sun = new SolidBrush(Color.FromArgb(alpha, 245, 180, 40));
                g.FillEllipse(sun, middleX - size / 2, middleY - size / 2, size, size);
                return;
            }

            int drops = (int)rain; // drizzle 1, rain 2, storm 3
            float width = size * 0.32f;
            using var water = new SolidBrush(Color.FromArgb(alpha, 60, 120, 210));
            for (int i = 0; i < drops; i++)
            {
                float x = middleX + (i - (drops - 1) / 2f) * width * 1.3f;
                g.FillEllipse(water, x - width / 2, middleY - size / 4, width, size * 0.6f);
            }
        }
    }
}
