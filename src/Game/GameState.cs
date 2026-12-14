using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using static System.Windows.Forms.AxHost;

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