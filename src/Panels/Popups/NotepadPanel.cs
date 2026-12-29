using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels
{
    // The notepad: an open book with bookmarks, drawn after the author's design. NotepadText writes it, BookPainter draws it.
    // Built in code, there is no designer file.
    public class NotepadPanel : NavigablePanel
    {
        private const int DesignHeight = 1080;       // the window height the book was drawn for
        private const double SmallestScale = 0.65;   // any smaller and the text can't be read, so then the book fills the window instead
        private const int TagRight = 1231, TagTop = 66, TagStep = 70; // sizes as in the design, see BookPainter
        private const int CloseTagTop = 660; // above the arrow, or it covers it when it slides out
        private static readonly Size TagSize = new(74, 62);
        private static readonly Rectangle BackArrow = new(46, 736, 134, 55), ForwardArrow = new(1014, 736, 134, 55);

        private readonly Dictionary<NotepadSection, BookTag> tags = new()
        {
            [NotepadSection.Garden] = new BookTag(Color.FromArgb(195, 66, 50)),
            [NotepadSection.Tools] = new BookTag(Color.FromArgb(211, 191, 74)),
            [NotepadSection.Plants] = new BookTag(Color.FromArgb(110, 173, 66)),
            [NotepadSection.Market] = new BookTag(Color.FromArgb(59, 135, 176)),
        };
        private readonly BookTag closeTag = new(Color.FromArgb(120, 120, 120), "×") { Name = "tag_Close" };
        private readonly BookArrow button_Back = new(forward: false) { Name = "button_Back" };
        private readonly BookArrow button_Forward = new(forward: true) { Name = "button_Forward" };

        private GameState? state;
        private List<Spread> spreads = new();
        private int open; // which spread
        private BookPainter painter = new(1);
        private Rectangle book;

        public NotepadPanel()
        {
            UseBackdrop = true;
            EscapeCloses = true;

            foreach (var (section, tag) in tags)
            {
                tag.Name = $"tag_{section}";
                tag.Click += (s, e) => TurnTo(spreads.FindIndex(spread => spread.Section == section));
            }
            foreach (var tag in AllTags)
            {
                tag.GotFocus += (s, e) => PlaceTags(); // the one in focus shows its name
                tag.LostFocus += (s, e) => PlaceTags();
                Controls.Add(tag);
            }
            closeTag.Click += (s, e) => RaiseCloseRequested();
            button_Back.Click += (s, e) => TurnTo(open - 1);
            button_Forward.Click += (s, e) => TurnTo(open + 1);
            Controls.Add(button_Back);
            Controls.Add(button_Forward);

            SetGroups([.. AllTags]);
            SetGroupEntry(0, () => spreads.Count > 0 ? tags[spreads[open].Section] : null);
            ApplyLanguage();
        }

        private IEnumerable<BookTag> AllTags => [.. tags.Values, closeTag];

        protected override void Dispose(bool disposing)
        {
            if (disposing) painter.Dispose();
            base.Dispose(disposing);
        }

        // Opens where the player stopped reading. In the tutorial always on the radish.
        public void Bind(GameState state)
        {
            this.state = state;
            WriteBook(state.IsTutorial ? "radish" : null);
        }

        // page: null = stay on the same one, if it is still in the book
        private void WriteBook(string? page = null)
        {
            if (state == null) return;
            page ??= spreads.Count > 0 ? spreads[open].Id : "";
            spreads = NotepadText.Write(state);
            foreach (var (section, tag) in tags) tag.Visible = spreads.Any(spread => spread.Section == section);
            TurnTo(Math.Max(0, spreads.FindIndex(spread => spread.Id == page)));
        }

        private void TurnTo(int spread)
        {
            if (spread < 0 || spread >= spreads.Count) return;
            open = spread;

            // the focus goes along with the pages
            var tag = tags[spreads[open].Section];
            if (!tag.Focused && tags.Values.Any(other => other.Focused)) FocusItem(tag);

            button_Back.Visible = open > 0;
            button_Forward.Visible = open < spreads.Count - 1;
            PlaceTags();
            Invalidate();
        }

        // Left and right turn the pages, up and down go through the bookmarks
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData is not (Keys.Left or Keys.Right)) return base.ProcessCmdKey(ref msg, keyData);
            TurnTo(keyData == Keys.Left ? open - 1 : open + 1);
            return true;
        }

        // A click beside the book closes it
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (!book.Contains(e.Location)) RaiseCloseRequested();
        }

        // ---------- layout and drawing ----------

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width == 0 || Height == 0) return; // minimized

            double wanted = Math.Max((double)Height / DesignHeight, SmallestScale);
            double fits = Math.Min(0.96 * Width / TagRight, 0.96 * Height / BookPainter.DesignSize.Height);
            double scale = Math.Min(wanted, fits);
            painter.Dispose();
            painter = new BookPainter(scale);

            var size = new Size((int)(BookPainter.DesignSize.Width * scale), (int)(BookPainter.DesignSize.Height * scale));
            int allWidth = (int)(TagRight * scale); // the bookmarks stick out on the right
            book = new Rectangle((Width - allWidth) / 2, (Height - size.Height) / 2, size.Width, size.Height);

            button_Back.Bounds = OnBook(BackArrow);
            button_Forward.Bounds = OnBook(ForwardArrow);
            PlaceTags();
        }

        private double BookScale => (double)book.Width / BookPainter.DesignSize.Width;
        private Rectangle OnBook(Rectangle design) => new(
            book.X + (int)(design.X * BookScale), book.Y + (int)(design.Y * BookScale),
            (int)(design.Width * BookScale), (int)(design.Height * BookScale));

        private void PlaceTags()
        {
            if (book.Width == 0) return;
            int top = TagTop;
            foreach (var (section, tag) in tags)
            {
                bool isOpen = spreads.Count > 0 && spreads[open].Section == section;
                PlaceTag(tag, top, isOpen);
                top += TagStep;
            }
            PlaceTag(closeTag, CloseTagTop, false);
        }

        private void PlaceTag(BookTag tag, int top, bool isOpen)
        {
            var place = OnBook(new Rectangle(TagRight - TagSize.Width, top, TagSize.Width, TagSize.Height));
            tag.Place(place.Right, place.Top, place.Size, isOpen || tag.Focused);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (spreads.Count > 0) painter.Draw(e.Graphics, book.Location, spreads[open]);
            base.OnPaint(e); // last, because it draws the frame around the item in focus
        }

        protected override void ApplyLanguage()
        {
            foreach (var (section, tag) in tags) tag.Text = Loc.Get($"notepad.section.{section}");
            closeTag.Text = Loc.Get("notepad.close");
            WriteBook();
        }
    }
}
