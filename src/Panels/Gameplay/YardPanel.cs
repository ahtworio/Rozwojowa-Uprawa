using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    public partial class YardPanel : NavigablePanel
    {
        public event EventHandler<GameLocation>? TravelRequested;
        public event EventHandler? ChestClicked;

        private sealed record Spot(Control Control, float X, float Y);
        private Spot[] spots = [];
        private readonly Image yardImage = Properties.Resources.Prototyp_Yard;

        public YardPanel()
        {
            InitializeComponent();

            ResizeRedraw = true;

            Disposed += (s,e) => yardImage.Dispose();

            button_ToField.Tag = GameLocation.Field;
            button_ToBed.Tag = GameLocation.Bed;
            button_ToMarket.Tag = GameLocation.Market;
            button_ToHome.Tag = GameLocation.Home;
            foreach (var b in new[] { button_ToField, button_ToBed, button_ToMarket, button_ToHome })
            {
                b.Click += TravelButton_Click;
            }

            spots = [
                new(button_ToHome,  0.37f, 0.31f),
                new(button_ToField, 0.67f, 0.08f),
                new(button_ToBed,   0.67f, 0.62f),
                new(button_ToMarket,0.88f, 0.94f),
                new(button_Chest,   0.20f, 0.47f)
                ];
            SetGroups([button_ToField, button_ToBed, button_ToMarket, button_ToHome, button_Chest]);
            SetGroupEntry(0, () => button_ToHome);
            SpatialNavigation = true;
            ApplyLanguage();
        }

        public void Bind(GameState state)
        {
            Lock(button_ToHome, state.Tutorial.LockOf(GameLocation.Home));
            Lock(button_ToBed, state.Tutorial.LockOf(GameLocation.Bed));
            Lock(button_ToMarket, state.Tutorial.LockOf(GameLocation.Market));
            Lock(button_Chest, state.Tutorial.LockOf(TutorialStep.Chest));
            button_ToField.Visible = state.HasField;
        }

        private static void Lock(Button button, ButtonLock state)
        {
            button.Visible = state != ButtonLock.Hidden;
            button.Enabled = state == ButtonLock.Open;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            RectangleF imageBounds = ImageFit.Cover(ClientSize, yardImage.Size);
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(yardImage, imageBounds);
        }

        protected override void ApplyLanguage()
        {
            button_ToField.Text = Loc.Get("yard.toField");
            button_ToBed.Text = Loc.Get("yard.toBed");
            button_ToMarket.Text = Loc.Get("yard.toMarket");
            button_ToHome.Text = Loc.Get("yard.toHome");
            button_Chest.Text = Loc.Get("yard.chest");
            PlaceButtons();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            PlaceButtons();
        }

        private void PlaceButtons()
        {
            foreach (Spot spot in spots)
            {
                spot.Control.Location = new Point((int)((spot.X * Width) - (spot.Control.Width / 2)), (int)((spot.Y * Height) - (spot.Control.Height / 2)));
            }
        }

        private void TravelButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: GameLocation loc }) return;
            TravelRequested?.Invoke(this, loc);
        }

        private void btnChest_Click(object sender, EventArgs e) => ChestClicked?.Invoke(this, EventArgs.Empty);
    }
}