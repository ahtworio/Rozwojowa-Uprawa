using Rozwojowa_Uprawa.src.Framework;
using System.Text.Json.Serialization;

namespace Rozwojowa_Uprawa.src.Framework.SaveStruct
{
    public enum SaveKind { Manual, Auto}

    // One file on disk = one save entry. A slot (one playthrough) holds many of these.
    public class SaveEntry
    {
        public int Version { get; set; } = SaveManager.CurrentVersion;
        public SaveKind Kind { get; set; } = SaveKind.Manual;
        public string Name { get; set; } = "";
        public DateTime SavedAt { get; set; }
        public SaveData Data { get; set; } = new();

        // Where the entry lives on disk. Not written into the file itself.
        [JsonIgnore] public string FilePath { get; set; } = "";
        [JsonIgnore] public int Slot { get; set; }

        public string GetDisplayName()
        {
            if(Kind == SaveKind.Auto)
            {
                return Loc.Get("slots.saves.autosave");
            }
            if(Kind == SaveKind.Manual && String.IsNullOrWhiteSpace(Name))
            {
                return Loc.Format("slots.saves.saveName",Data.Week.ToString());
            }
            return Name;
        }
    }
}