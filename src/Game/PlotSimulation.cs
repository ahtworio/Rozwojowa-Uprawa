using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // The worst thing a plant has to live with right now. None = a perfect day.
    public enum Problem { None, Dry, Wet, Cold, Hot, Hungry, Crowded, Packed, Weeds }

    // What one day does to a plot: first the soil, then the plants in it. Knows nothing about saves, the clock or the UI.
    public static class PlotSimulation
    {
        // Water is counted in units of 4 mm, for the top 20 cm of the soil. 0 = plants wilt, FieldCapacity = all the water the soil can hold.
        public const double DroughtLevel = 3;
        public const double FieldCapacity = 8;
        public const double MaxWater = 10;
        public const double LooseEnough = 45; // soil packed harder than this slows the roots down

        private const double EvaporationPerDegree = 0.045; // 0.18 mm per °C, fitted to Polish monthly averages
        private const double LooseTopShare = 0.6;          // of that is still lost under a loose top layer; placeholder
        private const double DrainBase = 1;               // a guess, tune by testing
        private const double SettleRate = 0.02;           // a guess, tune by testing

        private const double FallowRecovery = 0.3;        // per day, only on an empty plot; placeholder

        private const double MinQuality = 1;
        private const double StressLoss = 0.15;           // quality lost on a day with factor 0; placeholder
        private const double RipeningStart = 0.8;         // the last fifth of the growth
        private const double CrowdingPerNeighbour = 0.15; // placeholder
        private const double MinCrowding = 0.2;           // placeholder

        public const double WeedChancePerDegree = 0.004; // per tile and day; placeholder
        public const int HarmlessWeeds = 2;              // around a plant; placeholder
        private const double WeedLoss = 0.12;             // per weed above that; placeholder

        public static void SimulateDay(Plot plot, RainIntensity rain, double temperature)
        {
            plot.Water += RainWater(rain);
            if (rain >= RainIntensity.Rain) plot.LooseTop = false; // a proper rain beats the surface smooth again
            double evaporation = Math.Max(0, EvaporationPerDegree * temperature); // a freezing week must not add water
            plot.Water -= plot.LooseTop ? evaporation * LooseTopShare : evaporation;

            // Soil only lets go of the water it can't hold. Packed soil drains half as fast as loose soil.
            if (plot.Water > FieldCapacity)
            {
                plot.Water -= DrainBase * (1 - 0.5 * plot.Compactness / 100);
                if (plot.Water < FieldCapacity) plot.Water = FieldCapacity;
            }

            plot.Water = Math.Clamp(plot.Water, 0, MaxWater);

            // Soil settles toward a target that rises with water. Drying out never loosens it, only tilling does.
            double target = 40 + 4 * plot.Water;
            if (target > plot.Compactness)
            {
                plot.Compactness += (target - plot.Compactness) * SettleRate;
            }

            if (plot.Crops.Count == 0) plot.Fertility = Math.Min(100, plot.Fertility + FallowRecovery); // resting soil recovers

            foreach (var crop in plot.Crops) GrowCrop(plot, crop, temperature);
        }

        // Weeds come up anywhere, also under the plants, and the warmer it is, the faster
        public static void SpreadWeeds(Plot plot, double temperature, Random luck)
        {
            for (int tile = 0; tile < PlotWork.TilesOf(plot.Kind); tile++)
            {
                if (luck.NextDouble() < WeedChancePerDegree * temperature && !plot.Weeds.Contains(tile)) plot.Weeds.Add(tile);
            }
        }

        private static void GrowCrop(Plot plot, PlantedCrop crop, double temperature)
        {
            if (!Plants.All.TryGetValue(crop.Plant, out var type)) return; // a hand-edited save must not crash the game

            if (crop.Growth >= 1) // ripe: it only gets worse from here
            {
                crop.Quality = Math.Max(MinQuality, crop.Quality - type.OverripeLoss / 7);
                return;
            }

            double worst = FindProblem(plot, crop, temperature).Factor;

            // Growth goes from 0 to 1 and takes GrowthWeeks if every day is perfect. A day with worst = 0.4 grows 0.4 of a perfect day.
            crop.Growth += worst / (type.GrowthWeeks * 7);
            if (crop.Growth > 0.999999) crop.Growth = 1; // snapping to one in case of a rounding error
            // Quality only drops: nothing on a perfect day, StressLoss on a day with worst = 0. It stops at MinQuality.
            crop.Quality -= StressLoss * (1 - worst);
            if (crop.Quality < MinQuality) crop.Quality = MinQuality;
        }

        // The law of the minimum: a plant grows only as well as its worst condition allows.
        // Returns what holds it back and how much: factor 1 = nothing, 0 = it doesn't grow at all. The bed screen tints plants with this.
        public static (Problem Problem, double Factor) FindProblem(Plot plot, PlantedCrop crop, double temperature)
        {
            if (crop.Growth >= 1 || !Plants.All.TryGetValue(crop.Plant, out var type)) return (Problem.None, 1); // a ripe plant doesn't grow, so nothing holds it back

            var water = crop.Growth >= RipeningStart ? type.RipeningWater : type.Water;
            (Problem Problem, double Factor)[] factors =
            [
                (plot.Water < water.Min ? Problem.Dry : Problem.Wet, water.Factor(plot.Water)),
                (temperature < type.Temperature.Min ? Problem.Cold : Problem.Hot, type.Temperature.Factor(temperature)),
                (Problem.Hungry, Math.Clamp(plot.Fertility / type.Fertility, 0, 1)),
                (Problem.Crowded, CrowdingFactor(plot, crop, type)),
                (Problem.Packed, Math.Clamp(1 - 0.5 * (plot.Compactness - LooseEnough) / 35, 0.5, 1)), // half at 80, the most soil can settle to
                (Problem.Weeds, WeedFactor(plot, crop))
            ];
            var worst = factors.MinBy(factor => factor.Factor);
            return worst.Factor < 1 ? worst : (Problem.None, 1);
        }

        private static double CrowdingFactor(Plot plot, PlantedCrop crop, PlantType type)
        {
            int neighbours = plot.Crops.Count(other => other != crop && double.Hypot(other.X - crop.X, other.Y - crop.Y) < type.Spacing);
            return Math.Max(MinCrowding, 1 - CrowdingPerNeighbour * neighbours);
        }

        // Weeds on the plant's own tile and on the eight around it
        private static double WeedFactor(Plot plot, PlantedCrop crop)
        {
            int columns = PlotWork.SizeOf(plot.Kind).Width;
            int weeds = plot.Weeds.Count(tile => Math.Abs(tile % columns - crop.X) <= 1 && Math.Abs(tile / columns - crop.Y) <= 1);
            return Math.Min(1, 1 - WeedLoss * (weeds - HarmlessWeeds));
        }

        private static double RainWater(RainIntensity rain) => rain switch
        {
            RainIntensity.None => 0,
            RainIntensity.Drizzle => 0.6,  // 2.5 mm
            RainIntensity.Rain => 1.8,     // 7 mm
            RainIntensity.Storm => 4.5,    // 18 mm
            _ => throw new ArgumentOutOfRangeException(nameof(rain), rain, null)
        };
    }
}