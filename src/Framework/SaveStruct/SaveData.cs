namespace Rozwojowa_Uprawa.src.Framework.SaveStruct
{
    // Everything the game needs to remember. Replace the example fields with your own.
    // Rules that keep saves safe:
    //  - plain public properties with get/set (the JSON serializer needs them)
    //  - give new properties a sensible default so old saves still load
    //  - never rename or remove a property without bumping SaveManager.CurrentVersion
    public class SaveData
    {
        public int Day { get; set; } = 1;
        public int Money { get; set; } = 0;
        public Dictionary<string, int> Inventory { get; set; } = new();
    }
}