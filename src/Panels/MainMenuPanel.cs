using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa
{
    public partial class MainMenuPanel : NavigablePanel
    {
        public event EventHandler? ContinueClicked;
        public event EventHandler? StartClicked;
        public event EventHandler? OptionsClicked;
        public event EventHandler? AboutClicked;

        public MainMenuPanel()
        {
            InitializeComponent();
            SetGroups(new Control[] {button_Continue, button_Start, button_Options,button_About, button_Quit }); // one list group
        }

        private void btnContinue_Click(object sender, EventArgs e) => ContinueClicked?.Invoke(this, EventArgs.Empty);
        private void btnStart_Click(object sender, EventArgs e) => StartClicked?.Invoke(this, EventArgs.Empty);
        private void btnOptions_Click(object sender, EventArgs e) => OptionsClicked?.Invoke(this, EventArgs.Empty);
        private void btnAbout_Click(object sender, EventArgs e) => AboutClicked?.Invoke(this, EventArgs.Empty);
        private void btnQuit_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}
