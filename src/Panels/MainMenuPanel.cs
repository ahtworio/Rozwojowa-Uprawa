using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa
{
    public partial class MainMenuPanel : NavigablePanel
    {
        public event EventHandler? ContinueClicked;
        public event EventHandler? StartClicked;
        public event EventHandler? OptionsClicked;
        public event EventHandler? AboutClicked;

        protected override void ApplyLanguage()
        {
            button_Continue.Text = Loc.Get("menu.continue");
            button_Start.Text = Loc.Get("menu.start");
            button_Options.Text = Loc.Get("menu.options");
            button_About.Text = Loc.Get("menu.about");
            button_Quit.Text = Loc.Get("menu.quit");
        }

        public MainMenuPanel()
        {
            InitializeComponent();
            SetGroups(new Control[] {button_Continue, button_Start, button_Options,button_About, button_Quit }); // one list group
            ApplyLanguage();
        }

        private void btnContinue_Click(object sender, EventArgs e) => ContinueClicked?.Invoke(this, EventArgs.Empty);
        private void btnStart_Click(object sender, EventArgs e) => StartClicked?.Invoke(this, EventArgs.Empty);
        private void btnOptions_Click(object sender, EventArgs e) => OptionsClicked?.Invoke(this, EventArgs.Empty);
        private void btnAbout_Click(object sender, EventArgs e) => AboutClicked?.Invoke(this, EventArgs.Empty);
        private void btnQuit_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}
