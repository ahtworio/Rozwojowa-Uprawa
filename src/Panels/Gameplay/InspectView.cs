using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // What the player learns by looking closely: how the plant under the cursor is doing (or how bare soil feels),
    // and the state of the soil: in words at first, as bars once the player studied the soil a little, in the end with exact numbers.
    // The water bar is painted in the colors of the bed itself, so the eye learns which color means how much water.
    public class InspectView : Control
    {
        private const double ComfortableWater = 5.6; // most plants are happy from here up to FieldCapacity
        private const double FirmSoil = 60;    // packed harder than this is hard
        private const double PoorFertility = 30;
        private const double RichFertility = 60; // enough for the hungriest plant
        private const int LineHeight = 22;
        private const int NameWidth = 90;
        private const int NumberWidth = 84;
        public const int NeededHeight = 4 * LineHeight;

        private static readonly Color LooseSoil = Color.FromArgb(200, 170, 130);
        private static readonly Color PackedSoil = Color.FromArgb(105, 100, 98);
        private static readonly Color PoorSoil = Color.FromArgb(225, 215, 185);
        private static readonly Color RichSoil = Color.FromArgb(70, 125, 50);

        private Plot plot = new();
        private PlantedCrop? crop; // null = bare soil or a weed
        private bool weed;
        private double temperature;
        private int weeksStudied;

        public InspectView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(250, 246, 232);
            Font = new Font("Segoe UI", 10F);
        }

        public void ShowTile(Plot plot, PlantedCrop? crop, bool weed, double temperature, int weeksStudied)
        {
            this.plot = plot;
            this.crop = crop;
            this.weed = weed;
            this.temperature = temperature;
            this.weeksStudied = weeksStudied;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;

            DrawText(g, CloseUp(), new Rectangle(0, 0, Width, LineHeight), TextFormatFlags.HorizontalCenter);

            if (weeksStudied < GameState.TipsAfter)
            {
                DrawWord(g, 1, "moisture", Feel(plot.Water));
                DrawWord(g, 2, "density", Hardness(plot.Compactness));
                DrawWord(g, 3, "nitrogen", Richness(plot.Fertility));
                return;
            }
            DrawBar(g, 1, "moisture", plot.Water, PlotSimulation.MaxWater, SoilUnits.Moisture, PlotView.SoilColor);
            DrawBar(g, 2, "density", plot.Compactness, 100, SoilUnits.Density, value => PlotView.Mix(LooseSoil, PackedSoil, value / 100));
            DrawBar(g, 3, "nitrogen", plot.Fertility, 100, SoilUnits.Nitrogen, value => PlotView.Mix(PoorSoil, RichSoil, value / 100));
        }

        private string CloseUp()
        {
            if (crop != null) return Describe(crop);
            if (weed) return Loc.Get("inspect.weed");
            return Loc.Get($"soil.feel.{Feel(plot.Water)}");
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

        private static string Hardness(double compactness)
        {
            if (compactness <= PlotSimulation.LooseEnough) return "loose";
            if (compactness <= FirmSoil) return "firm";
            return "hard";
        }

        private static string Richness(double fertility)
        {
            if (fertility < PoorFertility) return "poor";
            if (fertility < RichFertility) return "fair";
            return "rich";
        }

        private void DrawWord(Graphics g, int line, string key, string word)
        {
            DrawName(g, line, key);
            DrawText(g, Loc.Get($"soil.words.{word}"), new Rectangle(NameWidth, line * LineHeight, Width - NameWidth, LineHeight), TextFormatFlags.Left);
        }

        private void DrawName(Graphics g, int line, string key)
        {
            DrawText(g, Loc.Get($"soil.{key}.name"), new Rectangle(6, line * LineHeight, NameWidth, LineHeight), TextFormatFlags.Left);
        }

        private void DrawBar(Graphics g, int line, string key, double value, double max, Func<double, double> toRealUnit, Func<double, Color> colorOf)
        {
            int y = line * LineHeight;
            var bar = new Rectangle(NameWidth, y + 3, Width - NameWidth - NumberWidth, LineHeight - 6);
            DrawName(g, line, key);
            if (weeksStudied >= GameState.NumbersAfter)
            {
                DrawText(g, Loc.Format($"soil.{key}.value", toRealUnit(value)), new Rectangle(bar.Right, y, NumberWidth, LineHeight), TextFormatFlags.HorizontalCenter);
            }
            using var pen = new Pen(Color.Black);
            for (int x = 0; x < bar.Width; x++)
            {
                pen.Color = (colorOf(max * x / bar.Width));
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
