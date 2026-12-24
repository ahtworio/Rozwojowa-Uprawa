using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    public class GameState
    {
        public GameClock Clock { get; } = new();
        public int Slot { get; private set; }
        private SaveData data = new();
        public PlotWork BedWork { get; private set; } = null!; // set by TryLoad, and no game screen opens before a load
        public WeatherWeek CurrentWeather => data.Weather[Math.Min(Clock.Week, GameClock.CycleLength) - 1]; // weeks count from 1, lists from 0

        //slots are re-read from disk on every Setup(), so stale entries get replaced.
        public bool TryLoad(SaveEntry entry) 
        {
            if (!Clock.TrySetClock(TimeSpan.FromMinutes(entry.Data.TimeOfDayMinutes), entry.Data.Week)) return false;
            Slot = entry.Slot;
            data = entry.Data;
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
            return true;
        }

        // Ends the played day: the whole week happens to every plot, then the next week starts.
        public void Sleep()
        {
            foreach (RainIntensity rain in CurrentWeather.RainByDay)
            {
                foreach (Plot plot in data.Plots)
                {
                    PlotSimulation.SimulateDay(plot,rain,CurrentWeather.Temperature);
                }
            }
            Clock.AdvanceWeek();
        }

        // Dev panel only, until the starter pack exists.
        public void GiveTestSupplies()
        {
            foreach (string plant in Plants.All.Keys) data.Inventory[PlotWork.SeedKey(plant)] = PlotWork.Columns * PlotWork.Rows;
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