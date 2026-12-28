using System.ComponentModel;
using System.Diagnostics;

namespace Rozwojowa_Uprawa.src.Framework
{
    // One Tab stop: its buttons, plus which one gets focus when Tab arrives
    public sealed record NavSection(Control[] Items, Func<Control?>? Entry = null);

    public class TabEdgeEventArgs : HandledEventArgs
    {
        public int Direction { get; }
        public TabEdgeEventArgs(int direction) {
            this.Direction = direction;
        }
    }
    // Base class for every menu panel. Keyboard and mouse navigation over "groups" of controls:
    //   Tab / Shift+Tab  jump between groups
    //   Up / Down        move inside a list group; a row group (items side by side) is one step
    //   Left / Right     move inside a row group, swallowed everywhere else so values can't change by accident
    //   Enter            press a button, toggle a checkbox, or "enter" anything else (arrows then edit it)
    //   Escape           leave an entered control (combos revert); else jump to the last group; on it, close
    public class NavigablePanel : UserControl
    {
        // ---------- types ----------

        private readonly record struct NavItem(int Group, Control Control);

        // What ProcessCmdKey should do after a key handler has looked at the key
        private enum KeyResult
        {
            Consumed,      // handled here, stop
            PassToControl, // the control itself must get the key (arrows inside an entered trackbar, combo...)
            Ignored        // not ours, default handling
        }

        // The navigable items right now, in order, and which of them has focus (Index -1 = none)
        private readonly record struct Nav(List<NavItem> Items, int Index)
        {
            public NavItem Current => Items[Index];
            public int Group => Current.Group;

            public List<int> GroupIds() => Items.Select(x => x.Group).Distinct().ToList();
            public int FirstIndexOf(int group) => Items.FindIndex(x => x.Group == group);
            public int LastIndexOf(int group) => Items.FindLastIndex(x => x.Group == group);

            // A group is a "row" when its items sit side by side (same Top)
            public bool IsRow(int group)
            {
                var g = Items.Where(x => x.Group == group).ToList();
                return g.Count > 1 && g.All(x => x.Control.Top == g[0].Control.Top);
            }
        }

        // ---------- state ----------

        // layout of the navigation
        private readonly List<List<Control>> groups = new();
        private readonly Dictionary<int, Func<Control?>> entryChoosers = new();
        private readonly HashSet<Control> hookedItems = new();   // items that already have our handlers
        private readonly HashSet<Control> hookedParents = new(); // parents that already draw our focus frame

        // focus: 'focused' gets the blue frame, 'interacting' (entered with Enter) gets the orange one
        private Control? focusedItem;
        private Control? interactingItem;
        private int comboStartIndex; // selection when a combo was entered, so Escape can revert it

        private Control? previousFocus; // where the user was before Open
        private Point lastMousePos = new(int.MinValue, int.MinValue);

        // static on purpose: the press happens in one panel, the stray hover/focus lands in another
        private static Control? pressedItem;
        private static long clickQueuedAt = -1;

        private const string FocusSound = "sfx/click.opus";
        private const float FocusSoundVolume = 0.1f;

        // ---------- public surface ----------

        public event EventHandler? CloseRequested;
        public event EventHandler<TabEdgeEventArgs>? TabEdgeReached;

        // Default for this panel. Shows up in the designer's property grid.
        [DefaultValue(false)]
        public bool UseBackdrop { get; set; }

        // Opt-in: arrow keys jump to the nearest item in that direction (by screen position)
        // instead of walking the groups in order. For panels laid out as columns or cards.
        protected bool SpatialNavigation { get; set; }

        // Opt-in: Escape closes at once, from anywhere, instead of leaving the item and visiting the last group first.
        protected bool EscapeCloses { get; set; }

        // backdrop: null = use the panel's UseBackdrop, true/false = force it for this call
        // toFront: false for whole screens. They have their fixed place at the bottom, and jumping to the front would flash over the curtain of a transition.
        public void Open(Form host, bool? backdrop = null, bool toFront = true)
        {
            if (!Visible)
            {
                previousFocus = DeepActiveControl(host);                 // remember where the user was
                if (backdrop ?? UseBackdrop) ShowBackdrop(host);         // must happen before Visible = true
            }
            if (toFront) BringToFront(); // before it is visible, or it is painted behind the others first
            Visible = true;
            FocusFirst();
        }

        // Hides the panel and returns focus to where it was before Open
        public void Dismiss()
        {
            Visible = false;
            if (previousFocus is { IsDisposed: false, CanFocus: true }) previousFocus.Focus();
            previousFocus = null;
        }

        public void FocusFirst()
        {
            var items = VisibleItems();
            if (items.Count > 0) FocusItem(EntryItem(items, items[0].Group));
        }

        // ---------- for derived panels ----------

        protected virtual void ApplyLanguage() { }

        protected void RaiseCloseRequested() => CloseRequested?.Invoke(this, EventArgs.Empty);

        // Safe to call again after the items changed: items that already have handlers are skipped.
        protected void SetGroups(params Control[][] newGroups)
        {
            entryChoosers.Clear();
            groups.Clear();
            foreach (var g in newGroups) groups.Add(g.ToList());

            foreach (var item in groups.SelectMany(g => g))
                if (hookedItems.Add(item)) HookItem(item);
        }

        // Optional: decides which item of a group gets focus when the user arrives from outside it
        protected void SetGroupEntry(int groupIndex, Func<Control?> chooser) => entryChoosers[groupIndex] = chooser;

        protected void FocusItem(Control item)
        {
            SetInteracting(null);

            if (item.CanSelect) { item.Focus(); return; }

            // containers (like the window-mode radio panel) hand focus to their checked radio, else the first selectable child
            var inner = item.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked)
                     ?? item.Controls.Cast<Control>().FirstOrDefault(c => c.CanSelect);
            inner?.Focus();
        }

        // ---------- lifecycle ----------

        // Every button and label is a window of its own and normally paints itself on the screen, one after another.
        // With this style Windows collects the panel and everything in it into one picture first, so nobody sees it being built.
        // It has to sit on the panels: on the form Windows ignores it.
        internal const int WS_EX_COMPOSITED = 0x02000000;

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_COMPOSITED;
                return cp;
            }
        }

        // Creates the windows of all controls while the panel is still hidden.
        // Otherwise it happens during the first Open, and a panel with many controls is seen half finished.
        public void CreateWindows() => CreateWindows(this);

        private static void CreateWindows(Control control)
        {
            _ = control.Handle; // asking for it creates it
            foreach (Control child in control.Controls) CreateWindows(child);
        }

        public NavigablePanel()
        {
            DoubleBuffered = true;
            BackgroundImageLayout = ImageLayout.Stretch;
            Loc.Changed += OnLanguageChanged;
        }

        private void OnLanguageChanged(object? s, EventArgs e) => ApplyLanguage();

        protected override void Dispose(bool disposing)
        {
            if (disposing) Loc.Changed -= OnLanguageChanged; // static event: unsubscribe or the panel leaks
            base.Dispose(disposing);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible) ClearBackdrop();
        }

        // ---------- backdrop ----------

        private void ShowBackdrop(Form host)
        {
            var shot = BackdropCapture.Create(host);
            BackgroundImage?.Dispose();
            BackgroundImage = shot; // Stretch layout scales it back up
        }

        private void ClearBackdrop()
        {
            BackgroundImage?.Dispose();
            BackgroundImage = null;
        }

        // ---------- hooking items ----------

        private void HookItem(Control item)
        {
            item.Enter += (s, e) =>
            {
                SetFocused(item);
                ScrollIntoView(item);
            };
            item.Leave += (s, e) =>
            {
                if (focusedItem == item) SetFocused(null);
                if (interactingItem == item) SetInteracting(null);
            };
            if (item is ComboBox combo)
                combo.DropDownClosed += (s, e) =>
                {
                    if (interactingItem == combo) SetInteracting(null); // closed by mouse or click-away
                };

            HookHover(item, item);
            HookFrame(item.Parent);
            item.Disposed += (s, e) => ForgetItem(item);
        }

        // Draw the focus frame on the item's parent, where the item's Bounds make sense
        private void HookFrame(Control? parent)
        {
            if (parent == null || !hookedParents.Add(parent)) return;
            parent.Paint += Parent_Paint;
            parent.Disposed += (s, e) => hookedParents.Remove(parent);
        }

        // a removed control must not stay referenced, focused or "pressed"
        private void ForgetItem(Control item)
        {
            hookedItems.Remove(item);
            if (focusedItem == item) focusedItem = null;
            if (interactingItem == item) interactingItem = null;
            if (pressedItem == item) pressedItem = null;
        }

        // bring the item into view if it sits inside a scrolling container
        private void ScrollIntoView(Control item)
        {
            for (Control? p = item.Parent; p != null && p != this; p = p.Parent)
                if (p is ScrollableControl { AutoScroll: true } sc) { sc.ScrollControlIntoView(item); break; }
        }

        // ---------- focus and interaction ----------

        private void SetFocused(Control? item)
        {
            Log($"focus -> {item?.Name} ({item?.GetType().Name})");
            if (item != null) QueueFocusClick();
            var old = focusedItem;
            focusedItem = item;
            old?.Parent?.Invalidate();
            item?.Parent?.Invalidate();
        }

        // "Interacting" = the user pressed Enter on the item: arrows now edit it instead of moving focus.
        private void SetInteracting(Control? item)
        {
            var old = interactingItem;
            interactingItem = item; // assigned first: closing a combo fires DropDownClosed, which calls back in here

            if (old is ComboBox oldCombo && oldCombo != item)
                oldCombo.DroppedDown = false;

            if (item is ComboBox combo)
            {
                comboStartIndex = combo.SelectedIndex;
                combo.DroppedDown = true;
            }

            focusedItem?.Parent?.Invalidate();
        }

        // Focus changes from one user action all happen inside the same event.
        // Queueing the click lets them share a single sound.
        private void QueueFocusClick()
        {
            if (!IsHandleCreated) return;

            long now = Environment.TickCount64;
            if (clickQueuedAt >= 0 && now - clickQueuedAt < 200) return; // one is already on its way

            clickQueuedAt = now;
            BeginInvoke(() =>
            {
                clickQueuedAt = -1;
                Audio.Play(AudioBus.Sfx, FocusSound, FocusSoundVolume);
            });
        }

        private void Parent_Paint(object? sender, PaintEventArgs e)
        {
            Log($"frame paint on {sender?.GetType().Name}, clip {e.ClipRectangle}");
            if (focusedItem == null || focusedItem.Parent != sender) return;

            bool inside = interactingItem == focusedItem;
            var rect = focusedItem.Bounds;
            rect.Inflate(3, 3);

            // Blue frame = focused, thick orange frame = "inside" the item (arrows change its value)
            using var pen = new Pen(inside ? Color.DarkOrange : SystemColors.Highlight, inside ? 3 : 2);
            e.Graphics.DrawRectangle(pen, rect);
        }

        // ---------- mouse ----------

        private void HookHover(Control control, Control item)
        {
            control.MouseMove += (s, e) => Hover(item);
            control.MouseDown += (s, e) => pressedItem = item;
            control.MouseLeave += (s, e) =>
            {
                // children also raise MouseLeave when the cursor moves between them, so check the real position
                if (pressedItem != null &&
                    !pressedItem.RectangleToScreen(pressedItem.ClientRectangle).Contains(Cursor.Position))
                    pressedItem = null;
            };
            foreach (Control child in control.Controls) HookHover(child, item);
        }

        private void Hover(Control item)
        {
            var pos = Cursor.Position;
            if (pos == lastMousePos) return; // only real movement, not events caused by layout or scrolling
            lastMousePos = pos;

            if (Control.MouseButtons != MouseButtons.None) return;
            if (!item.Enabled || !item.Visible) return;
            if (AnyComboOpen()) return;

            // the button that was just clicked is ignored until the cursor leaves it
            if (item == pressedItem) return;
            pressedItem = null; // hovering anything else ends the exemption

            if (HasFocus(item)) return; // already focused, no blip
            FocusItem(item);
        }

        private bool AnyComboOpen() =>
            groups.SelectMany(g => g).OfType<ComboBox>().Any(c => c.DroppedDown);

        // ---------- looking things up ----------

        // The deepest control that has focus inside a container, or null
        private static Control? DeepActiveControl(ContainerControl container)
        {
            Control? c = container.ActiveControl;
            while (c is ContainerControl cc && cc.ActiveControl != null) c = cc.ActiveControl;
            return c;
        }

        // an item "has focus" when it, or something inside it (a radio in a panel), does
        private bool HasFocus(Control item)
        {
            var focused = DeepActiveControl(this);
            return focused != null && (focused == item || item.Contains(focused));
        }

        private List<NavItem> VisibleItems() =>
            groups.SelectMany((g, gi) => g.Where(c => c.Enabled && c.Visible).Select(c => new NavItem(gi, c)))
                  .ToList();

        private Nav Snapshot()
        {
            var items = VisibleItems();
            var focused = DeepActiveControl(this);
            var index = -1;

            if (focused is not null) index = items.FindIndex(x => x.Control == focused || x.Control.Contains(focused));

            return new Nav(items, index);
        }

        private Control EntryItem(List<NavItem> items, int group)
        {
            if (entryChoosers.TryGetValue(group, out var chooser))
            {
                var preferred = chooser();
                if (preferred != null && items.Any(x => x.Group == group && x.Control == preferred))
                    return preferred; // only if it is currently enabled and visible
            }
            return items.First(x => x.Group == group).Control; // default: first item of the group
        }

        // ---------- keys ----------

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (EscapeCloses && keyData == Keys.Escape)
            {
                RaiseCloseRequested();
                return true;
            }

            var nav = Snapshot();
            Log($"key {keyData}, index {nav.Index}, items {nav.Items.Count}");
            if (nav.Index < 0) return RecoverFocus(keyData) || base.ProcessCmdKey(ref msg, keyData);

            switch (HandleKey(nav, keyData))
            {
                case KeyResult.Consumed: return true;
                case KeyResult.PassToControl: return false;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private KeyResult HandleKey(Nav nav, Keys key)
        {
            if (SpatialNavigation && interactingItem == null && IsArrow(key))
                return OnSpatialArrow(nav, key);

            switch (key)
            {
                case Keys.Enter: return OnEnter(nav);
                case Keys.Escape: return OnEscape(nav);
                case Keys.Tab:
                case Keys.Tab | Keys.Shift: return OnTab(nav, key);
                case Keys.Up:
                case Keys.Down: return OnUpDown(nav, key);
                case Keys.Left:
                case Keys.Right: return OnLeftRight(nav, key);
                default: return KeyResult.Ignored;
            }
        }

        private static bool IsArrow(Keys key) => key is Keys.Up or Keys.Down or Keys.Left or Keys.Right;

        // Focus is inside this panel but not on any of its items (the focused item got disabled, hidden or removed).
        // The first navigation key puts focus back instead of doing nothing. It never acts on the item it lands on,
        // so mashing Enter or Escape can't press a button the player didn't see.
        private bool RecoverFocus(Keys key)
        {
            bool navKey = IsArrow(key) || key is Keys.Tab or Keys.Enter or Keys.Escape || key == (Keys.Tab | Keys.Shift);
            if (!navKey || VisibleItems().Count == 0) return false;

            FocusFirst();
            return true;
        }

        private KeyResult OnSpatialArrow(Nav nav, Keys key)
        {
            var target = SpatialFinder.FindNeighbor(nav.Items.Select(x => x.Control), nav.Current.Control, key);
            if (target != null) FocusItem(target);
            return KeyResult.Consumed;
        }

        private KeyResult OnEnter(Nav nav)
        {
            switch (nav.Current.Control)
            {
                case Button button:
                    button.PerformClick();
                    break;
                case CheckBox checkBox: // nothing for arrows to adjust, so toggle instead of "entering"
                    checkBox.Checked = !checkBox.Checked;
                    break;
                default: // trackbar, combo, radio panel: enter it, or leave it if already inside
                    SetInteracting(interactingItem != null ? null : nav.Current.Control);
                    break;
            }
            return KeyResult.Consumed;
        }

        private KeyResult OnEscape(Nav nav)
        {
            if (interactingItem != null)
            {
                if (interactingItem is ComboBox combo) combo.SelectedIndex = comboStartIndex; // cancel the pick
                SetInteracting(null);
                return KeyResult.Consumed;
            }

            int lastGroup = nav.GroupIds()[^1];
            if (nav.Group == lastGroup) RaiseCloseRequested();
            else FocusItem(EntryItem(nav.Items, lastGroup));
            return KeyResult.Consumed;
        }

        private KeyResult OnTab(Nav nav, Keys key)
        {
            var ids = nav.GroupIds();
            int step = key.HasFlag(Keys.Shift) ? -1 : 1;
            int rawNext = (ids.IndexOf(nav.Group) + step);
            bool isOnEdge = (rawNext == ids.Count) || (rawNext == -1);
            if (isOnEdge) {
                var edgeArgs = new TabEdgeEventArgs(step);
                TabEdgeReached?.Invoke(this,edgeArgs);
                if(edgeArgs.Handled) return KeyResult.Consumed;
            }
            int next = (rawNext + ids.Count) % ids.Count;
            FocusItem(EntryItem(nav.Items, ids[next]));
            return KeyResult.Consumed;
        }

        private KeyResult OnUpDown(Nav nav, Keys key)
        {
            if (interactingItem != null) return KeyResult.PassToControl;

            int dir = key == Keys.Up ? -1 : 1;
            int group = nav.Group;

            // a row is one step: leave it entirely
            int target = (nav.Index + dir);
            if (nav.IsRow(group)) { target = (dir < 0) ? (nav.FirstIndexOf(group) - 1) : (nav.LastIndexOf(group) + 1); }

            if (target >= 0 && target < nav.Items.Count)
            {
                var t = nav.Items[target];

                if (t.Group == group)
                    FocusItem(t.Control);                       // same group: just move
                else if (dir > 0 || nav.IsRow(t.Group))
                    FocusItem(EntryItem(nav.Items, t.Group));   // going down, or into a row: group's entry rule
                else
                    FocusItem(t.Control);                       // going up into a list: its last item
            }
            return KeyResult.Consumed;
        }

        private KeyResult OnLeftRight(Nav nav, Keys key)
        {
            if (interactingItem != null) return KeyResult.PassToControl;

            // only rows move sideways; elsewhere the key is swallowed so it can't change values
            if (nav.IsRow(nav.Group))
            {
                int side = nav.Index + (key == Keys.Left ? -1 : 1);
                if (side >= 0 && side < nav.Items.Count && nav.Items[side].Group == nav.Group)
                    FocusItem(nav.Items[side].Control);
            }
            return KeyResult.Consumed;
        }

        // ---------- debugging ----------

        [Conditional("DEBUG")]
        private static void Log(string message) => Debug.WriteLine($"[nav] {message}");
    }
}