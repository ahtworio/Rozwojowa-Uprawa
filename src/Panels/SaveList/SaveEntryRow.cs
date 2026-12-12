using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Panels.SaveList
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
        public SaveEntry? Entry { get; private set; }

        public void Bind(SaveEntry entry, string? nameOverride = null)
        {
            Entry = entry;                                   // new
            label_Name.Text = nameOverride ?? entry.Name;
            label_Date.Text = Loc.Date(entry.SavedAt);
        }

        private void btnPlay_Click(object sender, EventArgs e) => PlayClicked?.Invoke(this, EventArgs.Empty);
        private void btnDelete_Click(object sender, EventArgs e) => DeleteClicked?.Invoke(this, EventArgs.Empty);
    }
}