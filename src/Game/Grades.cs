using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // Turns the harvest log into grades from 1 to 5, in half steps.
    public static class Grades
    {
        public const double Passing = 3.5;       // an average from here up gives the good ending
        private const double FullMarks = 0.6;    // filling this share of the plot's space and time is worth a 5; tune by play-testing

        // How much land a good player keeps busy. With the field, the bed alone isn't enough anymore, but nobody has to fill it all. Placeholder.
        private static int ExpectedTiles(int cycle) => cycle >= 2 ? 72 : 48;

        // How much of the plot's space and time became good crops: a plant counts for its tiles, its growth time and its quality.
        public static double ForCycle(SaveData data, int cycle, int weeks = GameClock.CycleLength)
        {
            double filled = 0;
            foreach (var record in data.HarvestLog)
            {
                if (record == null || record.Cycle != cycle) continue; // null = a hand-edited save
                if (!Plants.All.TryGetValue(record.Plant, out var type)) continue;
                filled += record.Count * type.Tiles * type.GrowthWeeks * record.Quality / 10;
            }
            double share = filled / (ExpectedTiles(cycle) * weeks);
            double grade = 1 + 4 * Math.Clamp(share / FullMarks, 0, 1);
            return Math.Round(grade * 2, MidpointRounding.AwayFromZero) / 2;
        }

        // The tutorial (cycle 0) doesn't count
        public static double Average(SaveData data)
        {
            double sum = 0;
            for (int cycle = 1; cycle <= GameState.LastCycle; cycle++) sum += ForCycle(data, cycle);
            return sum / GameState.LastCycle;
        }
    }
}
