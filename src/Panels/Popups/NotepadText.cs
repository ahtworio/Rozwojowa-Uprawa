using Rozwojowa_Uprawa.src.Framework;
using Rozwojowa_Uprawa.src.Game;
using Rozwojowa_Uprawa.src.Panels.Gameplay;

namespace Rozwojowa_Uprawa.src.Panels
{
    // The bookmarks, from top to bottom
    public enum NotepadSection { Garden, Tools, Plants, Market }

    // What can stand on a page, from top to bottom. BookPainter knows what it looks like.
    public abstract record PageBlock;
    public record Paragraph(string Text) : PageBlock;
    public record Subheading(string Text) : PageBlock;
    public record ColorSample(Color Color, bool GoldRing, string Text) : PageBlock;
    public record PictureText(SoilPicture Picture, string Title, string Text, bool PictureOnRight) : PageBlock;

    // A patch of soil with a plant, weeds, both or neither. Plant: its color, null = no plant.
    public record SoilPicture(Color? Plant, double Growth, int Weeds);

    public record BookPage(string Title, List<PageBlock> Blocks);

    // Two pages side by side. The id finds them again when the book is written anew.
    public record Spread(string Id, NotepadSection Section, BookPage Left, BookPage Right);

    // What is written in the notepad. The rules of the game are always there, what plants and soil want has to be studied.
    // The numbers come straight from the rules, so the notepad can never lie about them.
    public static class NotepadText
    {
        public static string NameOf(string topic) => topic == GameState.SoilTopic ? Loc.Get("soil.name") : Loc.Get($"plant.{topic}");

        public static List<Spread> Write(GameState state)
        {
            var book = new List<Spread>
            {
                new("goal", NotepadSection.Garden,
                    Rules("goal", Grades.Passing),
                    Rules("season", GameClock.CycleLength, 100 * (1 - PlotWork.LeftoverQuality))),
                new("colors", NotepadSection.Garden, Colors(), Rules("reading", PlotSimulation.HarmlessWeeds)),
                Topic(state, GameState.SoilTopic),
            };
            if (!state.IsTutorial) // the tutorial explains its few tools itself
            {
                book.Add(new("jobs", NotepadSection.Tools,
                    Rules("jobs", PlotWork.StartMinutes, PlotWork.SowMinutes, PlotWork.HarvestMinutes, PlotWork.WeedMinutes, PlotWork.FieldWeedMinutes,
                        PlotWork.TillMinutes / 60, PlotWork.LoosenMinutes / 60, PlotWork.FertilizeMinutes / 60, Market.VisitMinutes / 60),
                    Rules("handling", 100 * PlotWork.HalfGrown)));
                book.Add(new("week", NotepadSection.Tools,
                    Rules("routine", SoilUnits.Moisture(GameState.TendWater)),
                    Rules("radio", Forecast.CertainDays)));
            }
            foreach (string topic in GameState.Topics)
            {
                if (topic != GameState.SoilTopic && state.IsKnown(topic)) book.Add(Topic(state, topic));
            }
            book.Add(new("weeds", NotepadSection.Plants, Weeds(), Rules("weedInfo", TilesWithNewWeed(10), TilesWithNewWeed(20))));
            if (!state.IsTutorial)
            {
                book.Add(new("market", NotepadSection.Market,
                    Rules("trading", Market.VisitMinutes / 60),
                    Rules("worth", PlotWork.QualityA, PlotWork.QualityB, FavouritesOf(Market.SeedStall), FavouritesOf(Market.Stalls[1]))));
            }
            return book;
        }

        private static BookPage Rules(string id, params object[] numbers) =>
            new(Loc.Get($"notepad.{id}.title"), [new Paragraph(Loc.Format($"notepad.{id}.text", numbers))]);

        private static BookPage Colors()
        {
            var samples = new List<PageBlock> { new ColorSample(PlotView.PlantColor("lettuce"), true, Loc.Get("notepad.colors.ripe")) };
            foreach (var problem in Enum.GetValues(typeof(Problem)).Cast<Problem>())
            {
                if (problem != Problem.None) samples.Add(new ColorSample(PlotView.ProblemColor(problem), false, Loc.Get($"notepad.colors.{problem}")));
            }
            return new BookPage(Loc.Get("notepad.colors.title"), samples);
        }

        // ---------- what can be studied: the soil and the plants ----------

        private static Spread Topic(GameState state, string topic)
        {
            var info = new BookPage(Loc.Get("notepad.info"), []);
            if (topic == GameState.SoilTopic)
            {
                AddStudied(info, state, topic);
                if (info.Blocks.Count == 0) info = new BookPage("", []); // nothing to study in the tutorial
                return new Spread(topic, NotepadSection.Garden, SoilPage(), info);
            }
            info.Blocks.Add(new Paragraph(Loc.Get($"notepad.{topic}.basics")));
            AddStudied(info, state, topic);
            return new Spread(topic, NotepadSection.Plants, Stages(topic), info);
        }

        // How it looks and how it feels in the hand
        private static BookPage SoilPage()
        {
            var page = new BookPage(NameOf(GameState.SoilTopic), []);
            (double Water, string Feel)[] samples = [(1.5, "dry"), (4.5, "crumbly"), (7, "moist"), (9, "soaked")];
            foreach (var (water, feel) in samples) page.Blocks.Add(new ColorSample(PlotView.SoilColor(water), false, Loc.Get($"soil.feel.{feel}")));
            page.Blocks.Add(new Paragraph(Loc.Get("notepad.soil.basics")));
            return page;
        }

        private static BookPage Stages(string plant)
        {
            var page = new BookPage(NameOf(plant), [new Subheading(Loc.Get("notepad.stages.title"))]);
            (string Id, double Growth)[] stages = [("seedling", 0), ("early", 0.35), ("late", 0.75), ("ripe", 1)];
            for (int i = 0; i < stages.Length; i++)
            {
                var (id, growth) = stages[i];
                var picture = new SoilPicture(PlotView.PlantColor(plant), growth, 0);
                page.Blocks.Add(new PictureText(picture, Loc.Get($"notepad.stages.{id}"), Loc.Get($"notepad.{plant}.{id}"), i % 2 == 1));
            }
            return page;
        }

        private static BookPage Weeds()
        {
            var healthy = PlotView.PlantColor("lettuce");
            var sick = PlotView.Mix(healthy, PlotView.ProblemColor(Problem.Weeds), 0.6);
            (string Id, SoilPicture Picture)[] pictures =
            [
                ("alone", new(null, 0, 1)),
                ("few", new(healthy, 0.6, PlotSimulation.HarmlessWeeds)),
                ("many", new(sick, 0.6, PlotSimulation.HarmlessWeeds + 2)),
                ("gone", new(healthy, 0.6, 0)),
            ];
            var page = new BookPage(Loc.Get("notepad.weeds.title"), []);
            for (int i = 0; i < pictures.Length; i++)
            {
                var (id, picture) = pictures[i];
                page.Blocks.Add(new PictureText(picture, Loc.Get($"notepad.weeds.{id}.title"), Loc.Format($"notepad.weeds.{id}.text", PlotSimulation.HarmlessWeeds), i % 2 == 1));
            }
            return page;
        }

        // Percent of the clean tiles that get a weed during one week
        private static double TilesWithNewWeed(double temperature) =>
            100 * (1 - Math.Pow(1 - PlotSimulation.WeedChancePerDegree * temperature, GameState.DaysInWeek));

        private static void AddStudied(BookPage page, GameState state, string topic)
        {
            if (!state.CanStudy(topic)) return;
            int weeks = state.WeeksStudied(topic);

            void Add(string text) => page.Blocks.Add(new Paragraph(text));
            if (weeks >= GameState.TipsAfter) Add(Loc.Get($"notepad.{topic}.tips"));
            if (weeks >= GameState.NumbersAfter) Add(topic == GameState.SoilTopic ? SoilNumbers() : PlantNumbers(Plants.All[topic]));

            foreach (var variety in Plants.All.Values)
            {
                if (variety.VarietyOf == topic && IsSold(state, variety)) Add(Loc.Get($"notepad.{variety.Id}"));
            }

            if (weeks < GameState.TipsAfter) Add(Loc.Plural("notepad.studyMore", GameState.TipsAfter - weeks));
            else if (weeks < GameState.NumbersAfter) Add(Loc.Plural("notepad.studyMore", GameState.NumbersAfter - weeks));
        }

        private static bool IsSold(GameState state, PlantType plant) =>
            state.Market.OffersOf(Market.SeedStall).Any(offer => offer.Key == PlotWork.SeedKey(plant.Id));

        private static string FavouritesOf(Stall stall) =>
            string.Join(", ", stall.Taste.Where(taste => taste.Value > 1).Select(taste => NameOf(taste.Key).ToLower(Loc.Culture)));

        private static string PlantNumbers(PlantType plant)
        {
            string text = Loc.Format("notepad.numbers",
                SoilUnits.Moisture(plant.Water.Min), SoilUnits.Moisture(plant.Water.Max),
                plant.Temperature.Min, plant.Temperature.Max,
                SoilUnits.Nitrogen(plant.Fertility),
                SoilUnits.Density(PlotSimulation.LooseEnough),
                plant.GrowthWeeks);
            if (plant.RipeningWater != plant.Water)
            {
                text += "\n" + Loc.Format("notepad.ripening", SoilUnits.Moisture(plant.RipeningWater.Min), SoilUnits.Moisture(plant.RipeningWater.Max));
            }
            return text;
        }

        private static string SoilNumbers() => Loc.Format("notepad.soil.numbers",
            SoilUnits.Moisture(0),
            SoilUnits.Moisture(PlotSimulation.FieldCapacity),
            SoilUnits.Density(PlotSimulation.LooseEnough),
            SoilUnits.Density(PlotWork.TilledCompactness),
            SoilUnits.Nitrogen(PlotWork.FertilizerStrength));
    }
}
