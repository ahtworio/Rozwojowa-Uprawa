using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // Something a stall sells. Goodwill = how much overpaid value the stall wants to have seen before it offers this at all.
    public record StallItem(string Key, int Count, int Price, int Goodwill = 0);

    // Taste: how much this stall likes a plant. Above 1 = it pays more, below 1 = less, missing = 1.
    public record Stall(string Id, StallItem[] Items, Dictionary<string, double> Taste);

    // Barter: produce for seeds and fertilizer. There is no money and no change, but a stall remembers what was overpaid.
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
                new() { ["onion"] = 1.5, ["lettuce"] = 0.6 }),
            new("fertilizer",
                [
                    new(PlotWork.FertilizerKey, 1, 60),
                    new(PlotWork.StrongFertilizerKey, 1, 90, Goodwill: 100),
                ],
                new() { ["lettuce"] = 1.5, ["onion"] = 0.6 }),
        ];

        private int visitedWeek; // not saved: after a reload the way is simply paid again

        // Got something from a stall already. Asked by the tutorial, where the chest starts without any of these.
        public bool HasDealt => data.StallOffer.Values.Any(goodwill => goodwill > 0)
            || Stalls.Any(stall => stall.Items.Any(item => data.Inventory.GetValueOrDefault(item.Key) > 0));
        public bool HasProduce => Plants.All.Keys.Any(plant =>
            PlotWork.QualityGroups.Any(group => data.Inventory.GetValueOrDefault(PlotWork.ProduceKey(plant, group)) > 0));

        public double GoodwillOf(Stall stall) => data.StallOffer.GetValueOrDefault(stall.Id);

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
        public static double ValueOf(Stall stall, string plant, string qualityGroup)
        {
            int quality = qualityGroup switch { "A" => 4, "B" => 2, _ => 1 };
            return (quality + Plants.All[plant].Worth) * stall.Taste.GetValueOrDefault(plant, 1);
        }

        // Hands over the payment (produce key -> count) for one item. item = null: a gift, all of it becomes goodwill.
        public WorkResult Trade(Stall stall, StallItem? item, Dictionary<(string Plant, string Group), int> payment)
        {
            double paid = 0;
            foreach (var ((plant, group), count) in payment)
            {
                if (count == 0) continue;
                if (count < 0 || data.Inventory.GetValueOrDefault(PlotWork.ProduceKey(plant, group)) < count) return WorkResult.Nothing;
                paid += count * ValueOf(stall, plant, group);
            }
            int price = item?.Price ?? 0;
            if (paid <= 0 || paid < price) return WorkResult.Nothing;
            if (!TryVisit()) return WorkResult.NoTime;

            foreach (var ((plant, group), count) in payment) 
            {
                if (count == 0) continue;
                data.Inventory[PlotWork.ProduceKey(plant, group)] -= count; 
            }
            if (item != null) data.Inventory[item.Key] = data.Inventory.GetValueOrDefault(item.Key) + item.Count;
            data.StallOffer[stall.Id] = GoodwillOf(stall) + paid - price;
            return WorkResult.Done;
        }

        private bool TryVisit()
        {
            if (visitedWeek == clock.Week) return true;
            if (!clock.TrySpend(TimeSpan.FromMinutes(VisitMinutes))) return false;
            visitedWeek = clock.Week;
            return true;
        }

        // No seeds, and not enough produce to buy any: without help the game would be stuck
        public bool CantGetSeeds()
        {
            if (Plants.All.Keys.Any(plant => data.Inventory.GetValueOrDefault(PlotWork.SeedKey(plant)) > 0)) return false;

            double wealth = 0;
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
