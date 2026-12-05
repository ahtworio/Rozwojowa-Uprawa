using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class GameSlot_View_Saves : UserControl
    {
        public event EventHandler? OverviewClicked;
        public GameSlot_View_Saves()
        {
            InitializeComponent();
        }
        public void ApplyLanguage(int slot)
        {
            label_Slot.Text = Loc.Format("slots.saves.title", slot);
            button_Overview.Text = Loc.Get("slots.saves.overview");
        }
        private void btnOverview_Click(object sender, EventArgs e) => OverviewClicked?.Invoke(this, EventArgs.Empty);
    }
}
