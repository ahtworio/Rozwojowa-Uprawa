namespace Rozwojowa_Uprawa.src.Framework.SaveStruct
{
    public enum PlotKind {Bed, Field}

    public class PlantedCrop
    {
        public string Plant { get; set; } = "";   // id of the plant type, same idea as the Inventory keys
        public int X { get; set; }
        public int Y { get; set; }
        // growth state will come when growth model exists.
    }

    public class Plot
    {
        public PlotKind Kind { get; set; }
        public List<PlantedCrop> Crops { get; set; } = new();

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
    }
}