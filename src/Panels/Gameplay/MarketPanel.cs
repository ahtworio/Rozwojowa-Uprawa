using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // The market: pick a stall, pick what you want, click produce onto the table until it covers the price, trade.
    public class MarketPanel : GameplayPanel
    {
        private const int RowHeight = 34;
        private const int RowGap = 6;
        private const int ColumnGap = 16;

        private readonly List<(Stall Stall, Button Button)> stallButtons = new();
        private readonly List<Button> itemButtons = new(); // one per offer, the last visible one is the gift
        private readonly List<(string Plant, string Group, Button Button)> goods = new();
        private readonly Label label_Wanted = MakeLabel(), label_Goods = MakeLabel(), label_Table = MakeLabel(), label_Goodwill = MakeLabel();
        private readonly Button button_Trade = new() { Name = "button_Trade", BackColor = SystemColors.Control };

        private GameState? state;
        private Stall stall = Market.Stalls[0];
        private int chosen; // index into Offers()
        private Rectangle goodsColumn;
        private readonly Dictionary<(string Plant, string Group), int> table = new(); // what the player has put down

        public MarketPanel()
        {
            BackColor = Color.FromArgb(150, 134, 110);

            foreach (var each in Market.Stalls)
            {
                stallButtons.Add((each, AddMenuButton($"button_Stall_{each.Id}", () => VisitStall(each))));
            }
            for (int i = 0; i <= Market.Stalls.Max(each => each.Items.Length); i++) // + 1 for the gift
            {
                int index = i;
                var button = new Button { Name = $"button_Item_{i}" };
                button.Click += (s, e) => ChooseItem(index);
                itemButtons.Add(button);
            }
            foreach (var plant in Plants.All.Values)
            {
                if (plant.VarietyOf != null) continue; // sold as the plant it comes from
                foreach (string group in PlotWork.QualityGroups)
                {
                    var button = new Button { Name = $"button_Goods_{plant.Id}_{group}" };
                    button.Click += (s, e) => MoveGoods(plant.Id, group);
                    goods.Add((plant.Id, group, button));
                }
            }
            button_Trade.Click += (s, e) => Trade();

            Control[] content = [.. itemButtons, .. goods.Select(good => good.Button), button_Trade];
            Controls.AddRange(content);
            Controls.AddRange([label_Wanted, label_Goods, label_Table, label_Goodwill]);
            SetContent(content);
            ApplyLanguage();
        }

        private static Label MakeLabel() => new() { TextAlign = ContentAlignment.MiddleCenter };

        public void Bind(GameState state)
        {
            this.state = state;
            VisitStall(stall);
        }

        // ---------- the deal ----------

        // everything the stall offers, and null at the end: "nothing, it's a gift"
        private List<StallItem?> Offers() => state == null ? [] : [.. state.Market.OffersOf(stall), null];

        private StallItem? Wanted => Offers().ElementAtOrDefault(chosen);
        private int Have(string plant, string group) => state?.BedWork.CountOf(PlotWork.ProduceKey(plant, group)) ?? 0;
        private decimal TableValue => table.Sum(pile => pile.Value * Market.ValueOf(stall, pile.Key.Plant, pile.Key.Group));

        private void VisitStall(Stall stall)
        {
            this.stall = stall;
            ChooseItem(0);
        }

        private void ChooseItem(int index)
        {
            chosen = index;
            table.Clear();
            SetStatus(Loc.Format("market.hint", Market.VisitMinutes / 60));
            RefreshAll();
        }

        // On the table: just enough to cover the price, or everything for a gift. A second click takes it back.
        private void MoveGoods(string plant, string group)
        {
            var pile = (plant, group);
            if (!table.Remove(pile))
            {
                int count = Have(plant, group);
                if (Wanted is { } item)
                {
                    decimal missing = item.Price - TableValue;
                    count = Math.Min(count, (int)Math.Ceiling(missing / Market.ValueOf(stall, plant, group)));
                }
                if (count > 0) table[pile] = count;
            }
            RefreshAll();
        }

        private void Trade()
        {
            if (state == null) return;
            var item = Wanted;
            var result = state.Market.Trade(stall, item, table);
            if (result == WorkResult.NoTime) SetStatus(Loc.Get("plot.problem.NoTime"));
            if (result != WorkResult.Done) return;

            table.Clear();
            // a gift may have put a new item in front of "gift", so find the same choice again
            chosen = item == null ? Offers().Count - 1 : Offers().IndexOf(item);
            SetStatus(Loc.Get(item == null ? "market.thanks" : "market.done"));
            RaisePlayerActed();
            RefreshAll();
        }

        // ---------- showing ----------

        protected override void PlaceContent(Rectangle area)
        {
            int width = (area.Width - ColumnGap) / 2;
            int right = area.X + width + ColumnGap;

            label_Wanted.SetBounds(area.X, area.Y, width, RowHeight);
            label_Goods.SetBounds(right, area.Y, width, RowHeight);
            int bottom = area.Bottom - RowHeight;
            int columnHeight = bottom - RowHeight - (area.Y + RowHeight);
            PlaceColumn(itemButtons, new Rectangle(area.X, area.Y + RowHeight, width, columnHeight));
            goodsColumn = new Rectangle(right, area.Y + RowHeight, width, columnHeight);
            PlaceGoods();

            button_Trade.SetBounds(area.X + (area.Width - width) / 2, bottom, width, RowHeight);
            label_Table.SetBounds(area.X, bottom - RowHeight, area.Width, RowHeight);
            label_Goodwill.SetBounds(area.X, area.Y + RowHeight + itemButtons.Count * (RowHeight + RowGap), width, 2 * RowHeight);
        }

        // Also after a deal: a kind that is sold out leaves no hole behind
        private void PlaceGoods()
        {
            if (goodsColumn.Width <= 0) return; // the screen has no size yet

            var owned = goods.Where(good => Have(good.Plant, good.Group) > 0);
            PlaceColumn(owned.Select(good => good.Button).ToList(), goodsColumn);
        }

        private static void PlaceColumn(List<Button> buttons, Rectangle column)
        {
            // a full chest in a small window squeezes the rows
            int step = Math.Min(RowHeight + RowGap, column.Height / Math.Max(1, buttons.Count));
            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].SetBounds(column.X, column.Y + i * step, column.Width, Math.Min(RowHeight, step - 1));
            }
        }

        public override void RefreshAll()
        {
            if (state == null) return;

            LockBack(state.Tutorial.LockOfBack(GameLocation.Market));

            foreach (var (each, button) in stallButtons) Mark(button, each == stall);

            var offers = Offers();
            for (int i = 0; i < itemButtons.Count; i++)
            {
                itemButtons[i].Visible = i < offers.Count;
                if (i >= offers.Count) continue;
                itemButtons[i].Text = offers[i] is { } offer ? Loc.Format("market.item", NameOf(offer), offer.Count, offer.Price) : Loc.Get("market.gift");
                Mark(itemButtons[i], i == chosen);
            }

            foreach (var (plant, group, button) in goods)
            {
                int have = Have(plant, group);
                table.TryGetValue((plant, group), out int onTable);
                button.Visible = have > 0;
                button.Text = Loc.Format(onTable > 0 ? "market.onTable" : "market.goods",
                    Loc.Get($"plant.{plant}"), group, have, Market.ValueOf(stall, plant, group), onTable);
                Mark(button, onTable > 0);
            }
            PlaceGoods();

            int price = Wanted?.Price ?? 0;
            label_Table.Text = Loc.Format("market.table", TableValue, price);
            button_Trade.Enabled = TableValue > 0 && TableValue >= price;

            label_Goodwill.Text = state.Market.NextOffer(stall) is { } next
                ? Loc.Format("market.goodwill", state.Market.GoodwillOf(stall), next.Goodwill, NameOf(next))
                : Loc.Get("market.goodwillFull");
        }

        private static string NameOf(StallItem item) => Loc.Get($"item.{item.Key.Replace(':', '_')}");

        protected override void ApplyLanguage()
        {
            base.ApplyLanguage();
            foreach (var (each, button) in stallButtons) button.Text = Loc.Get($"market.stall.{each.Id}");
            label_Wanted.Text = Loc.Get("market.wanted");
            label_Goods.Text = Loc.Get("market.yours");
            button_Trade.Text = Loc.Get("market.trade");
            RefreshAll();
        }
    }
}
