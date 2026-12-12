using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels.Popups
{
    public partial class PausePanel : NavigablePanel
    {
        public event EventHandler? SaveClicked;
        public event EventHandler? OptionsClicked;
        public event EventHandler? MainMenuClicked;

        public PausePanel()
        {
            InitializeComponent();

            SetGroups([button_Resume,button_Save,button_Options,button_MainMenu]); //the first one is resume button so it gets chosen as default without SetGroupEntry();
            ApplyLanguage();
        }

        protected override void ApplyLanguage()
        {
            label_Title.Text = Loc.Get("pause.title");
            button_Resume.Text = Loc.Get("pause.resume");
            button_Save.Text = Loc.Get("pause.save");
            button_Options.Text = Loc.Get("pause.options");
            button_MainMenu.Text = Loc.Get("pause.mainMenu");
        }
        private void btnResume_Click(object sender, EventArgs e) => RaiseCloseRequested();//Evil ResumeClicked?.Invoke(this,EventArgs.Empty);
        private void btnSave_Click(object sender, EventArgs e) => SaveClicked?.Invoke(this, EventArgs.Empty);
        private void btnOptions_Click(object sender, EventArgs e) => OptionsClicked?.Invoke(this, EventArgs.Empty);
        private void btnMainMenu_Click(object sender, EventArgs e) => MainMenuClicked?.Invoke(this, EventArgs.Empty);
    }
}
