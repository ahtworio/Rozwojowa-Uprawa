namespace Rozwojowa_Uprawa.src.Game
{
    // What a plant likes: at its best from Min to Max, and it stops growing at TooLow or below and at TooHigh or above.
    public readonly record struct Comfort(double TooLow, double Min, double Max, double TooHigh)
    {
        // 1 = perfect, 0 = not growing at all.
        public double Factor(double value)
        {
            if (value < Min)
            {
                return Normalize(value, TooLow, Min);
            }
            if (value > Max) 
            {
                return Normalize(value, TooHigh, Max);
            }
            return 1;
        }
        private static double Normalize(double value, double min, double max)
        {
            double span = max - min;
            if (span == 0.0) return 0.0;

            double nvalue = (value - min) / span;
            return Math.Clamp(nvalue, 0.0, 1.0);
        }
    }

    // One row per plant. These are rules, not save data: a save only stores the Id.
    // Fertility: soil below this slows the plant. Spacing: in tiles, a neighbour closer than this crowds it.
    // OverripeLoss: quality lost per week once ripe.
    public record PlantType(string Id, double GrowthWeeks, Comfort Water, Comfort Temperature, double Fertility, double Spacing, double OverripeLoss)
    {
        // The first cycle this plant can be bought, sown and studied in. 0 = the tutorial's own plant, never seen again.
        public int FirstCycle { get; init; }
        public bool IsKnownIn(int cycle) => FirstCycle == 0 ? cycle == 0 : cycle >= FirstCycle;

        // A variety is the same vegetable with other needs: it is harvested, studied and sold as the plant it comes from.
        public string? VarietyOf { get; init; }
        public string Vegetable => VarietyOf ?? Id;

        public int Worth { get; init; } // what one of them is worth at the market, on top of its quality; placeholder

        public int Tiles => (int)(Spacing * Spacing); // how much of the plot one plant takes up

        // Only for plants whose needs change in the last fifth of their growth.
        public Comfort RipeningWater { get; init; } = Water;
    }

    public static class Plants
    {
        // Temperatures are daily means in °C. Sources: docs/DESIGN.md, appendix. Fertility, Spacing and OverripeLoss are placeholders.
        private static readonly PlantType[] Table =
        [
            new("radish",  4, new(0, 5.6, 8, 12), new(2, 10, 15, 27), 20, 1, 2) { Worth = 1 },
            new("lettuce", 7, new(0, 5.6, 8, 12), new(2, 13, 18, 27), 60, 2, 1.5) { FirstCycle = 1, Worth = 8 },
            new("lettuce_heat", 9, new(0, 5.6, 8, 12), new(2, 13, 24, 32), 60, 2, 1.5) { FirstCycle = 1, VarietyOf = "lettuce" },
            new("onion",  16, new(0, 5.6, 8, 12), new(2, 12, 20, 32), 45, 1, 0.5) { FirstCycle = 1, Worth = 3, RipeningWater = new(-1, 0, 4, 12) },
            new("bean",    9, new(0, 4.4, 8, 12), new(10, 15, 20, 27), 15, 1, 2) { FirstCycle = 2, Worth = 1 },
        ];

        public static readonly Dictionary<string, PlantType> All = Table.ToDictionary(plant => plant.Id);
    }
}