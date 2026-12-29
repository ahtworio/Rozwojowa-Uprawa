using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Panels.Gameplay;

namespace Rozwojowa_Uprawa.src.Panels.GameSlot.Views
{
    public partial class GameSlot_View_Overview : UserControl
    {
        private const int MaxPictureHeight = 250;
        // The garden bed, drawn right from the save, so there is no picture file to look after. Disabled = nobody can work in it.
        private readonly PlotView bedPicture = new() { Enabled = false, Anchor = AnchorStyles.None };
        private SaveEntry? shown; // remembered so the text can be rebuilt when the language changes
        public event EventHandler? DeleteClicked;
        public event EventHandler? SavesClicked;
        public event EventHandler? ContinueClicked;

        public IEnumerable<NavSection> Sections =>
        [
            // Tab lands on Continue; Delete is only reachable with the arrow keys
            new NavSection([button_DeleteSlot, button_Saves, button_Continue],() => button_Continue)
        ];
        public Control DefaultItem => button_Continue; // not Delete, so Enter spam can't wipe a slot

        public GameSlot_View_Overview()
        {
            InitializeComponent();
            panel_Overview.Controls.Add(bedPicture, 0, 1);
            panel_Overview.SizeChanged += (s, e) => PlacePicture();
            PlacePicture(); // a card that is already full size never changes it
        }
        public void ApplyLanguage(int slot)
        {
            label_Slot.Text = Loc.Format("slots.overview.title", slot);
            button_DeleteSlot.Text = Loc.Get("slots.overview.delete");
            button_Saves.Text = Loc.Get("slots.overview.saves");
            button_Continue.Text = Loc.Get("slots.overview.continue");
            ShowInfo(shown);
        }

        private void PlacePicture() => bedPicture.FitInto(new Rectangle(0, 0, panel_Overview.Width, MaxPictureHeight));

        public void ShowInfo(SaveEntry? entry)
        {
            shown = entry;
            if (entry == null)
            {
                label_SaveData.Text = "";
                return;
            }

            var data = entry.Data;
            var bed = data.Plots.Find(plot => plot.Kind == PlotKind.Bed) ?? new Plot(); // a new game has no plots yet
            var weather = data.Weather.ElementAtOrDefault(data.Week - 1) ?? new WeatherWeek(); // and no weather either
            bedPicture.ShowPlot(bed, weather.Temperature);
            label_SaveData.Text = Loc.Format("slots.overview.info", entry.GetDisplayName(), Loc.Date(entry.SavedAt), entry.GetProgress());
        }
        private void btnDelete_Click(object sender, EventArgs e) => DeleteClicked?.Invoke(this, EventArgs.Empty);
        private void btnSaves_Click(object sender, EventArgs e) => SavesClicked?.Invoke(this, EventArgs.Empty);
        private void btnContinue_Click(object sender, EventArgs e) => ContinueClicked?.Invoke(this, EventArgs.Empty);
    }
}