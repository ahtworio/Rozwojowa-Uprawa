using Rozwojowa_Uprawa.src.Framework;
using System.Runtime.InteropServices;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class MainMenuPanel : NavigablePanel
    {
        public event EventHandler? ContinueClicked;
        public event EventHandler? StartClicked;
        public event EventHandler? OptionsClicked;
        public event EventHandler? AboutClicked;
        public void setContinueEnabled() => button_Continue.Enabled = SaveManager.GetLatestOverall() != null;
        protected override void ApplyLanguage()
        {
            button_Continue.Text = Loc.Get("menu.continue");
            button_Start.Text = Loc.Get("menu.start");
            button_Options.Text = Loc.Get("menu.options");
            button_About.Text = Loc.Get("menu.about");
            button_Quit.Text = Loc.Get("menu.quit");
            FitButtons();
        }

        public MainMenuPanel()
        {
            InitializeComponent();
            SetGroups( [ button_Continue, button_Start, button_Options,button_About, button_Quit ] ); // one list group
            ApplyLanguage();
        }

        private void FitButtons()
        {
            var buttons = new[] { button_Continue, button_Start, button_Options, button_About, button_Quit };
            const int sidePadding = 24; // room around the text
            const int panelMargin = 16;

            int w = Math.Max(75, buttons.Max(b => TextRenderer.MeasureText(b.Text, b.Font).Width) + sidePadding);

            if (w + 2 * panelMargin > Width) Width = w + 2 * panelMargin; // grow the panel if needed

            foreach (var b in buttons)
            {
                b.Width = w;
                b.Left = (Width - w) / 2;
            }
        }
        private void btnContinue_Click(object sender, EventArgs e) => ContinueClicked?.Invoke(this, EventArgs.Empty);
        private void btnStart_Click(object sender, EventArgs e) => StartClicked?.Invoke(this, EventArgs.Empty);
        private void btnOptions_Click(object sender, EventArgs e) => OptionsClicked?.Invoke(this, EventArgs.Empty);
        private void btnAbout_Click(object sender, EventArgs e) => AboutClicked?.Invoke(this, EventArgs.Empty);
        private void btnQuit_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}
