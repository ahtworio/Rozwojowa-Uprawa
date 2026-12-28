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

            AddCheat("Clock: +1 hour", () => gameState.Clock.TrySpend(TimeSpan.FromHours(1)));
            AddCheat("Sleep (keeps the plan)", () =>
            {
                gameState.Sleep();
                gameState.AnswerEvent(false); // does nothing in a quiet week
            });
            AddCheat("Skip the tutorial / to the last week", () =>
            {
                if (gameState.IsTutorial) while (gameState.Sleep() == null) { }
                else gameState.Clock.TrySetClock(gameState.Clock.TimeOfDay, GameClock.CycleLength);
            });
            AddCheat("Give produce", () => gameState.GiveTestProduce());
            AddCheat("Study everything for a week", () => gameState.StudyEverything());
            AddCheat("Give seeds and fertilizer", () => gameState.GiveTestSupplies());
            foreach (var kind in Enum.GetValues<EventKind>()) AddCheat($"Event tonight: {kind}", () => gameState.ForceEvent(kind));
            devPanel.AddButton("Weather: print summer (12345, 0)", () => PrintSummer(WeatherGenerator.Generate(12345, 0)));
            devPanel.AddButton("Weather: same seed twice", CompareSameSeed);
            devPanel.AddButton("Weather: July over 100 cycles", CountJulyRain);
            devPanel.AddButton("Water: neglected bed (12345, 0)", PrintDrySummer);
            devPanel.AddButton("Water: drought over 100 summers", CountDryDays);
            devPanel.AddButton("Plants: 100 summers", PrintPlants);
        }

        // A button that changes the running game. There is none on the main menu, and during an event the week is only half over.
        private void AddCheat(string text, Action cheat)
        {
            devPanel.AddButton(text, () =>
            {
                if (!hudPanel.Visible || gameState.Event != null) return;
                cheat();
                RefreshAfterCheat();
            });
        }

        private void RefreshAfterCheat()
        {
            UpdateHudClock();
            if (bedPanel.Visible) ShowScreen(GameLocation.Bed);
            if (fieldPanel.Visible) ShowScreen(GameLocation.Field);
            if (yardPanel.Visible) ShowScreen(GameLocation.Yard);
            if (homePanel.Visible) ShowScreen(GameLocation.Home);
            if (marketPanel.Visible) ShowScreen(GameLocation.Market);
            devPanel.BringToFront();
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

        // One bed that nobody waters or tills: the water level after each day, and the compactness at the end of each week.
        private static void PrintDrySummer()
        {
            var plot = new Plot();
            var weeks = WeatherGenerator.Generate(12345, 0);
            for (int i = 0; i < weeks.Count; i++)
            {
                string levels = "";
                foreach (var rain in weeks[i].RainByDay)
                {
                    PlotSimulation.SimulateDay(plot, rain, weeks[i].Temperature);
                    levels += $"{plot.Water,6:F2}";
                }
                Debug.WriteLine($"Week {i + 1,2}: {levels}   compactness {plot.Compactness:F1}");
            }
        }

        // The same neglected bed over 100 summers: how many days it spends in drought, month by month.
        private static void CountDryDays()
        {
            string[] months = ["April", "May", "June", "July", "August"];
            int[] days = new int[months.Length];
            int[] dryDays = new int[months.Length];
            for (int cycle = 0; cycle < 100; cycle++)
            {
                var plot = new Plot();
                int day = 0;
                foreach (var week in WeatherGenerator.Generate(12345, cycle))
                {
                    foreach (var rain in week.RainByDay)
                    {
                        PlotSimulation.SimulateDay(plot, rain, week.Temperature);
                        int month = Math.Min((int)(day / 30.5), months.Length - 1); // the very last day is September 1st, counted as August
                        days[month]++;
                        if (plot.Water < PlotSimulation.DroughtLevel) dryDays[month]++;
                        day++;
                    }
                }
            }
            for (int i = 0; i < months.Length; i++)
            {
                Debug.WriteLine($"{months[i]}: {100.0 * dryDays[i] / days[i]:F1}% of days in drought");
            }
        }

        // Every plant alone in a bed, over 100 summers: neglected, watered full once a week, and watered + tilled every 5 weeks.
        private static void PrintPlants()
        {
            (string Plant, int SowWeek)[] tests = [("radish", 1), ("lettuce", 1), ("lettuce", 10), ("onion", 1), ("bean", 1), ("bean", 7)];
            foreach (var (plant, sowWeek) in tests)
            {
                Debug.WriteLine($"{plant}, sown in week {sowWeek}");
                Debug.WriteLine($"   neglected:       {GrowMany(plant, sowWeek, false, false)}");
                Debug.WriteLine($"   watered:         {GrowMany(plant, sowWeek, true, false)}");
                Debug.WriteLine($"   watered, tilled: {GrowMany(plant, sowWeek, true, true)}");
            }
        }

        private static string GrowMany(string plant, int sowWeek, bool water, bool till)
        {
            int ripe = 0;
            double weekSum = 0, qualitySum = 0;
            for (int cycle = 0; cycle < 100; cycle++)
            {
                var weeks = WeatherGenerator.Generate(12345, cycle);
                var plot = new Plot();
                var crop = new PlantedCrop { Plant = plant };
                for (int week = 1; week <= weeks.Count; week++)
                {
                    if (week == sowWeek) plot.Crops.Add(crop);
                    if (till && week % 5 == 1) plot.Compactness = 20;
                    bool onionDrying = plant == "onion" && crop.Growth >= 0.8; // a good gardener stops watering here
                    if (water && !onionDrying) plot.Water = Math.Max(plot.Water, PlotSimulation.FieldCapacity);

                    foreach (var rain in weeks[week - 1].RainByDay)
                    {
                        PlotSimulation.SimulateDay(plot, rain, weeks[week - 1].Temperature);
                    }
                    if (crop.Growth < 1) continue;
                    ripe++;
                    weekSum += week;
                    qualitySum += crop.Quality;
                    break;
                }
            }
            if (ripe == 0) return "never ripe";
            return $"ripe in {ripe}% of summers, around week {weekSum / ripe:F1}, quality {qualitySum / ripe:F1}";
        }
    }
}
#endif