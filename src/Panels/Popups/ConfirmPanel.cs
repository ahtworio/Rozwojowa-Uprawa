using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class ConfirmPanel : NavigablePanel
    {
        private const int MaxTextWidth = 24; // in text lines, see Ask

        private Action? onYes;
        // What Form1 runs once the popup is closed. It means "no" until Yes is clicked, so Esc counts as a no too.
        public Action? WhenClosed { get; private set; }

        protected override void ApplyLanguage()
        {
            label_Title.Text = Loc.Get("dialog.quitGame.title"); // adjust to your title label's name, if it has one
            button_Yes.Text = Loc.Get("dialog.quitGame.yes");
            button_No.Text = Loc.Get("dialog.quitGame.no");
        }

        public ConfirmPanel()
        {
            InitializeComponent();
            tablePanelBox.Anchor = AnchorStyles.Top | AnchorStyles.Left; // sized and centered by hand, see Ask
            tablePanelBox.AutoSize = false;
            tablePanelBox.SetColumnSpan(label_Title, 2);
            SetGroups(new Control[] { button_No, button_Yes });
            SetGroupEntry(0, () => button_No);              // should make focus land on a safe choice by default
            ApplyLanguage();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterBox();
        }

        private void CenterBox()
        {
            if (tablePanelBox == null) return; // the first resize comes before InitializeComponent is done
            tablePanelBox.Location = new Point((Width - tablePanelBox.Width) / 2, (Height - tablePanelBox.Height) / 2);
        }

        public void Ask(string title,string message, Action? onYes, Action? onNo = null)
        {
            label_Title.Text = title;
            label_Message.Text = message;
            this.onYes = onYes;
            WhenClosed = onNo;

            // The box grows with the text, long texts wrap. Everything is measured in text lines instead of pixels,
            // because Windows can scale the text to 150% and more.
            int line = label_Message.Font.Height;
            int titleRow = line + line / 3;
            int buttonRow = 2 * line;
            var text = TextRenderer.MeasureText(message, label_Message.Font, new Size(MaxTextWidth * line, 0), TextFormatFlags.WordBreak);
            tablePanelBox.RowStyles[0].Height = titleRow;
            tablePanelBox.RowStyles[2].Height = buttonRow;
            tablePanelBox.Size = new Size(Math.Max(text.Width, label_Title.PreferredWidth) + 2 * line, titleRow + text.Height + line + buttonRow);
            CenterBox();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            WhenClosed = onYes;
            RaiseCloseRequested();
        }

        private void btnNo_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}