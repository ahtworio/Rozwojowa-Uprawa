using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // What the last sleep of a cycle brings
    public record CycleResult(int Cycle, double Grade);

    public class GameState
    {
        public const int LastCycle = 2; // 0 = the tutorial, 1 and 2 are graded
        private const double TendWater = 5; // tending never lets the bed get drier than this; placeholder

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
        public PlotWork FieldWork { get; private set; } = null!; // same
        public Market Market { get; private set; } = null!;  // same
        public Tutorial Tutorial { get; private set; } = null!; // same
        public WeatherWeek CurrentWeather => data.Weather[Math.Min(Clock.Week, GameClock.CycleLength) - 1]; // weeks count from 1, lists from 0

        public int Cycle => data.Cycle;
        public bool IsTutorial => data.Cycle == 0;
        private int Seed => IsTutorial ? Tutorial.Seed : data.WeatherSeed;
        public bool HasField => data.Cycle >= 2; // before that it just lies there, resting and getting hard
        public bool IsAnythingGrowing => data.Plots.Any(plot => plot.Crops.Count > 0);
        public bool IsGameOver => data.Cycle > LastCycle;
        // Sleeping now ends the cycle. The tutorial is over once its radishes are sown and out of the ground again.
        public bool IsLastDay => Clock.Week >= GameClock.CycleLength
            || (IsTutorial && BedWork.Plot.Crops.Count == 0 && BedWork.CountOf(PlotWork.SeedKey("radish")) == 0);

        // What happens on the six automatic days. Stays the same until the player picks something else.
        public RoutineKind? Routine => data.Routine;
        public string? StudyPlant => data.StudyPlant;

        // What has a page in the notepad: the soil, and every plant except for varieties, which share a page with the plant they come from
        public const string SoilTopic = "soil";
        public static readonly string[] Topics = [SoilTopic, .. Plants.All.Values.Where(plant => plant.VarietyOf == null).Select(plant => plant.Id)];
        public bool IsKnown(string topic) => topic == SoilTopic || Plants.All[topic].IsKnownIn(data.Cycle);
        public bool CanStudy(string topic) => !IsTutorial && IsKnown(topic);

        // Weeks of study a page of the notepad needs: words come first, exact numbers last. Placeholders, tune by play-testing.
        public const int TipsAfter = 1;
        public const int NumbersAfter = 4;
        public int WeeksStudied(string topic) => data.Knowledge.GetValueOrDefault(topic);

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
            Event = null;
            forcedEvent = null;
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
                data.Weather = WeatherGenerator.Generate(Seed, data.Cycle);
            }

            BedWork = new PlotWork(Clock, FindOrAddPlot(PlotKind.Bed), data);
            FieldWork = new PlotWork(Clock, FindOrAddPlot(PlotKind.Field), data);
            Market = new Market(Clock, data);
            Tutorial = new Tutorial(this);
            // nothing chosen yet, or a broken choice in a hand-edited save
            bool canStudy = Topics.Contains(data.StudyPlant) && CanStudy(data.StudyPlant!);
            if (data.Routine != RoutineKind.Study || !canStudy) data.Routine = RoutineKind.Tend;
            return true;
        }

        private Plot FindOrAddPlot(PlotKind kind)
        {
            var plot = data.Plots.Find(plot => plot.Kind == kind);
            if (plot == null) // a new game, or a save from before there was a field
            {
                plot = new Plot { Kind = kind };
                if (kind == PlotKind.Field) plot.Compactness = 70; // nobody tilled it for years; placeholder
                data.Plots.Add(plot);
            }
            return plot;
        }

        public void ChooseRoutine(RoutineKind routine, string? studyPlant = null)
        {
            data.Routine = routine;
            data.StudyPlant = studyPlant;
        }

        public List<ForecastDay> ThisWeek() => CurrentWeather.RainByDay.Select(rain => new ForecastDay(rain, CurrentWeather.Temperature, 1)).ToList();
        public List<ForecastDay> ListenToRadio() => Forecast.Read(data, Seed, Clock.Week);
        public double GradeOf(int cycle) => Grades.ForCycle(data, cycle);
        public double AverageGrade => Grades.Average(data);

        // Ends the played day. Usually the week passes; on the last day of a cycle, the cycle ends and its result comes back.
        public CycleResult? Sleep()
        {
            var forced = forcedEvent;
            forcedEvent = null; // the button said "tonight", so it doesn't wait for a better night
            if (IsLastDay) return EndCycle();
            if (!IsTutorial && RollEvent(forced) is { } roll)
            {
                (Event, EventDay) = roll;
                LiveThroughDays(0, EventDay);
                return null; // the rest of the week waits for AnswerEvent
            }

            int tutorialDay = Tutorial.Day; // before the week changes it
            PassWeek();
            if (IsTutorial && IsAnythingGrowing) SkipQuietWeeks(tutorialDay);
            return null;
        }

        private void PassWeek()
        {
            LiveThroughDays(0, DaysInWeek);
            Clock.AdvanceWeek();
        }

        // ---------- events ----------

        // Set = the week stopped in the middle, and the player has to answer. Never in a save: the game is only saved on played days.
        public EventKind? Event { get; private set; }
        public int EventDay { get; private set; } // 0 = the played day

        // Fixed luck like the weeds, so going to sleep again after a reload brings the same event
        private (EventKind, int)? RollEvent(EventKind? forced)
        {
            if (forced is { } kind) return (kind, 3);
            return WeekEvents.Roll(data, Clock.Week, HasField, EventLuck());
        }

        // One list of lucky numbers per season, and each week takes its own from it.
        // Seeds that differ only by the week would not be random enough: their first rolls follow a pattern.
        private Random EventLuck()
        {
            var season = new Random(Seed + data.Cycle + 700_000);
            for (int week = 1; week < Clock.Week; week++) season.Next();
            return new Random(season.Next());
        }

        // Finishes the week. Returns the number the message about it shows: hurt plants or goodwill.
        public int AnswerEvent(bool help)
        {
            if (Event is not { } kind) return 0;

            int number;
            if (help) number = WeekEvents.Help(kind, data);
            else number = WeekEvents.Ignore(kind, data, HasField, EventLuck());

            Event = null;
            data.Events.Add(kind);
            LiveThroughDays(EventDay, DaysInWeek);
            Clock.AdvanceWeek();
            if (help) Clock.TrySpend(TimeSpan.FromHours(WeekEvents.HoursOf(kind)));
            return number;
        }

        // The tutorial only plays the days that have something new to show
        private void SkipQuietWeeks(int tutorialDay)
        {
            if (tutorialDay == 1)
            {
                PassWeek();
                BedWork.Plot.Water = Tutorial.ThirstyWater;
                return;
            }
            while (!IsLastDay && Tutorial.Day == 2)
            {
                BedWork.Plot.Weeds.Clear(); // the player just learned to weed, so the skipped weeks were good ones
                PassWeek();
            }
        }

        // Call at the start of a day. A player with nothing growing and no way to get seeds finds a pack on the doorstep.
        public bool TryRescue()
        {
            if (IsTutorial || IsAnythingGrowing || !Market.CantGetSeeds()) return false;
            var pack = Market.OffersOf(Market.SeedStall)[0];
            data.Inventory[pack.Key] = data.Inventory.GetValueOrDefault(pack.Key) + pack.Count;
            return true;
        }

        public const int DaysInWeek = 7;

        private void LiveThroughDays(int first, int end)
        {
            // fixed luck, so reloading a save can't give a cleaner week
            var luck = new Random(Seed + 1000 * data.Cycle + Clock.Week + 100_000 * first);
            for (int day = first; day < end; day++)
            {
                foreach (Plot plot in data.Plots)
                {
                    // the first day was the played one, the routine starts after it
                    // and one person can only tend the bed, the field is on its own
                    if (day > 0 && data.Routine == RoutineKind.Tend && plot.Kind == PlotKind.Bed) plot.Water = Math.Max(plot.Water, TendWater);
                    PlotSimulation.SimulateDay(plot, CurrentWeather.RainByDay[day], CurrentWeather.Temperature);
                    // before the field belongs to the player, somebody mows it
                    if (plot.Kind == PlotKind.Bed || HasField) PlotSimulation.SpreadWeeds(plot, CurrentWeather.Temperature, luck);
                }
            }
            if (end == DaysInWeek && data.Routine == RoutineKind.Study && data.StudyPlant is { } plant)
            {
                data.Knowledge[plant] = data.Knowledge.GetValueOrDefault(plant) + 1;
            }
        }

        private CycleResult EndCycle()
        {
            BedWork.CollectLeftovers();
            FieldWork.CollectLeftovers();
            var result = new CycleResult(data.Cycle, Grades.ForCycle(data, data.Cycle, Math.Min(Clock.Week, GameClock.CycleLength)));

            data.Cycle++;
            data.Events.Clear();
            Clock.Reset();
            if (!IsGameOver)
            {
                data.Weather = WeatherGenerator.Generate(Seed, data.Cycle);
                AddStarterPack(data);
            }
            return result;
        }

        // Dev panel only
        public void GiveTestSupplies()
        {
            foreach (var plant in Plants.All.Values)
            {
                if (plant.IsKnownIn(data.Cycle)) data.Inventory[PlotWork.SeedKey(plant.Id)] = PlotWork.TilesOf(HasField ? PlotKind.Field : PlotKind.Bed);
            }
            data.Inventory[PlotWork.FertilizerKey] = 3;
        }

        // Dev panel only
        public void GiveTestProduce()
        {
            foreach (var plant in Plants.All.Values)
            {
                if (plant.VarietyOf != null) continue;
                foreach (string group in PlotWork.QualityGroups) data.Inventory[PlotWork.ProduceKey(plant.Id, group)] = 10;
            }
        }

        // Dev panel only: what stops the next week, whatever the season and the weather
        private EventKind? forcedEvent;
        public void ForceEvent(EventKind kind) => forcedEvent = kind;

        // Dev panel only
        public void StudyEverything()
        {
            foreach (string topic in Topics) data.Knowledge[topic] = WeeksStudied(topic) + 1;
        }

        public SaveData ToSaveData()
        {
            data.Week = Clock.Week;
            data.TimeOfDayMinutes = (int)Clock.TimeOfDay.TotalMinutes; //the seconds are not expected so cast is nondestructive here.
            return data;
        }
    }
}