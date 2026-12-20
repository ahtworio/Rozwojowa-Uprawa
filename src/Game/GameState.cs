using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using System.Diagnostics;

namespace Rozwojowa_Uprawa.src.Game
{
    public class GameState
    {
        public GameClock Clock { get; } = new();
        public int Slot { get; private set; }
        private SaveData data = new();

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
            return true;
        }
        public SaveData ToSaveData()
        {
            data.Week = Clock.Week;
            data.TimeOfDayMinutes = (int)Clock.TimeOfDay.TotalMinutes; //the seconds are not expected so cast is nondestructive here.
            return data;
        }
    }
}