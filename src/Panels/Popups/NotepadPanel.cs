using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels
{
    // The notepad: one page for the soil and one per plant, and the more the player studied it, the more is written there.
    // Built in code, there is no designer file.
    public class NotepadPanel : NavigablePanel
    {
        private const int BoxWidth = 540;
        private const int BoxHeight = 480;
        private const int Edge = 16;
        private const int RowHeight = 34;
        private const int TabWidth = 120;
        private const int TabGap = 8;

        private readonly Panel panel_Box = new() { Size = new Size(BoxWidth, BoxHeight), BackColor = Color.FromArgb(250, 246, 232) };
        private readonly Label label_Page = new() { Font = new Font("Segoe UI", 11F) };
        private readonly Button button_Close = new() { Name = "button_Close", BackColor = SystemColors.Control };
        private readonly List<(string Topic, Button Button)> tabs = new();

        private GameState? state;
        private string openTopic = GameState.SoilTopic;

        public NotepadPanel()
        {
            UseBackdrop = true;

            foreach (string topic in GameState.Topics)
            {
                var button = new Button { Name = $"button_Tab_{topic}" };
                button.Click += (s, e) => TurnTo(topic);
                tabs.Add((topic, button));
                panel_Box.Controls.Add(button);
            }
            label_Page.SetBounds(Edge, Edge + RowHeight + Edge, BoxWidth - 2 * Edge, BoxHeight - 2 * RowHeight - 4 * Edge);
            button_Close.SetBounds(Edge, BoxHeight - Edge - RowHeight, BoxWidth - 2 * Edge, RowHeight);
            button_Close.Click += (s, e) => RaiseCloseRequested();
            panel_Box.Controls.Add(label_Page);
            panel_Box.Controls.Add(button_Close);
            Controls.Add(panel_Box);

            SetGroups(tabs.Select(tab => (Control)tab.Button).ToArray(), [button_Close]);
            ApplyLanguage();
        }

        // Opens on the page the player read last, if the plant is still around. In the tutorial always on the radish.
        public void Bind(GameState state)
        {
            this.state = state;
            int x = Edge;
            foreach (var (topic, button) in tabs)
            {
                bool known = state.IsKnown(topic);
                button.Visible = known;
                if (!known) continue;
                button.SetBounds(x, Edge, TabWidth, RowHeight);
                x += TabWidth + TabGap;
            }
            if (state.IsTutorial) openTopic = "radish"; // the page the tutorial asks for
            else if (!state.IsKnown(openTopic)) openTopic = GameState.SoilTopic;
            TurnTo(openTopic);
        }

        private void TurnTo(string topic)
        {
            openTopic = topic;
            foreach (var (tabTopic, button) in tabs) button.BackColor = tabTopic == topic ? Color.Khaki : SystemColors.Control;
            if (state != null) label_Page.Text = NotepadText.Describe(state, topic);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (panel_Box != null) panel_Box.Location = new Point((Width - BoxWidth) / 2, (Height - BoxHeight) / 2);
        }

        protected override void ApplyLanguage()
        {
            foreach (var (topic, button) in tabs) button.Text = NotepadText.NameOf(topic);
            button_Close.Text = Loc.Get("notepad.close");
            TurnTo(openTopic);
        }
    }
}
