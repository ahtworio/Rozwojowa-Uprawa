using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // What the last sleep of a cycle brings
    public record CycleResult(int Cycle, double Grade);

    public class GameState
    {
        public const int LastCycle = 2; // 0 = the tutorial, 1 and 2 are graded
        private const double TendWater = 5; // tending never lets a plot get drier than this; placeholder

        // Given at the start of a cycle, on top of whatever is left. The tutorial fills the whole bed, later packs only half of it.
        private static readonly (string Key, int Count)[][] StarterPacks =
        [
            [(PlotWork.SeedKey("radish"), 48), (PlotWork.FertilizerKey, 1)],
            [(PlotWork.SeedKey("lettuce"), 4), (PlotWork.SeedKey("onion"), 8), (PlotWork.FertilizerKey, 1)],
            [(PlotWork.SeedKey("lettuce"), 2), (PlotWork.SeedKey("onion"), 8), (PlotWork.SeedKey("bean"), 8), (PlotWork.FertilizerKey, 1)],
        ];

        public GameClock Clock { get; } = new();
        public int Slot { get; private set; }
        private SaveData data = new();
        public PlotWork BedWork { get; private set; } = null!; // set by TryLoad, and no game screen opens before a load
        public WeatherWeek CurrentWeather => data.Weather[Math.Min(Clock.Week, GameClock.CycleLength) - 1]; // weeks count from 1, lists from 0

        public int Cycle => data.Cycle;
        public bool IsTutorial => data.Cycle == 0;
        public bool IsGameOver => data.Cycle > LastCycle;
        // Sleeping now ends the cycle. The tutorial is over once its radishes are sown and out of the ground again.
        public bool IsLastDay => Clock.Week >= GameClock.CycleLength
            || (IsTutorial && BedWork.Plot.Crops.Count == 0 && BedWork.CountOf(PlotWork.SeedKey("radish")) == 0);

        // What happens on the six automatic days. Remembered from last week, but it has to be confirmed every played day.
        public RoutineKind? Routine => data.Routine;
        public string? StudyPlant => data.StudyPlant;
        public bool RoutineConfirmed { get; private set; }

        public static SaveData NewGame()
        {
            var data = new SaveData();
            AddStarterPack(data);
            return data;
        }

        private static void AddStarterPack(SaveData data)
        {
            foreach (var (key, count) in StarterPacks[data.Cycle])
            {
                data.Inventory[key] = data.Inventory.GetValueOrDefault(key) + count;
            }
        }

        //slots are re-read from disk on every Setup(), so stale entries get replaced.
        public bool TryLoad(SaveEntry entry) 
        {
            if (!Clock.TrySetClock(TimeSpan.FromMinutes(entry.Data.TimeOfDayMinutes), entry.Data.Week)) return false;
            Slot = entry.Slot;
            data = entry.Data;
            data.Cycle = Math.Clamp(data.Cycle, 0, LastCycle + 1); // a hand-edited save must not crash the game
            bool usableWeather = data.Weather.Count == GameClock.CycleLength; // if ever false at the end, weather has errors and needs to be regenerated
            foreach (var week in data.Weather)
            {
                if (week == null || week.RainByDay.Length != 7)
                {
                    usableWeather = false;
                    continue;
                }
                foreach (var day in week.RainByDay)
                {
                    if (!Enum.IsDefined(day)) usableWeather = false;
                }
            }
            if (!usableWeather) 
            { 
                data.Weather = WeatherGenerator.Generate(data.WeatherSeed, data.Cycle);
            }

            data.Plots.RemoveAll(plot => plot == null); // [null] in a hand-edited save gets past the deserializer
            foreach (var plot in data.Plots) plot.Crops.RemoveAll(crop => crop == null);
            var bed = data.Plots.Find(plot => plot.Kind == PlotKind.Bed);
            if (bed == null) // a new game
            {
                bed = new Plot();
                data.Plots.Add(bed);
            }
            BedWork = new PlotWork(Clock, bed, data);
            RoutineConfirmed = false;
            return true;
        }

        public void ChooseRoutine(RoutineKind routine, string? studyPlant = null)
        {
            data.Routine = routine;
            data.StudyPlant = studyPlant;
            RoutineConfirmed = true;
        }

        public List<ForecastDay> ListenToRadio() => Forecast.Read(data, Clock.Week);
        public double GradeOf(int cycle) => Grades.ForCycle(data, cycle);
        public double AverageGrade => Grades.Average(data);

        // Ends the played day. Usually the week passes; on the last day of a cycle, the cycle ends and its result comes back.
        public CycleResult? Sleep()
        {
            if (IsLastDay) return EndCycle();

            LiveThroughWeek();
            Clock.AdvanceWeek();
            RoutineConfirmed = false;
            return null;
        }

        private void LiveThroughWeek()
        {
            for (int day = 0; day < CurrentWeather.RainByDay.Length; day++)
            {
                foreach (Plot plot in data.Plots)
                {
                    // the first day was the played one, the routine starts after it
                    if (day > 0 && data.Routine == RoutineKind.Tend) plot.Water = Math.Max(plot.Water, TendWater);
                    PlotSimulation.SimulateDay(plot, CurrentWeather.RainByDay[day], CurrentWeather.Temperature);
                }
            }
            if (data.Routine == RoutineKind.Study && data.StudyPlant is { } plant)
            {
                data.Knowledge[plant] = data.Knowledge.GetValueOrDefault(plant) + 1;
            }
        }

        private CycleResult EndCycle()
        {
            BedWork.CollectLeftovers();
            var result = new CycleResult(data.Cycle, Grades.ForCycle(data, data.Cycle, Math.Min(Clock.Week, GameClock.CycleLength)));

            data.Cycle++;
            Clock.Reset();
            RoutineConfirmed = false;
            if (!IsGameOver)
            {
                data.Weather = WeatherGenerator.Generate(data.WeatherSeed, data.Cycle);
                AddStarterPack(data);
            }
            return result;
        }

        // Dev panel only
        public void GiveTestSupplies()
        {
            foreach (var plant in Plants.All.Values)
            {
                if (plant.IsKnownIn(data.Cycle)) data.Inventory[PlotWork.SeedKey(plant.Id)] = PlotWork.TileCount;
            }
            data.Inventory[PlotWork.FertilizerKey] = 3;
        }

        public SaveData ToSaveData()
        {
            data.Week = Clock.Week;
            data.TimeOfDayMinutes = (int)Clock.TimeOfDay.TotalMinutes; //the seconds are not expected so cast is nondestructive here.
            return data;
        }
    }
}