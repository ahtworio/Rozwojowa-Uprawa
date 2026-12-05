using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Panels;

namespace Rozwojowa_Uprawa
{
    public partial class Form1 : Form
    {
        private readonly WindowSettings windowSettings = WindowSettings.Load();
        private readonly SettingsPanel settingsPanel = new();
        private readonly ConfirmPanel confirmPanel = new();
        private readonly MainMenuPanel mainMenuPanel = new();
        private readonly AboutPanel aboutPanel = new();
        public Form1()
        {
            //form init
            InitializeComponent();
            Audio.Init();
            windowSettings.ApplyAudio();
            DoubleBuffered = true;
            ResizeRedraw = true;
            StartPosition = FormStartPosition.CenterScreen;

            //NOTE: NEVER use docking on any panel here except for ConfirmPanel popup because doing so breaks the stupid popups' "background dim/blur" illusion
            //btw if it happens that you can workaround this by getting the popup panel to the very front of the z-layer stack then i'm gonna be mad.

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

            //about panel construction
            aboutPanel.Visible = false;
            aboutPanel.Width = settingsPanel.Width;   //so that it has the same footprint as settings
            aboutPanel.CloseRequested += (s, e) => aboutPanel.Dismiss(); //we can simply dismiss the panel since it doesn't change anything
            Controls.Add(aboutPanel);
            aboutPanel.BringToFront();

            //confirm panel construction
            confirmPanel.Dock = DockStyle.Fill;   // covers the whole form, so nothing behind is clickable
            confirmPanel.UseBackdrop = true;
            confirmPanel.Visible = false;
            confirmPanel.CloseRequested += (s, e) => confirmPanel.Dismiss();
            Controls.Add(confirmPanel);

            //main menu panel construction
            mainMenuPanel.OptionsClicked += (s, e) => OpenSettings();
            mainMenuPanel.AboutClicked += (s, e) => OpenAbout();
            //mainMenuPanel.StartClicked += (s, e) => StartGame();            
            mainMenuPanel.CloseRequested += (s, e) => Confirm(Loc.Get("dialog.quitGame.message"), Close);
            Controls.Add(mainMenuPanel);
            mainMenuPanel.SendToBack();

            //NOTE: this kind of panel construction is tiring to write and could possibly be completely unecessary
            //or at least much smaller if parts of construct sequence could be moved to the related panel.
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
            // TEMP: card test, remove later
            var card = new GameSlotCard { Location = new Point(50, 50) };
            Controls.Add(card);
            card.BringToFront();

            card.StartNewGameRequested += (s, slot) =>
            {
                // a slot only counts as used after its first save, so a new game writes one right away
                SaveManager.Save(slot, "New game", new SaveData(), SaveKind.Auto);
                card.Reload();
            };
            card.DeleteSlotRequested += (s, slot) =>
            {
                SaveManager.DeleteSlot(slot);
                card.Reload();
            };
            card.ContinueRequested += (s, entry) =>
                System.Diagnostics.Debug.WriteLine($"Continue: {entry.Name}, day {entry.Data.Day}");

            card.Bind(1);
        }

        private void Confirm(string message, Action onYes)
        {
            confirmPanel.Ask(message, onYes);
            confirmPanel.Open(this);
        }

        private void OpenSettings()
        {
            if (settingsPanel.Visible) { settingsPanel.Dismiss(); return; }
            if (aboutPanel.Visible) aboutPanel.Dismiss();      // they share the right side
            settingsPanel.LoadFrom(windowSettings, Screen.FromControl(this).WorkingArea.Size);
            PlaceRightPanel(settingsPanel);   // after LoadFrom, so the content is final
            settingsPanel.Open(this);
        }
        private void CloseSettings()
        {
            windowSettings.ApplyAudio(); // drops any unapplied slider preview
            settingsPanel.Dismiss();
        }
        private void OpenAbout()
        {
            if (aboutPanel.Visible) { aboutPanel.Dismiss(); return; }
            if (settingsPanel.Visible) CloseSettings();        // also drops unapplied slider previews
            PlaceRightPanel(aboutPanel);
            aboutPanel.Open(this);
        }
        private void PlaceRightPanel(Control panel)
        {
            panel.SetBounds(ClientSize.Width - panel.Width, 0, panel.Width, ClientSize.Height);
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
            if (settingsPanel.Visible) PlaceRightPanel(settingsPanel);
            if (aboutPanel.Visible) PlaceRightPanel(aboutPanel);
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            background.Dispose();
            Audio.Shutdown();
            base.OnFormClosed(e);
        }
    }
}
