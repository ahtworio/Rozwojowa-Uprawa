using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class MessagePanel : NavigablePanel
    {
        public MessagePanel()
        {
            InitializeComponent();
            SetGroups([button_OK]);
            ApplyLanguage();
        }

        protected override void ApplyLanguage()
        {
            button_OK.Text = Loc.Get("dialog.information.ok");
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (panel_Box == null) return;

            int left = (Width - panel_Box.Width) / 2;
            int top = (Height - panel_Box.Height) / 2;
            panel_Box.Location = new Point(left, top);
        }

        public void Tell(string title, string message)
        {
            label_Title.Text = title;
            label_Message.Text = message;
        }

        private void btnOK_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}