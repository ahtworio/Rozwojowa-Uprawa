using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class GameSlot_View_Empty : UserControl
    {
        public event EventHandler? StartNewGameClicked;

        public IEnumerable<NavSection> Sections => new[]
        {
            new NavSection(new Control[] { button_StartGame })
        };
        public Control DefaultItem => button_StartGame;

        public GameSlot_View_Empty()
        {
            InitializeComponent();
        }
        public void ApplyLanguage(int slot)
        {
            label_Slot.Text = Loc.Format("slots.empty.title", slot);
            button_StartGame.Text = Loc.Get("slots.empty.start");
        }
        private void btnStartNewGame_Click(object sender, EventArgs e) => StartNewGameClicked?.Invoke(this, EventArgs.Empty);
    }
}
