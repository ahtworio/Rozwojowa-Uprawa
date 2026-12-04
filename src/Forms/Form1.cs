using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa
{
    public partial class Form1 : Form
    {
        private readonly WindowSettings windowSettings = WindowSettings.Load();
        private readonly SettingsPanel settingsPanel = new();
        private readonly ConfirmPanel confirmPanel = new();
        private readonly MainMenuPanel mainMenuPanel = new();
        public Form1()
        {
            //form init
            InitializeComponent();
            Audio.Init();
            windowSettings.ApplyAudio();
            DoubleBuffered = true;
            ResizeRedraw = true;
            StartPosition = FormStartPosition.CenterScreen;

            //settings panel construction
            settingsPanel.Visible = false;
            settingsPanel.CloseRequested += (s, e) => CloseSettings();
            settingsPanel.ApplyClicked += (s, e) =>
            {
                Loc.Load(windowSettings.Language);
                windowSettings.ApplyTo(this);
                windowSettings.ApplyAudio();
                windowSettings.Save();
            };
            Controls.Add(settingsPanel);
            settingsPanel.BringToFront(); // draws over the other controls
            
            //confirm panel construction
            confirmPanel.Dock = DockStyle.Fill;   // covers the whole form, so nothing behind is clickable
            confirmPanel.UseBackdrop = true;
            confirmPanel.Visible = false;
            confirmPanel.CloseRequested += (s, e) => confirmPanel.Dismiss();
            Controls.Add(confirmPanel);

            //main menu panel construction
            //mainMenuPanel.Dock = DockStyle.Fill;
            mainMenuPanel.OptionsClicked += (s, e) => OpenSettings();
            mainMenuPanel.AboutClicked += (s, e) => OpenAbout();
            //mainMenuPanel.StartClicked += (s, e) => StartGame();            
            mainMenuPanel.CloseRequested += (s, e) => Confirm(Loc.Get("dialog.quitGame.message"), Close);
            Controls.Add(mainMenuPanel);
            mainMenuPanel.SendToBack();
        }
        //background bullshit
        private readonly Image background = Properties.Resources.StartMenu_BG_test;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            float scale = Math.Max((float)ClientSize.Width / background.Width,
                                   (float)ClientSize.Height / background.Height);
            float w = background.Width * scale;
            float h = background.Height * scale;

            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(background,
                (ClientSize.Width - w) / 2f,
                (ClientSize.Height - h) / 2f,
                w, h);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            windowSettings.ApplyTo(this); // starting state
            mainMenuPanel.Open(this, backdrop: false); // focus the menu on startup
            _=Audio.PlayMusicAsync("music/menu.opus");
        }

        private void Confirm(string message, Action onYes)
        {
            confirmPanel.Ask(message, onYes);
            confirmPanel.Open(this);
        }

        private void OpenSettings()
        {
            if (settingsPanel.Visible) { settingsPanel.Dismiss(); return; }
            settingsPanel.LoadFrom(windowSettings, Screen.FromControl(this).WorkingArea.Size);
            PlaceSettingsPanel();   // after LoadFrom, so the content is final
            settingsPanel.Open(this);
        }
        private void PlaceSettingsPanel()
        {
            settingsPanel.SetBounds(
                ClientSize.Width - settingsPanel.Width, 0,
                settingsPanel.Width, ClientSize.Height);
        }
        private void CloseSettings()
        {
            windowSettings.ApplyAudio(); // drops any unapplied slider preview
            settingsPanel.Dismiss();
        }

        private void OpenAbout()
        {
            /*if (aboutPanel.Visible) { aboutPanel.Dismiss(); return; }
            aboutPanel.LoadFrom(windowSettings, Screen.FromControl(this).WorkingArea.Size);
            aboutPanel.Open(this);*/
        }
        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (windowSettings.MuteOnLostFocus) Audio.SetMuted(true);
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            Audio.SetMuted(false);
        }
        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            if (settingsPanel.Visible) PlaceSettingsPanel();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            background.Dispose();
            Audio.Shutdown();
            base.OnFormClosed(e);
        }
    }
}
