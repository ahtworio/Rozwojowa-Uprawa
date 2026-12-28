using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class MessagePanel : NavigablePanel
    {
        private const int MaxTextWidth = 18; // in text lines, so it grows when Windows scales the text

        // What Form1 runs once the popup is closed, for example the next message
        public Action? WhenClosed { get; private set; }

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
            CenterBox();
        }

        private void CenterBox()
        {
            if (panel_Box == null) return;

            int left = (Width - panel_Box.Width) / 2;
            int top = (Height - panel_Box.Height) / 2;
            panel_Box.Location = new Point(left, top);
        }

        public void Tell(string title, string message, Action? whenClosed = null)
        {
            WhenClosed = whenClosed;
            label_Title.Text = title;
            label_Title.Visible = title != "";
            label_Message.Text = message;

            // the box grows with the text, but never below its designed size
            var text = TextRenderer.MeasureText(message, label_Message.Font, new Size(MaxTextWidth * label_Message.Font.Height, 0), TextFormatFlags.WordBreak);
            panel_Box.Size = new Size(Math.Max(320, text.Width + 40), Math.Max(240, text.Height + label_Title.Height + button_OK.Height + 40));
            CenterBox();
        }

        private void btnOK_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}