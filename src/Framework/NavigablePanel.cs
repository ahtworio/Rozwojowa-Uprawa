using System.ComponentModel;

namespace Rozwojowa_Uprawa.src.Framework
{
    // One Tab stop: its buttons, plus which one gets focus when Tab arrives
    public sealed record NavSection(Control[] Items, Func<Control?>? Entry = null);
    public class NavigablePanel : UserControl
    {
        private readonly List<List<Control>> groups = new();
        private readonly HashSet<Control> hookedParents = new();
        private readonly HashSet<Control> hookedItems = new();
        private readonly Dictionary<int, Func<Control?>> entryChoosers = new();
        private Control? previousFocus;
        private Control? focusedItem;     // item that currently has focus (drawn with a frame)
        private Control? interactingItem; // item the user has "entered" with Enter
        private Point lastMousePos = new(int.MinValue, int.MinValue);
        private static Control? pressedItem; // static: the press happens in one panel, the stray hover in another
        private int comboStartIndex;
        private static long clickQueuedAt = -1; // static: the stray focus can land in another panel

        public event EventHandler? CloseRequested;

        // Default for this panel. Shows up in the designer's property grid.
        [DefaultValue(false)]
        public bool UseBackdrop { get; set; }
        // Opt-in: arrow keys jump to the nearest item in that direction (by screen position)
        // instead of walking the groups in order. For panels laid out as columns or cards.
        protected bool SpatialNavigation { get; set; }

        public NavigablePanel()
        {
            DoubleBuffered = true;
            BackgroundImageLayout = ImageLayout.Stretch;
            Loc.Changed += OnLanguageChanged;
        }

        protected virtual void ApplyLanguage() { }
        private void OnLanguageChanged(object? s, EventArgs e) => ApplyLanguage();

        protected override void Dispose(bool disposing)
        {
            if (disposing) Loc.Changed -= OnLanguageChanged; // static event: unsubscribe or the panel leaks
            base.Dispose(disposing);
        }

        // backdrop: null = use the panel's UseBackdrop, true/false = force it for this call
        public void Open(Form host, bool? backdrop = null)
        {
            if (!Visible)
            {
                previousFocus = GetLeaf(host);                 // remember where the user was
                if (backdrop ?? UseBackdrop) CaptureBackdrop(host); // must happen before Visible = true
                Visible = true;
            }
            BringToFront();
            FocusFirst();
        }

        // Hides the panel and returns focus to where it was before Open
        public void Dismiss()
        {
            Visible = false;
            if (previousFocus is { IsDisposed: false, CanFocus: true }) previousFocus.Focus();
            previousFocus = null;
        }

        private static Control? GetLeaf(ContainerControl container)
        {
            Control? c = container;
            while (c is ContainerControl cc && cc.ActiveControl != null) c = cc.ActiveControl;
            return c == container ? null : c;
        }

        private void CaptureBackdrop(Form host)
        {
            var size = host.ClientSize;

            // full-size capture is temporary, scaled copy is what we keep
            using var full = new Bitmap(size.Width, size.Height);
            using (var g = Graphics.FromImage(full))
                g.CopyFromScreen(host.PointToScreen(Point.Empty), Point.Empty, size);

            var small = new Bitmap(size.Width / 2, size.Height / 2);
            using (var g = Graphics.FromImage(small))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                g.DrawImage(full, 0, 0, small.Width, small.Height);

                using var shade = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
                g.FillRectangle(shade, 0, 0, small.Width, small.Height);
            }

            BackgroundImage?.Dispose();
            BackgroundImage = small; // Stretch layout scales it back up
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible)
            {
                BackgroundImage?.Dispose();
                BackgroundImage = null;
            }
        }

        // Safe to call again after the items changed: items that already have handlers are skipped.
        protected void SetGroups(params Control[][] newGroups)
        {
            groups.Clear();
            foreach (var g in newGroups) groups.Add(g.ToList());

            foreach (var item in groups.SelectMany(g => g))
            {
                if (hookedItems.Add(item)) HookItem(item);
            }
        }

        private void HookItem(Control item)
        {
            item.Enter += (s, e) =>
            {
                SetFocused(item);
                // bring it into view if it sits inside a scrolling container
                for (Control? p = item.Parent; p != null && p != this; p = p.Parent)
                    if (p is ScrollableControl { AutoScroll: true } sc) { sc.ScrollControlIntoView(item); break; }
            };
            item.Leave += (s, e) =>
            {
                if (focusedItem == item) SetFocused(null);
                if (interactingItem == item) SetInteracting(null);
            };
            HookHover(item, item);
            if (item is ComboBox combo)
                combo.DropDownClosed += (s, e) =>
                {
                    if (interactingItem == combo) SetInteracting(null);
                };

            // Draw the frame on the item's parent, where the item's Bounds make sense
            var parent = item.Parent;
            if (parent != null && hookedParents.Add(parent))
            {
                parent.Paint += Parent_Paint;
                parent.Disposed += (s, e) => hookedParents.Remove(parent);
            }

            item.Disposed += (s, e) => ForgetItem(item);
        }

        // a removed control must not stay referenced, focused or "pressed"
        private void ForgetItem(Control item)
        {
            hookedItems.Remove(item);
            if (focusedItem == item) focusedItem = null;
            if (interactingItem == item) interactingItem = null;
            if (pressedItem == item) pressedItem = null;
        }

        // Optional: decides which item of a group gets focus when the user arrives from outside it
        protected void SetGroupEntry(int groupIndex, Func<Control?> chooser) => entryChoosers[groupIndex] = chooser;

        protected void RaiseCloseRequested() => CloseRequested?.Invoke(this, EventArgs.Empty);

        public void FocusFirst()
        {
            var items = Flatten();
            if (items.Count > 0) FocusItem(EntryItem(items, items[0].Group));
        }

        // ---------- visible focus ----------

        private void SetFocused(Control? item)
        {
            System.Diagnostics.Debug.WriteLine($"focus -> {item?.Name} ({item?.GetType().Name})");
            if (item != null) QueueFocusClick();
            var old = focusedItem;
            focusedItem = item;
            old?.Parent?.Invalidate();
            item?.Parent?.Invalidate();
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
                Audio.Play(AudioBus.Sfx, "sfx/click.opus", 0.2f);
            });
        }
        private void SetInteracting(Control? item)
        {
            var old = interactingItem;
            interactingItem = item;
            
            if (old is ComboBox oldCombo && oldCombo != item)
            {
                oldCombo.DroppedDown = false;
            }

            if (item is ComboBox combo)
            {
                comboStartIndex = combo.SelectedIndex;
                combo.DroppedDown = true;
            }

            focusedItem?.Parent?.Invalidate();
        }

        private void Parent_Paint(object? sender, PaintEventArgs e)
        {
            if (focusedItem == null || focusedItem.Parent != sender) return;

            bool inside = interactingItem == focusedItem;
            var rect = focusedItem.Bounds;
            rect.Inflate(3, 3);

            // Blue frame = focused, thick orange frame = "inside" the item (arrows change its value)
            using var pen = new Pen(inside ? Color.DarkOrange : SystemColors.Highlight, inside ? 3 : 2);
            e.Graphics.DrawRectangle(pen, rect);
        }

        // ---------- helpers ----------

        private const int NotLinedUpPenalty = 10000; // any lined-up item beats any item that isn't

        private static Point Center(Rectangle r) => new(r.Left + r.Width / 2, r.Top + r.Height / 2);

        // Nearest item in the pressed direction.
        //  - Items lined up with the current one win (same row for left/right, same column for up/down).
        //  - If nothing is lined up, the nearest item by position is used instead.
        private static Control? FindNeighbor(List<(int Group, Control Item)> items, Control from, Keys key)
        {
            bool vertical = key is Keys.Up or Keys.Down;
            int sign = key is Keys.Down or Keys.Right ? 1 : -1;
            var a = from.RectangleToScreen(from.ClientRectangle);

            Control? best = null;
            int bestScore = int.MaxValue;
            int bestAcross = int.MaxValue;

            foreach (var (_, item) in items)
            {
                if (item == from) continue;
                var b = item.RectangleToScreen(item.ClientRectangle);

                // along = distance in the pressed direction, across = how far off to the side
                int along, across;
                if (vertical)
                {
                    along = Center(b).Y - Center(a).Y;
                    across = Math.Abs(Center(b).X - Center(a).X);
                }
                else
                {
                    along = Center(b).X - Center(a).X;
                    across = Math.Abs(Center(b).Y - Center(a).Y);
                }
                along *= sign;
                if (along <= 0) continue; // not in that direction

                bool sameColumn = a.Left < b.Right && b.Left < a.Right;
                bool sameRow = a.Top < b.Bottom && b.Top < a.Bottom;
                bool lined = vertical ? sameColumn : sameRow;

                // an item above or below us belongs to up/down, never to left/right
                if (!vertical && sameColumn) continue;

                int score;
                if (lined) score = along;
                else if (vertical) score = NotLinedUpPenalty + along + across;
                else score = NotLinedUpPenalty + along * 3 + across; // weigh distance more, so the next card beats the one after it

                // on a tie, the item closer sideways wins (otherwise the first in the list would)
                if (score < bestScore || (score == bestScore && across < bestAcross))
                {
                    bestScore = score;
                    bestAcross = across;
                    best = item;
                }
            }
            return best;
        }

        private List<(int Group, Control Item)> Flatten() =>
            groups.SelectMany((g, gi) => g.Where(c => c.Enabled && c.Visible).Select(c => (gi, c)))
                  .ToList();

        private Control EntryItem(List<(int Group, Control Item)> items, int group)
        {
            if (entryChoosers.TryGetValue(group, out var chooser))
            {
                var preferred = chooser();
                if (preferred != null && items.Any(x => x.Group == group && x.Item == preferred))
                    return preferred; // only if it is currently enabled and visible
            }
            return items.First(x => x.Group == group).Item; // default: first item of the group
        }

        // A group is a "row" when its items sit side by side (same Top)
        private static bool IsRow(List<(int Group, Control Item)> items, int group)
        {
            var g = items.Where(x => x.Group == group).ToList();
            return g.Count > 1 && g.All(x => x.Item.Top == g[0].Item.Top);
        }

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
            if (pos == lastMousePos) return;
            lastMousePos = pos;

            if (Control.MouseButtons != MouseButtons.None) return;
            if (!item.Enabled || !item.Visible) return;
            if (groups.SelectMany(g => g).OfType<ComboBox>().Any(c => c.DroppedDown)) return;

            // the button that was just clicked is ignored until the cursor leaves it
            if (item == pressedItem) return;
            pressedItem = null; // hovering anything else ends the exemption

            var items = Flatten();
            int i = CurrentIndex(items);
            if (i >= 0 && items[i].Item == item) return; // already focused, no blip

            FocusItem(item);
        }

        private Control? GetFocusedControl()
        {
            Control? c = ActiveControl;
            while (c is ContainerControl cc && cc.ActiveControl != null) c = cc.ActiveControl;
            return c;
        }

        private int CurrentIndex(List<(int Group, Control Item)> items)
        {
            var focused = GetFocusedControl();
            if (focused == null) return -1;
            return items.FindIndex(x => x.Item == focused || x.Item.Contains(focused));
        }

        protected void FocusItem(Control item)
        {
            SetInteracting(null);

            if (item.CanSelect) { item.Focus(); return; }

            var inner = item.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked)
                     ?? item.Controls.Cast<Control>().FirstOrDefault(c => c.CanSelect);
            inner?.Focus();
        }

        // ---------- key handling ----------

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            var items = Flatten();
            int i = CurrentIndex(items);
            System.Diagnostics.Debug.WriteLine($"key {keyData}, index {i}, items {items.Count}");
            if (i < 0) return base.ProcessCmdKey(ref msg, keyData);

            var current = items[i].Item;
            int group = items[i].Group;
            bool interacting = interactingItem != null;
            var groupIds = items.Select(x => x.Group).Distinct().ToList();
            if (SpatialNavigation && !interacting && keyData is (Keys.Up or Keys.Down or Keys.Left or Keys.Right))
            {
                var target = FindNeighbor(items, current, keyData);
                if (target != null) FocusItem(target);
                return true;
            }
            switch (keyData)
            {
                case Keys.Enter:
                    if (current is Button button) { button.PerformClick(); return true; }
                    if (current is CheckBox cb) { cb.Checked = !cb.Checked; return true; }

                    SetInteracting(interacting ? null : current);
                    return true;

                case Keys.Escape:
                    if (interacting) {
                        if (interactingItem is ComboBox c) c.SelectedIndex = comboStartIndex;
                        SetInteracting(null); 
                        return true; 
                    }

                    int lastGroup = groupIds[^1];
                    if (group == lastGroup) RaiseCloseRequested();
                    else FocusItem(EntryItem(items, lastGroup));
                    return true;

                case Keys.Tab:
                case Keys.Tab | Keys.Shift:
                    {
                        int step = keyData.HasFlag(Keys.Shift) ? -1 : 1;
                        int next = (groupIds.IndexOf(group) + step + groupIds.Count) % groupIds.Count;
                        FocusItem(EntryItem(items, groupIds[next]));
                        return true;
                    }

                case Keys.Up:
                case Keys.Down:
                    {
                        if (interacting) return false;
                        int dir = keyData == Keys.Up ? -1 : 1;

                        int target;
                        if (IsRow(items, group))
                        {
                            // a row is one step: leave it entirely
                            int first = items.FindIndex(x => x.Group == group);
                            int last = items.FindLastIndex(x => x.Group == group);
                            target = dir < 0 ? first - 1 : last + 1;
                        }
                        else target = i + dir;

                        if (target >= 0 && target < items.Count)
                        {
                            var t = items[target];

                            if (t.Group == group)
                                FocusItem(t.Item);                          // same group: just move
                            else if (dir > 0 || IsRow(items, t.Group))
                                FocusItem(EntryItem(items, t.Group));       // going down, or into a row: group's entry rule
                            else
                                FocusItem(t.Item);                          // going up into a list: its last item
                        }
                        return true;
                    }

                case Keys.Left:
                case Keys.Right:
                    {
                        if (interacting) return false;

                        // only rows move sideways; elsewhere the key is swallowed so it can't change values
                        if (IsRow(items, group))
                        {
                            int side = i + (keyData == Keys.Left ? -1 : 1);
                            if (side >= 0 && side < items.Count && items[side].Group == group)
                                FocusItem(items[side].Item);
                        }
                        return true;
                    }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
