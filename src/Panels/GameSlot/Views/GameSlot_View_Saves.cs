using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Panels.SaveList;

namespace Rozwojowa_Uprawa.src.Panels.GameSlot.Views
{
    public partial class GameSlot_View_Saves : UserControl
    {
        public event EventHandler? OverviewClicked;
        public event EventHandler<SaveEntry>? PlayRequested;
        public event EventHandler<SaveEntry>? DeleteRequested;
        public event EventHandler? RowsChanged;
        private List<SaveEntry> shown = new();            // all entries, remembered so texts can be rebuilt
        private List<SaveEntry> manual = new();           // all manual entries, newest first
        private SaveEntryRow? recentRow, autoRow;
        private int firstIndex;                           // index in 'manual' of the first entry on screen
        private readonly int rowHeight;
        private int lastPageSize;

        // how many manual rows fit in the list area right now
        private int PageSize => Math.Max(1, flow_Manual.ClientSize.Height / rowHeight);
        private int PageCount => Math.Max(1, (manual.Count + PageSize - 1) / PageSize);
        private int Page => firstIndex / PageSize;

        private readonly List<SaveEntryRow> manualRows = new();

        // all rows in display order: Most recent, AutoSave, then the manual page
        private List<SaveEntryRow> Rows
        {
            get
            {
                var all = new List<SaveEntryRow>();
                if (recentRow != null) all.Add(recentRow);
                if (autoRow != null) all.Add(autoRow);
                all.AddRange(manualRows);
                return all;
            }
        }
        public GameSlot_View_Saves()
        {
            InitializeComponent();
            using (var probe = new SaveEntryRow()) rowHeight = probe.Height; // measure a row once
            flow_Manual.SizeChanged += (s, e) =>
            {
                if (manual.Count == 0) return;
                if (PageSize != lastPageSize) ShowPage();
                else foreach (var r in manualRows) r.Width = flow_Manual.ClientSize.Width;
            };
        }

        // ---------- keyboard navigation ----------

        public IEnumerable<NavSection> Sections =>
        [
            RowSection(recentRow),
            RowSection(autoRow),
            RowSection(manualRows.ToArray()),
            // Next first, since going forward is the more common move
            new NavSection( [ button_PagePrev, button_PageNext],
                   () => button_PageNext.Enabled ? button_PageNext : button_PagePrev),
            new NavSection( [ button_Overview ] )
        ];

        // a section of rows: P and D buttons in order, entry = the first P
        private static NavSection RowSection(params SaveEntryRow?[] list)
        {
            var items = new List<Control>();
            foreach (var row in list)
            {
                if (row == null) continue;
                items.Add(row.PlayButton);
                items.Add(row.DeleteButton);
            }
            return new NavSection(items.ToArray(), () => items.FirstOrDefault());
        }

        // the first P, not a D, so mashing Enter can't delete anything
        public Control DefaultItem => Rows.FirstOrDefault()?.PlayButton ?? button_Overview;

        // which row has focus right now, or -1. Call it before the rows are rebuilt.
        public int FocusedRowIndex() => Rows.FindIndex(r => r.ContainsFocus);

        // Where focus goes after a delete: the same position, so deleting can continue.
        public Control ItemAfterDelete(int rowIndex)
        {
            var all = Rows;
            if (all.Count == 0) return button_Overview;
            return all[Math.Clamp(rowIndex, 0, all.Count - 1)].DeleteButton;
        }

        // ---------- texts ----------

        public void ApplyLanguage(int slot)
        {
            label_Slot.Text = Loc.Format("slots.saves.title", slot);
            label_Recent.Text = Loc.Get("slots.saves.recent");
            label_Manual.Text = Loc.Get("slots.saves.manual");
            button_Overview.Text = Loc.Get("slots.saves.overview");
            ShowEntries(shown);
        }

        // ---------- showing entries ----------

        // entries come newest first, which is what SaveManager.ListEntries returns
        public void ShowEntries(List<SaveEntry> entries)
        {
            shown = entries;

            recentRow = UpdateSingle(panel_Recent, recentRow, entries.FirstOrDefault());
            autoRow = UpdateSingle(panel_Auto, autoRow, entries.FirstOrDefault(e => e.Kind == SaveKind.Auto));

            manual = entries.Where(e => e.Kind == SaveKind.Manual).ToList();
            ShowPage(); // also raises RowsChanged
        }

        // Shows the page that contains firstIndex
        private void ShowPage()
        {
            int size = PageSize;
            if (firstIndex >= manual.Count)               // e.g. the last entry of the last page was deleted
                firstIndex = Math.Max(0, manual.Count - 1);
            firstIndex = firstIndex / size * size;        // snap to the start of its page
            lastPageSize = size;
            var page = manual.Skip(firstIndex).Take(size).ToList();

            flow_Manual.SuspendLayout();

            // only the difference is created or removed, every other row is just rebound
            while (manualRows.Count < page.Count)
            {
                var row = MakeRow();
                row.Margin = Padding.Empty;
                flow_Manual.Controls.Add(row);
                manualRows.Add(row);
            }
            while (manualRows.Count > page.Count)
            {
                manualRows[^1].Dispose(); // disposing also removes it from the panel
                manualRows.RemoveAt(manualRows.Count - 1);
            }
            for (int i = 0; i < page.Count; i++)
            {
                manualRows[i].Width = flow_Manual.ClientSize.Width;
                manualRows[i].Bind(page[i]);
            }

            flow_Manual.ResumeLayout();

            UpdatePager();
            RowsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void SetPage(int page)
        {
            firstIndex = Math.Clamp(page, 0, PageCount - 1) * PageSize;
            ShowPage();
        }

        private void UpdatePager()
        {
            // remember who has focus before anything is disabled
            bool hadPrev = button_PagePrev.Focused;
            bool hadNext = button_PageNext.Focused;

            bool canPrev = Page > 0;
            bool canNext = Page < PageCount - 1;

            panel_Pager.Visible = manual.Count > 0;
            label_Page.Text = Loc.Format("slots.saves.page", Page + 1, PageCount);
            button_PagePrev.Enabled = canPrev;
            button_PageNext.Enabled = canNext;

            // a disabled button can't keep focus, so hand it to the other one
            if (hadNext && !canNext) button_PagePrev.Focus();
            if (hadPrev && !canPrev) button_PageNext.Focus();
        }

        // The row now reads its entry from itself, so rebinding it to another entry needs no new handlers
        private SaveEntryRow MakeRow()
        {
            var row = new SaveEntryRow();
            row.PlayClicked += (s, e) => { if (row.Entry != null) PlayRequested?.Invoke(this, row.Entry); };
            row.DeleteClicked += (s, e) => { if (row.Entry != null) DeleteRequested?.Invoke(this, row.Entry); };
            return row;
        }

        // Keeps a single row in sync with an entry: created when one appears, removed when it's gone
        private SaveEntryRow? UpdateSingle(Panel host, SaveEntryRow? row, SaveEntry? entry)
        {
            if (entry == null)
            {
                row?.Dispose();
                return null;
            }
            if (row == null)
            {
                row = MakeRow();
                row.Dock = DockStyle.Fill;
                host.Controls.Add(row);
            }
            row.Bind(entry);
            return row;
        }

        // ---------- clicks ----------

        private void btnOverview_Click(object sender, EventArgs e) => OverviewClicked?.Invoke(this, EventArgs.Empty);
        private void btnPagePrev_Click(object sender, EventArgs e) => SetPage(Page - 1);
        private void btnPageNext_Click(object sender, EventArgs e) => SetPage(Page + 1);
    }
}