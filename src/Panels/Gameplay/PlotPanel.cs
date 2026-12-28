using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // The bed and the field: tools on the left, the plot next to them.
    public class PlotPanel : GameplayPanel
    {
        private readonly PlotView view = new() { Name = "plotView" };
        private readonly InspectView inspectView = new() { Name = "inspectView", Visible = false };
        private readonly List<(PlantType Plant, Button Button)> seedButtons = new();
        private readonly Button button_Water, button_Harvest, button_Weed, button_Till, button_Loosen, button_Fertilize, button_StrongFertilizer, button_Inspect;

        private GameState? state;
        private PlotWork? work;

        // the tool in hand: water, harvest, the weeding fork, or sowing one kind of plant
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
            button_Weed = AddMenuButton("button_Weed", () => TakeTool(Job.Weed));
            button_Till = AddMenuButton("button_Till", () => { if (work != null) Report(work.Till()); });
            button_Loosen = AddMenuButton("button_Loosen", () => { if (work != null) Report(work.Loosen()); });
            button_Fertilize = AddMenuButton("button_Fertilize", () => { if (work != null) Report(work.Fertilize()); });

            button_StrongFertilizer = AddMenuButton("button_StrongFertilizer", () => { if (work != null) Report(work.Fertilize(PlotWork.StrongFertilizerKey)); });
            button_Inspect = AddMenuButton("button_Inspect", LookCloser);

            view.TileWorked += View_TileWorked;
            view.CursorMoved += (s, e) => ShowInspected();
            Controls.Add(view);
            Controls.Add(inspectView);
            SetContent(view);
            ApplyLanguage();
        }

        // Shows a plot. Call it again whenever something outside this screen changed it.
        public void Bind(GameState state, PlotWork work)
        {
            if (this.work != work) tool = Job.Water; // another save was loaded, so somebody else's tool goes back to the shed
            this.work = work;
            this.state = state;
            foreach (var (plant, button) in seedButtons)
            {
                // a special variety only takes up space once the player owns some
                bool owned = plant.VarietyOf == null || work.CountOf(PlotWork.SeedKey(plant.Id)) > 0;
                bool shown = plant.IsKnownIn(state.Cycle) && owned;
                ShowMenuButton(button, shown);
                if (!shown && seedInHand == plant.Id) tool = Job.Water; // no button, so no seeds in hand either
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

        private void LookCloser()
        {
            Inspect(!inspecting);
            state?.Tutorial.Saw(TutorialStep.Inspect);
            RaisePlayerActed();
        }

        // ---------- working ----------

        private static TutorialStep StepOf(Job job)
        {
            switch (job)
            {
                case Job.Sow: return TutorialStep.Sow;
                case Job.Water: return TutorialStep.Water;
                case Job.Weed: return TutorialStep.Weed;
                default: return TutorialStep.Harvest;
            }
        }

        private void TakeTool(Job job, string plant = "")
        {
            tool = job;
            seedInHand = plant;
            SetStatus("");
            RefreshAll();
        }

        private void View_TileWorked(object? sender, TileEventArgs e)
        {
            if (state == null || work == null) return;
            if (state.Tutorial.LockOf(StepOf(tool)) != ButtonLock.Open) return;

            switch (tool)
            {
                case Job.Sow:
                    // dragging keeps the plants apart by itself, only a click may crowd them
                    if (!e.IsClick && work.IsTooClose(seedInHand, e.Tile.X, e.Tile.Y)) break;
                    Report(work.Sow(seedInHand, e.Tile.X, e.Tile.Y));
                    break;
                case Job.Water:
                    // only holding pours: the press already watered, and a quick swipe must not cost hours
                    if (!e.IsClick && !e.IsDrag) Report(work.Water());
                    break;
                case Job.Weed:
                    Report(work.Weed(e.Tile.X, e.Tile.Y));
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
            SetStatus(result == WorkResult.Done ? "" : Loc.Get($"plot.problem.{result}"));
            if (result == WorkResult.Done) RaisePlayerActed();
            RefreshAll();
        }

        // ---------- showing ----------

        public override void RefreshAll()
        {
            if (state == null || work == null) return;

            var tutorial = state.Tutorial;
            bool inHand = tutorial.LockOf(StepOf(tool)) == ButtonLock.Open; // a tool from an earlier step is put away
            LockBack(tutorial.LockOfBack(GameLocation.Bed));
            LockMenuButton(button_Water, tutorial.LockOf(TutorialStep.Water));
            LockMenuButton(button_Harvest, tutorial.LockOf(TutorialStep.Harvest));
            LockMenuButton(button_Weed, tutorial.LockOf(TutorialStep.Weed));
            LockMenuButton(button_Till, tutorial.LockOf(TutorialStep.Till));
            LockMenuButton(button_Loosen, state.IsTutorial ? ButtonLock.Hidden : ButtonLock.Open); // the first season is too short to need it
            LockMenuButton(button_Fertilize, tutorial.LockOf(TutorialStep.Fertilize));
            LockMenuButton(button_Inspect, tutorial.LockOf(TutorialStep.Inspect));

            foreach (var (plant, button) in seedButtons)
            {
                int seeds = work.CountOf(PlotWork.SeedKey(plant.Id));
                LockMenuButton(button, tutorial.LockOf(TutorialStep.Sow));
                if (seeds == 0) button.Enabled = false;
                button.Text = Loc.Format("plot.sow", Loc.Get($"plant.{plant.Id}"), seeds);
                Mark(button, inHand && tool == Job.Sow && seedInHand == plant.Id);
            }
            button_Weed.Text = Loc.Format("plot.weed", work.Plot.Weeds.Count);
            button_Till.Text = Loc.Format("plot.till", work.TimeToTill / 60);
            button_Loosen.Text = Loc.Format("plot.loosen", work.TimeToLoosen / 60);
            int fertilizer = work.CountOf(PlotWork.FertilizerKey);
            if (fertilizer == 0) button_Fertilize.Enabled = false;
            button_Fertilize.Text = Loc.Format("plot.fertilize", PlotWork.FertilizeMinutes / 60, fertilizer);
            int strong = work.CountOf(PlotWork.StrongFertilizerKey);
            button_StrongFertilizer.Enabled = strong > 0;
            button_StrongFertilizer.Text = Loc.Format("plot.fertilizeStrong", PlotWork.FertilizeMinutes / 60, strong);
            Mark(button_Water, inHand && tool == Job.Water);
            Mark(button_Harvest, inHand && tool == Job.Harvest);
            Mark(button_Weed, inHand && tool == Job.Weed);

            view.ShowPlot(work.Plot, state.CurrentWeather.Temperature);
            ShowInspected();
        }

        private void ShowInspected()
        {
            if (state == null || work == null) return;
            var tile = view.CursorTile;
            inspectView.ShowTile(work.Plot, work.CropAt(tile.X, tile.Y), work.HasWeed(tile.X, tile.Y), state.CurrentWeather.Temperature, state.WeeksStudied(GameState.SoilTopic));
        }

        protected override void ApplyLanguage()
        {
            base.ApplyLanguage();
            button_Water.Text = Loc.Get("plot.water");
            button_Harvest.Text = Loc.Get("plot.harvest");
            button_Inspect.Text = Loc.Get("plot.inspect");
            RefreshAll();
        }
    }
}
