using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public enum SlotView { Empty, Overview, Saves }

    public class GameSlotCard : UserControl
    {
        private readonly GameSlot_View_Empty emptyView = new();
        private readonly GameSlot_View_Overview overviewView = new();
        private readonly GameSlot_View_Saves savesView = new();
        private int slot;

        public event EventHandler<int>? StartNewGameRequested;
        public event EventHandler<int>? DeleteSlotRequested;
        public event EventHandler<SaveEntry>? ContinueRequested;

        public GameSlotCard()
        {
            Size = new Size(340, 470);
            foreach (var view in new UserControl[] { emptyView, overviewView, savesView })
            {
                view.Dock = DockStyle.Fill;  // each view fills the card
                view.Visible = false;
                Controls.Add(view);
            }

            // switching views is the card's job, so the views stay dumb
            overviewView.SavesClicked += (s, e) => ShowView(SlotView.Saves);
            savesView.OverviewClicked += (s, e) => ShowView(SlotView.Overview);
            emptyView.StartNewGameClicked += (s, e) => StartNewGameRequested?.Invoke(this, slot);
            overviewView.DeleteClicked += (s, e) => DeleteSlotRequested?.Invoke(this, slot);
            overviewView.ContinueClicked += (s, e) =>
            {
                var latest = SaveManager.GetLatest(slot);
                if (latest != null) ContinueRequested?.Invoke(this, latest);
            };
            Loc.Changed += (s, e) => ApplyLanguage();
        }
        private void ApplyLanguage()
        {
            emptyView.ApplyLanguage(slot);
            overviewView.ApplyLanguage(slot);
            savesView.ApplyLanguage(slot);
        }

        public void Bind(int slot)
        {
            this.slot = slot;
            ApplyLanguage();
            Reload();
        }

        public void Reload()
        {
            var latest = SaveManager.GetLatest(slot);
            overviewView.ShowInfo(latest);
            ShowView(latest == null ? SlotView.Empty : SlotView.Overview);
        }

        private void ShowView(SlotView view)
        {
            emptyView.Visible = view == SlotView.Empty;
            overviewView.Visible = view == SlotView.Overview;
            savesView.Visible = view == SlotView.Saves;
        }
    }
}