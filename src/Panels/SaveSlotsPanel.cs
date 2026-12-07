using Rozwojowa_Uprawa.src.Framework;
/*This File doesn't need a Designer as it it lays down three GameSlotCards and a return button
 * most of this is just math so it's easier this way
 */
namespace Rozwojowa_Uprawa.src.Panels
{
    // The full-screen slot picker: three cards side by side plus a Return button
    public class SaveSlotsPanel : NavigablePanel
    {
        private const int CardGap = 30;

        private readonly GameSlotCard[] cards = new GameSlotCard[SaveManager.SlotCount];
        private readonly Button button_Return = new();

        // game logic is the form's job, so these are just forwarded
        public event EventHandler<int>? StartNewGameRequested;
        public event EventHandler<int>? DeleteSlotRequested;
        public event EventHandler<SaveEntry>? ContinueRequested;
        public event EventHandler<SaveEntry>? LoadEntryRequested;

        public SaveSlotsPanel()
        {
            for (int i = 0; i < cards.Length; i++)
            {
                var card = new GameSlotCard();
                card.StartNewGameRequested += (s, slot) => StartNewGameRequested?.Invoke(this, slot);
                card.DeleteSlotRequested += (s, slot) => DeleteSlotRequested?.Invoke(this, slot);
                card.ContinueRequested += (s, entry) => ContinueRequested?.Invoke(this, entry);
                card.LoadEntryRequested += (s, entry) => LoadEntryRequested?.Invoke(this, entry);
                // deleting one entry needs nothing from the form, so the panel handles it
                card.DeleteEntryRequested += (s, entry) =>
                {
                    int rowIndex = card.FocusedRowIndex();      // before the rows are destroyed
                    SaveManager.Delete(entry);
                    card.Reload();                              // rebuilds the rows and, through the event, the groups
                    FocusItem(card.ItemAfterDelete(rowIndex));
                };
                card.ViewChanged += (s, e) => { if (Visible) FocusItem(card.DefaultItem); };
                card.NavItemsChanged += (s, e) => RebuildGroups();
                cards[i] = card;
                Controls.Add(card);
            }

            button_Return.Size = new Size(146, 40);
            button_Return.Click += (s, e) => RaiseCloseRequested();
            Controls.Add(button_Return);

            SpatialNavigation = true;

            // one group per card, Return last (Tab cycles the groups, Esc goes to the last one)
            RebuildGroups();
            ApplyLanguage();
        }

        // Call before Open, so the cards always show what is on disk
        public void Setup()
        {
            for (int i = 0; i < cards.Length; i++)
                cards[i].Bind(i + 1);
        }

        public void ReloadAll()
        {
            foreach (var card in cards) card.Reload();
        }

        protected override void ApplyLanguage()
        {
            button_Return.Text = Loc.Get("slots.buttons.return");
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutContents();
        }

        private void RebuildGroups()
        {
            var sections = cards.SelectMany(c => c.Sections).ToList();

            // one group per section, Return last (Tab cycles the groups, Esc goes to the last one)
            SetGroups(sections.Select(s => s.Items)
                              .Append(new Control[] { button_Return })
                              .ToArray());

            for (int i = 0; i < sections.Count; i++)
                SetGroupEntry(i, sections[i].Entry ?? (() => null));
        }

        // cards centered as one group, Return in the bottom-left corner
        private void LayoutContents()
        {
            if (cards[0] == null) return; // resize can fire before the constructor finished

            int cardWidth = cards[0].Width;
            int total = cards.Length * cardWidth + (cards.Length - 1) * CardGap;
            int left = (Width - total) / 2;
            int top = (Height - cards[0].Height) / 2;

            for (int i = 0; i < cards.Length; i++)
                cards[i].Location = new Point(left + i * (cardWidth + CardGap), top);

            button_Return.Location = new Point(20, Height - button_Return.Height - 20);
        }
    }
}