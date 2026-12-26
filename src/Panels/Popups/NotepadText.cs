using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;

namespace Rozwojowa_Uprawa.src.Panels
{
    // What is written on a page. The exact numbers come straight from the rules of the game, so the notepad can never lie about them.
    public static class NotepadText
    {
        public static string NameOf(string topic) => topic == GameState.SoilTopic ? Loc.Get("soil.name") : Loc.Get($"plant.{topic}");

        public static string Describe(GameState state, string topic)
        {
            int weeks = state.WeeksStudied(topic);
            var lines = new List<string> { Loc.Get($"notepad.{topic}.basics") };
            if (!state.CanStudy(topic)) return lines[0];

            if (weeks >= GameState.TipsAfter) lines.Add(Loc.Get($"notepad.{topic}.tips"));
            if (weeks >= GameState.NumbersAfter) lines.Add(topic == GameState.SoilTopic ? SoilNumbers() : PlantNumbers(Plants.All[topic]));

            foreach (var variety in Plants.All.Values)
            {
                if (variety.VarietyOf == topic && IsSold(state, variety)) lines.Add(Loc.Get($"notepad.{variety.Id}"));
            }

            if (weeks < GameState.TipsAfter) lines.Add(Loc.Plural("notepad.studyMore", GameState.TipsAfter - weeks));
            else if (weeks < GameState.NumbersAfter) lines.Add(Loc.Plural("notepad.studyMore", GameState.NumbersAfter - weeks));
            return string.Join("\n\n", lines);
        }

        private static bool IsSold(GameState state, PlantType plant) =>
            state.Market.OffersOf(Market.SeedStall).Any(offer => offer.Key == PlotWork.SeedKey(plant.Id));

        private static string PlantNumbers(PlantType plant)
        {
            string text = Loc.Format("notepad.numbers",
                SoilUnits.Moisture(plant.Water.Min), SoilUnits.Moisture(plant.Water.Max),
                plant.Temperature.Min, plant.Temperature.Max,
                SoilUnits.Nitrogen(plant.Fertility),
                SoilUnits.Density(PlotSimulation.LooseEnough),
                plant.GrowthWeeks);
            if (plant.RipeningWater != plant.Water)
            {
                text += "\n" + Loc.Format("notepad.ripening", SoilUnits.Moisture(plant.RipeningWater.Min), SoilUnits.Moisture(plant.RipeningWater.Max));
            }
            return text;
        }

        private static string SoilNumbers() => Loc.Format("notepad.soil.numbers",
            SoilUnits.Moisture(0),
            SoilUnits.Moisture(PlotSimulation.FieldCapacity),
            SoilUnits.Density(PlotSimulation.LooseEnough),
            SoilUnits.Density(PlotWork.TilledCompactness),
            SoilUnits.Nitrogen(PlotWork.FertilizerStrength));
    }
}
