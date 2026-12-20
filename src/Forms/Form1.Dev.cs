#if DEBUG
using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;
using Rozwojowa_Uprawa.src.Panels;
using System.Diagnostics;

namespace Rozwojowa_Uprawa
{
    // The debug-only half of Form1: the dev panel and its tests. Doesn't exist in Release builds.
    public partial class Form1
    {
        private readonly DevPanel devPanel = new();

        private void SetupDevPanel()
        {
            devPanel.Visible = false;
            devPanel.CloseRequested += (s, e) => devPanel.Dismiss();
            Controls.Add(devPanel);

            devPanel.AddButton("Clock: +1 hour", () =>
            {
                gameState.Clock.TrySpend(TimeSpan.FromHours(1));
                UpdateHudClock();
            });
            devPanel.AddButton("Clock: next week", () =>
            {
                gameState.Clock.AdvanceWeek();
                UpdateHudClock();
            });
            devPanel.AddButton("Weather: print summer (12345, 0)", () => PrintSummer(WeatherGenerator.Generate(12345, 0)));
            devPanel.AddButton("Weather: same seed twice", CompareSameSeed);
            devPanel.AddButton("Weather: July over 100 cycles", CountJulyRain);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9)
            {
                if (devPanel.Visible)
                {
                    devPanel.Dismiss();
                }
                else
                {
                    devPanel.SetBounds(0, 0, devPanel.Width, ClientSize.Height); // left edge, full height
                    devPanel.Open(this, backdrop: false);                        // no backdrop: the game stays visible
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static void PrintSummer(List<WeatherWeek> weeks)
        {
            for (int i = 0; i < weeks.Count; i++)
            {
                Debug.WriteLine($"Week {i + 1}: {weeks[i].Temperature:F1} °C  {string.Join(" ", weeks[i].RainByDay)}");
            }
        }

        // Same seed and cycle must give a bit-for-bit identical summer, so == on the doubles is the right test.
        private static void CompareSameSeed()
        {
            var first = WeatherGenerator.Generate(12345, 0);
            var second = WeatherGenerator.Generate(12345, 0);
            bool identical = true;
            for (int i = 0; i < first.Count; i++)
            {
                if (first[i].Temperature != second[i].Temperature || !first[i].RainByDay.SequenceEqual(second[i].RainByDay))
                {
                    Debug.WriteLine($"MISMATCH in week {i + 1}");
                    identical = false;
                }
            }
            if (identical) Debug.WriteLine("Same seed twice: identical");
        }

        // Weeks 15-18 are July (list indexes 14-17). Compare with DESIGN's table: about 70 / 15 / 7 / 8 %.
        private static void CountJulyRain()
        {
            const int days = 100 * 4 * 7;
            int[] counters = new int[4];
            for (int cycle = 0; cycle < 100; cycle++)
            {
                var weeks = WeatherGenerator.Generate(12345, cycle);
                for (int i = 14; i < 18; i++)
                {
                    foreach (var day in weeks[i].RainByDay) counters[(int)day]++;
                }
            }
            Debug.WriteLine($"July over 100 cycles: dry {100.0 * counters[0] / days:F1}%, drizzle {100.0 * counters[1] / days:F1}%, rain {100.0 * counters[2] / days:F1}%, storm {100.0 * counters[3] / days:F1}%");
        }
    }
}
#endif
