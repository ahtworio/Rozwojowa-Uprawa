using System.ComponentModel;
using System.Diagnostics;
using Rozwojowa_Uprawa.src.Framework;
//NOTE: This panel will be redone

/*Currently missing parts to the about panel:
 * Author Info
 * technologies used
 * how the game came to be
 * credits both to me as the dev
 * and to people whose work i've used to make this game
 * as well as shoutouts and thank yous
 * with the line to the player themselves at the end 
 */
namespace Rozwojowa_Uprawa
{
    public class AboutPanel : NavigablePanel
    {
        private sealed record LinkItem(string LocKey, string Url);

        // add or remove links here, the rest builds itself
        private static readonly LinkItem[] Links =
        {
            new("about.links.itch",   "https://your-name.itch.io/rozwojowa-uprawa"),
            new("about.links.github", "https://github.com/ahtworio/Rozwojowa-Uprawa"),
        };

        private readonly Label label_Title = new();
        private readonly Label label_Description = new();
        private readonly Label label_Version = new();
        private readonly Button button_Return = new();
        private readonly List<(Button Button, LinkItem Link)> linkButtons = new();

        public AboutPanel()
        {
            Width = 340;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(16)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // title
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // version
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // description (takes the spare space)
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // links
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // return

            label_Title.AutoSize = true;
            label_Title.Font = new Font(Font.FontFamily, 18f, FontStyle.Bold);
            label_Title.Margin = new Padding(6, 6, 6, 2);

            label_Version.AutoSize = true;
            label_Version.ForeColor = SystemColors.GrayText;
            label_Version.Margin = new Padding(6, 0, 6, 12);

            label_Description.Dock = DockStyle.Fill;
            label_Description.Margin = new Padding(6);

            var linksTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1
            };
            linksTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            linksTable.RowCount = Links.Length;

            for (int i = 0; i < Links.Length; i++)
            {
                var link = Links[i];
                var b = new Button
                {
                    Dock = DockStyle.Fill,
                    Height = 40,
                    MinimumSize = new Size(0, 40),
                    Margin = new Padding(6),
                    Tag = link.Url
                };
                b.Click += LinkButton_Click;
                linkButtons.Add((b, link));
                linksTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                linksTable.Controls.Add(b, 0, i);   // explicit row = same order as the Links array
            }

            button_Return.Dock = DockStyle.Fill;
            button_Return.Height = 44;
            button_Return.MinimumSize = new Size(0, 44);
            button_Return.Margin = new Padding(6, 12, 6, 6);
            button_Return.Click += (s, e) => RaiseCloseRequested();

            root.Controls.Add(label_Title, 0, 0);
            root.Controls.Add(label_Version, 0, 1);
            root.Controls.Add(label_Description, 0, 2);
            root.Controls.Add(linksTable, 0, 3);
            root.Controls.Add(button_Return, 0, 4);
            Controls.Add(root);

            SetGroups(
                linkButtons.Select(x => (Control)x.Button).ToArray(), // group 0: links, one list
                [button_Return]  //this shit was proposed to me by the IDE... what how does it work?? // last group: Return
            );
            ApplyLanguage();
        }

        protected override void ApplyLanguage()
        {
            label_Title.Text = Loc.Get("about.title");
            label_Version.Text = Loc.Format("about.version", Application.ProductVersion.Split('+')[0]);
            label_Description.Text = Loc.Get("about.description");
            foreach (var (button, link) in linkButtons)
                button.Text = Loc.Get(link.LocKey);
            button_Return.Text = Loc.Get("about.buttons.return");
        }

        private void LinkButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: string url }) return;
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
            {
                Debug.WriteLine($"Could not open {url}: {ex.Message}");
            }
        }
    }
}