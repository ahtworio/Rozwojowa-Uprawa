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
            // GAP 1: an autosave ALWAYS shows the translated autosave text, whatever Name says.
            //        You've had the key since forever (slots.saves.*). Why must this check come before
            //        you look at Name at all? Think about the "New game" files already on disk.
            if(Kind == SaveKind.Auto)
            {
                return Loc.Get("slots.saves.autosave");
            }
            // GAP 2: a manual save with no name shows something built from Data.Week, through a NEW key
            //        (put it next to the autosave one). "No name" is more than "". Find the string
            //        method that also catches null and spaces, and say why == "" isn't enough.
            if(Kind == SaveKind.Manual && String.IsNullOrWhiteSpace(Name))
            {
                return Loc.Format("slots.saves.saveName",Data.Week.ToString());
            }
            // GAP 3: everything else shows Name.
            //        Write it without a nested ternary. Your own project rules say what to think of those.
            return Name;
        }
    }
}