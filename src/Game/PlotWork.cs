using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using System.Drawing;

namespace Rozwojowa_Uprawa.src.Game
{
    public enum Job { Sow, Water, Weed, Till, Fertilize, Harvest }

    // Nothing = there was nothing to do here (tile taken, no seeds, bed already full of water...), and it cost no time.
    // PlantsInTheWay, WeedsInTheWay = something has to be cleared first.
    public enum WorkResult { Done, Nothing, NoTime, PlantsInTheWay, WeedsInTheWay, LooseAlready }

    // What the player can do to a plot. Every job costs time on the clock. Knows nothing about the UI.
    public class PlotWork(GameClock clock, Plot plot, SaveData data)
    {
        // In tiles. The field is four beds big.
        public static Size SizeOf(PlotKind kind) => kind == PlotKind.Field ? new Size(16, 12) : new Size(8, 6);
        public static bool IsInside(PlotKind kind, int x, int y) => x >= 0 && x < SizeOf(kind).Width && y >= 0 && y < SizeOf(kind).Height;
        public static int TilesOf(PlotKind kind) => SizeOf(kind).Width * SizeOf(kind).Height;

        public const string FertilizerKey = "fertilizer";
        public const string StrongFertilizerKey = "fertilizer_strong";

        // Minutes. Starting values, tune by play-testing.
        public const int StartMinutes = 30;       // once per job per day
        public const int SowMinutes = 2;          // per tile
        public const int HarvestMinutes = 4;      // per tile
        public const int WeedMinutes = 18;        // per weed in the bed
        public const int FieldWeedMinutes = 6;    // and in the field, with a bigger fork
        private const int WaterMinutes = 6;        // per WaterStep, for a bed
        public const int TillMinutes = 240;       // for a bed
        public const int LoosenMinutes = 120;     // for a bed
        public const int FertilizeMinutes = 240;   // per bag, wherever it goes

        private const double WaterStep = 0.5;
        public const double TilledCompactness = 20;     // placeholder
        private const double LoosenedCompactness = 30;  // between the plants nobody gets as deep as with a spade; placeholder
        private const double WeedLoosening = 0.25;      // digging out weeds on every tile does this share of the work of tilling; placeholder
        public const double FertilizerStrength = 40;    // for a bed; placeholder
        private const double StrongFertilizerStrength = 80; // placeholder
        private const double HarvestFertilityShare = 0.5; // a full plot takes this share of the plant's Fertility; placeholder
        public const double HalfGrown = 0.5;             // pulled earlier, a plant is worth nothing

        public const double LeftoverQuality = 0.8;       // collected by the last sleep instead of by hand; placeholder

        // Produce is stored in three quality groups, so the chest doesn't need a row per vegetable. The borders are placeholders.
        public static readonly string[] QualityGroups = ["A", "B", "C"];
        public const double QualityA = 7;
        public const double QualityB = 4;

        private readonly int bedsBig = TilesOf(plot.Kind) / TilesOf(PlotKind.Bed); // 1 for the bed itself
        private readonly HashSet<Job> startedJobs = new(); // not saved: after a reload the start is simply paid again
        private int startedDay;

        public Plot Plot => plot;
        // The field is bigger, but so are the tools for it; placeholders
        public int TimeToTill => plot.Kind == PlotKind.Field ? 2 * TillMinutes : TillMinutes;
        public int TimeToLoosen => plot.Kind == PlotKind.Field ? 2 * LoosenMinutes : LoosenMinutes;
        private int MinutesPerWeed => plot.Kind == PlotKind.Field ? FieldWeedMinutes : WeedMinutes;

        public static string SeedKey(string plant) => $"seed:{plant}";
        public static string ProduceKey(string plant, string qualityGroup) => $"{plant}:{qualityGroup}";
        public int CountOf(string key) => data.Inventory.GetValueOrDefault(key);
        public PlantedCrop? CropAt(int x, int y) => plot.Crops.Find(crop => crop.X == x && crop.Y == y);

        public bool HasWeed(int x, int y) => plot.Weeds.Contains(TileNumber(x, y));
        private int TileNumber(int x, int y) => y * SizeOf(plot.Kind).Width + x;

        // Would a plant here crowd another one, or be crowded by it?
        public bool IsTooClose(string plant, int x, int y)
        {
            double spacing = Plants.All[plant].Spacing;
            foreach (var crop in plot.Crops)
            {
                double needed = Plants.All.TryGetValue(crop.Plant, out var type) ? Math.Max(spacing, type.Spacing) : spacing;
                if (double.Hypot(crop.X - x, crop.Y - y) < needed) return true;
            }
            return false;
        }

        public WorkResult Sow(string plant, int x, int y)
        {
            if (!IsInside(plot.Kind, x, y) || CropAt(x, y) != null || CountOf(SeedKey(plant)) <= 0) return WorkResult.Nothing;
            if (HasWeed(x, y)) return WorkResult.WeedsInTheWay;
            if (!TryPay(Job.Sow, SowMinutes * Plants.All[plant].Tiles)) return WorkResult.NoTime;

            data.Inventory[SeedKey(plant)]--;
            plot.Crops.Add(new PlantedCrop { Plant = plant, X = x, Y = y });
            return WorkResult.Done;
        }

        public WorkResult Water()
        {
            if (plot.Water >= PlotSimulation.MaxWater) return WorkResult.Nothing;
            if (!TryPay(Job.Water, WaterMinutes * bedsBig)) return WorkResult.NoTime;

            plot.Water = Math.Min(PlotSimulation.MaxWater, plot.Water + WaterStep);
            return WorkResult.Done;
        }

        // Digging also loosens the soil a bit, so a bed that is weeded often doesn't get hard between the plants.
        // All tiles together would take it about two thirds of the way to freshly tilled.
        public WorkResult Weed(int x, int y)
        {
            if (!HasWeed(x, y)) return WorkResult.Nothing;
            if (!TryPay(Job.Weed, MinutesPerWeed)) return WorkResult.NoTime;

            plot.Weeds.Remove(TileNumber(x, y));
            plot.Compactness -= WeedLoosening * Math.Max(0, plot.Compactness - TilledCompactness) / TilesOf(plot.Kind);
            return WorkResult.Done;
        }

        public WorkResult Till()
        {
            if (plot.Compactness <= TilledCompactness) return WorkResult.LooseAlready;
            if (plot.Crops.Count > 0) return WorkResult.PlantsInTheWay;
            if (plot.Weeds.Count > 0) return WorkResult.WeedsInTheWay;
            if (!clock.TrySpend(TimeSpan.FromMinutes(TimeToTill))) return WorkResult.NoTime;

            plot.Compactness = TilledCompactness;
            plot.LooseTop = true;
            return WorkResult.Done;
        }

        // The hand cultivator, "pazurki": loosens the soil without hurting the plants in it, and the loose top layer keeps the water in
        public WorkResult Loosen()
        {
            if (plot.LooseTop && plot.Compactness <= LoosenedCompactness) return WorkResult.LooseAlready;
            if (!clock.TrySpend(TimeSpan.FromMinutes(TimeToLoosen))) return WorkResult.NoTime;

            plot.Compactness = Math.Min(plot.Compactness, LoosenedCompactness);
            plot.LooseTop = true;
            return WorkResult.Done;
        }

        public WorkResult Fertilize(string key = FertilizerKey)
        {
            if (plot.Fertility >= 100 || CountOf(key) <= 0) return WorkResult.Nothing;
            if (!clock.TrySpend(TimeSpan.FromMinutes(FertilizeMinutes))) return WorkResult.NoTime;

            data.Inventory[key]--;
            double strength = key == StrongFertilizerKey ? StrongFertilizerStrength : FertilizerStrength;
            plot.Fertility = Math.Min(100, plot.Fertility + strength / bedsBig);
            return WorkResult.Done;
        }

        public WorkResult Harvest(int x, int y)
        {
            if (CropAt(x, y) is not { } crop) return WorkResult.Nothing;
            int tiles = Plants.All.TryGetValue(crop.Plant, out var type) ? type.Tiles : 1;
            if (!TryPay(Job.Harvest, HarvestMinutes * tiles)) return WorkResult.NoTime;

            Collect(crop, 1);
            return WorkResult.Done;
        }

        // The last sleep of a cycle: everything that still grows comes in, without costing time, but a bit worse than by hand
        public void CollectLeftovers()
        {
            foreach (var crop in plot.Crops.ToList()) Collect(crop, LeftoverQuality);
        }

        // Out of the ground, into the chest and the harvest log
        private void Collect(PlantedCrop crop, double qualityShare)
        {
            plot.Crops.Remove(crop);
            if (!Plants.All.TryGetValue(crop.Plant, out var type) || crop.Growth < HalfGrown) return; // just pulled out

            double quality = crop.Quality * Math.Min(1, crop.Growth) * qualityShare; // unripe = worse
            Log(crop.Plant, quality);

            string key = ProduceKey(type.Vegetable, QualityGroupOf(quality));
            data.Inventory[key] = CountOf(key) + 1;
            plot.Fertility = Math.Max(0, plot.Fertility - type.Fertility * HarvestFertilityShare * type.Tiles / TilesOf(plot.Kind));
        }

        // Equal crops share one record, or a full field would fill the save with hundreds of copies
        private void Log(string plant, double quality)
        {
            quality = Math.Round(quality, 1); // or no two crops would ever be equal
            var same = data.HarvestLog.Find(old => old.Cycle == data.Cycle && old.Week == clock.Week && old.Plant == plant && old.Quality == quality);
            if (same != null) same.Count++;
            else data.HarvestLog.Add(new HarvestRecord { Cycle = data.Cycle, Week = clock.Week, Plant = plant, Quality = quality, Count = 1 });
        }

        private static string QualityGroupOf(double quality)
        {
            if (quality >= QualityA) return "A";
            if (quality >= QualityB) return "B";
            return "C";
        }

        // Takes the time for one bit of work. False = the day is too short, and then nothing may change.
        private bool TryPay(Job job, int minutes)
        {
            if (startedDay != clock.PlayedDay)
            {
                startedJobs.Clear();
                startedDay = clock.PlayedDay;
            }

            if (!startedJobs.Contains(job)) minutes += StartMinutes;
            if (!clock.TrySpend(TimeSpan.FromMinutes(minutes))) return false;
            startedJobs.Add(job); // adding it again changes nothing, it's a set
            return true;
        }
    }
}
