using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;
using System.Globalization;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // What the player learns by looking closely: how the plant under the cursor is doing (or how bare soil feels),
    // and three bars with exact numbers for the soil.
    // The water bar is painted in the colors of the bed itself, so the eye learns which color means how much water.
    public class InspectView : Control
    {
        private const double ComfortableWater = 5.6; // most plants are happy from here up to FieldCapacity
        private const int LineHeight = 22;
        private const int NameWidth = 84;
        private const int NumberWidth = 40;
        public const int NeededHeight = 4 * LineHeight;

        private static readonly Color LooseSoil = Color.FromArgb(200, 170, 130);
        private static readonly Color PackedSoil = Color.FromArgb(105, 100, 98);
        private static readonly Color PoorSoil = Color.FromArgb(225, 215, 185);
        private static readonly Color RichSoil = Color.FromArgb(70, 125, 50);

        private Plot plot = new();
        private PlantedCrop? crop; // null = bare soil
        private double temperature;

        public InspectView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(250, 246, 232);
            Font = new Font("Segoe UI", 10F);
        }

        public void ShowTile(Plot plot, PlantedCrop? crop, double temperature)
        {
            this.plot = plot;
            this.crop = crop;
            this.temperature = temperature;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;

            string closeUp = crop == null ? Loc.Get($"soil.feel.{Feel(plot.Water)}") : Describe(crop);
            DrawText(g, closeUp, new Rectangle(0, 0, Width, LineHeight), TextFormatFlags.HorizontalCenter);
            DrawBar(g, 1, "water", plot.Water, "F1", PlotSimulation.MaxWater, PlotView.SoilColor);
            DrawBar(g, 2, "compactness", plot.Compactness, "F0", 100, value => PlotView.Mix(LooseSoil, PackedSoil, value / 100));
            DrawBar(g, 3, "fertility", plot.Fertility, "F0", 100, value => PlotView.Mix(PoorSoil, RichSoil, value / 100));
        }

        private string Describe(PlantedCrop crop)
        {
            string state = "Ripe";
            if (crop.Growth < 1) state = PlotSimulation.FindProblem(plot, crop, temperature).Problem.ToString();
            return Loc.Format("inspect.plant", Loc.Get($"plant.{crop.Plant}"), (int)(crop.Growth * 100), crop.Quality, Loc.Get($"inspect.state.{state}"));
        }

        private static string Feel(double water)
        {
            if (water < PlotSimulation.DroughtLevel) return "dry";
            if (water < ComfortableWater) return "crumbly";
            if (water <= PlotSimulation.FieldCapacity) return "moist";
            return "soaked";
        }

        private void DrawBar(Graphics g, int line, string key, double value, string format, double max, Func<double, Color> colorOf)
        {
            int y = line * LineHeight;
            var bar = new Rectangle(NameWidth, y + 3, Width - NameWidth - NumberWidth, LineHeight - 6);
            DrawText(g, Loc.Get($"soil.{key}"), new Rectangle(6, y, NameWidth, LineHeight), TextFormatFlags.Left);
            DrawText(g, value.ToString(format, CultureInfo.GetCultureInfo(Loc.Code)), new Rectangle(bar.Right, y, NumberWidth, LineHeight), TextFormatFlags.HorizontalCenter);

            for (int x = 0; x < bar.Width; x++)
            {
                using var pen = new Pen(colorOf(max * x / bar.Width));
                g.DrawLine(pen, bar.X + x, bar.Y, bar.X + x, bar.Bottom);
            }

            int marker = bar.X + (int)((bar.Width - 1) * Math.Clamp(value / max, 0, 1));
            g.FillRectangle(Brushes.Black, marker - 3, y + 1, 7, LineHeight - 2);
            g.FillRectangle(Brushes.White, marker - 1, y + 3, 3, LineHeight - 6);
        }

        private void DrawText(Graphics g, string text, Rectangle area, TextFormatFlags align)
        {
            TextRenderer.DrawText(g, text, Font, area, Color.FromArgb(40, 40, 40), align | TextFormatFlags.VerticalCenter);
        }
    }
}
