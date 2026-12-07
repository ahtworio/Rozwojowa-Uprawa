using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class GameSlot_View_Saves : UserControl
    {
        public event EventHandler? OverviewClicked;
        public event EventHandler<SaveEntry>? PlayRequested;
        public event EventHandler<SaveEntry>? DeleteRequested;
        public event EventHandler? RowsChanged;

        private readonly List<SaveEntryRow> rows = new(); // Most recent, AutoSave, then the manual rows on screen
        private List<SaveEntry> shown = new();            // all entries, remembered so texts can be rebuilt
        private List<SaveEntry> manual = new();           // all manual entries, newest first
        private SaveEntryRow? recentRow, autoRow;
        private int firstIndex;                           // index in 'manual' of the first entry on screen
        private readonly int rowHeight;

        // how many manual rows fit in the list area right now
        private int PageSize => Math.Max(1, flow_Manual.ClientSize.Height / rowHeight);
        private int PageCount => Math.Max(1, (manual.Count + PageSize - 1) / PageSize);
        private int Page => firstIndex / PageSize;

        public GameSlot_View_Saves()
        {
            InitializeComponent();
            using (var probe = new SaveEntryRow()) rowHeight = probe.Height; // measure a row once
            flow_Manual.SizeChanged += (s, e) => { if (manual.Count > 0) ShowPage(); };
        }

        // ---------- keyboard navigation ----------

        public IEnumerable<NavSection> Sections => new[]
        {
            RowSection(recentRow),
            RowSection(autoRow),
            RowSection(rows.Where(r => r.Parent == flow_Manual).ToArray()),
            // Next first, since going forward is the more common move
            new NavSection(new Control[] { button_PagePrev, button_PageNext },
                   () => button_PageNext.Enabled ? button_PageNext : button_PagePrev),
            new NavSection(new Control[] { button_Overview })
        };

        // a section of rows: P and D buttons in order, entry = the first P
        private static NavSection RowSection(params SaveEntryRow?[] list)
        {
            var items = list.OfType<SaveEntryRow>()
                            .SelectMany(r => new[] { r.PlayButton, r.DeleteButton })
                            .ToArray();
            return new NavSection(items, () => items.FirstOrDefault());
        }

        // the first P, not a D, so mashing Enter can't delete anything
        public Control DefaultItem => rows.Count > 0 ? rows[0].PlayButton : button_Overview;

        // which row has focus right now, or -1. Call it before the rows are rebuilt.
        public int FocusedRowIndex() => rows.FindIndex(r => r.ContainsFocus);

        // Where focus goes after a delete: the same position, so deleting can continue.
        public Control ItemAfterDelete(int rowIndex)
        {
            if (rows.Count == 0) return button_Overview;
            return rows[Math.Clamp(rowIndex, 0, rows.Count - 1)].DeleteButton;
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
            rows.Clear();

            recentRow = SetSingle(panel_Recent, entries.FirstOrDefault());
            autoRow = SetSingle(panel_Auto, entries.FirstOrDefault(e => e.Kind == SaveKind.Auto),Loc.Get("slots.saves.autosave"));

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

            rows.RemoveAll(r => r.Parent == flow_Manual); // forget the old manual rows (Most recent and AutoSave stay)
            Clear(flow_Manual.Controls);

            foreach (var entry in manual.Skip(firstIndex).Take(size))
            {
                var row = MakeRow(entry);
                row.Margin = Padding.Empty;
                row.Width = flow_Manual.ClientSize.Width; // no scrollbar anymore, so the full width
                flow_Manual.Controls.Add(row);
            }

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

        private SaveEntryRow MakeRow(SaveEntry entry, string? nameOverride = null)
        {
            var row = new SaveEntryRow();
            row.Bind(entry, nameOverride);
            row.PlayClicked += (s, e) => PlayRequested?.Invoke(this, entry);
            row.DeleteClicked += (s, e) => DeleteRequested?.Invoke(this, entry);
            rows.Add(row);
            return row;
        }

        // a host panel holds zero or one row
        private SaveEntryRow? SetSingle(Panel host, SaveEntry? entry, string? nameOverride = null)
        {
            Clear(host.Controls);
            if (entry == null) return null;

            var row = MakeRow(entry, nameOverride);
            row.Dock = DockStyle.Fill;
            host.Controls.Add(row);
            return row;
        }

        // Remove + Dispose, so old rows don't pile up in memory
        private static void Clear(Control.ControlCollection controls)
        {
            foreach (var c in controls.Cast<Control>().ToList())
            {
                controls.Remove(c);
                c.Dispose();
            }
        }

        // ---------- clicks ----------

        private void btnOverview_Click(object sender, EventArgs e) => OverviewClicked?.Invoke(this, EventArgs.Empty);
        private void btnPagePrev_Click(object sender, EventArgs e) => SetPage(Page - 1);
        private void btnPageNext_Click(object sender, EventArgs e) => SetPage(Page + 1);
    }
}