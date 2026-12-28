using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // Something a stall sells. Goodwill = how much overpaid value the stall wants to have seen before it offers this at all.
    public record StallItem(string Key, int Count, int Price, int Goodwill = 0);

    // Taste: how much this stall likes a plant. Above 1 = it pays more, below 1 = less, missing = 1.
    public record Stall(string Id, StallItem[] Items, Dictionary<string, decimal> Taste);

    // Barter: produce for seeds and fertilizer. There is no money and no change, but a stall remembers what was overpaid.
    // Values are decimal: with double, goods worth exactly 30 could add up to 29.999999999999996 and the stall refused them.
    public class Market(GameClock clock, SaveData data)
    {
        public const int VisitMinutes = 180; // the way there and back, paid with the first deal of the day; looking is free

        // Placeholder prices, tuned with simulated players
        public static readonly Stall[] Stalls =
        [
            new("seeds",
                [
                    new(PlotWork.SeedKey("lettuce"), 2, 30),
                    new(PlotWork.SeedKey("onion"), 8, 30),
                    new(PlotWork.SeedKey("bean"), 8, 30),
                    new(PlotWork.SeedKey("lettuce_heat"), 2, 40, Goodwill: 100),
                ],
                new() { ["onion"] = 1.5m, ["lettuce"] = 0.6m }),
            new("fertilizer",
                [
                    new(PlotWork.FertilizerKey, 1, 60),
                    new(PlotWork.StrongFertilizerKey, 1, 90, Goodwill: 100),
                ],
                new() { ["lettuce"] = 1.5m, ["onion"] = 0.6m }),
        ];

        private int visitedDay; // not saved: after a reload the way is simply paid again

        // Got something from a stall already. Asked by the tutorial, where the chest starts without any of these.
        public bool HasDealt => data.StallOffer.Values.Any(goodwill => goodwill > 0)
            || Stalls.Any(stall => stall.Items.Any(item => data.Inventory.GetValueOrDefault(item.Key) > 0));
        public bool HasProduce => Plants.All.Keys.Any(plant =>
            PlotWork.QualityGroups.Any(group => data.Inventory.GetValueOrDefault(PlotWork.ProduceKey(plant, group)) > 0));

        public decimal GoodwillOf(Stall stall) => data.StallOffer.GetValueOrDefault(stall.Id);

        // What this stall has for sale right now. In the tutorial it already sells the seeds of the first real season.
        public List<StallItem> OffersOf(Stall stall)
        {
            var offers = new List<StallItem>();
            foreach (var item in stall.Items)
            {
                bool known = !IsSeed(item, out var plant) || plant.IsKnownIn(Math.Max(1, data.Cycle));
                if (known && GoodwillOf(stall) >= item.Goodwill) offers.Add(item);
            }
            return offers;
        }

        // The next thing this stall would offer to a generous customer, or null
        public StallItem? NextOffer(Stall stall) => stall.Items.FirstOrDefault(item => item.Goodwill > GoodwillOf(stall));

        // One vegetable: quality + the plant's own worth, times how much the stall likes it
        public static decimal ValueOf(Stall stall, string plant, string qualityGroup)
        {
            int quality = qualityGroup switch { "A" => 4, "B" => 2, _ => 1 };
            return (quality + Plants.All[plant].Worth) * stall.Taste.GetValueOrDefault(plant, 1);
        }

        // Hands over the payment (produce key -> count) for one item. item = null: a gift, all of it becomes goodwill.
        public WorkResult Trade(Stall stall, StallItem? item, Dictionary<(string Plant, string Group), int> payment)
        {
            decimal paid = 0;
            foreach (var ((plant, group), count) in payment)
            {
                if (count <= 0 || data.Inventory.GetValueOrDefault(PlotWork.ProduceKey(plant, group)) < count) return WorkResult.Nothing;
                paid += count * ValueOf(stall, plant, group);
            }
            int price = item?.Price ?? 0;
            if (paid <= 0 || paid < price) return WorkResult.Nothing;
            if (!TryVisit()) return WorkResult.NoTime;

            foreach (var ((plant, group), count) in payment) data.Inventory[PlotWork.ProduceKey(plant, group)] -= count;
            if (item != null) data.Inventory[item.Key] = data.Inventory.GetValueOrDefault(item.Key) + item.Count;
            data.StallOffer[stall.Id] = GoodwillOf(stall) + paid - price;
            return WorkResult.Done;
        }

        private bool TryVisit()
        {
            if (visitedDay == clock.PlayedDay) return true;
            if (!clock.TrySpend(TimeSpan.FromMinutes(VisitMinutes))) return false;
            visitedDay = clock.PlayedDay;
            return true;
        }

        // No seeds, and not enough produce to buy any: without help the game would be stuck
        public bool CantGetSeeds()
        {
            // seeds left over from the tutorial don't help, nobody can sow them anymore
            if (Plants.All.Values.Any(plant => plant.IsKnownIn(data.Cycle) && data.Inventory.GetValueOrDefault(PlotWork.SeedKey(plant.Id)) > 0)) return false;

            decimal wealth = 0;
            foreach (string plant in Plants.All.Keys)
            {
                foreach (string group in PlotWork.QualityGroups)
                {
                    wealth += data.Inventory.GetValueOrDefault(PlotWork.ProduceKey(plant, group)) * ValueOf(SeedStall, plant, group);
                }
            }
            return wealth < OffersOf(SeedStall).Min(item => item.Price);
        }

        public static Stall SeedStall => Stalls[0];

        private static bool IsSeed(StallItem item, out PlantType plant)
        {
            plant = Plants.All.Values.FirstOrDefault(plant => PlotWork.SeedKey(plant.Id) == item.Key)!;
            return plant != null;
        }
    }
}
