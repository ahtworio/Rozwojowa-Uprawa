using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // Base for the screens the player works in: a column of buttons on the left, a status line on top, content next to it.
    // Built in code, there is no designer file.
    public abstract class GameplayPanel : NavigablePanel
    {
        private const int Edge = 16;
        private const int ButtonWidth = 190;
        private const int ButtonHeight = 34;
        private const int ButtonGap = 6;
        private const int StatusHeight = 40;

        public event EventHandler? YardRequested;
        public event EventHandler? PlayerActed; // the clock may have moved, or a step of the tutorial may be done

        private readonly List<Button> menu = new(); // from top to bottom, without Back
        private readonly HashSet<Button> hiddenButtons = new();
        private readonly Button button_Back = new() { Name = "button_Back", BackColor = SystemColors.Control };
        private readonly Label label_Status = new() { TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12F) };

        protected GameplayPanel()
        {
            EscapeCloses = true; // closing a game screen means pausing
            button_Back.Click += (s, e) => YardRequested?.Invoke(this, EventArgs.Empty);
            Controls.Add(button_Back);
            Controls.Add(label_Status);
        }

        protected void SetStatus(string text) => label_Status.Text = text;

        protected void RaisePlayerActed() => PlayerActed?.Invoke(this, EventArgs.Empty);

        // ---------- the button column ----------

        protected Button AddMenuButton(string name, Action onClick)
        {
            var button = new Button { Name = name, BackColor = SystemColors.Control }; // a set color, or it takes the panel's
            button.Click += (s, e) => onClick();
            menu.Add(button);
            Controls.Add(button);
            return button;
        }

        // Call once, after all buttons and content are added. Tab goes: menu, content, Back.
        protected void SetContent(params Control[] content) => SetGroups(menu.ToArray(), content, [button_Back]);

        protected void ShowMenuButton(Button button, bool show)
        {
            // Visible can't be read back: it is false for every child while the panel itself is hidden
            if (show) hiddenButtons.Remove(button);
            else hiddenButtons.Add(button);
            button.Visible = show;
        }

        // Only the tutorial locks buttons. A hidden one keeps its place, so nothing moves around when it appears.
        protected void LockMenuButton(Button button, ButtonLock state)
        {
            button.Visible = state != ButtonLock.Hidden && !hiddenButtons.Contains(button);
            button.Enabled = state == ButtonLock.Open;
        }

        protected void LockBack(ButtonLock state) => LockMenuButton(button_Back, state);

        protected static void Mark(Button button, bool chosen)
        {
            button.BackColor = chosen ? Color.Khaki : SystemColors.Control;
        }

        public abstract void RefreshAll();

        // ---------- layout ----------

        // hudWidth: the strip on the right that the HUD covers
        public void PlaceContents(int hudWidth)
        {
            int y = Edge;
            foreach (var button in menu)
            {
                if (hiddenButtons.Contains(button)) continue;
                button.SetBounds(Edge, y, ButtonWidth, ButtonHeight);
                y += ButtonHeight + ButtonGap;
            }
            button_Back.SetBounds(Edge, Height - Edge - ButtonHeight, ButtonWidth, ButtonHeight);

            int left = Edge + ButtonWidth + Edge;
            int width = Width - left - hudWidth - Edge;
            label_Status.SetBounds(left, Edge / 2, width, StatusHeight);
            PlaceContent(new Rectangle(left, StatusHeight + Edge, width, Height - StatusHeight - 2 * Edge));
        }

        protected abstract void PlaceContent(Rectangle area);

        protected override void ApplyLanguage()
        {
            button_Back.Text = Loc.Get("location.back");
        }
    }
}
