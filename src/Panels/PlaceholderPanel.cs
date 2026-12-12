using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class PlaceholderPanel : NavigablePanel
    {
        public PlaceholderPanel()
        {
            InitializeComponent();
            SetGroups([button_Return]);
            ApplyLanguage();
        }

        protected override void ApplyLanguage()
        {
            label_PlaceholderWarning.Text = Loc.Get("placeholder.text");
            button_Return.Text = Loc.Get("placeholder.return");
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (panel_Box == null) return;

            int left = (Width - panel_Box.Width) / 2;
            int top = (Height - panel_Box.Height) / 2;
            panel_Box.Location = new Point(left, top);
        }

        private void btnReturn_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}