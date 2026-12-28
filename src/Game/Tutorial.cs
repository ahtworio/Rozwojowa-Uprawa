using Rozwojowa_Uprawa.src.Framework.SaveStruct;

namespace Rozwojowa_Uprawa.src.Game
{
    // Every step is one button the player learns, in the order the buttons are introduced. Sleep comes back at the end of each day.
    public enum TutorialStep { Radio, Till, Fertilize, Sow, Sleep, Inspect, Notepad, Water, Weed, Harvest, Chest, Market }

    public enum ButtonLock { Open, Locked, Hidden }

    // Leads through the first, short season in three played days: sow, save the thirsty plants, harvest.
    // The current step is read from the plants, the soil and the chest, so it needs no place in the save and can't disagree with them.
    public class Tutorial(GameState state)
    {
        public const int Seed = 3220;           // a mild spring with a dry start, and weeds: the same for everyone
        public const double ThirstyWater = 1.5; // the soil on the second day
        private const double WateredWell = 7;
        private static readonly TimeSpan LongestJob = TimeSpan.FromHours(4.5);

        // Looking at something leaves no trace in the save. After a reload the player just looks again.
        private readonly HashSet<TutorialStep> seen = new();
        public void Saw(TutorialStep step) => seen.Add(step);

        private PlotWork Bed => state.BedWork;
        private bool HasRoom => Bed.Plot.Crops.Count < PlotWork.TilesOf(PlotKind.Bed);
        private bool CanSow => HasRoom && Bed.CountOf(PlotWork.SeedKey("radish")) > 0;

        public int Day
        {
            get
            {
                if (Bed.Plot.Crops.Count > 0 && Bed.Plot.Crops.All(crop => crop.Growth >= 1)) return 3; // weeds make some ripen later
                if (CanSow) return 1;
                if (state.IsLastDay) return 3;
                return state.Clock.Week == 1 ? 1 : 2;
            }
        }

        public TutorialStep Step
        {
            get
            {
                // no time left for a big job (an old save): sleep, and go on tomorrow
                if (state.Clock.TimeOfDay + LongestJob > TimeSpan.FromHours(GameClock.DayEndHour)) return TutorialStep.Sleep;

                switch (Day)
                {
                    case 1: return SowingStep();
                    case 2: return ThirstyStep();
                    default: return HarvestStep();
                }
            }
        }

        private TutorialStep SowingStep()
        {
            bool untouched = Bed.Plot.Crops.Count == 0 && Bed.Plot.Compactness > PlotWork.TilledCompactness;
            if (untouched && !seen.Contains(TutorialStep.Radio)) return TutorialStep.Radio;
            if (Bed.Plot.Weeds.Count > 0) return TutorialStep.Weed; // only in old saves: nothing can be tilled or sown before that
            if (untouched) return TutorialStep.Till;
            if (Bed.CountOf(PlotWork.FertilizerKey) > 0 && Bed.Plot.Fertility < 100) return TutorialStep.Fertilize;
            return CanSow ? TutorialStep.Sow : TutorialStep.Sleep;
        }

        private TutorialStep ThirstyStep()
        {
            if (Bed.Plot.Water >= WateredWell) return Bed.Plot.Weeds.Count > 0 ? TutorialStep.Weed : TutorialStep.Sleep;
            if (!seen.Contains(TutorialStep.Inspect)) return TutorialStep.Inspect;
            if (!seen.Contains(TutorialStep.Notepad)) return TutorialStep.Notepad;
            return TutorialStep.Water;
        }

        private TutorialStep HarvestStep()
        {
            if (Bed.Plot.Crops.Count > 0) return TutorialStep.Harvest;
            if (state.Market.HasDealt || !state.Market.HasProduce) return TutorialStep.Sleep;
            return seen.Contains(TutorialStep.Chest) ? TutorialStep.Market : TutorialStep.Chest;
        }

        // ---------- what the buttons ask ----------

        public ButtonLock LockOf(TutorialStep button)
        {
            if (!state.IsTutorial || button == Step) return ButtonLock.Open;
            return Closed(button <= NewestButton);
        }

        // A way to another place: the player may only go where the next step happens
        public ButtonLock LockOf(GameLocation place)
        {
            if (!state.IsTutorial || place == PlaceOf(Step)) return ButtonLock.Open;
            return Closed(Enum.GetValues<TutorialStep>().Any(step => step <= NewestButton && PlaceOf(step) == place));
        }

        public ButtonLock LockOfBack(GameLocation here)
        {
            if (!state.IsTutorial) return ButtonLock.Open;
            if (PlaceOf(Step) is { } goal && goal != here) return ButtonLock.Open;
            return Closed(NewestButton > TutorialStep.Radio);
        }

        private static ButtonLock Closed(bool introduced)
        {
            return introduced ? ButtonLock.Locked : ButtonLock.Hidden;
        }

        // The last button introduced so far. At bedtime, that is the last one of the day.
        private TutorialStep NewestButton
        {
            get
            {
                if (Step != TutorialStep.Sleep) return Step;
                switch (Day)
                {
                    case 1: return TutorialStep.Sleep;
                    case 2: return TutorialStep.Weed;
                    default: return TutorialStep.Market;
                }
            }
        }

        // null = the button is always on screen
        private static GameLocation? PlaceOf(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.Radio:
                case TutorialStep.Sleep: return GameLocation.Home;
                case TutorialStep.Notepad: return null;
                case TutorialStep.Chest: return GameLocation.Yard;
                case TutorialStep.Market: return GameLocation.Market;
                default: return GameLocation.Bed;
            }
        }
    }
}
