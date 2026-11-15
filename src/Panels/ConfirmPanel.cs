using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa
{
    public partial class ConfirmPanel : NavigablePanel
    {
        private Action? onYes;

        public ConfirmPanel()
        {
            InitializeComponent();
            SetGroups(new Control[] { button_No, button_Yes }); // one group = one row
            SetGroupEntry(0, () => button_No);              // focus lands on the safe choice
        }

        public void Ask(string message, Action onYes)
        {
            label_Message.Text = message;
            this.onYes = onYes;
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            onYes?.Invoke();
            RaiseCloseRequested();
        }

        private void btnNo_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}
