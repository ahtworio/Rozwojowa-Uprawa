using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;
namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    public partial class HudPanel : NavigablePanel
    {
        public event EventHandler? PauseClicked;
        public event EventHandler? NotepadClicked;

        private int week = 1;
        private int? weeksLeft = GameClock.CycleLength - 1; // null = not shown, the tutorial teaches looking at the plants instead
        private TimeSpan timeOfDay = TimeSpan.FromHours(GameClock.DayStartHour);
        public HudPanel()
        {
            InitializeComponent();
            SetGroups([button_Pause, button_Notepad]);
            ApplyLanguage();
        }

        public void SetTime(int week, int? weeksLeft, TimeSpan timeOfDay)
        {
            this.week = week;
            this.weeksLeft = weeksLeft;
            this.timeOfDay = timeOfDay;
            ApplyLanguage();
        }

        public void LockNotepad(ButtonLock state)
        {
            button_Notepad.Visible = state != ButtonLock.Hidden;
            button_Notepad.Enabled = state == ButtonLock.Open;
        }

        protected override void ApplyLanguage()
        {
            button_Pause.Text = Loc.Get("hud.pause");
            button_Notepad.Text = Loc.Get("hud.notepad");
            label_Week.Text = Loc.Format("hud.week",week);
            label_WeekLeftTitle.Text = weeksLeft == null ? "" : Loc.Get("hud.weeksLeft.label");
            label_WeeksLeft.Text = weeksLeft is { } left ? Loc.Plural("hud.weeksLeft.value", left) : "";
            label_Hour.Text = Loc.Format("hud.hour", timeOfDay.ToString(@"h\:mm"));
        }

        private void btnPause_Click(object sender, EventArgs e) => PauseClicked?.Invoke(this,EventArgs.Empty);
        private void btnNotepad_Click(object sender, EventArgs e) => NotepadClicked?.Invoke(this,EventArgs.Empty);
    }
}
