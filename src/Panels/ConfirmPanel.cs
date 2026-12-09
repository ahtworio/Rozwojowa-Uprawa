using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class ConfirmPanel : NavigablePanel
    {
        private Action? onYes;

        protected override void ApplyLanguage()
        {
            label_Title.Text = Loc.Get("dialog.quitGame.title"); // adjust to your title label's name, if it has one
            button_Yes.Text = Loc.Get("dialog.quitGame.yes");
            button_No.Text = Loc.Get("dialog.quitGame.no");
        }

        public ConfirmPanel()
        {
            InitializeComponent();
            SetGroups(new Control[] { button_No, button_Yes });
            SetGroupEntry(0, () => button_No);              // should make focus land on a safe choice by default
            ApplyLanguage();
        }

        public void Ask(string title,string message, Action onYes)
        {
            label_Title.Text = title;
            label_Message.Text = message;
            this.onYes = onYes;
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            RaiseCloseRequested();
            onYes?.Invoke();
        }

        private void btnNo_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}
