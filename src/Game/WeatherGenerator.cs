using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    public static class WeatherGenerator
    {
        // Data from IMGW-PIB normals 1991-2020: Warszawa, March..September
        private static readonly double[] MonthTemperature = { 3.2, 9.2, 14.3, 17.7, 19.7, 19.1, 14.0 };
        private static readonly double[] MonthRainDays = { 7.77, 6.83, 9.07, 9.13, 9.43, 8.20, 8.03 };  // >= 1 mm
        private static readonly double[] MonthRain5Days = { 1.93, 2.57, 3.77, 4.37, 4.93, 3.83, 3.00 };  // >= 5 mm
        private static readonly double[] MonthRain10Days = { 0.30, 0.87, 1.43, 2.00, 2.70, 1.70, 1.50 };  // >= 10 mm

        private const double DaysPerMonth = 30.5;
        private const double FirstMonthMiddle = -15.25; // mid-March, days from April 1st
        private const double Memory = 0.6;   // how much of last week's anomaly carries over
        private const double Spread = 3.5;   // placeholder, tune by printing a few summers

        // The value of a monthly table (March..September) at a day counted from April 1st, blended between month middles.
        private static double AtDay(double[] table, double day)
        {
            double p = (day - FirstMonthMiddle) / DaysPerMonth;
            int initialMonth = (int)p;
            double transition = p - initialMonth;

            return table[initialMonth] + (table[initialMonth + 1] - table[initialMonth]) * transition;
        }

        public static List<WeatherWeek> Generate(int seed, int cycle)
        {
            var random = new Random(seed + cycle);
            var weeks = new List<WeatherWeek>();
            double anomaly = 0;

            for (int week = 1; week <= GameClock.CycleLength; week++)
            {
                WeatherWeek weatherWeek = new WeatherWeek();
                double midWeekDay = (week - 1) * 7 + 3.5;
                anomaly = Memory * anomaly + (random.NextDouble()*2 - 1) * Spread;

                //temperature
                weatherWeek.Temperature = AtDay(MonthTemperature,midWeekDay) + anomaly;

                double drizzleDays = AtDay(MonthRainDays, midWeekDay);
                double rainDays = AtDay(MonthRain5Days, midWeekDay);
                double stormDays = AtDay(MonthRain10Days, midWeekDay);
                //precipitation
                for (int day = 0; day < weatherWeek.RainByDay.Length; day++)
                {
                    double roll = random.NextDouble() * DaysPerMonth; // rolls a day of the month
                    //and then runs it though a mask to assign rain intensity for a given day
                    //| storm \  rain  \    drizzle    \        none        |DaysPerMonth         
                    if (roll < stormDays) 
                    {
                        weatherWeek.RainByDay[day] = RainIntensity.Storm;
                        continue;
                    }
                    if (roll < rainDays)
                    {
                        weatherWeek.RainByDay[day] = RainIntensity.Rain;
                        continue;
                    }
                    if (roll < drizzleDays)
                    {
                        weatherWeek.RainByDay[day] = RainIntensity.Drizzle;
                        continue;
                    }
                    weatherWeek.RainByDay[day] = RainIntensity.None;
                }
                //adding the complete week to the list
                weeks.Add(weatherWeek);
            }

            return weeks;
        }
    }
}