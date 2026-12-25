using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // The bed screen: tools on the left, the plot next to them.
    public class PlotPanel : GameplayPanel
    {
        private readonly PlotView view = new() { Name = "plotView" };
        private readonly InspectView inspectView = new() { Name = "inspectView", Visible = false };
        private readonly List<(PlantType Plant, Button Button)> seedButtons = new();
        private readonly Button button_Water, button_Harvest, button_Till, button_Fertilize, button_StrongFertilizer, button_Inspect;

        private PlotWork? work;
        private double temperature;

        // the tool in hand: water, harvest, or sowing one kind of plant
        private Job tool = Job.Water;
        private string seedInHand = "";
        private bool inspecting;

        public PlotPanel()
        {
            BackColor = Color.FromArgb(118, 150, 84);

            foreach (var plant in Plants.All.Values)
            {
                seedButtons.Add((plant, AddMenuButton($"button_Seed_{plant.Id}", () => TakeTool(Job.Sow, plant.Id))));
            }
            button_Water = AddMenuButton("button_Water", () => TakeTool(Job.Water));
            button_Harvest = AddMenuButton("button_Harvest", () => TakeTool(Job.Harvest));
            button_Till = AddMenuButton("button_Till", () => { if (work != null) Report(work.Till()); });
            button_Fertilize = AddMenuButton("button_Fertilize", () => { if (work != null) Report(work.Fertilize()); });

            button_StrongFertilizer = AddMenuButton("button_StrongFertilizer", () => { if (work != null) Report(work.Fertilize(PlotWork.StrongFertilizerKey)); });
            button_Inspect = AddMenuButton("button_Inspect", () => Inspect(!inspecting));

            view.TileWorked += View_TileWorked;
            view.CursorMoved += (s, e) => ShowInspected();
            Controls.Add(view);
            Controls.Add(inspectView);
            SetContent(view);
            ApplyLanguage();
        }

        // Shows a plot. Call it again whenever something outside this screen changed it.
        public void Bind(PlotWork work, int cycle, double temperature)
        {
            this.work = work;
            this.temperature = temperature;
            foreach (var (plant, button) in seedButtons)
            {
                // a special variety only takes up space once the player owns some
                bool owned = plant.VarietyOf == null || work.CountOf(PlotWork.SeedKey(plant.Id)) > 0;
                ShowMenuButton(button, plant.IsKnownIn(cycle) && owned);
            }
            ShowMenuButton(button_StrongFertilizer, work.CountOf(PlotWork.StrongFertilizerKey) > 0);
            SetStatus("");
            Inspect(false); // first the eye, then the hand
            RefreshAll();
        }

        protected override void PlaceContent(Rectangle area)
        {
            // this place is always kept free, so inspecting doesn't move the bed
            area.Height -= InspectView.NeededHeight;
            view.FitInto(area);
            inspectView.SetBounds(area.X, area.Bottom, area.Width, InspectView.NeededHeight);
        }

        // Costs no time: the player should look as often as they like. Stays open while working, so the marker moves with the water.
        private void Inspect(bool on)
        {
            inspecting = on;
            inspectView.Visible = on;
            Mark(button_Inspect, on);
        }

        // ---------- working ----------

        private void TakeTool(Job job, string plant = "")
        {
            tool = job;
            seedInHand = plant;
            SetStatus("");
            RefreshAll();
        }

        private void View_TileWorked(object? sender, TileEventArgs e)
        {
            if (work == null) return;

            switch (tool)
            {
                case Job.Sow:
                    // dragging keeps the plants apart by itself, only a click may crowd them
                    if (!e.IsClick && work.IsTooClose(seedInHand, e.Tile.X, e.Tile.Y)) break;
                    Report(work.Sow(seedInHand, e.Tile.X, e.Tile.Y));
                    break;
                case Job.Water:
                    if (!e.IsClick) Report(work.Water()); // the press already watered
                    break;
                case Job.Harvest:
                    bool ripe = work.CropAt(e.Tile.X, e.Tile.Y) is { Growth: >= 1 };
                    if (ripe || e.IsClick) Report(work.Harvest(e.Tile.X, e.Tile.Y)); // dragging never pulls out unripe plants
                    break;
            }
        }

        private void Report(WorkResult result)
        {
            if (result == WorkResult.Nothing) return;
            SetStatus(result == WorkResult.NoTime ? Loc.Get("plot.noTime") : "");
            if (result == WorkResult.Done) RaiseTimeSpent();
            RefreshAll();
        }

        // ---------- showing ----------

        private void RefreshAll()
        {
            if (work == null) return;

            foreach (var (plant, button) in seedButtons)
            {
                int seeds = work.CountOf(PlotWork.SeedKey(plant.Id));
                button.Enabled = seeds > 0;
                button.Text = Loc.Format("plot.sow", Loc.Get($"plant.{plant.Id}"), seeds);
                Mark(button, tool == Job.Sow && seedInHand == plant.Id);
            }
            int fertilizer = work.CountOf(PlotWork.FertilizerKey);
            button_Fertilize.Enabled = fertilizer > 0;
            button_Fertilize.Text = Loc.Format("plot.fertilize", PlotWork.WholePlotMinutes / 60, fertilizer);
            int strong = work.CountOf(PlotWork.StrongFertilizerKey);
            button_StrongFertilizer.Enabled = strong > 0;
            button_StrongFertilizer.Text = Loc.Format("plot.fertilizeStrong", PlotWork.WholePlotMinutes / 60, strong);
            Mark(button_Water, tool == Job.Water);
            Mark(button_Harvest, tool == Job.Harvest);

            view.ShowPlot(work.Plot, temperature);
            ShowInspected();
        }

        private void ShowInspected()
        {
            if (work != null) inspectView.ShowTile(work.Plot, work.CropAt(view.CursorTile.X, view.CursorTile.Y), temperature);
        }

        protected override void ApplyLanguage()
        {
            base.ApplyLanguage();
            button_Water.Text = Loc.Get("plot.water");
            button_Harvest.Text = Loc.Get("plot.harvest");
            button_Inspect.Text = Loc.Get("plot.inspect");
            button_Till.Text = Loc.Format("plot.till", PlotWork.WholePlotMinutes / 60);
            RefreshAll();
        }
    }
}
