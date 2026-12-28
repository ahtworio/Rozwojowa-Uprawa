using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // Things that stop the six automatic days and ask the player for help. All numbers are placeholders.
    // Only the rules live here. How the player is asked is Form1's job, so a richer choice than yes or no can replace that part later.
    public static class WeekEvents
    {
        private const int MostPerSeason = 3;
        private const double WeeklyChance = 0.25;
        private const int LastFrostWeek = 7;       // it ends around May 19th, just after the "cold gardeners"
        private const double FrostWeekBelow = 11;  // °C, daily mean: in a week this cold, some night can drop below zero
        private const int FirstFairWeek = 10;      // from June on
        private const int WetDays = 3;             // slugs come out in a week with this many rainy days
        private const double SeedlingGrowth = 0.3; // slugs finish off plants smaller than this, bigger ones only get holes
        private const double MinQuality = 1;
        private const int FairGoodwill = 25;

        // Helping is paid with hours of the next played day
        public static int HoursOf(EventKind kind) => kind switch
        {
            EventKind.Frost => 1,
            EventKind.Neighbour => 3,
            _ => 2
        };

        // What stops this week, and on which day (0 = the played one, so never that). Null = a quiet week.
        public static (EventKind Kind, int Day)? Roll(SaveData data, int week, bool hasField, Random luck)
        {
            if (data.Events.Count >= MostPerSeason || luck.NextDouble() >= WeeklyChance) return null;

            var possible = new List<(EventKind Kind, List<int> Days)>();
            foreach (var kind in Enum.GetValues<EventKind>())
            {
                if (data.Events.Contains(kind)) continue; // each one once a season
                var days = DaysFor(kind, data, week, hasField);
                if (days.Count > 0) possible.Add((kind, days));
            }
            if (possible.Count == 0) return null;

            var chosen = possible[luck.Next(possible.Count)];
            return (chosen.Kind, chosen.Days[luck.Next(chosen.Days.Count)]);
        }

        private static List<int> DaysFor(EventKind kind, SaveData data, int week, bool hasField)
        {
            var weather = data.Weather[week - 1];
            var rain = weather.RainByDay;
            var bed = BedOf(data);
            bool possible = kind switch
            {
                EventKind.Slugs => rain.Count(day => day != RainIntensity.None) >= WetDays && bed.Crops.Any(IsSlugFood),
                EventKind.Frost => week <= LastFrostWeek && weather.Temperature < FrostWeekBelow && AllCrops(data, hasField).Any(IsTender),
                EventKind.Hail => AllCrops(data, hasField).Any(),
                EventKind.Mole => bed.Crops.Count > 0 && bed.Water >= PlotSimulation.DroughtLevel, // moles stay out of dry soil
                EventKind.Fair => week >= FirstFairWeek && Market.Stalls.Any(stall => stall.Items.Any(item => item.Goodwill > data.StallOffer.GetValueOrDefault(stall.Id))),
                _ => true
            };
            if (!possible) return [];

            var days = Enumerable.Range(1, rain.Length - 1);
            if (kind == EventKind.Hail) days = days.Where(day => rain[day] == RainIntensity.Storm); // hail only falls out of a storm
            if (kind == EventKind.Slugs) days = days.Where(day => rain[day] != RainIntensity.None);
            return days.ToList();
        }

        // The player helped. Returns the number the message shows, if it shows one.
        public static int Help(EventKind kind, SaveData data)
        {
            if (kind == EventKind.Neighbour) data.Inventory[PlotWork.FertilizerKey] = data.Inventory.GetValueOrDefault(PlotWork.FertilizerKey) + 1;
            if (kind != EventKind.Fair) return 0;

            foreach (var stall in Market.Stalls) data.StallOffer[stall.Id] = data.StallOffer.GetValueOrDefault(stall.Id) + FairGoodwill;
            return FairGoodwill;
        }

        // The player stayed in bed. Returns how many plants paid for it.
        public static int Ignore(EventKind kind, SaveData data, bool hasField, Random luck)
        {
            var bed = BedOf(data);
            switch (kind)
            {
                case EventKind.Slugs:
                    var eaten = Pick(bed.Crops.Where(IsSlugFood), 0.25, luck);
                    foreach (var crop in eaten.Where(crop => crop.Growth < SeedlingGrowth)) bed.Crops.Remove(crop);
                    Hurt(eaten, 3);
                    return eaten.Count;
                case EventKind.Frost:
                    var frozen = AllCrops(data, hasField).Where(IsTender).ToList();
                    Hurt(frozen, 3);
                    return frozen.Count;
                case EventKind.Hail:
                    var battered = Pick(AllCrops(data, hasField), 0.5, luck);
                    Hurt(battered, 2);
                    return battered.Count;
                case EventKind.Mole:
                    var dugUp = Pick(bed.Crops, 0.125, luck);
                    foreach (var crop in dugUp) bed.Crops.Remove(crop);
                    // the good side of a mole: its tunnels loosen the soil, but never better than tilling
                    if (bed.Compactness > PlotWork.TilledCompactness) bed.Compactness = Math.Max(PlotWork.TilledCompactness, bed.Compactness - 15);
                    return dugUp.Count;
                default:
                    return 0; // a neighbour and a fair manage without the player
            }
        }

        private static Plot BedOf(SaveData data) => data.Plots.First(plot => plot.Kind == PlotKind.Bed);
        private static IEnumerable<PlantedCrop> AllCrops(SaveData data, bool hasField) => data.Plots.Where(plot => plot.Kind == PlotKind.Bed || hasField).SelectMany(plot => plot.Crops);
        private static bool IsTender(PlantedCrop crop) => crop.Plant == "bean"; // the others live through a light frost
        private static bool IsSlugFood(PlantedCrop crop) => Plants.All.TryGetValue(crop.Plant, out var plant) && plant.Vegetable is ("lettuce" or "bean"); // they leave onions alone

        // This share of the plants, at least one of them
        private static List<PlantedCrop> Pick(IEnumerable<PlantedCrop> crops, double share, Random luck)
        {
            var all = crops.ToArray();
            luck.Shuffle(all);
            return all.Take((int)Math.Ceiling(all.Length * share)).ToList();
        }

        private static void Hurt(List<PlantedCrop> crops, double loss)
        {
            foreach (var crop in crops) crop.Quality = Math.Max(MinQuality, crop.Quality - loss);
        }
    }
}
