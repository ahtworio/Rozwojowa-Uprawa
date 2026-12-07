using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class SaveEntryRow : UserControl
    {
        public event EventHandler? PlayClicked;
        public event EventHandler? DeleteClicked;
        public Control PlayButton => button_Play;
        public Control DeleteButton => button_Delete;
        public SaveEntryRow()
        {
            InitializeComponent();
        }
        // nameOverride lets the AutoSave row show "AutoSave" instead of the stored name
        public void Bind(SaveEntry entry, string? nameOverride = null)
        {
            label_Name.Text = nameOverride ?? entry.Name;
            label_Date.Text = entry.SavedAt.ToString("g");
        }

        private void btnPlay_Click(object sender, EventArgs e) => PlayClicked?.Invoke(this, EventArgs.Empty);
        private void btnDelete_Click(object sender, EventArgs e) => DeleteClicked?.Invoke(this, EventArgs.Empty);
    }
}
