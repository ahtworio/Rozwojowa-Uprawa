using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // Home: the radio tells the weather, and going to sleep shows the plan for the six automatic days, then ends the day.
    public class HomePanel : GameplayPanel
    {
        private const int ChoiceWidth = 320;
        private const int ChoiceHeight = 44;
        private const int ChoiceGap = 8;
        private static readonly TimeSpan RadioTime = TimeSpan.Zero; // listening is free for now

        public event EventHandler? SleepRequested;

        private readonly Button button_Radio, button_Sleep;
        private readonly Button button_Tend = new() { Name = "button_Tend" };
        private readonly Button button_GoodNight = new() { Name = "button_GoodNight", BackColor = SystemColors.Control };
        private readonly List<(string Topic, Button Button)> studyButtons = new();
        private readonly ForecastView forecastView = new();

        private enum View { Room, Radio, Plan }

        private GameState? state;
        private View view;

        public HomePanel()
        {
            BackColor = Color.FromArgb(176, 140, 104);

            button_Radio = AddMenuButton("button_Radio", TurnOnRadio);
            button_Sleep = AddMenuButton("button_Sleep", ShowPlan);

            button_GoodNight.Click += (s, e) => SleepRequested?.Invoke(this, EventArgs.Empty);

            button_Tend.Click += (s, e) => Choose(RoutineKind.Tend);
            foreach (string topic in GameState.Topics)
            {
                var button = new Button { Name = $"button_Study_{topic}" };
                button.Click += (s, e) => Choose(RoutineKind.Study, topic);
                studyButtons.Add((topic, button));
            }

            Control[] choices = [button_Tend, .. studyButtons.Select(study => study.Button), button_GoodNight];
            Controls.AddRange(choices);
            Controls.Add(forecastView);
            SetContent(choices);
            ApplyLanguage();
        }

        // Call it whenever the player comes home, or when a new day starts here.
        public void Bind(GameState state)
        {
            this.state = state;
            view = View.Room; // never the plan: a second click on "Good night" would skip another week
            RefreshAll();
        }

        protected override void PlaceContent(Rectangle area)
        {
            forecastView.Bounds = area;

            int x = area.X + (area.Width - ChoiceWidth) / 2;
            int y = area.Y + 24;
            button_Tend.SetBounds(x, y, ChoiceWidth, ChoiceHeight);
            foreach (var (topic, button) in studyButtons)
            {
                if (state == null || !state.CanStudy(topic)) continue; // not shown, so it gets no place either
                y += ChoiceHeight + ChoiceGap;
                button.SetBounds(x, y, ChoiceWidth, ChoiceHeight);
            }
            button_GoodNight.SetBounds(x, y + 2 * ChoiceHeight, ChoiceWidth, ChoiceHeight);
        }

        // ---------- sleeping ----------

        // Last week's plan is already picked, so a player with nothing to change just says good night
        private void ShowPlan()
        {
            view = View.Plan;
            RefreshAll();
            FocusItem(button_GoodNight);
        }

        private void Choose(RoutineKind routine, string? topic = null)
        {
            if (state == null) return;
            state.ChooseRoutine(routine, topic);
            RefreshAll();
        }

        // ---------- radio ----------

        private void TurnOnRadio()
        {
            if (state == null || !state.Clock.TrySpend(RadioTime)) return;
            forecastView.ShowForecast(state.ListenToRadio());
            view = View.Radio;
            state.Tutorial.Saw(TutorialStep.Radio);
            RaisePlayerActed();
            RefreshAll();
        }

        // ---------- showing ----------

        public override void RefreshAll()
        {
            if (state == null) return;

            LockMenuButton(button_Radio, state.Tutorial.LockOf(TutorialStep.Radio));
            LockMenuButton(button_Sleep, state.Tutorial.LockOf(TutorialStep.Sleep));
            LockBack(state.Tutorial.LockOfBack(GameLocation.Home));

            // no week follows the last day, and the tutorial has only one plan
            bool choosing = view == View.Plan && !state.IsLastDay && !state.IsTutorial;
            forecastView.Visible = view == View.Radio;
            button_GoodNight.Visible = view == View.Plan;
            button_Tend.Visible = choosing;
            Mark(button_Tend, state.Routine == RoutineKind.Tend);
            foreach (var (topic, button) in studyButtons)
            {
                button.Visible = choosing && state.CanStudy(topic);
                Mark(button, state.Routine == RoutineKind.Study && state.StudyPlant == topic);
            }
            Mark(button_Radio, view == View.Radio);
            Mark(button_Sleep, view == View.Plan);

            if (view == View.Radio) SetStatus(Loc.Get("home.forecast"));
            else if (state.IsLastDay) SetStatus(Loc.Get("home.lastDay"));
            else if (choosing) SetStatus(Loc.Get("home.question"));
            else if (view == View.Plan) SetStatus("");
            else SetStatus(Loc.Get("home.room"));
        }

        protected override void ApplyLanguage()
        {
            base.ApplyLanguage();
            button_Radio.Text = Loc.Get("home.radio");
            button_Sleep.Text = Loc.Get("home.sleep");
            button_GoodNight.Text = Loc.Get("home.goodNight");
            button_Tend.Text = Loc.Get("home.tend");
            foreach (var (topic, button) in studyButtons) button.Text = Loc.Format("home.study", NotepadText.NameOf(topic));
            RefreshAll();
        }
    }
}
