using Rozwojowa_Uprawa.src.Framework;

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

        private readonly int column; // width of the menu's column on the left, the panel itself fills the window

        public MainMenuPanel()
        {
            InitializeComponent();
            column = Width;
            ResizeRedraw = true; // the photo changes with the size
            Disposed += (s, e) =>
            {
                background.Dispose();
                scaledBackground?.Dispose();
            };
            SetGroups( [ button_Continue, button_Start, button_Options,button_About, button_Quit ] ); // one list group
            ApplyLanguage();
        }

        private void FitButtons()
        {
            var buttons = new[] { button_Continue, button_Start, button_Options, button_About, button_Quit };
            const int sidePadding = 24; // room around the text
            const int panelMargin = 16;

            int w = Math.Max(75, buttons.Max(b => TextRenderer.MeasureText(b.Text, b.Font).Width) + sidePadding);

            int center = Math.Max(column, w + 2 * panelMargin) / 2;

            foreach (var b in buttons)
            {
                b.Width = w;
                b.Left = center - w / 2;
            }
        }

        //background bullshit
        private readonly Image background = Properties.Resources.MMenu_BG;
        private Bitmap? scaledBackground;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientSize.Width == 0 || ClientSize.Height == 0) return; // minimized
            if (scaledBackground?.Size != ClientSize) ScaleBackground();
            e.Graphics.DrawImage(scaledBackground!, ClientRectangle);
        }

        // Scaling the big photo nicely is slow, and every see-through control on the menu asks for the background again, so it happens once per window size.
        private void ScaleBackground()
        {
            scaledBackground?.Dispose();
            scaledBackground = new Bitmap(ClientSize.Width, ClientSize.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(scaledBackground);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(background, ImageFit.Cover(ClientSize, background.Size));
        }

        private void btnContinue_Click(object sender, EventArgs e) => ContinueClicked?.Invoke(this, EventArgs.Empty);
        private void btnStart_Click(object sender, EventArgs e) => StartClicked?.Invoke(this, EventArgs.Empty);
        private void btnOptions_Click(object sender, EventArgs e) => OptionsClicked?.Invoke(this, EventArgs.Empty);
        private void btnAbout_Click(object sender, EventArgs e) => AboutClicked?.Invoke(this, EventArgs.Empty);
        private void btnQuit_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}