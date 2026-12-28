using Rozwojowa_Uprawa.src.Framework.SaveStruct;
using Rozwojowa_Uprawa.src.Game;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Rozwojowa_Uprawa.src.Framework
{
    // Disk layout:
    //   %AppData%/Rozwojowa-Uprawa/saves/slot_1/20261202_153000_123_a1b2c3.json   <- one save entry
    //                                         /20261202_153000_456_a1b2c3.json
    //                                   slot_2/...
    public static class SaveManager
    {
        public const int CurrentVersion = 3; // bump when SaveData changes in a way old saves can't handle
        public const int SlotCount = 3;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            RespectNullableAnnotations = true,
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

            var now = DateTime.UtcNow;                              // captured once: timestamp and file name agree
            var unique = Guid.NewGuid().ToString("N")[..6];         // keeps two saves from the same millisecond apart
            var entry = new SaveEntry
            {
                Kind = kind,
                Name = name,
                SavedAt = now,
                Data = data,
                Slot = slot,
                FilePath = Path.Combine(dir, $"{now:yyyyMMdd_HHmmss_fff}_{unique}.json")
            };

            // Write to a temp file first, then move it into place.
            // overwrite: false, so an impossible collision fails loudly instead of eating a save.
            var temp = entry.FilePath + ".tmp";
            try
            {
                File.WriteAllText(temp, JsonSerializer.Serialize(entry, JsonOptions));
                File.Move(temp, entry.FilePath, overwrite: false);
            }
            finally
            {
                File.Delete(temp); // after a successful move there is nothing left to delete, and that's fine
            }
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
            if (!Directory.Exists(dir))
                return new List<SaveEntry>();

            var entries = new List<SaveEntry>();
            var files = Directory.GetFiles(dir, "*.json");

            foreach (var path in files)
            {
                var entry = TryRead(path, slot);
                if (entry is not null)
                    entries.Add(entry);
            }

            entries.Sort((a, b) => b.SavedAt.CompareTo(a.SavedAt));
            return entries;
        }

        // File names start with a timestamp, so the newest file sorts last.
        // Parse from the newest and stop at the first one that is readable.
        public static SaveEntry? GetLatest(int slot)
        {
            var dir = SlotDir(slot);
            if (!Directory.Exists(dir))
                return null;

            var files = Directory.GetFiles(dir, "*.json");
            Array.Sort(files, StringComparer.Ordinal);
            Array.Reverse(files);

            foreach (var path in files)
            {
                var entry = TryRead(path, slot);
                if (entry is not null)
                    return entry;
            }

            return null;
        }

        // Newest entry across all slots - for a "Continue" button
        public static SaveEntry? GetLatestOverall()
        {
            SaveEntry? latest = null;

            for (var slot = 1; slot <= SlotCount; slot++)
            {
                var entry = GetLatest(slot);

                if (entry is not null && (latest is null || entry.SavedAt > latest.SavedAt))
                {
                    latest = entry;
                }
            }

            return latest;
        }

        public static bool SlotIsEmpty(int slot) => GetLatest(slot) == null;

        private static SaveEntry? TryRead(string path, int slot)
        {
            try
            {
                var entry = JsonSerializer.Deserialize<SaveEntry>(File.ReadAllText(path), JsonOptions);
                if (entry == null) return null;

                // saved by a newer version of the game: we can't know what's in it
                if (entry.Version > CurrentVersion) return null;
                if (!IsUsable(entry)) return null;
                entry.SavedAt = entry.SavedAt.ToUniversalTime(); // one clock for sorting, whatever the file says
                entry = Migrate(entry);
                Repair(entry.Data);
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
        // The deserializer throws on nulls in non-nullable properties before they even get here,so we are left to handle fields that don't trip it.
        // a missing "SavedAt" would silently become "default". so we reject it
        // GameClock with time set outside of 6:00 - 22:00 or week below 1 cannot be handled by the game as it is.
        private static bool IsUsable(SaveEntry entry)
        {
            if (entry.SavedAt == default) return false;    // can't be ordered, so it can't be trusted
            if (GameClock.IsInvalid(TimeSpan.FromMinutes(entry.Data.TimeOfDayMinutes),entry.Data.Week)) return false; // would break continue so we hide it
            return true;
        }
        // Mends what a hand-edited save can get past the deserializer. Done here, because the save cards draw the bed before the game is loaded.
        private static void Repair(SaveData data)
        {
            data.HarvestLog.RemoveAll(record => record == null);
            data.Plots.RemoveAll(plot => plot == null);
            foreach (var plot in data.Plots)
            {
                plot.Crops.RemoveAll(crop => crop == null || !PlotWork.IsInside(plot.Kind, crop.X, crop.Y)); // nobody could ever harvest it
                foreach (var crop in plot.Crops) crop.Growth = Math.Clamp(crop.Growth, 0, 1);
                plot.Weeds.RemoveAll(tile => tile < 0 || tile >= PlotWork.TilesOf(plot.Kind));
            }
        }
        // Upgrades old saves step by step. Add a block here whenever you bump CurrentVersion.
        private static SaveEntry Migrate(SaveEntry entry)
        {
            if (entry.Version == 1) 
            {
                entry.Version = 2; 
            }
            if (entry.Version == 2)
            {
                entry.Version = 3;
            }
            return entry;
        }
    }
}