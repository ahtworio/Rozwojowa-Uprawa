using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Panels.GameSlot.Views;

namespace Rozwojowa_Uprawa.src.Panels.GameSlot
{
    public enum SlotView { Empty, Overview, Saves }

    public class GameSlotCard : UserControl
    {
        private readonly GameSlot_View_Empty emptyView = new();
        private readonly GameSlot_View_Overview overviewView = new();
        private readonly GameSlot_View_Saves savesView = new();
        private int slot;
        private SlotView current = SlotView.Empty;

        public event EventHandler<int>? StartNewGameRequested;
        public event EventHandler<int>? DeleteSlotRequested;
        public event EventHandler<SaveEntry>? ContinueRequested;
        public event EventHandler<SaveEntry>? LoadEntryRequested;
        public event EventHandler<SaveEntry>? DeleteEntryRequested;
        public event EventHandler? ViewChanged;
        public event EventHandler? NavItemsChanged;

        public int FocusedRowIndex() => savesView.FocusedRowIndex();
        public static readonly Size maxSize = new(340, 470);

        public Control ItemAfterDelete(int rowIndex) =>
            current == SlotView.Saves ? savesView.ItemAfterDelete(rowIndex) : DefaultItem;

        public GameSlotCard()
        {
            Size = maxSize;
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
            savesView.PlayRequested += (s, entry) => LoadEntryRequested?.Invoke(this, entry);
            savesView.DeleteRequested += (s, entry) => DeleteEntryRequested?.Invoke(this, entry);
            overviewView.DeleteClicked += (s, e) => DeleteSlotRequested?.Invoke(this, slot);
            savesView.RowsChanged += (s, e) => NavItemsChanged?.Invoke(this, EventArgs.Empty);
            overviewView.ContinueClicked += (s, e) =>
            {
                var latest = SaveManager.GetLatest(slot);
                if (latest != null) ContinueRequested?.Invoke(this, latest);
            };
            Loc.Changed += OnLanguageChanged;
        }
        // every button of every view; hidden views' buttons are skipped by NavigablePanel automatically
        public IEnumerable<NavSection> Sections => emptyView.Sections.Concat(overviewView.Sections).Concat(savesView.Sections);

        // where focus should land when arriving at this card
        public Control DefaultItem => current switch
        {
            SlotView.Empty => emptyView.DefaultItem,
            SlotView.Overview => overviewView.DefaultItem,
            _ => savesView.DefaultItem
        };
        private void ApplyLanguage()
        {
            emptyView.ApplyLanguage(slot);
            overviewView.ApplyLanguage(slot);
            savesView.ApplyLanguage(slot);
        }

        public void Bind(int slot)
        {
            this.slot = slot;
            current = SlotView.Empty;
            ApplyLanguage();
            Reload();
        }

        public void Reload()
        {
            var entries = SaveManager.ListEntries(slot);
            var latest = entries.FirstOrDefault();
            overviewView.ShowInfo(latest);
            savesView.ShowEntries(entries);

            if (latest == null) ShowView(SlotView.Empty);                     // slot got emptied
            else if (current == SlotView.Empty) ShowView(SlotView.Overview);  // slot just got its first save
                                                                              // otherwise stay on whatever view the player is looking at
        }

        private void ShowView(SlotView view)
        {
            bool changed = view != current;
            current = view;
            emptyView.Visible = view == SlotView.Empty;
            overviewView.Visible = view == SlotView.Overview;
            savesView.Visible = view == SlotView.Saves;
            if (changed) ViewChanged?.Invoke(this, EventArgs.Empty);
        }
        private void OnLanguageChanged(object? s, EventArgs e) => ApplyLanguage();

        protected override void Dispose(bool disposing)
        {
            if (disposing) Loc.Changed -= OnLanguageChanged; // static event: unsubscribe or the card leaks
            base.Dispose(disposing);
        }
    }
}