using System.Text.Json;
using System.Text.Json.Serialization;

namespace Rozwojowa_Uprawa.src.Framework
{
    // Disk layout:
    //   %AppData%/Rozwojowa-Uprawa/saves/slot_1/20261202_153000_123.json   <- one save entry
    //                                         /20261202_160500_456.json
    //                                   slot_2/...
    public static class SaveManager
    {
        public const int CurrentVersion = 1; // bump when SaveData changes in a way old saves can't handle
        public const int SlotCount = 3;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        // Where saves live. Tests point this at a temp folder.
        public static string Root { get; set; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Rozwojowa-Uprawa", "saves");

        private static string SlotDir(int slot)
        {
            if (slot < 1 || slot > SlotCount) throw new ArgumentOutOfRangeException(nameof(slot));
            return Path.Combine(Root, $"slot_{slot}");
        }

        // ---------- writing ----------

        // Creates a new entry in the slot. Throws IOException / UnauthorizedAccessException
        // if the disk write fails, so the caller can tell the player.
        public static SaveEntry Save(int slot, string name, SaveData data, SaveKind kind = SaveKind.Manual)
        {
            var dir = SlotDir(slot);
            Directory.CreateDirectory(dir);

            var entry = new SaveEntry
            {
                Kind = kind,
                Name = name,
                SavedAt = DateTime.Now,
                Data = data,
                Slot = slot,
                FilePath = Path.Combine(dir, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.json")
            };

            // Write to a temp file first, then move it into place.
            // If the game crashes mid-write, the real file is never half-written.
            var temp = entry.FilePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(entry, JsonOptions));
            File.Move(temp, entry.FilePath, overwrite: true);
            return entry;
        }

        // Keeps only the newest 'keep' entries of a kind (use for autosaves / quicksaves)
        public static void Prune(int slot, SaveKind kind, int keep)
        {
            foreach (var old in ListEntries(slot).Where(e => e.Kind == kind).Skip(keep))
                Delete(old);
        }

        public static void Delete(SaveEntry entry)
        {
            if (File.Exists(entry.FilePath)) File.Delete(entry.FilePath);
        }

        public static void DeleteSlot(int slot)
        {
            var dir = SlotDir(slot);
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }

        // ---------- reading ----------

        // Newest first. Broken or too-new files are skipped, never thrown.
        public static List<SaveEntry> ListEntries(int slot)
        {
            var dir = SlotDir(slot);
            if (!Directory.Exists(dir)) return new List<SaveEntry>();

            return Directory.GetFiles(dir, "*.json")
                .Select(path => TryRead(path, slot))
                .OfType<SaveEntry>() // drops the nulls
                .OrderByDescending(e => e.SavedAt)
                .ToList();
        }

        public static SaveEntry? GetLatest(int slot) => ListEntries(slot).FirstOrDefault();

        // Newest entry across all slots - for a "Continue" button
        public static SaveEntry? GetLatestOverall() =>
            Enumerable.Range(1, SlotCount)
                .Select(GetLatest)
                .OfType<SaveEntry>()
                .OrderByDescending(e => e.SavedAt)
                .FirstOrDefault();

        public static bool SlotIsEmpty(int slot) => GetLatest(slot) == null;

        private static SaveEntry? TryRead(string path, int slot)
        {
            try
            {
                var entry = JsonSerializer.Deserialize<SaveEntry>(File.ReadAllText(path), JsonOptions);
                if (entry == null) return null;

                // saved by a newer version of the game: we can't know what's in it
                if (entry.Version > CurrentVersion) return null;

                entry = Migrate(entry);
                entry.FilePath = path;
                entry.Slot = slot;
                return entry;
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine($"Bad save file {path}: {ex.Message}");
                return null;
            }
        }

        // Upgrades old saves step by step. Add a block here whenever you bump CurrentVersion.
        private static SaveEntry Migrate(SaveEntry entry)
        {
            // Example for later:
            // if (entry.Version == 1) { entry.Data.NewField = 10; entry.Version = 2; }
            return entry;
        }
    }
}