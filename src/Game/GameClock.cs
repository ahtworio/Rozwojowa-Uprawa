using System.Diagnostics;

namespace Rozwojowa_Uprawa.src.Game
{
    public class GameClock
    {
        public const int CycleLength = 22;
        public const int DayStartHour = 6;
        public const int DayEndHour = 22;
        public int Week { get; private set; }
        public TimeSpan TimeOfDay { get; private set; }
        public int PlayedDay { get; private set; } // counts every new day and never repeats, unlike Week, which starts over each season. Not saved.

        public int WeeksLeft => (CycleLength - Week);

        public GameClock()
        {
            Reset();
        }
        public void Reset()
        {
            PlayedDay++;
            Week = 1;
            TimeOfDay = TimeSpan.FromHours(DayStartHour);
        }
        public bool TrySetClock(TimeSpan timeOfDay, int week)
        {
            if (IsInvalid(timeOfDay, week)) return false;
            TimeOfDay = timeOfDay;
            Week = week;
            return true;
        }
        public static bool IsInvalid(TimeSpan timeOfDay, int week)
        {
            return (week < 1 || timeOfDay > TimeSpan.FromHours(DayEndHour) || timeOfDay < TimeSpan.FromHours(DayStartHour));
        }

        public bool TrySpend(TimeSpan cost)
        {
            if (TimeOfDay+cost <= TimeSpan.FromHours(DayEndHour))
            {
                TimeOfDay += cost;
                return true;
            }
            Debug.WriteLine("Tried spending more time than allowed");
            return false;
        }
        public void AdvanceWeek() { 
            PlayedDay++;
            Week += 1;
            TimeOfDay = TimeSpan.FromHours(DayStartHour);
        }
    }
}
