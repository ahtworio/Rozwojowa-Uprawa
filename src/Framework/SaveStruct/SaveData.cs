namespace Rozwojowa_Uprawa.src.Framework.SaveStruct
{
    public enum PlotKind {Bed, Field}
    public enum RoutineKind {Study,Tend}
    public enum RainIntensity {None, Drizzle, Rain, Storm}
    public enum EventKind {Slugs, Frost, Hail, Mole, Neighbour, Fair}

    public class PlantedCrop
    {
        public string Plant { get; set; } = "";   // id of the plant type, same idea as the Inventory keys
        public int X { get; set; }
        public int Y { get; set; }
        public double Growth { get; set; }
        public double Quality { get; set; } = 10; //i hope from 1 - 10 is enough
    }

    public class Plot
    {
        public PlotKind Kind { get; set; }
        public List<PlantedCrop> Crops { get; set; } = new();
        public List<int> Weeds { get; set; } = new(); // tile numbers, counted row by row: y * columns + x
        public double Water { get; set; } = 5.0;
        public double Compactness { get; set; } = 50;
        public bool LooseTop { get; set; } // loosened since the last proper rain, so it dries out slower
        public double Fertility { get; set; } = 75;
    }

    public class WeatherWeek
    {
        public RainIntensity[] RainByDay { get; set; } = new RainIntensity[7];
        public double Temperature { get; set; } = 21;
    }

    public class HarvestRecord
    {
        public int Cycle { get; set; }
        public int Week { get; set; }
        public string Plant { get; set; } = "";
        public double Quality { get; set; }
        public int Count { get; set; }
    }

    // Everything the game needs to remember.
    // Rules that keep saves safe:
    //  - plain public properties with get/set (the JSON serializer needs them)
    //  - give new properties a sensible default so old saves still load
    //  - never rename or remove a property without bumping SaveManager.CurrentVersion
    public class SaveData
    {
        public int Cycle { get; set; } = 0;
        public List<Plot> Plots { get; set; } = new();
        public int Week { get; set; } = 1;
        public int TimeOfDayMinutes { get; set; } = 360;
        public Dictionary<string, int> Inventory { get; set; } = new();
        public List<WeatherWeek> Weather { get; set; } = new();
        public List<HarvestRecord> HarvestLog { get; set; } = new();
        public Dictionary<string, int> Knowledge { get; set; } = new();
        public RoutineKind? Routine { get; set; }   // null = not chosen yet
        public string? StudyPlant { get; set; }   // only used when Routine == Study
        public Dictionary<string, decimal> StallOffer { get; set; } = new();
        public List<EventKind> Events { get; set; } = new(); // what already stopped a week this season
        public int WeatherSeed { get; set; } = Random.Shared.Next();
    }
}