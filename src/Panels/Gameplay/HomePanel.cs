using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // Home: the calendar picks what happens on the six automatic days, the radio tells the weather, and sleeping ends the day.
    public class HomePanel : GameplayPanel
    {
        private const int ChoiceWidth = 320;
        private const int ChoiceHeight = 44;
        private static readonly TimeSpan RadioTime = TimeSpan.Zero; // listening is free for now

        public event EventHandler? SleepRequested;

        private readonly Button button_Calendar, button_Radio, button_Sleep;
        private readonly Button button_Tend = new() { Name = "button_Tend" };
        private readonly List<(PlantType Plant, Button Button)> studyButtons = new();
        private readonly ForecastView forecastView = new();

        private GameState? state;
        private bool radioOn;

        public HomePanel()
        {
            BackColor = Color.FromArgb(176, 140, 104);

            button_Calendar = AddMenuButton("button_Calendar", ShowCalendar);
            button_Radio = AddMenuButton("button_Radio", TurnOnRadio);
            button_Sleep = AddMenuButton("button_Sleep", GoToBed);

            button_Tend.Click += (s, e) => Choose(RoutineKind.Tend);
            foreach (var plant in Plants.All.Values)
            {
                if (plant.FirstCycle == 0) continue; // the tutorial's plant isn't worth studying, it never comes back
                var button = new Button { Name = $"button_Study_{plant.Id}" };
                button.Click += (s, e) => Choose(RoutineKind.Study, plant.Id);
                studyButtons.Add((plant, button));
            }

            Control[] choices = [button_Tend, .. studyButtons.Select(study => study.Button)];
            Controls.AddRange(choices);
            Controls.Add(forecastView);
            SetContent(choices);
            ApplyLanguage();
        }

        // Call it whenever the player comes home, or when a new day starts here.
        public void Bind(GameState state)
        {
            this.state = state;
            ShowCalendar();
        }

        protected override void PlaceContent(Rectangle area)
        {
            forecastView.Bounds = area;

            int x = area.X + (area.Width - ChoiceWidth) / 2;
            int y = area.Y + 24;
            button_Tend.SetBounds(x, y, ChoiceWidth, ChoiceHeight);
            foreach (var (_, button) in studyButtons)
            {
                y += ChoiceHeight + 8;
                button.SetBounds(x, y, ChoiceWidth, ChoiceHeight);
            }
        }

        // ---------- calendar ----------

        private void ShowCalendar()
        {
            radioOn = false;
            RefreshAll();
        }

        private void Choose(RoutineKind routine, string? plant = null)
        {
            if (state == null) return;
            state.ChooseRoutine(routine, plant);
            RefreshAll();
        }

        // ---------- radio ----------

        private void TurnOnRadio()
        {
            if (state == null || !state.Clock.TrySpend(RadioTime)) return;
            forecastView.ShowForecast(state.ListenToRadio());
            radioOn = true;
            RaiseTimeSpent();
            RefreshAll();
        }

        // ---------- sleeping ----------

        private void GoToBed()
        {
            if (state == null) return;
            if (state.RoutineConfirmed || state.IsLastDay) // no week follows the last day, so there is nothing to plan
            {
                SleepRequested?.Invoke(this, EventArgs.Empty);
                return;
            }
            ShowCalendar();
            SetStatus(Loc.Get("home.decideFirst"));
        }

        // ---------- showing ----------

        private void RefreshAll()
        {
            if (state == null) return;

            bool planning = !radioOn && !state.IsLastDay;
            forecastView.Visible = radioOn;
            button_Tend.Visible = planning;
            foreach (var (plant, button) in studyButtons)
            {
                button.Visible = planning && plant.IsKnownIn(state.Cycle);
                button.BackColor = ChoiceColor(state.Routine == RoutineKind.Study && state.StudyPlant == plant.Id);
            }
            button_Tend.BackColor = ChoiceColor(state.Routine == RoutineKind.Tend);

            Mark(button_Calendar, !radioOn);
            Mark(button_Radio, radioOn);

            if (radioOn) SetStatus(Loc.Get("home.forecast"));
            else if (state.IsLastDay) SetStatus(Loc.Get("home.lastDay"));
            else if (state.RoutineConfirmed) SetStatus(Loc.Get("home.decided"));
            else SetStatus(Loc.Get("home.question"));
        }

        // Last week's choice stays visible, but pale until it's confirmed
        private Color ChoiceColor(bool chosen)
        {
            if (!chosen || state == null) return SystemColors.Control;
            return state.RoutineConfirmed ? Color.Khaki : Color.LemonChiffon;
        }

        protected override void ApplyLanguage()
        {
            base.ApplyLanguage();
            button_Calendar.Text = Loc.Get("home.calendar");
            button_Radio.Text = Loc.Get("home.radio");
            button_Sleep.Text = Loc.Get("home.sleep");
            button_Tend.Text = Loc.Get("home.tend");
            foreach (var (plant, button) in studyButtons) button.Text = Loc.Format("home.study", Loc.Get($"plant.{plant.Id}"));
            RefreshAll();
        }
    }
}
