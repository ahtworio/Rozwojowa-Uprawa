using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // One day as the radio tells it. Certainty: 1 = this is what will happen, lower = more and more of a guess.
    public readonly record struct ForecastDay(RainIntensity Rain, double Temperature, double Certainty);

    // The radio. It reads the weather that is already generated, but the further ahead, the more often it gets the rain wrong.
    public static class Forecast
    {
        public const int Days = 14;             // today and the 13 days after it
        private const int CertainDays = 4;      // days ahead that are always right
        private const double DoubtPerDay = 0.08; // every day after that adds this much chance of a wrong forecast

        // The rolls depend only on the seed and the day, so reopening the radio or reloading the game never changes its mind.
        // A wrong day can only correct itself as it comes closer.
        public static List<ForecastDay> Read(SaveData data, int week)
        {
            var forecast = new List<ForecastDay>();
            var random = new Random(data.WeatherSeed + data.Cycle + 500_000); // far away from the seeds the weather itself uses
            int today = (week - 1) * 7;

            for (int day = 0; day < GameClock.CycleLength * 7 && day < today + Days; day++)
            {
                double roll = random.NextDouble();
                var guess = WeatherGenerator.RollRain(random, day);
                if (day < today) continue; // rolled only to keep the order

                var weather = data.Weather[day / 7];
                double doubt = Math.Max(0, day - today - CertainDays) * DoubtPerDay;
                double certainty = 1 - doubt;
                var rain = roll < doubt ? guess : weather.RainByDay[day % 7];

                // The temperature slides toward the usual one instead of jumping, or an odd number would give away which days are wrong
                double usual = WeatherGenerator.TypicalTemperature(day);
                forecast.Add(new ForecastDay(rain, usual + (weather.Temperature - usual) * certainty, certainty));
            }
            return forecast;
        }
    }
}
