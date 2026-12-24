using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // The bed screen: tools on the left, the plot next to them. Built in code, there is no designer file.
    public class PlotPanel : NavigablePanel
    {
        private const int Edge = 16;
        private const int ToolWidth = 190;
        private const int ToolHeight = 34;
        private const int StatusHeight = 40;

        public event EventHandler? YardRequested;
        public event EventHandler? TimeSpent; // the clock moved, so the HUD has to be updated

        private readonly PlotView view = new() { Name = "plotView" };
        private readonly Label label_Status = new() { AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12F) };
        private readonly List<(string Plant, Button Button)> seedButtons = new();
        private readonly Button button_Water = new() { Name = "button_Water" };
        private readonly Button button_Harvest = new() { Name = "button_Harvest" };
        private readonly Button button_Till = new() { Name = "button_Till" };
        private readonly Button button_Fertilize = new() { Name = "button_Fertilize" };
        private readonly Button button_Back = new() { Name = "button_Back" };

        private PlotWork? work;
        private double temperature;

        // the tool in hand: water, harvest, or sowing one kind of plant
        private Job tool = Job.Water;
        private string seedInHand = "";

        public PlotPanel()
        {
            BackColor = Color.FromArgb(118, 150, 84);

            foreach (string plant in Plants.All.Keys)
            {
                var button = new Button { Name = $"button_Seed_{plant}" };
                button.Click += (s, e) => TakeTool(Job.Sow, plant);
                seedButtons.Add((plant, button));
            }
            button_Water.Click += (s, e) => TakeTool(Job.Water);
            button_Harvest.Click += (s, e) => TakeTool(Job.Harvest);
            button_Till.Click += (s, e) => { if (work != null) Report(Job.Till, work.Till()); };
            button_Fertilize.Click += (s, e) => { if (work != null) Report(Job.Fertilize, work.Fertilize()); };
            button_Back.Click += (s, e) => YardRequested?.Invoke(this, EventArgs.Empty);
            view.TileWorked += View_TileWorked;

            Controls.Add(view);
            Controls.Add(label_Status);
            Controls.AddRange(Tools());
            foreach (var button in Tools()) button.BackColor = SystemColors.Control; // or they turn green like the panel

            SetGroups(Tools().Where(button => button != button_Back).ToArray(), [view], [button_Back]);
            ApplyLanguage();
        }

        // every button in the left column, from top to bottom
        private Button[] Tools() => [.. seedButtons.Select(seed => seed.Button), button_Water, button_Harvest, button_Till, button_Fertilize, button_Back];

        // Shows a plot. Call it again whenever something outside this screen changed it.
        public void Bind(PlotWork work, double temperature)
        {
            this.work = work;
            this.temperature = temperature;
            label_Status.Text = "";
            RefreshAll();
        }

        // hudWidth: the strip on the right that the HUD covers
        public void PlaceContents(int hudWidth)
        {
            int y = Edge;
            foreach (var button in Tools())
            {
                if (button == button_Back) y = Height - Edge - ToolHeight;
                button.SetBounds(Edge, y, ToolWidth, ToolHeight);
                y += ToolHeight + 6;
            }

            int left = Edge + ToolWidth + Edge;
            int width = Width - left - hudWidth - Edge;
            label_Status.SetBounds(left, Edge / 2, width, StatusHeight);
            view.FitInto(new Rectangle(left, StatusHeight + Edge, width, Height - StatusHeight - 2 * Edge));
        }

        // ---------- working ----------

        private void TakeTool(Job job, string plant = "")
        {
            tool = job;
            seedInHand = plant;
            label_Status.Text = "";
            RefreshAll();
        }

        private void View_TileWorked(object? sender, TileEventArgs e)
        {
            if (work == null) return;

            switch (tool)
            {
                case Job.Sow:
                    // dragging keeps the plants apart by itself, only a click may crowd them
                    if (!e.FirstPress && work.IsTooClose(seedInHand, e.Tile.X, e.Tile.Y)) break;
                    Report(tool, work.Sow(seedInHand, e.Tile.X, e.Tile.Y));
                    break;
                case Job.Water:
                    Report(tool, work.Water());
                    break;
                case Job.Harvest:
                    bool ripe = work.CropAt(e.Tile.X, e.Tile.Y) is { Growth: >= 1 };
                    if (ripe || e.FirstPress) Report(tool, work.Harvest(e.Tile.X, e.Tile.Y)); // dragging never pulls out unripe plants
                    break;
            }
        }

        private void Report(Job job, WorkResult result)
        {
            if (result == WorkResult.Nothing) return;
            label_Status.Text = result == WorkResult.NoTime ? Loc.Get("plot.noTime") : "";
            if (result == WorkResult.Done) TimeSpent?.Invoke(this, EventArgs.Empty);
            RefreshAll();
        }

        // ---------- showing ----------

        private void RefreshAll()
        {
            if (work == null) return;

            foreach (var (plant, button) in seedButtons)
            {
                int seeds = work.CountOf(PlotWork.SeedKey(plant));
                button.Enabled = seeds > 0;
                button.Text = Loc.Format("plot.sow", Loc.Get($"plant.{plant}"), seeds);
                MarkTool(button, tool == Job.Sow && seedInHand == plant);
            }
            int fertilizer = work.CountOf(PlotWork.FertilizerKey);
            button_Fertilize.Enabled = fertilizer > 0;
            button_Fertilize.Text = Loc.Format("plot.fertilize", PlotWork.WholePlotMinutes / 60, fertilizer);
            MarkTool(button_Water, tool == Job.Water);
            MarkTool(button_Harvest, tool == Job.Harvest);

            view.ShowPlot(work.Plot, temperature);
        }

        private static void MarkTool(Button button, bool inHand)
        {
            button.BackColor = inHand ? Color.Khaki : SystemColors.Control;
        }

        protected override void ApplyLanguage()
        {
            button_Water.Text = Loc.Get("plot.water");
            button_Harvest.Text = Loc.Get("plot.harvest");
            button_Till.Text = Loc.Format("plot.till", PlotWork.WholePlotMinutes / 60);
            button_Back.Text = Loc.Get("location.back");
            RefreshAll();
        }
    }
}
