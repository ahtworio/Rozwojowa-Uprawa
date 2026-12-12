using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    public partial class LocationPanel : NavigablePanel
    {
        public event EventHandler? YardRequested;
        private GameLocation place = GameLocation.Yard;
        private static string KeyFor(GameLocation place) => place switch
        {
            GameLocation.Field => "location.field",
            GameLocation.Bed => "location.bed",
            GameLocation.Market => "location.market",
            GameLocation.Home => "location.home",
            GameLocation.Yard => "location.yard",
            _ => throw new ArgumentOutOfRangeException(nameof(place), place, null)
        };
        public LocationPanel()
        {
            InitializeComponent();
            
            SetGroups([button_Back]); 
            ApplyLanguage();
        }

        public void Bind(GameLocation place) 
        {
            this.place = place;
            ApplyLanguage();
        }
 
        protected override void ApplyLanguage()
        {
            button_Back.Text = Loc.Get("location.back");
            label_Name.Text = Loc.Get(KeyFor(place));
        }

        private void btnBack_Click(object sender, EventArgs e) => YardRequested?.Invoke(this,EventArgs.Empty);
    }
}