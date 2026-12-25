using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    // What the chest popup says: seeds, fertilizer, and the harvest by quality.
    public static class ChestText
    {
        public static string Describe(PlotWork work)
        {
            var lines = new List<string>();
            foreach (string plant in Plants.All.Keys)
            {
                int seeds = work.CountOf(PlotWork.SeedKey(plant));
                if (seeds > 0) lines.Add(Loc.Format("chest.seeds", Loc.Get($"plant.{plant}"), seeds));
            }

            int fertilizer = work.CountOf(PlotWork.FertilizerKey);
            if (fertilizer > 0) lines.Add(Loc.Format("chest.fertilizer", fertilizer));

            int strong = work.CountOf(PlotWork.StrongFertilizerKey);
            if (strong > 0) lines.Add(Loc.Format("chest.strongFertilizer", strong));

            foreach (string plant in Plants.All.Keys)
            {
                var produce = new List<string>();
                foreach (string group in PlotWork.QualityGroups)
                {
                    int count = work.CountOf(PlotWork.ProduceKey(plant, group));
                    if (count > 0) produce.Add($"{group} × {count}");
                }
                if (produce.Count > 0) lines.Add($"{Loc.Get($"plant.{plant}")}: {string.Join(", ", produce)}");
            }

            if (lines.Count == 0) return Loc.Get("chest.empty");
            return string.Join("\n", lines);
        }
    }
}
