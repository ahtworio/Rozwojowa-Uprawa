#if DEBUG
using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    // Debug builds only: buttons for tests and cheats. F9 toggles it (see Form1.Dev.cs).
    // English only, no Loc keys: it never ships.
    public class DevPanel : NavigablePanel
    {
        private readonly FlowLayoutPanel list = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };

        public DevPanel()
        {
            Width = 260;
            BackColor = Color.FromArgb(120, 120, 120);
            Controls.Add(list);
        }

        public void AddButton(string text, Action onClick)
        {
            var button = new Button { Text = text, Width = Width - 30, Height = 32 };
            button.Click += (s, e) => onClick();
            list.Controls.Add(button);
            SetGroups(list.Controls.Cast<Control>().ToArray()); // all buttons, one group; safe to call again
        }
    }
}
#endif
